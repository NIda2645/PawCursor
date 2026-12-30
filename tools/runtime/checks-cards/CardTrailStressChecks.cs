#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Entirely synthetic input. Only the DIB owned by the off-screen test
// surface is read. No installed profile, screen capture or mouse IO.
internal static class CardTrailStressChecks
{
    static string dir;
    static readonly Process process=Process.GetCurrentProcess();
    [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr process,int which);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int key);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
    [DllImport("user32.dll")] static extern bool GetWindowDisplayAffinity(IntPtr hwnd,out uint flags);
    static void Assert(bool ok,string note){if(!ok)throw new InvalidOperationException(note);}
    static int Gdi {get{return GetGuiResources(process.Handle,0);}}
    static int User {get{return GetGuiResources(process.Handle,1);}}
    [StructLayout(LayoutKind.Sequential)] struct Memory{
        public uint bytes,faults;
        public UIntPtr peakResident,resident,peakPaged,paged,peakPool,pool,commit,peakCommit,privateUsage;
    }
    [DllImport("psapi.dll")] static extern bool GetProcessMemoryInfo(IntPtr process,ref Memory counters,uint size);
    static readonly uint counterSize=(uint)Marshal.SizeOf(typeof(Memory));
    // Process.Refresh would allocate a snapshot for every sample. Query the
    // current process counters directly while profiling idle allocations.
    static long Private {
        get{
            var m=new Memory{bytes=counterSize};
            Assert(GetProcessMemoryInfo(process.Handle,ref m,counterSize),"private bytes");
            return (long)m.privateUsage.ToUInt64();
        }
    }
    static void Snap(string label){
        int g=Gdi,u=User;
        long bytes=Private;
        Console.WriteLine("{0} GDI {1} USER {2} private {3:N0}K managed {4:N0}K Gen0 {5}",label,g,u,bytes/1024,GC.GetTotalMemory(false)/1024,GC.CollectionCount(0));
    }
    static T Inspect<T>(object source,string key){
        var field=source.GetType().GetField(key,BindingFlags.Instance|BindingFlags.NonPublic);
        return (T)field.GetValue(source);
    }
    static void Quality(Graphics g){
        g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
    }
    static void Summary(string label,double[] data){
        Array.Sort(data);double mean=0;
        foreach(double x in data)mean+=x;
        Console.WriteLine("{0} frames {1}, avg {2:F3}, p95 {3:F3}, p99 {4:F3}, max {5:F3} ms",label,data.Length,mean/data.Length,
            data[data.Length*95/100],data[data.Length*99/100],data[data.Length-1]);
    }
    static void Busy(){
        double[] samples=new double[CardTracks.Count*96];
        using(var sheet=new Bitmap(640,640,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(sheet))
        using(var art=new CardTrailInk())
        using(var log=new StreamWriter(Path.Combine(dir,"cost.tsv"))){
            Quality(g);log.WriteLine("scale\tid\tms\tarea");
            var run=new CardTrailRun();var screen=new Rectangle(-1200,-1200,3200,2400);
            foreach(float size in new[]{.46f,1f,3.6f}){
                int idx=0,before=Gdi,collections=GC.CollectionCount(0);
                float dpi=size>1.1?2.5f:1;
                double worst=0;int slowest=0;
                for(int id=1;id<=CardTracks.Count;id++){
                    double total=0,area=0;
                    for(int k=0;k<136;k++){
                        float speed=12*dpi;
                        double t=k/30.0;
                        double a=k*.036;
                        float x=(float)(speed/.036*Math.Sin(a)),y=(float)(speed/.036*Math.Cos(a));
                        run.Advance(id,t,x,y,size,dpi,"run",k==0);
                        var box=run.Bounds(640,screen);
                        if(box.IsEmpty)continue;
                        long start=Stopwatch.GetTimestamp();
                        g.CompositingMode=CompositingMode.SourceCopy;
                        g.FillRectangle(Brushes.Transparent,0,0,box.Width,box.Height);
                        g.CompositingMode=CompositingMode.SourceOver;
                        run.Paint(g,art,box,t,new Point(1782,-1013),dpi);
                        g.Flush(FlushIntention.Sync);
                        double dt=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
                        if(k>=40){samples[idx++]=dt;total+=dt;area+=box.Width*box.Height;}
                    }
                    if(total>worst){worst=total;slowest=id;}
                    log.WriteLine("{0}\t{1}\t{2:F4}\t{3:0}",size,id,total/96,area/96);
                }
                Summary("art "+size,samples);
                Console.WriteLine("Worst #{0} avg {1:F4} ms, GDI delta {2}, Gen0 delta {3}",slowest,worst/96,Gdi-before,GC.CollectionCount(0)-collections);
                Assert(Gdi<=before+2,"art GDI growth");
            }
        }
    }
    sealed class Anchor : Form{
        internal Anchor(Rectangle rect){
            StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;TopMost=true;
            FormBorderStyle=FormBorderStyle.None;Bounds=new Rectangle(rect.X,rect.Y,1,1);
        }
        protected override bool ShowWithoutActivation {get{return true;}}
        protected override CreateParams CreateParams{
            get{var p=base.CreateParams;p.ExStyle|=0x08000000;return p;}
        }
    }
    static unsafe int VisiblePixels(Bitmap bitmap,Rectangle area,out int fringe){
        var data=bitmap.LockBits(area,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        int count=0;fringe=0;
        try{
            for(int y=0;y<area.Height;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=0;x<area.Width;x++){
                    uint c=row[x],a=c>>24;
                    if(a!=0)count++;
                    if((c&255)>a||((c>>8)&255)>a||((c>>16)&255)>a)fringe++;
                }
            }
        }finally{bitmap.UnlockBits(data);}
        return count;
    }
    [StructLayout(LayoutKind.Sequential)] struct Edge {public int left,top,right,bottom;}
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd,out Edge edge);
    static Rectangle Actual(Form layer){
        Edge b;Assert(GetWindowRect(layer.Handle,out b),"native rectangle");
        return Rectangle.FromLTRB(b.left,b.top,b.right,b.bottom);
    }
    static void Surface(){
        Rectangle screen=new Rectangle(-22300,-21500,3500,1750);
        Assert(!SystemInformation.VirtualScreen.IntersectsWith(screen),"expected off-screen coordinates");
        var center=new Point(screen.X+1700,screen.Y+890);
        var far=new Point(screen.Left,screen.Top);
        using(var host=new Anchor(screen)){
            host.Show();
            using(var layer=new DesktopCat.CardTrailLayer(host)){
                double t=12;
                for(int n=0;n<70;n++){
                    t+=1.0/30;
                    layer.Follow(16,"run",t,center.X-420+n*6,center.Y,1,1,screen,far,false);
                }
                Assert(layer.Visible&&Actual(layer).Width>110&&screen.Contains(Actual(layer)),"window offscreen");
                const int flags=0x80000|0x20|0x80|0x08000000;
                Assert((GetWindowLong(layer.Handle,-20)&flags)==flags,"transparent styles");
                Assert(SendMessage(layer.Handle,0x84,IntPtr.Zero,IntPtr.Zero).ToInt64()==-1,"hit test");
                Assert(GetForegroundWindow()!=layer.Handle,"focus");
                uint affinity;
                layer.Follow(16,"run",t+=.04,center.X+3,center.Y,1,1,screen,far,true);
                Assert(!layer.Visible||GetWindowDisplayAffinity(layer.Handle,out affinity)&&affinity==0x11,"capture protection");
                layer.Follow(16,"run",t+=.04,center.X+8,center.Y,1,1,screen,far,false);
                Assert(layer.Visible&&GetWindowDisplayAffinity(layer.Handle,out affinity)&&affinity==0,"capture resume");
                var image=Inspect<Bitmap>(layer,"image");
                int fringe,pixels=VisiblePixels(image,new Rectangle(Point.Empty,Actual(layer).Size),out fringe);
                Console.WriteLine("DIB {0} active pixels {1} non-premultiplied {2}",Actual(layer).Size,pixels,fringe);
                Assert(fringe==0&&pixels>80,"empty or invalid premultiplied pixels");
                Snap("Warm");
                var clock=Stopwatch.StartNew();
                int startGdi=Gdi,startUser=User;long peak=Private;
                double[] samples=new double[24*30];
                for(int n=0;n<samples.Length;n++){
                    int id=1+(n/30*7)%32;
                    float dpi=(n/30)%2==0?1:2.5f;
                    float unit=dpi*(n/60%2==0?.52f:1.58f);
                    double phase=n*.053;
                    float x=center.X+(float)Math.Sin(phase)*302*dpi;
                    float y=center.Y+(float)Math.Cos(phase)*291*dpi;
                    long start=clock.ElapsedTicks;
                    layer.Follow(id,"run",t+=1.0/30,x,y,unit,dpi,screen,far,false);
                    samples[n]=(clock.ElapsedTicks-start)*1000.0/Stopwatch.Frequency;
                    if(n%30==27){
                        Assert(layer.Visible&&screen.Contains(Actual(layer)),"cross-window boundary");
                        peak=Math.Max(peak,Private);
                        Assert(Actual(layer).Width<=640&&Actual(layer).Height<=640,"window size");
                    }
                    Assert(Gdi<=startGdi+3&&User<=startUser+1,"resource growth");
                }
                Summary("overlay",samples);Snap("Follow");
                Console.WriteLine("Peak sampled active private memory {0:0}K",Math.Max(peak,Private)/1024);
                layer.Follow(2,"run",t+=.001,center.X,center.Y,1,1,screen,far,false);
                Assert(!layer.Visible,"swap left stale pixels");
                for(int n=0;n<44;n++)layer.Follow(2,"walk",t+=.031,center.X+4*n,center.Y,1,1,screen,far,false);
                Assert(layer.Visible,"resume after swap");
                host.Hide();Assert(!layer.Visible,"host hidden");
                Assert(Inspect<Bitmap>(layer,"image")==null&&Inspect<IntPtr>(layer,"memoryDC")==IntPtr.Zero,"hidden DIB retained");
                host.Show();
                for(int n=0;n<26;n++)layer.Follow(16,"walk",t+=.033,center.X+4*n,center.Y,1,1,screen,far,false);
                Assert(layer.Visible,"resume after close");
                layer.Follow(16,"walk",t+=.008,center.X-640,center.Y,1,1,screen,far,false);
                Assert(!layer.Visible,"warp");
                for(int n=0;n<46;n++)layer.Follow(16,"walk",t+=.033,center.X+4*n,center.Y,1,1,screen,far,false);
                layer.Follow(16,"walk",t+=.26,center.X+182,center.Y,1,1,screen,far,false);
                Assert(!layer.Visible,"timer jump");
                for(int n=0;n<46;n++)layer.Follow(16,"walk",t+=.033,center.X+4*n,center.Y,1,1,screen,far,false);
                for(int n=0;n<36;n++)layer.Follow(16,"sit",t+=.033,center.X+181,center.Y,1,1,screen,far,false);
                Assert(!layer.Visible,"sit timeout");
                Assert(!layer.Cold(t)&&layer.Cold(t+9),"idle release timeout");
                Snap("Idle");clock.Restart();
                long initial=Private;int gc=GC.CollectionCount(0),idleGdi=Gdi,idleUser=User;
                long idlePeak=initial;int gdiPeak=idleGdi,userPeak=idleUser;
                for(int n=0;n<72000;n++){
                    layer.Follow(16,"sit",t+=.033,center.X+181,center.Y,1,1,screen,far,false);
                    if(n%128==0){
                        idlePeak=Math.Max(idlePeak,Private);gdiPeak=Math.Max(gdiPeak,Gdi);userPeak=Math.Max(userPeak,User);
                    }
                }
                clock.Stop();
                Console.WriteLine("Idle private peak {0:0}K, GDI {1}, USER {2}",idlePeak/1024,gdiPeak,userPeak);
                Console.WriteLine("72k idle frames {0:0.00} ms private delta {1} K Gen0 {2}",clock.Elapsed.TotalMilliseconds,(Private-initial)/1024,GC.CollectionCount(0)-gc);
                Assert(!layer.Visible&&gdiPeak<=idleGdi&&userPeak<=idleUser,"idle handles");
                for(int n=0;n<28;n++)layer.Follow(16,"run",.03*n,center.X+5*n,center.Y,1,1,screen,far,false);
                Assert(layer.Visible&&Actual(layer).Width>=180,"clock rewind left a frozen first frame");
                layer.Follow(0,"run",.841,center.X+146,center.Y,1,1,screen,far,false);
                Assert(!layer.Visible,"disabled effect visible");
                layer.Stop();
                Snap("Stop");
            }
            int gdi=Gdi,users=User;
            for(int i=0;i<48;i++){
                using(var layer=new DesktopCat.CardTrailLayer(host)){
                    for(int n=0;n<9;n++)layer.Follow(26,"walk",20.0+n*.04,center.X+7*n,center.Y,1,1,screen,far,false);
                    layer.Stop();
                }
            }
            Snap("Reopen");
            Assert(Gdi<=gdi+1&&User<=users+1,"lifetime handles");
        }
    }

    static unsafe void PixelChecks(){
        int all=0,obscured=0,edge=0,max=0,pr=0;
        int[] hotspots=new int[CardTracks.Count+1],edgeHits=new int[CardTracks.Count+1];
        using(var b=new Bitmap(640,640,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b))
        using(var ink=new CardTrailInk()){
            Quality(g);
            var run=new CardTrailRun();var screen=new Rectangle(0,0,2600,2100);
            for(int id=1;id<=CardTracks.Count;id++)foreach(float unit in new[]{.46f,1.54f,3.85f}){
                float dpi=unit>2?2.5f:1;
                for(int i=0;i<45;i++)run.Advance(id,i*.028,950+i*7*dpi,1023+2*(float)Math.Sin(i),unit,dpi,"run",i==0);
                var box=run.Bounds(640,screen);
                int w=box.Width,h=box.Height;
                Assert(w>10&&h>10&&w<=640&&h<=640,"box");
                for(int sample=0;sample<13;sample++){
                    var m=run.At(Math.Max(0,run.Count-(sample%4+1)));
                    var cursor=new Point((int)(m.MidX+(sample%3-1)*5*run.Scale),(int)(m.MidY-(24+sample)*run.Scale));
                    g.Clear(Color.Transparent);
                    run.Paint(g,ink,box,1.232+.025*(sample%9),cursor,dpi);g.Flush(FlushIntention.Sync);
                    var data=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
                    int cursorAlpha=0,peakEdge=0;
                    try{
                        DesktopCat.CardTrailLayer.ClearTip(data.Scan0,data.Stride,box,cursor,dpi);
                        for(int y=0;y<h;y++){
                            uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                            for(int x=0;x<w;x++){
                                uint c=row[x];int a=(int)(c>>24);
                                if(a==0)continue;
                                int dx=x+box.Left-cursor.X,dy=y+box.Top-cursor.Y;
                                if(dx*dx+dy*dy<=5*5*dpi*dpi)cursorAlpha=Math.Max(cursorAlpha,a);
                                if(y==0||x==0||y==h-1||x==w-1)peakEdge=Math.Max(peakEdge,a);
                            }
                        }
                    }finally{b.UnlockBits(data);}
                    if(cursorAlpha>=36){obscured++;hotspots[id]++;}
                    if(peakEdge>=36){edge++;edgeHits[id]++;}
                    max=Math.Max(max,cursorAlpha);pr=Math.Max(pr,peakEdge);all++;
                }
            }
        }
        Console.WriteLine("DIB samples {0}, cursor overlap {1} peak {2}, clipped edges {3} peak {4}",all,obscured,max,edge,pr);
        for(int id=1;id<=CardTracks.Count;id++)if(hotspots[id]+edgeHits[id]>0)
            Console.WriteLine(" #{0} pointer {1} edges {2}",id,hotspots[id],edgeHits[id]);
        Assert(max==0&&edge==0,"cursor obscured or image cropped");
    }
    static void Gaps(){
        var screen=new Rectangle(-22100,-21800,2450,1070);int middle=0;
        Assert(!SystemInformation.VirtualScreen.IntersectsWith(screen),"gap must remain outside the desktop");
        using(var anchor=new Anchor(screen))
        using(var layer=new DesktopCat.CardTrailLayer(anchor)){
            anchor.Show();
            Point empty=screen.Location;
            int x=screen.X+730,y=screen.Y+700;
            double t=10;
            foreach(int style in new[]{14,16,24,26,28,32}){
                layer.Stop();
                for(int f=0;f<30;f++)layer.Follow(style,"run",t+=.03,x+5*f,y,1,1,screen,empty,false);
                Assert(layer.Visible,"new links");
                for(int f=0;f<6;f++)layer.Follow(style,"pawLeft",t+=.03,x+145+15*f,y,1,1,screen,empty,false);
                for(int f=0;f<(style==26?7:6);f++)layer.Follow(style,"run",t+=.03,x+225+6*f,y,1,1,screen,empty,false);
                var run=Inspect<CardTrailRun>(layer,"run");
                var m=run.At(run.Count-2);var n=run.At(run.Count-1);
                var image=Inspect<Bitmap>(layer,"image");
                var b=Actual(layer);int fringe;
                int center=(int)((m.MidX+n.MidX)*.5)-b.X;
                int pixels=VisiblePixels(image,new Rectangle(center-3,0,7,b.Height),out fringe);
                Assert(n.MidX-m.MidX>90&&n.BreakBefore,"missing interrupted segment");
                middle+=pixels;
            }
            Assert(middle==0,"drew a line through the action");
            layer.Stop();
            for(int f=0;f<50;f++)layer.Follow(16,"run",t+=.031,x+7*f,y,3.5f,2.5f,screen,empty,false);
            Assert(layer.Visible,"scaled layer");
            layer.Follow(16,"run",t+=.01,x+352,y,4.2f,3,screen,empty,false);
            Assert(!layer.Visible,"DPI switch left stale pixels");
            for(int f=0;f<35;f++)layer.Follow(16,"run",t+=.033,x+352+8*f,y,4.2f,3,screen,empty,false);
            Assert(layer.Visible,"no marks on new DPI");
            layer.Follow(16,"run",t+=.001,x+632,y,4.2f,3,new Rectangle(screen.Right,screen.Top,800,600),empty,false);
            Assert(!layer.Visible,"monitor change left stale pixels");
            Console.WriteLine("No segment across action, DPI or workspace changes");
        }
    }

    static void Pace(){
        foreach(int fps in new[]{24,30,60,90,144}){
            int fast=0,slow=0;
            var normal=new DesktopCat.CardTrailPace();
            var busy=new DesktopCat.CardTrailPace();
            for(int i=0;i<fps*20;i++){
                double t=i/(double)fps;
                if(normal.Ready(t)){normal.Record(t,.001);if(t>=10)fast++;}
                if(busy.Ready(t)){busy.Record(t,.012);if(t>=10)slow++;}
            }
            Console.WriteLine("{0} Hz input, 1ms {1:0.0}Hz, 12ms {2:0.0}Hz",fps,fast/10.0,slow/10.0);
            Assert(fast<=361&&fast>=239&&slow>=198&&slow<=202,"unbounded frame rate "+fps);
        }
    }
    static unsafe void CleanDib(){
        var screen=new Rectangle(-22115,-21913,3000,1489);
        Assert(!SystemInformation.VirtualScreen.IntersectsWith(screen),"test must remain outside the desktop");
        using(var anchor=new Anchor(screen))
        using(var layer=new DesktopCat.CardTrailLayer(anchor))
        using(var fresh=new Bitmap(640,640,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(fresh))
        using(var ink=new CardTrailInk()){
            anchor.Show();
            Quality(g);int checkedCount=0;double time=1000;
            var run=Inspect<CardTrailRun>(layer,"run");
            for(int id=1;id<=CardTracks.Count;id++){
                float dpi=id%2==0?2.25f:1,unit=(id%3==0?1.54f:.64f)*dpi;
                double nudge=128*dpi;
                for(int f=0;f<22;f++){
                    double a=f*.21-id*.17;
                    float x=screen.Left+1260+(float)(nudge*Math.Sin(a));
                    float y=screen.Top+690+(float)(nudge*.87*Math.Cos(a));
                    var cursor=new Point((int)x-50,(int)y-18);
                    time+=.056;layer.Follow(id,"run",time,x,y,unit,dpi,screen,cursor,false);
                    if(!layer.Visible)continue;
                    Rectangle box=run.Bounds(640,screen);
                    Assert(Actual(layer)==box,"unexpected window region #"+id+" frame "+f);
                    g.Clear(Color.Transparent);run.Paint(g,ink,box,time,cursor,dpi);g.Flush(FlushIntention.Sync);
                    Rectangle zero=new Rectangle(Point.Empty,box.Size);
                    var data=fresh.LockBits(zero,ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
                    var img=Inspect<Bitmap>(layer,"image");
                    var active=img.LockBits(zero,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                    int dirty=0,fringe=0,peak=0;
                    try{
                        DesktopCat.CardTrailLayer.ClearTip(data.Scan0,data.Stride,box,cursor,dpi);
                        for(int py=0;py<zero.Height;py++){
                            uint* row=(uint*)((byte*)active.Scan0+py*active.Stride);
                            uint* expected=(uint*)((byte*)data.Scan0+py*data.Stride);
                            for(int px=0;px<zero.Width;px++){
                                uint c=row[px],alpha=c>>24;
                                if(c!=expected[px]){
                                    dirty++;
                                    peak=Math.Max(peak,Math.Abs((int)alpha-(int)(expected[px]>>24)));
                                }
                                if((c&255)>alpha||((c>>8)&255)>alpha||((c>>16)&255)>alpha)fringe++;
                            }
                        }
                    }finally{fresh.UnlockBits(data);img.UnlockBits(active);}
                    Assert(dirty==0&&fringe==0,"DIB #"+id+" frame "+f+" dirty "+dirty+" fringe "+fringe+" peak "+peak);checkedCount++;
                }
            }
            Console.WriteLine("Compared {0} changing window buffers",checkedCount);
            Assert(checkedCount>600,"missing DIB frames");
        }
    }

    static int Contrast(byte c,int a,int bg){return Math.Abs((c*255-bg*a)*198/65025);}
    static unsafe int CountLegible(Bitmap card,bool light){
        var b=card.LockBits(new Rectangle(Point.Empty,card.Size),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        int count=0;
        try{
            for(int y=0;y<card.Height;y++){
                byte* p=(byte*)b.Scan0+y*b.Stride;
                for(int x=0;x<card.Width;x++,p+=4){
                    int a=p[3];if(a<16)continue;
                    int r=Contrast(p[2],a,light?249:23);
                    int g=Contrast(p[1],a,light?251:40);
                    int blue=Contrast(p[0],a,light?255:62);
                    if(Math.Max(r,Math.Max(g,blue))>=26)count++;
                }
            }
        }finally{card.UnlockBits(b);}
        return count;
    }
    static void DesktopContrast(){
        const int W=360,H=84;
        using(var sheet=new Bitmap(W*4,(2*H+32)*((CardTracks.Count+3)/4)))
        using(var g=Graphics.FromImage(sheet))
        using(var ink=new CardTrailInk())
        using(var image=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var marks=Graphics.FromImage(image))
        using(var font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var navy=new SolidBrush(Color.FromArgb(23,40,62)))
        using(var pale=new SolidBrush(Color.FromArgb(249,251,255)))
        using(var alpha=new ImageAttributes())
        using(var log=new StreamWriter(Path.Combine(dir,"legible.tsv"),false,new System.Text.UTF8Encoding(true))){
            Quality(g);Quality(marks);
            g.Clear(Color.FromArgb(31,51,75));
            var opacity=new ColorMatrix();opacity.Matrix33=198f/255;alpha.SetColorMatrix(opacity);
            log.WriteLine("style\tname\tunit\tlight\tdark");
            int weakest=99999,weakestId=0;
            for(int id=1;id<=CardTracks.Count;id++){
                int x=(id-1)%4*W,y=(id-1)/4*(2*H+32);
                var run=new CardTrailRun();
                g.DrawString(id.ToString("00")+"   "+CardTracks.Name(id),font,Brushes.White,x+12,y+5);
                foreach(float unit in new[]{.46f,1.16f,1.54f}){
                    for(int i=0;i<=45;i++){
                        double phase=(i-45)*.12;
                        run.Advance(id,i/45.0,52+i*6,55+(float)Math.Sin(phase)*4,unit,1,"run",i==0);
                    }
                    marks.Clear(Color.Transparent);
                    run.Paint(marks,ink,new Rectangle(0,0,W,H),1.026,new Point(425,70),1);
                    marks.Flush(FlushIntention.Sync);
                    int bright=CountLegible(image,true),dark=CountLegible(image,false);
                    log.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}",id,CardTracks.Name(id),unit,bright,dark);
                    int min=Math.Min(bright,dark);
                    if(min<weakest){weakest=min;weakestId=id;}
                    if(unit!=1.16f)continue;
                    for(int theme=0;theme<2;theme++){
                        var rect=new Rectangle(x,y+32+H*theme,W,H);
                        g.FillRectangle(theme==0?pale:navy,rect);
                        g.DrawImage(image,rect,0,0,W,H,GraphicsUnit.Pixel,alpha);
                    }
                }
            }
            sheet.Save(Path.Combine(dir,"desktop-contrast.png"),ImageFormat.Png);
            Console.WriteLine("Min legible pixels on light and dark #{0} {1}",weakestId,weakest);
            Assert(weakest>=60,"illegible small trail");
        }
    }

    static unsafe long FlairDigest(Bitmap image){
        var data=image.LockBits(new Rectangle(Point.Empty,image.Size),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        long hash=0;
        try{
            for(int y=0;y<image.Height;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=0;x<image.Width;x++)if(row[x]!=0)
                    hash=unchecked(hash*31+row[x]*13+x*17+y);
            }
        }finally{image.UnlockBits(data);}
        return hash;
    }
    static void Flairs(bool stress){
        using(var image=new Bitmap(620,620,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(image)){
            Quality(g);
            g.TranslateTransform(310,425);
            int window=stress?60:6;
            var dt=new double[CardFlairs.Count*window];
            foreach(float scale in new[]{1f,2.9f}){
                int frames=0;g.ResetTransform();g.TranslateTransform(310,425);g.ScaleTransform(scale,scale);
                int gdi=Gdi,users=User,gen0=GC.CollectionCount(0);
                for(int id=1;id<=CardFlairs.Count;id++){
                    var pose=CardFlairs.PreviewPose(id,0,1,true);
                    string state=CardFlairs.State(id);
                    long frozen=0;
                    for(int n=0;n<window;n++){
                        g.Clear(Color.Transparent);
                        long t=Stopwatch.GetTimestamp();
                        CardFlairs.Paint(g,id,0,pose,.6+n*.027,state,n<2);g.Flush(FlushIntention.Sync);
                        dt[frames++]=(Stopwatch.GetTimestamp()-t)*1000.0/Stopwatch.Frequency;
                        if(n==0){frozen=FlairDigest(image);Assert(frozen!=0,"absent reduced flair #"+id);}
                        if(n==1)Assert(frozen==FlairDigest(image),"moving reduced flair #"+id);
                    }
                    g.Clear(Color.Transparent);CardFlairs.Paint(g,id,0,pose,.91,"disabled",false);
                    Assert(FlairDigest(image)==0,"stale aura #"+id);
                    CardFlairs.Paint(g,0,0,pose,.92,state,false);
                    Assert(FlairDigest(image)==0,"disabled aura #"+id);
                }
                Summary("auras "+scale,dt);
                Console.WriteLine("Aura GDI delta {0}, USER {1}, Gen0 {2}",Gdi-gdi,User-users,GC.CollectionCount(0)-gen0);
                Assert(Gdi<=gdi+2,"flair GDI growth");
            }
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            System.Threading.Thread.CurrentThread.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();dir=Path.GetFullPath(args.Length>0?args[0]:Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"trail-test"));Directory.CreateDirectory(dir);
            Snap("Start");
            bool stress=Array.IndexOf(args,"--stress")>=0;
            Pace();Gaps();Surface();CleanDib();PixelChecks();DesktopContrast();
            Flairs(stress);if(stress)Busy();
            Snap("End");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{process.Dispose();}
    }
}
#endif
