using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using Pocket;

// Windows-only, opt-in. A private memory DC holds one downsampled patch for
// the duration of a single observation. The result contains no RGB values.
internal static partial class LocalContrast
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

}
