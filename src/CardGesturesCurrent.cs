#if PAW_CARD_LAB
using System;

internal static partial class CardGestures
{
    // These three tricks start with the species' own relaxed outline. No
    // neutral four-leg stance or ground contact is introduced by the prop.
    static void ChaseLight(ref Posture q,double u)
    {
        double check=Beat(u,.197,.09);
        double perch=Reach(u,.395,.513,.628,.697);
        double tickle=Beat(u,.659,.058);
        double lift=Reach(u,.621,.738,.788,.926);
        double turn=.87*Reach(u,.023,.134,.172,.266)-.87*Reach(u,.178,.289,.362,.453)+.81*lift;
        double lean=Wave(u*2.26+.12)*Reach(u,.066,.15,.39,.463);
        q.head+=new V(3.31*turn,2.68*lean-2.57*perch+4.51*tickle,3.77*perch-2.56*tickle);
        q.chest+=new V(1.31*turn,.97*lean-1.16*perch,1.44*perch);
        q.look+=new V(.43*turn,.21*perch-.21*lift+.16*lean,.24*lean+.17*turn-.11*tickle);
        q.gazeX=1.03*turn;q.gazeY=.61*lift-.81*perch-.42*lean;
        q.open=1-.33*perch-.92*tickle-.69*check;
        q.earL+=.62*tickle+.16*turn;q.earR+=.33*tickle-.14*turn;
        q.smile+=.39*lift;q.blush+=.66*perch;q.spark+=.28*perch;
        q.scale-=.021*perch-.049*tickle;
        q.tailSide+=.27*turn;
    }
    internal static double RippleTravel(double u){return Reach(u,.056,.242,.761,.936);}

