#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

// A brief, non-activating invitation. The ledger was already written by
// the host. A blocked, dismissed or timed-out notification never costs a pack.
internal sealed class CompanionDrop : Form
{
    const int W=268,H=110;
    long start;
    readonly Rectangle target;
    readonly Point origin;
    readonly string pet;
    readonly int dayCount;
    readonly float zoom;
    readonly bool still;
    readonly Action<bool> accept;
    int hot=-1,pressed=-1;
    bool entered,closed,delivered,flipped;
    float BagX {get{return flipped?W-39:39;}}
    int TextOffset {get{return flipped?-59:0;}}
    internal PointF Aim(PointF from){
        flipped=from.X>target.Left+target.Width*.5;
        return new PointF(target.X+BagX*zoom,target.Y+53*zoom);
    }
    internal Rectangle Target {get{return target;}}
#if !PAW_PORTABLE
    internal void Land(long t,bool exclude){
        PrepareLanding(t);
        Present(exclude);
    }
#endif
    internal void PrepareLanding(long t){delivered=true;start=t;}
    internal static Rectangle Place(Rectangle work,Point p,Rectangle animal,float scale){
        int width=(int)Math.Ceiling(W*scale),height=(int)Math.Ceiling(H*scale);
        int pad=(int)Math.Ceiling(10*scale),gap=(int)Math.Ceiling(32*scale);
        work.Inflate(-pad,-pad);
        if(work.Width<width||work.Height<height)return Rectangle.Empty;
        var safe=new Rectangle(p.X-gap,p.Y-gap,2*gap+1,2*gap+1);
        Rectangle best=Rectangle.Empty;double score=double.MaxValue;
        // Use the visible animal footprint. Search close shoulders first,
        // then slide past the pet at a monitor edge instead of covering it.
        var footprint=animal;
        if(!footprint.IsEmpty)footprint.Inflate(pad,pad);
        int edge=gap+3;
        int[] xs={p.X+edge,p.X-edge-width,p.X-width/2,footprint.Right,footprint.Left-width};
        int[] ys={p.Y-height/2,p.Y+edge,p.Y-height-edge,footprint.Top-height,footprint.Bottom};
        for(int i=0;i<(footprint.IsEmpty?3:5);i++)for(int j=0;j<(footprint.IsEmpty?3:5);j++){
            int x=Math.Min(work.Right-width,Math.Max(work.Left,xs[i]));
            int y=Math.Min(work.Bottom-height,Math.Max(work.Top,ys[j]));
            var r=new Rectangle(x,y,width,height);
            if(r.IntersectsWith(safe))continue;
            var overlap=Rectangle.Intersect(r,footprint);
            double dx=Math.Max(0,Math.Max(x-p.X,p.X-r.Right)),dy=Math.Max(0,Math.Max(y-p.Y,p.Y-r.Bottom));
            double cost=dx*dx+dy*dy+80.0*overlap.Width*overlap.Height+(i*3+j)*.01;
            if(cost<score){score=cost;best=r;}
        }
        return best;
    }
    internal static CompanionDrop TryCreate(Rectangle work,Point cursor,Rectangle pet,string name,int today,long t,float factor,bool reduced,Action<bool> accept){
        float scale=Math.Max(1,Math.Min(4,factor));
        Rectangle r=Place(work,cursor,pet,scale);
        if(r.IsEmpty)return null;
        int sx=r.Left>cursor.X?-1:r.Right<cursor.X?1:0;
        int sy=r.Top>cursor.Y?-1:r.Bottom<cursor.Y?1:0;
        var pt=new Point(r.Left+(int)(17*sx*scale),r.Top+(int)(14*sy*scale));
        return new CompanionDrop(r,pt,scale,name,today,t,reduced,accept);
    }
    CompanionDrop(Rectangle r,Point pt,float scale,string name,int today,long t,bool reduced,Action<bool> onClick){
        start=t;target=r;origin=pt;zoom=scale;pet=name;dayCount=today;accept=onClick;still=reduced;
#if !PAW_PORTABLE
        FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
        ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;
#endif
        Text="PawCursor · 陪伴卡包";BackColor=Color.FromArgb(255,250,242);
        Bounds=r;
#if !PAW_PORTABLE
        using(var path=Rounded(0,0,r.Width,r.Height,18*zoom))Region=new Region(path);
#endif
    }
#if !PAW_PORTABLE
    protected override bool ShowWithoutActivation {get{return true;}}
    protected override CreateParams CreateParams {get{
        var p=base.CreateParams;p.ExStyle|=0x08000000|0x80;return p;
    }}
    protected override void WndProc(ref Message m){
        if(m.Msg==0x21){m.Result=(IntPtr)3;return;}
        base.WndProc(ref m);
    }
    internal void Present(bool exclude){
        if(exclude&&!Pocket.Native.CaptureExclusion(Handle,true)){closed=true;return;}
        Step(start);Show();
    }
#endif
    internal bool Finished(long t){return closed||IsDisposed||t-start>=8200;}
    internal void Step(long t){
        if(closed||IsDisposed)return;
        long age=t-start;
        if(!entered){
            float u=still?1:Math.Min(1,Math.Max(0,(t-start)/(delivered?155f:290f)));
            float b=(1-u)*(1-u);
            if(!delivered)Location=new Point(target.X+(int)((origin.X-target.X)*b),
                target.Y+(int)((origin.Y-target.Y)*b-7*zoom*Math.Sin(u*Math.PI)));
            if(!still)Opacity=delivered?.8+.2*u:.56+.44*u;
            entered=u>=1;
        }
        if(!still&&age>=7920)Opacity=Math.Max(.01,(8200-age)/280d);
    }
    int Hit(Point p){
        float x=p.X/zoom-TextOffset,y=p.Y/zoom;
        if(!entered||closed||y<57||y>=94)return -1;
        return x>=76&&x<160?1:x>=167&&x<251?0:-1;
    }
    protected override void OnMouseMove(MouseEventArgs e){
        base.OnMouseMove(e);int n=Hit(e.Location);if(n==hot)return;
        hot=n;Cursor=n>=0?Cursors.Hand:Cursors.Default;Invalidate();
    }
    protected override void OnMouseLeave(EventArgs e){
        base.OnMouseLeave(e);hot=-1;Invalidate();
    }
    protected override void OnMouseDown(MouseEventArgs e){
        base.OnMouseDown(e);pressed=e.Button==MouseButtons.Left?Hit(e.Location):-1;
    }
    protected override void OnMouseUp(MouseEventArgs e){
        base.OnMouseUp(e);int n=pressed;pressed=-1;
        if(n>=0&&e.Button==MouseButtons.Left&&Hit(e.Location)==n){closed=true;accept(n==1);}
    }
    internal static GraphicsPath Rounded(float x,float y,float w,float h,float r){
        var path=new GraphicsPath();float d=r*2;
        path.AddArc(x,y,d,d,180,90);path.AddArc(x+w-d,y,d,d,270,90);
        path.AddArc(x+w-d,y+h-d,d,d,0,90);path.AddArc(x,y+h-d,d,d,90,90);path.CloseFigure();return path;
    }
    protected override void OnPaint(PaintEventArgs e){
        PaintPanel(e.Graphics);
    }
    internal void PaintPanel(Graphics g){
        g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(zoom,zoom);
        using(var line=new Pen(Color.FromArgb(219,194,163),1.4f))
        using(var outline=Rounded(.75f,.75f,W-1.5f,H-1.5f,17.5f))g.DrawPath(line,outline);
        GiftInk.Packet(g,BagX,53,44,-9,1,0);
        GiftInk.Glint(g,BagX+20,22,4.6f,0xffb422,1);
        GiftInk.Glint(g,BagX-21,80,3.5f,0xff9536,.86);
        g.TranslateTransform(TextOffset,0);
        using(var title=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var small=new Font("Microsoft YaHei UI",12,GraphicsUnit.Pixel))
        using(var btn=new Font("Microsoft YaHei UI",13,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var dark=new SolidBrush(Color.FromArgb(57,46,40)))
        using(var grey=new SolidBrush(Color.FromArgb(127,103,82)))
        using(var fmt=new StringFormat{LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap}){
            g.DrawString(pet+" 给你带了一包",title,dark,new RectangleF(74,10,185,25),fmt);
            g.DrawString("今日第 "+dayCount+" 包 · 已收进卡册",small,grey,new RectangleF(75,33,185,20),fmt);
            fmt.Alignment=StringAlignment.Center;
            for(int j=0;j<2;j++){
                float left=j==1?76:167;
                Color c=j==1?(hot==j?Color.FromArgb(128,59,31):Color.FromArgb(167,76,35)):
                  (hot==j?Color.FromArgb(236,217,191):Color.FromArgb(245,234,219));
                using(var chip=Rounded(left,57,84,37,18))
                using(var b=new SolidBrush(c))g.FillPath(b,chip);
                g.DrawString(j==1?"现在拆":"先收好",btn,j==1?Brushes.White:dark,new RectangleF(left,57,84,37),fmt);
            }
        }
    }
}
#endif
