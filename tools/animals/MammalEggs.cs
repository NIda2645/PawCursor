using System;

// One quiet beat layered on the current seated pose. Keep the stance and
// heading local so the ordinary mirror, support and contact passes still run.
internal static class MammalEggs
{
    internal static bool Apply(int id,Creature animal,ref Posture p,double t,int variant)
    {
        if(animal!=null && animal.Guest!=GroveKind.None){
            Grove.Pose(animal.Guest,ref p,t,variant);
            return true;
        }
        int side=(variant&1)==0?1:-1;
        if(animal==null){
            if(AnimalBook.Rig(id)==Cat.RedPanda)Panda(ref p,t);
            else if((variant&1)==0)Loaf(ref p,t);
            else Peek(ref p,t);
        }
        else if(animal.Ham!=null)Hamster(animal.Kind,ref p,t,side);
        else switch(animal.Kind){
            case "shiba":Offer(ref p,t,side);break;
            case "fox":Listen(ref p,t,side);break;
            case "raccoon":Probe(ref p,t,side);break;
            case "rabbit":Thump(ref p,t,side);break;
            case "lop":Flop(ref p,t,side);break;
            case "ferret":case "weasel":Scent(ref p,t,side,animal.Kind=="weasel");break;
            default:return false;
        }
        return true;
    }

    // Send each forefoot around a small arc. The sternum comes down only
    // after the second wrist rolls in, and lifts first on the way out.
    static void Loaf(ref Posture p,double t)
    {
        double left=Ease.Window(t,.02,.24,.84,.99),right=Ease.Window(t,.16,.34,.71,.9);
        p.fl+=new V(-1.25,4.2*(1-left),-6.8)*left;
        p.fr+=new V(1.25,4.2*(1-right),-6.8)*right;
        p.curlFL+=.71*left;p.curlFR+=.71*right;
        double sink=Ease.Window(t,.12,.43,.64,.91);
        p.chest+=new V(0,-15,1.4)*sink;p.head+=new V(0,-19,3.5)*sink;
        p.look.y+=.13*sink;p.look.x*=1-.65*sink;
        p.open*=1-.95*Ease.Window(t,.27,.43,.59,.74);
        p.tiltTip+=.57*Ease.Pulse(t,.61,.13)-.25*Ease.Pulse(t,.74,.09);
    }

    static void Peek(ref Posture p,double t)
    {
        double nap=Ease.Window(t,0,.27,.73,1),peek=Ease.Window(t,.41,.48,.61,.7);
        p.open=Ease.Mix(p.open,.54*peek,nap);
        p.head.y-=10*nap-3.8*peek;p.chest.y-=4.2*nap;
        p.look.y+=.2*nap-.17*peek;p.look.x-=.45*peek;
        p.earR+=.56*Ease.Pulse(t,.37,.09);p.spreadR+=.43*Ease.Pulse(t,.41,.11);
        p.gazeX-=.85*peek;p.tiltTip-=.52*Ease.Pulse(t,.68,.14);
    }

    static void Panda(ref Posture p,double t)
    {
        double load=Ease.Pulse(t,.14,.13)+.53*Ease.Pulse(t,.81,.11);
        double tall=Ease.Window(t,.13,.34,.57,.81);
        p.hips.y+=3.7*tall;p.chest.y+=6.2*tall-3.7*load;
        p.head+=new V(0,5.7*tall-4.5*load,-2*tall);
        p.look.x*=1-.74*tall;p.look.y-=.12*tall;
        p.pupil+=.22*tall;p.open*=1-.89*load;
        for(int i=0;i<2;i++){
            double d=t-.036*i,u=Ease.Window(d,.12,.35,.56,.8);
            int side=1-2*i;
            p.Put(i,V.Mix(p.Foot(i),new V(side*29,46,18),u)+new V(side*4,0,4)*(4*u*(1-u)));
        }
        p.tiltTip+=.49*Ease.Pulse(t,.71,.21);
    }

