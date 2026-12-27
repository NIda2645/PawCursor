using System;
using System.Drawing;

namespace Pocket
{
    // Deterministic, device-free checks for the same animation that is
    // painted by the Studio and the desktop overlay.
    internal static class PandaChecks
    {
        static FrameInput Frame(int i,int hz)
        {
            return new FrameInput{time=1+i/(double)hz,dt=1.0/hz,animal=Cat.RedPanda,
                x=550,y=420,width=1280,height=852,unit=1.16,reset=i==0,demo=""};
        }

        static void Require(bool ok,string why,int hz,int i)
        {
            if(!ok)throw new Exception("Red panda "+why+" at "+hz+" Hz, frame "+i);
        }

        static void Studio(Cat model,int hz,bool seated)
        {
            Kitten k=new Kitten();
            bool hug=false,peek=false,snug=false;
            int start=seated?hz*3:hz;
            V root=new V();
            double yaw=0;
            for(int i=0;i<start+hz*3;i++)
            {
                var f=Frame(i,hz);
                int j=i-start;
                if(j==0)f.demo="purr360";
                k.Step(f);
                if(j<0)continue;
                Posture p=k.pose;
                if(j==0){root=k.path.center;yaw=k.path.yaw;}
                if(seated && j<hz*2)
                    Require(Math.Abs(k.path.yaw-yaw)<.001 && p.hips.y<18,"seated pivot",hz,j);
                Require(model.PandaClear(p),"paw/face or tail/floor",hz,j);
                if(p.cradle.z>.98)
                {
                    hug=true;
                    Require((k.path.center-root).Length<.001 && p.bl.y<.2 && p.br.y<.2,"sliding",hz,j);
                    Require(model.BrushInReach(),"missing grip",hz,j);
                    if(p.happy>.9)snug=true;
                    if(snug && p.open>.8 && p.happy<.2 && Math.Abs(p.look.z)>.19)peek=true;
                }
                if(j>=hz*2.68)Require(k.state=="sit","bounced out of seat",hz,j);
            }
            Require(hug&&peek&&snug,"incomplete hug",hz,start);
        }

        static void Desktop(int hz,int mode,int size)
        {
            Partner role=Partner.New(Partner.Cat,Cat.RedPanda);
            role.Spot=mode;role.Size=size;
            var guide=new DesktopGuide();
            var k=new Kitten();
            bool gathered=false, walking=false;
            int hits=0;
            for(int i=0;i<hz*9;i++)
            {
                var f=Frame(i,hz);
                f.unit=role.CatScale;
                double t=i/(double)hz;
                f.x=780-254*Ease.Ramp(t,.25,1.83);
                if(t>=4 && t<5.15)f.x+=41*Math.Sin((t-4)*Math.PI*4);
                if(t>=5.15)f.x+=41*Math.Sin(1.15*Math.PI*4);
                if(i==8*hz)f.press=1;
                guide.Cat(k,role,new RectangleF(0,0,1280,852),1,f);
                if(k.state=="walk" || k.state=="run")walking=true;
                if(k.state=="purr360" && k.pose.cradle.z>.95)gathered=true;
                if(k.hit!=0)hits++;
            }
            Require(walking&&gathered&&hits==1,"follow/shake/click mode="+mode+" size="+size,hz,0);
        }

        static void Interrupt(Cat model,int hz,int input,double delay)
        {
            var k=new Kitten();
            int hits=0,trigger=hz+(int)Math.Round(delay*hz);
            bool rolled=false;
            for(int i=0;i<=trigger+hz;i++)
            {
                var f=Frame(i,hz);
                if(i==hz)f.demo="purr360";
                if(i==trigger)
                {
                    if(input==0)f.scroll=120;
                    else f.press=input;
                }
                k.Step(f);
                if(i<trigger)continue;
                if(k.hit!=0)
                {
                    hits++;
                    Require(k.hit==input && i-trigger<=Math.Ceiling(.23*hz),"late hit",hz,i);
                }
                if(k.state=="roll")rolled=true;
                Require(model.PandaClear(k.pose),"interrupted input="+input+" delay="+delay,hz,i);
            }
            Require(input==0?rolled:hits==1,"lost interrupt",hz,trigger);
        }

        public static void Run()
        {
            using(var model=new Cat(2))
            foreach(int hz in new[]{20,30,60,120})
            {
                Studio(model,hz,false);
                Studio(model,hz,true);
                foreach(int mode in new[]{Partner.Smart,Partner.Playful})
                    for(int size=0;size<3;size++)Desktop(hz,mode,size);
                foreach(double when in new[]{.15,.42,.74,1.12,1.53,1.92,2.28,2.46})
                    for(int key=0;key<=3;key++)Interrupt(model,hz,key,when);
            }
            Console.WriteLine("PASS  red panda: 4 rates, 3 sizes, both follow modes, planted hug and 128 interruptions");
        }
    }
}

internal sealed partial class Cat
{
    internal bool PandaClear(Posture pose)
    {
        coat=RedPanda;
        if(!PawsClear(pose,false))return false;
        if(Math.Abs(pose.cradle.x)>.01)
            for(int j=0;j<=Segments;j++)
                if(tail[j].Dot(Axes.Camera.up)<plumeRadius[j]+pose.offset.y-.01)return false;
        return true;
    }
    internal bool BrushInReach()
    {
        for(int i=0;i<2;i++)
        {
            double gap=100;
            for(int j=Segments/2;j<=Segments;j++)
            {
                V d=pawCenters[i]-tail[j];
                double pad=Extent(Posture.PawRadii,pawAxes[i].Inverse(d.Unit(V.Y)));
                gap=Math.Min(gap,d.Length-plumeRadius[j]-pad);
            }
            // The outer coat compresses a little without losing the wrist.
            if(gap>1.6 || gap< -2.1 || pawCenters[i].y>tail[Segments-5].y+6)return false;
        }
        return true;
    }
}
