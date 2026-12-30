#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    int home;
    CardHome.Pet house;
    double homeClock,homeWake,homeAct,homeWag,homePant,homeHop;
    bool HomeCap {get{return look.CardHead!=0||look.Hat!=HatType.None;}}
    // Ordinary gait oscillation crosses zero twice per stride. Mirror a
    // tucked tail only for a deliberate sweep to the other side of the body.
    double HomeTailSide {get{return 1-2*Ease.Ramp(p.tailSide,-.56,-1.78);}}

    // Express each breed on the existing world-space contact plan. Rear
    // paws move only by the fixed wheelbase offset. A tapping front paw
    // keeps the exact point that the pointer controller requested.
    void HomePose(){
        double t=homeClock=CardReduced?.43:beat;
        double rise=homeWake=Ease.Ramp(p.head.y,21,41)*(1-Ease.Limit(p.snooze+p.tuck));
        // A low point in a running stride is still a full wheelbase. The
        // separation along the spine distinguishes it from sitting down.
        double span=Ease.Ramp(p.chest.z-p.hips.z,12.41,17.62);
        double standing=Math.Max(Ease.Ramp(p.hips.y,14,23),span);
        double reach=house.Stretch*(.32+.68*standing)*rise;
        double lower=house.Drop*rise;
        V original=p.HeadCenter;
        p.hips.y-=lower*standing;p.hips.z-=reach*.7;
        p.chest.y-=lower*.95;p.chest.z+=reach*.3;
        p.head.y-=lower;p.head.z+=reach*.4;
        p.look.y-=rise*.096;
        p.bl.z-=reach*.58;p.br.z-=reach*.58;
        p.hearts=0;
        if(p.groom!=0){
            int i=p.groom>0?0:1;
            p.Put(i,p.Foot(i)+(p.HeadCenter-original)*Math.Abs(p.groom));
        }
        double quiet=HomeTransition(t)*rise*
            (1-Ease.Limit(p.call+p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch+p.spinner+p.gesture));
        double offset=home>=CardHome.Husky?.011*(home%4):.067*(home%3);
        double phase=Ease.Fraction(t*(.17+.007*(home%5))+offset);
        double act=homeAct=quiet*Ease.Window(phase,.06,.17,.33,.47);
        double wag=Math.Sin(t*(5.2+home%3)+.4+.34*Math.Sin(2.07*t));
        double strength=.65+.22*Math.Cos(t*1.62+.68*home)+.19*act;
        double stride=Ease.Ramp(p.tailRise,.16,.75)*Ease.Bound(p.tailSide,-.54,.54);
        homeWag=CardReduced?0:rise*(strength*wag+.38*stride);
        homePant=Math.Max(p.mouth,.13*p.smile);
        homeHop=Ease.Ramp(Math.Min(Math.Min(p.fl.y,p.fr.y),Math.Min(p.bl.y,p.br.y)),2,9)*rise;
        // A pounce raises the whole skeleton. The front feet tuck back in
        // before touchdown, while a glider still needs its membrane open.
        if(home==CardHome.Glider)
            homeHop=Math.Max(homeHop,homeFlight*rise*Ease.Ramp(p.offset.y,.62,23.1));
        if(CardSeconds<0)HomeStrideDetails(span);
        switch(home){
            case CardHome.Corgi:
                p.hips.x+=act*2.81*homeWag;p.hipTilt+=.18*homeWag*act;
                p.spreadL+=.28*act;p.spreadR+=.13*act;
                homePant+=rise*(.42+.15*Math.Sin(t*5.28))+.31*act;
                break;
            case CardHome.Poodle:
                double bounce=act*(.5-.5*Math.Cos(t*10.78));
                p.head.y+=2.86*bounce;p.chest.y+=1.94*bounce;
                p.earL+=.32*bounce;p.earR+=.29*bounce;
                p.fl.y+=2.2*act*(1+Math.Sin(5.39*t));
                p.fr.y+=2.2*act*(1-Math.Sin(5.39*t));
                homePant+=.45*act;
                break;
            case CardHome.Dachshund:
                p.head+=new V(Math.Sin(5.4*t)*3.2,-8.36,7.8)*act;
                p.chest.y-=2.6*act;
                p.look.y+=act*(.44+.073*Math.Sin(t*11.27));p.gazeY+=.65*act;
                break;
            case CardHome.Samoyed:
                p.look.y-=act*.18;p.head.y+=act*1.75;
                p.happy+=.92*act;p.smile+=rise*.44;
                homePant+=rise*(.57+.13*Math.Sin(t*5.38))+.18*act;
                break;
            case CardHome.Schnauzer:
                p.look.x-=.42*act;p.look.z+=.25*act;
                p.earL+=.42*act;p.gazeX-=.39*act;
                break;
            case CardHome.Retriever:
                p.look.z-=.47*act;
                p.head+=new V(3.6,1.4,2.44)*act;
                p.open+=.06*act;homePant+=rise*(.63+.17*Math.Sin(5.91*t));
                break;
            case CardHome.Beagle:
                double sniff=act*(1-Ease.Ramp(phase,.223,.31));
                p.head+=new V(-3,-5.19,6.6)*sniff;
                p.look.y+=.38*sniff-.34*(act-sniff);
                p.look.x+=.13*Math.Sin(t*6.3)*act;
                homePant+=.55*(act-sniff);
                break;
            case CardHome.Pug:
                double snort=Ease.Pulse(phase,.256,.036)*quiet;
                p.look.y+=.35*snort-.17*act;
                p.head.y+=2.2*act-5.28*snort;
                p.open*=1-snort;homePant+=.32*rise+.32*snort;
                break;
            default:
                if(home<=CardHome.Jerboa)HomeSmallPose(phase,quiet);
                else if(home<=CardHome.Donkey)HomeZooPose(phase,quiet);
                else if(home<=CardHome.Wolf)HomeNeighborPose(phase,quiet);
                else HomeForestPose(phase,quiet);
                break;
        }
        homePant=Ease.Limit(homePant);
        // The torso squashes and stretches at every landing. Cancel only
        // the horizontal stretch at foot targets; leave the paw's roll to
        // SolvePaw, and leave aimed taps and grooming to the controller.
        double weight=span*rise*Ease.Limit(p.ground)*(1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.gesture));
        if(weight>0&&CardSeconds<0){
            double lockScale=Ease.Mix(1,Math.Sqrt(Ease.Bound(p.scale,.68,1.32)),weight);
            for(int i=0;i<4;i++){
                V foot=p.Foot(i);
                foot.x*=lockScale;foot.z*=lockScale;p.Put(i,foot);
            }
        }
        HomeRecovery();
    }
    void HomeSmallPose(double phase,double quiet){
        double act=homeAct,t=homeClock;
        switch(home){
            case CardHome.Chinchilla:
                p.earL+=.31*act*(1+Math.Sin(t*6));
                p.earR-=.28*act;p.look.z+=.14*act;
                break;
            case CardHome.Cavy:
                p.head.y+=1.36*Math.Sin(12*t)*act;
                p.look.y+=.21*act;p.mouth+=act*(.47+.27*Math.Sin(12*t));
                break;
            case CardHome.Glider:
                double spread=Math.Max(homeHop,act);
                for(int i=0;i<2;i++){
                    int side=i==0?1:-1;
                    p.Put(i,p.Foot(i)+new V(side*(16+6.51*homeHop),12+2.43*homeHop,2.6)*spread);
                    double fly=homeFlight*homeHop;
                    p.Put(i+2,p.Foot(i+2)+new V(side*10.37,7.69,-.54)*fly);
                }
                p.look.y-=.18*spread;p.chest.y+=1.33*act;
                break;
            case CardHome.Sphynx:
                p.earL+=.44*act;p.earR+=.42*quiet*Ease.Pulse(phase,.43,.1);
                p.look.x-=.58*act;p.spreadL+=.48*act;
                break;
            case CardHome.Fold:
                p.open*=1-.99*act;p.look.y+=act*.41;p.head.y-=6.51*act;
                p.fl+=new V(-2,9.1,3)*act;p.fr+=new V(2,9.1,3)*act;
                break;
            case CardHome.Tapir:
                p.head.y-=4.08*act;p.look.y+=.18*act;
                p.look.x+=act*Math.Sin(t*4.2)*.34;
                break;
            case CardHome.Lemur:
                p.fl+=new V(-4.2,13,2.61)*act;
                p.fr+=new V(4.2,13,2.61)*act;
                p.look.x+=.43*act;p.head.y+=2.36*act;
                break;
            case CardHome.Jerboa:
                p.earL+=.31*homeHop;p.earR+=.42*homeHop;
                p.head.y+=3.25*act;p.chest.y+=2.33*act;
                p.look.z-=.38*act;p.open+=act*.1;
                break;
        }
    }
}
#endif
