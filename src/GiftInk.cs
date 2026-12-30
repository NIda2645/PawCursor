#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// The same wrapper is used at the wrist, in the air and on the invitation.
internal static class GiftInk
{
    static Color C(int rgb,double a=1){return Color.FromArgb((int)(255*Ease.Limit(a)),(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
    static void Dot(Graphics g,int c,double a,float x,float y,float rx,float ry){
        using(var b=new SolidBrush(C(c,a)))g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
    }
    internal static void Glint(Graphics g,float x,float y,float r,int tone,double strength){
        if(strength<.025||r<.21)return;
        using(var star=new GraphicsPath())
        using(var brush=new SolidBrush(C(tone,strength))){
            star.AddBezier(x,y-r*1.22f,x+r*.15f,y-r*.22f,x+r*.19f,y-r*.16f,x+r,y);
            star.AddBezier(x+r,y,x+r*.2f,y+r*.12f,x+r*.14f,y+r*.24f,x,y+r*1.22f);
            star.AddBezier(x,y+r*1.22f,x-r*.14f,y+r*.24f,x-r*.2f,y+r*.12f,x-r,y);
            star.AddBezier(x-r,y,x-r*.19f,y-r*.16f,x-r*.15f,y-r*.22f,x,y-r*1.22f);
            g.FillPath(brush,star);
        }
        Dot(g,0xfff8ce,strength,x,y,.19f*r,.24f*r);
    }
    static void Radiance(Graphics g,float x,float y,float r,double amount){
        if(amount<.016||r<=1)return;
        using(var halo=new GraphicsPath()){
            halo.AddEllipse(x-r,y-r,2*r,2*r);
            using(var glow=new PathGradientBrush(halo)){
                glow.CenterPoint=new PointF(x,y);
                glow.CenterColor=C(0xffefaa,.96*amount);
                glow.SurroundColors=new[]{C(0xffac25,0)};
                g.FillPath(glow,halo);
            }
        }
    }
    internal static void Portal(Graphics g,float x,float y,float dpi,double jump,int dir){
        float wave=(float)Math.Sin(jump*Math.PI);
        float r=dpi*(10+18*wave);
        Dot(g,0xffae40,.46*wave,x,y,r,4.6f*dpi);
        Dot(g,0xfff5d8,.88*wave,x,y,r*.79f,2.1f*dpi);
        for(int i=0;i<4;i++){
            float dx=(i%2==0?-1:1)*(12+6*i)*dpi*wave;
            Glint(g,x+dx-dir*4*dpi,y-(i*3+4)*wave*dpi,(4-i*.3f)*wave*dpi,0xffb133,wave);
        }
    }
    internal static void Lights(Graphics g,PointF at,double t,double land,int dir,float width,float dpi){
        float x=at.X,y=at.Y;
        double discovery=Ease.Pulse(t,.558,.27)+Ease.Pulse(t,.958,.25);
        double settle=Ease.Pulse(t,land,.22);
        double launch=Ease.Pulse(t,PackGift.Release,.24);
        Radiance(g,x,y,Math.Max(width,19*dpi)*1.55f,.85*discovery+.51*launch+.49*settle);
        if(t<.91)Glint(g,x,y,(float)(8*dpi*discovery),0xffb420,discovery);
        for(int i=0;i<6;i++){
            double a=i*Math.PI/3-.42;
            double dt=t-(t<1.37?.68:t<land-.22?1.568:land-.11)-.031*(i%3);
            double strength=Ease.Window(dt,0,.094,.125,.38);
            if(strength<=0)continue;
            float spread=(float)((t<1.37?.67*width:t<land-.22?.5*width:22*dpi)+dpi*(3+14*Ease.Ramp(dt,0,.4)));
            float dx=(float)Math.Cos(a)*spread,dy=(float)Math.Sin(a)*spread*1.31f;
            float r=(float)((i%3==0?5.7:i%2==0?3.8:2.9)*dpi*strength);
            Glint(g,x+dx,y+dy,r,i%2==0?0xffad15:0xffdf62,strength);
        }
        if(t>1&&t<1.65)Glint(g,x+width*.48f,y-width*.6f,5.8f*dpi,0xfff0a6,Ease.Pulse(t,1.27,.22));
    }
    internal static void Packet(Graphics g,float x,float y,float width,float degrees,float sweep,float squish){
        var s=g.Save();
        try{
            g.TranslateTransform(x,y);g.RotateTransform(degrees);
            g.ScaleTransform(width/44*(1+.055f*squish),width/44*(1-.11f*squish));
            using(var pack=CompanionDrop.Rounded(-22,-31,44,62,4))
            using(var foil=new LinearGradientBrush(new PointF(-22,-29),new PointF(18,28),C(0xffac49),C(0xdf4b27)))
            using(var rim=new Pen(C(0x984228,.93),1.05f))
            using(var gold=new Pen(C(0xffdf8e),1.4f))
            using(var pale=new SolidBrush(C(0xfff5d8))){
                using(var shadow=CompanionDrop.Rounded(-21,-28,44,62,4))
                using(var soft=new SolidBrush(C(0x722711,.19)))g.FillPath(soft,shadow);
                g.FillPath(foil,pack);g.DrawPath(rim,pack);
                var inside=g.Save();
                g.SetClip(pack,CombineMode.Intersect);
                using(var wave=new SolidBrush(C(0xae2624,.32)))g.FillEllipse(wave,-41,10,95,57);
                using(var wave=new SolidBrush(C(0xffcf62,.35)))g.FillEllipse(wave,-17,-55,73,42);
                for(int sign=-1;sign<=1;sign+=2){
                    g.DrawLine(gold,-21,sign*23,21,sign*23);
                    using(var crimp=new Pen(C(0xffedbd,.59),1))
                        for(int i=-19;i<=19;i+=3)g.DrawLine(crimp,i,sign*25,i,sign*29);
                }
                Dot(g,0x932f21,.19,0,1,15.9f,15.9f);
                g.DrawEllipse(gold,-15.65f,-15.65f,31.3f,31.3f);
                for(int i=0;i<4;i++){
                    float px=-9.3f+i*6.2f,py=i==0||i==3?-2.9f:-7.3f;
                    g.FillEllipse(pale,px-2.36f,py-3.2f,4.72f,6.4f);
                }
                using(var pad=new GraphicsPath()){
                    pad.AddBezier(-8,6,-8,3,-3,-2.4f,0,-2.4f);
                    pad.AddBezier(0,-2.4f,3,-2.4f,8,3,8,6);
                    pad.AddBezier(8,6,8,12,3,8.3f,0,8.3f);
                    pad.AddBezier(0,8.3f,-3,8.3f,-8,12,-8,6);g.FillPath(pale,pad);
                }
                if(sweep>0&&sweep<1){
                    float sx=-51+102*sweep;
                    using(var light=new Pen(C(0xffffff,.38),5.3f))g.DrawLine(light,sx-15,33,sx+15,-33);
                    using(var glint=new Pen(C(0xffffff,.67),1.55f))g.DrawLine(glint,sx-22,33,sx+8,-33);
                }
                g.Restore(inside);
            }
        }finally{g.Restore(s);}
    }
}
#endif
