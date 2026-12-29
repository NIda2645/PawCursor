using System;

internal static partial class Grove
{
    static void FieldPose(GroveKind kind,ref Posture p,double t,int variant)
    {
        double w=p.gesture,side=(variant&1)==0?1:-1;
        double pulse=Ease.Pulse(t,.38,.126)+Ease.Pulse(t,.62,.128);
        switch(kind){
            case GroveKind.Pangolin:{
                double tuck=Ease.Window(t,.055,.36,.59,.97);
                p.gesture=tuck;
                p.head=V.Mix(p.head,new V(0,24,11),tuck);
                p.chest=V.Mix(p.chest,new V(0,21,4),tuck);
                p.hips+=new V(0,4,4)*tuck;
                double gather=Ease.Ramp(tuck,.26,.93);
                for(int i=0;i<4;i++){
                    double sign=(i%2==0?1:-1);
                    V curled=i<2?new V(6.2*sign,10.4,13.8):new V(7.5*sign,8.2,1.72);
                    p.Put(i,V.Mix(p.Foot(i),curled,gather));
                }
                p.look.x*=1-tuck;p.look.y+=.93*tuck;
                p.open*=1-tuck;p.tuck+=.77*tuck;
                break;
            }
            case GroveKind.Sloth:{
                // Embrace a vertical branch. Stagger the arms so each hand
                // closes around the bark on a different side of the fork.
                double hug=Ease.Window(t,.087,.345,.682,.945);
                double tilt=side*(.17*w+.21*hug);
                p.head+=new V(-1.24*side,-3.7,1.77)*hug;
                p.look.z+=tilt;p.look.x=Ease.Mix(p.look.x,.06*side,w);
                p.open*=1-.97*hug;p.smile+=.74*hug;p.cradle.y=side*w;
                for(int i=0;i<2;i++){
                    int s=1-2*i;
                    V q=new V(s*7.4+side*4.25,24.7+s*5.5,28.7);
                    p.Put(i,V.Mix(p.Foot(i),q,w));
                }
                break;
            }
            case GroveKind.Platypus:{
                // Anticipation, two quick shakes, then droplets fall away.
                double flick=Math.Sin(Ease.Tau*(t-.19)*3.48)*Ease.Window(t,.17,.31,.545,.78);
                p.head.x+=2.63*flick;p.head.y+=1.85*pulse;
                p.look.x=Ease.Mix(p.look.x,.61*side*flick,w);
                p.look.z+=.26*side*flick;p.look.y-=.23*pulse;
                p.open*=1-.9*Ease.Window(t,.22,.365,.61,.71);
                p.mouth+=.34*pulse;p.cradle.x=t;
                break;
            }
            case GroveKind.Alpaca:{
                double chew=w*Math.Sin(t*Ease.Tau*4.3);
                p.head.x+=side*1.23*chew;p.head.y+=1.52*chew;
                p.open*=1-.72*pulse;p.look.z+=side*.184*w;
                p.look.x+=.14*chew;p.earR+=.48*pulse;
                p.mouth+=w*(.31+.24*chew);p.cradle.x=chew;
                break;
            }
            case GroveKind.Kangaroo:{
                double peek=Ease.Window(t,.18,.43,.67,.91);
                p.head.y+=1.64*w-pulse*1.37;
                p.look.x*=1-w;p.look.y+=.38*peek;
                p.look.z+=.17*side*peek;p.cradle.x=side*peek;
                p.earL+=.43*Ease.Pulse(t,.38,.113);
                p.smile+=.82*peek;
                break;
            }
        }
    }
}

internal static partial class AnimalMotion
{
    static bool FieldTravel(Creature a,ref Posture p,double t,double run,double length)
    {
        if(a.Guest==GroveKind.Kangaroo){
            // Both long feet push off at once. Throughout contact their speed
            // is exactly opposite the root's motion, including fast chases.
            double support=.465-.158*run;
            double flight=Ease.Limit((t-support)/(1-support));
            double air=Math.Sin(flight*Math.PI);
            double load=Ease.Pulse(t,support*.49,support*.5);
            double lift=air*(6.2+8.3*run)-4.16*load;
            p=Posture.Stand();
            p.hips=new V(0,19.67+lift,-6);
            p.chest=new V(0,39+lift-2.31*load,4.37+air*3);
            p.head=new V(0,62+lift-3.6*load,12.4+air*3.1);
            p.look.y=.065+.145*load-.119*air;
            p.earL=p.earR=.11+.25*run+.24*air;
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                p.Put(i+2,Contact(s*12.65,4.3,t,support,length,9.4+10.4*run));
                p.Put(i,new V(10.56*s,25+lift,19.1+3.12*air));
            }
            p.ground=1-air;p.tiltTip=air-.6*load;
            return true;
        }
        if(a.Guest==GroveKind.Sloth || a.Guest==GroveKind.Platypus || a.Guest==GroveKind.Pangolin){
            bool slow=a.Guest==GroveKind.Sloth;
            double sway=S(t);
            double low=slow?6.1:4.18;
            p.hips.y-=low;p.chest.y-=low;p.head.y-=low;
            p.chest.x+=sway*(slow?2.42:1.52);
            p.look.z+=sway*(slow?.18:.083);p.tiltTip+=sway*.33;
            p.head.y+=S(2*t-.12)*(slow?.79:1.74);
            return true;
        }
        return false;
    }

    static bool FieldAct(Creature a,ref Posture p,string state,double age,double jump)
    {
        if(a.Guest==GroveKind.Kangaroo && (state=="idle" || state=="sit" || state=="loading" || state=="meow")){
            // Keep the pouch and folded forearms above the weight-bearing feet.
            double call=p.mouth;
            p=Moves.Sit(age,state=="loading");
            p.mouth=call;
            p.hips.y+=3.61;p.chest.y+=4.1;p.head.y+=3.8;
            p.fl=new V(11.85,24.21,18.75);p.fr=new V(-11.85,24.21,18.75);
            p.bl.z=p.br.z=7.48;
            p.look.x*=.56;
            return true;
        }
        if(a.Guest==GroveKind.Sloth && (state=="idle" || state=="sit")){
            p.open*=.87;p.smile+=.74;
            p.look.z+=.135*S(age*.22);
            return true;
        }
        return false;
    }
}
