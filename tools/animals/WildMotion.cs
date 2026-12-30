using System;

// The shared state machine decides when an action starts. Each body plan
// maps those beats to its own contacts before the ordinary pose crossfade.
internal static partial class AnimalMotion
{
    static bool RoundPear(Creature a){return a.Layout==SurfaceLayout.Lemon||a.Layout==SurfaceLayout.Shorts;}
    static void PearPose(Creature a,ref Posture p,double t,bool moving,double g,double stride,string action)
    {
        double sleep=moving?0:Ease.Ramp(p.head.y,43,22);
        if(action=="sleep")sleep=1;
        double tucked=Ease.Limit(Math.Max(p.tuck,Math.Abs(p.roll)*.73));
        double crouch=Ease.Limit(sleep+tucked);
        double wave=moving?S(t):0;
        double bounce=moving?a.Bounce*(.5-.5*C(2*t)):.68*S(.48*t);
        double lift=Ease.Ramp(p.offset.y,1,15);
        double dip=18.4*crouch+5.8*lift;
        double h=RoundPear(a)?38.35:42.65;
        double x=moving?2.8*wave:.55*p.head.x;
        double lean=2.6*crouch+4.6*lift;
        double turn=action=="purr360"?Ease.Window(t,.035,.34,2.2,2.62):action=="spinFall"?Ease.Window(t,.035,.34,1.18,1.68):0;
        bool hold=a.Layout==SurfaceLayout.Hold||a.Layout==SurfaceLayout.Shorts;
        double rub=action=="knead"?Ease.Window(t,.01,.36,2.15,2.69):0;
        double duck=(moving?0:Ease.Bound((54-p.head.y)*.28,-2.8,4))*(1-crouch);
        p.hips=new V(x*.57,h-dip+bounce,0);
        p.chest=new V(x*.79,h+18.4-dip*1.18+bounce-duck*.6,-.48+lean);
        p.head=new V(x,h+35-dip*1.37+bounce-duck,1.23+lean*1.62);
        if(moving)p.look=new V(.047*wave,.045*S(2*t),-.077*wave);
        else p.look=p.look*.59;
        p.look.y+=.18*crouch+.095*rub;
        for(int i=0;i<2;i++){
            double side=i==0?1:-1;
            double support=.61-.18*g;
            V leg=moving?Contact(11*side,1,t+.5*i,support,stride,5.84+3.9*g):
                new V(side*(11.4+3*crouch),1.7*lift,1+18.5*crouch-5*lift);
            p.Put(i+2,leg);
            double swing=moving?C(t+.5*i):0;
            double grip=hold?1-.49*(moving?1:0):Math.Max(crouch,rub);
            if(!moving&&!hold&&(action=="sit"||action=="idle"))
                grip=Ease.Window(Ease.Fraction(t/8.9),.53,.61,.72,.82);
            V rest=p.hips+new V(side*(23.25+.9*wave),-8.6+1.7*S(t*(moving?2:.47)+.1*i),2.68-10.3*swing);
            double stroll=moving?1.35*wave:0;
            V arms=p.hips+new V(side*(10.95+rub*1.2*C(t*2.22+.5*i)),-.82+stroll+rub*3.26*S(t*2.22+.5*i),20.5);
            if(a.Layout==SurfaceLayout.Shorts)arms.y-=5.45;
            V finger=V.Mix(rest,arms,grip);
            if(action=="wash"){
                double use=Ease.Limit(side*p.groom);
                V target=p.head+new V(side*7.6,p.Foot(i).y*.24-14,10.9);
                finger=V.Mix(finger,target,use);
            }
            if(action=="pounce"||action=="startle"||turn>0){
                double fling=Math.Max(turn,lift);
                finger=V.Mix(finger,p.chest+new V(side*31,3+7.8*S(t*2.1+i*.03),9.5),fling);
            }
            if(action=="pet")finger.y+=3*S(t*2.5);
            p.Put(i,finger);
        }
        p.offset.y*=.71;
        p.roll*=.89;
        p.pitch*=.57;
        p.ground=1-lift;
    }
    static void TravelWild(Creature a,ref Posture p,double phase,double run,double stride){
        p=Posture.Stand();
        if(a.Gait==GaitType.Pear)PearPose(a,ref p,phase,true,run,stride,"");
        else LittleStride(a,ref p,phase,run,stride);
    }
    static void ActWild(Creature a,ref Posture p,string action,double t,double jump){
        if(a.Gait!=GaitType.Pear){LittleAction(a,ref p,action,t,jump);return;}
        double phase=action=="roll"?p.pitch/Ease.Tau:0;
        bool sway=action=="roll",drunk=action=="spinFall",dance=action=="purr360";
        double land=action=="pounce"?Ease.Pulse(jump,.17,.138)+Ease.Pulse(jump,.845,.11):0;
        if(sway||drunk||dance||action=="earScratch"||action=="peekBug"){
            p=CleanAction(p,action,t);
            if(sway)p.head.y-=14*(.5-.5*C(phase));
            if(drunk)p.head.y-=30*Ease.Window(t,1.24,1.88,2.67,3.51);
        }else{
            p.pitch*=.32;p.roll*=.21;p.pivot=0;
            if(action=="pounce"){p.offset.y*=.57;p.head.y=54-9*land;}
        }
        PearPose(a,ref p,t,false,0,0,action);
        if(sway){
            double wave=S(phase);
            p.hips.x-=2.1*wave;p.chest.x+=1.68*wave;p.head.x+=5.14*wave;
            p.look.z+=.27*wave;
            p.fl+=new V(2.38*wave,4.55*wave,0);p.fr-=new V(2.38*wave,4.55*wave,0);
        }
        if(drunk||dance){
            double active=drunk?Ease.Window(t,.061,.32,1.17,1.69):Ease.Window(t,.11,.44,2.19,2.51);
            double yaw=Ease.Smooth(Ease.Limit((t-.13)/(drunk?1.34:2.28)));
            p.yaw=Ease.Tau*yaw;
            // Alternate feet at 30-degree support intervals. During stance
            // counter-rotate the contact in local space to hold it still.
            for(int i=0;i<2;i++){
                double step=Ease.Fraction(yaw*6+i*.5);
                double carry=step<=.5?0:Math.Pow(Math.Sin((step-.5)*Ease.Tau),2);
                double correction=(.25-step+Ease.Smooth(Ease.Limit((step-.5)*2)))*Ease.Tau/6;
                double r=11.4*(1-2*i);
                V foot=new V(r*Math.Cos(correction),carry*6.9,1-r*Math.Sin(correction));
                p.Put(i+2,V.Mix(p.Foot(i+2),foot,active));
            }
            p.head.x+=3.4*S(t*1.6)*p.dizzy;
            p.look.z+=.32*C(t*1.6)*p.dizzy;
        }
        p.hips.y-=land*5.9;p.chest.y-=land*6.81;p.head.y-=land*7;
        p.fl.y-=land*5.9;p.fr.y-=land*5.9;
    }
    internal static void Swipe(Creature a,ref Posture p,Posture before,int paw,double t)
    {
        // Preserve contact timing and the positional correction in Strike().
        // A standing animal reaches with a hand. A snake taps with its nose.
        double high=Ease.Window(t,.02,.21,.256,.4);
        double touch=Ease.Window(t,.25,.404,.54,.80);
        double side=paw==3?0:paw==1?1:-1;
        double left=p.slapL,right=p.slapR;
        p=before;
        p.slapL=left;p.slapR=right;
        if(Grove.Swimmer(a.Guest)){MarineSwipe(a,ref p,before,paw,high,touch,side);return;}
        if(a.Group=="mustelid"){MustelidStrike(a,ref p,paw,t);return;}
        if(a.Group=="birds"){AvianStrike(a,ref p,before,paw,high,touch,side);return;}
        if(a.Gait==GaitType.Waddle||a.Ham!=null){FrontBeat(a,ref p,before,paw,high,touch,side);return;}
        if(a.Gait==GaitType.Pear){
            p.hips=before.hips+new V(-side*high,1.5*high-9*touch,2.8*touch);
            p.chest=before.chest+new V(-2*side*high,1.5*high-15*touch,9.4*touch);
            p.head=before.head+new V(-3*side*high,2.58*high-19*touch,13.65*touch);
            for(int i=0;i<2;i++){
                bool active=paw==3||i==paw-1;
                double s=i==0?1:-1;
                V hand=before.Foot(i);
                if(active){
                    hand=V.Mix(hand,before.chest+new V(22*s,4.8,13.5),high);
                    hand=V.Mix(hand,new V(s*11,9.5,34),touch);
                }else hand+=new V(3.3*s,4*high-6*touch,6*touch);
                p.Put(i,hand);
            }
            return;
        }
        LittleSwipe(a,ref p,before,paw,high,touch,side);
    }
}
