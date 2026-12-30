#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal sealed partial class CardRoom
{
    static readonly Color[] rim={C(0x428ee8),C(0x9160e5),C(0xe89a20),C(0xeb4659),C(0xbc6ade),C(0x39869a)};
    static readonly Color[] deep={C(0x21579e),C(0x6132a8),C(0x8e490d),C(0xb2263f),C(0x662974),C(0x172947)};
    static readonly Color[] gleam={C(0xa8e0ff),C(0xe2bcff),C(0xffe769),C(0xff9a7b),C(0x75eae7),C(0x71f9ce)};
    static readonly Color[] prism={C(0xffbcdc),C(0xffed96),C(0x6cf2da),C(0x91dfff),C(0xc1acff),C(0xfaabfb)};
    static readonly Color[] aurora={C(0x142a57),C(0x28729e),C(0x33c9c1),C(0x89ffcc),C(0x7e76e5),C(0x282951)};
    static readonly Color[] sky={C(0xd7ecff),C(0xe6d6ff),C(0xffecab),C(0xffcabb),C(0xf3daff),C(0x243559)};
    static void Spectrum(Graphics g,RectangleF box,Color[] colors,float angle,float radius){
        using(var path=Round(box,radius))
        using(var b=new LinearGradientBrush(box,colors[0],colors[colors.Length-1],angle)){
            var steps=new float[colors.Length];for(int i=0;i<steps.Length;i++)steps[i]=i/(float)(steps.Length-1);
            b.InterpolationColors=new ColorBlend{Positions=steps,Colors=colors};
            g.FillPath(b,path);
        }
    }
    static void Foil(Graphics g,int rank,RectangleF r){
        if(rank>=4)Spectrum(g,r,rank==4?prism:aurora,41,18);
        else if(rank>=1)Spectrum(g,r,new[]{deep[rank],gleam[rank],rim[rank],milk,gleam[rank],rim[rank]},44,18);
        else Shade(g,r,gleam[rank],rim[rank],44,18);
        Frame(g,r,A(deep[rank],118),1.2f,18);
    }
    // Several strands, each with its own phase. No background animation when
    // reduced motion is enabled, or while a whole page of thumbnails is open.
    void Lights(Graphics g,int rank,RectangleF r,double seconds){
        var saved=g.Save();
        g.SetClip(r,CombineMode.Intersect);
        for(int j=0;j<8;j++){
            float y=r.Top+r.Height*(.26f+.024f*j);
            float step=(float)Math.Sin(seconds*.8+j*.32)*r.Height*.16f;
            var tint=rank==5?aurora[2+j%3]:prism[j%6];
            using(var pen=new Pen(A(tint,rank==5?48:54),r.Height*.076f))
                g.DrawBezier(pen,r.Left-3,y+step,r.X+r.Width*.4f,r.Top-r.Height*.31f-step,
                    r.X+r.Width*.6f,r.Bottom+.24f*r.Height+step,r.Right+5,y-r.Height*.24f+step);
        }
        for(int i=0;i<19;i++){
            float u=(i*43%97+1)/100f,v=(i*67%97+1)/100f;
            float pulse=(float)(.58+.42*Math.Sin(i*4.07+seconds*1.67));
            Spark(g,r.X+u*r.Width,r.Y+v*r.Height,pulse*(i%4==0?7:3)+1,A(milk,174));
        }
        g.Restore(saved);
    }
    static void InsideBack(Graphics g){
        using(var p=Round(R(5,5,230,326),14))g.SetClip(p,CombineMode.Intersect);
    }
    static void BackField(Graphics g,int rank,RectangleF bounds){
        if(rank==4)Spectrum(g,bounds,new[]{C(0x8144be),C(0x417dcc),C(0x2eaaad),C(0xb161b9),C(0x873ca3)},46,14);
        else if(rank==5)Shade(g,bounds,C(0x1f5170),C(0x1a1943),85,14);
        else Shade(g,bounds,deep[rank],rim[rank],45,14);
    }
    static void BackTicks(Graphics g,int rank,Color trim,double time){
        if(rank==0)return;
        using(var pen=new Pen(A(trim,144),1.65f){StartCap=LineCap.Round,EndCap=LineCap.Round})
        for(int j=0;j<6+rank*3;j++){
            double phase=j*Ease.Tau/(6+rank*3)+time*(rank>=4?.12:0);
            float dx=(float)Math.Cos(phase),dy=(float)Math.Sin(phase);
            int far=j%2==0?91:85;
            g.DrawLine(pen,120+dx*82,158+dy*82,120+dx*far,158+dy*far);
        }
    }
    void BackPrint(Graphics g,int rank,int order){
        using(var pen=new Pen(A(milk,21),1f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
            for(int i=-6;i<=6;i++){
                float x=i*34;
                g.DrawLine(pen,x,0,x+226,336);
                g.DrawLine(pen,x,336,x+226,0);
            }
        Color trim=rank==5?gleam[rank]:milk;
        Frame(g,R(10,10,220,316),A(trim,222),1.5f,12);
        for(int i=0;i<4;i++)Spark(g,i%2==0?29:211,i<2?31:305,7,trim);
        Label(g,"P A W C U R S O R",R(35,27,170,31),14,trim,true);
        for(int j=0;j<3;j++){
            int r=61+8*j;
            using(var p=new Pen(A(trim,j==1?222:103),j==1?2:1))g.DrawEllipse(p,120-r,158-r,r*2,r*2);
        }
        if(rank<4)BackTicks(g,rank,trim,0);
        Label(g,Rewards.Grades[rank],R(30,252,180,34),20,milk,true);
        Label(g,order>=0?"0"+(order+1)+"    /    05":"PAWCURSOR",R(37,286,166,22),13,trim,true);
    }
    void Reverse(Graphics g,int rank,int order){
        Foil(g,rank,R(0,0,240,336));
        ReverseFace(g,rank,order,null);
    }
    void ReverseFace(Graphics g,int rank,int order,BackSheet sheet){
        var bounds=R(0,0,240,336);
        var s=g.Save();
        InsideBack(g);
        if(sheet==null)BackField(g,rank,bounds);
        double time=reduce?0:now;
        if(rank>=4)Lights(g,rank,bounds,time+order);
        if(sheet==null)BackPrint(g,rank,order);
        else if(rank>=4)sheet.Paste(g,sheet.Ink);
        Color trim=rank==5?gleam[rank]:milk;
        if(rank>=4)BackTicks(g,rank,trim,time);
        if(rank>=2){
            int n=rank==5?7:4;
            for(int j=0;j<n;j++){
                double a=j*Ease.Tau/n+.24*time;
                Spark(g,120+69*(float)Math.Cos(a),158+69*(float)Math.Sin(a),j==0?10:6,rank>=4?prism[j%6]:gleam[rank]);
            }
        }
        Paw(g,120,162,80,trim,-15);
        Spark(g,153,125,9,trim);Spark(g,86,196,6,trim);
        if(rank>0)Sheen(g,bounds,reduce?.38:(now*(.22+.031*rank)+order*.18+1)%1,55+rank*12,17);
        g.Restore(s);
    }
    void CardScene(Graphics g,int rank,int seed,bool move,bool track){
        var r=R(14,49,212,179);
        if(track)Shade(g,r,C(0x212641),C(0x3a4861),92,11);
        else if(rank==5)Shade(g,r,C(0x172446),C(0x454077),79,11);
        else{
            Shade(g,r,sky[rank],milk,82,11);
            Oval(g,A(milk,163),120,139,78,78);
            Oval(g,A(rim[rank],28),32,248,132,71);
            Oval(g,A(rim[rank],38),203,252,137,71);
            Oval(g,A(milk,193),122,248,172,43);
            Oval(g,A(deep[rank],44),119,207,58,6);
        }
        if(rank>=4)Lights(g,rank,r,move&&!reduce?now:0);
        if(track)return;
        for(int i=0;i<9;i++){
            float x=26+(i*47+seed%29)%190,y=63+(i*31+seed%53)%130;
            if(x>59&&x<182)continue;
            Spark(g,x,y,3+i%4*1.6f,i%2==0?milk:A(gleam[rank],212));
        }
        if(rank==3)for(int j=0;j<2;j++)for(int i=0;i<4;i++)
            Leaf(g,j==0?20+i*10:220-i*10,203,19+i%2*15,(j==0?1:-1)*(i%2==0?17:-21),A(rim[3],89));
    }
}
#endif
