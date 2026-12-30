#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    V ShorePaddle(V root,V old,bool broad){
        double t=p.shoreStroke;
        V blade=root+body.Project((broad?7.1:4.6)*Math.Sin(t-.96)-12.4*p.shoreTurn,
            (broad?4.3:2.42)*Math.Cos(t-.72)-2,broad?-31:-29.7);
        return V.Mix(old,blade,p.shoreSwim);
    }

    V ShoreBrush(double u,V old){
        double t=p.shoreStroke-1.24-2.46*u;
        V blade=hips+body.Project(u*(5.9*Math.Sin(t-.58)-12.2*p.shoreTurn),
            u*(7.2*Math.Sin(t)-2.1),-38*u);
        return V.Mix(old,blade,p.shoreSwim);
    }

    // Throttle the stride after the support solver. It can move an ankle
    // considerably further than the underlying sideways walk during a pivot.
    V HermitStep(V ankle,int h){
        V rest=Place(new V(23*h,1.45,-6));
        V delta=ankle-rest;
        double d=delta.Length;
        return d<10?ankle:rest+delta*((10+3.8*Math.Tanh((d-10)/3.8))/d);
    }
    void HermitShin(V knee,V control,V tip){
        // Seven overlapping tapered solids instead of isolated samples,
        // with the same bounded primitive count at every stride length.
        V last=knee;
        for(int j=1;j<=7;j++){
            double u=j/7.0;
            V q=V.Quad(knee,control,tip,u);
            Line3(last,q,3.47-2.31*u,MicroLeg);
            last=q;
        }
    }
}
#endif
