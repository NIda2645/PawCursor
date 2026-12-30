#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Pocket;

// Each run gets a fresh book. No window handle, capture, real pointer or audio.
internal static class CardSurfaceChecks
{
    [STAThread] static int Main(string[] args){
        try{
            if(args.Length<1||args.Length>2||String.IsNullOrWhiteSpace(args[0])||
                args[0].StartsWith("--")||args.Length==2&&args[1]!="--full")
                throw new ArgumentException("CardSurfaceChecks <isolated-directory> [--full]");
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            var elapsed=Stopwatch.StartNew();
            string dir=Path.Combine(Path.GetFullPath(args[0]),"surface-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            Console.WriteLine(dir);
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(dir);
            using(var log=File.CreateText(Path.Combine(dir,"surface.csv"))){
                log.AutoFlush=true;
                log.WriteLine("test,scale,clip,referenceMs,currentMs,meanDelta,maxDelta,channelsOver12");
                CardRoom.SurfaceRun(dir,log,args.Length==2);
            }
            Console.WriteLine("PASS card surfaces in {0:F2}s (render time is informational)",elapsed.Elapsed.TotalSeconds);
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}

internal sealed partial class CardRoom
{
    // Keep production fields private. Inspect the sampled jacket only for
    // storage and disposal here. The sampler has its own image tests.
    static T SurfaceField<T>(object item,string name){
        return (T)item.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(item);
    }
    static void SurfaceRequire(bool ok,string label){
        if(!ok)throw new InvalidOperationException(label);
    }
    static void SurfaceReleased(Bitmap image,string label){
        if(image==null)return;
        try{int w=image.Width;throw new InvalidOperationException(label+" retained "+w+"px bitmap");}
        catch(ArgumentException){}catch(ObjectDisposedException){}
    }
    Bitmap[] SurfaceJackets(bool populated){
        var images=new Bitmap[flatJackets.Length];
        SurfaceRequire(images.Length==4&&haveFlatJackets==populated,"jacket state");
        for(int i=0;i<images.Length;i++){
            var f=flatJackets[i];
            var b=images[i]=f==null?null:SurfaceField<Bitmap>(f,"image");
            SurfaceRequire((b!=null)==populated&&(b==null||(long)b.Width*b.Height<=384*1024),"jacket slot "+i);
        }
        return images;
    }
    List<Bitmap> SurfacePlanes(){
        var planes=new List<Bitmap>();
        SurfaceRequire(backs.Length==5,"back slot count");
        foreach(var s in backs)if(s!=null){
            if(s.Base!=null)planes.Add(s.Base);
            if(s.Ink!=null)planes.Add(s.Ink);
        }
        foreach(var b in planes)SurfaceRequire((long)b.Width*b.Height<=256*1024,"back plane limit");
        if(revealHalo!=null){
            SurfaceRequire((long)revealHalo.Width*revealHalo.Height<=875*300,"light plane limit");
            planes.Add(revealHalo);
        }
        return planes;
    }
    void SurfaceEmpty(string reason,List<Bitmap> previous){
        SurfaceRequire(SurfacePlanes().Count==0&&!skipBacks,reason);
        foreach(var b in previous)SurfaceReleased(b,reason);
    }

    // Timing excludes the comparison. An unchanged frame must be exact.
    // The vector reference permits only sparse antialias differences or
    // small changes in the two deliberately resampled soft gradients.
    sealed class SurfacePair : IDisposable
    {
        readonly TextWriter log;
        readonly Bitmap first,second;
        internal readonly float scale;
        internal SurfacePair(CardRoom room,float dpi,TextWriter writer){
            scale=dpi;log=writer;
            room.ClientSize=new Size((int)(W*dpi),(int)(H*dpi));
            first=new Bitmap(room.ClientSize.Width,room.ClientSize.Height,PixelFormat.Format32bppPArgb);
            second=new Bitmap(first.Width,first.Height,PixelFormat.Format32bppPArgb);
        }
        public void Dispose(){first.Dispose();second.Dispose();}
        internal void Paint(CardRoom room){
            using(var g=Graphics.FromImage(first))room.PaintRoom(g,scale);
        }
        internal unsafe void Compare(string phase,bool clip,Action<Graphics,bool> draw,
                                     double meanLimit=0,int peakLimit=0,int rareLimit=0){
            var box=new Rectangle(0,0,first.Width,first.Height);
            var cut=clip?new Rectangle(box.Width/5+3,box.Height/3+1,box.Width*3/5-7,box.Height*2/5-3):box;
            var timer=new Stopwatch();
            double reference=0;
            for(int i=0;i<2;i++)using(var g=Graphics.FromImage(i==0?first:second)){
                g.Clear(Color.Magenta);
                if(clip)g.SetClip(cut);
                timer.Restart();draw(g,i==0);g.Flush(FlushIntention.Sync);timer.Stop();
                if(i==0)reference=timer.Elapsed.TotalMilliseconds;
            }
            long delta=0;int peak=0,rare=0;
            BitmapData a=null,b=null;
            try{
                a=first.LockBits(box,ImageLockMode.ReadOnly,first.PixelFormat);
                b=second.LockBits(box,ImageLockMode.ReadOnly,second.PixelFormat);
                for(int y=0;y<box.Height;y++){
                    int* p=(int*)((byte*)a.Scan0+y*a.Stride);
                    int* q=(int*)((byte*)b.Scan0+y*b.Stride);
                    for(int x=0;x<box.Width;x++){
                        if(clip&&(x<cut.Left||x>=cut.Right||y<cut.Top||y>=cut.Bottom)&&q[x]!=unchecked((int)0xffff00ff))
                            throw new InvalidOperationException(phase+" escaped clip at "+x+","+y+" scale "+scale);
                        if(p[x]==q[x])continue;
                        for(int c=0;c<32;c+=8){
                            int d=Math.Abs(((p[x]>>c)&255)-((q[x]>>c)&255));
                            delta+=d;if(d>peak)peak=d;if(d>12)rare++;
                        }
                    }
                }
            }finally{
                if(a!=null)first.UnlockBits(a);
                if(b!=null)second.UnlockBits(b);
            }
            var mean=delta/(4.0*cut.Width*cut.Height);
            log.WriteLine("{0},{1},{2},{3:F3},{4:F3},{5:F7},{6},{7}",phase,scale,clip,reference,
                timer.Elapsed.TotalMilliseconds,mean,peak,rare);
            SurfaceRequire(mean<=meanLimit&&peak<=peakLimit&&rare<=rareLimit,
                phase+" at "+scale+" clip="+clip+" mean="+mean+" peak="+peak+" over12="+rare);
        }
    }

    void SurfacePaper(SurfacePair pair){
        foreach(bool clip in new[]{false,true})pair.Compare("paper",clip,delegate(Graphics g,bool original){
            if(original){
                g.ScaleTransform(pair.scale,pair.scale);PenKit.Quality(g);
                Shade(g,R(0,0,W,H),C(0xfffdf7),C(0xfff1dc),90,0);
            }else SurfaceRequire(wash.Paint(g,pair.scale),"unsupported paper scale");
        });
        var colors=SurfaceField<List<Color>>(wash,"colors");
        var stops=SurfaceField<List<int>>(wash,"stops");
        SurfaceRequire(colors.Count>1&&colors.Count<=64&&stops.Count==colors.Count+1&&
            stops[0]==0&&stops[colors.Count]==(int)Math.Ceiling(H*pair.scale),"paper row accumulation");
        using(var tiny=new Bitmap(8,8))using(var g=Graphics.FromImage(tiny)){
            SurfaceRequire(!wash.Paint(g,0)&&!wash.Paint(g,6),"unsafe paper scale");
            g.PageScale=2;
            SurfaceRequire(!wash.Paint(g,pair.scale),"non-unit paper scale");
            g.PageScale=1;
            g.TranslateTransform(1,1);
            SurfaceRequire(!wash.Paint(g,pair.scale),"translated paper");
        }
    }
    void SurfaceFan(SurfacePair pair,float progress,bool clip){
        pair.Compare("fan-"+progress,clip,delegate(Graphics g,bool reference){
            wash.Paint(g,pair.scale);
            g.ScaleTransform(pair.scale,pair.scale);PenKit.Quality(g);hits.Clear();
            for(int i=0;i<5;i++){
                if(!reference){DealOne(g,i,progress,-1);continue;}
                // Independent full shadow and reverse. No overlap culling.
                float x,y,a;DealPosition(i,progress,0,0,out x,out y,out a);
                var saved=g.Save();g.TranslateTransform(x,y);g.RotateTransform(a);
                g.ScaleTransform(.785f,.785f);g.TranslateTransform(-120,-168);
                Drop(g,R(1,1,238,334),18,2);
                Reverse(g,book.Current(i).Edition,i);
                g.Restore(saved);
            }
        },.065,32,12);
    }
    void SurfaceFront(SurfacePair pair,bool clip){
        // Compare against an uncut shadow. Keep the product's formatting
        // outside this check by clipping just before each status label.
        int mask=book.Mask;
        book.Mask=31;
        try{
            pair.Compare("front",clip,delegate(Graphics g,bool reference){
                wash.Paint(g,pair.scale);g.ScaleTransform(pair.scale,pair.scale);PenKit.Quality(g);hits.Clear();
                for(int i=0;i<5;i++){
                    float x,y,a;DealPosition(i,1,0,0,out x,out y,out a);
                    var saved=g.Save();
                    g.SetClip(R(0,0,W,y+144),CombineMode.Intersect);
                    if(reference){
                        g.TranslateTransform(x,y);g.ScaleTransform(.785f,.785f);g.TranslateTransform(-120,-168);
                        Drop(g,R(1,1,238,334),18,2);
                        Front(g,book.Current(i),false);
                    }else DealOne(g,i,1,-1);
                    g.Restore(saved);
                }
            });
        }finally{book.Mask=mask;}
    }
    void SurfaceLight(SurfacePair pair,float lift,bool clip,int rank=5,float x=540){
        pair.Compare("light-"+rank+"-"+x+"-"+lift,clip,delegate(Graphics g,bool reference){
            wash.Paint(g,pair.scale);g.ScaleTransform(pair.scale,pair.scale);PenKit.Quality(g);
            skipBacks=reference;
            try{SpotlightArt(g,rank,x,366,lift);}finally{skipBacks=false;}
        },clip?.5:.26,6);
        SurfaceRequire((revealHalo!=null)==(pair.scale>=.9f),"light scale fallback");
    }
    void SurfaceStable(SurfacePair pair,bool clip){
        pair.Compare(reduce?"reduced":"stable",clip,delegate(Graphics g,bool first){
            if(reduce&&!first)now+=.37;
            PaintRoom(g,pair.scale);
        });
    }
    void SurfaceList(SurfacePair pair,bool full){
        SurfacePaper(pair);
        foreach(float p in full?new[]{.01f,.12f,.28f,.41f,.49f,.5f,.79f}:new[]{.11f,.39f}){
            SurfaceFan(pair,p,false);
            if(p<.5f)SurfaceFan(pair,p,true);
        }
        var before=SurfacePlanes();
        SurfaceFan(pair,1,false);
        var current=SurfacePlanes();
        SurfaceRequire(current.Count==(pair.scale>2?0:7),"expected seven planes at "+pair.scale);
        foreach(var b in before)if(!current.Contains(b))SurfaceReleased(b,"rescale");
        SurfaceFan(pair,1,true);
        SurfaceStable(pair,false);SurfaceStable(pair,true);
        SurfaceRequire(current.TrueForAll(SurfacePlanes().Contains),"stable backs rebuilt");
        if(current.Count>0){
            var prev=backs[0].Base;
            book.Current(0).Edition=5;pair.Paint(this);
            SurfaceReleased(prev,"rank changed");
            SurfaceRequire(backs[0].Ink!=null&&SurfacePlanes().Count==8,"rank promotion");
            prev=backs[0].Ink;
            book.Current(0).Edition=0;pair.Paint(this);
            SurfaceReleased(prev,"rank demotion");
        }
        SurfaceLight(pair,1,false);
        var halo=revealHalo;
        SurfaceLight(pair,1,true);
        SurfaceRequire(halo==revealHalo,"stable light rebuilt");
        SurfaceLight(pair,.47f,true);
        SurfaceLight(pair,.8f,false,2,206.75f);
        SurfaceLight(pair,.95f,true,4,864.25f);
        pair.Paint(this);SurfaceReleased(halo,"light ended");
        SurfaceFront(pair,false);SurfaceFront(pair,true);
        pair.Paint(this);
    }
    void SurfaceMarket(TextWriter log,float[] scales,bool close){
        Advance(4);mx=65;
        Bitmap[] prior=null;
        foreach(float dpi in scales)using(var pair=new SurfacePair(this,dpi,log)){
            pair.Paint(this);
            var current=SurfaceJackets(true);
            if(prior!=null)foreach(var b in prior)if(Array.IndexOf(current,b)<0)SurfaceReleased(b,"resized jacket");
            prior=current;
        }
        if(close){
            var sources=(Bitmap[])jackets.Clone();
            Dispose();
            foreach(var b in sources)SurfaceReleased(b,"closed jacket source");
        }else StartPage(Album);
        SurfaceJackets(false);
        foreach(var b in prior)SurfaceReleased(b,"leave market");
    }
    void SurfaceLifecycle(TextWriter log,bool full){
        SurfaceMarket(log,new[]{1.25f,1.5f,2f},false);
        StartPage(Pack);
        using(var pair=new SurfacePair(this,1.5f,log)){
            pair.Paint(this);
            var openJackets=SurfaceJackets(true);
            Do("open");SurfaceRequire(book.Pending,"pack did not open");
            Advance(fanAt+.08);pair.Paint(this);
            SurfaceJackets(false);
            foreach(var b in openJackets)SurfaceReleased(b,"fan began");
            Advance(fanAt+.8);
            if(reduce){
                SurfaceStable(pair,false);SurfaceStable(pair,true);
                Do("flip4");Advance(now+.12);SurfaceStable(pair,false);
                SurfaceRequire(book.IsOpen(4)&&SurfacePlanes().Count==0,"reduced surfaces");
                return;
            }
        }
        // Force every printing process without relying on a particular draw.
        int[] grades={0,1,3,4,5};
        for(int i=0;i<5;i++)book.Current(i).Edition=grades[i];
        foreach(float dpi in full?new[]{.8f,1f,1.25f,1.5f,1.75f,2f,2.25f}:new[]{1.25f,1.5f,2f})
            using(var pair=new SurfacePair(this,dpi,log))SurfaceList(pair,full);

        using(var pair=new SurfacePair(this,2f,log)){
            for(int i=0;i<5;i++)book.Current(i).Edition=5;
            for(int k=0;k<(full?12:3);k++){
                pair.Paint(this);
                var planes=SurfacePlanes();
                SurfaceRequire(planes.Count==10,"ten high-grade surfaces");
                if(k%2==0){
                    Advance(now+6.3);
                    SurfaceEmpty("idle",planes);
                }else{
                    StartPage(Album);SurfaceEmpty("page change",planes);StartPage(Pack);
                }
            }
            pair.Paint(this);
            var revealed=backs[4].Base;
            Do("flip4");Advance(burstAt+.1);pair.Paint(this);
            SurfaceRequire(book.IsOpen(4)&&backs[4]==null&&revealHalo!=null&&SurfacePlanes().Count==9,"first reveal");
            SurfaceReleased(revealed,"revealed slot");
            var active=SurfacePlanes();
            // OS exposure can request a repaint while the clock is paused.
            // Emulate that state without showing a real window.
            liveWindow=true;
            try{
                StillRoom();SurfaceEmpty("paused reveal",active);
                pair.Paint(this);
                SurfaceRequire(SurfacePlanes().Count==0&&!watch.IsRunning,"paused repaint retained surfaces");
            }finally{liveWindow=false;watch.Start();}
            pair.Paint(this);active=SurfacePlanes();
            SurfaceRequire(active.Count==9&&revealHalo!=null,"resume reveal");
            StartPage(Album);SurfaceEmpty("left during light",active);StartPage(Pack);
            Advance(now+1);pair.Paint(this);
            Do("flip3");Advance(burstAt+.4);pair.Paint(this);
            var light=revealHalo;
            SurfaceRequire(light!=null,"second reveal");
            Advance(burstAt+.86);pair.Paint(this);SurfaceReleased(light,"expired reveal");
            Do("flip2");Advance(burstAt+.2);pair.Paint(this);
            active=SurfacePlanes();
            SurfaceRequire(active.Count==5&&revealHalo!=null,"close during light");
            Dispose();
            SurfaceEmpty("disposed",active);
        }
    }
    internal static void SurfaceRun(string root,TextWriter log,bool full){
        foreach(string test in new[]{"normal","reduced","market"}){
            var dir=Directory.CreateDirectory(Path.Combine(root,test)).FullName;
            using(var room=new CardRoom(new CardBook(dir,new Random(433)),test=="reduced",0)){
                room.HandleCreated+=delegate{throw new InvalidOperationException("Unexpected real window");};
                if(test=="market")room.SurfaceMarket(log,new[]{1.5f},true);
                else room.SurfaceLifecycle(log,full);
                SurfaceRequire(!room.Visible&&!room.IsHandleCreated,"window created");
            }
            Console.WriteLine("PASS "+test);
        }
    }
}
#endif
