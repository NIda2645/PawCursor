using System;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Pocket;

namespace Pocket
{
    // Use only generated imagery in tests. This DC never refers to a screen.
    internal sealed class SampleDocument : IDisposable
    {
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
        IntPtr dc,dib,original;
        public SampleDocument(Bitmap sample)
        {
            dc=CreateCompatibleDC(IntPtr.Zero);
            dib=sample.GetHbitmap();
            original=SelectObject(dc,dib);
            Verify.Check(dc!=IntPtr.Zero && dib!=IntPtr.Zero && original!=IntPtr.Zero,"test DC");
        }
        public SpaceMap Scan(Rectangle region,RectangleF mask,out long transfer)
        {return LocalContrast.Read(dc,region,mask,out transfer);}
        public SpaceMap Scan(Rectangle region)
        {
            long transfer;
            return Scan(region,RectangleF.Empty,out transfer);
        }
        public void Dispose()
        {
            SelectObject(dc,original);DeleteObject(dib); DeleteDC(dc);
        }
    }

    internal static class SpaceChecks
    {
        public static Bitmap Sheet(int width,int height,int mode)
        {
            var bmp=new Bitmap(width,height);
            using(Graphics g=Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(248,249,251));
                if(mode==0)return bmp;
                int end=mode==1?height/2:height;
                using(var pen=new Pen(Color.FromArgb(30,41,57),2))
                {
                    for(int i=10;i<end-4;i+=14)
                        for(int x=4;x<width-9;x+=9)
                            if((x+7*i)%23<19)
                            {
                                g.DrawLine(pen,x,i,x+4,i-7);
                                g.DrawLine(pen,x+4,i-7,x+6,i);
                            }
                }
            }
            return bmp;
        }

