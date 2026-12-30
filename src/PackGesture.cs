#if PAW_CARD_LAB
using System;

internal static partial class CardGestures
{
    // This independent courier always uses the stock black kitten. No state
    // from a desktop companion, costume or Studio preview is borrowed.
    internal static Posture Courier(double t,int dir,double leave){
        Posture p=Moves.Sit(t+1.035,false);
        p.yaw=dir*.36;
        if(t<.15||t>leave){
            double jump=t<.15?Ease.Limit(-t/.415):Ease.Limit((t-leave)/.303);
            double spring=Math.Sin(jump*Math.PI);
            double crouch=Ease.Pulse(t,t<.15?.007:leave+.015,.116);
            p.head.y+=4.2*spring-6.1*crouch;
            p.chest.y+=3.8*spring-3.7*crouch;
            p.hips.y+=4.2*spring-1.8*crouch;
            p.pitch+=.177*spring;
            p.roll+=dir*spring*.144;
            p.tailRise+=spring*.76;
            p.look=new V(dir*.20,-.08*spring,dir*.074);
            p.gazeX=.43*dir;p.open=1-.88*crouch;
            p.smile=.46+.43*spring;
            p.fl+=new V(2,5,6)*spring;p.fr+=new V(-3,7,3)*spring;
            p.bl+=new V(-2,3,-3)*spring;p.br+=new V(2,2,-5)*spring;
            if(t>leave){p.happy=.92;p.open=.76;}
        }
        FindGift(ref p,t,dir);
        return p;
    }
    static void FindGift(ref Posture p,double t,int dir){
        if(t<=0||t>=PackGift.Recover)return;
        double weight=Ease.Window(t,0,.16,1.88,PackGift.Recover);
        double listen=Beat(t,.205,.2),duck=Reach(t,.235,.54,.78,1.104);
        double tug=Beat(t,.55,.107)+.75*Beat(t,.76,.10);
        double lift=Reach(t,.765,1.125,1.77,2.04);
        double proud=Beat(t,1.219,.277),dip=Beat(t,1.535,.179);
        double send=Beat(t,1.754,.218),watch=Reach(t,1.625,1.881,2.12,PackGift.Recover);
        double tilt=dir*(.2*listen-.15*duck+.128*proud-.075*send);
        Posture q=p;
        double side=Math.Sin(p.yaw);
        double toward=dir*Math.Cos(p.yaw);
        double glance=-.30*side+.28*toward*watch;
        q.earL+=.27*Beat(t,.118,.094)+.16*duck-.13*proud;
        q.earR+=.31*Beat(t,.207,.11)+.20*duck-.12*proud;
        q.spreadL+=.18*listen;q.spreadR+=.19*listen;
        q.look=new V(glance+.22*toward*duck,
            -.12-.145*listen+.48*duck+.061*tug-.15*proud+.18*dip-.25*send-.14*watch,tilt);
        q.open=1-.89*Beat(t,.278,.063)-.91*Beat(t,.771,.079)-.96*Beat(t,1.53,.08);
        q.pupil=.78*listen+.55*lift+.35*send;
        q.happy=.52*proud+.73*Beat(t,1.866,.154);
        q.gazeX=.4*dir*duck+.77*dir*watch-.21*side;
        q.gazeY=-.88*duck-.34*lift+.42*send+.39*watch;
        q.smile=.32+.65*proud+.5*send;q.blush=.62*lift+.3*watch;
        q.mouth=.34*listen+.39*Beat(t,1.081,.124)+.26*send;
        q.tailSide+=.31*dir*(listen+.6*lift);
        q.tailRise+=.13*listen-.10*duck+.16*proud;q.tiltTip+=.29*proud;
        double drop=5.1*duck+1.1*tug+3.37*dip;
        // The hind feet stay wherever the contact solver planted them.
        // Lift the shoulders before bending the elbows, not the whole rig.
        double up=Reach(t,.10,.365,1.83,2.084);
        q.chest=V.Mix(q.chest,new V(0,33.2,3.3),up);
        q.head=V.Mix(q.head,new V(0,61,10.1),up);
        q.chest+=new V(toward*duck*1.5,1.7*listen-.68*drop+2.06*proud+2.65*send,duck*2.8+2.28*send);
        q.head+=new V(toward*duck*3.2,3.5*listen-1.26*drop+3.5*proud+3.9*send,duck*5.85+1.35*send);
        q.chestTilt+=tilt*.27;
        for(int i=0;i<2;i++){
            int sign=i==0?1:-1;
            double delay=sign*(toward>=0?1:-1)>0?0:.125;
            double reach=Reach(t,.27+delay,.548+delay,1.747+delay*.45,2.044+delay*.5);
            double scrape=Beat(t,.534+delay,.142)+.81*Beat(t,.748+delay*.47,.092);
            double curl=Reach(t,.484+delay,.952,1.598,1.81);
            double push=Reach(t,1.51,1.737,1.789,1.977);
            V find=new V(sign*(14-6.5*scrape)+toward*2.6,12.5+2*scrape,17+6.2*scrape);
            V hold=new V(sign*10.65+toward*2.15,23.0+2.1*proud-4.38*dip,23.9-2.53*dip);
            V target=V.Mix(find,hold,Ease.Ramp(t,.742+delay*.3,1.083));
            target+=new V(toward*5.4+sign*4.7,9.7,6.15)*push;
            Paw(ref q,i,target,reach,.31*curl,.44*curl+.15*push);
        }
        p=Posture.Mix(p,q,weight);
    }
}
#endif
