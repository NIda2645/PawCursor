// Small, interruptible gestures layered over the species' live resting pose.
// All distances are model-space offsets. The planted feet and world anchor
// stay put. Choose a side once per gesture, never from the current frame.
internal static class WildEggs
{
    internal static bool Apply(int id, Creature animal, ref Posture p, double t, int variant)
    {
        if(animal==null)return false;
        int side=(variant&1)==0?1:-1;
        switch(animal.Kind){
            case "duck":Duck(ref p,t,side);break;
            case "parrot":Parrot(ref p,t,side);break;
            case "sparrow":Sparrow(ref p,t,side);break;
            case "crow":Crow(ref p,t,side);break;
            case "chick":Chick(ref p,t,side);break;
            case "penguin":Penguin(ref p,t,side);break;
            case "snake":Snake(ref p,t,side);break;
            case "gecko":Gecko(ref p,t,side);break;
            case "frog":Frog(ref p,t,side);break;
            case "bee":Bee(ref p,t,side);break;
            case "butterfly":Butterfly(ref p,t,side);break;
            case "ladybird":Ladybird(ref p,t,side);break;
            case "milkfrog":MilkFrog(ref p,t,side);break;
            default:return false;
        }
        // Suppress the generic seated blink on lidless eyes while engaged.
        if(animal.Gait==GaitType.Slither||animal.Gait==GaitType.Bee||
            animal.Gait==GaitType.Butterfly||animal.Gait==GaitType.Ladybird)
            p.open=Ease.Mix(p.open,1,Ease.Window(t,0,.1,.91,1));
        return true;
    }

    // Shift onto the supporting web before lifting the opposite foot.
    static void Duck(ref Posture p,double t,int side)
    {
        double shift=Ease.Window(t,0,.22,.77,1);
        double lift=Ease.Window(t,.16,.33,.68,.84);
        double drift=Ease.Pulse(t,.41,.15)-.64*Ease.Pulse(t,.59,.12);
        double x=-side*(7.2*shift+.84*drift);
        V weight=new V(x,-1.35*lift,0);
        p.hips+=weight;p.chest+=weight;p.fl+=weight;p.fr+=weight;
        p.head+=weight+new V(-side*lift,-1.24*lift,-1.7*lift);
        p.look.x+=side*.28*lift;p.look.z+=side*(.15*lift+.08*drift);
        p.open*=1-.84*Ease.Window(t,.32,.43,.62,.76);
        int foot=side>0?2:3;
        p.Put(foot,p.Foot(foot)+new V(1.35*side,6.7,4.9)*lift);
    }

    // Listen with a cocked head, then answer in two unequal beats.
    static void Parrot(ref Posture p,double t,int side)
    {
        double listen=Ease.Window(t,0,.19,.34,.49);
        double answer=Ease.Pulse(t,.54,.12)+.76*Ease.Pulse(t,.74,.10);
        double perk=Ease.Window(t,.27,.47,.79,1);
        p.head+=new V(4.5*side*listen,2.1*perk-2.4*answer,2.6*answer);
        p.look+=new V(side*.45*listen,.23*answer-.16*perk,-side*.55*listen);
        p.mouth=Ease.Mix(p.mouth,.84,answer);
        p.cradle.y+=.57*answer;
    }

    // Settle down into the breast feathers, fluff, then tuck the wings.
    static void Sparrow(ref Posture p,double t,int side)
    {
        double sink=Ease.Window(t,0,.24,.76,1);
        double fluff=Ease.Window(t,.2,.35,.61,.81);
        double shake=fluff*Ease.Osc(t*5.5)*side;
        p.hips.y-=2.3*sink;p.chest.y-=4.1*sink;
        p.head+=new V(1.5*shake,-6.2*sink,-1.5*sink);
        p.look.z+=.21*shake;p.open*=1-.94*fluff;
        p.cradle.z+=.21*fluff;p.cradle.y+=.6*shake;
        for(int i=0;i<2;i++){
            int s=1-2*i;
            p.Put(i,p.Foot(i)+new V(s*6*fluff+1.65*shake,4*fluff+2*s*shake,1.4*fluff));
        }
    }

