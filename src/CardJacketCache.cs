#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

internal sealed partial class CardRoom
{
    // The print can sit still, tilt under the cursor, or slide off the
    // screen. Only the rapid slide can reuse a print at an integer offset.
    enum JacketPose { Still, Tilt, Slide }
    sealed class FlatJacket : IDisposable
    {
        Bitmap image;
        float[] at;
        int left,top;
        public void Dispose(){
            if(image!=null)image.Dispose();
            image=null;at=null;
        }
        internal bool Draw(Graphics g,Bitmap source,JacketPose pose){
            bool falling=pose==JacketPose.Slide,live=pose==JacketPose.Tilt;
            int dx=0,dy=0;
            using(var m=g.Transform){
                var f=m.Elements;
                if(at==null||at[0]!=f[0]||at[1]!=f[1]||at[2]!=f[2]||at[3]!=f[3]||
                   !falling&&(at[4]!=f[4]||at[5]!=f[5])){
                    at=null;
                    float ux=f[0]*270,uy=f[1]*270,vx=f[2]*386,vy=f[3]*386;
                    left=(int)Math.Floor(f[4]+Math.Min(0,ux)+Math.Min(0,vx))-3;
                    top=(int)Math.Floor(f[5]+Math.Min(0,uy)+Math.Min(0,vy))-3;
                    int w=(int)Math.Ceiling(Math.Abs(ux)+Math.Abs(vx))+7;
                    int h=(int)Math.Ceiling(Math.Abs(uy)+Math.Abs(vy))+7;
                    // Four slots, at most 6 MiB total even on large monitors.
                    if(w<1||h<1||(long)w*h>384*1024)return false;
                    if(image==null||image.Width<w||image.Height<h||image.Width>w+58||image.Height>h+58){
                        Dispose();
                        int extra=live&&(long)(w+30)*(h+30)<=384*1024?30:0;
                        image=new Bitmap(w+extra,h+extra,PixelFormat.Format32bppPArgb);
                    }
                    m.Translate(-left,-top,MatrixOrder.Append);
                    if(!live||!Cat.PrintInMotion(source,image,m)){
                        using(var dest=Graphics.FromImage(image)){
                            Pocket.PenKit.Quality(dest);
                            dest.Clear(Color.Transparent);dest.Transform=m;
                            dest.DrawImage(source,new RectangleF(0,0,270,386));
                        }
                    }
                    at=f;
                }else if(falling){
                    dx=(int)Math.Round(f[4]-at[4]);dy=(int)Math.Round(f[5]-at[5]);
                }
            }
            var state=g.Save();
            try{
                g.ResetTransform();
                // A partial repaint can cut through the resampling kernel.
                // Keep GDI+'s original edge treatment at that boundary.
                if(!live&&!falling&&!g.VisibleClipBounds.Contains(new RectangleF(left,top,image.Width,image.Height)))return false;
                // DrawImageUnscaled still applies the source's physical DPI.
                // Here both rectangles must describe the same device pixels.
                g.DrawImage(image,new Rectangle(left+dx,top+dy,image.Width,image.Height),
                    0,0,image.Width,image.Height,GraphicsUnit.Pixel);
            }finally{g.Restore(state);}
            return true;
        }
    }

    readonly FlatJacket[] flatJackets=new FlatJacket[4];
    bool skipFlatJackets,haveFlatJackets;
    bool DrawFlatJacket(Graphics g,int k,JacketPose pose){
        if(skipFlatJackets||g.CompositingMode!=CompositingMode.SourceOver||g.PageScale!=1||
           g.PageUnit!=GraphicsUnit.Display&&g.PageUnit!=GraphicsUnit.Pixel)return false;
        if(flatJackets[k]==null)flatJackets[k]=new FlatJacket();
        haveFlatJackets=true;
        try{return flatJackets[k].Draw(g,jackets[k],pose);}
        catch(OutOfMemoryException){
            // The same print can always be drawn without a second surface.
            ClearFlatJackets();skipFlatJackets=true;return false;
        }
    }
    void ClearFlatJackets(){
        skipFlatJackets=haveFlatJackets=false;
        foreach(var jacket in flatJackets)if(jacket!=null)jacket.Dispose();
    }
}
#endif
