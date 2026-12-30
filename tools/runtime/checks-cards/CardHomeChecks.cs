#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Pocket;

internal sealed partial class Cat
{
    internal int LowestHomePart;
    internal int[] HomeSnapshot(){return (int[])pixels.Clone();}
    internal int ChangedHome(int[] reference){
        int changed=0;
        for(int i=0;i<reference.Length;i++)if(pixels[i]!=reference[i])changed++;
        return changed;
    }
    internal void HomeTest(out int area,out int eyes,out int hat,out int collar,out bool edge,out double floor){
        area=eyes=hat=collar=0;edge=false;floor=200;
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int id=parts[i];
            if(id==0)continue;
            if(id==HmEye||id==HmSpark)eyes++;
            if(id>=HBase&&id<=HGlow||id>=HatCloth&&id<=HatLight||id==HatDark)hat++;
            if(id>=NBase&&id<=NGlow||id>=Cloth&&id<=Charm||id==NeckDark)collar++;
            if(x<=radius+1||x>=w-radius-2||y<=radius+1||y>=h-radius-2)edge=true;
            double hgt=new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up)-p.offset.y;
            if(hgt<floor){floor=hgt;LowestHomePart=id;}
            area++;
        }
    }
}

internal static class CardHomeChecks
{
    static string output;
    static Color Ink(int c){return Color.FromArgb(c|unchecked((int)0xff000000));}
    static void Ensure(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
    static Posture Pose(int id,int state,double t,double angle){
        var spec=AnimalBook.Get(id);
        Posture p;string action;
        if(state==0){action="sit";p=Moves.Sit(t,false);}
        else if(state==1){action="idle";p=Moves.Idle(t);}
        else if(state==2){
            action="run";double len=spec==null?100:spec.Dash;
            p=Moves.Locomotion(1,t,len);
            if(spec!=null)AnimalMotion.Travel(spec,ref p,t,1,len);
        }else if(state==4){action="pounce";p=Moves.Pounce(t,30);}
        else if(state==5){action="spinFall";p=Moves.Stumble(t);}
        else{action="sleep";p=Moves.Sleep(t);}
        if(spec!=null)AnimalMotion.Expression(spec,ref p,action,state==4?t*.64:t,state==4?t:0);
        p.yaw=angle;return p;
    }
    static void Draw(Cat model,Graphics g,int value,int state,double angle,double t,float x,float y,float zoom,int hat,int neck){
        int id=CardHome.BaseId(value);
        var saved=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(zoom,zoom);
        var v=CardHome.Look(value);
        Rewards.Wear(ref v,RewardKind.Head,hat);Rewards.Wear(ref v,RewardKind.Neck,neck);
        model.Preview=v;model.CardState=state==0?"sit":state==1?"idle":state==2?"run":state==3?"sleep":state==4?"pounce":"spinFall";
        model.Draw(g,id,Pose(id,state,t,angle),t);
        g.Restore(saved);
    }
    static void Sheet(int start,int end,bool wardrobe){
        const int w=220,h=179,caption=129;
        string[] columns=wardrobe?new[]{"原生配饰","日常","金色","红色","神话","典藏"}:new[]{"坐姿","倾听","侧面","背面","跑动","睡姿"};
        int[] states={0,0,1,1,2,3};
        double[] angles={-.38,-.06,-1.42,2.69,.83,-.53};
        double[] times={.08,1.06,.79,.58,.15,1.84};
        int[] hats={101,1,5,6,8,10},necks={103,2,3,6,7,8};
        using(var b=new Bitmap(caption+w*6,h*(end-start+1)+55))
        using(var g=Graphics.FromImage(b))
        using(var cat=new Cat(3))
        using(var font=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var sub=new Font("Microsoft YaHei UI",13,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x403345)))
        using(var stripe=new SolidBrush(Ink(0xffefde)))
        using(var gray=new SolidBrush(Ink(0x826069))){
            PenKit.Quality(g);g.Clear(Ink(0xfffbf5));
            for(int j=0;j<6;j++)g.DrawString(columns[j],font,ink,caption+w*j+w/2-24,17);
            for(int n=start;n<=end;n++){
                int y=(n-start)*h+48;
                if((n-start)%2==0)g.FillRectangle(stripe,0,y,b.Width,h);
                g.DrawString(CardHome.Name(n),font,ink,12,y+62);
                g.DrawString(n.ToString("00")+"   "+Rewards.Grades[Rewards.Rank(RewardKind.Home,n)],sub,gray,12,y+89);
                for(int j=0;j<6;j++){
                    Draw(cat,g,n,wardrobe?0:states[j],wardrobe?-.39:angles[j],
                        wardrobe?.11:times[j],caption+w*j+w/2,y+146,j==2&&!wardrobe?1.26f:1.35f,
                        wardrobe?hats[j]:0,wardrobe?necks[j]:0);
                }
            }
            string file=(start==1?"dogs":start==9?"mammals":start==17?"field":start==25?"breeds":start==31?"wild":"wood")+(wardrobe?"-wear":"-views");
            b.Save(Path.Combine(output,file+".png"),ImageFormat.Png);
        }
    }
    static void CheckMotion(){
        using(var b=new Bitmap(320,300))
        using(var g=Graphics.FromImage(b))
        using(var cat=new Cat(2)){
            g.TranslateTransform(160,199);
            for(int n=1;n<=CardHome.Count;n++){
                int id=CardHome.BaseId(n);
                var pose=Pose(id,0,.43,-.38);
                cat.Preview=CardHome.Look(n);cat.CardState="sit";
                cat.CardReduced=false;
                cat.Draw(g,id,pose,.12);
                var reference=cat.HomeSnapshot();
                cat.Draw(g,id,pose,1.11);
                Ensure(cat.ChangedHome(reference)>15,"missing signature gesture "+n);
                cat.CardReduced=true;
                cat.Draw(g,id,pose,.12);
                reference=cat.HomeSnapshot();
                cat.Draw(g,id,pose,1.11);
                Ensure(cat.ChangedHome(reference)==0,"moving detail in reduced mode "+n);
            }
        }
        Console.WriteLine("Verified each signature pose moves and freezes with reduced motion.");
    }
    static Posture ActionPose(int id,int key,double u,out string state){
        var spec=AnimalBook.Get(id);
        double age;Posture p;
        switch(key){
            case 0:state="wash";age=u*2.45;p=Moves.Wash(u);break;
            case 1:state="knead";age=u*2.65;p=Moves.Knead(u);break;
            case 2:state="pounce";age=u*.64;p=Moves.Pounce(u,30);break;
            case 8:state="purr360";age=u*2.6;p=Moves.Purr(u);break;
            default:state="sit";age=u*1.1;p=Moves.Sit(age,false);break;
        }
        if(spec!=null)AnimalMotion.Expression(spec,ref p,state,age,key==2?u:0);
        if(key==3)AnimalMotion.Reply(spec,ref p,age,1);
        if(key==12){
            int hand=1+(int)(u*3)%2;
            double clock=Ease.Fraction(u*3)*.8;
            var prior=p;
            Moves.Swat(ref p,hand,clock,-.54,0);
            if(spec!=null&&AnimalMotion.UsesOwnStrike(spec))AnimalMotion.Swipe(spec,ref p,prior,hand,clock);
        }
        p.yaw-=.54;return p;
    }
    // Contact sheets pair the six quick labels with the same pose functions
    // used by Kitten. Key 12 samples alternating paw strikes.
    static void CheckActions(){
        int[] keys={0,1,2,3,8,12},sample={5,6,7,6,9,6};
        const int width=182,height=196,left=128;
        int frames=0,overrides=0;
        Ensure(CardHome.ActionName(0,1)==null&&CardHome.ActionName(CardHome.Count+1,3)==null&&
               CardHome.ActionName(CardHome.Glider,-1)==null,"invalid action name");
        using(var cat=new Cat(1))
        using(var b=new Bitmap(left+width*6,height*6))
        using(var g=Graphics.FromImage(b))
        using(var font=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var tag=new Font("Microsoft YaHei UI",14,GraphicsUnit.Pixel))
        using(var middle=new StringFormat{Alignment=StringAlignment.Center})
        using(var dark=new SolidBrush(Ink(0x382641)))
        using(var green=new SolidBrush(Ink(0x136956)))
        using(var stripe=new SolidBrush(Ink(0xd9f3e7))){
            PenKit.Quality(g);
            for(int n=1;n<=CardHome.Count;n++){
                int id=CardHome.BaseId(n),y=height*((n-1)%6);
                if(y==0)g.Clear(Ink(0xfff9f1));
                if(n%2==0)g.FillRectangle(stripe,0,y,b.Width,height);
                g.DrawString(CardHome.Name(n),font,dark,13,y+91);
                cat.Preview=CardHome.Look(n);
                for(int j=0;j<keys.Length;j++){
                    int key=keys[j],x=left+width*j+width/2;
                    string label=CardHome.ActionName(n,key);
                    if(label!=null)overrides++;
                    string text=label??PartnerTitles.Action(id,key,0);
                    Ensure(!string.IsNullOrEmpty(text)&&text.Length<=5&&!text.Contains("浣熊"),n+" / "+key+" label");
                    g.DrawString(text,tag,label==null?dark:green,x,y+169,middle);
                    for(int i=0;i<16;i++){
                        double u=(i+.38)/16;
                        string action;
                        Posture p=ActionPose(id,key,u,out action);
                        cat.CardState=action;
                        var save=g.Save();
                        if(i==sample[j])g.TranslateTransform(x,y+144);
                        else g.TranslateTransform(-250,0);
                        cat.Draw(g,id,p,u*2);
                        g.Restore(save);
                        int area,eyes,h,c;bool edge;double floor;
                        cat.HomeTest(out area,out eyes,out h,out c,out edge,out floor);
                        Ensure(!edge&&area>625,"empty or cropped action "+n+" / "+key+" / "+i);
                        frames++;
                    }
                }
                if(n%6==0||n==CardHome.Count)
                    b.Save(Path.Combine(output,"actions-"+(n-(n-1)%6).ToString("00")+".png"),ImageFormat.Png);
            }
        }
        Console.WriteLine("Quick actions: {0} names ({1} overrides), {2} poses, 0 clipped.",CardHome.Count*6,overrides,frames);
    }
    // Use the desktop DIB path and the actual role's scale at 96 dpi. Do not
    // resize the resulting bitmap when laying out the contact sheet.
    static void DesktopSheet(bool wardrobe){
        const int side=260,columns=6,w=198,h=185;
        int rows=(CardHome.Count+columns-1)/columns;
        IntPtr buffer=Marshal.AllocHGlobal(side*side*4);
        try{
            using(var frame=new Bitmap(side,side,side*4,PixelFormat.Format32bppPArgb,buffer))
            using(var canvas=Graphics.FromImage(frame))
            using(var b=new Bitmap(columns*w,h*rows+44))
            using(var g=Graphics.FromImage(b))
            using(var cat=new Cat(2))
            using(var font=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
            using(var center=new StringFormat{Alignment=StringAlignment.Center})
            using(var light=new SolidBrush(Ink(0xfff8e9)))
            using(var dark=new SolidBrush(Ink(0x36334a))){
                PenKit.Quality(canvas);PenKit.Quality(g);g.Clear(Ink(0x36334a));
                string title=wardrobe?"穿戴 · 小号与经典小号":"原貌 · 中号";
                g.DrawString("桌面原始尺寸   /   "+title+"   /   96 dpi",font,light,17,10);
                for(int n=1;n<=CardHome.Count;n++){
                    int col=(n-1)%columns,row=(n-1)/columns;
                    int x=col*w,y=44+row*h;
                    bool day=(row+col)%2==0;
                    g.FillRectangle(day?light:dark,x,y,w,h);
                    int id=CardHome.BaseId(n);var role=Partner.New(Partner.Cat,id);
                    var look=CardHome.Look(n);
                    if(wardrobe){
                        role.Size=0;
                        Rewards.Wear(ref look,RewardKind.Head,1+(n+9)%CardWear.HeadCount);
                        Rewards.Wear(ref look,RewardKind.Neck,1+(n+7)%CardWear.NeckCount);
                    }
                    cat.Preview=look;
                    canvas.ResetTransform();canvas.Clear(Color.Transparent);canvas.Flush();
                    cat.DrawDirect(buffer,side,canvas,130,179,role.CatScale,id,Pose(id,0,.08,-.37),.08);
                    canvas.Flush();
                    g.DrawImageUnscaled(frame,x+(wardrobe?62:99)-130,y+135-179);
                    if(wardrobe){
                        canvas.ResetTransform();canvas.Clear(Color.Transparent);canvas.Flush();
                        cat.DrawDirect(buffer,side,canvas,130,179,role.ClassicScale,id,Pose(id,1,.51,-1.37),.51);
                        canvas.Flush();g.DrawImageUnscaled(frame,x+145-130,y+135-179);
                    }
                    g.DrawString(n.ToString("00")+"  "+CardHome.Name(n),font,day?dark:light,x+w/2,y+150,center);
                }
                b.Save(Path.Combine(output,wardrobe?"desktop-small.png":"desktop.png"),ImageFormat.Png);
            }
        }finally{Marshal.FreeHGlobal(buffer);}
    }
    static int Gear(int k,int count){
        return k<=count?k:k<=count+4?k-count+100:0;
    }
    static void AllGear(){
        int looks=0,errors=0;
        using(var b=new Bitmap(210,198))
        using(var g=Graphics.FromImage(b))
        using(var cat=new Cat(1))
        using(var log=new StreamWriter(Path.Combine(output,"wardrobe-issues.csv"))){
            log.WriteLine("pet,hat,neck,eyes,headPixels,neckPixels,border,floor");
            for(int n=1;n<=CardHome.Count;n++)
            for(int i=0;i<=CardWear.HeadCount+4;i++)
            for(int j=0;j<=CardWear.NeckCount+4;j++){
                int hat=Gear(i,CardWear.HeadCount),neck=Gear(j,CardWear.NeckCount);
                Draw(cat,g,n,0,-.38,.08,105,139,1,hat,neck);
                int area,eyes,h,c;bool edge;double floor;
                cat.HomeTest(out area,out eyes,out h,out c,out edge,out floor);
                if(eyes<9 || hat!=0&&h==0 || neck!=0&&c==0 || edge || floor< -1.15){
                    log.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7:F3}",n,hat,neck,eyes,h,c,edge,floor);
                    errors++;
                }
                looks++;
            }
        }
        Console.WriteLine("All companion outfits: "+looks+" combinations, "+errors+" rendering issues");
        Ensure(errors==0,"see wardrobe-issues.csv");
    }
    static void GesturesWithGear(){
        int total=0,errors=0;
        using(var b=new Bitmap(210,198))
        using(var g=Graphics.FromImage(b))
        using(var cat=new Cat(1))
        using(var log=new StreamWriter(Path.Combine(output,"gesture-gear.csv"))){
            log.WriteLine("pet,time,pose,hat,neck,baseline,eyes,headPixels,neckPixels,border,floor");
            for(int n=1;n<=CardHome.Count;n++){
                for(int step=0;step<4;step++){
                    double time=step<2?.68:1.34;
                    double yaw=step%2==0?-.32:.32;
                    int pose=step%2;
                    int area,eyes,h,c,open;bool edge;double floor;
                    Draw(cat,g,n,pose,yaw,time,105,139,1,0,0);
                    cat.HomeTest(out area,out open,out h,out c,out edge,out floor);
                    for(int i=1;i<=Math.Max(CardWear.HeadCount,CardWear.NeckCount)+4;i++){
                        int hat=Gear(1+(i-1)%(CardWear.HeadCount+4),CardWear.HeadCount);
                        int neck=Gear(1+(i+step*5-1)%(CardWear.NeckCount+4),CardWear.NeckCount);
                        Draw(cat,g,n,pose,yaw,time,105,139,1,hat,neck);
                        cat.HomeTest(out area,out eyes,out h,out c,out edge,out floor);
                        // Compare against the same motion phase unadorned:
                        // a happy blink or a yawning paw is not an occlusion.
                        if(open>12&&eyes<open*.65 || h==0 || c==0 || edge || floor< -1.15){
                            log.WriteLine("{0},{1:F2},{2},{3},{4},{5},{6},{7},{8},{9},{10:F3}",
                                n,time,pose,hat,neck,open,eyes,h,c,edge,floor);
                            errors++;
                        }
                        total++;
                    }
                }
            }
        }
        Console.WriteLine("Dressed signature poses: "+total+" checks, "+errors+" occlusions or spills");
        Ensure(errors==0,"see gesture-gear.csv");
    }
    static void Exercise(){
        int total=0,hidden=0,edgeCount=0,below=0,lostEye=0;
        double low=0;
        using(var b=new Bitmap(210,198))
        using(var g=Graphics.FromImage(b))
        using(var cat=new Cat(1))
        using(var csv=new StreamWriter(Path.Combine(output,"body-checks.csv"),false,new System.Text.UTF8Encoding(true))){
            csv.WriteLine("pet,state,yaw,time,head,neck,area,eyes,hat,collar,edge,floor,lowpart");
            for(int n=1;n<=CardHome.Count;n++){
                int gear=Math.Max(CardWear.HeadCount,CardWear.NeckCount)+5;
                for(int j=0;j<7;j++)for(int k=0;k<(j==6?gear:16);k++){
                    int type=j%6;
                    int hat=j==6?Gear(k,CardWear.HeadCount):k%5==0?0:(k+n)%CardWear.HeadCount+1;
                    int neck=j==6?Gear(k,CardWear.NeckCount):k%5==0?0:(k+n)%CardWear.NeckCount+1;
                    double yaw=j==6?-.38:Ease.Tau*k/16;
                    double t=j==6?.08:(k+.15)/16;
                    Draw(cat,g,n,type,yaw,t,105,139,1,hat,neck);
                    int area,eyes,h,c;bool edge;double floor;
                    cat.HomeTest(out area,out eyes,out h,out c,out edge,out floor);
                    Ensure(area>625,"empty body "+n+" "+j);
                    if(edge)edgeCount++;
                    if(j==6){
                        if(eyes<9)lostEye++;
                        if(hat!=0&&h==0||neck!=0&&c==0)hidden++;
                    }
                    if(floor<-1.15)below++;
                    low=Math.Min(low,floor);
                    total++;
                    csv.WriteLine("{0},{1},{2:F3},{3:F3},{4},{5},{6},{7},{8},{9},{10},{11:F3},{12}",
                        n,j,yaw,t,hat,neck,area,eyes,h,c,edge,floor,cat.LowestHomePart);
                }
            }
        }
        Console.WriteLine("Rendered {0} poses, {1} missing wear, {2} covered faces, {3} clipped, {4} below floor, minimum {5:F2}",total,hidden,lostEye,edgeCount,below,low);
        Ensure(hidden==0&&lostEye==0&&edgeCount==0&&below==0,"see body-checks.csv");
    }
    [STAThread] static int Main(string[] args){
        try{
            string root=AppDomain.CurrentDomain.BaseDirectory;
            output=args.Length==0?Path.Combine(root,"home"):args[0];
            Directory.CreateDirectory(output);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            var unique=new HashSet<string>();
            var catalog=CardSeries.Extras().FindAll(e=>e.Kind==RewardKind.Home);
            Ensure(catalog.Count==CardHome.Count,"mismatched number of companion rewards");
            for(int n=1;n<=CardHome.Count;n++){
                int id=CardHome.BaseId(n);PetLook copy;var original=CardHome.Look(n);
                Ensure(id>=0&&id<AnimalBook.Builtins&&unique.Add(CardHome.Name(n)),n+" invalid id");
                var entry=catalog.Find(e=>e.Style==n);
                Ensure(entry!=null&&entry.Id==id&&entry.Title==CardHome.Name(n)&&entry.Edition==Rewards.Rank(RewardKind.Home,n)&&entry.Edition>=CardHome.Tier(n),
                       n+" missing or mislabeled card");
                var sample=entry.Sample();
                Ensure(sample.Resolve(out copy)&&copy.Buddy==n&&copy.Mark>0,n+" wrong sample");
                copy.Mark=0;
                Ensure(copy.Equals(original),n+" cosmetic difference between card and actual companion");
                Ensure(PetLook.Read(id,original.Pack(),out copy)&&copy.Equals(original)&&copy.Buddy==n,n+" invalid look");
                Ensure(Rewards.ValidLook(id,copy)&&!Rewards.Supports(RewardKind.Coat,2,id,copy),n+" incompatible coat");
                copy.CardCoat=2;
                Ensure(!Rewards.ValidLook(id,copy),n+" incompatible look accepted");
            }
            for(int n=1;n<=CardHome.Count;n+=n<25?8:6){
                int end=Math.Min(n+(n<25?7:5),CardHome.Count);
                Sheet(n,end,false);
                Sheet(n,end,true);
            }
            Console.WriteLine("Verified "+unique.Count+" distinct buddies and persistent looks.");
            if(Array.IndexOf(args,"--all")>=0){DesktopSheet(false);DesktopSheet(true);Exercise();CheckMotion();}
            if(Array.IndexOf(args,"--actions")>=0)CheckActions();
            if(Array.IndexOf(args,"--gestures")>=0)GesturesWithGear();
            if(Array.IndexOf(args,"--all-gear")>=0)AllGear();
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{CardWear.ReleasePreview();}
    }
}
#endif
