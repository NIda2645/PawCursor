#if PAW_CARD_LAB
using System;

// Keep the walk/run event stream intact for the desktop, effects and controls.
// Only the locomotion pose is cross-faded. A short slow turn must not trigger
// a landing in the middle of a stroke, nor should one cursor jump start a dive.
internal sealed partial class Kitten
{
    internal bool ShoreBorrowed;
    int shoreOwner=-1;
    bool afloat;
    double shoreRise,shoreWait,shoreTime,shorePhase,shoreDrive,shoreYaw,shoreBank,shoreSide;
    internal bool ShoreQuiet { get { return afloat||shoreRise>0||shoreWait>0||airQuiet; } }

    internal void CardRider(PetLook look,bool silent){
        ShoreBorrowed=look.Buddy!=0||look.Myth!=0;
        riderTide=look.Myth==0&&look.Buddy>100?look.Buddy-100:0;
        CardEquipped=silent?0:look.CardTrick;
    }

    // A spontaneous tap hits an empty point on the floor. Fins and
    // hanging arms only reach the cursor on an actual input event.
    bool WaterRest {
        get{
            if(riderTide>0)return CardTide.Swims(riderTide)&&riderTide!=CardTide.Fiddler&&
                riderTide!=CardTide.Croc&&riderTide!=CardTide.Lobster;
            if(ShoreBorrowed||species==null)return false;
            var k=species.Guest;
            return k==GroveKind.Jellyfish||k==GroveKind.Octopus||k==GroveKind.Shark;
        }
    }

    void ApplyShore(ref Posture p,FrameInput f,double dt){
        FlightPose(ref p,f,dt);
        bool eligible=!ShoreBorrowed&&ShoreMotion.Candidate(species);
        if(f.reset||shoreOwner!=f.animal||!eligible){
            if(shoreOwner>=0||eligible){
                shoreOwner=eligible?f.animal:-1;
                shoreRise=shoreWait=shoreTime=shorePhase=shoreDrive=shoreBank=0;
                shoreYaw=path.yaw;
                afloat=false;
            }
            return;
        }
        bool moving=action=="walk"||action=="run";
        bool free=(moving||action=="idle"||action=="sit")&&hold<=0&&
            !(paw!=0&&swatTime>0)&&calling<0&&nextDemo==""&&CardSeconds<0;
        // Attach counts the angular velocity of a pivot as a walking cadence.
        // Enter the water only if the animal is actually translating.
        double v=!moving?0:manual=="walk"?78:manual=="run"?236:Math.Min(path.speed,path.curb);
        double bank=Ease.Bound(Ease.Delta(path.yaw-shoreYaw)/dt*.18,-1,1);
        shoreYaw=path.yaw;
        shoreBank=Ease.Mix(shoreBank,bank,Ease.Follow(7,dt));
        if(!free){
            shoreWait=0;afloat=false;
        }else if(!afloat){
            shoreWait=v>=144?shoreWait+dt:0;
            if(shoreWait>=.085){afloat=true;shoreWait=0;}
        }else{
            shoreWait=v<89?shoreWait+dt:0;
            if(shoreWait>=(v<19?.59:.32)){afloat=false;shoreWait=0;}
        }
        shoreRise=Ease.Limit(shoreRise+dt*(afloat?2.9:free?-2.4:-8.5));
        if(shoreRise<=0){shoreTime=0;shoreDrive=0;return;}
        if(shoreTime%8.74<.40)shoreSide=Math.Sin(path.yaw)<0?1:-1;
        shoreTime+=dt;
        double drive=Ease.Ramp(v,20,335);
        shoreDrive=Ease.Mix(shoreDrive,drive,Ease.Follow(afloat?6:4,dt));
        double rate=ShoreMotion.Rate(species,shoreDrive)*(f.reduced?.73:1);
        shorePhase=Ease.Delta(shorePhase+dt*Ease.Tau*rate);
        ShoreMotion.Pose(species,ref p,Ease.Smooth(shoreRise),shorePhase,shoreDrive,
            shoreBank,shoreTime,f.reduced,shoreSide);
    }
}

sealed partial class Effects
{
    bool shoreQuiet;
    internal void CardStep(int id,PetLook look,string state,double now,int hit,bool voice,string cue,bool swimming){
        shoreQuiet=swimming;
        try{CardStep(id,look,state,now,hit,voice,cue);}
        finally{shoreQuiet=false;}
    }
}

internal static class ShoreMotion
{
    internal static bool Candidate(Creature a){
        return a!=null&&(a.Guest==GroveKind.Platypus||a.Guest==GroveKind.Otter||
            a.Guest==GroveKind.Beaver||a.Guest==GroveKind.Hermit||a.Group=="penguin");
    }
    internal static double Rate(Creature a,double drive){
        double fast=a.Guest==GroveKind.Hermit?2.08:a.Guest==GroveKind.Otter?1.02:
            a.Guest==GroveKind.Beaver?1.22:a.Group=="penguin"?1.30:1.41;
        return Ease.Mix(.42,fast,drive);
    }
    internal static void Preview(Creature a,ref Posture p,double t){
        if(Candidate(a))Pose(a,ref p,1,t*Ease.Tau*Rate(a,.88),.88,0,t,false,-1);
    }

