using System;

internal static partial class AnimalMotion
{
    static void Mammal(Creature a,ref Posture p,string state,double t,double jump){
        bool rabbit=a.Gait==GaitType.Bound,fox=a.Group=="fox",dog=a.Group=="shiba";
        bool raccoon=a.Group=="raccoon",mouse=a.Ham!=null;
        bool rest=state=="idle"||state=="sit"||state=="loading";
        double sniff=mouse?a.Ham.Sniff:1;
        if(rest){
            double u=Ease.Fraction(t/4.2);
            double listen=Ease.Window(u,.11,.19,.29,.45);
            if(rabbit){
                p.spreadL+=.39*listen;p.earR+=.29*Ease.Pulse(u,.31,.13);
                p.look.z-=.097*listen;
                p.head.z+=.58*S(4.36*t)*Ease.Window(u,.32,.39,.67,.76);
            }
            if(fox||dog){
                p.look.z+=a.Wag*(.105*S(t*.25)+.13*listen);
                p.tailSide+=a.Wag*(dog?.41:.21)*S(t*(dog?1.56:.42));
                p.earL+=listen*.29;p.earR-=listen*.103;
                p.look.x+=.13*listen;
                if(dog&&state=="sit")p.mouth+=Ease.Window(u,.37,.49,.79,.91)*(.33+.087*S(2.9*t));
            }
        }
        if((dog||fox)&&state=="knead"){
            // Play bow. Brace both forepaws, then lower the sternum while
            // the hindquarters stay high. An invitation ends on a weight shift.
            double bow=Ease.Window(t,.085,.55,1.94,2.49),bob=S(2.3*t);
            p=Moves.Idle(t);
            p.hips.y+=bow*4.2;p.hips.x+=1.7*bow*S(t*1.83);
            p.chest.y-=(13.25-.82*bob)*bow;p.head.y-=(15.6-1.62*bob)*bow;
            p.head.z+=3.45*bow;p.look.y-=.124*bow;
            p.look.z+=.095*S(t*.92)*bow;
            p.tailSide+=bow*(dog?.79:.53)*S(t*(dog?2.63:1.46));
            p.tailRise+=bow*.31;p.smile=.8*bow;p.mouth=(dog?.39:.21)*bow;
            for(int n=0;n<2;n++){
                double d=t-.047*n;
                double reach=Ease.Window(d,0,.33,2.1,2.55);
                p.Put(n,new V((1-2*n)*(10+2.34*reach),6.3*(Ease.Pulse(d,.146,.145)+Ease.Pulse(d,2.317,.207)),17+13.41*reach));
            }
        }
        if((dog||fox)&&state=="wash"){
            double shake=Ease.Window(t,.06,.35,.85,1.26)+.67*Ease.Window(t,1.22,1.47,1.75,2.11);
            p=Moves.Idle(t);
            p.head.x+=3.22*shake*S(4.45*t);p.look.x+=shake*.39*S(4.45*t);
            p.look.z+=shake*.28*S(4.45*t-.11);
            p.open*=1-.92*shake;
            p.chestTilt+=.148*shake*S(4.45*t-.085);
            p.hipTilt+=.099*shake*S(4.45*t-.221);
            p.earL+=shake*.428*S(4.45*t-.156);p.earR-=shake*.385*S(4.45*t-.193);
            p.tailSide+=.27*shake*S(4.45*t-.24);
        }
        if(raccoon&&state=="knead"){
            p=Moves.Sit(t,false);
            double hold=Ease.Window(t,.046,.479,2.07,2.54);
            double rub=S(2.37*t),sway=C(1.19*t);
            p.head+=new V(1.4*sway,-4.84,2.45)*hold;p.look.y+=.194*hold;
            p.look.x*=1-.92*hold;
            for(int i=0;i<2;i++){
                int side=1-2*i;
                V q=new V(5.6*side+1.96*sway,22.48+side*3.01*rub,25.25+side*2.27*C(2.37*t));
                p.Put(i,V.Mix(p.Foot(i),q,hold));
            }
            p.curlFL=p.curlFR=.405*hold;
        }
        if(rabbit&&state=="knead"){
            p=Moves.Idle(t);
            double down=Ease.Window(t,.028,.404,2.115,2.584);
            p.head.y-=10.74*down;p.head.z+=4.07*down;p.look.y+=.197*down;
            p.chest.y-=6.88*down;p.earL+=.32*down;p.earR+=.29*down;
            for(int j=0;j<2;j++){
                double u=Ease.Fraction(t*2.46+.5*j);
                double scoop=Ease.Window(u,.0,.24,.25,.581);
                p.Put(j,new V((1-2*j)*9.4,7.45*down*scoop,16+down*(4.6+9.22*S(u-.119))));
            }
        }
        if(state=="pounce"){
            double air=Ease.Window(jump,.256,.351,.66,.788);
            double load=Ease.Pulse(jump,.16,.15)+Ease.Pulse(jump,.836,.081);
            if(mouse){
                // The pursuit path is shared. Keep the body skimming the
                // surface and compress the legs into a short scamper.
                double height=p.offset.y;
                p=Moves.Locomotion(.47,Ease.Fraction(2.4*jump),a.Step*1.24);
                HamsterMotion.Move(a,ref p,2.4*jump,.52);
                p.offset.y=Math.Min(8.3,height*.17);
                p.chest.y-=3.15*load;p.head.y-=3.54*load;
                p.look.y+=.09*load;
                p.tailSide+=.32*air;p.spark=air;
                for(int i=0;i<4;i++){
                    double n=i%2==0?1:-1;
                    var q=p.Foot(i);
                    p.Put(i,V.Mix(new V(n*9,0,i<2?17:-13),q,.38+.48*air));
                }
            }else if(fox){
                p.look.y+=Ease.Window(jump,.543,.693,.809,.96)*.23;
                p.earL+=load*.23;p.earR+=.18*load;
                p.head.x+=2.76*Ease.Pulse(jump,.133,.135);
                p.tailRise+=.29*air;
            }else if(dog){
                p.offset.y*=.71;p.tailSide+=.44*S(jump*1.47)*air;
                p.mouth+=.28*air;
            }else if(raccoon)p.offset.y*=.6;
            else if(rabbit){
                p.earL+=.34*air;p.earR+=.38*air;
                p.bl.z-=5.61*air;p.br.z-=5.61*air;
                p.fl.z-=2.29*air;p.fr.z-=2.29*air;
            }
        }
        if((mouse||rabbit||raccoon)&&(state=="purr360"||state=="roll"||state=="spinFall")){
            bool rolling=state=="roll",happy=state=="purr360";
            double r=rolling?p.pitch/Ease.Tau:0;
            Posture mood=CleanAction(p,state,t);
            double life=rolling?.5-.5*C(r):happy?Ease.Window(t,.08,.38,2.15,2.56):Ease.Window(t,.13,.57,1.46,2.11);
            double dizzy=mood.dizzy;
            double bob=S(t*1.76*sniff);
            p=Moves.Idle(t);
            if(mouse||raccoon){
                double stand=happy?life:0;
                p=Posture.Mix(p,Moves.Sit(t,false),stand);
                p.head.x+=life*2.39*bob;p.look.z+=life*.17*bob;
                p.look.x+=.245*life*S(1.38*t);
                p.head.y+=stand*(2+1.26*bob);
                p.head.z+=stand*.88*S(t*sniff*5);
                for(int i=0;i<2;i++){
                    int n=1-2*i;
                    double lift=stand*(.5+.5*S(t*1.67+.5*i));
                    V q=new V(n*(8.25+4*lift),22.85+7.1*lift,24.86+1.2*lift);
                    p.Put(i,V.Mix(p.Foot(i),q,stand));
                }
                if(rolling){
                    double side=S(r);
                    p.head.y-=10.25*life;p.head.x+=4.72*side;
                    p.chest.y-=7.44*life;p.hips.y-=5.13*life;
                    p.look.z+=.32*side;p.look.y+=life*.153;p.look.x+=.35*side;
                    p.chestTilt+=.18*side;p.hipTilt+=.103*C(r)*life;
                    p.open*=1-.74*life;
                }
            }else{
                // Two springy hops. Yaw and heel kick peak in suspension,
                // and the paws return under the body before the next hop.
                double pop=happy?Ease.Pulse(t,.64,.323)+.74*Ease.Pulse(t,1.53,.34):0;
                double loaded=happy?Ease.Pulse(t,.279,.198)+Ease.Pulse(t,1.174,.195)+Ease.Pulse(t,1.916,.16):0;
                double twist=pop*S((t-.58)*1.14);
                p.offset.y=22.56*pop;p.yaw=.411*twist;p.roll=.121*twist;
                p.hips.y-=5.58*loaded;p.chest.y-=4.75*loaded;p.head.y-=5.54*loaded;
                p.earL+=.49*pop+.27*loaded;p.earR+=.44*pop+.32*loaded;
                p.fl.y+=9.9*pop;p.fr.y+=8.6*pop;
                p.bl+=new V(0,12*pop,-13*pop);p.br+=new V(0,9*pop,-11*pop);
                if(rolling){
                    p.chest.y-=8*life;p.head.y-=8*life;
                    p.look.z+=.26*S(r);p.earL+=.73*life;p.earR+=.69*life;
                    p.spreadL+=.13*S(r);p.spreadR-=.14*S(r);
                }
            }
            if(dizzy>0){
                p.head.x+=4.7*dizzy*S(t*1.38);p.look.z+=.246*dizzy*S(t*1.38-.072);
                p.chest.y-=6*dizzy;p.hips.y-=8*dizzy;p.head.y-=9*dizzy;
            }
            p.happy=mood.happy;p.smile=mood.smile;p.dizzy=dizzy;p.stars=mood.stars;p.phase=mood.phase;
        }
    }
}
