#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

internal sealed partial class CardRoom
{
    internal static Rectangle TestPortraitFrame(Bitmap image,PetLook look,double yaw){
        return PortraitFrame(image,look,yaw);
    }
}

// Measure the actual ink in the moving card before cropping it. No host
// window, pointer APIs or disk-backed user settings are involved.
internal static class CardMythViewChecks
{
    struct Margins
    {
        internal int Left,Top,Right,Bottom;
        internal void Record(Rectangle baseBox,Rectangle ink){
            Left=Math.Max(Left,baseBox.Left-ink.Left);
            Top=Math.Max(Top,baseBox.Top-ink.Top);
            Right=Math.Max(Right,ink.Right-baseBox.Right);
            Bottom=Math.Max(Bottom,ink.Bottom-baseBox.Bottom);
        }
        public override string ToString(){return Left+","+Top+","+Right+","+Bottom;}
    }
    static unsafe Rectangle Ink(Bitmap bitmap)
    {
        int x0=420,y0=420,x1=0,y1=0;
        var data=bitmap.LockBits(new Rectangle(0,0,420,420),ImageLockMode.ReadOnly,bitmap.PixelFormat);
        try{
            for(int y=0;y<420;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=0;x<420;x++){
                    if((row[x]>>24)<46)continue;
                    if(x<x0)x0=x;if(y<y0)y0=y;
                    if(x>x1)x1=x;if(y>y1)y1=y;
                }
            }
        }finally{bitmap.UnlockBits(data);}
        if(x0>x1||y0>y1)throw new InvalidOperationException("Missing card");
        return Rectangle.FromLTRB(x0,y0,x1+1,y1+1);
    }

    static void Frame(Cat cat,Bitmap bitmap,PetLook look,int id,double t,double yaw,double gaze){
        Posture pose=Moves.Sit(t+.38,false);
        var spec=AnimalBook.Get(id);
        if(spec!=null)AnimalMotion.Expression(spec,ref pose,"sit",t);
        pose.yaw+=yaw;
        pose.look+=new V(gaze*.22,.024*Math.Sin(t*1.2),.034*Math.Sin(t*1.4));
        CardManner.Idle(ref pose,look.Mark,t);
        using(var f=Graphics.FromImage(bitmap)){
            f.Clear(Color.Transparent);PenKit.Quality(f);
            f.TranslateTransform(210,306);f.ScaleTransform(2,2);
            cat.Preview=look;cat.CardState="sit";cat.CardSeconds=-1;cat.CardReduced=false;
            cat.Draw(f,id,pose,t);
        }
    }

    static void Check(Cat cat,Bitmap bitmap,StreamWriter report,RewardKind kind,int runs,bool dressed){
        int total=kind==RewardKind.Pet?PawCatalog.BuiltInCount:Rewards.Count(kind);
        Rectangle global=new Rectangle();
        Margins envelope=new Margins();
        double[] times={0,.28,.87,1.18,1.42,1.72,1.96,2.15,2.33,2.57,3.14,3.54,4.12,4.57};
        int frames=0,clipped=0,tight=0;
        for(int n=1;n<=total;n++){
            int id=kind==RewardKind.Pet?n-1:Rewards.BaseId(kind,n);
            PetLook look=kind==RewardKind.Pet?PetLook.Original(id):kind==RewardKind.Myth?CardMyths.Look(n):
                kind==RewardKind.Home?CardHome.Look(n):CardTide.Look(n);
            Margins outside=new Margins();Rectangle bounds=new Rectangle();
            for(int variant=0;variant<runs;variant++){
                if(dressed){
                    look.CardHead=(byte)(1+variant%CardWear.HeadCount);
                    look.CardNeck=(byte)(1+(variant*3+n)%CardWear.NeckCount);
                }
                double yaw=look.Buddy>100?-.79:variant%2==0?-.38:-.16;
                look.Mark=(byte)(1+(variant+n)%6);
                Rectangle first=new Rectangle();
                foreach(double t in times){
                    Frame(cat,bitmap,look,id,t,yaw,t==0?0:Math.Sin(t*3.07+variant));
                    if(first.IsEmpty)first=CardRoom.TestPortraitFrame(bitmap,look,yaw);
                    Rectangle box=Ink(bitmap);
                    frames++;
                    if(!first.Contains(box))clipped++;
                    if(cat.GestureEdgeForTest()){
                        if(tight<12)Console.WriteLine("Tight {0} {1} head {2} neck {3} yaw {4} t {5}",kind,n,look.CardHead,look.CardNeck,yaw,t);
                        tight++;
                    }
                    envelope.Record(first,box);outside.Record(first,box);
                    bounds=bounds.IsEmpty?box:Rectangle.Union(bounds,box);
                    global=global.IsEmpty?box:Rectangle.Union(global,box);
                }
            }
            report.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7}",kind,n,id,bounds.Left,bounds.Top,bounds.Right,bounds.Bottom,outside);
            report.Flush();
        }
        Console.WriteLine("{0} {1}/{2} beyond first crop. Extents LTRB {3},{4},{5},{6}. Overflow {7}, model edges {8}",kind,clipped,
            frames,global.Left,global.Top,global.Right,global.Bottom,envelope,tight);
    }

    static void CheckTricks(Cat cat,Bitmap bitmap,StreamWriter report,int selected,bool towers){
        int frames=0,tested=0,clipped=0;
        int modelEdge=0;
        bool sweep=selected>0;
        double[] angles={-2.64,-1.82,-1.57,-1.22,-1.04,-.79,-.59,-.38,-.16,0,.42,.79,1.05,1.35,1.57,1.86,2.64,3.14};
        double[] times=selected==20?new[]{.143,.21,.282,.351,.527,.598,.672,.766}:new[]{.315,.348,.383,.411,.604,.637,.658,.691};
        report.WriteLine("kind,n,id,gesture,hat,L,T,R,B,yaw,time,model");
        foreach(var kind in new[]{RewardKind.Myth,RewardKind.Home,RewardKind.Tide}){
            for(int n=1;n<=Rewards.Count(kind);n++){
                int id=Rewards.BaseId(kind,n);
                if(kind==RewardKind.Myth)foreach(int key in new[]{0,1,2,3,8,12}){
                    string action=CardMyths.ActionName(n,key);
                    if(String.IsNullOrEmpty(action)||action.Length>6)throw new InvalidDataException("Action label "+n+" / "+key);
                }
                for(int trick=1;trick<=CardGestures.Count;trick++){
                    if(sweep&&trick!=selected)continue;
                    PetLook v=kind==RewardKind.Home?CardHome.Look(n):kind==RewardKind.Tide?CardTide.Look(n):CardMyths.Look(n);
                    v.CardTrick=(byte)trick;
                    bool fits=CardGestures.Fits(trick,id,v);
                    if(fits!=Rewards.ValidLook(id,v))throw new InvalidDataException("Outfit guard "+kind+" / "+n+" / "+trick);
                    if(!fits)continue;
                    tested++;
                    v.CardHead=(byte)(1+(n*7+trick)%CardWear.HeadCount);
                    v.CardNeck=(byte)(1+(n*5+trick)%CardWear.NeckCount);
                    PetLook restored;
                    if(!PetLook.Read(id,v.Pack(),out restored)||!restored.Equals(v))
                        throw new InvalidDataException("Outfit roundtrip "+kind+" / "+n+" / "+trick);
                    bool lamp=selected==20&&kind==RewardKind.Myth&&n==CardMyths.Genie;
                    int takes=towers?4:lamp?CardWear.HeadCount:1;
                    for(int take=0;take<takes;take++)for(int k=0;k<(sweep?angles.Length*times.Length:15);k++){
                        if(towers){
                            v.CardHead=(byte)(28+take*2);
                            v.CardNeck=(byte)(25+(n*7+trick*11+k+take)%8);
                        }else if(selected==20){
                            v.CardHead=(byte)(1+(lamp?take:(n*7+k*5)%CardWear.HeadCount));
                            v.CardNeck=(byte)(1+(n*5+k*11)%CardWear.NeckCount);
                        }
                        double phase=sweep?times[k%times.Length]:(k+.5)/15;
                        double age=CardGestures.Duration(trick)*phase;
                        double yaw=sweep?angles[k/times.Length]:k%3==0?-.38:k%3==1?-.16:-.86;
                        if(towers)yaw=angles[(k*7+take*3)%angles.Length];
                        Posture p=Moves.Sit(age+.38,false);
                        var a=AnimalBook.Get(id);
                        if(a!=null)AnimalMotion.Expression(a,ref p,"sit",age);
                        p.yaw+=yaw;
                        CardGestures.Pose(trick,id,ref p,age);
                        using(var g=Graphics.FromImage(bitmap)){
                            g.Clear(Color.Transparent);PenKit.Quality(g);
                            g.TranslateTransform(210,306);g.ScaleTransform(2,2);
                            cat.Preview=v;cat.CardState="sit";cat.CardSeconds=age;cat.CardReduced=false;
                            cat.Draw(g,id,p,age);
                        }
                        Rectangle box=Ink(bitmap);frames++;
                        bool tight=cat.GestureEdgeForTest();
                        if(tight)modelEdge++;
                        int side=CardRoom.WideSide("sit",v,true);
                        if(!tight&&new Rectangle(210-side/2,207-side/2,side,side).Contains(box))continue;
                        report.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}",kind,n,id,trick,v.CardHead,
                            box.Left,box.Top,box.Right,box.Bottom,yaw,phase,tight);
                        clipped++;
                    }
                }
            }
            report.Flush();
        }
        Console.WriteLine("{0} compatible costumes, {1}/{2} beyond the gesture area, {3} model edge contacts",tested,clipped,frames,modelEdge);
    }

    static void CheckAuras(Cat cat,Bitmap bitmap,StreamWriter report,bool dressed){
        int frames=0,clipped=0,tight=0;
        double[] times={.06,.39,.71,.84,1.21,1.52,1.94,2.17,2.49,3.03,3.51,4.15};
        report.WriteLine("kind,n,id,aura,state,hat,side,time,L,T,R,B,model");
        foreach(var kind in new[]{RewardKind.Myth,RewardKind.Home,RewardKind.Tide}){
            for(int n=1;n<=Rewards.Count(kind);n++){
                int id=Rewards.BaseId(kind,n);
                var look=kind==RewardKind.Myth?CardMyths.Look(n):kind==RewardKind.Home?CardHome.Look(n):CardTide.Look(n);
                for(int v=1;v<=CardFlairs.Count;v++){
                    if(!CardFlairs.Supports(v,id))continue;
                    if(dressed){
                        look.CardHead=(byte)(1+(n+v*7)%CardWear.HeadCount);
                        look.CardNeck=(byte)(1+(n+v*5)%CardWear.NeckCount);
                    }
                    look.CardAura=(byte)v;
                    string state=CardFlairs.State(v);
                    double yaw=state=="run"?1.04:look.Buddy>100&&state=="sit"?-.79:-.38;
                    int side=CardRoom.WideSide(state,look,false);
                    var crop=new Rectangle(210-side/2,207-side/2,side,side);
                    foreach(double t in times){
                        var pose=CardFlairs.PreviewPose(v,id,t,false);
                        pose.yaw+=yaw;
                        if(state=="sit")pose.look+=new V(.22*Math.Sin(t*3.1),.024*Math.Sin(t*1.2),.034*Math.Sin(t*1.4));
                        using(var g=Graphics.FromImage(bitmap)){
                            g.Clear(Color.Transparent);PenKit.Quality(g);
                            g.TranslateTransform(210,306);g.ScaleTransform(2,2);
                            cat.Preview=look;cat.CardState=state;cat.CardSeconds=-1;cat.CardReduced=false;
                            cat.Draw(g,id,pose,t);
                        }
                        var b=Ink(bitmap);frames++;
                        bool edge=cat.GestureEdgeForTest();
                        if(edge)tight++;
                        if(crop.Contains(b)&&!edge)continue;
                        clipped++;
                        report.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12}",
                            kind,n,id,v,state,look.CardHead,side,t,b.Left,b.Top,b.Right,b.Bottom,edge);
                    }
                }
                report.Flush();
            }
            Console.WriteLine("{0} cumulative aura crop {1}/{2}, model edges {3}",kind,clipped,frames,tight);
        }
    }
    static void CheckSwimmers(Cat cat,Bitmap bitmap,StreamWriter report,bool dressed){
        string root=AppDomain.CurrentDomain.BaseDirectory;
        PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
        report.WriteLine("kind,id,hat,neck,yaw,L,T,R,B,extendL,extendT,extendR,extendB");
        int count=0;
        for(int id=PawCatalog.BuiltInCount;id<Cat.CoatCount;id++){
            var animal=AnimalBook.Get(id);
            if(animal==null||!Grove.Swimmer(animal.Guest))continue;
            count++;
            int clipped=0,frames=0,tight=0;
            Rectangle global=Rectangle.Empty;
            Margins total=new Margins();
            for(int h=0;h<=(dressed?CardWear.HeadCount:0);h++){
                PetLook look=PetLook.Original(id);
                if(h>0){
                    look.CardHead=(byte)h;
                    look.CardNeck=(byte)(1+(5*h+id)%CardWear.NeckCount);
                    look.Mark=(byte)(1+(h+id)%6);
                }
                foreach(double yaw in new[]{-.38,-.27,-.16,-.65}){
                    Rectangle first=Rectangle.Empty,bounds=Rectangle.Empty;
                    Margins outside=new Margins();
                    for(int i=0;i<24;i++){
                        double t=i*.193;
                        Frame(cat,bitmap,look,id,t,yaw,i==0?0:Math.Sin(t*3.27+h));
                        if(first.IsEmpty)first=CardRoom.TestPortraitFrame(bitmap,look,yaw);
                        Rectangle box=Ink(bitmap);
                        if(!first.Contains(box))clipped++;
                        if(cat.GestureEdgeForTest())tight++;
                        frames++;outside.Record(first,box);total.Record(first,box);
                        bounds=bounds.IsEmpty?box:Rectangle.Union(bounds,box);
                        global=global.IsEmpty?box:Rectangle.Union(global,box);
                    }
                    report.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}",animal.Guest,id,h,look.CardNeck,yaw,
                        bounds.Left,bounds.Top,bounds.Right,bounds.Bottom,outside);
                }
            }
            Console.WriteLine("{0} id={1} {2}/{3} beyond first crop. Extents {4} overflow {5}, model edges {6}",
                animal.Guest,id,clipped,frames,global,total,tight);
        }
        if(count<6)throw new InvalidOperationException("Six aquatic packs required");
    }
    static void Flourish(Cat cat,StreamWriter report,int selected){
        bool roc=selected!=0;
        int tested=0,lost=0;
        report.WriteLine("myth,state,hat,clock,angle,edge,part");
        double[] times=roc?new[]{1.43,1.79,2.03,2.27,5.96,6.10,6.19,6.26,6.31,6.37,6.44,6.84,7.05,
            7.25,10.92,11.21,11.49,11.57,11.62,11.71,11.88,12.16}:new[]{1.41,1.85,2.19,6.15,6.33,
            6.84,10.93,11.36,11.60,12.21,15.98,16.37};
        if(selected==CardMyths.CloudWhale)
            times=new[]{1.63,1.78,2.15,6.24,6.41,6.66,10.86,11.32,11.58,12.16,15.93,16.05,
                16.18,16.29,16.37,16.45,16.52,16.66,20.76,21.29,21.54,26.2};
        int steps=roc?36:12;
        for(int n=1;n<=CardMyths.Count;n++){
            if(selected>0&&n!=selected)continue;
            var v=CardMyths.Look(n);
            int id=CardMyths.BaseId(n);
            var a=AnimalBook.Get(id);
            foreach(int cap in roc?new[]{0,8,15,28,30,32,34,103}:new[]{0,8,30,32,103})
            foreach(string state in new[]{"idle","sit","lieDown"})
            foreach(double time in times)for(int j=0;j<steps;j++){
                double age=.33+Ease.Fraction(time*.8);
                var p=state=="idle"?Moves.Idle(age):Moves.Sit(age,false);
                if(state=="lieDown")p=Posture.Mix(p,Moves.Settle(.3),.19);
                if(a!=null)AnimalMotion.Expression(a,ref p,state,age);
                p.yaw+=Math.PI*2*j/steps;
                v.CardHead=cap<100?(byte)cap:(byte)0;
                v.Hat=cap==103?HatType.Knit:HatType.None;
                v.CardNeck=(byte)(1+(cap+n+j)%CardWear.NeckCount);
                cat.Preview=v;cat.CardSeconds=-1;cat.CardReduced=false;
                // Enter the first frame of a descent from a full display.
                cat.CardState=state=="lieDown"?"sit":state;
                int edge=cat.HighJump(id,p,time);
                tested++;
                if(edge==0)continue;
                lost++;
                report.WriteLine("{0},{1},{2},{3:F2},{4:F2},{5},{6}",n,state,cap,time,p.yaw,edge,cat.ApexPart);
            }
            report.Flush();
        }
        Console.WriteLine("{0} natural poses, {1} edge contacts",tested,lost);
        if(lost!=0)Environment.ExitCode=1;
    }
    static void Jump(Cat cat,StreamWriter report,string[] args){
        int select=Array.IndexOf(args,"--scope"),range=Array.IndexOf(args,"--range");
        string scope=select>0?args[select+1]:"";
        bool deep=Array.IndexOf(args,"--deep")>0,full=Array.IndexOf(args,"--full")>0;
        bool measure=Array.IndexOf(args,"--measure")>0,legacy=Array.IndexOf(args,"--legacy")>0;
        double[] phases=deep?new[]{.401,.445,.481,.517,.551,.587,.629}:new[]{.445,.517,.587};
        int tested=0,clipped=0,arcs=0;
        report.WriteLine("kind,n,id,hat,yaw,phase,edges,part,safe");
        foreach(var kind in new[]{RewardKind.Myth,RewardKind.Home,RewardKind.Tide,RewardKind.Pet}){
            if(scope!=""&&scope!=kind.ToString())continue;
            if(kind==RewardKind.Pet)
                PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            int total=kind==RewardKind.Pet?Cat.CoatCount:Rewards.Count(kind);
            for(int n=1;n<=total;n++){
                if(range>0&&(n<int.Parse(args[range+1])||n>int.Parse(args[range+2])))continue;
                int id=kind==RewardKind.Pet?n-1:Rewards.BaseId(kind,n);
                var v=kind==RewardKind.Pet?PetLook.Original(id):kind==RewardKind.Myth?CardMyths.Look(n):
                    kind==RewardKind.Home?CardHome.Look(n):CardTide.Look(n);
                var spec=AnimalBook.Get(id);
                int k=0;
                for(int index=0;index<=CardWear.HeadCount+4;index++){
                    int hat=index>CardWear.HeadCount?100+index-CardWear.HeadCount:index;
                    if(legacy&&hat>0&&hat<=100)continue;
                    if(!legacy&&!full&&hat!=0&&hat!=8&&hat!=28&&hat!=30&&hat!=32&&hat!=34)continue;
                    v.CardHead=hat>100?(byte)0:(byte)hat;
                    v.Hat=hat>100?(HatType)(hat-100):HatType.None;
                    v.CardNeck=(byte)(1+(n+hat*7)%CardWear.NeckCount);
                    foreach(double phase in phases)for(int a=0;a<12;a++){
                        double age=phase*.66,clock=1.42+1.25*a+phase;
                        if(deep&&phase!=.445&&phase!=.517&&phase!=.587)clock+=phase*23.67;
                        var p=Moves.Pounce(phase,52);
                        if(spec!=null)AnimalMotion.Expression(spec,ref p,"pounce",age,phase);
                        if(AnimalBook.Rig(id)==Cat.RedPanda)PandaMotion.AtRest(ref p,"pounce",age,false);
                        p.yaw+=Math.PI*a/6;
                        cat.Preview=v;cat.CardState="pounce";cat.CardSeconds=-1;cat.CardReduced=false;
                        tested++;
                        int edge=cat.HighJump(id,p,clock);
                        if(phase==phases[0]&&a==0){cat.CheckJumpArc();arcs++;}
                        if(edge==0)continue;
                        k++;clipped++;
                        int part=cat.ApexPart;
                        if(measure)do{
                            p.offset.y-=2;
                        }while(p.offset.y>9&&cat.HighJump(id,p,clock)!=0);
                        report.WriteLine("{0},{1},{2},{3},{4:f3},{5:f3},{6},{7},{8:f1}",kind,n,id,hat,p.yaw,phase,edge,part,p.offset.y);
                    }
                }
                if(k>0)Console.WriteLine("{0} {1} rig {2} / {3} high jumps",kind,n,id,k);
                report.Flush();
            }
            Console.WriteLine("Cumulative {0} / {1} jump contacts, {2} continuous arcs",clipped,tested,arcs);
        }
        if(!measure&&clipped!=0)Environment.ExitCode=1;
    }
    static void Main(string[] args){
        bool dressed=Array.IndexOf(args,"--dressed")>0;
        int runs=dressed?CardWear.HeadCount:Array.IndexOf(args,"--quick")>0?1:2;
        using(var report=new StreamWriter(args[0]))
        using(var cat=new Cat(2))
        using(var bitmap=new Bitmap(420,420,PixelFormat.Format32bppPArgb)){
            if(Array.IndexOf(args,"--hatband")>0){
                report.WriteLine("actor,hat,peak");
                foreach(int k in new[]{0,16,18,20,23,101,105,114,127,136,220,223,224,238,302,328}){
                    int id=k>=300?CardTide.BaseId(k-300):k>=200?CardHome.BaseId(k-200):k>=100?CardMyths.BaseId(k-100):k;
                    var look=k>=300?CardTide.Look(k-300):k>=200?CardHome.Look(k-200):k>=100?CardMyths.Look(k-100):PetLook.Original(k);
                    for(int hat=0;hat<=CardWear.HeadCount;hat++){
                        look.CardHead=(byte)hat;
                        double peak=52;
                        for(int i=0;i<12;i++){
                            var pose=Moves.Pounce(.517,15);
                            var a=AnimalBook.Get(id);if(a!=null)AnimalMotion.Expression(a,ref pose,"pounce",.34,.517);
                            pose.yaw+=Math.PI*i/6;
                            cat.Preview=look;cat.CardState="pounce";cat.HighJump(id,pose,1.32+i*1.41);
                            peak=Math.Min(peak,cat.ApexBudget());
                        }
                        report.WriteLine("{0},{1},{2:f1}",k,hat,peak);
                    }
                    report.Flush();
                }
                return;
            }
            if(Array.IndexOf(args,"--jump")>0){
                Jump(cat,report,args);return;
            }
            if(Array.IndexOf(args,"--flourish")>0){
                Flourish(cat,report,Array.IndexOf(args,"--roc")>0?CardMyths.KunPeng:
                    Array.IndexOf(args,"--whale")>0?CardMyths.CloudWhale:0);return;
            }
            if(Array.IndexOf(args,"--auras")>0){CheckAuras(cat,bitmap,report,dressed);return;}
            if(Array.IndexOf(args,"--swimmers")>0){CheckSwimmers(cat,bitmap,report,dressed);return;}
            if(Array.IndexOf(args,"--tricks")>0){
                CheckTricks(cat,bitmap,report,Array.IndexOf(args,"--hops")>0?12:Array.IndexOf(args,"--rings")>0?20:0,
                    Array.IndexOf(args,"--towers")>0);
                return;
            }
            report.WriteLine("kind,n,id,L,T,R,B,extendL,extendT,extendR,extendB");
            foreach(var k in new[]{RewardKind.Myth,RewardKind.Home,RewardKind.Tide,RewardKind.Pet}){
                if(k==RewardKind.Pet&&Array.IndexOf(args,"--new")>0)continue;
                if(k!=RewardKind.Myth&&Array.IndexOf(args,"--myths")>0)continue;
                Check(cat,bitmap,report,k,runs,dressed);
            }
        }
    }
}

