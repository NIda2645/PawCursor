using System;

internal static partial class Grove
{
    static void MarinePose(GroveKind kind,ref Posture p,double t,int variant)
    {
        double w=p.gesture;
        double side=(variant&1)==0?1:-1;
        double wave=side*w*Ease.Osc(t-.16);
        if(kind==GroveKind.Seal){
            double clap=Ease.Pulse(t,.34,.141)+Ease.Pulse(t,.55,.14)+Ease.Pulse(t,.76,.14);
            p.head.y+=w*4+1.4*clap;p.look.y-=.18*w;
            p.open*=1-.78*clap;p.smile+=.65*w;
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                V end=new V(s*(17-12.9*clap),17+2.4*clap,27.3+3*clap);
                p.Put(i,V.Mix(p.Foot(i),end,w));
            }
        }else if(kind==GroveKind.Shark){
            p.cradle.x+=.84*w*Ease.Osc(2.5*t);
            p.hips.x-=3.4*wave;p.head.x+=3.1*wave;
            p.head.y+=3.6*w;p.look.y-=.16*w;
            p.look.z+=.14*wave;p.mouth+=w*.92;
        }else if(kind==GroveKind.Octopus){
            p.look.z+=.24*wave;p.head.y+=2.54*w;
            p.mouth+=.4*w;p.smile+=.61*w;
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                V end=new V(s*(24.81-1.21*w),28.6+6.2*s*wave,16.7+1.4*s*wave);
                p.Put(i,V.Mix(p.Foot(i),end,w));
            }
        }else{
            double pulse=Ease.Pulse(t,.34,.143)+Ease.Pulse(t,.65,.156);
            p.cradle.y+=pulse;
            p.head.y+=w*5+3*pulse;p.look.z+=.19*wave;
            p.open*=1-.59*pulse;p.hips.x+=4*wave;
        }
    }
}

internal static partial class AnimalMotion
{
    // Keep the original hit frame and travel distance while giving each
    // body plan its own lead-in. Only the active side leaves its rest pose.
    static void MarineSwipe(Creature a,ref Posture p,Posture prior,int paw,double high,double touch,double side)
    {
        bool seal=a.Guest==GroveKind.Seal,shark=a.Guest==GroveKind.Shark;
        bool bell=a.Guest==GroveKind.Jellyfish;
        double dip=seal?6:shark?5:bell?10:3.6;
        p.chest=prior.chest+new V(-1.37*side*high,2.75*high-dip*touch,4*touch);
        p.head=prior.head+new V(side*(2.5*touch-2.14*high),3.28*high-dip*touch,3.6*touch);
        p.look.z+=side*.19*high;p.look.y+=.16*touch;
        if(bell)p.cradle.y+=high*.73;
        if(shark){p.mouth+=.51*high;p.cradle.x+=.54*side*high;}
        for(int i=0;i<2;i++)if(paw==3||paw==i+1){
            int s=i==0?1:-1;
            V lift=new V(s*(shark?31:25),bell?29:seal?19:24,shark?10:21);
            V contact=new V(s*(shark?12.4:7),2,36);
            V reach=V.Mix(V.Mix(prior.Foot(i),lift,high),contact,touch);
            reach.x+=s*7*4*touch*(1-touch);
            p.Put(i,reach);
        }
    }

