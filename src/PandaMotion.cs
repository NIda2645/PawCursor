using System;

// Character layer. Work on model-space targets before reach correction,
// foot planting and rendering. No clocks, contacts or input of its own.
internal static class PandaMotion
{
    public static void Travel(ref Posture p,double phase,double gait)
    {
        double w=Ease.Tau*phase;
        double gallop=Ease.Smooth(gait), walk=1-gallop;
        double sway=Math.Sin(w-.28), shoulder=Math.Sin(w-1.63);
        double weight=Math.Cos(2*w-.63);
        // A short, wide waddle. The nose leads the shoulders. On the
        // airborne beat the heavy brush continues its previous arc.
        p.hips.x+=1.55*walk*sway;
        p.chest.x+=1.25*walk*shoulder;
        p.hips.y+=-.95+.52*walk*weight;
        p.chest.y+=-3.2+.82*walk*Math.Cos(2*w-1.18);
        p.head.y+=-5.4+walk*.83*Math.Cos(2*w-2.28);
        p.head.z+=2.65+walk*.85*Math.Sin(2*w);
        p.head.x+=1.25*walk*Math.Sin(w-2.13);
        p.hipTilt+=.065*walk*sway;
        p.chestTilt+=.056*walk*shoulder;
        p.look.z+=.078*walk*Math.Sin(w-1.9);
        p.look.y+=.045*walk+.032*Math.Cos(2*w-1.67);
        p.earL+=.095*walk*Math.Sin(2*w-2.9);
        p.earR+=.085*walk*Math.Sin(2*w-3.1);
        p.tailRise=.12+.105*Math.Cos(w-.9)-.13*gallop;
        p.tailSide=.315*Math.Sin(w-1.28)*walk+.13*Math.Sin(w-1)*gallop;
        p.bend=.19+.32*Math.Cos(w-2.31);
        p.hook=-.40*Math.Sin(w-2.3);
        p.ripple=.055;
        p.tiltTip=.13*Math.Sin(w-2.86);
        for(int i=0;i<4;i++)
        {
            V q=p.Foot(i);
            q.x+=(i%2==0?1:-1)*(i<2?1.5:1.95)*walk;
            q.y*=1-.21*walk;
            p.Put(i,q);
        }
    }

    public static void AtRest(ref Posture p,string action,double age,bool right)
    {
        if(action=="sit")Seat(ref p,age);
        if(action!="idle" && action!="rise")return;
        // Stop nose-first, with a delayed counter-swing in the tip. The
        // second, smaller sniff is spaced separately from the breathing.
        double time=age%4.8;
        double sniff=Ease.Pulse(time,1.02,.17)+.65*Ease.Pulse(time,1.36,.13);
        double stop=Ease.Pulse(age,.23,.18), rebound=Ease.Pulse(age,.43,.18);
        p.hips.y-=1.2;
        p.chest.y-=3.3+stop;
        p.head.y-=5.1+1.7*stop-1.1*rebound+1.5*sniff;
        p.head.z+=2.3+sniff;
        p.look.y+=.085+.06*sniff;
        p.earL+=.15*Ease.Pulse(time,1.48,.2);
        double side=right?-1:1;
        p.Tail(.18+.055*Math.Sin(age*2.3),side*(.62+.16*Math.Sin(age*2.07)),
            .28+.19*Math.Cos(age*2.4),side*(.48+.42*Math.Sin(age*2.07-.94)));
        p.ripple=.055;
        p.tiltTip+=side*(.41*Ease.Pulse(age,.37,.29)-.20*Ease.Pulse(age,.63,.25));
    }

    static void Seat(ref Posture p,double time)
    {
        p.hips.y-=.8;
        p.chest.y-=1.45;
        p.head.y-=2.45;
        p.bl.x=15;p.br.x=-15;
        p.look.x*=.72;
        p.look.z+=.065*Math.Sin(2.15*time);
        p.Tail(.22,.88,.18,.40);
        p.cradle=new V(1,0,0);
    }

    public static double TurnTime(double delta)
    {
        return .285+.275*Ease.Ramp(Math.Abs(delta),.3,2.76);
    }

