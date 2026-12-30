#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

internal sealed partial class Cat
{
    // The cover is printed at two samples per point. Evaluate the same
    // pixel footprint as the desktop renderer through an inverse transform.
    internal static unsafe bool PrintInMotion(Bitmap src,Bitmap dst,Matrix pose){
        if(!pose.IsInvertible)return false;
        float[] f;
        using(var m=pose.Clone()){m.Invert();f=m.Elements;}
        // Footprint covers up to four texels. Smaller introductory
        // packets still use the full GDI+ minification filter.
        double size=Math.Max(1,2*Math.Sqrt(f[0]*f[0]+f[1]*f[1]));
        if(!(size<=3))return false;
        Footprint* taps=stackalloc Footprint[256];
        for(int i=0;i<256;i++)taps[i]=new Footprint(i/256.0,size);
        int sw=src.Width,sh=src.Height,dw=dst.Width,dh=dst.Height;
        // Advance the inverse mapping in 16.16 fixed point. Device
        // coordinates already include the print's offset in its slot.
        int stepX=(int)Math.Round(131072.0*f[0]),stepY=(int)Math.Round(131072.0*f[1]);
        var read=src.LockBits(new Rectangle(0,0,sw,sh),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        try{
            var write=dst.LockBits(new Rectangle(0,0,dw,dh),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
            try{
                int stride=read.Stride/4;
                uint* origin=(uint*)read.Scan0;
                uint* edge=stackalloc uint[16];
                for(int y=0;y<dh;y++){
                    int* dest=(int*)((byte*)write.Scan0+y*write.Stride);
                    int x0=(int)Math.Round(131072.0*(y*(double)f[2]+f[4])-32768);
                    int y0=(int)Math.Round(131072.0*(y*(double)f[3]+f[5])-32768);
                    for(int x=0;x<dw;x++,x0+=stepX,y0+=stepY){
                        int left=(x0>>16)-1,top=(y0>>16)-1;
                        if(left>=sw||left<=-4||top>=sh||top<=-4){dest[x]=0;continue;}
                        var a=taps[(x0>>8)&255];var b=taps[(y0>>8)&255];
                        if(left>=0&&left<=sw-4&&top>=0&&top<=sh-4){
                            a.first=left;dest[x]=b.Sample(origin+stride*top,stride,a);
                        }else{
                            // Supply transparent padding for a sample whose
                            // footprint straddles any edge of the print.
                            for(int v=0;v<4;v++)for(int u=0;u<4;u++)
                                edge[v*4+u]=(uint)(top+v)<sh&&(uint)(left+u)<sw?origin[stride*(top+v)+left+u]:0;
                            a.first=0;dest[x]=b.Sample(edge,4,a);
                        }
                    }
                }
            }finally{dst.UnlockBits(write);}
        }finally{src.UnlockBits(read);}
        return true;
    }
}
#endif
