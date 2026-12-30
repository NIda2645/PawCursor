#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using Pocket;
internal static class CardTideChecks
{
    static void Check(bool ok,string what){if(!ok)throw new InvalidOperationException(what);}
    [STAThread] static int Main(string[] args){
        try{
            string dest=Path.GetFullPath(args[0]);
            Directory.CreateDirectory(dest);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dest,Guid.NewGuid().ToString("N")));
            string flag=args.Length>1?args[1]:"";
            bool sea=flag.Contains("sea");
            int first=flag.Contains("micro")?37:flag.Contains("lagoon")?31:flag.Contains("fossil")?25:flag.Contains("coast")?17:sea?9:1;
            int[] keys={0,1,2,3,8,12};
            for(int v=1;v<=CardTide.Count;v++)foreach(int key in keys){
                string label=CardTide.ActionName(v,key);
                Check(!string.IsNullOrEmpty(label)&&label.Length<=6,"action "+v+"/"+key);
            }
            Check(CardTide.ActionName(0,0)==null&&CardTide.ActionName(1,11)==null,"invalid action");
            Sheet(dest,first);
            if(flag.Contains("fit"))OutfitsCheck(dest);
            if(flag.Contains("cards"))CardFrames(dest);
            if(flag.Contains("sweep"))Sweep(first);
            if(flag.Contains("film"))Reel(dest,first);
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
    static Posture Pose(int id,string action,double t){
        if(action=="sit"){
            Posture p=Moves.Sit(t,false);
            AnimalMotion.Expression(AnimalBook.Get(id),ref p,"sit",t);
            return p;
        }
        return CardFlairs.PreviewPose(action=="run"?8:action=="meow"?6:action=="sleep"?3:5,id,t,false);
    }
    static unsafe Rectangle Ink(Bitmap b){
        int left=b.Width,top=b.Height,right=0,bt=0;
        var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,b.PixelFormat);
        try{
            for(int y=0;y<b.Height;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=0;x<b.Width;x++)if(row[x]>>24>70){
                    left=Math.Min(left,x);top=Math.Min(top,y);right=Math.Max(x,right);bt=Math.Max(bt,y);
                }
            }
        }finally{b.UnlockBits(data);}
        return left>=b.Width?Rectangle.Empty:Rectangle.FromLTRB(left,top,right+1,bt+1);
    }

    static void Sweep(int first){
        using(var cat=new Cat(2))
        using(var view=new Bitmap(420,420,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(view)){
            PenKit.Quality(g);
            g.TranslateTransform(210,306);g.ScaleTransform(2,2);
            for(int v=first;v<first+(first>=25?6:8);v++){
                int id=CardTide.BaseId(v);
                cat.Preview=CardTide.Look(v);
                Rectangle travel=Rectangle.Empty,other=Rectangle.Empty;
                for(int k=0;k<100;k++){
                    string act=k<48?"run":k<64?"sleep":k<77?"meow":"spinFall";
                    double t=k<48?(k%16)/(16.0*2.7):k<77?(k%13)/7.15:(k-77)*3.6/23;
                    var p=Pose(id,act,t);
                    p.yaw+=k<16?0:k<32?-.46:k<48?1.47:(k%2==0?.94:-.36);
                    cat.CardState=act;
                    g.Clear(Color.Transparent);
                    cat.Draw(g,id,p,t);
                    g.Flush();
                    Rectangle rect=Ink(view);
                    Check(!rect.IsEmpty,"empty "+v+" "+k);
                    if(k<48)travel=travel.IsEmpty?rect:Rectangle.Union(travel,rect);
                    else other=other.IsEmpty?rect:Rectangle.Union(other,rect);
                }
                Console.WriteLine("{0} travel [{1},{2}]-[{3},{4}] other [{5},{6}]-[{7},{8}]",
                    CardTide.Name(v),travel.Left,travel.Top,travel.Right,travel.Bottom,other.Left,other.Top,other.Right,other.Bottom);
            }
        }
    }

    static void Reel(string dest,int first){
        const int w=318,h=276;
        int cols=first>=25?3:4;
        string target=Path.Combine(dest,first==1?"flight-frames":first==9?"sea-frames":first==17?"coast-frames":first==25?"fossil-frames":first==31?"lagoon-frames":"micro-frames");
        Directory.CreateDirectory(target);
        using(var cat=new Cat(2))
        using(var b=new Bitmap(w*cols,h*2,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b))
        using(var dusk=new SolidBrush(Color.FromArgb(43,56,76)))
        using(var sky=new SolidBrush(Color.FromArgb(253,249,239)))
        using(var text=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(g);
            for(int f=0;f<180;f++){
                double t=f/30.0;
                for(int i=0;i<(first>=25?6:8);i++){
                    int v=i+first,id=CardTide.BaseId(v),x=(i%cols)*w,y=(i/cols)*h;
                    bool pale=(i%cols+i/cols)%2==0;
                    double time=t+.091*i;
                    var c=AnimalBook.Get(id);
                    double k=Ease.Window(t,.6,1.53,4.43,5.47);
                    double speed=Ease.Window(t,.82,1.94,4.23,5.21);
                    double phase=Ease.Fraction(time*1.91);
                    Posture p=Pose(id,"sit",time);
                    double length=Ease.Mix(c.Step,c.Dash,speed);
                    Posture travel=Moves.Locomotion(speed,phase,length);
                    AnimalMotion.Travel(c,ref travel,phase,speed,length);
                    p=Posture.Mix(p,travel,k);
                    p.yaw=-.72+1.96*Math.Sin(t*Math.PI/6)*Math.Cos((t-2.2)*1.06);
                    g.FillRectangle(pale?sky:dusk,x,y,w,h);
                    g.DrawString(CardTide.Name(v),text,pale?dusk:sky,x+14,y+10);
                    var saved=g.Save();
                    g.SetClip(new Rectangle(x,y,w,h),CombineMode.Intersect);
                    g.TranslateTransform(x+w*.5f,y+211);
                    g.ScaleTransform(1.62f,1.62f);
                    cat.CardState=k<.01?"sit":speed>.53?"run":"walk";
                    cat.Preview=CardTide.Look(v);
                    cat.Draw(g,id,p,time);
                    g.Restore(saved);
                }
                b.Save(Path.Combine(target,f.ToString("000")+".png"),ImageFormat.Png);
            }
        }
    }

    static void CardFrames(string dest){
        var book=new CardBook(Path.Combine(dest,Guid.NewGuid().ToString("N")),new Random(3));
        int frames=0,clipped=0;
        const int w=196,h=196;
        using(var room=new CardRoom(book,true,0))
        using(var sheet=new Bitmap(6*w,h*((CardTide.Count+5)/6),PixelFormat.Format32bppPArgb))
        using(var all=Graphics.FromImage(sheet))
        using(var stage=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(stage))
        using(var dusk=new SolidBrush(Color.FromArgb(43,56,76)))
        using(var sky=new SolidBrush(Color.FromArgb(253,249,239))){
            PenKit.Quality(g);PenKit.Quality(all);
            double[] angles={-.32,-1.36,-2.93,0};
            for(int v=1;v<=CardTide.Count;v++){
                int id=CardTide.BaseId(v);
                var look=CardTide.Look(v);
                for(int a=0;a<angles.Length;a++){
                    Rectangle total=Rectangle.Empty,frame=Rectangle.Empty;
                    for(int k=0;k<23;k++){
                        g.Clear(Color.Transparent);
                        Bitmap face=room.TideCard(g,id,look,w,angles[a],k*.21,out frame);
                        g.Flush();
                        var r=Ink(face);
                        total=total.IsEmpty?r:Rectangle.Union(total,r);frames++;
                        if(k==3&&a==0){
                            int x=(v-1)%6*w,y=(v-1)/6*h;
                            all.FillRectangle(((v-1)%6+(v-1)/6)%2==0?dusk:sky,x,y,w,h);
                            all.DrawImageUnscaled(stage,x,y);
                        }
                    }
                    if(!frame.Contains(total)){
                        Console.WriteLine("CROP "+v+" yaw "+angles[a]+" source "+total+" frame "+frame);
                        clipped++;
                    }
                }
            }
            sheet.Save(Path.Combine(dest,"07-portraits.png"),ImageFormat.Png);
        }
        Console.WriteLine("{0} moving portrait frames, {1} edge hits",frames,clipped);
        Check(clipped==0,"moving cards clipped");
    }
    static void OutfitsCheck(string dest){
        int edges=0,absent=0,wear=0,wardrobe=0;
        int w=222,h=205;
        using(var sheet=new Bitmap(6*w,h*((CardTide.Count+5)/6),PixelFormat.Format32bppPArgb))
        using(var painter=Graphics.FromImage(sheet))
        using(var cat=new Cat(2))
        using(var view=new Bitmap(420,420,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(view))
        using(var moving=new Bitmap(332,277,PixelFormat.Format32bppPArgb))
        using(var test=Graphics.FromImage(moving))
        using(var dusk=new SolidBrush(Color.FromArgb(43,56,76)))
        using(var sky=new SolidBrush(Color.FromArgb(253,249,239))){
            PenKit.Quality(g);PenKit.Quality(test);PenKit.Quality(painter);
            for(int v=1;v<=CardTide.Count;v++){
                int id=CardTide.BaseId(v);
                Check(Rewards.ValidLook(id,CardTide.Look(v)),"invalid entry "+v);
                for(int j=0;j<CardWear.HeadCount+CardWear.NeckCount;j++){
                    bool top=j<CardWear.HeadCount;
                    var look=CardTide.Look(v);
                    CardWear.Apply(ref look,top,top?j+1:j+1-CardWear.HeadCount);
                    cat.Preview=look;cat.CardState="sit";
                    var pose=Pose(id,"sit",.73);pose.yaw=-.79;
                    g.ResetTransform();g.Clear(Color.Transparent);
                    g.TranslateTransform(210,306);g.ScaleTransform(2,2);
                    cat.Draw(g,id,pose,.73);g.Flush();wear++;
                    Check(cat.TideProbe==v,"stale rig");
                    var rect=Ink(view);
                    if(rect.Left<=1||rect.Top<=2||rect.Right>=419||rect.Bottom>=419){
                        Console.WriteLine("edge "+v+" "+j+" "+rect);edges++;
                    }
                    if(cat.TideVisible(top)<4){
                        Console.WriteLine("hidden "+v+" "+(top?"head "+(j+1):"neck "+(j+1-CardWear.HeadCount)));
                        absent++;
                    }
                }
                var costume=CardTide.Look(v);
                costume.CardHead=(byte)((v-1)%CardWear.HeadCount+1);
                costume.CardNeck=(byte)((v+6)%CardWear.NeckCount+1);
                cat.Preview=costume;
                var p=Pose(id,"sit",.73);p.yaw=-.79;
                int x=(v-1)%6*w,y=(v-1)/6*h;
                painter.FillRectangle(((v-1)%6+(v-1)/6)%2==0?dusk:sky,x,y,w,h);
                var s=painter.Save();
                painter.SetClip(new Rectangle(x,y,w,h),CombineMode.Intersect);
                painter.TranslateTransform(x+w*.5f,y+161);
                painter.ScaleTransform(1.25f,1.25f);
                cat.Draw(painter,id,p,.73);painter.Restore(s);
                costume.CardTrail=8;
                for(int k=0;k<45;k++){
                    test.Clear(Color.Transparent);
                    CardTrailPreview.Walk(test,new RectangleF(0,0,332,277),cat,id,costume,k/11.0,false);
                    test.Flush();
                    Rectangle rect=Ink(moving);
                    Check(!rect.IsEmpty,"empty movement "+v);
                    if(rect.Left==0||rect.Right==332||rect.Top==0||rect.Bottom==277){
                        Console.WriteLine("moving edge "+v+" "+k+" "+rect);
                        edges++;
                    }
                    wardrobe++;
                }
            }
            sheet.Save(Path.Combine(dest,"04-outfits.png"),ImageFormat.Png);
            cat.Preview=null;g.Clear(Color.Transparent);
            cat.Draw(g,1,Moves.Sit(.58,false),.58);
            Check(cat.TideProbe==0,"ordinary pet retained prior model");
        }
        Console.WriteLine("{0} wearable previews, {1} walking frames, {2} hidden, {3} edges",wear,wardrobe,absent,edges);
        Check(absent==0&&edges==0,"outfit or walking stage crop");
    }
    static void Sheet(string dest,int first){
        int width=234,height=191;
        using(var cat=new Cat(2))
        using(var b=new Bitmap(131+5*width,(first>=25?6:8)*height,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b))
        using(var dusk=new SolidBrush(Color.FromArgb(43,56,76)))
        using(var sky=new SolidBrush(Color.FromArgb(253,249,239)))
        using(var text=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(g);g.Clear(Color.FromArgb(31,39,60));
            for(int i=0;i<(first>=25?6:8);i++){
                int v=i+first,id=CardTide.BaseId(v);
                Check(id>=0&&id<Cat.CoatCount&&CardTide.Look(v).Buddy==100+v,"base");
                g.DrawString(CardTide.Name(v),text,sky,5,i*height+79);
                string[] actions={"sit","sit","run","run","sleep"};
                double[] angles={-.79,1.29,.12,-1.08,-.4};
                double[] clock={.68,1.8,.57,.482,1.3};
                for(int j=0;j<5;j++){
                    int x=131+width*j,y=height*i;
                    g.FillRectangle((i+j)%2==0?dusk:sky,x,y,width,height);
                    var saved=g.Save();
                    g.SetClip(new Rectangle(x,y,width,height),CombineMode.Intersect);
                    g.TranslateTransform(x+width*.5f,y+height*.75f);
                    float scale=j==2||j==3?1.21f:v==CardTide.Sunfish?1.31f:1.42f;g.ScaleTransform(scale,scale);
                    var p=Pose(id,actions[j],clock[j]);
                    p.yaw+=angles[j];
                    cat.CardState=actions[j];cat.Preview=CardTide.Look(v);cat.CardReduced=false;
                    cat.Draw(g,id,p,clock[j]);
                    g.Restore(saved);
                }
            }
            var path=Path.Combine(dest,first==1?"01-flight.png":first==9?"02-sea.png":first==17?"03-coast.png":first==25?"05-fossils.png":first==31?"06-lagoon.png":"09-micro.png");
            b.Save(path,ImageFormat.Png);Console.WriteLine(path);
        }
    }
}

internal sealed partial class CardRoom
{
    internal Bitmap TideCard(Graphics g,int id,PetLook look,int w,double yaw,double t,out Rectangle frame){
        if(t==0)ResetFrame();
        entered=0;now=t;mx=(int)(315+282*Math.Sin(3.28*t));
        MovingPet(g,id,look,new RectangleF(0,0,w,w),yaw,RewardKind.Pet,false,true);
        frame=modelCrop;
        return live;
    }
}

internal sealed partial class Cat
{
    internal int TideProbe {get{return tide;}}
    internal int TideVisible(bool hat){
        int n=0;
        for(int i=0;i<parts.Length;i++){
            int p=parts[i];if(hat?p>=HBase&&p<=HGlow:p>=NBase&&p<=NGlow)n++;
        }
        return n;
    }
}
#endif
