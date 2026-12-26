using System;
using System.Drawing;
using Pocket;

namespace Pocket
{
    // Exercise production steering with synthetic input. Never move the
    // system cursor, inject clicks or read a user's screen in these checks.
    internal static partial class SteadyChecks
    {
        static int samples;
        static readonly Partner[] Roles={
            Partner.New(Partner.Cat,0),Partner.New(Partner.Bubu,0),
            Partner.New(Partner.Balls,25),Partner.New(Partner.Balls,40),
            Partner.New(Partner.Pair,0)
        };

        sealed class Trial
        {
            public readonly Partner Role;
            public readonly float Scale;
            public readonly RectangleF Area;
            public readonly int Hz;
            public readonly DesktopGuide Guide=new DesktopGuide();
            public readonly Companions Cast=new Companions();
            public readonly Kitten Cat=new Kitten();
            public int Time, Cues;
            public Vec Here { get {
                if(Role.Kind==Partner.Cat)return new Vec(Cat.x+Area.Left,Cat.y+Area.Top);
                return Cast.Actors.Actor(Cast.Actors.Count/2).Foot;
            } }
            public Vec Friend {get{return Role.Duo?Cast.Duet.CatFoot:Here;}}
            public Trial(Partner role,float dpi,int hz)
            {
                Role=role;Scale=dpi;Hz=hz;
                Area=new RectangleF(-1440*dpi,-171*dpi,1440*dpi,852*dpi);
                Cast.Sound+=delegate(Cue c){if(c!=Cue.None)Cues++;};
            }
            public Vec At(double x,double y){return new Vec(Area.Left+x*Scale,Area.Top+y*Scale);}
            public void Step(Vec mouse,FrameInput f=new FrameInput())
            {
                f.reset=Time==0;
                f.time=1+Time/(double)Hz; f.dt=1.0/Hz;
                f.x=mouse.X;f.y=mouse.Y;f.unit=Role.CatScale*Scale;
                f.width=Area.Width;f.height=Area.Height;f.demo="";
                Vec old=new Vec(),friend=new Vec();
                if(!f.reset){old=Here;friend=Friend;}
                if(Role.Kind==Partner.Cat)Guide.Cat(Cat,Role,Area,Scale,f);
                else Guide.Cast(Cast,Role,Area,Scale,f);
                Assert(Guide.Alpha==255,"unexpected fade");
                Assert(Area.Contains((float)Here.X,(float)Here.Y) &&
                       Area.Contains((float)Friend.X,(float)Friend.Y),"left work area");
                if(!f.reset)
                {
                    double max=Math.Max((Here-old).Length,(Friend-friend).Length)/Scale;
                    Assert(max<1+2700.0/Hz,"teleport "+max);
                }
                Time++;samples++;
            }
            public void Wait(Vec p,double sec)
            {
                for(int i=0;i<(int)Math.Round(sec*Hz);i++)Step(p);
            }
            public bool Clear(Vec p)
            {
                return !Guide.Footprint.IntersectsWith(new RectangleF((float)p.X-16*Scale,(float)p.Y-16*Scale,32*Scale,32*Scale));
            }
            public void Assert(bool ok,string why)
            {
                if(!ok)throw new Exception(why+" role "+Role.Serialize()+" @"+Scale+" "+Hz+" Hz frame "+Time);
            }
        }

