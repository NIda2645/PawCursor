#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Globalization;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Pocket;

// Replays the desktop guide, not a loop of precomputed poses. All cursor
// events are local FrameInput values, including a hidden pointer during typing.
internal sealed partial class Cat
{
    internal V FlowHead{get{return head;}}
    internal V FlowTail{get{return hips;}}
    internal V FlowNose{get{return face.nose;}}
    internal RectangleF FlowBox(float size){
        return RectangleF.FromLTRB((xMin/(float)samples-X0)*size,(yMin/(float)samples-Y0)*size,
            (xMax/(float)samples-X0)*size,(yMax/(float)samples-Y0)*size);
    }
    internal void CheckFlowMesh(){
        if(xMin<=radius||yMin<=radius||xMax>=w-radius-1||yMax>=h-radius-1||xMax<xMin||yMax<yMin)
            throw new InvalidOperationException("empty or clipped aquatic mesh "+coat);
    }
}

internal static partial class CardMarineFlowChecks
{
    const int Fps=60,LaneW=1574,LaneH=412,Frames=16*Fps;
    const float Dpi=1.66f;
    static readonly RectangleF Work=new RectangleF(0,0,LaneW,LaneH);
    static readonly GroveKind[] native={GroveKind.Jellyfish,GroveKind.Octopus,GroveKind.Shark,
        GroveKind.Seal,GroveKind.Axolotl,GroveKind.Turtle};
    static readonly int[] buddies={CardTide.Humpback,CardTide.Clownfish,CardTide.Dolphin};
    static int Find(GroveKind kind){
        for(int i=0;i<Cat.CoatCount;i++){
            var animal=AnimalBook.Get(i);
            if(animal!=null&&animal.Guest==kind)return i;
        }
        throw new InvalidOperationException("Missing "+kind);
    }
    static double Move(double t,double begin,double end){
        return Ease.Bound((t-begin)/(end-begin),0,1);
    }
    static FrameInput Input(int n,int mode){
        double t=n/(double)Fps;
        double x=264+1008*Move(t,1,2.5)-922*Move(t,2.5,3.89)+466*Move(t,3.89,5.84)
            +526*Move(t,5.84,7.25)-708*Move(t,7.25,8.29)+421*Ease.Ramp(t,13.33,14.86);
        double y=302-169*Move(t,3.89,5.84)+173*Move(t,5.84,7.25)-37*Move(t,7.25,8.29)
            -104*Ease.Ramp(t,13.33,14.86);
        if(mode==4){
            x=715;
            y=822-668*Move(t,1,3.02)+683*Move(t,3.02,5.31)-648*Move(t,6.1,6.73)+592*Move(t,7.9,8.48);
        }
        bool type=t>=11.9&&t<13.33;
        bool hide=type&&mode==2;
        int press=n==610?1:n==672?2:0;
        return new FrameInput{time=27419.1+t,dt=1.0/Fps,x=x,y=y,width=LaneW,height=LaneH,
            reset=n==0,press=press,leftHeld=n>=610&&n<=613,noPointer=type&&!hide,
            precision=hide,textPointer=hide,canGrab=true,demo="",reduced=mode==3};
    }
    sealed class Swimmer:IDisposable
    {
        internal readonly Kitten k=new Kitten();
        internal readonly DesktopGuide guide=DesktopGuide.ForDesktop();
        internal readonly int id,index,mode;
        internal readonly string name;
        internal readonly PetLook look;
        internal readonly Cat model;
        internal readonly Partner role;
        internal readonly float unit;
        internal FrameInput f;
        internal Posture p;
        internal Swimmer(int i,int m,int samples){
            index=i;mode=m;
            int v=i<native.Length?0:buddies[i-native.Length];
            id=v==0?Find(native[i]):CardTide.BaseId(v);
            name=v==0?AnimalBook.Get(id).Label:CardTide.Name(v);
            look=v==0?PetLook.Original(id):CardTide.Look(v);
            var partner=Partner.New(Partner.Cat,id);
            partner.Size=2;partner.Spot=m==1?Partner.Playful:Partner.Classic;
            role=partner;unit=Dpi*(m==1?partner.CatScale:partner.ClassicScale);
            model=new Cat(samples);model.Preview=look;model.CardSeconds=-1;model.CardReduced=m==3;
        }
        internal void Step(int n){
            f=Input(n,mode);f.animal=id;f.unit=unit;
            k.CardRider(look,mode==3);
            guide.Cat(k,role,mode==4?new RectangleF(0,0,LaneW,1040):Work,Dpi,f);
            p=k.pose;
            if(mode!=3&&(k.state=="idle"||k.state=="sit"))CardManner.Idle(ref p,look.Mark,f.time);
            model.CardState=k.state;
            if(Double.IsNaN(k.x+k.y+p.head.y+p.yaw)||p.ground>.001&&index<native.Length)
                throw new InvalidOperationException("unexpected floor contact "+name+" "+n+" "+k.state+" "+p.ground);
        }
        internal void Paint(Graphics g,float x,float y,float scale){
            var restore=g.Save();
            g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
            model.Draw(g,id,p,f.time);
            g.Restore(restore);model.CheckFlowMesh();
        }
        public void Dispose(){model.Dispose();}
    }
    const int W=224,H=202,Left=117,Top=45;
    static readonly int[] phases={35,101,149,155,165,232,279,348,393,433,445,495,516,563,623,679,758,847};
    static readonly string[] labels={"悬浮","向右","急转前","掉头","向左","上浮前","斜上","高处","下潜","低处","回游","急停前","急停","悬浮","点击 1","点击 2","打字","上浮"};
    static unsafe double Change(Bitmap image,byte[] previous){
        var b=image.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,image.PixelFormat);
        int delta=0,sum=0;
        try{
            int i=0;
            for(int y=0;y<H;y++){
                byte* p=(byte*)b.Scan0+y*b.Stride+3;
                for(int x=0;x<W;x++,p+=4,i++){
                    byte a=(byte)(*p>=116?1:0);
                    if(previous[i]!=a)delta++;
                    sum+=previous[i]+a;previous[i]=a;
                }
            }
        }finally{image.UnlockBits(b);}
        return delta/(double)Math.Max(1,sum);
    }
    static void Dive(string dir){
        // With the old horizontal posture the head always stayed above the
        // arm tips, even while descending towards the bottom of the screen.
        int[] picks={78,143,198,213,229,264,310,330,346,360};
        using(var display=new Bitmap(W*picks.Length,H*2))
        using(var bg=Graphics.FromImage(display))
        using(var frame=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(frame)){
            PenKit.Quality(g);bg.Clear(Color.FromArgb(29,64,93));
            for(int i=0;i<2;i++)using(var a=new Swimmer(i,4,2)){
                byte[] previous=new byte[W*H];
                double maximum=0,ascending=0,descending=0;
                for(int n=0;n<=561;n++){
                    a.Step(n);g.Clear(Color.Transparent);
                    a.Paint(g,W*.5f,H*.79f,1.63f);g.Flush();
                    double gap=Change(frame,previous);
                    if(n>0)maximum=Math.Max(maximum,gap);
                    double dy=a.model.FlowHead.y-a.model.FlowTail.y;
                    if(n>=108&&n<164)ascending=Math.Min(ascending,dy);
                    if(n>=242&&n<310)descending=Math.Max(descending,dy);
                    int col=Array.IndexOf(picks,n);
                    if(col>=0)bg.DrawImageUnscaled(frame,W*col,H*i);
                }
                Console.WriteLine("{0} ascent {1:F1} descent {2:F1} max change {3:F3}",a.name,ascending,descending,maximum);
                if(ascending>=-24||descending<=16||maximum>.22)
                    throw new InvalidOperationException("arm direction or discontinuity "+a.name);
            }
            display.Save(Path.Combine(dir,"dive.png"),ImageFormat.Png);
        }
    }
    static void Audit(string dir,string key,int mode){
        int rows=3;
        int[] picks=phases;
        using(var log=new StreamWriter(Path.Combine(dir,key+".tsv"),false,new UTF8Encoding(true)))
        using(var image=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(image))
        using(var book=new Bitmap(Left+picks.Length*W,Top+H*rows))
        using(var bg=Graphics.FromImage(book))
        using(var font=new Font("Microsoft YaHei UI",17,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var light=new SolidBrush(Color.FromArgb(232,243,248)))
        using(var dark=new SolidBrush(Color.FromArgb(26,56,80))){
            PenKit.Quality(g);PenKit.Quality(bg);
            log.WriteLine("index\tframe\tstate\tx\ty\tdx\tdy\tyaw\teffort\thx\thy\ttx\tty\tnx\tny\tgap\talpha\tpress\thit");
            for(int i=0;i<native.Length+buddies.Length;i++){
                using(var actor=new Swimmer(i,mode,2)){
                    int row=i%rows,top=Top+row*H;
                    if(row==0){
                        bg.Clear(Color.FromArgb(15,36,56));
                        for(int j=0;j<picks.Length;j++)bg.DrawString(labels[j],font,light,Left+W*j+78,10);
                    }
                    bg.FillRectangle(row%2==0?light:dark,0,top,book.Width,H);
                    bg.DrawString(actor.name,font,row%2==0?dark:light,8,top+88);
                    byte[] last=new byte[W*H];
                    double x=0,y=0,peak=0;
                    int peakAt=0,clicks=0;
                    for(int n=0;n<Frames;n++){
                        actor.Step(n);
                        var k=actor.k;
                        g.Clear(Color.Transparent);actor.Paint(g,W*.5f,H*.789f,1.57f);g.Flush();
                        double gap=Change(image,last);
                        if(n>0&&gap>peak){peak=gap;peakAt=n;}
                        if(k.hit!=0)clicks++;
                        V head=actor.model.FlowHead,tail=actor.model.FlowTail,nose=actor.model.FlowNose;
                        log.WriteLine("{0}\t{1}\t{2}\t{3:F2}\t{4:F2}\t{5:F2}\t{6:F2}\t{7:F3}\t{8:F3}\t{9:F2}\t{10:F2}\t{11:F2}\t{12:F2}\t{13:F3}\t{14:F3}\t{15:F5}\t{16}\t{17}\t{18}",
                            i,n,k.state,k.x,k.y,k.x-x,k.y-y,actor.p.yaw,actor.p.cradle.z,head.x,head.y,tail.x,tail.y,nose.x,nose.y,gap,actor.guide.Alpha,actor.f.press,k.hit);
                        x=k.x;y=k.y;
                        int col=Array.IndexOf(picks,n);
                        if(col>=0)bg.DrawImageUnscaled(image,Left+W*col,top);
                    }
                    if(mode==0&&(clicks!=2||peak>.26))
                        throw new InvalidOperationException("missed tap or silhouette jump "+actor.name);
                    if(row==rows-1)book.Save(Path.Combine(dir,key+"-"+(1+i/rows)+".png"),ImageFormat.Png);
                    Console.WriteLine("{0} {1} {2:F3} gap {3:F3} at {4} hit {5}",key,actor.name,actor.unit,peak,peakAt,clicks);
                }
            }
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            string dir=Path.GetFullPath(args[0]);Directory.CreateDirectory(dir);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dir,Guid.NewGuid().ToString("N")));
            if(args.Length>=3&&(args[1]=="--film"||args[1]=="--proof")){
                Reel(dir,args[2],args[1]=="--proof");return 0;
            }
            Audit(dir,"follow",0);
            Dive(dir);
            if(Array.IndexOf(args,"--all")>=0){
                Audit(dir,"play",1);Audit(dir,"typing",2);Audit(dir,"reduced",3);
            }
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}

