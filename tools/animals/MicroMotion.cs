using System;

internal static partial class AnimalMotion
{
    static void MicroToy(Creature a,ref Posture p,double t,double weight){
        // Keep the supporting legs and shell in the original gait. Only
        // move the two arms that are actually playing with the ball.
        bool crab=a.Guest==GroveKind.Hermit,mantis=a.Guest==GroveKind.Mantis;
        double roll=S((crab?.8:mantis?1.28:.61)*t);
        double dip=.5+.5*C(.84*t);
        Posture q=p;
        q.stretch=1;q.spark=.68;q.smile=.55;q.earL=0;
        q.look=new V(.078*roll,.14+.073*dip,.049*roll);
        q.head=new V(1.22*roll,(crab?24.3:mantis?34.1:29.8)-1.87*dip,crab?18.7:mantis?17.4:21.2);
        q.chest=new V(.68*roll,crab?14.3:mantis?21:17.4,crab?7.6:mantis?7.3:11.5);
        for(int i=0;i<2;i++){
            double s=i==0?1:-1;
            if(crab)q.Put(i,new V(s*17.6,10.6+1.45*roll*s,30.2+1.4*roll*s));
            else if(mantis)q.Put(i,new V(s*11.47,13.8+1.17*roll*s,34.1-.9*roll*s));
            else q.Put(i,new V(s*10.58,5.5+2.87*Math.Max(0,roll*s),37.42+1.31*roll*s));
        }
        p=Posture.Mix(p,q,weight);
    }
    static bool MicroTravel(Creature a,ref Posture p,double t,double run,double length)
    {
        p=Posture.Stand();
        double swing=S(t),bounce=S(2*t);
        if(a.Guest==GroveKind.Chameleon){
            // Measured, rocking stride. Each foot keeps its contact point
            // while the torso sways through the diagonal support pair.
            LittleStride(a,ref p,t,run,length);
            p.hips.y+=2.37;p.chest.y+=4.3;
            p.head.y+=7.4;p.head.z+=2.6;
            p.head.z+=3.2*bounce;p.chest.z+=2.64*bounce;p.hips.z+=1.44*bounce;
            p.look.y-=.09*bounce;
            return true;
        }
        bool crab=a.Guest==GroveKind.Hermit;
        p.cradle=new V(swing,C(t),1);
        p.hips=new V(swing,crab?16.7:13.1,-10.1);
        p.chest=new V(-1.07*swing,(crab?15.3:20.7)+1.1*bounce,crab?8.3:5.6);
        p.head=new V(-1.55*swing,(crab?21.13:36.7)+1.53*bounce,crab?19:15.5);
        p.look=new V((crab?.27:.083)*swing,.089*bounce,.079*swing);
        if(crab)p.yaw=.76;
        for(int i=0;i<4;i++){
            int s=1-(i%2)*2;
            if(i<2){
                // Claws and raptorial forelegs are carried off the floor.
                p.Put(i,new V((crab?23:19)*s,(crab?10.2:17.3)+s*3.1*swing,22.5+s*3.1*C(t)));
            }else{
                V f=Contact(23*s,crab?-6:-18,t+(s<0?.5:0),.61,length,5);
                if(crab){
                    double dz=f.z+6;
#if PAW_CARD_LAB
                    dz=13*Math.Tanh(dz/13);
                    f.z=dz-6;
#endif
                    f.x-=.69*dz;f.z-=.29*dz;
                }
                p.Put(i,f);
            }
        }
        return true;
    }

    static bool MicroAct(Creature a,ref Posture p,string state,double age,double jump)
    {
        // Keep blink, gaze, pointer response, and the shared action clock.
        // Never force a resting raised claw down into the walking cycle.
        LittleAction(a,ref p,state,age,jump);
        bool crab=a.Guest==GroveKind.Hermit,mantis=a.Guest==GroveKind.Mantis;
        double rest=Ease.Ramp(p.head.y,21,13);
        double hunt=state=="pounce"?Ease.Window(jump,.18,.42,.6,.85):0;
        if(!crab && !mantis){
            p.chest.y+=3.8*(1-rest);p.hips.y+=2.29*(1-rest);
            p.head+=new V(0,6.35*(1-rest),2.26);
            p.earL=hunt;
            return true;
        }
        p.hips.y+=crab?5.55:1.8;
        p.chest+=new V(0,(crab?2.6:8.62)*(1-rest),crab?-1.1:-4.28);
        p.head+=new V(0,(crab?-.8:14.8)*(1-rest)+(crab?1.62:4)*rest,crab?-4.1:-7.9);
        if(crab){p.head.z-=10.5*rest;p.chest.z-=4.6*rest;}
        for(int i=0;i<2;i++){
            int s=1-2*i;
            double tidy=Ease.Limit(s*p.groom);
            double y=crab?10.5:18.9;
            V q=new V((crab?23:19.95)*s,y*(1-.66*rest)+.9*S(age*.57+s),23.4-5.1*rest);
            q+=new V(s*3.4,6,3)*tidy;
            q+=new V(-s*5,-y*.57,14)*hunt;
            p.Put(i,q);
            if(crab)p.Put(i+2,new V(23*s,0,-6));
        }
        return true;
    }
}

internal static partial class Grove
{
    static void MicroPose(GroveKind kind,ref Posture p,double t,int variant)
    {
        double side=(variant&1)==0?1:-1;
        double hold=p.gesture;
        if(kind==GroveKind.Hermit){
            double peek=Ease.Window(t,.38,.51,.59,.72);
            double hide=hold*(1-.68*peek);
            double withdraw=Ease.Ramp(hide,.17,.87);
            p.head+=new V(3.18*side*peek,-3.56*hide,-29.55*withdraw);
            p.chest+=new V(0,-2*hide,-22.7*withdraw);
            p.look.x+=side*.43*peek;
            p.open*=1-Ease.Ramp(hide,.57,.91);
            p.earR=hide;
            for(int i=0;i<2;i++)p.Put(i,V.Mix(p.Foot(i),new V((1-2*i)*13.54,12.1,15.4),hide));
        }else if(kind==GroveKind.Chameleon){
            double aim=Ease.Window(t,.12,.34,.53,.78);
            double flick=Ease.Window(t,.34,.405,.494,.635);
            p.head+=new V(2.6*side*aim,2.96*aim,3.6*flick);
            p.look.x-=side*.36*aim;p.look.y+=.11*aim;
            p.mouth+=.86*flick;p.earL=flick;
            p.gazeX+=side*.38*aim;p.tiltTip+=hold;
        }else{
            double load=Ease.Window(t,.01,.27,.355,.46);
            double catchIt=Ease.Window(t,.345,.454,.53,.76);
            p.chest+=new V(0,1.62*load-2.99*catchIt,4.5*catchIt);
            p.head+=new V(side*2.7*load,2*load-4.55*catchIt,4.3*catchIt);
            p.look.z+=.28*side*load;p.look.y+=.26*catchIt;
            p.pupil+=.4*load;
            for(int i=0;i<2;i++){
                int s=1-i*2;
                V hand=p.Foot(i)+new V(s*8.24,10.3,2.68)*load;
                hand=V.Mix(hand,new V(s*9.88,10.5,40.9),catchIt);
                p.Put(i,hand);
            }
        }
    }
}