    // Use the existing stride phase so a swimmer accelerates with the pointer.
    // The wave travels from the shoulders to the tail in quadrature.
    static bool MarineTravel(Creature a,ref Posture p,double t,double run,double length)
    {
        double swing=S(t),lead=C(t);
        p.cradle=new V(swing,lead,1);
        if(a.Guest==GroveKind.Seal){
            double press=.5-.5*lead;
            p.hips=new V(0,13+1.35*swing,-9.1);
            p.chest=new V(0,16.52+3.5*press,6.47);
            p.head=new V(0,27.6+5.7*press,19.2+2.1*swing);
            p.look=new V(.06*swing,.08-.19*press,.07*swing);
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                p.Put(i,Contact(s*21.5,16,t,.52,length*.73,6.4));
                p.Put(i+2,new V(s*7,5.92+3.76*press,-35+3.7*lead));
            }
        }else if(a.Guest==GroveKind.Shark){
            double y=26.4+1.8*S(2*t);
            p.hips=new V(-5.1*swing,y,-15.8);
            p.chest=new V(1.38*swing,y+1,3.5);
            p.head=new V(3.74*swing,y+2.4,17.7);
            p.look=new V(.23*lead,.065,.12*swing);p.ground=0;
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                p.Put(i,i<2?new V(s*30.1,y-8.1+2.73*lead,-4.36):new V(s*6.6,y,-41));
            }
        }else{
            bool bell=a.Guest==GroveKind.Jellyfish;
            double pulse=.5+.5*lead;
            double h=bell?51.1+5.36*swing:35.4+3.23*lead;
            p.head=new V(1.73*swing,h,3.73+5.37*run);
            p.chest=p.head+new V(-1.51*swing,-18,-3.8);
            p.hips=new V(-1.6*swing,10,-9.5);
            p.look=new V(.09*lead,.06+.17*run,.09*swing);
            p.ground=bell?0:1;p.cradle.y=pulse;
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                V arm=Contact(s*20,i<2?18:-15,t+(i%2==0?.5:0),.59,length*.71,4.8);
                if(bell)arm.y+=12.7+2*swing;
                p.Put(i,arm);
            }
        }
        return true;
    }

    static bool MarineAct(Creature a,ref Posture p,string state,double age,double jump)
    {
        bool seal=a.Guest==GroveKind.Seal,shark=a.Guest==GroveKind.Shark;
        bool bell=a.Guest==GroveKind.Jellyfish;
        double nap=state=="sleep"?1:state=="lieDown"||state=="wake"?Ease.Ramp(p.head.y,48,22):0;
        double dash=state=="pounce"?Ease.Window(jump,.08,.32,.58,.96):0;
        double shake=state=="wash"||state=="earScratch"?Ease.Window(age,.1,.39,1.97,2.38):0;
        double dance=state=="purr360"||state=="roll"?Ease.Window(age,.05,.37,1.41,1.98):0;
        double start=state=="startle"?Ease.Pulse(age,.217,.206):0;
        double wave=S(age*.62),flow=S(age*1.21)*dance;
        p=CleanAction(p,state,age);
        double bob=(1-nap)*(.75*wave+6*start+6*dash+3.7*flow);
        double swish=.25*wave+.92*flow+shake*S(age*2.3);
        p.cradle=new V(swish+.92*dash*S(3*jump),.18+.18*C(age*.62),dash);
        p.open*=1-nap;p.look.z+=.29*flow+.17*shake*C(age*1.4);
        p.look.x+=.13*swish;p.look.y-=.17*dash;
        if(shark){
            double high=24.4+bob-8*nap;
            p.hips=new V(-2.25*swish,high,-15);
            p.chest=new V(0,high+1.5,1.4);
            p.head=new V(2.12*swish,high+3.5,17.6);
            p.ground=0;
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                p.Put(i,i<2?new V(29.5*s,high-9+2*swish*s,-3.4):new V(s*5,high,-39));
            }
        }else if(seal){
            p.hips=new V(0,13,-9.8);
            p.chest=new V(0,19+bob*.3-5*nap,6.3);
            p.head=new V(3*flow,39+bob-16*nap,16+8.34*nap);
            p.look.y+=.14*nap;
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                double lift=shake*Ease.Limit(.56+.58*s*S(age*1.2));
                p.Put(i,new V(s*(22+3*lift),3+18*lift,19+5*lift));
                p.Put(i+2,new V(7.5*s,6-2*nap+3*swish,-33));
            }
        }else{
            double high=bell?50.25+2.41*wave-20*nap:34.7-7.17*nap;
            p.head=new V(2.94*flow,high+bob,3.45);
            p.chest=p.head+new V(0,-20.47,-.28);
            p.hips=new V(-2.33*swish,11.12,-6.14);
            p.ground=bell?0:1;
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                p.Put(i,new V(19.3*s,4+(bell?4.5:0)+(i<2?shake*12.8:0),i<2?17.4:-15));
            }
        }
        return true;
    }
}
