#if PAW_CARD_LAB
using System;

internal static partial class CardGestures
{
    static double NodBeat(double u)
    {
        return .79*Beat(u,.319,.111)+.84*Beat(u,.524,.103)+Beat(u,.732,.131);
    }
    static void Bow(ref Posture p,double u)
    {
        double clasp=Reach(u,.083,.224,.8,.916);
        double nod=NodBeat(u),lift=NodBeat(u+.087);
        p.head+=new V(0,2.26*lift-9.36*nod,4.91*nod);
        p.chest+=new V(0,1.62*lift-4.37*nod,2.4*nod);
        p.look.y+=.52*nod-.11*lift;
        p.look.z+=.055*clasp*Wave(2.76*u);
        p.happy=nod;p.smile=.86*clasp;p.earL+=.28*nod;p.earR+=.3*nod;
        p.tailSide+=.21*lift;
        for(int i=0;i<2;i++){
            int s=1-2*i;
            V at=new V(3.7*s,26.67+7.45*lift-4.42*nod+1.39*s,32.85+2.91*nod);
            Paw(ref p,i,at,clasp,.47,.72);
        }
    }

    // One low hop, a long hop and a small return. The support interval
    // between each ballistic arc carries the landing compression.
    static double HopArc(double t,double start,double end)
    {
        double u=Ease.Limit((t-start)/(end-start));
        return 4*u*(1-u);
    }
    static double HopLane(double u){
        return -21*Ease.Ramp(u,.161,.326)+42*Ease.Ramp(u,.403,.617)-21*Ease.Ramp(u,.69,.859);
    }
    static void Hopscotch(ref Posture p,double u,bool bird)
    {
        double a=HopArc(u,.161,.326),b=HopArc(u,.403,.617),c=HopArc(u,.69,.859);
        double landing=Beat(u,.131,.056)+Beat(u,.356,.052)+Beat(u,.645,.057)+Beat(u,.881,.052);
        double air=a+b+c;
        double reach=Ease.Limit(air-.21*landing);
        double lean=b-a-c;
        p.offset.x+=HopLane(u);
        p.offset.y+=(13.81*a+19.45*b+14.42*c)*(bird?.83:1);
        p.ground=1-Ease.Ramp(air,.025,.35);
        p.scale+=.028*air-.072*landing;
        p.chest+=new V(3.24*lean,-2.61*landing,2.82*landing);
        p.head+=new V(5.83*lean,-5.4*landing,3.43*landing);
        p.look+=new V(.23*lean,.16-.26*air,-.137*lean);
        p.happy=.95*landing;p.open=1-.55*landing;p.gazeY=.75*(1-air);
        p.earL+=.43*landing-.11*air;p.earR+=.37*landing-.19*air;
        p.tailRise+=.18*air;
        for(int i=0;i<2;i++){
            int sign=1-i*2;
            V target=bird?p.chest+new V(sign*34.2,-6+sign*lean*5,1.72):
                new V(sign*(16.55+5.1*air),12.17+sign*lean*5.72,21.31);
            Paw(ref p,i,target,reach,.47,.19);
        }
    }

    static double RibbonBeat(double u){return (u-.19)*3.21;}
    static void Ribbon(ref Posture p,double u)
    {
        double take=Reach(u,.074,.229,.767,.934);
        double loop=Reach(u,.143,.239,.735,.866);
        double phase=RibbonBeat(u);
        double sweep=Wave(phase)*loop,lift=Wave(phase*2-.16)*loop;
        double sway=Wave(phase-.15)*loop;
        p.chest+=new V(3.61*sway,2.61*lift,-2.71*take);
        p.head+=new V(5.41*sway-2.15*take,2.56*lift,0);
        p.look+=new V(.32*take+.23*sway,-.23*lift,.32*sway);
        p.gazeX=.87*take;p.gazeY=.6*lift;p.mouth=Math.Max(0,.24*lift+.24*take);
        p.tailSide+=.28*sweep;p.earL+=.12*lift;
        Paw(ref p,0,new V(27.62+8.74*sweep,34.72+11.3*lift,20.86-3.83*sweep),take,.23,.62);
        Paw(ref p,1,new V(-22.69-4.9*sweep,18.86-7.52*lift,14.21),take,.2,.21);
    }

    static double Exhale(double u)
    {
        return Reach(u,.267,.348,.419,.481)+Reach(u,.511,.592,.682,.796);
    }
    static void Pinwheel(ref Posture p,double u)
    {
        double hold=Reach(u,.051,.233,.775,.929);
        double air=Exhale(u);
        double draw=Beat(u,.225,.078)+Beat(u,.524,.078);
        p.head+=new V(4.31*air-2.31*draw,2.1*draw-2.1*air,3.62*air);
        p.chest+=new V(2.43*air,1.6*draw,2.13*air);
        p.look+=new V(.47*hold,.16*air,-.11*hold+.18*draw);
        p.gazeX=.78*hold;p.gazeY=-.11*hold;
        p.mouth=.46*air+.31*draw;p.open=1-.81*draw;p.smile=.41*hold;
        p.earR+=.2*air;
        Paw(ref p,0,new V(25.73+1.6*air,22.37+1.83*air,22.46),hold,.22,.59);
        Paw(ref p,1,new V(-12.32,16.37,21.81),hold,.29,.43);
    }
}
#endif