    static void Offer(ref Posture p,double t,int side)
    {
        double curious=Ease.Window(t,.01,.18,.68,.96);
        double offer=Ease.Window(t,.19,.43,.59,.86);
        p.look.z=Ease.Mix(p.look.z,side*.41,curious);
        p.chest.x-=2.6*side*offer;p.head.x-=3.2*side*curious;
        int i=side>0?0:1;
        p.Put(i,V.Mix(p.Foot(i),new V(side*12,17,32),offer)+V.Y*(18*offer*(1-offer)));
        p.mouth=Ease.Mix(p.mouth,.42,offer);
        p.tailSide+=.38*Ease.Osc(t*3.5)*curious;
    }

    static void Listen(ref Posture p,double t,int side)
    {
        double aim=Ease.Window(t,.04,.25,.68,.96);
        double dive=Ease.Window(t,.28,.49,.67,.89);
        if(side>0)p.spreadL+=.56*aim;else p.spreadR+=.56*aim;
        p.look.x=Ease.Mix(p.look.x,side*.53,aim);
        p.look.z=Ease.Mix(p.look.z,-side*.26,aim);
        p.look.y+=.36*dive;p.gazeY-=.6*dive;
        p.head+=new V(side*4.2,-16,8)*dive;
        p.chest+=new V(side*1.6,-8,4)*dive;
        p.tailRise+=.39*Ease.Window(t,.32,.56,.71,.99);
        p.earL+=.32*Ease.Pulse(t,.62,.08);p.earR+=.21*Ease.Pulse(t,.68,.08);
    }

    static void Probe(ref Posture p,double t,int side)
    {
        double lean=Ease.Window(t,0,.29,.66,1);
        double feel=Ease.Window(t,.14,.32,.61,.84);
        double sweep=Ease.Osc((t-.29)*3.7)*feel;
        p.head+=new V(3*side,-10,4)*lean;p.chest.y-=4.8*lean;
        p.look.x=Ease.Mix(p.look.x,side*.36+.11*sweep,lean);p.look.y+=.29*lean;
        int i=side>0?0:1;
        p.Put(i,V.Mix(p.Foot(i),new V(side*(14+5*sweep),1.4+.9*sweep,32),feel)
            +V.Y*(21*feel*(1-feel)));
    }

    static void Thump(ref Posture p,double t,int side)
    {
        double alert=Ease.Window(t,0,.2,.68,1);
        double foot=Ease.Window(t,.22,.36,.4,.47);
        double land=Ease.Pulse(t,.49,.08);
        p.head.y+=3.7*alert-4*land;p.chest.y+=1.8*alert-2.7*land;
        p.head.x-=2*side*foot;p.hips.x-=1.4*side*foot;
        p.look.y-=.12*alert;p.look.x=Ease.Mix(p.look.x,.49*side,alert);
        p.earL+=.58*Ease.Pulse(t,.54,.12);p.earR+=.43*Ease.Pulse(t,.59,.13);
        p.spreadL+=.38*Ease.Pulse(t,.13,.12);
        int i=side>0?2:3;
        p.Put(i,p.Foot(i)+new V(side*5,7.6,3.6)*foot);
    }

    static void Flop(ref Posture p,double t,int side)
    {
        double nod=Ease.Window(t,.01,.21,.35,.56)-.57*Ease.Pulse(t,.62,.17);
        p.look.z+=side*.35*nod;p.head.x-=side*3.8*nod;
        p.head.y-=3.3*Ease.Pulse(t,.45,.22);
        p.open*=1-.86*Ease.Pulse(t,.44,.13);
        // The long ears lag the change in direction and swing out in turn.
        double a=.65*Ease.Pulse(t,.34,.19)+.23*Ease.Pulse(t,.81,.18);
        double b=.75*Ease.Pulse(t,.59,.22);
        p.spreadL+=side>0?a:b;p.spreadR+=side>0?b:a;
    }