    static void CrossRings(ref Posture q,double u,Creature species)
    {
        double air=RippleTravel(u);
        double first=Beat(u,.296,.17),second=Beat(u,.657,.178);
        double power=Math.Max(first,second);
        double curve=Wave(1.45*u-.18)*air;
        double lean=Wave(1.88*u+.12)*air;
        double rise=9.47*air+7.76*power;
        // Bank across two staggered arcs. All travel is an offset relative
        // to the current anchor. Kitten releases that offset on interruption.
        q.offset+=new V(-16.38*curve,rise,0);
        q.roll+=.19*curve;q.pitch+=.13*lean;
        q.head+=new V(-2.43*curve,-1.67*power,3.67*power);
        q.look+=new V(-.29*curve,-.22*lean,.11*curve);
        q.gazeX=-.76*curve;q.gazeY=lean*.61;
        q.open=1-.84*Beat(u,.328,.047)-.81*Beat(u,.682,.049);
        q.smile+=.61*power;q.tailSide+=.41*lean;
        q.ground*=1-air;
        double beat=Wave(u*4.66);
        q.cradle=V.Mix(q.cradle,new V(beat,Math.Cos(u*4.66*Ease.Tau),1),air);
        if(species==null)return;
        bool bird=species.Gait==GaitType.Waddle;
        if(bird){
            // Fold both feet aft before the first stroke. The outboard wrist
            // stays at a constant radius while the two wings sweep together.
            double phi=.63*beat;
            q.hips=V.Mix(q.hips,new V(0,21.71,-10.32),air);
            q.chest=V.Mix(q.chest,new V(0,29.73,6.32),air);
            q.head=V.Mix(q.head,new V(-2.43*curve,41.63-1.68*lean,22.66),air);
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                V wing=new V(s*(15.36+23.11*Math.Cos(phi)),25.56+20.63*Math.Sin(phi),-1.71-3.7*beat);
                V foot=new V(s*7.53,9.17+.86*beat,-20.36);
                q.Put(i,V.Mix(q.Foot(i),wing,air));
                q.Put(i+2,V.Mix(q.Foot(i+2),foot,air));
            }
        }else if(species.Kind=="raccoon"){
            for(int i=0;i<4;i++){
                double s=i%2==0?1:-1;
                V contact=(i<2?q.chest:q.hips)+new V(s*(i<2?22.74:15.16),-9+2.41*lean,i<2?6.36:-11.68);
                contact.y=Math.Max(3,contact.y);
                q.Put(i,V.Mix(q.Foot(i),contact,air));
            }
        }
    }

    static void ListenShell(ref Posture q,double u)
    {
        double listen=Reach(u,.081,.235,.423,.552);
        double hush=Beat(u,.322,.091);
        double pop=Beat(u,.513,.069);
        double swim=Reach(u,.482,.655,.733,.883);
        double watch=1-2*Ease.Ramp(u,.53,.798);
        double nod=Beat(u,.839,.061);
        q.head+=new V(6.57*listen-2.44*pop+4.24*swim*watch,-3.47*listen+3.49*pop+3.38*swim-3.14*nod,1.79*listen);
        q.chest+=new V(2.61*listen,1.54*pop-1.14*listen,0);
        q.look+=new V(.11*listen+.49*swim*watch,.24*listen-.31*swim+.21*nod,-.39*listen+.19*swim*watch);
        q.gazeX=.74*listen+swim*watch;q.gazeY=.81*swim;
        q.open=1-.96*hush-.77*nod;q.mouth=.71*pop;q.smile+=.61*swim;
        q.earL+=.54*hush;q.earR-=.17*listen;
        q.scale+=.044*pop-.028*listen;q.tailSide+=.36*watch*swim;
    }

    static double CupDrop(int which,double u)
    {
        return Ease.Ramp(u,.086+.214*which,.253+.214*which);
    }
    static void StackCups(ref Posture q,double u)
    {
        double check=Beat(u,.79,.086);
        double dip=0,lean=0;
        for(int n=0;n<3;n++){
            double a=.214*n;
            double hold=Reach(u,.023+a,.103+a,.239+a,.348+a);
            double end=Beat(u,.255+a,.057);
            double v=CupDrop(n,u),h=4*v*(1-v);
            int s=n==1?-1:1;
            dip+=end;lean+=s*hold*(1-v);
            V target=new V(s*Ease.Mix(27.73,n==2?1.44:11.16,v),
                13.11+14.21*h+(n==2?17.61*v:0)-2.16*end,27.36+7.81*v);
            Paw(ref q,n%2,target,hold,.22,.72);
        }
        q.head+=new V(4.61*lean,-4.48*dip+3.38*check,2.53*dip);
        q.chest.y+=-2.31*dip+2.68*check;
        q.look+=new V(.23*lean,.37-.18*check,.17*lean);
        q.gazeY=-.81+.43*check;q.gazeX=.67*lean;
        q.open-=.81*check;q.smile+=.51*check;
    }
    static double Concertina(double u){return .5-.5*Math.Cos((u-.128)*Ease.Tau*3.79);}
    static void PlayAccordion(ref Posture q,double u)
    {
        double show=Reach(u,.044,.168,.823,.956);
        double pull=Concertina(u),beat=Wave(u*3.79-.131);
        double sway=Wave(u*1.93);
        double side=Math.Sin(q.yaw);
        for(int i=0;i<2;i++){
            int s=i==0?1:-1;
            Paw(ref q,i,new V(s*(12.87+10.94*pull)+2.91*sway,
                20.48+3.86*beat+2.48*s*sway,30.34+s*side*11.47),show,.16,.71);
        }
        q.head+=new V(sway*5.28,beat*3.21,1.31*pull);
        q.chest+=new V(2.14*sway,1.47*beat,0);
        q.look+=new V(.21*sway,.15*beat,.24*sway);
        q.tailSide+=.36*beat;q.earL+=.18*beat;q.earR-=.18*beat;
        q.happy+=.92*Beat(u,.381,.125)+.91*Beat(u,.713,.121);
        q.smile=.84;
    }
    static double ParasolOpen(double u){return Reach(u,.178,.334,.731,.861);}
    static double ShakeDrops(double u){return Wave((u-.677)*13.4)*Reach(u,.651,.699,.789,.857);}
    static void OpenParasol(ref Posture q,double u)
    {
        double open=ParasolOpen(u),shake=ShakeDrops(u);
        double raise=Reach(u,.023,.168,.792,.927),close=Beat(u,.842,.078);
        double peek=Reach(u,.289,.467,.558,.633);
        Paw(ref q,0,new V(27.21+4.38*shake,21.57+10.53*open-5.11*close,27.61+2.14*open),raise,.19,.82);
        Paw(ref q,1,new V(-8.63,23.41+10.81*peek,23.72),.84*raise,.41,.66);
        q.head+=new V(-2.38*open-3.71*peek+1.21*shake,-3.74*open+3.21*peek,2.18*open);
        q.look+=new V(.21*open-.52*peek,-.25*open+.11*close,-.16*peek+.081*shake);
        q.gazeX=.31*open-1.08*peek;q.gazeY=.52*open;
        q.open-=.92*Beat(u,.729,.083);q.earL+=.31*open;q.earR+=.24*open;
        q.earR+=.15*shake;q.blush+=.25*peek;
    }
}
#endif