        static void Office(Partner role,float scale,int hz,int distance)
        {
            var t=new Trial(role,scale,hz);
            t.Guide.Distance=distance;
            Vec p=t.At(861,430);
            t.Wait(p,3.5);
            Vec seat=t.Here,friend=t.Friend;
            int rightPaw=0,rolls=0;
            bool rolling=false;
            for(int i=0;i<hz*4;i++)
            {
                double time=i/(double)hz;
                Vec pos=t.At(861+Math.Sin(8*time)*7,430+Math.Cos(10*time)*4);
                if(time>=2 && time<3)pos=t.At(861-(time-2)*550,430);
                t.Step(pos,new FrameInput{
                    press=i==0?2:i==hz*2?1:0, menu=i<hz/2,
                    scroll=time>=1 && time<2 && i%4==0?120:0,
                    dragging=time>=2 && time<3, precision=time>=2 && time<3,
                    noPointer=time>=3
                });
                if(t.Cat.hit==2)rightPaw++;
                if(!rolling && t.Cat.state=="roll")rolls++;
                rolling=t.Cat.state=="roll";
                t.Assert((t.Here-seat).Length<2.5*scale && (t.Friend-friend).Length<2.5*scale,
                    "jitter, scroll, drag or typing moved a resting pet");
            }
            if(role.Kind==Partner.Cat)
                t.Assert(rightPaw==1 && rolls==1,"expected a right swat and one wheel response");
            else t.Assert(t.Cues==2,"expected a heart and one wheel response");
            Vec away=t.At(120,170);
            t.Wait(away,5);
            t.Assert((t.Here-seat).Length>260*scale,"did not resume following");
            t.Assert(t.Clear(away),"covered click "+t.Guide.Footprint+" at "+away.X+","+away.Y);
            if(distance==2)t.Assert((t.Here-away).Length>84*scale && (t.Friend-away).Length>84*scale,"lost wide clearance");
            Vec under=t.Here-new Vec(0,32*scale);
            t.Wait(under,5);
            t.Assert(t.Clear(under),"did not step away "+t.Guide.Footprint+" at "+under.X+","+under.Y);
            if(distance==2)t.Assert((t.Here-under).Length>86*scale && (t.Friend-under).Length>86*scale,"wide clearance after yielding");
            t.Wait(under,2.2);
        }

        static void Fixed(Partner role,int spot)
        {
            role.Spot=spot;
            role.Pin=new Point(-435,373);
            var t=new Trial(role,1.25f,60);
            t.Step(t.At(49,816));
            Vec first=t.Here,second=t.Friend;
            for(int i=0;i<380;i++)
            {
                Vec p=t.At(700+Math.Cos(i*.1)*600,400+Math.Sin(i*.09)*370);
                t.Step(p,new FrameInput{scroll=i%14==0?120:0,press=i%30==0?1:0});
                t.Assert((first-t.Here).Length<.2 && (second-t.Friend).Length<.2,"fixed feet drifted");
            }
            t.Assert(t.Cues==0,"pinned remote reaction");
        }

        static void Pet(Partner role)
        {
            var t=new Trial(role,1,60);
            Vec pos=t.At(600,412);
            t.Wait(pos,3);
            Vec start=t.Here;
            Vec at=start-new Vec(0,role.Kind==Partner.Cat?41:45);
            bool love=false;
            for(int i=1;i<=153;i++)
            {
                Vec p=i<=70?pos+(at-pos)*(i/70.0):at+new Vec(15*Math.Sin(.146*(i-70)),0);
                t.Step(p);
                if(t.Cat.state=="pet" || t.Cues>0)love=true;
            }
            t.Assert(love,"could not stroke pet");
            t.Assert((t.Here-start).Length<2,"walked away during petting");
        }

        static void Play(Partner role)
        {
            role.Spot=Partner.Playful;
            var t=new Trial(role,1,60);
            Vec p=t.At(750,402);
            t.Wait(p,2);
            t.Step(p,new FrameInput{press=1});
            t.Wait(p,.82);
            t.Step(p,new FrameInput{press=2});
            t.Wait(p,1.6);
            t.Step(p,new FrameInput{scroll=120});
            t.Wait(p,.7);
            t.Assert(t.Cues==3,"playful gestures were lost");
        }

        public static void Run()
        {
            samples=0;
            foreach(var pick in Roles)
            {
                for(int spot=0;spot<=4;spot++)Fixed(pick,spot);
                foreach(float scale in new[]{1f,1.25f,1.5f,2f})
                    for(int size=0;size<3;size++)
                    {
                        Partner role=pick;role.Size=size;
                        for(int distance=0;distance<3;distance++)Office(role,scale,size==0?30:size==1?60:100,distance);
                    }
            }
            Pet(Roles[0]);Pet(Roles[1]);
            Play(Roles[1]);Play(Roles[3]);Play(Roles[4]);
            Console.WriteLine("PASS  {0} fully visible desktop frames, office gestures, typing, approach, fixed placement and petting",samples);
        }
    }
}
