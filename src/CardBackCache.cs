#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

internal sealed partial class CardRoom
{
    // Call inside the lower card's saved graphics state, before positioning
    // it. The next card will cover this inset even at full rotation.
    static void ExcludeBack(Graphics g,float cx,float cy,float degrees,float scale){
        using(var m=g.Transform){
            g.TranslateTransform(cx,cy);g.RotateTransform(degrees);
            g.SetClip(R(-111*scale,-154*scale,222*scale,308*scale),CombineMode.Exclude);
            g.Transform=m;
        }
    }
    // The opaque inner print covers the middle of every shadow and foil
    // layer. Skip only that safe rectangle. All visible edges stay vector.
    static void BackStock(Graphics g,int rank){
        var s=g.Save();
        g.SetClip(R(9,14,222,308),CombineMode.Exclude);
        Drop(g,R(1,1,238,334),18,2);
        Foil(g,rank,R(0,0,240,336));
        g.Restore(s);
    }
    // Each slot uses the exact settled transform. The two highest grades
    // need a second transparent print above their moving aurora.
    sealed class BackSheet : IDisposable
    {
        internal Bitmap Base,Ink;
        int left,top,grade;
        float[] at;
        public void Dispose(){
            if(Base!=null)Base.Dispose();
            if(Ink!=null)Ink.Dispose();
            Base=Ink=null;at=null;
        }
        internal void Paste(Graphics g,Bitmap image){
            var s=g.Save();
            g.ResetTransform();
            g.DrawImage(image,new Rectangle(left,top,image.Width,image.Height),
                0,0,image.Width,image.Height,GraphicsUnit.Pixel);
            g.Restore(s);
        }
        internal bool Prepare(CardRoom room,Graphics g,int rank,int order){
            using(var m=g.Transform){
                var f=m.Elements;
                if(f[1]!=0||f[2]!=0||f[0]<=0||f[0]!=f[3])return false;
                if(at!=null&&grade==rank&&at[0]==f[0]&&at[4]==f[4]&&at[5]==f[5])return true;
                Dispose();
                left=(int)Math.Floor(f[4]-8*f[0])-1;
                top=(int)Math.Floor(f[5]-4*f[3])-1;
                int w=(int)Math.Ceiling(256*f[0])+3,h=(int)Math.Ceiling(357*f[3])+3;
                // Five slots, at most ten 1 MiB planes. Larger surfaces
                // continue with the original vector drawing path.
                if(w<=0||h<=0||(long)w*h>256*1024)return false;
                m.Translate(-left,-top,MatrixOrder.Append);
                Base=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                using(var dest=Graphics.FromImage(Base)){
                    Pocket.PenKit.Quality(dest);dest.Transform=m;
                    BackStock(dest,rank);InsideBack(dest);
                    BackField(dest,rank,R(0,0,240,336));
                    if(rank<4)room.BackPrint(dest,rank,order);
                }
                if(rank>=4){
                    Ink=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                    using(var dest=Graphics.FromImage(Ink)){
                        Pocket.PenKit.Quality(dest);dest.Transform=m;
                        InsideBack(dest);room.BackPrint(dest,rank,order);
                    }
                }
                at=f;grade=rank;
                return true;
            }
        }
    }
    readonly BackSheet[] backs=new BackSheet[5];
    bool skipBacks;
    void ReleaseBack(int i){
        if(backs[i]!=null){backs[i].Dispose();backs[i]=null;}
    }
    void ClearBacks(){
        ReleaseLight();
        skipBacks=false;
        for(int i=0;i<backs.Length;i++)ReleaseBack(i);
    }
    void DealBack(Graphics g,int rank,int order,bool settled=false){
        BackSheet sheet=null;
        if(settled&&!reduce&&(!liveWindow||watch.IsRunning)&&!skipBacks&&
           g.CompositingMode==CompositingMode.SourceOver&&g.PageScale==1&&
           (g.PageUnit==GraphicsUnit.Display||g.PageUnit==GraphicsUnit.Pixel)&&
           g.VisibleClipBounds.Contains(R(-8,-4,256,357))){
            try{
                var b=backs[order]??(backs[order]=new BackSheet());
                if(b.Prepare(this,g,rank,order))sheet=b;
            }catch(OutOfMemoryException){ClearBacks();skipBacks=true;}
        }
        if(sheet==null)BackStock(g,rank);
        else sheet.Paste(g,sheet.Base);
        ReverseFace(g,rank,order,sheet);
    }
}
#endif
