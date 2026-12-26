using System;
using System.Drawing;

namespace Pocket
{
    // All desktop hosts steer the existing walkers and jumpers. Changing an
    // input mode must never respawn, blank, or fade a visible character.
    internal sealed class DesktopGuide
    {
        Vec previous, anchor, goal, pointer;
        RectangleF caret;
        bool started, above, smart, quiet, unavailable, protective, touching;
        double dt, scale, speed, settled, slow, pause, pressure, sinceMove, menuTime;
        double approach, contact;
        public byte Alpha { get { return 255; } }
        public bool Audible { get; private set; }

        static double Fit(double v, double lo, double hi)
        {
            return lo>hi ? (lo+hi)*.5 : MathEx.Clamp(v,lo,hi);
        }

        void Begin(Partner role, RectangleF work, double dpi, ref FrameInput f)
        {
            scale=Math.Max(.25,dpi);
            dt=MathEx.Clamp(f.dt,.001,.1);
            unavailable=f.noPointer;
            pointer=unavailable && started && !f.reset ? previous : new Vec(f.x,f.y);
            caret=f.caret;
            if(!started || f.reset)
            {
                started=f.reset=true;
                previous=anchor=pointer;
                above=true;
                pause=pressure=slow=settled=sinceMove=menuTime=approach=contact=0;
            }
            speed=(pointer-previous).Length/(dt*scale);
            previous=pointer;
            sinceMove+=dt;
            settled=speed<5 ? settled+dt : 0;
            smart=!role.Fixed && (role.Spot==Partner.Smart || f.reduced);
            quiet=smart || role.Fixed;
            // During work, finish the current step but do not chase the end
            // of a selection, animate a wheel burst or move with a menu.
            pause=Math.Max(0,pause-dt);
            menuTime=Math.Max(0,menuTime-dt);
            if(f.menu || (f.press&2)!=0)menuTime=f.menu?.35:1.8;
            if(f.dragging || f.grab || f.precision)pause=.42;
            if(f.scroll!=0)pause=Math.Max(pause,.32);
            protective=unavailable || (quiet && (pause>0 || menuTime>0));
            bool canTouch=!protective && !f.reduced && !f.reset && f.press==0 && f.scroll==0;
            slow=canTouch && speed<460 ? slow+dt : 0;
            touching=slow>.095 && settled<.15;
            if(!canTouch || speed>550)approach=contact=0;
            else
            {
                approach=Math.Max(0,approach-dt);
                contact=Math.Max(0,contact-dt);
            }
            if(quiet || unavailable)
            {
                f.press=f.scroll=f.volume=0;
                f.grab=false;
            }
            if(role.Kind==Partner.Cat && f.press>2)f.press=3;
            Audible=!protective && !f.reduced;
        }

        // Reserve a short approach to a resting companion. Someone trying to
        // scratch its head must be able to reach it before it walks away.
        bool Stroke(Vec foot, double unit, bool resting)
        {
            if(!touching || (!resting && contact<=0))return false;
            Vec delta=pointer-(foot-new Vec(0,44*unit));
            if(delta.Length<136*unit+34*scale && speed>2)approach=.26;
            if(Math.Abs(delta.X)>53*unit || Math.Abs(delta.Y)>58*unit)return false;
            contact=.44;
            return true;
        }

        bool CoversCaret(double left,double top,double right,double bottom)
        {
            return caret.Height>0 && right>caret.Left-212*scale && left<caret.Right+156*scale &&
                   bottom>caret.Top-22*scale && top<caret.Bottom+84*scale;
        }

        bool Blocked(Vec foot,double halfWidth,double height,double bottom)
        {
            if(CoversCaret(foot.X-halfWidth,foot.Y-height,foot.X+halfWidth,foot.Y+bottom))return true;
            if(unavailable)return false;
            double x=(Math.Abs(foot.X-pointer.X)-halfWidth)/scale;
            double y=(Math.Max(foot.Y-pointer.Y-height,pointer.Y-foot.Y-bottom))/scale;
            return (x<242 && y<22) || (x<143 && y<66) ||
                (menuTime>0 && x<235 && foot.Y+bottom>pointer.Y && foot.Y-height<pointer.Y+214*scale);
        }