    static void Hamster(string kind,ref Posture p,double t,int side)
    {
        double u=Ease.Window(t,0,.23,.71,1);
        // Ease out the regular idle snack before switching grip. Its seed is
        // drawn between the wrists, so it must disappear before they part.
        bool seed=kind=="hamster-syrian"||kind=="hamster-campbell";
        p.cradle.y=Ease.Mix(p.cradle.y,seed?1:0,u);
        p.look.x*=1-.89*u;p.smile=Ease.Mix(p.smile,.31,u);
        if(seed){
            bool stash=kind=="hamster-syrian";
            double push=Ease.Window(t,.28,.5,.59,.73);
            double pat=stash?Ease.Pulse(t,.65,.083):0;
            double twist=stash?0:Ease.Osc(3.7*t)*Ease.Window(t,.2,.31,.6,.73);
            p.head.y=Ease.Mix(p.head.y,59-.94*push,u);
            p.look.y=Ease.Mix(p.look.y,.13,u);
            p.look.z+=stash?side*.21*push:.1*twist;
            double x=stash?side*(6.8*push+2.5*pat):1.44*twist;
            p.fl=V.Mix(p.fl,new V(x+5.9,27.8+2.1*twist,27.3-1.2*twist),u);
            p.fr=V.Mix(p.fr,new V(x-5.9,27.8-2.1*twist,27.3+1.2*twist),u);
            if(stash){
                p.cradle.y*=1-Ease.Window(t,.45,.58,.76,.99);
                p.cradle.x+=side*(Ease.Window(t,.46,.57,.7,.97)-.3*pat);
                p.open*=1-.94*Ease.Pulse(t,.53,.12);
                p.mouth+=.24*push;
            }else p.cradle.z+=u;
            return;
        }
        for(int i=0;i<2;i++){
            int s=1-2*i;
            V q=new V(s*8,0,18);
            if(kind=="hamster-chinese"){
                double reach=Ease.Pulse(t,.37+.22*i,.2);
                q=new V(s*10,16+11*reach,25+3*reach);
            }else if(kind=="hamster-robo"){
                double step=Ease.Pulse(t,.26+.1*i,.09)+Ease.Pulse(t,.46+.1*i,.09);
                q+=new V(s,5,6)*step;
            }else q=new V(s*6.1,3,14);
            p.Put(i,V.Mix(p.Foot(i),q,u));
        }
        if(kind=="hamster-chinese"){
            p.chest.y+=3.5*u;p.head.y+=4*u;p.look.y-=.21*u;
            p.head.x+=2.7*Ease.Osc((t-.27)*2)*u;
        }else if(kind=="hamster-robo"){
            double hurry=Ease.Window(t,.1,.23,.54,.63);
            p.chest.y-=5*hurry;p.head.z+=6*hurry;p.head.y-=7*hurry;
            p.head.x+=2.1*Ease.Osc(t*5)*hurry;
            p.look.x+=.47*side*Ease.Window(t,.58,.64,.78,.94);
        }else{
            p.chest.y-=8*u;p.head.y-=11*u;p.look.y+=.17*u;
            p.open*=1-.96*u;p.earL+=.49*u;p.earR+=.49*u;
            p.head.z+=2*Ease.Pulse(t,.54,.19);
        }
    }

    static void Scent(ref Posture p,double t,int side,bool hunt)
    {
        double low=Ease.Window(t,.01,.33,.68,.98);
        double sweep=side*Ease.Osc(t*(hunt?1.39:.91)-.24)*low;
        double dig=hunt?0:Ease.Pulse(t,.42,.126)+.8*Ease.Pulse(t,.61,.13);
        p.chest+=new V(3*sweep,-9*low-1.9*dig,3.9*low);
        p.head+=new V((hunt?10:4)*sweep,-17*low-3*dig,9*low+2*dig);
        p.look.x=Ease.Mix(p.look.x,.46*sweep,low);
        p.look.y=Ease.Mix(p.look.y,.35+.09*dig,low);
        p.cradle.x-=3.3*sweep;p.cradle.y+=2.2*low;
        p.tailSide-=.3*sweep;p.tiltTip+=.45*dig;
    }
}