    public static void ClearCheeks(ref Posture p,int paw,double t)
    {
        // A lower muzzle and round cheeks need a slightly wider arc.
        // Return exactly to the shared contact target before impact.
        double arc=Ease.Window(t,.025,.145,.34,.40);
        if(paw!=2)p.fl+=new V(3,0,5)*arc;
        if(paw!=1)p.fr+=new V(-3,0,5)*arc;
        p.head.z-=1.5*arc;
    }

    // A quick gather, a squeeze with closed eyes, one curious peek, then a
    // small cheek rub. Feet and haunches carry the weight during the embrace.
    public static Posture Hug(double age,double turn,bool seated=false)
    {
        double lead=TurnTime(turn);
        double s=age-lead;
        Posture p=Moves.Sit(age,false);
        Seat(ref p,age);
        double wrap=Ease.Window(s,.12,.56,1.40,1.90);
        double lift=Ease.Window(s,.33,.665,1.32,1.70);
        double snug=Ease.Pulse(s,.68,.21)+.56*Ease.Pulse(s,1.32,.19);
        double peek=Ease.Window(s,.76,1.02,1.17,1.44);
        double reach=Ease.Window(s,-.03,.28,1.775,2.015);
        double settle=Ease.Pulse(s,.16,.16);
        double tuck=Ease.Window(s,.32,.64,.78,1.02)+.75*Ease.Pulse(s,1.33,.20);
        p.cradle.y=wrap;
        p.cradle.z=lift;
        p.chest.y+=3.85*reach-1.55*snug-1.1*settle;
        p.chest.x=1.65*settle-1.24*peek;
        p.head=new V(2.6*settle-3.65*peek,60.7+4*reach-4.1*tuck+1.6*peek-2*settle,11.1+2.1*tuck);
        p.look=new V(.24*(1-lift)+.15*settle-.11*peek,.17*settle+.23*tuck-.145*peek,
            .105*settle-.065*tuck-.305*peek+.13*Ease.Pulse(s,1.39,.27));
        p.fl=Arm(s,1,reach,wrap,lift,snug);
        p.fr=Arm(s,-1,reach,wrap,lift,snug);
        p.curlFL=p.curlFR=.44*wrap;
        p.wristL=p.wristR=.22*lift;
        p.open=1;
        p.happy=Ease.Window(s,.395,.575,.785,.935)+Ease.Window(s,1.235,1.32,1.405,1.55);
        p.pupil=.86*peek;
        p.smile=.7+.3*snug;
        p.blush=.88*reach;
        p.earL=.31*tuck-.14*Ease.Pulse(s,1.05,.16);
        p.earR=.27*tuck+.24*Ease.Pulse(s,1.11,.15);
        p.spreadL=.19*tuck;
        p.spreadR=.27*tuck;
        p.gazeX=.52*settle-.20*peek;
        p.gazeY=.7*settle-.4*peek;
        p.hearts=Ease.Window(s,.46,.64,1.3,1.73);
        p.phase=.76*age;
        if(seated)
        {
            p.look.x+=.265*Ease.Window(age,0,.34,2.04,2.58);
            return p;
        }
        if(age>=lead)return p;
        // Reorient on alternating supports. Long turns get extra steps,
        // moving the hind pair under the body before it settles.
        double t=age/lead;
        Posture walk=Moves.Idle(age);
        walk.Tail(.20,.67,.29,.28);
        double cycles=1+Math.Floor(Math.Abs(turn)/1.3);
        double height=Ease.Ramp(Math.Abs(turn),.22,1)*8;
        for(int i=0;i<4;i++)
        {
            V foot=walk.Foot(i);
            foot.y=height*Math.Max(0,Math.Sin(Ease.Tau*cycles*t)*(i==0||i==3?1:-1));
            walk.Put(i,foot);
        }
        return Posture.Mix(walk,p,Ease.Ramp(t,.24,1));
    }

    static V Arm(double s,double sign,double reach,double wrap,double lift,double snug)
    {
        double early=Ease.Pulse(s,sign>0?.27:.34,.19);
        V raised=new V(sign*(13.6-3.7*wrap+early*1.7),21.5+7.6*lift+1.8*early-.65*snug,
            18+wrap*15.5+2.7*lift);
        return V.Mix(new V(sign*7.5,0,18),raised,reach);
    }
}
