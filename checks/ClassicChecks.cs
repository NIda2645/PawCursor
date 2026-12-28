using System;
using System.Drawing;

namespace Pocket
{
    internal static class ClassicChecks
    {
        static void Need(bool condition,string message)
        {
            if(!condition)throw new InvalidOperationException("Classic: "+message);
        }
        static readonly RectangleF Work=new RectangleF(-2150,-380,2120,1280);
        static double maxGap,maxError;
        static int points,impacts;
        static FrameInput Frame(Vec p,int tick,int hz,double unit)
        {
            return new FrameInput{x=p.X,y=p.Y,time=1+tick/(double)hz,dt=1d/hz,unit=unit,reset=tick==0};
        }
        static void Follow(int hz,int size,float dpi,int kind,int id)
        {
            var role=Partner.New(kind,id);
            role.Size=size;role.Spot=Partner.Classic;
            Partner saved;
            Need(Partner.TryRead(role.Serialize(),out saved) && saved.Equals(role),"preference round trip");
            var guide=new DesktopGuide();
            var cat=new Kitten();
            var cast=new Companions();
            double unit=role.CatScale*dpi;
            Vec home=new Vec(-1160,270),offset=new Vec(),mate=new Vec();
            for(int i=0;i<hz*3;i++)
            {
                Vec point=i<hz*2?home:new Vec(home.X+(i%2==0?-420:440),home.Y+140*Math.Sin(i));
                var f=Frame(point,i,hz,unit);
                if(kind==0)guide.Cat(cat,role,Work,dpi,f);
                else guide.Cast(cast,role,Work,dpi,f);
                Vec foot=kind==0?new Vec(cat.x+Work.X,cat.y+Work.Y):cast.Actors.Actor(cast.Actors.Count/2).Foot;
                if(i==0)
                {
                    offset=foot-point;
                    if(role.Duo)mate=cast.Duet.CatFoot-point;
                }
                double delta=(foot-point-offset).Length;
                if(role.Duo)delta=Math.Max(delta,(cast.Duet.CatFoot-point-mate).Length);
                maxGap=Math.Max(maxGap,delta);points++;
                Need(delta<.005,"delayed movement "+kind+"/"+id+" "+delta);
                if(kind==0)
                {
                    Need(offset.Length/unit<33,"too far");
                    if(i>=hz*2)Need(cat.state!="sit" && cat.state!="sleep","seated slide");
                }
                Need(guide.Alpha==255,"unexpected transparency");
            }
            foreach(Vec p in new[]{new Vec(Work.Left,Work.Top),new Vec(Work.Right,Work.Top),
                new Vec(Work.Right,Work.Bottom),new Vec(Work.Left,Work.Bottom)})
            {
                var f=Frame(p,points++,hz,unit);
                if(kind==0)guide.Cat(cat,role,Work,dpi,f);
                else guide.Cast(cast,role,Work,dpi,f);
                Need(guide.Footprint.IntersectsWith(Work),"outside work area");
            }
        }

        static void Strike(int hz,int size,float dpi)
        {
            var role=Partner.New(Partner.Cat,0);role.Spot=Partner.Classic;role.Size=size;
            double unit=role.CatScale*dpi;
            var cat=new Kitten();
            var guide=new DesktopGuide();
            int count=0;
            for(int i=0;i<5*hz;i++)
            {
                int t=i%hz,sec=i/hz;
                Vec point=new Vec(-1472+sec*207,225+sec*12);
                var f=Frame(point,i,hz,unit);
                if(t==0 && sec>=1 && sec<=3)f.press=1<<(sec-1);
                f.leftHeld=sec==1 && t<hz/12;
                guide.Cat(cat,role,Work,dpi,f);
                if(cat.hit==0)continue;
                Need(!f.leftHeld && cat.hit==++count && guide.Audible,"tap order");
                Posture pose=cat.pose;
                V toe=cat.hit==3?(pose.fl+pose.fr)*.5:pose.Foot(cat.hit-1);
                V pad=(Pursuit.Forward(pose.yaw)*(toe.z+1.8)+Pursuit.Right(pose.yaw)*toe.x)/
                    Math.Sqrt(pose.scale)+pose.offset;
                Vec world=new Vec(cat.x+Work.Left+pad.x*unit,cat.y+Work.Top+pad.z*unit*Axes.Below);
                double error=(world-point).Length/unit;
                maxError=Math.Max(maxError,error); impacts++;
                Need(error<3.5 && toe.y<.1,"contact missed: "+error+" at "+hz+" Hz, paw "+cat.hit);
            }
            Need(count==3,"missing tap");
        }

