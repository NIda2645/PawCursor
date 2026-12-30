#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using Pocket;

internal sealed partial class Cat
{
    internal int CheckTideToy(int v,int frame,bool held,bool released,bool water){
        if(xMin<=radius||yMin<=radius||xMax>=w-radius-1||yMax>=h-radius-1)
            throw new InvalidOperationException("clipped drag "+v+" at "+frame);
        if((water?yarnRadius:bubbleSize)>0)throw new InvalidOperationException("wrong drag target "+v+" at "+frame);
        int material=water?MBubble:Yarn;
        double size=water?bubbleSize:yarnRadius;
        V center=water?bubbleCenter:yarnPos;
        if(water&&held&&frame==31){
            V front=center+V.Z*size;
            var color=Color.FromArgb(Pigment(front.x,front.y,front.z,MBubble,0));
            var gleam=Color.FromArgb(Pigment(front.x,front.y,front.z,MBubbleShine,0));
            if(color.B<200||color.G<180||color.B-color.R<38||gleam.R<232||gleam.G<232||gleam.B<232)
                throw new InvalidOperationException("bubble dye "+v+" "+color+" "+gleam);
        }
        int visible=0;
        for(int y=yMin;y<=yMax;y++)
            for(int x=xMin,i=y*w+x;x<=xMax;x++,i++)if(parts[i]==material)visible++;
        if(held&&(size<6||(Grip-center).Length>.01))
            throw new InvalidOperationException("missing drag target "+v+" at "+frame);
        if(released&&(visible!=0||yarnRadius!=0||bubbleSize!=0))
            throw new InvalidOperationException("stale drag target "+v+" at "+frame);
        return visible;
    }
}

