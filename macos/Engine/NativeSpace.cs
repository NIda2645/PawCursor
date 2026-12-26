using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Pocket;

// Executed only on SpaceProbe's worker. Coordinates in the simulation and
// its contrast map stay in points, also on Retina and scaled GTK displays.
internal sealed class NativeSpace
{
    [DllImport("PawApp", EntryPoint="PawReadSpace", CallingConvention=CallingConvention.Cdecl)]
    static extern unsafe int Mac(int display,int x,int y,int w,int h,int width,int height,int* pixels);
    [DllImport("PawLinux", EntryPoint="PawReadSpace", CallingConvention=CallingConvention.Cdecl)]
    static extern unsafe int X11(int display,int x,int y,int w,int h,int width,int height,int* pixels);

    readonly int display,left,top,scale;
    readonly int[] pixels=new int[SpaceMap.Width*SpaceMap.Height];

    public NativeSpace(in Tick q)
    {
        display=q.Display;
        left=q.Left;
        top=q.Top;
        scale=OperatingSystem.IsMacOS()?1:(int)Math.Clamp(q.Scale,1,2);
    }

    public unsafe SpaceMap Read(Rectangle area,RectangleF mask)
    {
        int x=(left+area.X)*scale,y=(top+area.Y)*scale;
        int w=area.Width*scale,h=area.Height*scale;
        const int width=SpaceMap.Width,height=SpaceMap.Height;
        fixed(int* buffer=pixels)
        {
            try
            {
                int valid=OperatingSystem.IsMacOS()?Mac(display,x,y,w,h,width,height,buffer):
                    OperatingSystem.IsLinux()?X11(display,x,y,w,h,width,height,buffer):0;
                return valid==1?LocalContrast.Summarize(buffer,area,mask):null;
            }
            finally { Array.Clear(pixels); }
        }
    }
}
