#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Pocket;

// The film is rendered from Cat.Draw, without UI, real input, settings or
// a desktop instance. Every panel has one fixed camera for its whole take.
internal static class CardMythReel
{
    const int W=1920,H=1080,Fps=30,Frames=165;
    const int CellW=588,CellH=431,StageW=560,StageH=338;
    static readonly int[] players={0,10,18,12,20,6,16,25,10,18,12,20,27,16,10,25,12,6,18,10,23,12,18,25,16};
    static readonly string[] acts={"见面礼","小小游乐场","午后好时光","雨天奇遇"};
    static readonly string[] myths={"瑞兽初见","山海来客","繁花与星月","林间奇遇","水月人间","雪山与魔法"};
    static readonly string[] leadIn={
        "伸伸小爪，和你打个招呼。","小鼓敲响，下一位上场。","花开了，风筝也飞起来了。","听听海螺，撑起小伞看雨落下。"};
    static readonly string[] glimpses={
        "桂花落在兔耳上，九条绒尾轻轻展开。","看，龟背上的小蛇也醒了。","花瓣、星星和一座会走路的小屋。",
        "从冰川到雨林，跟着尾灯找朋友。","小鲲化鹏，醒狮采青，水滴凝成珠。","水袖一挥，灵猫又换了一张脸。"};
    static readonly int[] palette={0xc35550,0x316eb5,0x187e70,0x9952a0,0x386491,0x6c55a7};
    static readonly int[] tint={0xffebe3,0xe7f1ff,0xe1f3ed,0xf5e9fa,0xe4eef7,0xeee9ff};
    static readonly int[] pageColors={0,1,2,3,4};
    static readonly int[] mythColors={0,4,3,2,1,5};
    static string Title(bool myth,int page){return (myth?myths:acts)[page];}
    static Color C(int n){return Color.FromArgb(unchecked((int)0xff000000)|n);}
    static Font FontOf(float size,bool bold){
        return new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
    }
    static void RoundRect(Graphics g,Brush b,float x,float y,float w,float h,float r){
        float d=r*2;
        using(var path=new GraphicsPath()){
            path.AddArc(x,y,d,d,180,90);path.AddArc(x+w-d,y,d,d,270,90);
            path.AddArc(x+w-d,y+h-d,d,d,0,90);path.AddArc(x,y+h-d,d,d,90,90);
            path.CloseFigure();g.FillPath(b,path);
        }
    }
    static void Paw(Graphics g,Brush ink,float x,float y){
        var mark=g.Save();
        g.TranslateTransform(x,y);g.RotateTransform(-11);
        g.FillEllipse(ink,-20,-6,40,27);
        g.FillEllipse(ink,-28,-17,12,17);g.FillEllipse(ink,16,-17,12,17);
        g.FillEllipse(ink,-15,-28,13,18);g.FillEllipse(ink,2,-28,13,18);
        g.Restore(mark);
    }
    static void Star(Graphics g,Brush ink,float x,float y,float r){
        using(var shape=new GraphicsPath()){
            shape.AddBezier(x,y-1.26f*r,x+.12f*r,y-.27f*r,x+.19f*r,y-.12f*r,x+r,y);
            shape.AddBezier(x+r,y,x+.19f*r,y+.12f*r,x+.12f*r,y+.27f*r,x,y+1.26f*r);
            shape.AddBezier(x,y+1.26f*r,x-.12f*r,y+.27f*r,x-.19f*r,y+.12f*r,x-r,y);
            shape.AddBezier(x-r,y,x-.19f*r,y-.12f*r,x-.12f*r,y-.27f*r,x,y-1.26f*r);
            g.FillPath(ink,shape);
        }
    }
    static unsafe Rectangle Ink(Bitmap b){
        var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,b.PixelFormat);
        int l=b.Width,r=0,t=b.Height,bot=0;
        try{
            for(int y=0;y<b.Height;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=0;x<b.Width;x++){
                    if((row[x]>>24)<14)continue;
                    if(x<l)l=x;if(x>r)r=x;
                    if(y<t)t=y;if(y>bot)bot=y;
                }
            }
        }finally{b.UnlockBits(data);}
        if(l>r||t>bot)throw new InvalidOperationException("Empty actor");
        return Rectangle.FromLTRB(l,t,r+1,bot+1);
    }
    sealed class Actor:IDisposable
    {
        internal readonly bool myth;
        internal readonly int n,slot,id;
        internal readonly string name;
        internal readonly Bitmap image=new Bitmap(StageW,StageH,PixelFormat.Format32bppPArgb);
        readonly Cat model=new Cat(4);
        readonly PetLook look;
        float scale,ox,oy;
        internal int tight;
        internal Actor(bool spirits,int number,int index){
            myth=spirits;n=number;slot=index;
            id=myth?CardMyths.BaseId(n):players[n];
            name=myth?CardMyths.Name(n):CardGestures.Name(n);
            var outfit=myth?CardMyths.Look(n):PetLook.Original(id);
            if(!myth){
                outfit.Hat=HatType.None;outfit.Collar=CollarType.None;
                if(!CardGestures.Fits(n,id,outfit))throw new ArgumentException("Incompatible rig "+id+" / "+n);
                outfit.CardTrick=(byte)n;
            }
            look=outfit;
        }
        void Draw(Cat cat,Graphics g,double t){
            double now=t+.014*slot;
            double restClock=now+.281*((slot*5)%6);
            Posture p=Moves.Sit(restClock+.38,false);
            var a=AnimalBook.Get(id);
            if(a!=null)AnimalMotion.Expression(a,ref p,"sit",now);
            cat.CardState="sit";cat.CardSeconds=-1;
            if(myth){
                var rest=Moves.Idle(restClock);
                if(a!=null)AnimalMotion.Expression(a,ref rest,"idle",now);
                double stand=Ease.Window(t,2.78,3.76,4.4,5.28);
                double turn=Ease.Window(t,2.54+.03*slot,3.9+.027*slot,4.13,5.27);
                p=Posture.Mix(p,rest,stand);
                bool glide=CardMyths.Floats(n);
                if(glide){
                    double phase=Ease.Fraction(t*1.38);
                    var swim=Moves.Locomotion(.53,phase,a.Dash);
                    AnimalMotion.Travel(a,ref swim,phase,.53,a.Dash);
                    double approach=Ease.Window(t,3.04,3.29,4.53,4.82);
                    p=Posture.Mix(p,swim,approach);
                }
                double yaw=n==CardMyths.KunPeng?-.39:n==CardMyths.Merling?-.57:-.33;
                p.yaw=yaw-1.16*turn+.08*Math.Sin(t*1.35+slot*.47);
                p.look.z+=.051*Math.Sin(now*2.11+.27*slot);
                p.open*=1-.97*Ease.Pulse(t,3.11+slot*.184,.13);
                cat.CardState=glide&&t>3.04&&t<4.53?"walk":stand>.5?"idle":"sit";
            }else{
                double duration=CardGestures.Duration(n);
                double start=.51+(4.35-duration)*.38;
                double age=t-start;
                p.yaw=n==14||n==17||n==18?.31:n==7||n==13?.22:-.21;
                if(age>=0&&age<duration){
                    CardGestures.Pose(n,id,ref p,age);
                    cat.CardSeconds=age;
                }
            }
            cat.Preview=look;cat.Draw(g,id,p,now);
        }
        internal void Fit(){
            // Include moving props and glints as well as the 3-D silhouette.
            var box=Rectangle.Empty;
            using(var proxy=new Cat(2))
            using(var probe=new Bitmap(240,240,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(probe)){
                PenKit.Quality(g);g.TranslateTransform(120,163);
                for(int k=0;k<Frames;k+=2){
                    g.Clear(Color.Transparent);
                    Draw(proxy,g,k/(double)Fps);
                    var r=Ink(probe);box=box.IsEmpty?r:Rectangle.Union(box,r);
                }
            }
            scale=Math.Min(4.1f,Math.Min((StageW-38f)/box.Width,(StageH-30f)/box.Height));
            ox=StageW*.5f-(box.Left+box.Width*.5f-120)*scale;
            oy=StageH*.5f-(box.Top+box.Height*.5f-163)*scale;
        }
        internal void Frame(int frame){
            using(var g=Graphics.FromImage(image)){
                g.Clear(Color.Transparent);PenKit.Quality(g);
                g.TranslateTransform(ox,oy);g.ScaleTransform(scale,scale);
                Draw(model,g,frame/(double)Fps);
            }
            var r=Ink(image);
            if(r.Left<2||r.Top<2||r.Right>image.Width-2||r.Bottom>image.Height-2)tight++;
        }
        public void Dispose(){model.Dispose();image.Dispose();}
    }

    sealed class Page:IDisposable
    {
        readonly Bitmap paper=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly Actor[] actors;
        readonly Point[] places;
        readonly int page,pages;
        readonly Color accent,wash;
        internal Page(bool myth,int scene){
            page=scene;pages=myth?myths.Length:acts.Length;
            int tone=(myth?mythColors:pageColors)[scene];
            accent=C(palette[tone]);wash=C(tint[tone]);
            const int count=6;
            actors=new Actor[count];places=new Point[count];
            for(int i=0;i<count;i++)actors[i]=new Actor(myth,scene*6+i+1,i);
            Parallel.For(0,count,i=>actors[i].Fit());
            using(var g=Graphics.FromImage(paper))
            using(var bg=new LinearGradientBrush(new Rectangle(0,0,W,H),C(0xfff9f0),C(0xf6f2ec),56))
            using(var key=new SolidBrush(accent))
            using(var paler=new SolidBrush(wash))
            using(var haze=new SolidBrush(Color.FromArgb(62,accent)))
            using(var gold=new SolidBrush(C(0xf3b952)))
            using(var ghost=new SolidBrush(Color.FromArgb(13,C(0x523039))))
            using(var ink=new SolidBrush(C(0x272943)))
            using(var grey=new SolidBrush(C(0x616077)))
            using(var heading=FontOf(48,true))
            using(var story=FontOf(24,false))
            using(var label=FontOf(30,true))
            using(var brand=FontOf(28,true))
            using(var small=FontOf(21,true))
            using(var number=FontOf(22,true))
            using(var center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                g.FillRectangle(bg,0,0,W,H);
                Paw(g,key,85,69);
                g.DrawString("PawCursor",brand,ink,121,47);
                g.FillRectangle(haze,302,44,2,42);
                string chapter=Title(myth,scene);
                g.DrawString(chapter,heading,ink,331,29);
                float width=g.MeasureString(chapter,heading).Width;
                g.DrawString((myth?glimpses:leadIn)[scene],story,grey,351+width,54);
                Star(g,gold,1526,65,12);
                g.DrawString(myth?"灵兽图鉴":"动作小剧场",small,key,1631,66,center);
                g.DrawString((scene+1).ToString("00")+"  /  "+pages.ToString("00"),number,ink,1796,66,center);
                for(int slot=0;slot<count;slot++){
                    var actor=actors[slot];
                    const int cols=3;
                    int col=slot%cols,row=slot/cols;
                    int x=56+col*610,y=128+row*453;
                    int widthCell=CellW;
                    bool even=(col+row)%2==0;
                    RoundRect(g,ghost,x,y+4,widthCell,CellH,32);
                    Color start=even?wash:C(0xfffcf8),end=even?C(0xfffcf7):C(0xfffefd);
                    using(var panel=new LinearGradientBrush(new Rectangle(x,y,widthCell,CellH),start,end,56)){
                        RoundRect(g,panel,x,y,widthCell,CellH,32);
                    }
                    int num=actor.n;
                    float cx=x+widthCell*.5f;
                    float idx=x+24;
                    g.DrawString(num.ToString("00"),number,key,idx,y+16);
                    g.FillRectangle(haze,idx+5,y+51,26,3);
                    Star(g,even?haze:paler,x+widthCell-48,y+47,12);
                    Star(g,haze,x+widthCell-64,y+32,5);
                    places[slot]=new Point(x+14,y+12);
                    g.DrawString(actor.name,label,ink,cx,y+380,center);
                    float d=g.MeasureString(actor.name,label).Width*.5f+16;
                    g.FillEllipse(haze,cx-d-3,y+378,6,6);g.FillEllipse(haze,cx+d-3,y+378,6,6);
                }
                for(int i=0;i<pages;i++){
                    float span=1828f/pages;
                    float x=56+i*span;
                    RoundRect(g,i<page?key:haze,x,1042,span-20,7,3.5f);
                }
            }
        }
        internal void Frame(Graphics g,int frame){
            Parallel.For(0,actors.Length,i=>actors[i].Frame(frame));
            g.DrawImageUnscaled(paper,0,0);
            for(int i=0;i<actors.Length;i++)g.DrawImageUnscaled(actors[i].image,places[i]);
            float step=1828f/pages;
            using(var pen=new SolidBrush(accent))
                RoundRect(g,pen,56+step*page,1042,Math.Max(7,(step-20)*(frame+1)/Frames),7,3.5f);
        }
        internal void Verify(){
            foreach(var actor in actors)
                if(actor.tight>0)throw new InvalidDataException(actor.name+" has "+actor.tight+" tight frames");
        }
        public void Dispose(){
            paper.Dispose();foreach(var a in actors)a.Dispose();
        }
    }
    static void Render(string folder,bool myth,Stream output){
        int pages=myth?myths.Length:acts.Length;
        var bytes=output==null?null:new byte[W*H*4];
        using(var image=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var prev=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var old=Graphics.FromImage(prev))
        using(var g=Graphics.FromImage(image)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            for(int p=0;p<pages;p++){
                using(var scene=new Page(myth,p)){
                    for(int k=0;k<Frames;k++){
                        bool still=k==33||k==64||k==92||k==122;
                        if(!still&&output==null)continue;
                        scene.Frame(g,k);
                        if(k<11&&p>0){
                            using(var attr=new ImageAttributes()){
                                var a=new ColorMatrix();a.Matrix33=(float)(1-Ease.Ramp(k,0,11));
                                attr.SetColorMatrix(a);
                                g.DrawImage(prev,new Rectangle(0,0,W,H),0,0,W,H,GraphicsUnit.Pixel,attr);
                            }
                        }
                        if(k==Frames-1)old.DrawImageUnscaled(image,0,0);
                        g.Flush();
                        if(still)image.Save(Path.Combine(folder,"part-"+(p+1)+"-"+k+".png"),ImageFormat.Png);
                        if(output==null)continue;
                        var data=image.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,image.PixelFormat);
                        try{Marshal.Copy(data.Scan0,bytes,0,bytes.Length);}
                        finally{image.UnlockBits(data);}
                        output.Write(bytes,0,bytes.Length);
                    }
                    scene.Verify();Console.WriteLine("Page {0} / {1} checked",p+1,pages);
                }
            }
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            bool myth=args[1]=="myth";
            string dir=Path.GetFullPath(args[0]);
            Directory.CreateDirectory(dir);
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            if(args.Length<3){Render(dir,myth,null);return 0;}
            string output=Path.Combine(dir,myth?"PawCursor-36位灵兽.mp4":"PawCursor-24个动作.mp4");
            string flags="-hide_banner -loglevel error -y -f rawvideo -pix_fmt bgra -video_size "+
                W+"x"+H+" -framerate "+Fps+" -i pipe:0 -an -c:v libx264 -preset veryfast "+
                "-threads 5 -crf 15 -pix_fmt yuv420p -movflags +faststart \""+output+"\"";
            var start=new ProcessStartInfo(args[2],flags){
                CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true
            };
            using(var ff=Process.Start(start)){
                try{Render(dir,myth,ff.StandardInput.BaseStream);}
                finally{ff.StandardInput.Close();ff.WaitForExit();}
                if(ff.ExitCode!=0)throw new InvalidOperationException("ffmpeg returned "+ff.ExitCode);
            }
            Console.WriteLine(output);return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
#endif