        Vec Destination(Partner role, RectangleF work, double unit, bool reset, bool reduced)
        {
            double drift=(pointer-anchor).Length/scale;
            // Work inside a generous dead zone. A fly-by or a tiny selection
            // should move only the eyes. Relocate once if a target stays covered.
            bool yieldSpace=pressure>.14 && sinceMove>.36;
            if(!reset)
            {
                if(approach>0 || contact>0)return goal;
                if(!yieldSpace)
                {
                    if(protective || sinceMove<.10)return goal;
                    if(reduced && (settled<.30 || drift<320))return goal;
                    if(drift<128 || (drift<245 && settled<.12))return goal;
                }
            }

            bool cat=role.Kind==Partner.Cat, pair=role.Duo;
            double h=cat?133:pair?138:role.Group?116:Wardrobe.Height(role.ArtId)+34;
            double rawWidth=cat?128:pair?146:role.Group?198:Wardrobe.Width(role.ArtId)*.5+13;
            double half=rawWidth*unit;
            double top=work.Top+h*unit, bottom=work.Bottom-(cat?55:pair?30:28)*unit;
            double pad=105*scale;
            double high=pointer.Y-pad-(cat?52:pair?24:role.Group?26:17)*unit;
            double low=pointer.Y+pad+h*unit;
            double x=Fit(pointer.X+(cat?-44:0)*unit,work.Left+half,work.Right-half);
            double highY=Fit(high,top,bottom), lowY=Fit(low,top,bottom);
            // Prefer the same side on successive moves. If it no longer
            // fits, pick the closer safe berth without crossing back and forth.
            double a=Math.Max(0,top-high), b=Math.Max(0,low-bottom);
            double tail=(cat?48:27)*unit;
            if(CoversCaret(x-half,highY-h*unit,x+half,highY+tail))a+=330*scale;
            if(CoversCaret(x-half,lowY-h*unit,x+half,lowY+tail))b+=330*scale;
            if(menuTime>0)b+=145*scale;
            // Common menus open below the click. Prefer the upper berth
            // on first placement, even near the right-hand screen edge.
            if(reset && a>0 && b==0)above=false;
            if(a+20*scale<b)above=true;
            if(b+20*scale<a)above=false;
            double y=above?highY:lowY;

            // On a shallow monitor, beside a menu, or near a large IME caret,
            // there may be no vertical berth. Use available horizontal space.
            if(Math.Min(a,b)>42*scale)
            {
                double gap=half+268*scale;
                double xl=pointer.X-gap, xr=pointer.X+gap;
                bool left=xl>=work.Left+half, right=xr<=work.Right-half;
                if(left || right)
                {
                    x=left && (!right || (!reset && goal.X<pointer.X))?xl:xr;
                    y=Fit(pointer.Y+39*unit,top,bottom);
                    if(caret.Height>0 && CoversCaret(x-half,y-h*unit,x+half,y+tail))
                    {
                        if(left && right)x=x==xl?xr:xl;
                        else y=above?highY:lowY;
                    }
                }
            }

            // The duet's virtual handle is at its centre. Both characters
            // continue to use their own contact, braking and landing solvers.
            if(pair)y-=44*unit;
            Vec next=new Vec(x,y);
            if(!reset && (next-goal).Length<17*scale)return goal;
            anchor=pointer;
            pressure=sinceMove=0;
            return goal=next;
        }

        void End(bool blocked)
        {
            pressure=smart && blocked && approach<=0 && contact<=0 ? pressure+dt : 0;
        }

        public void Cat(Kitten kitten,Partner role,RectangleF work,float dpi,FrameInput f)
        {
            Begin(role,work,dpi,ref f);
            double u=f.unit;
            Vec oldFoot=new Vec(work.Left+kitten.x,work.Top+kitten.y);
            bool resting=kitten.state=="sit" || kitten.state=="idle" || kitten.state=="pet" ||
                kitten.state=="sleep" || kitten.state=="lieDown";
            bool pet=Stroke(oldFoot,u,resting);
            Vec target=pointer;
            if(role.Fixed)
            {
                Vec pos=role.Station(work);
                double cx=Fit(pos.X,work.Left+93*u,work.Right-93*u);
                double cy=Fit(pos.Y+42*u,work.Top+112*u,work.Bottom-27*u);
                V face=Pursuit.Forward(-Math.PI/4)*Pursuit.Radius;
                target=new Vec(cx+face.x*u,cy+face.z*u*Axes.Below);
            }
            else if(smart)target=Destination(role,work,u,f.reset,f.reduced);
            f.guided=quiet;
            f.anchored=role.Fixed;
            f.allowPet=pet;
            f.pointerSpeed=speed*scale/u;
            f.gazeX=pointer.X-work.Left;
            f.gazeY=pointer.Y-work.Top;
            f.width=work.Width;f.height=work.Height;
            f.x=target.X-work.Left;f.y=target.Y-work.Top;
            kitten.Step(f);
            Vec foot=new Vec(work.Left+kitten.x,work.Top+kitten.y);
            double rise=Math.Max(0,kitten.pose.offset.y)*u;
            End(Blocked(foot,83*u,103*u+rise,19*u));
        }

        public void Cast(Companions cast,Partner role,RectangleF work,float dpi,FrameInput f)
        {
            Begin(role,work,dpi,ref f);
            if(f.reset)cast.Start(role,work,dpi,pointer,false);
            double u=cast.Unit;
            Scene actors=cast.Actors;
            actors.TravelLimit(smart?(f.reduced?875:1290)*scale:0);
            bool pet=false;
            if(touching)
                for(int i=0;i<actors.Count;i++)pet|=Stroke(actors.Actor(i).Foot,u,actors.Still);
            Vec target=smart?Destination(role,work,u,f.reset,f.reduced):pointer;
            if(smart && f.reset)
            {
                if(role.Duo)cast.Duet.Pin(target);
                else actors.Pin(target-new Vec(0,(Wardrobe.Height(role.ArtId)*.5)*u));
            }
            if(f.press!=0 || f.scroll!=0)cast.React(f.press,f.scroll,pointer);
            cast.Advance(dt,pointer,target,smart || !protective,smart,!protective && (!quiet || pet));
            bool risk=role.Duo && Blocked(cast.Duet.CatFoot,83*u,103*u,19*u);
            for(int i=0;i<actors.Count;i++)
            {
                Frame frame=actors.Actor(i).Read();
                int id=actors.Model(i);
                double h=Wardrobe.Height(id)*frame.ScaleY;
                double w=Wardrobe.Width(id)*frame.ScaleX*.5;
                risk|=Blocked(frame.Foot,(w+8)*u,(h+frame.Height+8)*u,10*u);
            }
            End(risk);
        }
    }
}
