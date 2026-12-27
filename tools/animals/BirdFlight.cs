using System;

// During walking, the ankle is the fixed anchor. Once airborne, the tips
// drive the wing blades and the feet trail under the rump. Both renderers
// use the same four targets and neck spacing.
internal static partial class AnimalMotion
{
    static V FoldedWing(Posture p,int side){
        return V.Mix(p.chest,p.hips,.51)+new V(19.28*side,-4.9,-11.78);
    }

    static V FlightTip(Posture p,int side,double stroke,double sweep){
        double phi=.82*stroke+.10;
        V joint=V.Mix(p.chest,p.hips,.28);
        double outwards=14.45+28.35*Math.Cos(phi);
        return joint+new V(side*outwards,26.5*Math.Sin(phi)-2.1,-2.8+sweep-4.4*stroke);
    }

    static void AvianTravel(Creature a,ref Posture p,double t,double run,double length){
        bool duck=a.Kind=="duck",sparrow=a.Kind=="sparrow",crow=a.Kind=="crow";
        double air=Ease.Ramp(run,duck?.48:sparrow?.23:.32,duck?.94:sparrow?.67:.79);
        double support=Ease.Mix(duck?.62:.589,.47,run);
        double sway=C(t-.268),bounce=.5-.5*C(2*t);
        double transfer=(duck?3.18:crow?1.57:2.28)*sway;
        double bob=a.Bounce*bounce*.76;
        double track=duck?10.3:sparrow?6.83:8.46;
        double hop=0;
        if(sparrow){
            support=.412;
            double swing=Ease.Limit((t-support)/(1-support));
            hop=4*swing*(1-swing);
            transfer=.51*S(t);bob=-1.81*Ease.Pulse(t,.304,.142)-1.49*Ease.Pulse(t,.073,.088);
        }
        p=Posture.Stand();
        p.offset.y=hop*5.58;
        p.ground=1-Ease.Ramp(hop,.11,.65);
        p.hips=new V(transfer,20.41+bob,-6.13);
        p.chest=new V(1.18*transfer,31.08+bob,3.33);
        double peer=crow?-1.98*S(2*t-.15):sparrow?1.38*hop:1.16*S(2*t-.21);
        p.head=new V(1.24*transfer,53.05+.67*bob+.67*S(2*t-.23),10.92+peer);
        p.look=new V(.056*S(t),.043*C(2*t)-.055,.024*C(t));
        p.hipTilt=.034*transfer;p.chestTilt=.028*transfer;
        p.cradle.y=.24*S(2*t-.26)+(duck?.37*sway:.06*hop);
        for(int i=0;i<2;i++){
            int side=1-2*i;
            V toe=Contact(track*side,1.38,t+(sparrow?0:i*.5),support,length,duck?5.94:sparrow?3.73:7.66);
            toe.x+=side*toe.y*(duck?.27:.13);
            p.Put(i+2,toe);
            p.Put(i,FoldedWing(p,side)+new V(side*(1.64*hop+1.72*bounce),side*transfer*.53,1.61*S(t+i*.5)));
        }
        if(air<=0)return;
        Posture fly=Posture.Stand();
        double beat=(crow?1:2)*t,stroke=S(beat);
        // The body rises a fraction of a stroke after the wing sweeps down.
        double surge=2.42*S(beat+.355);
        fly.offset.y=14.74+(sparrow?5.36:0)+surge;
        fly.hips=new V(0,22.52,-12.36);
        fly.chest=new V(0,29.28,7.35);
        fly.head=new V(0,42.67-.51*surge,24.38);
        fly.look=new V(.037*S(t),-.13+.021*stroke,.048*C(t));
        fly.ground=0;
        fly.cradle=new V(0,.31*C(beat-.14),1);
        fly.roll=.046*C(t);fly.pitch=.034*S(beat+.31);
        for(int i=0;i<2;i++){
            int side=1-2*i;
            fly.Put(i,FlightTip(fly,side,stroke,-1.4));
            fly.Put(i+2,new V((duck?8.44:6.57)*side,9.28+.64*stroke,-20.86+.8*side));
        }
        p=Posture.Mix(p,fly,air);
    }