        static void Shake(bool fast)
        {
            var cat=new Kitten();
            var guide=new DesktopGuide();
            var role=Partner.New(0,0);role.Spot=Partner.Classic;
            bool seen=false;
            for(int i=0;i<240;i++)
            {
                double x=i<120?0:(fast?68:41)*Math.Sin((i-120)/60d*Math.PI*(fast?16:4));
                guide.Cat(cat,role,Work,1,Frame(new Vec(-1000+x,270),i,60,1));
                if(cat.state==(fast?"spinFall":"purr360"))seen=true;
            }
            Need(seen,"shake "+fast);
        }

        static void Guard()
        {
            var guide=new DesktopGuide();
            var cat=new Kitten();
            var role=Partner.New(0,0);role.Spot=Partner.Classic;
            Vec point=new Vec(-1180,176);
            int i=0;
            Action<FrameInput> tick=delegate(FrameInput f){
                f.x=point.X;f.y=point.Y;f.unit=1;f.dt=1d/60;f.time=1+i/60d;f.reset=i++==0;
                guide.Cat(cat,role,Work,1,f);
            };
            tick(new FrameInput());
            double baseY=cat.y;
            tick(new FrameInput{press=1,leftHeld=true});
            double parked=0;
            for(int n=0;n<45;n++)
            {
                point+=new Vec(9,0);
                tick(new FrameInput{leftHeld=true,dragging=true,grab=true,scroll=1});
                if(n==0)parked=cat.x;
                Need(cat.x==parked && guide.Alpha==255 && !guide.Audible && cat.hit==0 && !cat.ball,"drag");
            }
            for(int n=0;n<45;n++)
            {
                tick(new FrameInput());Need(cat.hit==0 && cat.state!="pawLeft","phantom tap");
            }
            tick(new FrameInput{textPointer=true,press=1});
            Need(cat.y<baseY-20 && guide.Alpha==255 && !guide.Audible,"default text clearance");
            guide.Policy=ClassicFollow.HideOnText;
            tick(new FrameInput{textPointer=true});Need(guide.Alpha==0,"opt-in text hide");
            guide.Policy=ClassicFollow.ShowOnText;
            tick(new FrameInput{textPointer=true});Need(guide.Alpha==255 && guide.Audible,"show over text");
            guide.Policy=0;
            for(int n=0;n<24;n++)tick(new FrameInput{leftHeld=true,press=n==0?1:0});
            for(int n=0;n<30;n++){tick(new FrameInput());Need(cat.hit==0,"long press became a tap");}
            tick(new FrameInput{menu=true});Need(!guide.Audible && guide.Alpha==255,"menu");
            tick(new FrameInput{precision=true});Need(!guide.Audible && guide.Alpha==255,"crosshair");
            guide.Policy=ClassicFollow.HideOnText;
            role.Spot=Partner.Smart;
            tick(new FrameInput{textPointer=true});Need(guide.Alpha==255,"leaked policy");
        }

        public static void Run()
        {
            foreach(int hz in new[]{30,60,120,144})
                for(int size=0;size<3;size++)
                foreach(float dpi in new[]{1f,1.25f,2f})
                {
                    Follow(hz,size,dpi,0,0);Strike(hz,size,dpi);
                    Follow(hz,size,dpi,1,0);Follow(hz,size,dpi,2,25);
                    Follow(hz,size,dpi,2,40);Follow(hz,size,dpi,3,0);
                }
            for(int id=1;id<Cat.CoatCount;id++)Follow(60,1,1,0,id);
            Shake(false);Shake(true);Guard();
            Console.WriteLine("PASS  Classic: {0} samples, max attachment drift {1:F4}px, {2} impacts, max projected error {3:F3} model units",points,maxGap,impacts,maxError);
        }
    }
}
