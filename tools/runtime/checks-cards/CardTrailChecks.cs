#if PAW_CARD_LAB
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Pocket;

// Build with the runtime's normal PAW_CARD_LAB sources and /main:CardTrailChecks.
// Output goes to the supplied directory. No desktop profile is opened.
internal static partial class CardTrailChecks
{
    static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
    static void Check(bool ok,string note){if(!ok)throw new InvalidOperationException(note);}
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();
            string folder=args.Length>0?Path.GetFullPath(args[0]):Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"tracks");
            Directory.CreateDirectory(folder);
            Sheets(folder);
            Validate(folder);
            Console.WriteLine("Card trail checks passed");
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void Sheets(string folder){
        using(var sheet=new Bitmap(1416,296*((CardTracks.Count+3)/4)))
        using(var g=Graphics.FromImage(sheet))
        using(var f=new Font("Microsoft YaHei UI",21,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var s=new Font("Microsoft YaHei UI",14,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var white=new SolidBrush(C(0xfffaf1)))
        using(var dark=new SolidBrush(C(0x292c45)))
        using(var ink=new SolidBrush(C(0x4c3940)))
        using(var dim=new SolidBrush(C(0x746366))){
            PenKit.Quality(g);g.Clear(C(0xeae2db));
            for(int i=1;i<=CardTracks.Count;i++){
                int x=2+354*((i-1)%4),y=2+296*((i-1)/4);
                g.FillRectangle(white,x,y,350,292);
                g.DrawString(i.ToString("00")+"  "+CardTracks.Name(i),f,ink,x+12,y+6);
                g.DrawString(CardTracks.Description(i),s,dim,x+12,y+37);
                CardTracks.Preview(g,new RectangleF(x+18,y+49,212,179),i,1,true);
                CardTracks.Preview(g,new RectangleF(x+262,y+69,64,52),i,1,true);
                g.FillRectangle(dark,x+250,y+138,88,68);
                CardTracks.Preview(g,new RectangleF(x+262,y+146,64,52),i,1,true);
                g.FillRectangle(dark,x,y+220,350,72);
                CardTracks.Preview(g,new RectangleF(x+15,y+220,320,72),i,1,true);
            }
            sheet.Save(Path.Combine(folder,"01-cards.png"),ImageFormat.Png);
        }
    }

    static void Validate(string folder){
        ValidatePreviews();
        CheckSteps();
        DesktopSheet(folder);
        WindowCheck();
        Benchmark();
    }
    static void ValidatePreviews(){
        Check(CardTracks.Count>=26 && CardTracks.Name(0)==CardTracks.Name(255),"unknown trail");
        int[] tiers=new int[6];
        var hashes=new System.Collections.Generic.HashSet<long>();
        for(int i=1;i<=CardTracks.Count;i++){
            tiers[CardTracks.Tier(i)]++;
            Check(!String.IsNullOrWhiteSpace(CardTracks.Description(i)),"description "+i);
            long still=StampDigest(i,64,52,0,true);
            Check(hashes.Add(still),"identical art "+i);
            Check(still==StampDigest(i,64,52,3.61,true),"still preview moved "+i);
            Check(StampDigest(i,212,179,.07,false)!=StampDigest(i,212,179,1.19,false),"inert preview "+i);
            for(int f=0;f<42;f++){
                StampDigest(i,320,72,2.83*f/42,false);
                StampDigest(i,180,80,2.83*f/42,false);
                StampDigest(i,64,52,2.83*f/42,false);
                if(f%3==0)StampDigest(i,212,179,2.83*f/42,false);
            }
            StampDigest(i,84,42,.65,true);StampDigest(i,40,40,.8,false);
        }
        foreach(int n in tiers)Check(n>0,"missing rarity");
        Console.WriteLine("Unique gestures, clipped previews, animation, stills, six tiers checked");
    }
    static unsafe long StampDigest(int id,int w,int h,double t,bool still){
        using(var image=new Bitmap(w+14,h+12,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(image)){
                g.TranslateTransform(3,2);
                g.SetClip(new Rectangle(1,1,w+9,h+8));
                CardTracks.Preview(g,new RectangleF(4,4,w,h),id,t,still);
                using(var m=g.Transform)Check(m.OffsetX==3 && m.OffsetY==2 && g.ClipBounds.Left==1,"changed graphics state");
            }
            var bits=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadOnly,image.PixelFormat);
            int n=0,edge=0;
            long hash=19;
            try{
                for(int y=0;y<image.Height;y++){
                    uint* row=(uint*)((byte*)bits.Scan0+y*bits.Stride);
                    for(int x=0;x<image.Width;x++){
                        if(row[x]==0)continue;
                        n++;
                        if(x<7||x>=7+w||y<6||y>=6+h)throw new Exception("outside clip "+id);
                        if((row[x]>>24)>64 && (x==7||x==6+w||y==6||y==5+h))edge++;
                        hash=unchecked((hash*31+row[x])*17+x*11+y);
                    }
                }
            }finally{image.UnlockBits(bits);}
            Check(edge==0,"touches edge "+id+" "+w+"x"+h+" "+t+" ("+edge+")");
            Check(n>w*h*.006,"empty "+id+" "+w+"x"+h+" "+t);
            return hash;
        }
    }
    static void CheckSteps(){
        var run=new CardTrailRun();
        for(int i=0;i<90;i++)run.Advance(4,i*.016,10+i*3,0,1,1,"sit",false);
        Check(run.Count==0,"seated");
        for(int i=0;i<30;i++)run.Advance(4,1.5+i*.016,280+i*4,0,1,1,"walk",false);
        Check(run.Count>=3,"walk");
        var m=run.At(0);
        for(int i=1;i<run.Count;i++){
            var next=run.At(i);
            Check(m.Hand==-next.Hand&&m.Y*next.Y<0&&m.X<next.X,"left and right");
            m=next;
        }
        run.Advance(4,2,398,0,1,1,"idle",false);
        Check(run.At(0).X!=398,"moving footprints");
        for(int i=0;i<65;i++)run.Advance(4,2+i*.016,398,0,1,1,"idle",false);
        Check(run.Count==0,"expiry");
        for(int i=0;i<80;i++)run.Advance(4,3+i*.016,398+i*11,0,1,1,"run",false);
        Check(run.Count==CardTrailRun.Limit,"bounded count");
        run.Advance(4,4.28,-500,1080,1,1,"run",false);Check(run.Count==0,"warp");
        for(int i=0;i<16;i++)run.Advance(4,4.3+i*.016,-500-i*4,1080,1,1,"run",false);
        Check(run.Count!=0,"negative screen");
        var bounds=run.Bounds(640,new Rectangle(-1200,1000,1200,800));
        Check(bounds.Width>20&&bounds.Right<0,"negative coordinates");
        run.Advance(4,4.56,-570,1081,1,1,"run",true);Check(run.Count==0,"reset");
        run.Advance(4,4.58,-590,1081,1,1,"run",false);Check(run.Count==1,"fresh");
        run.Advance(8,4.6,-610,1081,1,1,"run",false);Check(run.Count==0,"switch");
        run.Advance(8,4.62,-630,1081,1,1,"run",false);
        run.Advance(8,4.64,-650,1081,2,2,"run",false);Check(run.Count==0,"new DPI");
        run.Advance(8,4.66,-680,1081,2,2,"run",false);
        run.Advance(0,4.68,-700,1081,2,2,"run",false);Check(run.Count==0,"off");
        Console.WriteLine("Walk, run, sit, expiry, reset, warp, display, DPI, swap and off checked");
    }

    static void DesktopSheet(string folder){
        MediaStore.VerifyAll();
        PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
        Outfits.Load(Path.Combine(folder,Guid.NewGuid().ToString("N")));
        int perColumn=(CardTracks.Count+1)/2;
        using(var sheet=new Bitmap(1020,224*perColumn))
        using(var g=Graphics.FromImage(sheet))
        using(var font=new Font("Microsoft YaHei UI",12,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var model=new Cat(2))
        using(var navy=new SolidBrush(C(0x272837)))
        using(var stamp=new CardTrailInk())
        using(var opacity=new ImageAttributes()){
            PenKit.Quality(g);g.Clear(C(0xf5f4f7));
            var mode=new ColorMatrix();mode.Matrix33=198f/255;
            opacity.SetColorMatrix(mode);
            for(int id=1;id<=CardTracks.Count;id++)for(int theme=0;theme<2;theme++){
                int x=(id-1)/perColumn*510,y=(id-1)%perColumn*224+theme*96;
                float unit=theme==0?.64f:1.16f;
                int row=theme==0?96:128;
                int footX=418,footY=theme==0?66:102;
                g.FillRectangle(theme==0?Brushes.White:navy,x,y,510,row);
                var run=new CardTrailRun();
                for(int f=0;f<=60;f++){
                    float a=(f-60)/60f;
                    run.Advance(id,f/60.0,footX+a*294,footY+5*(float)Math.Sin(a*7),unit,1,"run",false);
                }
                using(var trail=new Bitmap(510,row,PixelFormat.Format32bppPArgb)){
                    using(var paint=Graphics.FromImage(trail)){
                        PenKit.Quality(paint);
                        run.Paint(paint,stamp,new Rectangle(0,0,510,row),1,new Point(575,56),1);
                    }
                    g.DrawImage(trail,new Rectangle(x,y,510,row),0,0,510,row,GraphicsUnit.Pixel,opacity);
                }
                g.DrawString(id.ToString("00")+"   "+CardTracks.Name(id),font,theme==0?Brushes.DarkSlateGray:Brushes.White,x+16,y+row*.5f-8);
                var state=g.Save();
                g.SetClip(new Rectangle(x,y,510,row));
                g.TranslateTransform(x+footX,y+footY);
                g.ScaleTransform(unit,unit);
                var pose=Moves.Locomotion(1,.14,100);
                pose.yaw=Math.PI*.47;
                model.Draw(g,0,pose,1);
                g.Restore(state);
            }
            sheet.Save(Path.Combine(folder,"02-desktop.png"),ImageFormat.Png);
        }
    }

    [StructLayout(LayoutKind.Sequential)] struct Edge {public int left,top,right,bottom;}
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd,out Edge edge);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr handle,int index);
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowDisplayAffinity(IntPtr hwnd,out uint flags);
    [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr process,int kind);
    sealed class Anchor : Form{
        internal Anchor(){
            StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;TopMost=true;
            FormBorderStyle=FormBorderStyle.None;Bounds=new Rectangle(-22000,-22000,1,1);
        }
        protected override bool ShowWithoutActivation {get{return true;}}
        protected override CreateParams CreateParams{
            get{var p=base.CreateParams;p.ExStyle|=0x08000000;return p;}
        }
    }
    static void WindowCheck(){
        var screen=new Rectangle(-22000,-22000,1600,900);
        using(var host=new Anchor())
        using(var layer=new DesktopCat.CardTrailLayer(host)){
            host.Show();
            for(int i=0;i<45;i++)layer.Follow(10,"run",.01*i,-21920+i*3,-21600,1,1,screen,Point.Empty,false);
            Edge edge;
            Check(GetWindowRect(layer.Handle,out edge),"native window");
            Console.WriteLine("Visible "+layer.Visible+" native "+edge.left+","+edge.top+" to "+edge.right+","+edge.bottom);
            Check(layer.Visible && edge.right-edge.left>65,"layer presentation");
            Check(GetForegroundWindow()!=layer.Handle,"stole focus");
            const int flags=0x80000|0x20|0x80|0x08000000;
            Check((GetWindowLong(layer.Handle,-20)&flags)==flags,"window style");
            Check(SendMessage(layer.Handle,0x84,IntPtr.Zero,IntPtr.Zero).ToInt64()==-1,"hit test");
            layer.Follow(10,"run",.47,-21780,-21600,1,1,screen,Point.Empty,true);
            uint mode;
            bool privateLayer=GetWindowDisplayAffinity(layer.Handle,out mode)&&mode==0x11;
            Check(privateLayer||!layer.Visible,"private mode");
            Console.WriteLine("Layered window click-through OK. Capture flag 0x"+mode.ToString("x")+" visible="+layer.Visible);
            layer.Follow(10,"run",.52,-21773,-21600,1,1,screen,Point.Empty,false);
            Check(layer.Visible&&GetWindowDisplayAffinity(layer.Handle,out mode)&&mode==0,"resume public");
            host.Hide();
            Check(!layer.Visible,"hidden with host");
            host.Show();
            for(int i=0;i<15;i++)layer.Follow(10,"sit",.6+i*.01,-21500,-21600,1,1,screen,Point.Empty,false);
            Check(!layer.Visible,"stale trail after resuming");
            for(int i=0;i<15;i++)layer.Follow(10,"walk",.8+i*.01,-21500+i*2,-21600,1,1,screen,Point.Empty,false);
            Check(layer.Visible,"no trail after resuming");
            for(int i=0;i<55;i++)layer.Follow(10,"idle",1+i*.022,-21470,-21600,1,1,screen,Point.Empty,false);
            Check(!layer.Visible,"trail failed to expire");
            host.Dispose();
            Check(layer.IsDisposed,"surface not disposed with host");
        }
    }
    static void Benchmark(){
        using(var process=Process.GetCurrentProcess())
        using(var b=new Bitmap(640,220,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b))
        using(var ink=new CardTrailInk()){
            PenKit.Quality(g);
            var run=new CardTrailRun();
            var box=new Rectangle(0,0,b.Width,b.Height);
            int before=GetGuiResources(process.Handle,0);
            int collections=GC.CollectionCount(0);
            double worst=0;int design=0,frames=0;
            var total=Stopwatch.StartNew();
            for(int id=1;id<=CardTracks.Count;id++){
                for(int i=0;i<65;i++)run.Advance(id,.01*i,8+8*i,117,1.16f,1,"run",false);
                Check(run.Count==CardTrailRun.Limit,"insufficient benchmark contacts");
                var clock=Stopwatch.StartNew();
                for(int i=0;i<200;i++){
                    run.Paint(g,ink,box,.65+(i%8)*.026,Point.Empty,1);
                    frames++;
                }
                double avg=clock.Elapsed.TotalMilliseconds/200;
                if(avg>worst){worst=avg;design=id;}
            }
            total.Stop();
            int after=GetGuiResources(process.Handle,0);
            Check(after<=before+2,"GDI leak");
            Console.WriteLine("{0} full frames, mean {1:F3} ms, slowest mean #{2} {3:F3} ms, GDI {4} -> {5}, Gen0 {6}",
                frames,total.Elapsed.TotalMilliseconds/frames,design,worst,before,after,GC.CollectionCount(0)-collections);
        }
    }
}
#endif
