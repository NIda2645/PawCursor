#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Pocket;

// Draw the courier and its packet in one small, click-through layer. Everything
// lives for one delivery. The pet, its solver, cursor tracking and audio continue
// on their ordinary path even when a different companion is selected.
internal sealed class PackGift:IDisposable
{
    internal const double Release=1.704,Recover=2.205,Enter=.415;
    internal readonly int Dir;
    internal readonly float Dpi;
    internal readonly Rectangle Work,Bounds;
    internal readonly PointF Destination;
    readonly long start;
    internal const double Land=Release+.58;
    internal double Time {get;private set;}
    internal bool Arrived {get{return Time>=Land+.216;}}
    internal PointF Grip {get;private set;}
    readonly PointF stand;
    float angle,packetWidth;
#if !PAW_PORTABLE
    Overlay layer;
#endif
    Cat courier;
    internal PackGift(long t,Rectangle work,Rectangle panel,PointF destination,float dpi){
        start=t;Work=work;Dpi=dpi;Destination=destination;
        Dir=destination.X>panel.Left+panel.Width*.5?1:-1;
        stand=new PointF(destination.X-Dir*111*dpi,panel.Bottom-14*dpi);
        Bounds=Rectangle.Intersect(work,Rectangle.FromLTRB(panel.Left-(int)(11*dpi),
            panel.Top-(int)(53*dpi),panel.Right+(int)(11*dpi),panel.Bottom+(int)(14*dpi)));
        Time=-Enter;
    }
    internal void Advance(long t){Time=Math.Max(Time,(t-start)*.001-Enter);}
    void DrawKitten(Graphics g){
        const double exit=2.118;
        double jump=Time<0?Ease.Limit(-Time/Enter):Ease.Limit((Time-exit)/.305);
        double spring=4*jump*(1-jump);
        double grow=Ease.Ramp(jump,.999,.41);
        float x=stand.X-(float)(Dir*Dpi*32*Ease.Ramp(jump,0,1));
        float y=stand.Y-(float)(Dpi*spring*Math.Min(29,(stand.Y-Work.Top)/4));
        float scale=(float)(Dpi*(.99-.31*jump)*grow);
        // Keep the jump fully visible even on the first usable row of a display.
        y=Math.Max(y,Work.Top+scale*102);
        if(jump>0){
            float lightX=stand.X-Dir*26*Dpi;
            GiftInk.Portal(g,lightX,stand.Y,Dpi,jump,Dir);
        }
        if(scale<.045f)return;
        if(courier==null){courier=new Cat(Dpi>1.55f?3:2);courier.Preview=new PetLook();}
        var pose=CardGestures.Courier(Time,Dir,exit);
        var state=g.Save();
        try{
            g.TranslateTransform(x,y);
            g.ScaleTransform(scale,scale);
            courier.Draw(g,0,pose,Time+Enter);
        }finally{g.Restore(state);}
        if(Time<Release||packetWidth<=0){
            PointF grip=courier.CourierGrip(x,y,scale);
            Grip=grip;
            angle=(float)(Dir*(-8-16*Ease.Window(Time,.225,.53,.747,1.12)+
                6*Ease.Window(Time,.765,1.098,1.68,1.95)+17*Ease.Pulse(Time,1.768,.212)));
            packetWidth=22.8f*scale;
        }
    }
    internal float WidthAt(double t){
        if(t<Release)return packetWidth*(float)(Ease.Ramp(t,.576,.964)*(1+.086*Ease.Pulse(t,1.025,.099)));
        return (float)Ease.Mix(packetWidth,44*Dpi,Ease.Ramp(t,Release,Land-.04));
    }
    internal PointF Position(double t){
        if(t<Release)return Grip;
        if(t>=Land){
            double bounce=Ease.Limit((t-Land)/.216);
            return new PointF(Destination.X,Destination.Y-(float)(7*Dpi*4*bounce*(1-bounce)));
        }
        double u=Ease.Limit((t-Release)/(Land-Release));
        double sx=Grip.X,sy=Grip.Y,dx=Destination.X-sx,dy=Destination.Y-sy;
        double h=Math.Min(121*Dpi,49*Dpi+.085*Math.Abs(dx)+.17*Math.Abs(dy));
        // Flatten the arc by the top edge rather than clipping the foil.
        double room=Math.Min(sy,Destination.Y)-Work.Top-38*Dpi;
        h=Math.Max(0,Math.Min(room,h));
        double bow=4*u*(1-u);
        double x=sx+dx*u+Dir*bow*Math.Max(0,1-Math.Abs(dx)/(92*Dpi))*23*Dpi;
        x=Ease.Bound(x,Math.Min(sx,Work.Left+29*Dpi),Math.Max(sx,Work.Right-29*Dpi));
        return new PointF((float)x,(float)(sy+dy*u-h*bow));
    }
    float Rotation{
        get{
            double u=Ease.Ramp(Time,Release,Land);
            return (float)(Ease.Mix(angle,-9,u)+Dir*(22*Math.Sin(u*Math.PI)-4*Ease.Pulse(Time,Land+.082,.093)));
        }
    }