internal static partial class CardMarineFlowChecks
{
    const int FW=1920,FH=1080,SceneFrames=708;
    static readonly int[,] pairs={{0,1},{2,6},{3,5},{4,7}};
    static readonly string[] chapters={"轻盈的触手","尾鳍的方向","前肢划水","浅水小伙伴"};
    static readonly string[] notes={"收拢伞盖","腕足随流","左右摆尾","后鳍并拢","长尾推进","四肢划水","上下摆尾","胸鳍微调"};
    static readonly string[] steps={"水中悬浮","向右加速","快速折返","斜向上浮","斜向下潜","向左回游","急停","原地悬浮","左键轻点","右键轻点"};
    static readonly int[] startAt={0,61,151,234,351,436,498,545,610,672};
    sealed class Pipe : IDisposable
    {
        readonly byte[] pixels=new byte[FW*FH*4];
        readonly Process job;
        readonly Stream input;
        internal Pipe(string ffmpeg,string file){
            var command=new ProcessStartInfo(ffmpeg,"-nostdin -loglevel error -y -f rawvideo -pixel_format bgra -video_size 1920x1080 -framerate 60 -i pipe:0 -an -c:v libx264 -threads 4 -preset veryfast -crf 16 -pix_fmt yuv420p -movflags +faststart \""+file+"\""){
                UseShellExecute=false,RedirectStandardInput=true,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};
            job=Process.Start(command);input=job.StandardInput.BaseStream;
        }
        internal void Send(Bitmap image){
            var b=image.LockBits(new Rectangle(0,0,FW,FH),ImageLockMode.ReadOnly,image.PixelFormat);
            try{Marshal.Copy(b.Scan0,pixels,0,pixels.Length);}
            finally{image.UnlockBits(b);}
            input.Write(pixels,0,pixels.Length);
        }
        public void Dispose(){
            input.Dispose();job.WaitForExit();
            int code=job.ExitCode;job.Dispose();
            if(code!=0)throw new InvalidOperationException("encoder "+code);
        }
    }
    sealed class Sea : IDisposable
    {
        readonly Font title=new Font("Microsoft YaHei UI",46,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font name=new Font("Microsoft YaHei UI",33,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font text=new Font("Microsoft YaHei UI",25,FontStyle.Regular,GraphicsUnit.Pixel);
        readonly Font label=new Font("Microsoft YaHei UI",21,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly SolidBrush blue=new SolidBrush(Color.FromArgb(165,215,239));
        readonly SolidBrush mint=new SolidBrush(Color.FromArgb(103,242,219));
        readonly SolidBrush white=new SolidBrush(Color.FromArgb(243,254,255));
        readonly Pen ring=new Pen(Color.FromArgb(139,226,253,252),2);
        readonly Bitmap backdrop=new Bitmap(FW,FH,PixelFormat.Format32bppPArgb);
        readonly PointF[] pointer={new PointF(0,0),new PointF(4,30),new PointF(11,23),
            new PointF(17,34),new PointF(22,31),new PointF(16,20),new PointF(26,19)};
        static int Level(int row){return 134+434*row;}
        static GraphicsPath Box(RectangleF box,float d){
            var shape=new GraphicsPath();
            shape.AddArc(box.X,box.Y,d,d,180,90);shape.AddArc(box.Right-d,box.Y,d,d,270,90);
            shape.AddArc(box.Right-d,box.Bottom-d,d,d,0,90);shape.AddArc(box.X,box.Bottom-d,d,d,90,90);
            shape.CloseFigure();return shape;
        }
        static void Grass(Graphics g,int x,int y,int s,int size){
            using(var pen=new Pen(Color.FromArgb(110,8,50,80),6))
            using(var leaf=new SolidBrush(Color.FromArgb(112,26,126,138))){
                g.DrawBezier(pen,x,y,x-6*s,y-size*.34f,x+26*s,y-size*.62f,x+15*s,y-size);
                for(int n=0;n<6;n++){
                    float t=n/6f;
                    float bx=x+16*s*t,by=y-size*(.08f+.83f*t);
                    int sign=n%2==0?s:-s;
                    using(var path=new GraphicsPath()){
                        path.AddBezier(bx,by,bx+14*sign,by-23,bx+32*sign,by-24,bx+36*sign,by-33);
                        path.AddBezier(bx+36*sign,by-33,bx+31*sign,by-6,bx+12*sign,by-2,bx,by);
                        g.FillPath(leaf,path);
                    }
                }
            }
        }
        internal void Prepare(int page,Swimmer a,Swimmer b){
            using(var g=Graphics.FromImage(backdrop)){
                PenKit.Quality(g);
                g.Clear(Color.FromArgb(9,27,46));
                g.DrawString("水下跟随",title,white,58,31);
                g.DrawString((page+1).ToString("00")+"   "+chapters[page],name,mint,327,46);
                g.DrawString("PawCursor",name,white,1635,20);
                g.DrawString("经典跟随    "+(page+1)+" / 4",label,blue,1656,72);
                using(var border=new Pen(Color.FromArgb(58,174,225,244),2)){
                    g.DrawLine(border,288,38,288,87);
                    for(int row=0;row<2;row++){
                        int y=Level(row);
                        var clip=g.Save();
                        var rect=new RectangleF(54,y,1812,414);
                        using(var box=Box(rect,52))
                        using(var grad=new LinearGradientBrush(rect,row==0?Color.FromArgb(17,92,124):Color.FromArgb(22,80,121),
                            row==0?Color.FromArgb(9,49,84):Color.FromArgb(21,48,86),90)){
                            g.FillPath(grad,box);g.SetClip(box);
                            for(int j=0;j<10;j++){
                                int x=430+184*j+row*55;
                                var ray=new PointF[]{new PointF(x,y),new PointF(x-166,y+414),
                                    new PointF(x-43+j%3*22,y+414),new PointF(x+51,y)};
                                using(var light=new SolidBrush(Color.FromArgb(5+j%3*2,133,235,250)))g.FillPolygon(light,ray);
                            }
                            for(int j=0;j<3;j++){
                                int floor=y+368+24*j;
                                using(var path=new GraphicsPath())
                                using(var layer=new SolidBrush(Color.FromArgb(74+j*34,6,37,71))){
                                    path.AddBezier(40,floor-55,414,floor+58,711,floor-36,968,floor+15);
                                    path.AddBezier(968,floor+15,1312,floor-58,1520,floor+91,1904,floor-62);
                                    path.AddLine(1904,floor-62,1904,y+480);path.AddLine(1904,y+480,40,y+480);
                                    path.CloseFigure();g.FillPath(layer,path);
                                }
                            }
                            for(int j=0;j<5;j++)Grass(g,1696+j*37,y+438,(j%2==0?1:-1),75+(j*41+row*22)%91);
                            using(var panel=new SolidBrush(Color.FromArgb(119,6,38,69)))g.FillRectangle(panel,50,y,286,420);
                            var actor=row==0?a:b;
                            g.DrawString(actor.name,name,white,95,y+151);
                            g.DrawString(notes[actor.index],text,blue,98,y+210);
                            g.FillRectangle(mint,101,y+132,43,5);
                            g.Restore(clip);g.DrawPath(border,box);
                        }
                    }
                }
                g.DrawString("同一条鼠标路径",label,blue,62,1010);
                g.DrawString("悬浮",label,blue,428,1010);
                g.DrawString("折返",label,blue,692,1010);
                g.DrawString("上浮",label,blue,966,1010);
                g.DrawString("下潜",label,blue,1233,1010);
                g.DrawString("急停",label,blue,1504,1010);
                g.DrawString("点击",label,blue,1773,1010);
            }
        }

        void Swell(Graphics g,int n,int phase){
            float right=460+1348f*n/(SceneFrames-1);
            using(var baseLine=new Pen(Color.FromArgb(64,153,206,230),3))
            using(var line=new Pen(mint.Color,4)){
                g.DrawLine(baseLine,460,997,1808,997);g.DrawLine(line,460,997,right,997);
                foreach(int x in new int[]{454,720,989,1258,1527,1804})
                    g.FillEllipse(x<=right?mint:blue,x-4,993,8,8);
                g.FillEllipse(white,right-6,991,12,12);
                g.DrawString(steps[phase],name,white,936,43);
                var rotated=g.Save();g.TranslateTransform(878,66);
                if(phase>=1&&phase<=5){
                    float angle=phase==2||phase==5?180:phase==3?-34:phase==4?34:0;
                    g.RotateTransform(angle);line.Width=6;line.StartCap=line.EndCap=LineCap.Round;
                    g.DrawLine(line,-23,0,23,0);g.DrawLine(line,8,-14,23,0);g.DrawLine(line,8,14,23,0);
                }else{
                    g.DrawEllipse(line,-21,-21,42,42);g.FillEllipse(mint,-7,-7,14,14);
                }
                g.Restore(rotated);
            }
        }
        void Current(Graphics g,int n,int row){
            for(int j=0;j<38;j++){
                double step=.0054*n+j*.84+row*4;
                float x=375+(j*131+row*37)%1433+9*(float)Math.Sin(step);
                float y=411*(float)(1-Ease.Fraction(.00048*n*(1.14+j%3*.51)+j*.63452+row*.274));
                float r=j%5==0?4.6f:1.5f;
                if(j%5==0){
                    ring.Color=Color.FromArgb(53,177,234,252);ring.Width=1.4f;
                    g.DrawEllipse(ring,x-r,y-r,2*r,2*r);
                }else g.FillEllipse(blue,x-r,y-r,2*r,2*r);
            }
        }
        void Cursor(Graphics g,Swimmer actor,int n){
            float x=(float)actor.f.x,y=(float)actor.f.y;
            int pulse=n>=672?n-672:n-610;
            if(pulse>=0&&pulse<29){
                float r=12+pulse*1.6f;
                ring.Width=3;
                ring.Color=Color.FromArgb(233-8*pulse,151,248,233);
                g.DrawEllipse(ring,x-r,y-r,2*r,2*r);
            }
            var mark=g.Save();g.TranslateTransform(x,y);
            ring.Color=Color.FromArgb(13,51,85);ring.Width=3;
            ring.LineJoin=LineJoin.Round;
            g.FillPolygon(white,pointer);g.DrawPolygon(ring,pointer);
            g.Restore(mark);
        }
        void Draw(Graphics g,Swimmer a,int n,int row){
            int y=Level(row);
            var clip=g.Save();
            g.SetClip(new Rectangle(338,y+2,1520,410),CombineMode.Intersect);
            g.TranslateTransform(0,y);
            Current(g,n,row);
            g.TranslateTransform(246,32);
            a.Paint(g,(float)a.k.x,(float)a.k.y,a.unit);
            RectangleF box=a.model.FlowBox(a.unit);
            box.Offset((float)a.k.x+246,(float)a.k.y+32);
            if(box.Left<340||box.Right>1854||box.Top<4||box.Bottom>410||a.guide.Alpha!=255)
                throw new InvalidOperationException("clip or visibility "+a.name+" at "+n+" "+box);
            a.guide.Mark(g,0,0);Cursor(g,a,n);
            g.Restore(clip);
        }
        internal void DrawFrame(Graphics g,Swimmer a,Swimmer b,int n){
            g.DrawImageUnscaled(backdrop,0,0);
            int phase=0;
            while(phase+1<startAt.Length&&n>=startAt[phase+1])phase++;
            Swell(g,n,phase);
            Draw(g,a,n,0);Draw(g,b,n,1);
        }
        public void Dispose(){
            title.Dispose();name.Dispose();text.Dispose();label.Dispose();
            white.Dispose();blue.Dispose();mint.Dispose();ring.Dispose();backdrop.Dispose();
        }
    }
    static void Reel(string dir,string ffmpeg,bool proof){
        string stem=Path.Combine(dir,"water-follow");
        using(var board=new Bitmap(FW,FH,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(board))
        using(var art=new Sea())
        using(var pipe=proof?null:new Pipe(ffmpeg,stem+".mp4")){
            PenKit.Quality(g);
            for(int page=0;page<pairs.GetLength(0);page++)
            using(var top=new Swimmer(pairs[page,0],0,3))
            using(var lower=new Swimmer(pairs[page,1],0,3)){
                art.Prepare(page,top,lower);
                int hits=0;
                for(int n=0;n<SceneFrames;n++){
                    top.Step(n);lower.Step(n);
                    if(top.k.hit!=0)hits++;
                    if(lower.k.hit!=0)hits++;
                    bool pick=n==155||n==334||n==415||n==620;
                    if(proof&&!pick&&n%4!=0)continue;
                    art.DrawFrame(g,top,lower,n);g.Flush();
                    if(pipe!=null)pipe.Send(board);
                    if(pick)board.Save(stem+"-"+(page+1)+"-"+n+".png",ImageFormat.Png);
                }
                if(hits!=4)throw new InvalidOperationException("missing reel click "+page);
                Console.WriteLine("Reel {0} and {1}, hits {2}",top.name,lower.name,hits);
            }
        }
    }
}
#endif
