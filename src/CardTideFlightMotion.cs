#if PAW_CARD_LAB
using System;

// A travelling animal owns its wing clock. The locked ground stride is
// still available for takeoff and landing, but a turn, a reversal or a
// pause in pointer deltas never brakes the wings partway through a beat.
internal sealed partial class Kitten
{
    int airOwner=-1,riderTide,airLast;
    bool flying,airQuiet;
    double airFast,airSlow,airTime,airBlend,airPhase,airDrive,airYaw,airBank;

    bool CardFlier {
        get{return species!=null&&(!ShoreBorrowed||FlightMotion.Winged(riderTide))
            &&FlightMotion.Winged(species);}
    }
    bool LandingGait(ref Posture moving,double strideAt,double length){
        if(!CardFlier)return false;
        if(species.Gait==GaitType.Butterfly||FlightMotion.Hovers(riderTide)){
            moving=Posture.Stand();
            AnimalMotion.Expression(species,ref moving,"idle",0);
        }else{
            AnimalMotion.Travel(species,ref moving,strideAt,0,Math.Min(length,species.Step*1.29));
        }
        return true;
    }

    void FlightPose(ref Posture p,FrameInput f,double dt){
        bool eligible=CardFlier;
        if(f.reset||airOwner!=f.animal||airLast!=riderTide||!eligible){
            if(airOwner>=0||eligible){
                airOwner=eligible?f.animal:-1;airLast=riderTide;
                airTime=airPhase=airDrive=airFast=airSlow=airBlend=airBank=0;
                airYaw=path.yaw;flying=airQuiet=false;
            }
            return;
        }
        bool walk=action=="walk"||action=="run";
        bool free=(walk||action=="idle"||action=="sit")&&hold<=0&&!(paw!=0&&swatTime>0)
            &&calling<0&&nextDemo==""&&CardSeconds<0;
        double speed=!walk?0:manual=="run"?239:manual=="walk"?83:Math.Min(path.speed,path.curb);
        // Turning to face the viewer nudges the perch even with a still
        // pointer. Suppress that pivot and its short settling tail.
        if(!flying&&!f.classic&&manual==""&&path.screenSpeed<3&&
            (path.pivoting||speed<56&&(standing||f.tether)))speed=0;
        double launch=FlightMotion.Launch(species,riderTide);
        double bank=Ease.Bound(Ease.Delta(path.yaw-airYaw)/dt*.19,-1,1);
        airBank=Ease.Mix(airBank,bank,Ease.Follow(9,dt));
        airYaw=path.yaw;
        if(!free){
            flying=false;airFast=airSlow=0;
        }else if(!flying){
            airFast=speed>=launch?airFast+dt:0;
            if(airFast>=(launch<50?.035:.069)){flying=true;airSlow=0;}
        }else{
            airSlow=speed<launch*.60?airSlow+dt:0;
            if(airSlow>.13){flying=false;airFast=0;}
        }
        airBlend=Ease.Limit(airBlend+dt*(flying?4.07:free?-3.65:-9.2));
        // Original insects and card birds already have movement-only audio.
        // Switch only the banks where a step includes impacts.
        airQuiet=(flying||airBlend>0||airFast>0)&&
            (riderTide==0&&species.Group=="birds"||riderTide==CardTide.Beetle);
        if(airBlend<=0){airTime=airDrive=0;return;}
        airTime+=dt;
        airDrive=Ease.Mix(airDrive,Ease.Ramp(speed,22,352),Ease.Follow(6.8,dt));
        double rate=FlightMotion.Rate(species,riderTide);
        airPhase=Ease.Fraction(airPhase+dt*rate*(.84+.16*airDrive)*(f.reduced?.71:1));
        var target=AnimalMotion.WingPose(species,riderTide,airPhase,airDrive,airBank,airTime,f.reduced);
        // Preserve expression and gaze without inheriting the running head bob.
        target.open=p.open;target.gazeX=p.gazeX;target.gazeY=p.gazeY;target.pupil=p.pupil;
        target.happy=p.happy;target.smile=p.smile;target.mouth=p.mouth;
        target.look.x+=.12*p.look.x;
        p=Posture.Mix(p,target,Ease.Smooth(airBlend));
    }
}

