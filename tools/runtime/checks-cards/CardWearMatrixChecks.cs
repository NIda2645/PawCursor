#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using Pocket;

// Deliberately opt-in. This check uses the fitting room's production renderer
// and crops, and stores one row of measurements per complete outfit.
internal sealed partial class Cat
{
    // All counts use the rendered surface after depth testing and softening.
    internal struct MatrixSample
    {
        internal int Hat,Neck,HatJoin,NeckJoin,HatGap,NeckGap,Left,Right,Clipped,Outside;
    }
    internal sealed class MatrixRef
    {
        internal int[] Closed,Distance;
        internal readonly List<int> Left=new List<int>(),Right=new List<int>();
        internal int Density;
    }
    static int MatrixSlot(int m){
        if(m>=HBase&&m<=HGlow||m>=HatCloth&&m<=HatLight||m==HatDark)return 1;
        if(m>=NBase&&m<=NGlow||m>=Cloth&&m<=Charm||m==NeckDark)return 2;
        return 0;
    }
    internal void MatrixPrepare(){
        tideOwner=0;
        CardReduced=false;CardSeconds=-1;CardState="sit";
    }
    internal void MatrixClosed(MatrixRef r){
        if(r.Closed==null){
            r.Closed=new int[pixels.Length];
            r.Distance=new int[pixels.Length];
            r.Density=samples;
        }
        Array.Copy(pixels,r.Closed,pixels.Length);
    }
    internal void MatrixBaseline(MatrixRef r){
        r.Left.Clear();r.Right.Clear();
        // Compare identical unadorned poses with open and closed lids.
        // This also picks up eyes painted directly on the face texture.
        for(int y=yMin;y<=yMax;y++){
            for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
                int b=pixels[i],a=r.Closed[i];
                if(parts[i]==0||a==b)continue;
                if(Math.Abs((b&255)-(a&255))+Math.Abs((b>>8&255)-(a>>8&255))+
                    Math.Abs((b>>16&255)-(a>>16&255))<100)continue;
                V q=face.Inverse(new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i])-head);
                if(Math.Abs(q.x)>38||Math.Abs(q.y)>32||q.z<-12||q.z>40)continue;
                if(q.x>0)r.Right.Add(i);else r.Left.Add(i);
            }
        }
        // Two-pass chamfer distance in tenths of a surface sample. Distance
        // to the undressed silhouette complements live body contact counts.
        int[] d=r.Distance;
        for(int y=0;y<h;y++){
            for(int x=0,i=y*w;x<w;x++,i++){
                if(parts[i]!=0){d[i]=0;continue;}
                int v=x>0?d[i-1]+10:100000;
                if(y>0){
                    v=Math.Min(v,d[i-w]+10);
                    if(x>0)v=Math.Min(v,d[i-w-1]+14);
                    if(x+1<w)v=Math.Min(v,d[i-w+1]+14);
                }
                d[i]=v;
            }
        }
        for(int y=h-1;y>=0;y--){
            for(int x=w-1,i=y*w+x;x>=0;x--,i--){
                int v=d[i];
                if(v==0)continue;
                if(x+1<w)v=Math.Min(v,d[i+1]+10);
                if(y+1<h){
                    v=Math.Min(v,d[i+w]+10);
                    if(x>0)v=Math.Min(v,d[i+w-1]+14);
                    if(x+1<w)v=Math.Min(v,d[i+w+1]+14);
                }
                d[i]=v;
            }
        }
    }
    // The broad jaw, raised eye stalks and cephalic fins leave a thin
    // visible smile. Test the exposed mouth line on the same bare pose.
    internal void MatrixMouth(List<int> mouth){
        mouth.Clear();
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int m=parts[i];
            if(m!=TJet&&m!=TMark&&m!=TDark&&m!=TPlum)continue;
            V q=face.Inverse(new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i])-head);
            double width=Math.Abs(q.x);
            if((tide==CardTide.Fiddler&&(m==TDark||m==TPlum)&&width<6.6&&q.z>13&&q.y<2)||
               (tide==CardTide.Manta&&m==TJet&&width<9&&q.z>16&&q.y<1.5)||
               (tide==CardTide.HornedFrog&&(m==TMark||m==TPlum)&&q.z>7&&q.y<1.46&&q.y>-12))
                mouth.Add(i);
        }
    }
    internal int MatrixCovered(List<int> mouth){
        int covered=0;
        foreach(int i in mouth)if(MatrixSlot(parts[i])!=0)covered++;
        return covered;
    }
    bool MatrixBody(int i){return parts[i]!=0&&MatrixSlot(parts[i])==0;}
    internal MatrixSample MatrixRead(MatrixRef r,Rectangle frame){
        var m=new MatrixSample{HatGap=int.MaxValue,NeckGap=int.MaxValue};
        foreach(int i in r.Left)if(MatrixSlot(parts[i])>0)m.Left++;
        foreach(int i in r.Right)if(MatrixSlot(parts[i])>0)m.Right++;
        // CardRoom draws at (210,306) at twice model size into live.
        int left=(frame.Left-210+2*X0)*samples;
        int right=(frame.Right-210+2*X0)*samples;
        int top=(frame.Top-306+2*Y0)*samples;
        int bottom=(frame.Bottom-306+2*Y0)*samples;
        for(int y=yMin;y<=yMax;y++){
            for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
                int slot=MatrixSlot(parts[i]);if(slot==0)continue;
                bool outer=x<=radius+1||x>=w-radius-2||y<=radius+1||y>=h-radius-2;
                if(outer)m.Clipped++;
                if(2*x+1<left||2*x+1>=right||2*y+1<top||2*y+1>=bottom)m.Outside++;
                bool join=!outer&&(MatrixBody(i-1)||MatrixBody(i-w)||MatrixBody(i+1)||MatrixBody(i+w));
                if(slot==1){
                    m.Hat++;if(join)m.HatJoin++;
                    m.HatGap=Math.Min(m.HatGap,r.Distance[i]);
                }else{
                    m.Neck++;if(join)m.NeckJoin++;
                    m.NeckGap=Math.Min(m.NeckGap,r.Distance[i]);
                }
            }
        }
        if(m.Hat==0)m.HatGap=-1;
        if(m.Neck==0)m.NeckGap=-1;
        return m;
    }
    // The crab lifts a hat to leave room for its eye stalks. Its collar,
    // foot targets and toy use the original head and body coordinate system.
    internal sealed class HermitView
    {
        internal readonly List<int> Eyes=new List<int>();
        internal V Head,Chest,Ball;
        internal double Radius;
        internal V[] Feet=new V[4];
        internal int Bell,Toy,Neck;
    }
    internal HermitView HermitBaseline(){
        var r=new HermitView{Head=head,Chest=chest,Ball=yarnPos,Radius=yarnRadius};
        Array.Copy(paws,r.Feet,paws.Length);
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int m=parts[i];
            if(m==WEye||m==WBlack||m==WLight){
                V q=face.Inverse(new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i])-head);
                if(Math.Abs(q.x)>3&&q.y>2&&q.z>3)r.Eyes.Add(i);
            }
            if(m==Charm)r.Bell++;
            if(m==Yarn)r.Toy++;
            if(MatrixSlot(m)==2)r.Neck++;
        }
        return r;
    }
    internal int HermitContacts(HermitView r,out int eyes,out int bell,out int toy){
        if((head-r.Head).Length>.0001||(chest-r.Chest).Length>.0001||Math.Abs(yarnRadius-r.Radius)>.0001||
            yarnRadius>0&&(yarnPos-r.Ball).Length>.0001)throw new InvalidDataException("Hermit body or toy drift");
        for(int i=0;i<4;i++)if((paws[i]-r.Feet[i]).Length>.0001)
            throw new InvalidDataException("Hermit claw or foot drift");
        eyes=0;bell=0;toy=0;
        foreach(int i in r.Eyes)if(MatrixSlot(parts[i])==1)eyes++;
        int neck=0;
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int m=parts[i];if(m==Charm)bell++;
            if(m==Yarn)toy++;
            if(MatrixSlot(m)==2)neck++;
        }
        return neck;
    }

    internal void SharkEyes(MatrixRef r){
        MatrixClosed(r);MatrixBaseline(r);
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int m=parts[i];
            if(m!=WEye&&m!=WBlack&&m!=WLight)continue;
            V q=face.Inverse(new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i])-head);
            if(Math.Abs(q.x)<3||q.z<5||q.z>23)continue;
            if(q.x>0)r.Right.Add(i);else r.Left.Add(i);
        }
    }

}