    // Check both sides before pushing a cache into the ground with the bill.
    static void Crow(ref Posture p,double t,int side)
    {
        double scan=Ease.Window(t,0,.11,.18,.32)-.81*Ease.Window(t,.18,.31,.37,.5);
        double press=Ease.Window(t,.38,.59,.69,.87);
        double push=Ease.Pulse(t,.69,.11);
        double check=Ease.Pulse(t,.88,.12);
        p.look.x+=side*(.86*scan+.39*check);
        p.look.z-=side*(.18*scan+.15*check);
        p.look.y=Ease.Mix(p.look.y,.58,press);
        p.hips.y+=3.4*press;
        p.chest+=new V(0,-7.3,8.5)*press;
        p.head=V.Mix(p.head,new V(3*side*push,23.6,34.3+3*push),press);
        V neck=p.head-p.chest;
        if(press>0&&neck.Squared<20.31*20.31)p.head=p.chest+neck.Unit(V.Y)*20.31;
        p.cradle.y+=.67*press;
    }

    static void Chick(ref Posture p,double t,int side)
    {
        // Lift forward, scrape back, lift clear before replacing the foot.
        double brace=Ease.Window(t,0,.14,.44,.62);
        double rake=Ease.Pulse(t,.18,.135)-.68*Ease.Pulse(t,.374,.11);
        double lift=Ease.Pulse(t,.126,.108)+.78*Ease.Pulse(t,.45,.086);
        int foot=side>0?2:3;
        p.Put(foot,p.Foot(foot)+new V(side*1.2*lift,5.4*lift,10*rake));
        double peer=Ease.Window(t,.39,.61,.81,1);
        p.hips.x-=side*3.8*brace;
        p.chest+=new V(-side*4*brace,-4*peer,5*peer);
        p.head+=new V(side*(4.3*peer-4.5*brace),-10*peer,11*peer);
        p.look+=new V(side*.29,.62,side*.23)*peer;
        p.fl.x+=4*brace;p.fr.x-=4*brace;
    }

    static void Penguin(ref Posture p,double t,int side)
    {
        // A late flipper correction checks a wobble without sliding a foot.
        double tip=side*(Ease.Pulse(t,.29,.29)-.73*Ease.Pulse(t,.61,.24)+.24*Ease.Pulse(t,.84,.15));
        double catchUp=Ease.Window(t,.19,.38,.65,.97);
        p.hips.x+=3.5*tip;p.chest.x+=6.1*tip;p.head.x+=8*tip;
        p.look.z+=.21*tip;p.look.y+=.19*catchUp;
        for(int i=0;i<2;i++){
            int s=1-2*i;
            p.Put(i,p.Foot(i)+new V(s*13*catchUp+5*tip,19*catchUp-7*s*tip,4*catchUp));
        }
    }

    static void Snake(ref Posture p,double t,int side)
    {
        // The supporting coil stays fixed. Lower the chin onto the front
        // loop, then lead the return with the head. No eyelid animation.
        double lean=Ease.Window(t,0,.26,.72,1);
        double rest=Ease.Window(t,.12,.41,.66,.94);
        V shift=(new V(8.6*side,26.9,19.3)-p.head)*rest;
        p.chest=V.Mix(p.chest,new V(4*side,18,4.8),lean);
        p.head+=shift;p.fl+=shift;p.fr+=shift;
        p.look.x+=side*.42*lean;p.look.y+=.08*rest;
        p.mouth+=.56*Ease.Pulse(t,.8,.075);
    }

    static void Gecko(ref Posture p,double t,int side)
    {
        double aim=Ease.Window(t,0,.19,.73,1);
        double hold=Ease.Window(t,.13,.28,.69,.9);
        double twitch=Ease.Window(t,.33,.44,.61,.75)*Ease.Osc(t*5.5);
        int toe=side>0?0:1;
        p.Put(toe,p.Foot(toe)+new V(1.7*side,6.8,7.2)*hold);
        p.chest+=new V(-1.6*side,-1.8,1.5)*aim;
        p.head+=new V(3.2*side,-3.6,3.7)*aim;
        p.look.x+=.36*side*aim;p.look.y+=.11*aim;
        p.cradle.y+=.94*twitch*side;
    }

