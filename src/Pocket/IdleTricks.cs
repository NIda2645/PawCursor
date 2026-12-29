using System;

namespace Pocket
{
    // A pose is applied to a copy of the frame. Never move a planted contact,
    // queue a cue, reset the sleep clock, or wake the rest of a formation.
    internal struct IdlePose
    {
        internal double Weight, Stretch, Tilt, Turn, Bend, Smile, Lid;

        internal void Apply(ref Frame f,double limit)
        {
            f.ScaleY=MathEx.Clamp(f.ScaleY*(1+Stretch*Weight),.637,limit);
            f.ScaleX=Math.Min(limit,1/Math.Pow(f.ScaleY,.65));
            f.Tilt+=Tilt*Weight;
            f.Bend=MathEx.Clamp(f.Bend+Bend*Weight,-30,30);
            f.Yaw=MathEx.Lerp(f.Yaw,Turn>0?32:-32,Math.Abs(Turn)*Weight);
            f.LookX=MathEx.Lerp(f.LookX,Turn>0?.83:-.83,Math.Abs(Turn)*Weight);
            f.Smile=Math.Max(f.Smile,Smile*Weight);
            f.Lid=Math.Max(f.Lid,Lid*Weight);
        }
    }

    internal sealed class IdleTricks
    {
        const double Duration=1.8;
        Random random;
        double waited,delay,start,next,weight;
        bool tried;
        int direction;

        internal void Step(Companions cast,double dt,bool reset,bool available)
        {
            var actors=cast.Actors;
            if(reset)
            {
                waited=delay=next=weight=0;
                tried=false;
                return; // Scene.Start has already reset every actor.
            }
            bool seated=!cast.Role.Duo || (!cast.Duet.Crossing && cast.Duet.Cat.state=="sit");
            if(!available || !actors.Still || actors.OnStage || !seated || (weight>0 && weight<1))
            {
                waited=delay=0;
                tried=false;
                if(weight<=0)return;
                // The new cue already owns the simulation. Ease only the
                // remaining deformation away during its first few frames.
                weight=Math.Max(0,weight-dt/.085);
            }
            else if(weight<=0)
            {
                if(tried)return;
                if(delay==0)
                {
                    if(random==null)random=new Random(Guid.NewGuid().GetHashCode());
                    delay=4.2+random.NextDouble()*2.6;
                }
                waited+=dt;
                if(waited<delay)return;
                tried=true;
                if(actors.Time<next || random.NextDouble()>=.65)return;
                start=actors.Time;
                next=start+20+10*random.NextDouble();
                direction=cast.Role.Duo ? (cast.Duet.CatFoot.X<actors.Actor(0).Foot.X?-1:1) :
                    (random.Next(2)==0?-1:1);
                weight=1;
            }
            double t=(actors.Time-start)/Duration;
            if(t>=1)weight=0;
            for(int i=0;i<actors.Count;i++)
                actors.Actor(i).Idle=weight>0 ? Pose(actors.Selection,cast.Role.Duo,i,direction,t,weight) : new IdlePose();
            if(cast.Role.Duo && seated && weight>0)
            {
                // FollowFriend just rebuilt the kitten's pose from its seated body.
                double answer=weight*MathEx.Bell(.36,.65,.94,t);
                var cat=cast.Duet.Cat;
                cat.pose.look.z-=.23*direction*answer;
                cat.pose.open*=1-.81*weight*MathEx.Bell(.56,.71,.89,t);
                cat.pose.earL+=.14*weight*MathEx.Bell(.31,.43,.65,t);
            }
        }

        internal static IdlePose Pose(int id,bool pair,int slot,int sign,double t,double weight)
        {
            var p=new IdlePose{Weight=weight};
            if(pair)
            {
                double peek=MathEx.Bell(0,.29,.79,t);
                p.Turn=sign*.88*peek;
                p.Tilt=sign*10*MathEx.Bell(.08,.36,.75,t);
                p.Bend=-sign*8*MathEx.Bell(.17,.43,.71,t);
                p.Smile=MathEx.Bell(.58,.8,1,t);
            }
            else if(id==Wardrobe.Group)
            {
                // Each ball hears its neighbour, then passes on the secret.
                // The last one looks the wrong way first and does a double take.
                int order=sign>0?slot:4-slot;
                double u=t-order*.12;
                double listen=MathEx.Bell(0,.12,.24,u);
                double pass=MathEx.Bell(.13,.28,.52,u);
                double turn=order==4?listen-pass:order==0?pass:pass-listen;
                p.Turn=sign*.94*turn;
                p.Tilt=sign*5*turn;
                p.Stretch=.046*listen-.051*pass;
                p.Smile=.8*pass;
            }
            else if(id>=Wardrobe.FirstBall)
            {
                double lean=MathEx.Bell(0,.32,.57,t);
                double rock=MathEx.Bell(.36,.58,.81,t);
                double settle=MathEx.Bell(.64,.78,1,t);
                p.Tilt=sign*(13*lean-8*rock+3*settle);
                p.Turn=sign*(.84*lean-.42*rock);
                p.Stretch=-.11*lean+.07*rock-.036*settle;
                p.Smile=rock;
            }
            else
            {
                // Bubu winds up for a jump, changes its mind. The sprout
                // finishes bouncing a fraction later than the body.
                double wind=MathEx.Bell(0,.32,.51,t);
                double spring=MathEx.Bell(.34,.49,.67,t);
                double settle=MathEx.Bell(.5,.63,.81,t);
                p.Stretch=-.145*wind+.101*spring-.04*settle;
                p.Tilt=sign*(-5*wind+5.5*spring);
                p.Bend=sign*(9*MathEx.Bell(.17,.41,.57,t)-14*MathEx.Bell(.46,.58,.74,t)
                    +6*MathEx.Bell(.63,.75,1,t));
                p.Lid=.95*MathEx.Bell(.12,.3,.43,t);
                p.Smile=MathEx.Bell(.49,.73,1,t);
            }
            return p;
        }
    }
}
