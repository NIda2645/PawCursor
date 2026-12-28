using System;
using System.Drawing;

namespace Pocket
{
    // A single set of flags is shared by all hosts. Zero is the migration
    // default: let selections pass, keep text legible and mark exact clicks.
    internal sealed class ClassicFollow
    {
        public const int AllowDrag=1, ShowOnText=2, HideOnText=4, NoMark=8;
        public static int Sanitize(int flags)
        {
            return flags<0 || flags>15 || (flags&6)==6 ? 0 : flags;
        }

        Vec pressAt, parked, click;
        bool pressed, holding, left, below;
        double held, textTime, wheelTime, ink;
        public bool Protected { get; private set; }
        public bool Hidden { get; private set; }
        public bool Near { get; private set; }
        public double Side { get { return left?-1:1; } }
        public Vec Anchor { get; private set; }

        public void Begin(ref FrameInput f,Vec cursor,RectangleF work,double dpi,int policy)
        {
            if(f.reset)
            {
                pressed=holding=left=below=false;
                held=textTime=wheelTime=ink=0;
            }
            double dt=MathEx.Clamp(f.dt,.001,.1);
            ink=Math.Max(0,ink-dt);
            wheelTime=Math.Max(0,wheelTime-dt);
            bool guard=(policy&AllowDrag)==0;
            bool edit=f.textPointer;
            // Only a caret on this line counts. A background editor may
            // continue to own the caret while the pointer is on its toolbar.
            if(!f.caret.IsEmpty)
            {
                RectangleF r=f.caret;
                r.Inflate((float)(18*dpi),(float)(3*dpi));
                edit|=r.Contains((float)cursor.X,(float)cursor.Y);
            }
            textTime=edit?.10:(f.press!=0?0:Math.Max(0,textTime-dt));
            bool text=textTime>0 && (policy&ShowOnText)==0;
            Hidden=text && (policy&HideOnText)!=0;
            if(guard)
            {
                if((f.press&1)!=0 && f.leftHeld)
                {
                    pressAt=cursor; pressed=true; held=0;
                    f.press&=~1;
                }
                if(pressed)
                {
                    held+=dt;
                    if((cursor-pressAt).Length>5*dpi || held>.22 || (f.press&6)!=0)pressed=false;
                }
            }
            else pressed=false;
            bool selecting=guard && (f.dragging || f.grab || f.precision || f.menu ||
                (f.leftHeld && !pressed));
            Protected=selecting || text || f.noPointer;
            if(Protected || f.reduced)
            {
                pressed=false;
                f.press=f.scroll=f.volume=0;
                f.grab=false;
                ink=0;
            }
            else if(guard)
            {
                // Preserve down/up within the same frame. A drag ending or
                // a long press must never turn into a slap on mouse-up.
                if(!f.leftHeld && pressed){f.press|=1;pressed=false;}
                if(f.scroll!=0)
                {
                    pressed=false;
                    if(wheelTime>0 || f.press!=0 || f.leftHeld)f.scroll=0;
                    wheelTime=.4;
                }
            }
            if(f.press!=0 && (policy&NoMark)==0){click=cursor;ink=.235;}
            if((policy&NoMark)!=0)ink=0;
            // Freeze the reference point for the whole drag, rather than
            // chasing the selection. Release is synchronous, with no tail.
            bool keep=selecting || f.noPointer;
            if(!holding || !keep)parked=cursor;
            holding=keep;
            Anchor=keep?parked:cursor;
            Near=!Protected;
            // Hysteresis only at the outer edges. Crossing the middle of a
            // display or reversing course never flips a companion.
            double u=Math.Max(.25,f.unit);
            double margin=Math.Min(99*u,work.Width*.42);
            if(Anchor.X>work.Right-margin)left=true;
            else if(Anchor.X<work.Right-margin-35*u || Anchor.X<work.Left+margin)left=false;
            if(Anchor.Y<work.Top+124*u)below=true;
            else if(Anchor.Y>work.Top+147*u)below=false;
        }

        public Vec Foot(double u,double reach,RectangleF work)
        {
            // The pointer lies at the contact pad on the projected ground.
            double step=reach*Math.Sqrt(.5);
            double x=Anchor.X+Side*step*u;
            double y=Anchor.Y-step*Axes.Below*u;
            if(!Near)y=Anchor.Y+(below?120:-39)*u;
            return new Vec(Fit(x,work.Left+62*u,work.Right-62*u),
                Fit(y,work.Top+83*u,work.Bottom-16*u));
        }
        static double Fit(double a,double lo,double hi)
        {
            return lo>hi?(lo+hi)*.5:MathEx.Clamp(a,lo,hi);
        }
        public Vec FigureCenter(Partner role,double u)
        {
            double half=Wardrobe.Height(role.ArtId)*.5;
            double h=role.Group?53:half;
            return Anchor+new Vec(role.Group || role.Duo?0:Side*39*u,
                (Near?-h-12:below?h+36:-h-39)*u);
        }
        // Draw into the existing click-through surface. Never replace the
        // OS cursor, intercept input or create a second topmost window.
        public void Paint(Graphics g,double x,double y,double dpi)
        {
            if(ink<=0 || Hidden)return;
            float r=(float)(Math.Max(1,dpi)*4.25);
            float cx=(float)(click.X-x),cy=(float)(click.Y-y);
            if(cx < -r-4 || cy < -r-4)return;
            int alpha=(int)(230*Math.Min(1,ink/.055));
            using(var edge=new Pen(Color.FromArgb(alpha,24,27,39),(float)(3*dpi)))
            using(var light=new Pen(Color.FromArgb(alpha,255,255,255),(float)(1.45*dpi)))
            {
                g.DrawEllipse(edge,cx-r,cy-r,2*r,2*r);
                g.DrawEllipse(light,cx-r,cy-r,2*r,2*r);
            }
        }
    }
}