internal sealed partial class CardRoom
{
    internal void MouthMask(List<int> mask){renderer.MatrixMouth(mask);}
    internal int MouthHits(List<int> mask){return renderer.MatrixCovered(mask);}
    internal Cat.MatrixSample MatrixDraw(Graphics g,CardWearMatrixChecks.Subject s,int set,
        int hat,int neck,Cat.MatrixRef r,bool reference){
        var look=s.Look;
        Rewards.Wear(ref look,RewardKind.Head,hat);
        Rewards.Wear(ref look,RewardKind.Neck,neck);
        if(!Rewards.ValidLook(s.Id,look))throw new InvalidDataException("Invalid outfit "+s.Key);
        entered=0;now=CardWearMatrixChecks.Times[set];mx=315+(float)(250*Math.Sin(now*1.3));
        double angle=CardWearMatrixChecks.Angles[set];
        if(reference){
            // Only the blink reference needs a special pose. The matching
            // open eyes, single garments and outfits use MovingPet below.
            Posture p=Moves.Sit(now+.38,false);var animal=AnimalBook.Get(s.Id);
            if(animal!=null)AnimalMotion.Expression(animal,ref p,"sit",now);
            p.yaw+=look.Buddy>100&&Math.Abs(angle)>.08&&Math.Abs(angle)<.69?-.79:angle;
            double dx=Math.Max(-1,Math.Min(1,(mx-315)/290));
            p.look+=new V(dx*.22,.024*Math.Sin(now*1.2),.034*Math.Sin(now*1.4));
            CardManner.Idle(ref p,look.Mark,now);p.open=0;
            renderer.MatrixPrepare();
            renderer.Preview=look;
            using(var f=Graphics.FromImage(live)){
                f.Clear(Color.Transparent);PenKit.Quality(f);
                f.TranslateTransform(210,306);f.ScaleTransform(2,2);
                renderer.Draw(f,s.Id,p,now);
            }
            renderer.MatrixClosed(r);
        }
        renderer.MatrixPrepare();ResetFrame();
        g.Clear(Color.Transparent);
        MovingPet(g,s.Id,look,new RectangleF(0,0,267,267),angle,RewardKind.Head,false);
        if(reference){
            renderer.MatrixBaseline(r);
            return new Cat.MatrixSample();
        }
        return renderer.MatrixRead(r,crop);
    }
}

