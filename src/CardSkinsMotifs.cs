#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // All marks follow surface coordinates. No projected textures or per-frame noise.
    static double CoatEdge(double x,double y) {
        return .76*Math.Sin(.37*x+.19*y)+.34*Math.Sin(.56*y-.23*x)
            +.19*Math.Sin(.91*x+.48*y);
    }
    // A small number of large irregular islands keeps the coat readable at 40 px.
    int TortieFur(double x,double y,bool facePart){
        var k=cardDye;
        if(CoatStyle==26){
            // Dilute tortie has a diagonal cream sash on the face, and
            // irregular apricot and blue pockets on the flank.
            double edge=CoatEdge(.88*x,.73*y);
            double u=.85*x+.56*y+edge;
            double v=.78*y-.41*x+1.3*edge;
            double shade=.67*Math.Sin(.29*u)+.54*Math.Sin(.43*v+.18*u)+.26*Math.Cos(.67*u-.29*v);
            double spot=Math.Sin(.163*u-.21*v+1.32)+.51*Math.Sin(.39*u+.38*v)+.21*edge;
            if(facePart)spot+=Ease.Ramp(x,8,-13)*.71-.43;
            int ground=Blend(k.Detail,k.Base,Ease.Ramp(shade,-.95,.33));
            int cream=Blend(k.Accent,k.Glint,Ease.Ramp(shade,-1,.92));
            return Blend(ground,cream,Ease.Ramp(spot,.22,.78));
        }
        if(CoatStyle==22){double start=x;x=y*.73-x*.27+11;y=start*.87+1.9;}
        double dx=x+.91*Math.Sin(.33*y),dy=y+.67*Math.Sin(.52*x);
        double flow=.89*Math.Sin(dx*.202+.11*dy)+.64*Math.Sin(.35*dy-.07*dx)
            +.45*Math.Sin(dx*.32-dy*.21)+.26*Math.Sin(.56*dx+.41*dy);
        if(facePart)flow+=.04*dx-.16*Ease.Pulse(dy,1,7);
        int c=Blend(k.Detail,k.Base,Ease.Ramp(flow,-1.47,.06));
        c=Blend(c,k.Accent,Ease.Ramp(flow,.19,.62));
        return Blend(c,k.Glint,.69*Ease.Ramp(flow,.82,1.82));
    }
    static double TabbyStroke(double z,double h,double x,bool fine){
        // Phase follows the ribs with a shallow fork near the shoulder.
        double u=z+.29*h+.13*x+.91*Math.Sin(.31*h+.16*z)+.39*Math.Sin(.48*z-.31*x);
        double width=fine?1.82:3.36;
        double s=Math.Max(Ease.Pulse(u,-11,width*1.14),Ease.Pulse(u,.8,width*1.11));
        s=Math.Max(s,Ease.Pulse(u,11.6,width));
        if(fine){
            s=Math.Max(s,Ease.Pulse(u,-5.1,width*.86));
            s=Math.Max(s,Ease.Pulse(u,6.6,width*.79));
        }
        double tips=Ease.Ramp(h,1.36*Math.Sin(z*.71)-2.1,fine?8.3:10.7);
        return Ease.Limit(s*tips+.29*Ease.Ramp(h,11,16)*Ease.Ramp(Math.Abs(x),3.6,.8));
    }
    static double MarbleStroke(double x,double h,double z) {
        double u=z+.29*x+.18*h;
        double v=h-.25*Math.Abs(x)-1;
        // A broken, off-centre swirl rather than concentric rings.
        double a=u+4+.13*v*v-.66*Math.Sin(v*.54),b=v-1-.24*u;
        double island=Ellipse(a,b,8.68,6.72);
        double arch=Ease.Ramp(island,1.68,1.06)*Ease.Ramp(island,.21,.64);
        arch*=Ease.Ramp(a+.92*b,8,1);
        double band=Ease.Pulse(u-.047*v*v,10.3,4.67);
        double spine=Ease.Ramp(h,8.6,13.66)*Ease.Ramp(Math.Abs(x),8,2);
        return Math.Max(spine,Math.Max(arch,band)*Ease.Ramp(h,-4,3.5));
    }
    static double SnowSpots(double u,double v) {
        // Stagger the rows. No repeating outline or spots on the nose and paws.
        double q=.115*v+.081*Math.Sin(.45*u),r=.102*u+.34*q+.08*Math.Sin(.41*v);
        double x=Ease.Fraction(r+.39*Math.Floor(q))-.45;
        double y=Ease.Fraction(q)-.52;
        double t=Ease.Fraction(.431*Math.Floor(r+.39*Math.Floor(q))+.317*Math.Floor(q));
        double a=.046+t*.049;
        return Ease.Ramp(x*x+.83*y*y,a+.033,a-.029)*(.68+.32*t);
    }
}
#endif
