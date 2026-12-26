using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Pocket;

// Windows-only, opt-in. A private memory DC holds one downsampled patch for
// the duration of a single observation. The result contains no RGB values.
internal static class LocalContrast
{
    [StructLayout(LayoutKind.Sequential)]
    struct Header
    {
        public int size,width,height;
        public short planes,depth;
        public int format,length,x,y,used,important;
    }
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,ref Header info,uint usage,out IntPtr pixels,IntPtr file,int offset);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] static extern int SetStretchBltMode(IntPtr dc,int mode);
    [DllImport("gdi32.dll")] static extern bool StretchBlt(IntPtr dst,int x,int y,int w,int h,IntPtr src,int left,int top,int width,int height,uint op);
    [DllImport("gdi32.dll")] static extern bool GdiFlush();

    const int W=SpaceMap.Width,H=SpaceMap.Height;
    public static Rectangle Patch(Point p,Rectangle work,double scale,Partner role)
    {
        int w=Math.Min(Math.Min(work.Width,1024),(int)Math.Ceiling((role.Group?640:role.Duo?590:480)*scale));
        int h=Math.Min(Math.Min(work.Height,800),(int)Math.Ceiling((role.Size==2?452:380)*scale));
        int x=Math.Max(work.Left,Math.Min(work.Right-w,p.X-w/2));
        int y=Math.Max(work.Top,Math.Min(work.Bottom-h,p.Y-h/2));
        return new Rectangle(x,y,w,h);
    }
    public static SpaceMap Desktop(Rectangle patch,RectangleF mask)
    {
        IntPtr screen=GetDC(IntPtr.Zero);
        if(screen==IntPtr.Zero)return null;
        long ignored;
        try{return Read(screen,patch,mask,out ignored);}
        finally{ReleaseDC(IntPtr.Zero,screen);}
    }

    // Tests supply a memory DC containing a synthetic document. This also
    // lets the benchmark separate image transfer from contrast scoring.
    public static unsafe SpaceMap Read(IntPtr src,Rectangle area,RectangleF mask,out long transferTicks)
    {
        transferTicks=0;
        if(src==IntPtr.Zero || area.Width<=0 || area.Height<=0)return null;
        long start=Stopwatch.GetTimestamp();
        IntPtr dc=CreateCompatibleDC(src);
        if(dc==IntPtr.Zero)return null;
        IntPtr bits=IntPtr.Zero,dib=IntPtr.Zero,old=IntPtr.Zero;
        try
        {
            var info=new Header{size=40,width=W,height=-H,planes=1,depth=32};
            dib=CreateDIBSection(dc,ref info,0,out bits,IntPtr.Zero,0);
            if(dib==IntPtr.Zero || bits==IntPtr.Zero)return null;
            old=SelectObject(dc,dib);
            if(old==IntPtr.Zero || old==new IntPtr(-1))return null;
            // One transfer, COLORONCOLOR and SRCCOPY. No per-pixel OS calls
            // or requests to include transparent overlays.
            if(SetStretchBltMode(dc,3)==0 || !StretchBlt(dc,0,0,W,H,src,area.Left,area.Top,
                area.Width,area.Height,0x00CC0020) || !GdiFlush())return null;
            transferTicks=Stopwatch.GetTimestamp()-start;
            return Summarize((int*)bits,area,mask);
        }
        finally
        {
            if(bits!=IntPtr.Zero && dib!=IntPtr.Zero)
            {
                int* data=(int*)bits;
                for(int i=0;i<W*H;i++)data[i]=0;
            }
            if(old!=IntPtr.Zero && old!=new IntPtr(-1))SelectObject(dc,old);
            if(dib!=IntPtr.Zero)DeleteObject(dib);
            DeleteDC(dc);
        }
    }

    static int Edge(int a,int b)
    {
        if(a==b)return 0;
        int d=Math.Max(Math.Abs((a&255)-(b&255)),
            Math.Max(Math.Abs(((a>>8)&255)-((b>>8)&255)),Math.Abs(((a>>16)&255)-((b>>16)&255))));
        return d<10?0:d<31?1:3;
    }
    static unsafe SpaceMap Summarize(int* pixels,Rectangle region,RectangleF mask)
    {
        var map=new SpaceMap(region);
        const int n=SpaceMap.Tile;
        float dx=(float)region.Width/SpaceMap.Columns,dy=(float)region.Height/SpaceMap.Rows;
        for(int j=0;j<SpaceMap.Rows;j++)
            for(int i=0;i<SpaceMap.Columns;i++)
            {
                int index=j*SpaceMap.Columns+i;
                if(!mask.IsEmpty && mask.IntersectsWith(new RectangleF(region.Left+dx*i,region.Top+dy*j,dx,dy)))
                {
                    map.Edges[index]=255;
                    continue;
                }
                int score=0;
                for(int y=j*n;y<(j+1)*n && score<32;y++)
                {
                    int* row=pixels+y*W;
                    for(int x=i*n;x<(i+1)*n;x++)
                    {
                        int c=row[x];
                        if(x>0)score+=Edge(c,row[x-1]);
                        if(y>0)score+=Edge(c,row[x-W]);
                    }
                }
                map.Edges[index]=(byte)Math.Min(100,score*3);
            }
        if(!mask.IsEmpty)EstimateHiddenRows(map);
        return map;
    }

    // When the companion is already sitting on a line of text, its own
    // outline is not evidence. Check whether texture continues into both
    // edges of the hidden strip instead of reading through another window.
    static void EstimateHiddenRows(SpaceMap map)
    {
        const int stride=SpaceMap.Columns;
        for(int start=0;start<map.Edges.Length;start+=stride)
        {
            int first=start,last=start+stride-1;
            while(first<=last && map.Edges[first]!=255)first++;
            if(first>last)continue;
            while(last>first && map.Edges[last]!=255)last--;
            int a=0,b=0,na=Math.Min(5,first-start),nb=Math.Min(5,start+stride-1-last);
            for(int i=1;i<=na;i++)a+=map.Edges[first-i];
            for(int i=1;i<=nb;i++)b+=map.Edges[last+i];
            a/=Math.Max(1,na);b/=Math.Max(1,nb);
            int inferred=(2*Math.Min(a,b)+Math.Max(a,b))/3;
            for(int i=first;i<=last;i++)map.Edges[i]=(byte)inferred;
        }
    }
}