internal static class FlightMotion
{
    internal static bool Hovers(int v){
        return v==CardTide.Hummer||v==CardTide.Dragonfly||v==CardTide.Luna;
    }
    internal static bool Winged(int v){
        return v>=CardTide.Eagle&&v<=CardTide.Puffin||v>=CardTide.Hummer&&v<=CardTide.Dragonfly||
            v==CardTide.Pterosaur||v==CardTide.Beetle||v==CardTide.Luna;
    }
    internal static bool Winged(Creature a){
        return a.Group=="birds"||a.Gait==GaitType.Butterfly||a.Gait==GaitType.Bee||a.Gait==GaitType.Ladybird;
    }
    internal static double Launch(Creature a,int v){
        if(Hovers(v)||a.Gait==GaitType.Butterfly)return 14;
        if(a.Gait==GaitType.Bee||a.Guest==GroveKind.Firefly||a.Guest==GroveKind.Bat||v==CardTide.Swallow)return 58;
        if(a.Gait==GaitType.Ladybird||a.Kind=="duck")return 177;
        return a.Kind=="sparrow"?136:158;
    }
    internal static double Rate(Creature a,int v){
        switch(v){
            case CardTide.Eagle:return 1.61;
            case CardTide.Pterosaur:return 1.44;
            case CardTide.Pelican:return 1.86;
            case CardTide.Crane:case CardTide.Flamingo:return 1.98;
            case CardTide.Swallow:return 3.57;
            case CardTide.Kingfisher:return 4.29;
            case CardTide.Dove:return 3.41;
            case CardTide.Hummer:return 3.16;
            case CardTide.Puffin:return 3.93;
        }
        if(a.Guest==GroveKind.Owl)return 2.38;
        if(a.Guest==GroveKind.Peacock)return 2.27;
        if(a.Group!="birds")return a.Gait==GaitType.Butterfly?1.53:1.27;
        return a.Kind=="duck"?3.39:a.Kind=="sparrow"?4.18:a.Kind=="crow"?2.45:3.49;
    }
}

internal static partial class AnimalMotion
{
    internal static Posture WingPose(Creature a,int v,double phase,double drive,double bank,double time,bool reduce){
        double size=reduce?.49:1;
        double turn=bank*size;
        double swing=S(phase),lift=C(phase);
        var w=Posture.Stand();w.ground=0;
        if(Bug(a)){
            // The three pairs of feet trail the thorax. The middle pair is
            // mirrored in InsectBody, so there is no walking tripod in air.
            bool flutter=a.Gait==GaitType.Butterfly;
            double arc=Math.Sin(time*(flutter?4.16:3.45))*size;
            double height=(flutter?29.1:26.78)+1.52*drive;
            w.offset=new V((flutter?3.54:1.41)*arc,4.4+(flutter?2.52:1.24)*arc,0);
            w.pivot=height;
            w.pitch=.044+.065*drive+.026*swing*size;
            w.roll=-.19*turn+(flutter?.119:.06)*arc;
            w.cradle=new V(swing,lift,1);
            w.hips=new V(-1.8*turn,height-.92*swing*size,-10.5);
            w.chest=new V(0,height+3.6,2.8);
            w.head=new V(1.72*turn,height+11.72+.62*lift*size,18.25);
            w.look=new V(.18*turn+.067*arc,.104+.037*size*swing,-.5*w.roll);
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                w.Put(i,new V((i<2?8.2:7.3)*s-(i<2?.81:2.3)*turn,
                    height-10.31+(i<2?.63:.97)*swing*size,i<2?3.8:-17.34));
            }
            return w;
        }
        bool longWing=v==CardTide.Eagle||v==CardTide.Pelican||v==CardTide.Pterosaur;
        bool wader=v==CardTide.Crane||v==CardTide.Flamingo;
        bool swift=v==CardTide.Swallow;
        bool small=a.Kind=="sparrow";
        bool glider=longWing||swift||a.Kind=="crow"||a.Guest==GroveKind.Owl;
        double coast=glider?Ease.Window(time%(swift?2.36:3.53),.58,1.0,swift?1.47:2.01,swift?1.91:2.54)*
            (longWing?.93:.76)*Ease.Ramp(drive,.22,.77):0;
        double stroke=Ease.Mix(swing*(reduce?.70:1),.14,coast);
        double surge=(longWing?1.85:2.29)*S(phase+.355)*size*(1-.88*coast);
        double rise=longWing?25.88:wader?20.72:small?21.18:18.37;
        w.offset=new V(0,rise+surge+1.25*size*Math.Sin(time*3.52),0);
        w.pivot=25;
        w.pitch=.042*stroke-.057+.026*drive;
        w.roll=-(longWing?.19:.246)*turn+.025*size*lift*(1-coast);
        w.look=new V(.18*turn,-.115+.014*stroke,-.52*w.roll);
        w.hips=new V(-2.61*turn,22.52,-12.36);
        w.chest=new V(0,29.28,7.35);
        w.head=new V(2.83*turn,42.67-.51*surge,24.38);
        w.cradle=new V(0,.31*C(phase-.14),1);
        for(int i=0;i<2;i++){
            int h=1-2*i;
            V tip=FlightTip(w,h,stroke,-1.46+(longWing?3.52:1.92)*lift*(1-coast));
            tip.x+=h*coast*1.53;
            w.Put(i,tip);
            w.Put(i+2,new V((a.Kind=="duck"?8.44:6.57)*h-4.12*turn,11.34+.54*stroke,-22.56+.62*h));
        }
        return w;
    }
}
#endif
