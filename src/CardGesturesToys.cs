#if PAW_CARD_LAB
using System;

internal static partial class CardGestures
{
    static double DrumBeat(double u,int i)
    {
        double t=u-i*.094;
        return Beat(t,.268,.066)+Beat(t,.456,.066)+Beat(t,.644,.057)+Beat(u,.796,.052);
    }

    static void Drum(ref Posture p,double u)
    {
        double l=DrumBeat(u,0),r=DrumBeat(u,1),hit=Math.Max(l,r);
        double roll=Reach(u,.146,.248,.794,.855)*Wave((u-.249)/.188);
        p.head+=new V(2.61*roll,-3.48*hit,1.5*hit);
        p.chest+=new V(1.44*roll,-1.85*hit,1.43*hit);
        p.look=new V(.14*roll,.14+.14*hit,-.118*roll);
        p.smile=.87;p.happy=.81*Beat(u,.794,.07);
        p.earL+=.26*r;p.earR+=.26*l;
        p.tiltTip+=.42*roll;p.chestTilt=-.086*roll;
        for(int i=0;i<2;i++){
            int side=1-2*i;
            double press=i==0?l:r;
            Paw(ref p,i,new V(side*(9.15+5.4*(1-press)),32-16.7*press,31.4+3.08*press),
                Reach(u-.015*i,.069,.201,.829,.943),.18,.2*(1-press));
        }
    }

    static void Ball(ref Posture p,double u)
    {
        double release=Beat(u,.226,.072),first=Beat(u,.401,.064),second=Beat(u,.604,.062);
        double hit=first+second,catching=Beat(u,.819,.054);
        double track=Reach(u,.212,.316,.699,.807);
        double follow=Reach(u,.22,.3,.348,.419)-Reach(u,.572,.691,.738,.829);
        p.head+=new V(-3.37*follow,4.18*track-5.03*hit-4.17*catching,-1.94*track);
        p.chest.y+=1.43*track-2.6*hit-3.26*catching;
        p.look=new V(-.317*follow,.14-.54*track+.11*hit,.217*follow);
        p.open=1-.89*hit-.74*catching;p.gazeY=.88*track;p.gazeX=-.88*follow;
        p.spreadL+=.23*track;p.spreadR+=.23*track;
        p.earL+=.42*first;p.earR+=.48*second;
        for(int i=0;i<2;i++){
            V paw=new V((1-2*i)*(8+15*track),23+10.47*release+6.75*track-4.33*catching,33.4-13*track);
            Paw(ref p,i,paw,Reach(u,.05,.148,.853,.957),.14,.27);
        }
    }

    // On the close smart perch the outward toss uses the open side.
    // Follow the same arc with the eyes, leading the catch slightly.
    internal static void TrackToss(ref Posture p,V tip,double seconds)
    {
        double u=seconds/Duration(8);
        double tracking=Reach(u,.185,.302,.697,.824)*new View{tip=tip}.Overhead;
        if(tracking<=0)return;
        double swing=Beat(u,.291,.118)+Beat(u,.714,.132);
        double glance=-Math.Sign(tip.x)*swing;
        double turn=Ease.Bound(-1.12*Math.Sin(p.yaw)+.36*glance,-1.25,1.25);
        p.look.x=Ease.Mix(p.look.x,turn,tracking);
        p.look.z=Ease.Mix(p.look.z,-.125*glance,tracking);
        p.gazeX=Ease.Mix(p.gazeX,glance,tracking);
    }

    static void Launch(ref Posture p,double u)
    {
        double back=Reach(u,.163,.309,.338,.422),fly=Reach(u,.34,.425,.474,.615);
        double follow=Reach(u,.388,.541,.589,.734),land=Beat(u,.806,.071);
        double watch=Reach(u,.46,.585,.614,.754)-Reach(u,.637,.738,.77,.833);
        p.chest+=new V(-3.7*back+4.3*fly,2.16*back-2.54*fly-2.6*land,-2.59*back+5.1*fly);
        p.head+=new V(-3.74*back+4.5*fly+2.48*watch,1.75*back-4*fly+3*follow-2.6*land,4.47*fly);
        p.look=new V(.29*fly+.56*watch,.11-.43*follow+.15*land,.21*back-.18*fly-.12*watch);
        p.gazeX=watch;p.gazeY=follow;p.chestTilt=.12*back-.17*fly;
        p.tailSide+=.18*back-.41*fly;p.spark=.63*fly;
        double profile=Ease.Ramp(Math.Sin(p.yaw),.12,.88);
        V toss=V.Mix(new V(21,29,24+6*profile),new V(27+3*profile,43-8*profile,7+23*profile),back);
        toss=V.Mix(toss,new V(28,30,33),fly);
        Paw(ref p,0,toss,Reach(u,.048,.16,.479,.647),.19,.37);
        Paw(ref p,1,new V(-20,29-4*land,29),Reach(u,.609,.731,.845,.958),.14,.27);
    }

    static void Catch(ref Posture p,double u)
    {
        double load=Beat(u,.22,.088),up=Reach(u,.22,.318,.365,.497),land=Beat(u,.475,.066);
        double offer=Reach(u,.558,.714,.782,.905);
        double look=Reach(u,.08,.211,.321,.533);
        p.hips.y+=6.03*up-1.34*load;
        p.chest+=new V(5*up,6.41*up-4.14*load-3.42*land,5*offer);
        p.head+=new V(7.24*up,6.83*up-6.25*load-4.23*land+1.16*offer,3.4*offer);
        double follow=Ease.Mix(-1,1,Ease.Ramp(u,.083,.289))*look;
        p.look=new V(.54*follow,-.36*look+.211*land-.121*offer,-.14*look+.18*offer);
        p.gazeX=.8*follow;p.gazeY=.83*look;p.spark=.89*look;
        p.open=1-.84*land;p.happy=.67*offer;p.smile=.96;p.blush=.86*offer;
        p.tailSide+=.23*up;p.tiltTip+=.52*offer;
        for(int i=0;i<2;i++){
            int s=1-2*i;
            V guard=new V(s*8.05,22.15+4.24*offer-3.81*land,28+8*offer);
            V raised=i==0?new V(33.8,55,14+12*Ease.Ramp(Math.Sin(p.yaw),.1,.93)):new V(-25,26,12);
            Paw(ref p,i,V.Mix(guard,raised,up),Reach(u-.03*i,.113,.291,.834,.954),.14,.21+.49*up);
        }
    }
}
#endif