        static double Ms(long ticks){return 1000.0*ticks/Stopwatch.Frequency;}
        static void Measure(int mode,int w,int h)
        {
            using(var sample=Sheet(w,h,mode))
            using(var doc=new SampleDocument(sample))
            {
                const int runs=600;
                var times=new long[runs];var core=new long[runs];var copy=new long[runs];
                Rectangle patch=new Rectangle(0,0,w,h);
                var probe=doc.Scan(patch);
                if(mode==1)
                {
                    Verify.Check(probe.Cost(new RectangleF(0,0,w,h*.4f))>.65,"top text");
                    Verify.Check(probe.Cost(new RectangleF(0,h*.6f,w,h*.4f))<.03,"bottom blank");
                }
                int gdi=Verify.Gdi;
                for(int i=-32;i<runs;i++)
                {
                    long t=Stopwatch.GetTimestamp(),transfer;
                    var map=doc.Scan(patch,RectangleF.Empty,out transfer);
                    var mouse=new Vec(w/2,h/2);
                    var plan=new RestingPlace(Partner.New(0,0),patch,mouse,mouse,false,1,1.16,0,true,false,RectangleF.Empty,map);
                    Vec pt=plan.Find();
                    long total=Stopwatch.GetTimestamp()-t;
                    Verify.Check(map!=null && pt.Y>0,"memory sample");
                    if(i<0)continue;
                    times[i]=total;core[i]=total-transfer;copy[i]=transfer;
                }
                Array.Sort(times);Array.Sort(core);Array.Sort(copy);
                Console.WriteLine("scene {0} {1}x{2} 600 calls. synthetic GDI median {3:F3}, analysis+choice+cleanup median {4:F3}, total median {5:F3}, p95 {6:F3} ms. GDI delta {7}",
                    mode,w,h,Ms(copy[runs/2]),Ms(core[runs/2]),Ms(times[runs/2]),Ms(times[(int)(runs*.95)]),Verify.Gdi-gdi);
                Verify.Check(Verify.Gdi<=gdi+2,"GDI leak");
            }
        }
        // Generated dark/light sheets have a band of text directly above the
        // pointer and clear space below. The partner should choose the latter.
        static void Placement()
        {
            var bounds=new Rectangle(0,0,1440,852);
            var p=new Point(725,421);
            var v=new Vec(p.X,p.Y);
            int passes=0;
            foreach(Partner pick in new[]{Partner.New(0,0),Partner.New(1,0),Partner.New(2,25),Partner.New(2,40),Partner.New(3,0)})
                for(int size=0;size<3;size++)
                {
                    Partner role=pick;role.Size=size;
                    Rectangle region=LocalContrast.Patch(p,bounds,1,role);
                    SpaceMap map;
                    using(var sheet=Sheet(region.Width,region.Height,1))
                    using(var doc=new SampleDocument(sheet))
                    {
                        map=doc.Scan(new Rectangle(0,0,region.Width,region.Height));
                        var translated=new SpaceMap(region);
                        Array.Copy(map.Edges,translated.Edges,translated.Edges.Length);
                        map=translated;
                    }
                    var guide=new DesktopGuide();
                    var cat=new Kitten();
                    var cast=new Companions();
                    RectangleF rest=RectangleF.Empty;
                    for(int n=0;n<480;n++)
                    {
                        if(n==143)Verify.Check(guide.Footprint.Bottom<p.Y,"baseline should be above");
                        if(n==144)guide.Nearby=map;
                        var f=new FrameInput{dt=1.0/60,time=1+n/60.0,x=p.X,y=p.Y,unit=role.CatScale,reset=n==0};
                        if(role.Kind==0)guide.Cat(cat,role,bounds,1,f);
                        else guide.Cast(cast,role,bounds,1,f);
                        Verify.Check(guide.Alpha==255,"sampling caused a blink");
                        if(n==390)rest=guide.Footprint;
                    }
                    Verify.Check(guide.Footprint.Top>=p.Y+15,"did not choose blank area "+role.Serialize()+" "+guide.Footprint);
                    Verify.Check(Math.Abs(rest.X-guide.Footprint.X)<6,"repeated relocation");
                    passes++;
                }
            Console.WriteLine("PASS  {0} generated document placements, 5 roles and 3 sizes",passes);
        }
        static void Timing()
        {
            var gate=new SamplingGate();
            Point p=new Point(304,220);
            int scans=0;
            for(int i=0;i<7200;i++)
                if(gate.Consider(i/120.0,p,1,false,false,false))scans++;
            Verify.Check(scans==1,"stationary repeated");
            gate.Reset();
            for(int i=0;i<3600;i++)
            {
                double now=61+i/120.0;
                Verify.Check(!gate.Consider(now,new Point(i%1000,i/1000),1,false,false,false),"motion sampled");
            }
            for(int i=0;i<400;i++)Verify.Check(!gate.Consider(92+i*.01,p,1,true,true,false),"drag sampled");
            gate.Complete(96,10,true);
            Verify.Check(!gate.Consider(100,p,1,false,false,false),"missed cooldown");
            Verify.Check(gate.Consider(101.1,p,1,false,false,false),"did not recover");
            gate.Complete(101.1,9,true);
            Verify.Check(!gate.Consider(131,p,1,false,true,false) &&
                         !gate.Consider(161,p,1,false,false,false),"slow reads repeated");
            Verify.Check(gate.Consider(162,p,1,false,false,false),"long cooldown did not recover");
            gate.Complete(162,1,false);
            Verify.Check(gate.Cooling(221.9),"read failure should back off");
            gate.Reset();
            double previous=0;
            for(int i=0;i<12000;i++)
            {
                double now=230+i*.01;
                if(!gate.Consider(now,new Point((i/30)%2*100,0),1,false,false,false))continue;
                Verify.Check(now-previous>=1,"rate limit");previous=now;
            }
            Verify.Check(previous>346,"not sampling");
            Console.WriteLine("PASS  no recurring scan while idle, no dragging scans, max 1/sec, slow and failed read cooldown");
        }
        static void Masking()
        {
            // If the overlay is present, its own outline must never be
            // mistaken for text. Lines on either side are valid evidence.
            var patch=new Rectangle(0,0,480,380);
            var box=new Rectangle(182,35,167,120);
            for(int scene=0;scene<3;scene++)
            using(var image=Sheet(patch.Width,patch.Height,scene==1?1:0))
            {
                using(var g=Graphics.FromImage(image))
                {
                    if(scene==2)
                    {
                        g.Clear(Color.FromArgb(23,24,33));
                        using(var ink=new Pen(Color.FromArgb(58,53,71),2))
                            for(int i=4;i<188;i+=7)g.DrawLine(ink,0,i,480,i);
                    }
                    g.FillEllipse(Brushes.DarkOrange,box);
                }
                using(var doc=new SampleDocument(image))
                {
                    long transfer;
                    var masked=doc.Scan(patch,box,out transfer);
                    double cost=masked.Cost(box);
                    Verify.Check(scene==0?cost<.05:cost>.22,"incorrectly treated our own figure as text, scene "+scene+" cost "+cost);
                    Verify.Check(masked.Cost(new RectangleF(175,241,154,116))<.05,"blank area detection");
                }
            }
            Console.WriteLine("PASS  masked overlay, solid, light and dark rows");
        }
        static void Worker()
        {
            // Hold an artificial read, switch windows, and release the old
            // answer. The animation thread must never wait on or apply it.
            int calls=0;
            var area=new Rectangle(0,0,1440,852);
            var mouse=new Point(770,425);
            var role=Partner.New(0,0);
            using(var started=new System.Threading.ManualResetEventSlim())
            using(var release=new System.Threading.ManualResetEventSlim())
            {
                var source=new SpaceProbe(delegate(Rectangle patch,RectangleF mask)
                {
                    System.Threading.Interlocked.Increment(ref calls);
                    started.Set();
                    if(!release.Wait(3000))throw new InvalidOperationException("reader held too long");
                    return new SpaceMap(patch);
                });
                Func<double,int,SpaceMap> tick=delegate(double now,int id)
                {
                    return source.Update(now,mouse,area,1,role,false,false,new IntPtr(id),RectangleF.Empty);
                };
                tick(0,1); tick(.25,1);
                Verify.Check(started.Wait(2000),"worker failed to start");
                for(int i=0;i<2000;i++)Verify.Check(tick(2+i*.001,2)==null,"stale result applied");
                Verify.Check(calls==1 && source.Gate.Count==0,"queued duplicate");
                release.Set();
                Verify.Check(System.Threading.SpinWait.SpinUntil(delegate {
                    Verify.Check(tick(4,2)==null,"answer from wrong window");
                    return source.Gate.Count>0;
                },2000),"result not observed");
                Verify.Check(System.Threading.SpinWait.SpinUntil(delegate{return tick(70,2)!=null;},2000),"no valid result");
                Verify.Check(calls==2,"duplicate reads");
                source.Stop();
            }
            Console.WriteLine("PASS  background sampling, single in-flight job and stale-window rejection");
        }
        static void NoSignal()
        {
            var mouse=new Vec(-510,220);
            Rectangle work=new Rectangle(-1440,-195,1440,852);
            Partner role=Partner.New(Partner.Cat,0);
            var region=LocalContrast.Patch(new Point(-510,220),work,1,role);
            Verify.Check(work.Contains(region),"negative screen origin");
            var first=new RestingPlace(role,work,mouse,new Vec(),false,1,1.16,0,true,false,RectangleF.Empty,null);
            Vec seat=first.Find();
            var map=new SpaceMap(region);
            for(int i=0;i<map.Edges.Length;i++)map.Edges[i]=(byte)(65+(i%34));
            var busy=new RestingPlace(role,work,mouse,seat,true,1,1.16,0,true,false,RectangleF.Empty,map);
            Verify.Check((busy.Find()-seat).Length<1,"busy wallpaper caused a move");
            Array.Clear(map.Edges,0,map.Edges.Length);
            var flat=new RestingPlace(role,work,mouse,seat,true,1,1.16,0,true,false,RectangleF.Empty,map);
            Verify.Check((flat.Find()-seat).Length<1,"solid color caused a move");
            Console.WriteLine("PASS  negative screen origin, no relocation on solid colors or dense noise");
        }
        public static void Run()
        {
            NoSignal();
            Timing();
            Placement();
            Masking();
            Worker();
        }
        public static void Benchmark()
        {
            Measure(0,480,380);
            Measure(1,480,380);
            Measure(2,480,380);
            Measure(1,960,760);
            Measure(2,1024,800);
        }
    }
}
