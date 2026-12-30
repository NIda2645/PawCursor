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
            double aim=Ease.Limit(high+touch);
            if(i==0)p.wristL=aim;else p.wristR=aim;
        }
    }

    // Swimmers do not have a stance phase. The live player integrates a
    // separate stroke clock across turns, rests and taps. A stroke never
    // reverses or restarts just because the pointer moved a different way.
    internal static double SwimRate(GroveKind kind,double drive)
    {
        if(kind==GroveKind.Jellyfish)return .40+.53*drive;
        if(kind==GroveKind.Octopus)return .32+.57*drive;
        if(kind==GroveKind.Shark)return .48+.96*drive;
        if(kind==GroveKind.Axolotl)return .39+1.11*drive;
        if(kind==GroveKind.Turtle)return .28+.56*drive;
        return .39+.73*drive;
    }
    static bool MarineTravel(Creature a,ref Posture p,double t,double run,double length)
    {
        // Stand-alone painters may request an explicit point in the stroke.
        MarineFrame(a,ref p,t,.58+.42*run,0,"swim",0,0);
        return true;
    }
    static bool MarineAct(Creature a,ref Posture p,string state,double age,double jump)
    {
        MarineFrame(a,ref p,age*SwimRate(a.Guest,0),0,0,state,age,jump);
        return true;
    }
    internal static void MarineFrame(Creature a,ref Posture p,double phase,double drive,double turn,
        string state,double age,double jump)
    {
        bool seal=a.Guest==GroveKind.Seal,shark=a.Guest==GroveKind.Shark,bell=a.Guest==GroveKind.Jellyfish;
        double nap=state=="sleep"?1:state=="lieDown"||state=="wake"?Ease.Ramp(p.head.y,48,22):0;
        double dash=state=="pounce"?Ease.Window(jump,.08,.32,.58,.96):0;
        double shake=state=="wash"||state=="earScratch"?Ease.Window(age,.1,.39,1.97,2.38):0;
        double dance=state=="purr360"||state=="roll"?Ease.Window(age,.05,.37,1.41,1.98):0;
        double start=state=="startle"?Ease.Pulse(age,.217,.206):0;
        double flow=S(age*.97)*dance;
        p=CleanAction(p,state,age);
        if(state=="walk"||state=="run"||state=="swim")p.look=new V();
        double push=Ease.Limit(drive+.64*dash);
        double swing=S(phase),lead=C(phase);
        double bob=(1-nap)*(5*start+(bell?9:4.7)*dash+3.65*flow);
        double swish=.9*flow+.63*shake*S(age*1.66);
        p.ground=0;
        p.open*=1-nap;
        p.look.z+=.24*flow+.13*shake*C(age*1.4)-.10*turn;
        p.look.x+=.12*swish;p.look.y-=.12*dash;
        p.cradle=new V(swing,lead,push);
        if(a.Guest==GroveKind.Axolotl||a.Guest==GroveKind.Turtle){
            bool turtle=a.Guest==GroveKind.Turtle;
            double y=(turtle?26.2:24.4)+bob-5.8*nap+(2.41-1.68*nap)*lead;
            double wave=(turtle?.64:1.19+2.79*push)*swing;
            p.hips=new V(-wave-2.6*turn,y,-11.68);
            p.chest=new V(wave*.53,y+1.4,10.7);
            p.head=new V(.96*wave+1.75*swish,y+(turtle?9.4:6.45)+1.18*lead,25.1);
            p.look+=new V(-.13*push*lead,-.049-.051*lead,.067*swing);
            p.cradle=new V((.38+.76*push)*swing,(.38+.76*push)*lead,push);
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                bool fore=i<2;
                double beat=phase+(s>0?.5:0)+(fore?0:.54);
                double pull=C(beat),sweep=S(beat);
                if(turtle){
                    double arc=fore?8.74:6.1;
                    p.Put(i,new V(s*(21.86+(2+3.3*push)*pull),y-4.1+2.69*pull,(fore?11.5:-16)+arc*(.32+.68*push)*sweep));
                }else{
                    // Fold legs into the flow and propel the axolotl with a
                    // wave through the trunk and tail. The feet never plant.
                    double tuck=5.87*push;
                    p.Put(i,new V(s*(18.74-tuck+1.43*pull)+wave*(fore?.59:-1),y-5.74+1.47*sweep,(fore?9:-18)-1.39*tuck+1.81*pull));
                }
            }
        }else if(shark){
            double wave=(.30+.7*push)*swing;
            double high=31.8+bob+(1-.68*nap)*2.1*C(phase-.09)-6.8*nap;
            p.hips=new V(-4.77*wave-2.25*swish-2.1*turn,high,-15);
            p.chest=new V(wave,high+1.5,1.4);
            p.head=new V(2.32*wave+2*swish,high+3.5,17.6);
            p.look+=new V(.128*lead*push,.065,.068*wave);
            p.cradle.x=wave+swish+.41*turn;
            p.cradle.y=lead*(.44+.56*push);
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                p.Put(i,i<2?new V(29.5*s,high-6+2.65*lead+1.95*swish*s,-3.4-1.68*push):new V(s*5,high,-39));
            }
        }else if(seal){
            // The hind flippers sweep together. The front flippers steer,
            // sculling out and back rather than alternating on solid ground.
            double high=26+bob+(1-.72*nap)*2.55*swing-5*nap;
            p.hips=new V(-3.7*push*lead-2*turn,high-1.5,-9.8);
            p.chest=new V(.63*lead,high+4.2+1.28*lead,6.3);
            p.head=new V(3*flow,high+13.7-6.9*push-5.4*nap+1.58*lead,17+2*push+4*nap);
            p.look.y+=.14*nap-.03*push;
            for(int i=0;i<2;i++){
                int s=i==0?1:-1;
                double lift=shake*Ease.Limit(.56+.58*s*S(age*1.2));
                double sweep=S(phase-.16+.025*s),oar=C(phase-.16+.025*s);
                p.Put(i,new V(s*(23.4+3*lift+(2.2+3.7*push)*oar),high-6.7+12*lift+3.24*sweep+1.2*s*turn,7+6*lift-7*push+(3+7.72*push)*sweep));
                p.Put(i+2,new V(7.7*s-7.5*push*lead-3*turn,high-4-3.1*lead+3*swish,-34.3+2.3*swing));
            }
        }else{
            // The bell contracts before the body rises; the longer refill
            // lets it drift. The arms trail the lower hub, not toe targets.
            double squeeze=Ease.Limit(.5+.5*C(phase-.16));
            double pulse=(.20+.80*squeeze)*squeeze;
            double drift=-(.84*lead+.16*C(2*phase-.11));
            double high=(bell?55.3:43.6)+bob+(bell?4.1:2.29)*(1-.70*nap)*drift-(bell?10.8:7.5)*nap;
            double carry=(bell?8.4:7.7)*push;
            p.head=new V(2.47*flow+1.42*turn+1.03*swing,high,3.45+carry+2.18*drift*push);
            p.chest=p.head+new V(-.53*swing,-(bell?17.6:15.8),-.78-.39*carry);
            p.hips=new V(-2.33*swish-.92*lead-10.8*turn,high-(bell?35.1:27.5)+6*nap,-2.1-1.92*carry+1.6*lead);
            p.cradle.y=pulse;
            p.look+=new V(.033*swing,.045+(bell?.25:.135)*push-.064*swing,.053*lead);
            // Anchors exist for taps, accessibility and toy interaction
            // only. Free-swimming tentacles have no shoulder/foot cycle.
            for(int i=0;i<4;i++){
                int s=i%2==0?1:-1;
                p.Put(i,p.hips+new V(s*(bell?8.8:11.8),1.6+1.37*lead,i<2?8:-6));
            }
        }
        if(state=="knead")Grove.Pose(a.Guest,ref p,Ease.Limit(age/2.65),0);
    }

    internal static void MarineToy(Creature a,ref Posture p,double t,double weight)
    {
        double wave=S(.71*t),rock=S(.38*t);
        p.look+=new V(.08*wave,.12+.063*rock,.084*wave)*weight;
        p.head+=new V(1.75*rock,2.22*wave,2.68)*weight;
        p.spark+=.45*weight;p.smile+=.51*weight;p.stretch=weight;
        if(a.Guest==GroveKind.Axolotl||a.Guest==GroveKind.Turtle){
            // Follow the chin through the stroke. Sweep wide on approach
            // and cup the bubble with the toes, clear of the cheeks.
            bool shell=a.Guest==GroveKind.Turtle;
            p.head.z-=1.35*weight;
            double arc=4*weight*(1-weight);
            for(int i=0;i<2;i++){
                int side=1-2*i;
                V grip=p.head+new V(side*(shell?10.4:9.6),-19.6+.58*rock,shell?5.78:5.34);
                p.Put(i,V.Mix(p.Foot(i),grip,weight)+new V(side*3.5,-3.8,0)*arc);
            }
        }
        // Fins and tentacles use the final head position after banking.
        // The shark nudges the bubble and keeps its normal swimming stroke.
    }
}

