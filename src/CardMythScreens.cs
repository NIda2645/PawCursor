#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Pocket;

// One coordinate frame keeps steps and swats continuous through a shared
// monitor edge. Only the overlapping strip is usable on staggered screens.
internal sealed class CardMonitorMap
{
    internal readonly Rectangle World;
    internal bool Staggered {get{return rooms.Count>1;}}
    internal bool HasBend {get{return !verticalBand.IsEmpty;}}
    internal bool PlainLayout {get{return !Staggered||!first.IsEmpty||HasBend;}}
    // On a plain coat even the conservative pose bounds are unnecessary
    // when the whole render surface is inside one safe region. Leave room
    // for Pass to start easing before a staggered seam is reached.
    internal bool InsideBand(Rectangle box){
        if(HasBend)return verticalBand.Contains(box)||horizontalBand.Contains(box);
        if(first.IsEmpty)return false;
        if(first.Right==second.Left||second.Right==first.Left)box.Inflate(box.Width/2,0);
        else box.Inflate(0,box.Height/2);
        return first.Contains(box)||second.Contains(box);
    }
    readonly List<Rectangle> rooms=new List<Rectangle>();
    readonly Rectangle first,second,verticalBand,horizontalBand;
    internal CardMonitorMap(Rectangle work,Rectangle[] screens){
        World=work;rooms.Add(work);
        for(int i=0;i<rooms.Count;i++)foreach(Rectangle screen in screens){
            if(rooms.Contains(screen)||Bridge(rooms[i],screen).IsEmpty)continue;
            rooms.Add(screen);World=Rectangle.Union(World,screen);
        }
        if(rooms.Count==2){
            first=rooms[0];second=rooms[1];
            first.Offset(-World.Left,-World.Top);second.Offset(-World.Left,-World.Top);
        }
        // Pairwise strips also join to a single usable rectangle for a
        // grid. A taskbar or a physical gap never counts as a shared edge.
        for(int i=0;i<rooms.Count;i++)for(int j=0;j<i;j++){
            Rectangle r=Bridge(rooms[i],rooms[j]);
            if(r.IsEmpty||rooms.Contains(r))continue;
            if(r==World){rooms.Clear();return;}
            rooms.Add(r);
        }
        for(int i=0;i<rooms.Count;i++){
            Rectangle r=rooms[i];r.Offset(-World.Left,-World.Top);rooms[i]=r;
        }
        // A three-panel L has one vertical and one horizontal full-length
        // strip. Use them only when their union covers exactly this layout.
        if(rooms.Count>=3&&first.IsEmpty){
            Rectangle v=Rectangle.Empty,h=Rectangle.Empty;
            foreach(Rectangle r in rooms){
                if(r.Height==World.Height&&(r.Left==0||r.Right==World.Width)&&r.Width>v.Width)v=r;
                if(r.Width==World.Width&&(r.Top==0||r.Bottom==World.Height)&&r.Height>h.Height)h=r;
            }
            if(v.IsEmpty||h.IsEmpty)return;
            foreach(Rectangle r in rooms)if(!v.Contains(r)&&!h.Contains(r))return;
            verticalBand=v;horizontalBand=h;
        }
    }
    static Rectangle Bridge(Rectangle a,Rectangle b){
        if(a.Right==b.Left||b.Right==a.Left){
            int t=Math.Max(a.Top,b.Top),d=Math.Min(a.Bottom,b.Bottom);
            if(t<d)return Rectangle.FromLTRB(Math.Min(a.Left,b.Left),t,Math.Max(a.Right,b.Right),d);
        }
        if(a.Bottom==b.Top||b.Bottom==a.Top){
            int l=Math.Max(a.Left,b.Left),r=Math.Min(a.Right,b.Right);
            if(l<r)return Rectangle.FromLTRB(l,Math.Min(a.Top,b.Top),r,Math.Max(a.Bottom,b.Bottom));
        }
        return Rectangle.Empty;
    }
    static Rectangle Flip(Rectangle r){return new Rectangle(r.Y,r.X,r.Height,r.Width);}
    // Settle into the common band before the leading edge reaches the
    // corner. Choosing a different nearest rectangle there would jump
    // sideways when the two possible corrections cross in magnitude.
    static Rectangle Pass(Rectangle a,Rectangle b,Rectangle box,Point cursor){
        if(a.Left>b.Left){Rectangle c=b;b=a;a=c;}
        int lo=Math.Max(a.Top,b.Top),hi=Math.Min(a.Bottom,b.Bottom);
        if(hi-lo<box.Height)return Rectangle.Empty;
        double span=Math.Max(box.Height,box.Width);
        double outside=Math.Max(lo-cursor.Y,cursor.Y-hi);
        Rectangle active=cursor.X<a.Right?a:b;
        // Above or below the shared edge the cursor cannot cross. Close
        // the passage horizontally before relaxing its vertical limits,
        // so a tall display's exposed corner remains usable.
        if(outside>1.45*span)return active;
        int left=a.Left,right=b.Right;
        if(outside>0){
            int reach=(int)Math.Ceiling(1.4*span*Ease.Ramp(outside,.65*span,0));
            if(active==a)right=Math.Min(right,a.Right+reach);
            else left=Math.Max(left,b.Left-reach);
            double open=Ease.Ramp(outside,.65*span,1.45*span);
            lo=(int)Math.Ceiling(Ease.Mix(lo,active.Top,open));
            hi=(int)Math.Floor(Ease.Mix(hi,active.Bottom,open));
        }
        int d=Math.Max(a.Right-box.Right,box.Left-b.Left);
        if(d>0){
            Rectangle near=box.Right<=a.Right?a:b;
            double w=Ease.Ramp(d,0,span*1.35);
            lo=(int)Math.Ceiling(Ease.Mix(lo,near.Top,w));
            hi=(int)Math.Floor(Ease.Mix(hi,near.Bottom,w));
        }
        return Rectangle.FromLTRB(left,lo,right,hi);
    }
    internal Rectangle Fit(Rectangle box,Point cursor,Rectangle previous=default(Rectangle)){
        Rectangle best=new Rectangle(Point.Empty,World.Size);
        if(rooms.Count==0)return best;
        if(HasBend&&verticalBand.Width>=box.Width&&horizontalBand.Height>=box.Height)
            return Bend(box);
        cursor.Offset(-World.Left,-World.Top);
        if(!first.IsEmpty){
            Rectangle pass=first.Right==second.Left||second.Right==first.Left?
                Pass(first,second,box,cursor):Flip(Pass(Flip(first),Flip(second),Flip(box),new Point(cursor.Y,cursor.X)));
            if(!pass.IsEmpty)return pass;
            // No continuous path can fit this pose. Base the choice on
            // the pointer, not the moving tail or the transition to sitting.
            // Stay on the same side through a small tremor at the seam.
            if(previous==first||previous==second){
                Rectangle fringe=previous;
                fringe.Inflate(12,12);
                if(fringe.Contains(cursor))return previous;
            }
            return second.Contains(cursor)?second:first;
        }
        double score=double.MaxValue;
        foreach(Rectangle room in rooms){
            if(room.Width<box.Width||room.Height<box.Height)continue;
            double x=Math.Max(room.Left-box.Left,box.Right-room.Right);
            double y=Math.Max(room.Top-box.Top,box.Bottom-room.Bottom);
            // Prefer a fully visible region with spare room, otherwise the
            // smallest translation. The pointer may already be next door.
            double cost=x<=0&&y<=0?Math.Max(x,y):Math.Max(0,x)*Math.Max(0,x)+Math.Max(0,y)*Math.Max(0,y);
            if(cost<score){best=room;score=cost;}
        }
        return best;
    }

