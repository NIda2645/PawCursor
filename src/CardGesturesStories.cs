#if PAW_CARD_LAB
using System;

internal static partial class CardGestures
{
    static double Nibble(double u)
    {
        return Beat(u,.303,.095)+Beat(u,.527,.096)+Beat(u,.731,.093);
    }
    static void Biscuit(ref Posture p,double u)
    {
        double lift=Reach(u,.064,.22,.784,.916);
        double bite=Nibble(u);
        double chew=Reach(u,.274,.366,.857,.936);
        double chewWave=Wave(u*11.33)*chew*(1-bite);
        p.chest+=new V(0,-2.23*bite,2.73*lift);
        p.head+=new V(.76*chewWave,-5.83*bite+1.17*chewWave,4.34*lift);
        p.look.y+=.41*bite+.082*chewWave;p.look.z+=.26*Wave(u*2.71)*lift;
        p.open=1-.61*bite;p.happy=.78*Beat(u,.852,.087)+.36*bite;
        p.mouth=.74*Nibble(u+.031)+.15*chew*(1+chewWave);
        p.earL+=.19*chewWave;p.earR-=.12*chewWave;
        p.blush=.82*chew;p.gazeY=-.82*lift;
        for(int i=0;i<2;i++){
            int sign=1-2*i;
            V at=new V(sign*(10.76-2.58*Ease.Ramp(u,.29,.77)),
                23.11+6.14*bite+chewWave+sign*Wave(u*2.7),33.89+3.46*bite);
            Paw(ref p,i,at,lift,.27,.71);
        }
    }

    static double PageTurn(double u){return Ease.Ramp(u,.325,.466)+Ease.Ramp(u,.571,.721);}
    static void Storybook(ref Posture p,double u)
    {
        double read=Reach(u,.062,.224,.789,.94);
        double turn=Beat(u,.392,.101)+Beat(u,.643,.11);
        double glance=read*(Wave(u*3.7-.41)*.26-.11);
        p.head+=new V(6.74*glance,-7.38*read+1.7*turn,4.68*read);
        p.chest+=new V(3.85*glance,-3.85*read,3.4*read);
        p.look+=new V(glance,.52*read-.15*turn,.21*glance);
        p.gazeY=-.84*read;p.gazeX=Ease.Bound(glance*2.42,-1,1);
        p.open=1-.86*Beat(u,.528,.047);p.pupil+=.47*read;
        p.mouth=.21*read+.23*turn;p.smile=.7*Beat(u,.766,.064);
        p.earL+=.22*turn;p.earR-=.16*turn;
        Paw(ref p,0,new V(19.02-12.36*turn,16.31+6.18*turn,33.1+2.6*turn),read,.28,.77);
        Paw(ref p,1,new V(-19.02,16.76,33.65),read,.26,.64);
    }

    static double Pour(double u){return Reach(u,.255,.362,.537,.641);}
    static double Bud(double u){return Ease.Ramp(u,.473,.758);}
    static void Garden(ref Posture p,double u)
    {
        double hold=Reach(u,.063,.234,.695,.874),tilt=Pour(u);
        double surprise=Beat(u,.769,.11),show=Reach(u,.315,.571,.793,.932);
        p.chest+=new V(4.47*tilt-2.13*surprise,-1.73*tilt,2.63*tilt);
        p.head+=new V(7.83*tilt-4.12*surprise,-4.37*tilt+4.31*surprise,3.81*tilt);
        p.look+=new V(.63*show,.37*tilt-.14*surprise,-.23*surprise);
        p.gazeX=.91*show;p.gazeY=-.83*tilt;p.open=1-.96*Beat(u,.708,.035);
        p.pupil+=.61*surprise;p.mouth=.53*surprise;p.tailRise+=.14*surprise;
        p.earL-=.26*surprise;p.earR+=.19*tilt;
        Paw(ref p,0,new V(23.21+6.94*tilt,16.82+13.67*tilt,27.46-2.76*tilt),hold,.23,.49+.23*tilt);
        Paw(ref p,1,new V(-13.66,12.62,25.46),hold,.18,.34);
    }

    static double KitePull(double u){return Beat(u,.324,.077)+Beat(u,.542,.079)+Beat(u,.709,.073);}
    static void Kite(ref Posture p,double u)
    {
        double hold=Reach(u,.056,.219,.813,.941);
        double launch=Reach(u,.147,.338,.693,.887),pull=KitePull(u);
        double arc=Wave((u-.328)*2.41)*launch;
        p.chest+=new V(3.73*arc,3.86*launch,-2.64*pull);
        p.head+=new V(4.18*arc,5.63*launch-2.4*pull,-3.64*launch);
        p.look+=new V(.47*hold+.17*arc,-.47*launch,.18*arc);
        p.gazeX=.68*hold+.23*arc;p.gazeY=.79*launch;
        p.earL+=.11*pull;p.earR+=.17*launch;p.mouth=.19*launch+.17*pull;
        p.open=1-.89*Beat(u,.596,.046);p.blush=.61*launch;
        Paw(ref p,0,new V(26.11+6.1*arc-6.24*pull,23.11+18.84*launch-6.31*pull,21.6-3.26*pull),hold,.21,.68);
        Paw(ref p,1,new V(-6.72,19.34+4.17*pull,30.21),hold,.32,.54);
    }
}
#endif
