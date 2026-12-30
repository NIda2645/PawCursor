#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal static partial class CardGestures
{
    static void Patch(Graphics g,int rgb,double alpha,Pen edge,params V[] points)
    {
        PointF[] poly=new PointF[points.Length];
        for(int i=0;i<poly.Length;i++)poly[i]=F(points[i]);
        using(var b=new SolidBrush(Tint(rgb,alpha)))g.FillPolygon(b,poly);
        if(edge!=null)g.DrawPolygon(edge,poly);
    }

    static void BowMarks(Graphics g,View view,double u)
    {
        double bow=NodBeat(u)*view.visible;
        if(bow<.02)return;
        using(var glow=Ink(0xffefad,bow,3.28))
        using(var rim=Ink(0xee653f,bow,1.76))
        for(int s=-1;s<=1;s+=2){
            V at=view.Both+V.X*(s*(14.2+2*bow));
            for(int i=-1;i<=1;i++){
                V dir=new V(s*(1-.22*Math.Abs(i)),i*.63,0);
                V from=at+dir*3.86,to=at+dir*(4.6+6.28*bow);
                g.DrawLine(glow,F(from),F(to));g.DrawLine(rim,F(from),F(to));
            }
        }
    }

    static void ChalkTiles(Graphics g,View view,double u)
    {
        double fade=Reach(u,.039,.152,.886,.959);
        if(fade<.02)return;
        for(int i=1;i<=3;i++){
            double bounce=Beat(u,i==1?.356:i==2?.645:.881,.071);
            int color=i==1?0xed7956:i==2?0x3886c1:0x199e82;
            V at=new V(i==1?-21:i==2?21:0,i==3?17:12,0);
            V x=V.X*10.2,y=V.Y*6.41;
            double a=fade*(.61+.33*bounce);
            using(var rim=Ink(color,a,1.52))
            using(var chalk=Ink(color,a,1.64)){
                Patch(g,0xfff6de,a,rim,at-x-y+V.X*2,at+x-y-V.X*2,at+x+y,at-x+y);
                float px=(float)at.x,py=(float)at.y;
                if(i==1)g.DrawLines(chalk,new[]{new PointF(px-2,py-1.5f),new PointF(px,py-3.3f),new PointF(px,py+3.3f)});
                else if(i==2){
                    g.DrawBezier(chalk,px-2.5f,py-1.4f,px-2.3f,py-6.1f,px+7.4f,py-3.4f,px-2.52f,py+3.05f);
                    g.DrawLine(chalk,px-2.5f,py+3.05f,px+2.8f,py+3.05f);
                }else{
                    g.DrawBezier(chalk,px-2.3f,py-2.8f,px+3,py-4.9f,px+4.3f,py-.8f,px-.82f,py-.17f);
                    g.DrawBezier(chalk,px-.82f,py-.17f,px+4.5f,py-.48f,px+3.1f,py+4.8f,px-2.3f,py+2.78f);
                }
            }
            if(bounce>.05){
                Tick(g,at+new V(12,-7,0),bounce*4,color,a);
                Tick(g,at+new V(-13,-6,0),bounce*3.5,color,a);
            }
        }
    }

    static void Silk(Graphics g,View view,double u)
    {
        double fade=view.visible*Reach(u,.08,.201,.769,.904);
        if(fade<.025)return;
        double turn=RibbonBeat(u);
        V end=view.left+new V(7+4.3*Wave(turn),-11.41+3.8*Wave(turn*2-.16),0);
        using(var shaft=Ink(0x9d4a4a,fade,3.1))g.DrawLine(shaft,F(view.left),F(end));
        using(var ivory=Ink(0xffedb7,fade,1.35))g.DrawLine(ivory,F(view.left),F(end));
        // A figure eight whose free end follows the wand a fraction later.
        // Layer back to front so the top loop passes naturally over the tail.
        V prev=new V();
        using(var line=Ink(0xe96979,fade,4.35))
        using(var light=Ink(0xffe9e6,fade*.65,1.06)){
            for(int i=48;i>=0;i--){
                double t=i/48.0,phase=turn-.96*t;
                double extend=Ease.Ramp(t,0,.253)*fade;
                V loop=new V(57+18.9*Wave(phase*2-.11),-43.42+31.52*Wave(phase-.06),0);
                V q=V.Mix(end,loop,extend)+V.Y*(7.9*t*t);
                if(i<48){
                    double a=fade*(1-.39*t*t);
                    line.Color=Tint(i<9?0xf65465:i<19?0xff9353:i<29?0xffc338:i<38?0x42cdb3:0x418ed2,a);
                    line.Width=(float)(5.33-2.1*t*t);
                    g.DrawLine(line,F(prev),F(q));
                    g.DrawLine(light,F(prev-V.Y*.86),F(q-V.Y*.86));
                }
                prev=q;
            }
        }
        Dot(g,0xffbe44,fade,end,2.51,2.51);
    }

    static void Windmill(Graphics g,View view,double u)
    {
        double fade=view.visible*Reach(u,.068,.203,.779,.933);
        if(fade<.025)return;
        double blow=Exhale(u);
        V hub=view.left+new V(16.4,-18.37,0);
        hub.x=Math.Min(67.4,hub.x);
        using(var handle=Ink(0x925542,fade,3.69))
        using(var bamboo=Ink(0xffbd6f,fade,1.72)){
            g.DrawLine(handle,F(view.left),F(hub));g.DrawLine(bamboo,F(view.left),F(hub));
        }
        if(blow>.04){
            for(int i=-1;i<=1;i++){
                V from=view.mouth+new V(3.71,i*2.37,0),to=hub+new V(-8.82,i*4.65,0);
                if(to.x<from.x+1.3)continue;
                double t=(u*10.91+i*.37+2)%1;
                using(var dash=Ink(0x6bc7e2,fade*blow*(1-t*t),1.66))
                    g.DrawLine(dash,F(V.Mix(from,to,t*.73)),F(V.Mix(from,to,t*.73+.25)));
            }
        }
        double spin=1.43*Ease.Ramp(u,.267,.537)+2.38*Ease.Ramp(u,.518,.865);
        double r=13.43*(.58+.42*fade);
        using(var edge=Ink(0x623e55,fade,1.29))
        for(int i=0;i<4;i++){
            double phase=spin+i*.25+.03;
            V x=new V(Wave(phase+.25),Wave(phase),0)*r,y=new V(-x.y,x.x,0);
            int color=i==0?0xf15761:i==1?0xffc42d:i==2?0x33cfb0:0x479cd9;
            Patch(g,color,fade,edge,hub,hub+x+y*.39,hub+x*.62-y*.54,hub+x*.24-y*.2);
            Patch(g,0xfff3d4,.69*fade,null,hub,hub+x+y*.39,hub+x*.49-y*.16);
        }
        Dot(g,0x934447,fade,hub,3.31,3.31);
        Dot(g,0xffdb55,fade,hub,2.32,2.32);
    }
}
#endif