// Real isolated mouse-down, turn and release. Back-facing toys should
// occlude naturally. Front and side views must retain a visible toy.
internal static class CardTideToyChecks
{
    const int W=268,H=246;
    static FrameInput Frame(int id,int f,bool grip){
        double t=f/30.0;
        double x=435+83*Ease.Bound(t-.95,0,1.12)+320*Ease.Bound(t-2.07,0,1.93)-320*Ease.Bound(t-4,0,1.81);
        double y=410+17*Math.Sin(Ease.Bound(t-.95,0,4.86)*2);
        double yaw=t<4?1.57:-1.57;
        if(grip){
            yaw=Ease.Bound((f-24)/72.0,0,1)*Math.PI*2;
            x=680;y=410;
        }
        double u=x+38*Math.Sin(yaw),v=y+38*Math.Cos(yaw)*Axes.Below;
        return new FrameInput{time=t+813,dt=1.0/30,width=1700,height=910,animal=id,reset=f==0,
            classic=true,guided=true,x=u,y=v,lockX=x,lockY=y,gazeX=u,gazeY=v,
            face=yaw,unit=1,reach=38,demo="",suppressIdle=true,canGrab=true,grab=grip&&f>=7&&f<98};
    }
    static void Draw(Graphics g,int id,int n,bool grab,Kitten k,Cat m){
        var f=Frame(id,n,grab);
        k.Step(f);m.CardState=k.state;
        g.ResetTransform();g.Clear(Color.Transparent);
        g.TranslateTransform(W/2,H*.713f);g.ScaleTransform(1.54f,1.54f);
        m.Draw(g,id,k.pose,f.time);g.Flush();
    }
    static unsafe double Change(Bitmap shot,byte[] old){
        var data=shot.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,shot.PixelFormat);
        int gap=0,mass=0;
        try{
            int i=0;
            for(int y=0;y<H;y++){
                byte* p=(byte*)data.Scan0+y*data.Stride+3;
                for(int x=0;x<W;x++,i++,p+=4){
                    byte a=(byte)(*p>=116?1:0);
                    if(a!=old[i])gap++;
                    mass+=a+old[i];old[i]=a;
                }
            }
        }finally{shot.UnlockBits(data);}
        if(mass==0)throw new InvalidOperationException("empty cobra frame");
        return gap/(double)mass;
    }
    static void Cobra(Graphics g,Bitmap shot){
        var k=new Kitten();var look=CardTide.Look(CardTide.Cobra);k.CardRider(look,false);
        int id=CardTide.BaseId(CardTide.Cobra);
        byte[] mask=new byte[W*H];double start=0,stop=0;
        using(var model=new Cat(2)){
            model.Preview=look;model.CardSeconds=-1;
            for(int n=0;n<202;n++){
                Draw(g,id,n,false,k,model);
                double change=Change(shot,mask);
                if(n>=27&&n<=41)start=Math.Max(start,change);
                if(n>=181&&n<=196)stop=Math.Max(stop,change);
            }
        }
        Console.WriteLine("Cobra maximum frame change at takeoff {0:F4} and stop {1:F4}",start,stop);
        if(Math.Max(start,stop)>.25)throw new InvalidOperationException("one-frame cobra uncoil");
    }
    [STAThread] static int Main(string[] args){
        try{return Run(args);}
        catch(Exception e){Console.Error.WriteLine(e.Message);Console.Error.WriteLine(e.StackTrace);return 2;}
    }
    static int Run(string[] args){
        System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
        string dir=Path.GetFullPath(args[0]);Directory.CreateDirectory(dir);
        MediaStore.VerifyAll();
        PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
        Outfits.Load(Path.Combine(dir,Guid.NewGuid().ToString("N")));
        int count=0,heldCount=0,front=0,minimum=int.MaxValue;
        int total=CardTide.Count;
        for(int n=1;n<=CardMyths.Count;n++)if(CardMyths.Aquatic(n))total++;
        int tile=0;
        using(var log=new StreamWriter(Path.Combine(dir,"tide-toys.tsv"),false,new UTF8Encoding(true)))
        using(var shot=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(shot))
        using(var album=new Bitmap(6*W,((total+5)/6)*H))
        using(var sheet=Graphics.FromImage(album))
        using(var font=new Font("Microsoft YaHei UI",19,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var dark=new SolidBrush(Color.FromArgb(25,44,64)))
        using(var pale=new SolidBrush(Color.FromArgb(227,237,238))){
            PenKit.Quality(g);PenKit.Quality(sheet);
            log.WriteLine("buddy\tname\thead\tfront_min_toy_pixels");
            for(int code=1;code<=CardTide.Count+CardMyths.Count;code++){
                bool myth=code>CardTide.Count;
                int v=myth?code-CardTide.Count:code;
                if(myth&&!CardMyths.Aquatic(v))continue;
                int id=myth?CardMyths.BaseId(v):CardTide.BaseId(v);
                string name=myth?CardMyths.Name(v):CardTide.Name(v);
                string key=(myth?"M":"T")+v.ToString("00");
                foreach(int cap in !myth&&(v==CardTide.Longneck||v==CardTide.Rex)?new[]{0,28,30,32,34}:new[]{0}){
                    var look=myth?CardMyths.Look(v):CardTide.Look(v);look.CardHead=(byte)cap;
                    var k=new Kitten();k.CardRider(look,false);
                    int least=int.MaxValue;
                    using(var model=new Cat(2)){
                        model.Preview=look;model.CardSeconds=-1;
                        for(int n=0;n<117;n++){
                            Draw(g,id,n,true,k,model);count++;
                            bool held=n>=24&&n<=96;
                            int pixels=model.CheckTideToy(code,n,held,n<7||n>=112,myth||CardTide.Swims(v));
                            if(held){
                                heldCount++;
                                if(n<=43||n>=77){
                                    front++;least=Math.Min(least,pixels);
                                    if(pixels<50)throw new InvalidOperationException("hidden toy "+key+" at "+n);
                                }
                            }
                            if(cap==0&&n==31){
                                int row=tile/6,x=W*(tile%6),y=H*row;
                                sheet.FillRectangle(row%2==0?pale:dark,x,y,W,H);
                                sheet.DrawImageUnscaled(shot,x,y);
                                sheet.DrawString(key+"   "+name,font,row%2==0?dark:pale,x+17,y+205);
                            }
                        }
                    }
                    log.WriteLine(key+"\t"+name+"\t"+cap+"\t"+least);
                    minimum=Math.Min(minimum,least);
                }
                tile++;
            }
            if(tile!=total)throw new InvalidOperationException("drag coverage");
            album.Save(Path.Combine(dir,"tide-toys.png"),ImageFormat.Png);
            Console.WriteLine("Tide drag {0} frames, {1} held, {2} front-side, minimum {3} visible toy samples",count,heldCount,front,minimum);
            Cobra(g,shot);
        }
        return 0;
    }
}
#endif