    // Local y is measured from the waterline, z towards the nose. Replace
    // all four land targets, including those corrected by the contact solver.
    internal static void Pose(Creature a,ref Posture p,double mix,double phase,double drive,
        double bank,double t,bool reduce,double side)
    {
        var k=a.Guest;
        bool crab=k==GroveKind.Hermit,otter=k==GroveKind.Otter,beaver=k==GroveKind.Beaver;
        double s=Math.Sin(phase),c=Math.Cos(phase);
        double amp=(reduce?.49:1)*(.37+.63*drive);
        double bob=(reduce?.42:1)*Math.Sin(3.22*t+.35);
        double turn=bank*(reduce?.56:1);
        Posture w=p;
        w.offset=new V(0,11.4+2.3*bob+.86*s*amp,0);
        w.pivot=24;w.scale=1;w.ground=0;
        w.pitch=-.045+.068*c*amp;
        w.roll=-.26*turn+.061*s*amp;w.yaw=0;
        w.chestTilt=w.hipTilt=w.tuck=w.groom=w.gesture=0;
        w.wristL=w.wristR=0;
        w.curlFL=w.curlFR=w.curlBL=w.curlBR=0;
        w.cradle=new V();
        w.look=new V(.23*turn+.09*p.look.x,-.085-.042*c*amp,-.46*w.roll);
        w.hips=new V(-2.8*turn+1.7*s*amp,22,-13);
        w.chest=new V(.7*turn,24.5+1.14*s*amp,10);
        w.head=new V(3.4*turn,34.5+.72*c*amp,27);

        if(crab){
            // The shell skims the bottom. Three walking legs on either
            // side retain alternating support rather than making frog kicks.
            w.offset=new V(0,1.8+.98*bob,0);
            w.yaw=.83+.08*s*amp;w.pivot=17;
            w.roll=.049*c*amp-.075*turn;w.pitch=.026*s*amp;w.ground=.76;
            w.hips=new V(1.18*s,17+.54*c*amp,-10);
            w.chest=new V(-1.4*s,15.8,8.3);
            w.head=new V(-1.65*s,22+.88*c*amp,19);
            w.look=new V(.18*s+.32*turn,-.035+.064*c,-.4*w.roll);
            w.cradle=new V(s,c,1);
            for(int i=0;i<2;i++){
                int h=1-2*i;
                double step=8*h*c*amp;
                w.Put(i,new V(h*(23+1.5*c*amp),10.8+h*2.8*s*amp,21.8+2.9*h*c*amp));
                w.Put(i+2,new V(23*h-.71*step,4.3*amp*Math.Max(0,h*s),-6+.73*step));
            }
        }else if(a.Group=="penguin"){
            // Synchronous underwater flight. Fold the blades on recovery.
            w.hips=new V(-3.2*turn,22,-15);w.chest=new V(0,24+1.27*s*amp,5);
            w.head=new V(3.7*turn,31+1.4*c*amp,26);
            w.pitch=-.038+.092*amp*c;
            for(int i=0;i<2;i++){
                int h=1-2*i;
                w.Put(i,new V(h*(32+4.7*amp*c),18.2+17.4*s*amp+2.8*turn*h,
                    -8.7+11.5*c*amp));
                w.Put(i+2,new V(8.3*h-4*turn,13.5-2.3*c*amp,-34+1.6*s*amp));
            }
        }else if(otter){
            // The stroke travels from the shoulders down the back and tail.
            // Roll onto one shoulder for a brief chest-up glide on long runs.
            double glide=reduce?0:Ease.Window(t%8.74,.46,1.07,1.58,2.25);
            w.roll+=2.17*glide*side;
            w.offset.y+=3.2*glide;
            w.hips=new V(-3.5*turn+1.9*c*amp,22+2.5*amp*Math.Sin(phase-1.24),-18.2);
            w.chest=new V(0,23.4+2.34*amp*s,15);
            w.head=new V(2.8*turn,32+1.3*c*amp-8*glide,31);
            w.cradle=new V(s*amp*.57,c*amp*1.5,.16);
            w.look=new V(.24*turn+.06*p.look.x,-.10-.04*c+.76*glide,-.70*w.roll);
            for(int i=0;i<2;i++){
                int h=1-2*i;
                w.Put(i,new V(h*(9-3.1*glide),7.6+1.16*s*amp,9.5+2*c*amp+3.4*glide));
                w.Put(i+2,new V(h*(11.4+2.4*c*amp)-3*turn,
                    12.7-3.6*c*amp,-34.3-5.2*s*amp+2.5*h*glide));
            }
        }else{
            // Platypus: alternating fore-webs and quiet trailing feet.
            // Beaver: folded hands, broad power stroke from the hind feet.
            for(int i=0;i<2;i++){
                int h=1-2*i;
                double reach=h*c*amp,press=h*s*amp;
                if(beaver){
                    w.Put(i,new V(8.4*h,6.8+.86*press,8.8+1.32*reach));
                    w.Put(i+2,new V(h*(16.7+5.7*press),10.5-4.22*press,
                        -22+9.4*reach));
                }else{
                    w.Put(i,new V(h*(18.1+5.6*press),9.7-4.1*press,10.8+11*reach));
                    w.Put(i+2,new V(12.8*h-4*turn,13+.94*press,-27.7+1.23*reach));
                }
            }
        }
        p=Posture.Mix(p,w,mix);
        p.shoreSwim=mix;
        p.shoreStroke=phase;
        p.shoreTurn=turn;
    }
}
#endif
