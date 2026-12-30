#if PAW_CARD_LAB
using System;

// The bases of long ears and rolled tails overlap several ellipsoids. Keep
// their exact depth and outline, but evaluate a continuous shading normal
// along the ear axis or the swept arc, avoiding stripes between sections.
internal sealed partial class Cat
{
    const int HmCup=36,HmCream=37,HmRim=38,HmWarm=39,HmRose=40,HmLoop=41,HmLoopTip=42;
    struct HomeCup
    {
        internal V origin,up,side;
        internal double length;
    }
    HomeCup homeCupA,homeCupB;
    void CupBasis(WearFrame f,int sign,double height){
        var cup=new HomeCup{origin=f.origin,side=f.axes.side,up=f.axes.up,length=f.scale*height};
        if(sign>0)homeCupA=cup;else homeCupB=cup;
    }
    int HomeCupInk(V point,int id,double light){
        HomeCup cup=home==CardHome.Collie||(point-head).Dot(face.side)>0?homeCupA:homeCupB;
        V delta=point-cup.origin;
        double along=delta.Dot(cup.up),h=Ease.Bound(along,0,cup.length);
        double progress=h/Math.Max(cup.length,.01);
        double slope=home==CardHome.BatFox?-.19+1.63*progress:.78+1.14*progress;
        V normal=delta+cup.up*(slope-h)-cup.side*(.51*delta.Dot(cup.side));
        double shade=Ease.Mix(light,FurLight(normal),.91);
        int dye=HmCoat+(id-HmCup);
        if(look.CardCoat==28&&dye!=HmEar)dye=(point-head).Dot(face.side)<0?HmMark:HmPatch;
        return Velvet(houseInk[dye],dye==HmEar?.38*shade:shade);
    }

    struct HomeArc
    {
        internal V origin;
        internal Axes axes;
        internal double rise,reach,length,offset;
        internal int baseColor,tipColor;
    }
    HomeArc homeArc;
    void ArcBasis(WearFrame f,double rise,double reach,double turn,double width,int color,int tip){
        homeArc=new HomeArc{origin=f.origin,axes=f.axes,rise=rise,reach=reach,length=turn,offset=width,
            baseColor=houseInk[color],tipColor=houseInk[tip]};
    }
    int HomeArcInk(V point,int id,double light){
        V p0=homeArc.axes.Inverse(point-homeArc.origin);
        double y=p0.y-homeArc.rise,z=p0.z;
        double a=y/homeArc.rise,b=z/homeArc.reach;
        double d=Math.Sqrt(a*a+b*b);
        if(d>.06){
            // Project onto an ellipse. Fade into the original rounded
            // end-cap normals where the arc stops or comes off the hip.
            double phase=Math.Atan2(-b,-a);
            if(phase<0)phase+=Ease.Tau;
            double blend=Ease.Window(phase,.06,.34,homeArc.length-.34,homeArc.length);
            if(blend>0){
                V n=homeArc.axes.Project(p0.x-homeArc.offset*phase/homeArc.length,y-y/d,z-z/d);
                light=Ease.Mix(light,FurLight(n),blend*.93);
            }
        }
        return Velvet(id==HmLoop?homeArc.baseColor:homeArc.tipColor,light);
    }
}
#endif