internal static class CardWearMatrixChecks
{
    internal static readonly double[] Angles={.02,-.32,.28,-.46};
    internal static readonly double[] Times={.23,.89,1.47,2.17};
    internal sealed class Subject
    {
        internal readonly string Key;
        internal readonly int Id;
        internal readonly PetLook Look;
        internal Subject(string key,int id,PetLook look){Key=key;Id=id;Look=look;}
    }
    const int Hats=38,Necks=36;
    static readonly UTF8Encoding Encoding8=new UTF8Encoding(true);
    static List<Subject> Roster(){
        var list=new List<Subject>();
        for(int n=0;n<Cat.CoatCount;n++)list.Add(new Subject("A"+n,n,PetLook.Original(n)));
        for(int n=1;n<=CardHome.Count;n++)list.Add(new Subject("H"+n,CardHome.BaseId(n),CardHome.Look(n)));
        for(int n=1;n<=CardTide.Count;n++)list.Add(new Subject("T"+n,CardTide.BaseId(n),CardTide.Look(n)));
        for(int n=1;n<=CardMyths.Count;n++)list.Add(new Subject("M"+n,CardMyths.BaseId(n),CardMyths.Look(n)));
        if(CardWear.HeadCount+4!=Hats||CardWear.NeckCount+4!=Necks||list.Count!=245)
            throw new InvalidDataException("Expected 245 bodies, 38 headpieces, 36 necklaces");
        return list;
    }
    static int Item(int i,int total){return i<total-4?i+1:101+i-(total-4);}
    // A paw or a prop can briefly cover a collar. Keep the first sample
    // and compare the same outfit with both single garments on other beats.
    static bool FollowUp(CardRoom room,Graphics g,Subject s,int pose,int hat,int band,
        Cat.MatrixRef baseline,StreamWriter report){
        bool seen=false;
        for(int offset=1;offset<=2;offset++){
            int a=(pose+offset)%Angles.Length;
            room.MatrixDraw(g,s,a,0,0,baseline,true);
            int h=room.MatrixDraw(g,s,a,hat,0,baseline,false).Hat;
            int n=room.MatrixDraw(g,s,a,0,band,baseline,false).Neck;
            var m=room.MatrixDraw(g,s,a,hat,band,baseline,false);
            report.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}",
                s.Key,pose,hat,band,a,m.Hat,m.Neck,h,n,m.Clipped,m.Outside);
            if(m.Clipped+m.Outside>0)return false;
            if(m.Hat>0&&m.Neck>0&&m.Hat*2>=h&&m.Neck*2>=n)seen=true;
        }
        return seen;
    }
    static void Matrix(CardRoom room,List<Subject> roster,string dest,string only,int part,int parts){
        int expected=only==null?(roster.Count+parts-part-1)/parts:1,ordinal=-1;
        int sustained=0;
        var alternate=new Cat.MatrixRef();
        int cases=0,bodies=0,missing=0,edge=0,outside=0,loss=0,eyes=0,disjoint=0;
        var clock=Stopwatch.StartNew();
        string file=Path.Combine(dest,"matrix.csv");
        var r=new Cat.MatrixRef();
        int[] head=new int[Hats],neck=new int[Necks];
        using(var f=new FileStream(file,FileMode.CreateNew,FileAccess.Write,FileShare.Read))
        using(var csv=new StreamWriter(f,Encoding8,65536))
        using(var review=new StreamWriter(Path.Combine(dest,"review.csv"),false,Encoding8))
        using(var log=new StreamWriter(Path.Combine(dest,"progress.log"),false,Encoding8))
        using(var frame=new Bitmap(267,267,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(frame)){
            PenKit.Quality(g);
            csv.WriteLine("model,pose,head,neck,h,n,soloH,soloN,leftEye,rightEye,hitL,hitR,joinH,joinN,gapH,gapN,edge,crop");
            review.WriteLine("model,pose,head,neck,recheck,h,n,soloH,soloN,edge,crop");
            log.AutoFlush=true;
            log.WriteLine("Expected {0} pairs. Gap is in tenths of a surface sample.",expected*Hats*Necks);
            foreach(var s in roster){
                ordinal++;
                if(ordinal%parts!=part||only!=null&&s.Key!=only)continue;
                int start=cases;
                var seen=new bool[Hats*Necks];
                for(int a=0;a<Angles.Length;a++){
                    room.MatrixDraw(g,s,a,0,0,r,true);
                    if(bodies==0&&a==0)log.WriteLine("Samples per model unit: "+r.Density);
                    for(int i=0;i<Hats;i++)head[i]=room.MatrixDraw(g,s,a,Item(i,Hats),0,r,false).Hat;
                    for(int j=0;j<Necks;j++)neck[j]=room.MatrixDraw(g,s,a,0,Item(j,Necks),r,false).Neck;
                    int left=r.Left.Count,right=r.Right.Count;
                    for(int i=0;i<Hats;i++)for(int j=0;j<Necks;j++){
                        if((ordinal+i*3+j)%Angles.Length!=a)continue;
                        if(seen[i*Necks+j])throw new InvalidDataException("Repeated "+s.Key);
                        seen[i*Necks+j]=true;
                        int hat=Item(i,Hats),band=Item(j,Necks);
                        Cat.MatrixSample m=room.MatrixDraw(g,s,a,hat,band,r,false);
                        csv.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17}",
                            s.Key,a,hat,band,m.Hat,m.Neck,head[i],neck[j],left,right,m.Left,m.Right,
                            m.HatJoin,m.NeckJoin,m.HatGap,m.NeckGap,m.Clipped,m.Outside);
                        bool empty=m.Hat==0||m.Neck==0;
                        bool reduced=m.Hat*2<head[i]||m.Neck*2<neck[j];
                        if(empty)missing++;
                        if(reduced)loss++;
                        if(empty||reduced){
                            bool recovered=FollowUp(room,g,s,a,hat,band,alternate,review);
                            // A complete disappearance caused by stacking itself
                            // always fails, even if other views are clear.
                            if(!recovered||m.Hat==0&&head[i]>0||m.Neck==0&&neck[j]>0)sustained++;
                        }
                        if(m.Clipped!=0)edge++;
                        if(m.Outside!=0)outside++;
                        if(left>=30&&m.Left*10>left||right>=30&&m.Right*10>right)eyes++;
                        if(m.HatJoin==0&&m.HatGap>60*r.Density||m.NeckJoin==0&&m.NeckGap>60*r.Density)disjoint++;
                        cases++;
                    }
                }
                if(cases-start!=Hats*Necks)throw new InvalidDataException("Incomplete "+s.Key);
                bodies++;csv.Flush();review.Flush();
                string line=string.Format("{0} {1}/{2} {3} pairs {4:F1}s  empty {5} edge {6} crop {7} loss {8} eyes {9} gap {10}",
                    s.Key,bodies,expected,cases,clock.Elapsed.TotalSeconds,missing,edge,outside,loss,eyes,disjoint);
                log.WriteLine(line);
                if(bodies==1||bodies%25==0||bodies==expected)Console.WriteLine(line);
            }
            if(cases!=expected*Hats*Necks)throw new InvalidDataException("Incomplete matrix");
            string done=string.Format("Complete. {0} missing, {1} reduced, {2} unresolved. Review eye and gap candidates separately.",missing,loss,sustained);
            log.WriteLine(done);Console.WriteLine(done);
        }
        if(sustained+edge+outside>0)throw new InvalidDataException("Review the recorded matrix candidates");
    }
    static void Inspect(CardRoom room,List<Subject> roster,string dest,string[] args){
        // One row per model/pose/hat/neck. Re-render only the supplied outliers.
        int rows=args.Length-3;
        if(rows<1||rows>8||Path.GetFileName(args[2])!=args[2])throw new ArgumentException("Expected an image name and 1..8 cases");
        using(var image=new Bitmap(267*4,288*rows))
        using(var page=Graphics.FromImage(image))
        using(var frame=new Bitmap(267,267))
        using(var g=Graphics.FromImage(frame))
        using(var font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(page);PenKit.Quality(g);
            page.Clear(Color.AliceBlue);
            var r=new Cat.MatrixRef();
            for(int row=0;row<rows;row++){
                string[] k=args[3+row].Split('/');
                var s=roster.Find(q=>q.Key==k[0]);
                int a=int.Parse(k[1]),hat=int.Parse(k[2]),band=int.Parse(k[3]);
                int y=row*288;
                if(row%2==1)page.FillRectangle(Brushes.FloralWhite,0,y,image.Width,288);
                for(int c=0;c<4;c++){
                    int h=(c&1)==0?0:hat,n=c<2?0:band;
                    var sample=room.MatrixDraw(g,s,a,h,n,r,c==0);
                    g.Flush();
                    page.DrawImageUnscaled(frame,c*267,y);
                    string label=s.Key+"   "+a+"   "+h+" / "+n;
                    if(c>0)label+="   ("+sample.Hat+", "+sample.Neck+")";
                    page.DrawString(label,font,Brushes.MidnightBlue,c*267+8,y+265);
                }
            }
            image.Save(Path.Combine(dest,args[2]+".png"),ImageFormat.Png);
        }
    }

    static void Faces(CardRoom room,List<Subject> roster,string dest){
        int[] pets={CardTide.Manta,CardTide.Fiddler,CardTide.HornedFrog};
        int[] hats={11,16,33};
        int count=0,failed=0;
        var mouth=new List<int>();
        var r=new Cat.MatrixRef();
        using(var frame=new Bitmap(267,267))
        using(var g=Graphics.FromImage(frame))
        using(var file=new StreamWriter(Path.Combine(dest,"faces.csv"),false,Encoding8)){
            PenKit.Quality(g);
            file.WriteLine("model,pose,head,neck,mouth,covered,eyes,eyeHits,hatSamples,neckSamples,edge");
            foreach(int id in pets){
                var s=roster.Find(v=>v.Key=="T"+id);
                for(int a=0;a<Angles.Length;a++){
                    room.MatrixDraw(g,s,a,0,0,r,true);
                    room.MouthMask(mouth);
                    int eyes=r.Left.Count+r.Right.Count;
                    foreach(int h in hats)for(int j=0;j<Necks;j++){
                        int n=Item(j,Necks);
                        var m=room.MatrixDraw(g,s,a,h,n,r,false);
                        int blocked=room.MouthHits(mouth);
                        file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}",s.Key,a,h,n,
                            mouth.Count,blocked,eyes,m.Left+m.Right,m.Hat,m.Neck,m.Clipped+m.Outside);
                        if(mouth.Count<10||blocked*20>mouth.Count||eyes<30||(m.Left+m.Right)*20>eyes||
                            m.Hat==0||m.Neck==0||m.Clipped+m.Outside!=0)failed++;
                        count++;
                    }
                }
            }
        }
        Console.WriteLine("Faces: {0} poses, {1} warnings",count,failed);
        if(failed!=0)throw new InvalidDataException("Inspect faces.csv");
    }

    static void Hermit(List<Subject> roster,string dest){
        Subject s=roster.Find(v=>v.Key[0]=='A'&&AnimalBook.Get(v.Id)!=null&&
            AnimalBook.Get(v.Id).Guest==GroveKind.Hermit);
        if(s==null)throw new InvalidDataException("No hermit");
        var spec=AnimalBook.Get(s.Id);
        double[] yaw={0,-.32,.28,-.46,-1.31,1.38,-2.95};
        string[] states={"sit","run","knead","knead","sit"};
        double[] times={.23,.61,.86,1.37,1.58};
        int total=0,small=0,toys=0,hit=0,contact=0;
        int[] hats={2,30,104,17,8};
        const int tile=196,high=178;
        using(var frame=new Bitmap(tile,high))
        using(var g=Graphics.FromImage(frame))
        using(var result=new Bitmap(tile*yaw.Length,high*states.Length))
        using(var plain=new Bitmap(result.Width,result.Height))
        using(var page=Graphics.FromImage(result))
        using(var bare=Graphics.FromImage(plain))
        using(var model=new Cat(3))
        using(var file=new StreamWriter(Path.Combine(dest,"hermit-contact.csv"),false,Encoding8)){
            file.WriteLine("pose,view,head,neck,soloNeck,bell,soloBell,eyeHits,eyes,toy,soloToy");
            page.Clear(Color.AliceBlue);bare.Clear(Color.AliceBlue);
            PenKit.Quality(g);g.TranslateTransform(tile/2,high*.76f);g.ScaleTransform(1.52f,1.52f);
            for(int k=0;k<states.Length;k++)for(int j=0;j<yaw.Length;j++){
                double t=times[k];
                Posture p=Moves.Sit(t+.38,false);
                if(k==1){
                    p=Moves.Locomotion(1,t,spec.Dash);AnimalMotion.Travel(spec,ref p,t,1,spec.Dash);
                }else AnimalMotion.Expression(spec,ref p,states[k],t);
                if(k==4)AnimalMotion.Play(spec,ref p,t,1);
                p.yaw+=yaw[j];
                var v=s.Look;Rewards.Wear(ref v,RewardKind.Head,0);
                Rewards.Wear(ref v,RewardKind.Neck,102);
                Cat.HermitView reference=null;
                for(int i=-1;i<Hats;i++){
                    int hat=i<0?0:Item(i,Hats);
                    Rewards.Wear(ref v,RewardKind.Head,hat);
                    model.Preview=v;model.CardState=states[k];
                    g.Clear(Color.Transparent);
                    model.Draw(g,s.Id,p,t);
                    if(i<0){
                        reference=model.HermitBaseline();
                        g.Flush();bare.DrawImageUnscaled(frame,j*tile,k*high);continue;
                    }
                    int eyes,bell,toy;
                    int neck=model.HermitContacts(reference,out eyes,out bell,out toy);
                    if((k==0&&j<4&&reference.Neck<100)||neck!=reference.Neck||bell!=reference.Bell)small++;
                    if(k==4){
                        // The shell hides the ball in the rear view. Its contact
                        // and visible area must match the hatless pose even then.
                        if((j<6&&toy==0)||toy!=reference.Toy)contact++;
                        if(toy>0)toys++;
                    }
                    // The shell and stalks naturally overlap the far eye on a turn.
                    if(j<4&&reference.Eyes.Count>=50&&eyes>reference.Eyes.Count*.05)hit++;
                    if(hat==hats[k]){
                        g.Flush();page.DrawImageUnscaled(frame,j*tile,k*high);
                    }
                    file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}",k,j,hat,neck,
                        reference.Neck,bell,reference.Bell,eyes,reference.Eyes.Count,toy,reference.Toy);
                    total++;
                }
            }
            result.Save(Path.Combine(dest,"hermit-action.png"),ImageFormat.Png);
            plain.Save(Path.Combine(dest,"hermit-unhatted.png"),ImageFormat.Png);
        }
        Console.WriteLine("Hermit: {0} poses, {1} bell changes, {2} visible toy frames, {3} front eye warnings, {4} toy changes",total,small,toys,hit,contact);
        if(total!=Hats*states.Length*yaw.Length||small!=0||toys<Hats*(yaw.Length-1)||contact!=0||hit!=0)
            throw new InvalidDataException("Inspect hermit-contact.csv");
    }


    static void Shark(List<Subject> roster,string dest){
        Subject s=roster.Find(v=>v.Key[0]=='A'&&AnimalBook.Get(v.Id)!=null&&
            AnimalBook.Get(v.Id).Guest==GroveKind.Shark);
        if(s==null)throw new InvalidDataException("No shark");
        var spec=AnimalBook.Get(s.Id);
        double[] yaw={.02,-.32,.28,-.46,-1.31,1.38,-2.95};
        string[] states={"sit","run","knead","sit","sit"};
        double[] times={.23,.28,1.28,1.47,1.58};
        int[] hats={11,17,31,102,13},bands={102,16,3,101,8};
        int total=0,small=0,edge=0,hit=0;
        const int tile=191,high=180;
        var r=new Cat.MatrixRef();
        using(var frame=new Bitmap(tile,high))
        using(var g=Graphics.FromImage(frame))
        using(var result=new Bitmap(tile*yaw.Length,high*states.Length))
        using(var page=Graphics.FromImage(result))
        using(var model=new Cat(3))
        using(var file=new StreamWriter(Path.Combine(dest,"shark-motion.csv"),false,Encoding8)){
            file.WriteLine("pose,view,head,neck,h,n,hitL,hitR,leftEye,rightEye,bodyContacts,edge");
            page.Clear(Color.AliceBlue);
            PenKit.Quality(g);g.TranslateTransform(tile/2,high*.76f);g.ScaleTransform(1.36f,1.36f);
            for(int k=0;k<states.Length;k++)for(int j=0;j<yaw.Length;j++){
                double t=times[k];
                Posture p=Moves.Sit(t+.38,false);
                if(k==1){
                    p=Moves.Locomotion(1,t,spec.Dash);
                    AnimalMotion.Travel(spec,ref p,t,1,spec.Dash);
                }else AnimalMotion.Expression(spec,ref p,states[k],t);
                if(k==4)AnimalMotion.Play(spec,ref p,t,1);
                p.yaw+=yaw[j];
                var v=s.Look;
                for(int i=-1;i<=Hats;i++){
                    int hat=i<0?0:i==Hats?hats[k]:Item(i,Hats);
                    int band=i<0?0:i==Hats?bands[k]:Item((i+5*k+j*3)%Necks,Necks);
                    Rewards.Wear(ref v,RewardKind.Head,hat);
                    Rewards.Wear(ref v,RewardKind.Neck,band);
                    model.Preview=v;model.CardState=states[k];
                    g.Clear(Color.Transparent);model.Draw(g,s.Id,p,t);
                    if(i<0){model.SharkEyes(r);continue;}
                    if(i==Hats){g.Flush();page.DrawImageUnscaled(frame,j*tile,k*high);}
                    var m=model.MatrixRead(r,new Rectangle(0,0,420,420));
                    if(m.Clipped+m.Outside>0)edge++;
                    if(j<4&&(m.Neck==0||m.Hat==0))small++;
                    if(j<4&&r.Left.Count+r.Right.Count>50&&(m.Left+m.Right)*20>r.Left.Count+r.Right.Count)hit++;
                    file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}",
                        k,j,hat,band,m.Hat,m.Neck,m.Left,m.Right,r.Left.Count,r.Right.Count,m.NeckJoin,m.Clipped+m.Outside);
                    total++;
                }
            }
            result.Save(Path.Combine(dest,"shark-angle.png"),ImageFormat.Png);
        }
        Console.WriteLine("Shark: {0} poses, {1} missing, {2} edge, {3} front eye warnings",total,small,edge,hit);
        if(small+edge+hit!=0)throw new InvalidDataException("Inspect shark-motion.csv");
    }

    [STAThread] static int Main(string[] args){
        try{
            if(args.Length<2||args[1]!="--matrix"&&args[1]!="--inspect"&&args[1]!="--hermit"&&args[1]!="--shark"&&args[1]!="--faces")
                throw new ArgumentException("CardWearMatrixChecks.exe newDir --matrix [model | part/count] | dir --hermit | dir --shark | dir --faces | dir --inspect file model/pose/hat/neck ...");
            int part=0,parts=1;
            string only=args.Length>2?args[2]:null;
            if(args[1]=="--matrix"&&only!=null&&only.Contains("/")){
                string[] v=only.Split('/');
                if(v.Length!=2||!int.TryParse(v[0],out part)||!int.TryParse(v[1],out parts)||
                    parts<1||parts>3||part<1||part>parts)throw new ArgumentException("Use 1/2, 2/2 or 1/3, 2/3, 3/3");
                part--;only=null;
            }
            using(var process=Process.GetCurrentProcess()){
                process.PriorityClass=ProcessPriorityClass.BelowNormal;
                long allowed=process.ProcessorAffinity.ToInt64();
                long mask=parts==1?4:1L<<part;
                process.ProcessorAffinity=new IntPtr((allowed&mask)!=0?mask:(allowed&-allowed));
                Console.WriteLine("One processor, mask "+process.ProcessorAffinity);
            }
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            string dest=Path.GetFullPath(args[0]);Directory.CreateDirectory(dest);
            var dir=Path.Combine(dest,Guid.NewGuid().ToString("N"));
            var packs=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions");
            PawCatalog.Publish(new CompanionLibrary(packs).Scan());
            Outfits.Load(dir);CardCloset.Live=new CardCloset(dir);
            var roster=Roster();
            using(var room=new CardRoom(new CardBook(dir,new Random(70)),false,0,0,CardCloset.Live)){
                if(args[1]=="--matrix")Matrix(room,roster,dest,only,part,parts);
                else if(args[1]=="--faces")Faces(room,roster,dest);
                else if(args[1]=="--hermit")Hermit(roster,dest);
                else if(args[1]=="--shark")Shark(roster,dest);
                else Inspect(room,roster,dest,args);
            }
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{CardWear.ReleasePreview();}
    }
}
#endif