// Timing is driven by the existing animation ticks. No polling thread or
// recurring timer is created. Only one background transfer may be in flight.
internal sealed class SamplingGate
{
    Point focus,observed;
    bool tracking,dirty,sampled,blocked;
    double stableAfter,next,retry;
    int slowCount;
    public int Count {get; private set;}
    public double LastMs {get; private set;}
    public bool Failed {get; private set;}
    public bool Cooling(double now){return now<retry;}
    public void Reset()
    {
        tracking=sampled=dirty=blocked=false;
    }
    public bool Consider(double now,Point p,double scale,bool busy,bool changed,bool running)
    {
        if(!tracking)
        {
            tracking=dirty=true;focus=p;stableAfter=now+.16;
        }
        if(Math.Abs(p.X-focus.X)+Math.Abs(p.Y-focus.Y)>5*scale)
        {
            focus=p;stableAfter=now+.16;
        }
        if(busy || changed)
        {
            if(changed || !blocked)dirty=true;
            stableAfter=now+.50;
        }
        blocked=busy;
        if(sampled && Math.Abs(p.X-observed.X)+Math.Abs(p.Y-observed.Y)>61*scale)dirty=true;
        if(busy || running || !dirty || now<stableAfter || now<next || now<retry)return false;
        next=now+1.05;
        sampled=true;dirty=false;observed=p;
        return true;
    }
    public void Complete(double now,double ms,bool success)
    {
        Count++;LastMs=ms;Failed=!success;
        // Heavy desktop readback occurs on some integrated GPUs, remote
        // desktops and multi-adapter systems. Never immediately retry it.
        if(!success || ms>=25 || (ms>=8 && slowCount>=1))
        {
            retry=now+60;slowCount=0;
        }
        else if(ms>=8)
        {
            retry=now+5;slowCount++;
        }
        else slowCount=0;
    }
}

internal sealed class SpaceProbe
{
    internal delegate SpaceMap ReadPatch(Rectangle area,RectangleF mask);
    readonly ReadPatch read;
    public readonly SamplingGate Gate=new SamplingGate();
    Task<Result> pending;
    volatile int generation;
    bool active;
    Point submitted;
    IntPtr lastWindow;
    sealed class Result
    {
        public int Id;
        public SpaceMap Map;
        public double Ms;
    }
    public SpaceProbe() : this(LocalContrast.Desktop){}
    internal SpaceProbe(ReadPatch read){this.read=read;}
    public void Stop()
    {
        if(!active)return;
        active=false;
        generation++;
        Gate.Reset();
    }
    public SpaceMap Update(double now, Point mouse, Rectangle work, double scale, Partner role,
        bool busy, bool changed, IntPtr window, RectangleF mask)
    {
        if(!active){active=true;lastWindow=window;}
        changed|=lastWindow!=window;
        lastWindow=window;
        if(pending!=null && (busy || changed || Math.Abs(mouse.X-submitted.X)+Math.Abs(mouse.Y-submitted.Y)>9*scale))
            generation++;
        SpaceMap answer=null;
        if(pending!=null && pending.IsCompleted)
        {
            Result r;
            if(pending.IsFaulted)
            {
                // A failed sampling provider must not take down the desktop.
                pending.Exception.Handle(delegate(Exception ignored){return true;});
                r=new Result{Id=-1};
            }
            else r=pending.Result;
            pending=null;
            if(r!=null)
            {
                Gate.Complete(now,r.Ms,r.Map!=null);
                if(r.Id==generation && r.Ms<100 && !busy)answer=r.Map;
            }
        }
        if(!Gate.Consider(now,mouse,scale,busy,changed,pending!=null))return answer;
        submitted=mouse;
        int token=++generation;
        var region=LocalContrast.Patch(mouse,work,scale,role);
        long queuedAt=Stopwatch.GetTimestamp();
        pending=Task.Run(delegate
        {
            if(token!=generation || Stopwatch.GetTimestamp()-queuedAt>Stopwatch.Frequency/5)return (Result)null;
            var data=new Result{Id=token};
            long start=Stopwatch.GetTimestamp();
            try{data.Map=read(region,mask);}
            catch(ExternalException){data.Map=null;}
            catch(ArgumentException){data.Map=null;}
            catch(InvalidOperationException){data.Map=null;}
            catch(OutOfMemoryException){data.Map=null;}
            data.Ms=1000.0*(Stopwatch.GetTimestamp()-start)/Stopwatch.Frequency;
            return data;
        });
        return answer;
    }
}
