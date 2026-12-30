#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

internal sealed partial class CardRoom
{
    // Reserve at most 1,050,000 bytes for the two smooth colour gradients.
    // The rays, stars, lettering and card artwork stay in device space.
    Bitmap revealHalo;
    Color haloEdge,haloCore;
    void ReleaseLight(){
        if(revealHalo!=null){revealHalo.Dispose();revealHalo=null;}
    }
    bool PrepareLight(Color edge,Color core){
        if(revealHalo!=null&&edge==haloEdge&&core==haloCore)return true;
        try{
            if(revealHalo==null)revealHalo=new Bitmap(875,300,PixelFormat.Format32bppPArgb);
            using(var buf=Graphics.FromImage(revealHalo)){
                buf.Clear(Color.Transparent);
                Pocket.PenKit.Quality(buf);
                buf.ScaleTransform(.625f,.625f);
                Glow(buf,700,240,697,233,edge);
                Glow(buf,700,240,301,236,core);
            }
            haloEdge=edge;haloCore=core;
            return true;
        }catch(OutOfMemoryException){ClearBacks();skipBacks=true;return false;}
    }
    void SoftLight(Graphics g,float x,float y,Color edge,Color core){
        if(skipBacks||ScaleUi<.9f||liveWindow&&!watch.IsRunning||
           g.CompositingMode!=CompositingMode.SourceOver||!PrepareLight(edge,core)){
            Glow(g,x,y,697,233,edge);Glow(g,x,y,301,236,core);return;
        }
        var state=g.Save();
        try{
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.DrawImage(revealHalo,R(x-700,y-240,1400,480));
        }finally{g.Restore(state);}
    }
}
#endif