    static void AvianAct(Creature a,ref Posture p,string state,double t,double jump){
        bool duck=a.Kind=="duck",sparrow=a.Kind=="sparrow",parrot=a.Kind=="parrot",crow=a.Kind=="crow";
        bool nap=state=="sleep"||state=="lieDown"||state=="wake";
        bool inFlight=state=="pounce",turn=state=="purr360",fall=state=="spinFall";
        bool preen=state=="wash"||state=="earScratch",food=state=="knead",pet=state=="pet";
        double phase=state=="roll"?p.pitch/Ease.Tau:0;
        double roll=.5-.5*C(phase),wheel=S(phase);
        double sleep=nap?Ease.Ramp(p.head.y,51,23):0;
        double loft=inFlight?Math.Min(32,p.offset.y*.68):0;
        double tuck=fall?Ease.Window(t,1.03,1.72,2.79,3.52):0;
        double dizzy=fall?Ease.Window(t,.09,.48,1.47,2.13):0;
        double joy=turn?Ease.Window(t,.095,.49,2.06,2.56):0;
        double stretch=state=="wake"?Ease.Window(t,.64,1.11,1.68,2.36):0;
        double tidy=preen?Ease.Window(t,.11,.56,1.78,2.36):0;
        double probe=food?Ease.Window(t,.064,.42,2.15,2.61):0;
        double dabble=duck?probe*(.44+.56*Ease.Pulse(Ease.Fraction(t*1.04),.68,.29)):0;
        double peck=0;
        if(food&&sparrow)peck=Ease.Pulse(t,.759,.182)+Ease.Pulse(t,1.026,.166)+Ease.Pulse(t,2.026,.209);
        if(food&&crow)peck=Ease.Pulse(t,1.532,.261)+.71*Ease.Pulse(t,1.958,.179);
        double hop=sparrow?(food?Ease.Pulse(t,.381,.175)+.78*Ease.Pulse(t,1.597,.18):joy*Math.Max(0,S(t*1.86))):0;
        double ask=crow&&food?Ease.Window(t,.139,.414,.967,1.32):0;
        double air=inFlight?Ease.Window(jump,.218,.362,.669,.827):0;
        double lift=inFlight?Ease.Window(jump,.105,.289,.783,.977):0;
        double load=inFlight?Ease.Pulse(jump,.155,.123)+Ease.Pulse(jump,.842,.105):0;
        double stamp=parrot?probe:turn?joy:0;
        double step=(stamp+dizzy)*S(t*(crow?1.53:duck?1.95:1.76));
        double bob=parrot?probe*S(2.44*t):0;
        double pulse=S(t*.54);
        double sink=Ease.Limit(sleep+tuck+.51*load+.53*roll+(pet?.36:0));
        double shift=(duck?3.15:2.56)*step+(sparrow?2.9:1.89)*wheel;
        if(parrot)shift-=joy*3.85; // Balance the wave over the planted foot.
        double nod=Ease.Limit(dabble+peck);
        double cheer=state=="startle"?Ease.Pulse(t,.186,.172):0;
        double inspect=(state=="peekBug"||state=="loading")?Ease.Pulse(Ease.Fraction(t*.41),.52,.29):0;
        double micro=Ease.Window(Ease.Fraction(.227*t),.22,.29,.40,.55);
        if(food||preen||nap||fall||turn||state=="roll"||inFlight)micro=0;
        double tilt=parrot?(micro*.39+joy*.31+.181*bob):crow?(.26*ask+.103*micro):.096*micro;
        double cover=sleep+.77*tuck;
        double feetUp=Ease.Limit(air+.51*hop+cheer*.44);
        double wingBeat=lift*S((crow?2:3)*jump-.17)+joy*S((duck?2.34:2.75)*t)+.54*stretch;
        double spread=Ease.Limit(lift+.88*stretch+.41*dizzy+.59*cheer+
            (duck?.89:sparrow?.77:parrot?.325:.27)*joy+.42*roll+.19*probe*(parrot?1:0));
        p=CleanAction(p,state,t);
        p.offset.y=loft+7.44*hop+6.28*cheer;
        p.ground=1-feetUp;
        p.hips=new V(shift,20.24+.35*pulse-4.71*sink+3.68*nod+2.48*air,-6.1-5.8*air+2*cover);
        p.chest=new V(shift*1.18,31.22+.75*pulse-7.65*sink-7.32*nod+1.85*bob-2.31*air,3.13+8.5*nod+4.13*air);
        p.head=new V(shift*1.22+.59*pulse,53.12+.91*pulse-10.68*sink-3.44*bob+2.19*cheer,10.52+2.21*inspect+1.31*micro);
        // A peck is driven by the neck and hinge, with the bill kept ahead
        // of the breast. The body counterbalances by raising the tail.
        p.head=V.Mix(p.head,new V(shift,23.56,34.29),nod);
        p.head=V.Mix(p.head,new V(0,42.31,24.24),air);
        p.head+=new V(7.47*tidy+5.41*cover,-2.1*tidy,-1.9*tidy-6.68*cover);
        // Arc the head around the collar rather than through the chest.
        V neck=p.head-p.chest;
        if(neck.Squared<20.31*20.31)p.head=p.chest+neck.Unit(V.Y)*20.31;
        p.look.x+=tidy*(1.13+.15*S(t*1.93))+.83*cover+.48*ask+.26*inspect;
        p.look.x=Ease.Mix(p.look.x,1.05,sleep);
        p.look.y+=.37*tidy+.19*cover+.27*inspect+.144*bob-.15*air;
        // Match the pitch at contact to each bill length, independent of
        // the generic expression's nod and the animation of the lower jaw.
        if(nod>0)p.look.y=Ease.Mix(p.look.y,duck?.687:crow?.58:.90,nod);
        if(!food&&!nap&&!preen&&!inFlight&&!fall)p.look.y-=.13;
        p.look.z+=tilt-.14*tidy-.16*cover+.118*wheel+.046*step;
        p.open*=1-.71*tidy*(.5+.5*S(1.93*t));
        if(food){p.open=1-.22*nod;p.happy=.12+.13*nod;}
        p.mouth=duck?dabble*(.33+.28*S(t*5.31)):peck*.32;
        p.cradle=new V(tidy,.36*wheel+.63*nod+.33*bob+.19*C(t*1.08),spread);
        p.chestTilt=.036*shift;p.hipTilt=.033*shift;
        if(fall){
            p.head.x+=3.56*dizzy*C(t*1.76);p.look.z+=.217*dizzy*S(t*1.84);
            p.look.x+=.34*dizzy*C(1.56*t);
        }
        double stance=duck?10.3:sparrow?6.83:8.46;
        for(int i=0;i<2;i++){
            int side=1-2*i;
            double stride=Math.Max(0,-step*side)*(sparrow?0:1);
            double kick=parrot&&i==0?joy:0;
            V toe=new V(stance*side,6.81*stride+1.8*hop,1.36+3.37*stride+1.84*hop);
            if(kick>0)toe=V.Mix(toe,new V(13.64+1.44*S(2.38*t),15.23+2.1*S(2.38*t),19.32+1.1*C(2.38*t)),kick);
            toe=V.Mix(toe,new V(7.77*side,9.24,-18.74),air);
            p.Put(i+2,toe);
            V tip=V.Mix(FoldedWing(p,side),FlightTip(p,side,wingBeat,1.11),spread);
            if(i==0)tip=V.Mix(tip,p.chest+new V(26,2.97+2.19*S(1.93*t),4.6),tidy);
            p.Put(i,tip);
        }
    }

    static void AvianStrike(Creature a,ref Posture p,Posture before,int paw,double up,double hit,double sign){
        p.hips=before.hips+new V(-sign*1.46*up,1.4*up-2.8*hit,1.67*hit);
        p.chest=before.chest+new V(-sign*2.76*up,2.67*up-6.97*hit,6.26*hit);
        p.head=before.head+new V(sign*(5.48*hit-1.94*up),2.83*up-10.53*hit,9.85*hit);
        p.look.y+=.217*hit;
        p.cradle.z=Math.Max(p.cradle.z,Math.Max(.83*up,.69*hit));
        for(int i=0;i<2;i++){
            int side=i==0?1:-1;
            bool active=paw==3||i==paw-1;
            V target=before.Foot(i);
            if(active){
                V arm=FlightTip(p,side,.81,6.21);
                target=V.Mix(target,arm,up);
                target=V.Mix(target,new V(19.13*side,5.54,25.76),hit);
                target.x+=side*(4.46*up*hit+24.5*hit*(1-hit)*(1-up));
            }else target+=new V(3.63*side*up,2.15*up-3.72*hit,5.61*hit);
            p.Put(i,target);
        }
    }
}
