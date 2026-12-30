#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // A render rig keeps only the last sample of this swimmer's heading and
    // stroke. The saved animal id still drives the existing input gestures.
    int tideOwner;
    V tideHead,tideGaze;
    double tideClock,tidePhase,tideDrive,tideTurn,tideBearing,tideBuoy,tideHeading;
    bool TideShallows {
        get{return tide==CardTide.Fiddler||tide==CardTide.Walrus||tide==CardTide.Mudskipper||
            tide==CardTide.Croc||tide==CardTide.Lobster;}
    }
    void TideCurrent(){
        double dt=beat-tideClock;
        double input=Ease.Limit(p.cradle.z);
        double speed=input*(CardState=="run"||CardState=="pounce"?1:.54);
        double heading=p.yaw;
        bool travel=CardState=="walk"||CardState=="run"||CardState=="pounce";
        double preference=tide==CardTide.Humpback||tide==CardTide.Manatee||tide==CardTide.Walrus?.72:
            tide==CardTide.Mudskipper||tide==CardTide.Clownfish||tide==CardTide.Puffer?1.18:1;
        bool fresh=CardReduced||tideOwner!=tide||dt<0||dt>.25||
            (dt==0&&Math.Abs(Ease.Delta(heading-tideHeading))>.00001);
        if(fresh){
            tidePhase=Ease.Delta((CardReduced?.67:beat)*1.86*preference+tide*.67);
            tideDrive=speed;tideTurn=0;tideBearing=heading;
        }else{
            tideDrive=Ease.Mix(tideDrive,speed,Ease.Follow(speed>tideDrive?6.4:4.14,dt));
            double rotation=Ease.Delta(heading-tideBearing);
            double lag=travel||tideDrive>.14?Ease.Follow(12.82,dt):1;
            tideBearing+=rotation*lag;
            double bank=Ease.Bound(rotation*2.84,-1,1)*(travel?1:tideDrive);
            tideTurn=Ease.Mix(tideTurn,bank,Ease.Follow(6.87,dt));
            double rate=(1.86+5.31*tideDrive)*preference*(.44+.56*tideWake);
            tidePhase+=dt*rate;
        }
        tideOwner=tide;tideClock=beat;tideHeading=heading;
        tideSwim=tideDrive;tideWave=tidePhase;
        double time=CardReduced?.67:beat;
        double clock=1.97*time+tide*.49;
        double awake=.38+.62*tideWake;
        double drift=(CardReduced?.24:1)*awake;
        double sway=Math.Sin(tideWave);
        double surge=Math.Cos(tideWave);
        tideBuoy=drift*(2.14*Math.Sin(clock)+.87*Math.Sin(clock*.71)+1.82*surge*tideSwim);
        p.yaw=tideBearing;p.ground=0;
        p.pitch+=drift*(.046*Math.Cos(clock)+.063*tideSwim*surge);
        p.roll+=drift*(.056*sway-.184*tideTurn);
        p.offset.y+=(tide==CardTide.Manatee?9.94:5.82)+2.91*tideSwim+tideBuoy;
        // Neither a terrestrial step contact nor a slithering spine drives
        // the swimmer's head. Keep intentional taps and expressions intact.
        double gait=travel?1:0;
        p.head.x=Ease.Mix(p.head.x,4.31*sway+3.24*tideTurn,gait);
        p.head.y=Ease.Mix(p.head.y,28.18+1.87*surge,gait);
        p.head.z=Ease.Mix(p.head.z,23.4+3.42*tideSwim,gait);
        p.look.x=Ease.Mix(p.look.x,.094*surge,gait)+.13*tideTurn;
        p.look.y=Ease.Mix(p.look.y,-.063+.051*sway,gait);
        p.look.z=Ease.Mix(p.look.z,.063*sway,gait);
        // A short response time spans the switch from a standing source
        // rig to a reptile gait. This keeps the initial glide continuous.
        bool follow=travel||CardState=="idle"||CardState=="sit";
        double response=fresh||!follow?1:Ease.Follow(10.67,dt);
        p.head=tideHead=V.Mix(tideHead,p.head,response);
        p.look=tideGaze=V.Mix(tideGaze,p.look,response);
        if(travel)squish=wide=1;
        if(TideShallows)TideShallowsPose();
    }
    void TideShallowsPose(){
        bool walrus=tide==CardTide.Walrus,croc=tide==CardTide.Croc;
        bool crab=tide==CardTide.Fiddler,lobster=tide==CardTide.Lobster;
        double wave=Math.Sin(tideWave),glide=tideSwim;
        double depth=walrus?31.72:crab?27.26:lobster?29.71:26.4;
        double bounce=Ease.Bound((p.head.y-23)*.23,-3.16,3.41);
        double flex=tideWake*(.42+.58*glide);
        double trail=Math.Sin(tideWave-1.91)*flex;
        double turn=tideTurn;
        double lean=p.head.x*.49;
        double faceY=walrus?9.53:croc?4.87:lobster?2.66:5.54;
        double reach=walrus?18.72:croc?22.27:lobster?15.86:22.61;
        p.hips=new V((croc?5.34:3.17)*trail-5.31*turn,depth-1.12,-12.64);
        p.chest=new V(lean*.47,depth+1.07,7.41);
        p.head=new V(lean,depth+faceY+bounce-2.13*(1-tideWake),reach+2.83*glide);
        p.look.y-=.069;
        if(crab){
            tideCrown=new V(24.7,14.1,17.83);
            p.head=new V(lean*.69,depth+bounce,3.32);
            p.chest=p.head+new V(0,-2.08,-4.63);
            p.hips=p.chest+new V(0,-1.4,-6.89);
            p.look*=.52;
            p.roll+=.084*wave*flex;
        }else if(walrus){
            tideCrown=new V(19.52,16.23,15.84);
            p.head.y+=2.46*(1-glide)+1.91*Math.Sin(tideWave-.22);
            p.look.z+=.074*Math.Cos(beat*1.94)*tideWake;
        }else if(croc){
            tideCrown=new V(17.61,11.21,15.91);
            p.head.x+=1.44*wave*flex;
            p.mouth=Ease.Limit(p.mouth+.44*tideWake*Ease.Pulse(Ease.Fraction(beat/3.74),.47,.16));
        }else if(lobster){
            tideCrown=new V(14.37,11.21,15.79);
            p.head.z+=1.83*wave*flex;p.look*=.69;
        }else{
            tideCrown=new V(16.34,12.45,15.18);
            p.head.y+=1.67*wave*flex;
        }
        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;
            if(i>=2){p.Put(i,p.hips);continue;}
            double hit=Ease.Limit(i==0?p.slapL:p.slapR);
            V tip=p.chest+new V(s*21.57,-4.86,7.84);
            p.Put(i,V.Mix(tip,p.Foot(i),hit));
        }
    }
    void TideNoFootShadows(){
        // The direct and preview renderers have separate caches of contacts.
        // No member of either cache is a weight-bearing foot while swimming.
        for(int i=0;i<4;i++){
            V q=i<2?chest:hips;
            pawCenters[i]=paws[i]=TideLift(q,26.2);
        }
    }
}
#endif