    // A nearest-strip switch at a concave corner moves the entire pet by
    // a body width in one frame. Keep the nearer edge as a hard limit, but
    // ease towards the other one too, meeting both when the costs tie.
    Rectangle Bend(Rectangle box){
        Rectangle v=verticalBand,h=horizontalBand;
        int x=v.Left==0?box.Right-v.Right:v.Left-box.Left;
        int y=h.Top==0?box.Bottom-h.Bottom:h.Top-box.Top;
        if(x<=0||y<=0)return x<=y?v:h;
        int near=Math.Min(x,y),far=Math.Max(x,y);
        int extra=(int)Math.Round(near*Ease.Ramp((double)near/far,0,1));
        if(x<=y){
            int top=h.Top==0?0:Math.Max(0,box.Top+extra);
            int bottom=h.Top==0?Math.Min(v.Bottom,box.Bottom-extra):v.Bottom;
            return Rectangle.FromLTRB(v.Left,top,v.Right,bottom);
        }
        int left=v.Left==0?0:Math.Max(0,box.Left+extra);
        int right=v.Left==0?Math.Min(h.Right,box.Right-extra):h.Right;
        return Rectangle.FromLTRB(left,h.Top,right,h.Bottom);
    }
}

partial class DesktopCat
{
    CardMonitorMap cardPanels;
    V cardPointer;
    V SmartTip(double x,double y,float unit){
        return test||cardPointer.z==0?new V():
            new V((cardPointer.x-x)/unit,(cardPointer.y-y)/unit,1);
    }
    Rectangle panelWork,lastCardWorld;
    float panelScale;
    // A resumed window needs a fresh pose even if it reappears on the
    // other side of a shared seam in the same virtual desktop.
    void ForgetCardMonitors(){
        cardPanels=null;
        panelWork=lastCardWorld=Rectangle.Empty;
    }
    // Give a plain companion its own identity only while crossing a shared
    // desktop. A change of companion still requires a fresh pose.
    int PanelActor(int shape){
        return shape!=0||cardPanels==null?shape:-1-DesktopRole.Id;
    }
    CardMonitorMap CurrentCardMap(Rectangle work){
        var screens=Screen.AllScreens;
        if(screens.Length<2)return null;
        var areas=new List<Rectangle>();
        foreach(var s in screens){
            Rectangle r=s.WorkingArea;
            if(r==work)continue;
            uint dx,dy;
            IntPtr m=MonitorFromPoint(new Point(r.Left+r.Width/2,r.Top+r.Height/2),2);
            if(GetDpiForMonitor(m,0,out dx,out dy)==0&&dx/96f==dpi)areas.Add(r);
        }
        var map=new CardMonitorMap(work,areas.ToArray());
        return map.World==work?null:map;
    }
    void CardMonitorSpace(PetLook look,ref Input input,ref FrameInput f){
        if(test)return;
        int key=Cat.CardShapeKey(DesktopRole.Id,look);
        cardPointer=key!=0&&DesktopRole.Spot==Partner.Smart&&!input.noPointer?
            new V(input.pointer.X-area.Left,input.pointer.Y-area.Top,1):new V();
        Rectangle work=area;
        if(DesktopRole.Spot!=Partner.Classic)cardPanels=null;
        else if(monitor!=IntPtr.Zero&&(input.reset||panelWork!=work||count%80==0))
            cardPanels=CurrentCardMap(work);
        // Keep the original monitor choice for irregular groups of three
        // or more panels with no continuous path through their corners.
        if(key==0&&cardPanels!=null&&!cardPanels.PlainLayout)cardPanels=null;
        if(cardPanels!=null)area=cardPanels.World;
        if(!lastCardWorld.IsEmpty&&area!=lastCardWorld&&(cardPanels!=null||lastCardWorld!=panelWork))
            input.reset=f.reset=true;
        else if(cardPanels!=null&&panelWork!=work&&panelScale==dpi&&lastCardWorld==area&&
                previousModel==PanelActor(key)&&previousCardSpot==Partner.Classic)
            input.reset=f.reset=false;
        panelWork=work;panelScale=dpi;lastCardWorld=area;
        f.width=area.Width;f.height=area.Height;
    }
}
#endif
