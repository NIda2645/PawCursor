#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    int homeActor;
    string homePrevious;
    double homeAt,homeIdle,homeRun,homeFlight,homeStride,homeLift,homeReachL,homeReachR;
    double homeStep;
    V[] homeFeet;

    // Only interpolate consecutive frames of the same pet. Snap directly
    // to the supplied pose for still cards, repeats, replays and seeks.
    double HomeBlend(double current,bool target,double step){
        double amount=target?1:0;
        return current+Ease.Bound(amount-current,-step,step);
    }
    double HomeTransition(double t){
        bool quiet=CardState=="idle"||CardState=="sit";
        bool gait=CardState=="walk"||CardState=="run";
        bool hop=CardState=="pounce";
        double dt=t-homeAt;
        bool reset=homeActor!=home||dt<0||dt>.093||dt==0&&homePrevious!=CardState||
            CardReduced||CardSeconds>=0;
        double step=reset?1:dt/.166;
        homeIdle=HomeBlend(homeIdle,quiet,gait?step*1.67:step);
        homeRun=HomeBlend(homeRun,gait,step);
        homeFlight=HomeBlend(homeFlight,hop,step*1.65);
        if(home==CardHome.Jerboa){
            homeReachL=HomeBlend(homeReachL,CardState=="pawLeft"||CardState=="pawBoth",step*1.27);
            homeReachR=HomeBlend(homeReachR,CardState=="pawRight"||CardState=="pawBoth",step*1.27);
        }
        homePrevious=CardState;
        homeStep=gait&&!reset?dt:0;
        homeActor=CardReduced||CardSeconds>=0?0:home;
        homeAt=t;
        homeStride=Ease.Smooth(homeRun);
        homeLift=0;
        return CardReduced||CardSeconds>=0?0:Ease.Smooth(homeIdle);
    }

    // The first change from walk to run can switch the airborne paw to a
    // different return arc. Share a large displacement over the remaining
    // swing. Never ease a loaded foot, a tap, a groom or a wearable trick.
    void HomeRecovery(){
        if(homeFeet==null)homeFeet=new V[4];
        double step=homeStep*763;
        bool swing=step>0&&p.slapL+p.slapR+Math.Abs(p.groom)+p.gesture==0;
        for(int i=0;i<4;i++){
            V point=p.Foot(i);
            if(swing&&point.y>.41){
                V travel=point-homeFeet[i];
                if(travel.Squared>step*step){
                    double blend=(1-step/travel.Length)*Ease.Ramp(point.y,.41,1.83);
                    point-=travel*blend;
                    p.Put(i,point);
                }
            }
            homeFeet[i]=point;
        }
    }

    // The stance targets come from the controller. Only the unloaded
    // portion of a step may change its reach or ankle flexion.
    void HomeHooves(double weight,double travel,double nap){
        bool high=home==CardHome.Camel,donkey=home==CardHome.Donkey;
        double fore=(p.fl.y+p.fr.y)*.5,hind=(p.bl.y+p.br.y)*.5;
        double cycle=Ease.Bound((fore-hind)*.083,-1,1)*travel;
        double left=Ease.Bound((p.fl.y-p.fr.y)*.083,-1,1)*travel;
        double bob=Ease.Bound((p.chest.y-26)*.14,-1,1)*travel;
        // A longer shin keeps the hoof clear of the belly on the return.
        // The neck damps the thorax rather than duplicating its bounce.
        double shin=high?8.52:donkey?5.67:6.46;
        p.chest.y+=shin*weight-1.97*bob;
        p.hips.y+=(shin+.76)*weight+1.78*cycle;
        p.head.y+=shin*.77*weight+1.66*cycle-(high?2.6:1.41)*bob;
        p.head.z+=1.18*travel-.87*cycle;
        p.look.y+=.083*cycle+(high?.052:.082)*bob;
        p.chest.x+=left*(high?2.11:1.08);p.chestTilt+=.048*left;
        p.earL+=.16*travel-.09*cycle+.21*nap;
        p.earR+=.13*travel+.11*cycle+.29*nap;
        if(donkey){
            p.spreadL+=.16*left+.39*nap;p.spreadR+=.22*nap-.14*left;
            p.earL-=.28*p.call;p.earR+=.27*p.call;
        }
        if(travel>0){
            for(int i=0;i<4;i++){
                V f=p.Foot(i);
                double swing=Ease.Ramp(f.y,1.27,12.67)*travel;
                f.y-=(i<2?1.63:3.34)*swing;
                f.x+=(i%2==0?1.47:-1.47)*swing;
                p.Put(i,f);
                if(i==0)p.curlFL+=.45*swing;
                if(i==1)p.curlFR+=.45*swing;
                if(i==2)p.curlBL+=.24*swing;
                if(i==3)p.curlBR+=.24*swing;
            }
        }
        homeLift=travel*(.83+.22*bob)-.17*cycle;
    }

    void HomeStrideDetails(double span){
        double free=1-Ease.Limit(Math.Abs(p.groom)+p.gesture+p.stretch);
        double weight=homeWake*span*free;
        double travel=weight*homeStride*(1-Ease.Limit(p.slapL+p.slapR));
        double nap=Ease.Limit(p.snooze);
        double fore=(p.fl.y+p.fr.y)*.5,hind=(p.bl.y+p.br.y)*.5;
        double push=Ease.Bound((fore-hind)/12,-1,1)*travel;
        double side=Ease.Bound((p.fl.y-p.fr.y)/12,-1,1)*travel;
        double voice=Ease.Limit(p.call)*homeWake;
        switch(home){
            case CardHome.Jerboa:
                // The long hind legs are the only support during a bound.
                // Gather both wrists throughout the arc, let the ear tips
                // trail at lift-off and carry the pennant through the apex.
                double arc=Ease.Ramp(hind,.06,16.1)*travel;
                p.chest.y+=6.63*weight+2.11*arc;
                p.chest.z-=2.71*weight;
                p.head.y+=4.13*weight+2.46*arc;
                p.head.z-=3.28*weight;
                p.hips.y+=2.6*weight+1.88*arc;
                p.earL+=.32*arc+.15*push+.52*nap-.17*voice;
                p.earR+=.43*arc+.13*push+.46*nap+.14*voice;
                p.spreadL+=.32*nap;p.spreadR+=.39*nap;
                homeLift=arc-.31*push;
                if(travel>0)for(int i=2;i<=3;i++){
                    V f=p.Foot(i);
                    // The toe clears the support plane first, then the leg
                    // recovers forward while the heel stays under the hips.
                    f.y+=travel*(1-Math.Exp(-.85*Math.Max(0,f.y)))*1.35;
                    f.z-=Ease.Ramp(f.y,1,14)*travel*2.31;
                    p.Put(i,f);
                }
                break;
            case CardHome.Camel:case CardHome.Donkey:case CardHome.Pony:
                HomeHooves(weight,travel,nap);
                break;
            case CardHome.Bear:
                p.chest.y+=5.73*weight;p.hips.y+=6.27*weight;
                p.head.y+=3.52*weight-.87*push;
                p.chest.x+=2.67*side;p.hips.x-=1.38*side;
                p.chestTilt+=.125*side;p.hipTilt-=.063*side;
                p.look.z-=.077*side;
                p.earL+=.29*nap+.27*voice;p.earR+=.36*nap;
                break;
            case CardHome.Anteater:
                p.chest.y+=3.82*weight;p.hips.y+=4.64*weight;
                p.head.y+=2.11*weight+1.68*push+3.36*nap;
                p.look.y+=.063*push-.24*nap-.19*voice;
                p.look.x+=.14*side;
                homeLift=.72*travel+.22*push+.37*voice;
                break;
            case CardHome.Glider:
                p.chest.y+=1.83*weight;p.hips.y+=1.87*weight;
                p.look.y-=.14*homeHop;
                p.earL+=.21*homeHop+.36*nap;p.earR+=.29*homeHop+.26*nap;
                break;
            case CardHome.Lemur:
                // A standing ring-tail is almost vertical. In flight the
                // heavy tip streams out behind the hips for balance.
                homeLift=.23*travel+.12*push+homeFlight*Ease.Ramp(p.offset.y,.2,25);
                p.chest.y+=1.58*weight;p.hips.y+=2.03*weight;
                p.earL+=.27*nap;p.earR+=.33*nap;
                break;
            case CardHome.Porcupine:
                p.chest.y+=3.22*weight;p.hips.y+=3.97*weight;
                p.head.y+=2.11*weight;p.look.z-=.053*side;
                homeLift=.86*travel+.29*push;
                break;
            case CardHome.Wombat:
                p.chest.y+=3.62*weight;p.hips.y+=5.02*weight;
                p.head.y+=1.77*weight-.61*push;
                p.chest.x+=1.36*side;p.hips.x-=1.82*side;
                p.look.z-=.097*side;p.hipTilt-=.083*side;
                p.earL+=.34*nap;p.earR+=.29*nap;
                break;
            case CardHome.Badger:case CardHome.Mole:
                p.chest.y+=3.19*weight;p.hips.y+=3.72*weight;
                p.head.y+=1.09*weight+2.72*nap;
                p.look.y-=.18*nap;
                p.head.x+=1.59*side;p.look.x-=.081*side;
                break;
        }
    }
}
#endif