    internal void Draw(Graphics g){
        if(Arrived)return;
        var state=g.Save();
        try{
            PenKit.Quality(g);
            DrawKitten(g);
            if(Time<.29)return;
            var pt=Position(Time);
            float size=WidthAt(Time);
            if(Time<Release) courier.MaskGiftHands(g,stand,.99f*Dpi);
            GiftInk.Lights(g,pt,Time,Land,Dir,Math.Max(14*Dpi,packetWidth),Dpi);
            if(Time>Release&&Time<Land+.075){
                for(int i=1;i<=7;i++){
                    double lag=Time-.022*i;
                    if(lag<Release||lag>Land)continue;
                    var q=Position(lag);
                    double d=(lag-Release)/(Land-Release);
                    float ox=(float)(Math.Sin(i*4.71+d*9)*Dpi*(4+1.52*i));
                    float oy=(float)(Math.Cos(i*5.41+d*7)*Dpi*13);
                    GiftInk.Glint(g,q.X+ox,q.Y+oy,(float)((6.8-.59*i)*Dpi),i%2==0?0xffa525:0xffdc68,
                        (1-i*.113)*Ease.Ramp(Time,Land+.075,Land-.05));
                }
            }
            if(size>.8f)GiftInk.Packet(g,pt.X,pt.Y,size,Rotation,(float)Ease.Ramp(Time,.81,1.32),
                (float)Ease.Pulse(Time,Land,.068));
        }finally{g.Restore(state);}
    }
#if !PAW_PORTABLE
    internal bool Present(bool privacy){
        if(Arrived)return true;
        if(layer==null){
            layer=new Overlay();
            layer.Text="PawCursor · 小黑送卡包";
            if(privacy){layer.SetCapture(true);if(!layer.Excluded)return false;}
        }
        layer.PlaceGift(Bounds,this);
        return true;
    }
#endif
    public void Dispose(){
#if !PAW_PORTABLE
        if(layer!=null){layer.Dispose();layer=null;}
#endif
        if(courier!=null){courier.Dispose();courier=null;}
    }
}

internal sealed partial class Cat
{
    internal PointF CourierGrip(float x,float y,float unit){
        var hand=V.Mix(pawCenters[0],pawCenters[1],.5);
        return new PointF(x+(float)hand.x*unit,y+(float)(hand.y-1.95)*unit);
    }
    // Clip against the visible front paws in this frame's part buffer.
    // Holes follow actual paw silhouettes even when the two wrists overlap.
    internal void MaskGiftHands(Graphics g,PointF root,float unit){
        using(var mask=new GraphicsPath(FillMode.Winding)){
            float s=unit/samples;
            for(int j=0;j<2;j++){
                var pos=pawCenters[j];
                int l=Math.Max(xMin,(int)((pos.x+X0-10)*samples)),r=Math.Min(xMax,(int)((pos.x+X0+10)*samples));
                int first=Math.Max(yMin,(int)((pos.y+Y0-10)*samples)),last=Math.Min(yMax,(int)((pos.y+Y0+10)*samples));
                for(int y=first;y<=last;y++){
                    int row=y*w,k=l;
                    while(k<=r){
                        while(k<=r&&parts[row+k]!=Tip+j)k++;
                        int a=k;
                        while(k<=r&&parts[row+k]==Tip+j)k++;
                        if(k>a)mask.AddRectangle(new RectangleF(root.X-X0*unit+a*s-.21f,root.Y-Y0*unit+y*s-.21f,(k-a)*s+.42f,s+.42f));
                    }
                }
            }
            if(mask.PointCount>0)g.SetClip(mask,CombineMode.Exclude);
        }
    }
}
#endif