    static void Frog(ref Posture p,double t,int side)
    {
        double inhale=Ease.Window(t,0,.31,.51,.65);
        double gulp=Ease.Pulse(t,.62,.13)+.46*Ease.Pulse(t,.83,.15);
        p.chest.y+=1.94*inhale;
        p.head+=new V(1.7*side*inhale,4.6*inhale-3.4*gulp,2*gulp);
        p.look.y+=.18*gulp-.21*inhale;
        p.earL+=2.76*inhale+1.05*gulp; // throat sac inflation
        p.open*=1-.98*gulp;
    }

    static void Bee(ref Posture p,double t,int side)
    {
        // Reach around the outside of the eye, brush the near antenna twice.
        // Groom keeps the middle leg down while the foreleg is off the ground.
        double lift=Ease.Window(t,.04,.28,.72,.96);
        double brush=Ease.Pulse(t,.36,.115)+.78*Ease.Pulse(t,.59,.13);
        p.look.y+=.41*lift;p.look.x+=.075*side*lift;
        p.head.y-=4.1*lift;p.head.z+=2.23*lift;
        int leg=side>0?0:1;
        V tip=p.head+new V(side*(15.8-2.4*brush),9.1+4.4*brush,13);
        V path=V.Mix(p.Foot(leg),tip,lift);
        path.x+=side*8*4*lift*(1-lift);
        p.Put(leg,path);p.groom=Ease.Mix(p.groom,side,lift);
    }

    static void Butterfly(ref Posture p,double t,int side)
    {
        double bow=Ease.Window(t,0,.34,.69,1);
        double sip=Ease.Pulse(t,.43,.11)+.65*Ease.Pulse(t,.63,.10);
        p.chest+=new V(0,-3.1,1.5)*bow;
        p.head+=new V(side*2.8*bow,-7.1*bow-2.1*sip,3.3*bow);
        p.look.y+=.53*bow+.12*sip;p.look.z+=.13*side*bow;
        p.cradle.z+=.38*Ease.Window(t,.13,.32,.61,.91);
    }

    static void Ladybird(ref Posture p,double t,int side)
    {
        // A hesitant parting of the covers precedes the full test opening.
        double test=Ease.Pulse(t,.18,.16);
        double unfold=Ease.Window(t,.31,.56,.69,.98);
        p.cradle.z+=.18*test+.85*unfold;
        p.hips.y+=3.7*unfold;p.chest.y+=1.43*unfold;
        p.look.x+=side*(.32*test-.22*unfold);p.look.y+=.19*unfold;
    }

    static void MilkFrog(ref Posture p,double t,int side)
    {
        double hold=Ease.Window(t,0,.23,.36,.53);
        double laugh=Ease.Pulse(t,.54,.13)+.77*Ease.Pulse(t,.76,.12);
        double belly=Ease.Pulse(t,.602,.144)+.72*Ease.Pulse(t,.822,.144);
        double gather=Ease.Window(t,.05,.34,.79,1);
        p.hips+=new V(0,-1.5*hold+2.9*belly,2.1*belly);
        p.chest.y+=1.4*hold+3.8*laugh;
        p.head+=new V(2.2*side*hold,-2.3*hold+5.1*laugh,-1.6*laugh);
        p.look.y+=.3*hold-.23*laugh;
        p.mouth=Ease.Mix(p.mouth,.92,laugh);
        p.smile=Ease.Mix(p.smile,.91,gather);
        p.open*=1-.86*laugh;
        for(int i=0;i<2;i++){
            int s=1-2*i;
            V target=p.hips+new V(s*13.4,1.3+1.68*laugh,19.85);
            p.Put(i,V.Mix(p.Foot(i),target,gather));
        }
    }
}