internal sealed partial class Cat
{
    internal int ApexPart;
    // Check the exact applied mapping after Solve has selected the rig
    // and outfit, independent of camera angle and species pose changes.
    internal void CheckJumpArc(){
        Posture saved=p;
        double last=0,slope=1;
        for(int i=0;i<=520;i++){
            double lift=i*.1;
            p.offset.y=lift;CardJump();
            double next=p.offset.y,rate=(next-last)*10;
            if(next<0||next>lift+.000001||p.offset.x!=saved.offset.x||p.offset.z!=saved.offset.z||
                i>0&&(rate<=0||rate>1.000001||Math.Abs(rate-slope)>.04)||
                i==1&&Math.Abs(rate-1)>.001)
                throw new InvalidOperationException("Discontinuous jump "+cardId+"/"+look.CardHead+" at "+lift);
            last=next;if(i!=0)slope=rate;
        }
        p=saved;
    }
    internal double ApexBudget(){
        int i=0;
        while(i<parts.Length&&parts[i]==0)i++;
        return 15+(i/w-radius-1)/(double)samples;
    }
    internal int HighJump(int id,Posture pose,double clock){
        p=pose;coat=id;beat=clock;Clear();Solve();Palette();Build();
        // This mask-only pass bypasses Paint, which would normally save
        // the dirty rectangle for the next frame.
        dirtyX0=xMin;dirtyX1=xMax;dirtyY0=yMin;dirtyY1=yMax;
        ApexPart=0;
        if(!GestureEdgeForTest())return 0;
        int d=radius+1,edge=0;
        for(int x=d;x<w-d;x++){
            if(parts[d*w+x]!=0){edge|=1;ApexPart=parts[d*w+x];}
            if(parts[(h-d-1)*w+x]!=0)edge|=2;
        }
        for(int y=d;y<h-d;y++){
            if(parts[y*w+d]!=0)edge|=4;
            if(parts[(y+1)*w-d-1]!=0)edge|=8;
        }
        return edge;
    }
    internal bool GestureEdgeForTest(){
        int gap=radius+1;
        for(int y=gap;y<h-gap;y++)if(parts[y*w+gap]!=0||parts[(y+1)*w-1-gap]!=0)return true;
        for(int x=gap;x<w-gap;x++)if(parts[w*gap+x]!=0||parts[(h-1-gap)*w+x]!=0)return true;
        return false;
    }
}
#endif
