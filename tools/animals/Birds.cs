using System;

internal static partial class AnimalMotion
{
    // Penguin contact is the webbed foot or belly. The chick preens by
    // rotating its beak toward the lifted wing. Neither has weight-bearing
    // forepaws. Keep both shoulder anchors outside the throat volume.
    static void BirdMotion(Creature a,ref Posture p,string state,double time,double jump){
        bool chick=a.Group=="chick";
        bool turn=state=="purr360",stagger=state=="spinFall";
        bool tidy=state=="wash"||state=="earScratch";
        double phase=state=="roll"?p.pitch/Ease.Tau:0,loft=p.offset.y;
        double sleep=state=="sleep"||state=="lieDown"||state=="wake"?Ease.Ramp(p.head.y,51,23):0;
        double clean=tidy?Ease.Window(time,.04,.43,1.89,2.36):0;
        double work=state=="knead"?Ease.Window(time,.06,.46,2.17,2.59):0;
        double wave=S(time*.48),step=S(1.94*time);
        double peck=chick?work*Ease.Pulse(Ease.Fraction(time*2.21),.54,.30):0;
        double wobble=stagger?Ease.Window(time,.09,.6,1.56,2.11):0;
        double rest=stagger?Ease.Window(time,1.26,1.72,2.53,3.47):0;
        double roll=state=="roll"?.5-.5*C(phase):0;
        double slide=chick?0:roll;
        double dance=turn?Ease.Window(time,.04,.37,2.21,2.58):0;
        double crouch=state=="pounce"?Ease.Pulse(jump,.16,.13)+Ease.Pulse(jump,.841,.095):0;
        double air=state=="pounce"?Ease.Window(jump,.233,.34,.69,.803):0;
        double pet=state=="pet"?.54+.17*wave:0;
        double dip=Ease.Limit(sleep+rest+.31*crouch+.24*pet+.7*slide);
        double bounce=wave*.65+(1.86*dance+1.25*wobble)*Math.Abs(step);
        double shift=4.9*(dance+wobble)*step+(chick?4.56*roll*S(phase):0);
        double scavenging=chick?work:0;
        p=CleanAction(p,state,time);
        p.offset.y=state=="pounce"?loft*(chick?.53:.39):state=="startle"?4.22*Ease.Pulse(time,.234,.195):0;
        p.hips=new V(shift*.51,18.6+bounce-5.07*dip,-2.4-4.3*slide+air);
        p.chest=new V(shift*.72,33.4+bounce-10*dip-4.33*slide-6*scavenging-4.69*peck,2.2+5.52*sleep+9.2*slide+7.45*scavenging);
        p.head=new V(shift,55.1+bounce-16*dip-6.72*slide-12*scavenging-9.2*peck,5.1+6.19*dip+12.1*slide+12.8*scavenging+4.95*peck);
        p.head+=new V(6.8*clean,-3.42*clean,1.3*clean);
        p.head.y+=2.4*air-3.8*crouch+1.32*dance*S(3.88*time-.12);
        p.look.y+=.14*sleep+.276*scavenging+.579*peck+.34*clean-.064*dance;
        p.look.x+=clean*(.97+.12*S(2.26*time))+.204*dance*S(1.01*time-.15);
        p.look.z+=-.23*clean+.127*shift/5+.34*wobble*C(2.37*time);
        p.open*=1-.74*clean*(.5+.5*S(2.23*time));
        p.yaw=chick?.155*roll*S(phase*2):0;
        p.hipTilt=.038*shift;p.chestTilt=.031*shift;
        double beat=chick?5.18:2.29;
        double cheer=Ease.Limit(dance+air+(chick?roll:work)+.75*wobble);
        double fluff=state=="wake"?Ease.Window(time,.6,1.07,1.57,2.23):0;
        for(int i=0;i<2;i++){
            int side=1-i*2;
            double wing=Ease.Limit(cheer*(.58+.405*S(beat*time-.035*i))+.81*fluff);
            double lift=clean*(i==0?.675+.167*C(2.28*time):.12);
            double flap=Ease.Limit(lift+wing+.375*slide);
            double amp=chick?9.8:14.2;
            V tip=new V(side*(21.86+amp*flap)+.82*shift,17.6+1.26*wave-3.14*dip+21.54*flap,5.6+8.31*dip+5.35*cheer+8.4*lift);
            if(slide>0)tip=V.Mix(tip,new V(28*side,7.4,-5.2+4*side*S(phase*2)),slide);
            p.Put(i,tip);
            double kick=Ease.Limit(dance+wobble)*Math.Max(0,side*step);
            double pat=chick?0:work*Math.Max(0,side*S(2.04*time));
            V foot=new V(10.3*side,7.3*kick+4.1*pat+5.66*air,1.88+4.2*kick+4*pat-8.3*air);
            if(slide>0)foot=V.Mix(foot,new V(9.4*side,2.25+1.79*side*S(phase*2),-15.66+4.13*side*C(phase*2)),slide);
            p.Put(i+2,foot);
        }
    }
}
