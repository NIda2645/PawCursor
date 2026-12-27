using System;

internal sealed partial class Kitten
{
    Creature species;
}

internal static partial class AnimalMotion
{
    static double S(double t){return Math.Sin(Ease.Tau*t);}
    static double C(double t){return Math.Cos(Ease.Tau*t);}
    // During support the foot moves backward by exactly the travelled distance.
    // At both boundaries the swing has the same velocity as the planted foot.
    static V Contact(double x,double z,double phase,double support,double length,double height)
    {
        double t=Ease.Fraction(phase);
        double advance=length*(support*.5-t);
        if(t<=support)return new V(x,0,z+advance);
        double f=(t-support)/(1-support),lift=Math.Sin(f*Math.PI);
        return new V(x,height*lift*lift,z+advance+length*Ease.Smooth(f));
    }

    public static void Travel(Creature a,ref Posture p,double phase,double gallop,double length)
    {
        double t=Ease.Fraction(phase);
        if(a.Group=="mustelid"){MustelidMove(a,ref p,t,gallop,length);return;}
        if(a.Group=="birds"){AvianTravel(a,ref p,t,gallop,length);return;}
        if(a.Muzzle==MuzzleType.Smooth){TravelWild(a,ref p,t,gallop,length);return;}
        if(a.Gait==GaitType.Scurry){HamsterMotion.Move(a,ref p,t,gallop);return;}
        if(a.Gait==GaitType.Stride)
        {
            double scale=a.Bounce*(1-.46*gallop);
            p.head.y+=scale*C(2*t-.15);
            p.chest.y+=scale*.7*C(t*2-.01);
            p.earL+=.07*S(t*2-.21);p.earR+=.07*S(t*2-.26);
            p.tailSide+=.20*a.Wag*S(t-.24);
            return;
        }
        p=Posture.Stand();
        if(a.Gait==GaitType.Waddle)
        {
            double side=C(t-.25),bounce=.5-.5*C(2*t);
            double step=Ease.Mix(.59,.43,gallop);
            p.bl=Contact(10,2,t,step,length,6.5+2.6*gallop);
            p.br=Contact(-10,2,t+.5,step,length,6.5+2.6*gallop);
            p.hips=new V(side*2.2,18.5+a.Bounce*bounce,-2.5);
            p.chest=new V(side*3.7,34+a.Bounce*bounce,3.2);
            p.head=new V(side*5.3,55+a.Bounce*(.5-.5*C(t*2-.14)),5.1+2*gallop);
            p.fl=new V(24+4*side,21+5*side,4.5-6*C(t));
            p.fr=new V(-24+4*side,21-5*side,4.5+6*C(t));
            p.look=new V(.046*S(t),.06*S(2*t),-.125*side);
            p.chestTilt=.12*side;p.hipTilt=.07*side;
            return;
        }

        // Bound: paired hind feet load first. Forefeet absorb the landing a
        // fraction of a step earlier. A very short toe stagger breaks symmetry.
        double air=Ease.Window(t,.235,.49,.50,.73);
        double load=Ease.Pulse(t,.185,.15)+.62*Ease.Pulse(t,.79,.13);
        double rear=Ease.Mix(.32,.24,gallop);
        double front=Ease.Mix(.30,.23,gallop);
        double stagger=.014;
        double thrust=a.Bounce*(1+.40*gallop);
        p.bl=Contact(10,-12,t,rear,length,11+gallop*8);
        p.br=Contact(-10,-12,t-stagger,rear,length,11+gallop*8);
        p.fl=Contact(8.4,15,t-.65,front,length,9+gallop*8);
        p.fr=Contact(-8.4,15,t-.65-stagger,front,length,9+gallop*8);
        p.hips=new V(.55*S(t),27+thrust*air-2.1*load,-13-3.1*air);
        p.chest=new V(.45*S(t),28+thrust*air+3.2*S(t-.035)-3*load,12+2.8*air);
        p.head=new V(0,51+thrust*air+3.4*S(t-.11)-3.2*load,20+3*air);
        p.look=new V(.025*S(t),.085-.125*S(t-.06),.034*S(t));
        p.earL=.27*air+.08*S(t-.20)+.19*load;
        p.earR=.29*air+.09*S(t-.26)+.17*load;
        p.spreadL=.064*load;p.spreadR=.084*load;
    }

    public static void Expression(Creature a,ref Posture p,string state,double age,double jump=0)
    {
        if(state=="walk"||state=="run")return;
        if(a.Group=="mustelid"){MustelidAct(a,ref p,state,age,jump);return;}
        if(a.Group=="birds"){AvianAct(a,ref p,state,age,jump);return;}
        if(a.Gait==GaitType.Waddle){BirdMotion(a,ref p,state,age,jump);return;}
        if(a.Muzzle==MuzzleType.Smooth){ActWild(a,ref p,state,age,jump);return;}
        if(a.Ham!=null)HamsterMotion.Rest(a,ref p,state,age);
        Mammal(a,ref p,state,age,jump);
    }
}
