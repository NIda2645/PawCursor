using System;

internal static partial class AnimalMotion
{
    internal static bool UsesOwnStrike(Creature a){
        return a.Muzzle==MuzzleType.Smooth||a.Gait==GaitType.Waddle||a.Ham!=null||a.Group=="mustelid";
    }
    internal static bool Flying(Creature a,Posture p){
        return Bug(a)&&p.cradle.z>.21||a.Group=="birds"&&p.ground<.5;
    }
    internal static double Reach(Creature a){
        if(a.Group=="mustelid")return 39;
        if(a.Gait==GaitType.Slither)return 41;
        if(a.Gait==GaitType.Waddle)return 27;
        if(a.Ham!=null)return 32;
        if(Bug(a))return 23;
        return 36;
    }
    internal static double WakeLift(Creature a){
        if(a.Gait==GaitType.Slither)return 0;
        if(a.Gait==GaitType.Creep||a.Gait==GaitType.Pear)return .16;
        if(a.Gait==GaitType.Waddle||a.Ham!=null)return .36;
        return 1;
    }
    // Only the onset and facial signal are universal. No kitten rig is
    // cross-faded into a different skeleton during long press or a reply.
    internal static void Reply(Creature a,ref Posture p,double time,double volume){
        Posture prev=p;
        Moves.Call(ref p,time,volume);
        if(a==null)return;
        double call=p.call;
        double scale=Bug(a)?.11:a.Gait==GaitType.Pear?.34:a.Ham!=null?.39:.61;
        p.hips=V.Mix(prev.hips,p.hips,scale);
        p.chest=V.Mix(prev.chest,p.chest,scale);
        p.head=V.Mix(prev.head,p.head,scale);
        p.look=V.Mix(prev.look,p.look,scale);
        if(Bug(a)){
            p.mouth=0;p.happy=prev.happy;
            p.cradle.z=Math.Max(p.cradle.z,.72*call);
        }else if(a.Gait==GaitType.Slither){
            p.mouth=call*(.475+.21*S(6.8*time));
            p.look.x+=.092*call*S(time*1.42);
        }else if(a.Gait==GaitType.Creep){
            p.mouth*=.3;p.head.y+=.69*S(time*4.86)*call;
        }else if(a.Gait==GaitType.Pear){
            p.mouth*=.41;p.happy*=.41;
            p.look.y+=.069*S(time*2.3)*call;
        }else if(a.Gait==GaitType.Leap){
            p.mouth*=.51+.37*S(time*2.25);
            p.earL=(.8+.52*S(time*2.26))*call;
        }else if(a.Gait==GaitType.Bound||a.Ham!=null){
            p.mouth*=a.Ham!=null?.43:.11;
            p.head.z+=.81*S(time*5.4)*call;
        }
    }
    internal static void Play(Creature a,ref Posture p,double t,double weight){
        if(a==null){Moves.Carry(ref p,t,weight);return;}
        if(Grove.Swimmer(a.Guest)){MarineToy(a,ref p,t,weight);return;}
        if(Grove.Micro(a.Guest)){MicroToy(a,ref p,t,weight);return;}
        if(a.Group=="mustelid"){MustelidToy(a,ref p,t,weight);return;}
        Posture q=p;
        double beat=S(t*(a.Ham==null?1.91:3.3));
        q.look=new V(.086*beat,.24,.076*beat);
        q.spark=.72;q.smile=.55;q.stretch=1;
        if(a.Gait==GaitType.Slither){
            q.chest=new V(2.66*beat,18,7);
            q.head=new V(2.27*beat,24.8-2.3*beat,20.06);
            q.mouth=.66+.2*beat;
        }else if(a.Gait==GaitType.Waddle){
            q.chest=new V(0,24,12);q.head=new V(2.5*beat,40-5*beat,25);
            q.look.y=.44+.17*beat;
            q.fl=new V(27,20+3*beat,8);q.fr=new V(-27,20-3*beat,8);
        }else if(Bug(a)){
            q.cradle.z=.85;
            q.hips.y+=5;q.chest.y+=6;
            q.head+=new V(2*beat,4,4);
            q.fl=new V(5,10+2*beat,29);q.fr=new V(-5,10-2*beat,29);
        }else if(a.Gait==GaitType.Pear){
            q.hips=new V(0,28,0);q.chest=new V(0,45,8);q.head=new V(0,63,15);
            q.fl=new V(11,14+2.3*beat,34);q.fr=new V(-11,14-2.3*beat,34);
        }else{
            bool low=a.Gait==GaitType.Creep||a.Gait==GaitType.Leap;
            double height=low?26:42;
            q.head=new V(1.22*beat,height+1.03*beat,21);
            q.chest=new V(0,low?16:22,11);
            q.fl=new V(9.7,7+3*beat,35);q.fr=new V(-9.7,7-3*beat,35);
            q.tailSide+=.23*beat;
        }
        p=Posture.Mix(p,q,weight);
    }
    internal static void ProtectContacts(Creature a,ref Posture p,string state){
        // Blink only where eyelids are articulated. These animals convey
        // attention through head tilt, pupils, tongues or antennae.
        if(a.Gait==GaitType.Slither||a.Layout==SurfaceLayout.Lagoon||Bug(a)){
            p.open=1;
            p.happy=0;
        }
        if(Bug(a)){
            p.mouth=0;
            if(state=="sleep")p.cradle.z=0;
        }
    }
    static void FrontBeat(Creature a,ref Posture p,Posture before,int paw,double up,double hit,double sign){
        bool bird=a.Gait==GaitType.Waddle,small=a.Group=="chick";
        p.hips=before.hips+new V(-sign*1.1*up,1.3*up-2.6*hit,0);
        p.chest=before.chest+new V(-sign*2.15*up,2.1*up-7*hit,6.4*hit);
        p.head=before.head+new V(sign*(4.3*hit-1.91*up),2.52*up-(bird?8:8.3)*hit,5.5*hit);
        p.look.y+=.11*hit;
        for(int i=0;i<2;i++){
            double n=i==0?1:-1;
            if(paw!=3&&i!=paw-1)continue;
            V lift=bird?new V((small?29:35)*n,36,11):new V(18*n,31,30);
            V end=bird?new V(17*n,5.5,24):new V(7.4*n,0,31);
            V tip=V.Mix(before.Foot(i),lift,up);
            p.Put(i,V.Mix(tip,end,hit));
        }
    }
    static Posture CleanAction(Posture input,string state,double age){
        // Keep time, eyes and icons. Pivot, curl, forelimbs and roll belong
        // to the cat choreography and are not valid for these body plans.
        Posture p=Posture.Stand();
        p.open=input.open;p.happy=input.happy;p.spinner=input.spinner;
        p.spark=input.spark;p.snooze=input.snooze;
        p.gazeX=input.gazeX;p.gazeY=input.gazeY;
        p.look=input.look*.42;
        p.smile=input.smile;p.blush=input.blush;
        if(state=="spinFall"){
            p.dizzy=Ease.Window(age,.21,.64,2.77,3.42);
            p.stars=Ease.Window(age,.84,1.31,2.47,3.29);
            p.phase=age*1.42;p.open=1;p.happy=0;
            p.look=new V(.34*S(age*1.37),.05,.185*C(age*1.43))*p.dizzy;
        }
        if(state=="roll"||state=="purr360"){
            p.open=1;p.happy=state=="roll"?.05:.31;
            p.look=new V();p.smile=.74;
        }
        return p;
    }
}