internal sealed partial class Kitten
{
    double waterCycle,waterEffort,waterNod,waterBank;
    V waterFlow;
    bool InWater {get{return species!=null&&Grove.Swimmer(species.Guest);}}
    void SwimPose(ref Posture p,double dt,double jump,bool reduced)
    {
        if(waterCycle==0&&waterEffort==0)waterNod=waterBank=0;
        bool demo=manual=="walk"||manual=="run";
        bool swimming=action=="walk"||action=="run";
        double speed=demo?(manual=="walk"?88:195):path.speed;
        double goal=swimming?.24+.76*Ease.Ramp(speed,10,198):Ease.Ramp(speed,7,165);
        if(action=="sleep"||action=="lieDown")goal=0;
        if(reduced)goal*=.31;
        double response=1-Math.Exp(-dt*(goal>waterEffort?6.8:3.22));
        waterEffort=Ease.Mix(waterEffort,goal,response);
        waterCycle=Ease.Fraction(waterCycle+dt*AnimalMotion.SwimRate(species.Guest,waterEffort)*(reduced?.48:1));
        V forward=Pursuit.Forward(path.yaw);
        V flow=demo?forward:path.travel.Unit(forward);
        waterFlow=V.Mix(waterFlow,flow*goal,1-Math.Exp(-dt*5.2));
        double turn=Ease.Bound(waterFlow.Dot(Pursuit.Right(path.yaw)),-1,1);
        AnimalMotion.MarineFrame(species,ref p,waterCycle,waterEffort,turn,action,age,jump);
        if(species.Guest==GroveKind.Jellyfish||species.Guest==GroveKind.Octopus){
            // Follow sustained descent, not each new pointer angle. In this
            // camera a straight dive can hide the arms behind the mantle.
            // Bank through that angle, then let the arms trail above it.
            bool bell=species.Guest==GroveKind.Jellyfish;
            double down=Ease.Ramp(waterFlow.z,.07,.74)*Ease.Ramp(waterEffort,.17,.73);
            double dive=Ease.Ramp(waterFlow.z,.68,.97);
            double nod=down*(bell?.73+.53*dive:.61+.58*dive);
            double bank=Ease.Ramp(forward.z,.68,.97)*Ease.Window(nod,.09,.47,.82,1.26);
            bank=bank*(.78+.08*p.cradle.x)+dive*down*(.21+.14*p.cradle.x);
            bool right=Math.Abs(waterFlow.x)>.12 ? waterFlow.x>0 : waterBank<0;
            if(right)bank=-bank;
            waterNod=Ease.Mix(waterNod,nod,Ease.Follow(18,dt));
            waterBank=Ease.Mix(waterBank,bank,Ease.Follow(14,dt));
            p.pivot=(bell?46:38)*Ease.Ramp(waterNod,0,.09);
            p.pitch+=waterNod;p.roll+=waterBank;
            p.look.y-=waterNod*(.48+.35*dive);p.look.z-=waterBank*.78;
        }
    }
}
