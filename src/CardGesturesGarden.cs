#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal static partial class CardGestures
{
    static void WateringCan(Graphics g,View view,double u)
    {
        double fade=view.visible*Reach(u,.062,.199,.839,.956);
        if(fade<.025)return;
        double water=fade*Reach(u,.054,.176,.631,.789);
        double tip=Pour(u);
        double theta=tip*.988-.265;
        V x=new V(Math.Cos(theta),Math.Sin(theta),0),y=new V(-x.y,x.x,0);
        V can=view.left+x*11.77+y*2.7;
        V nozzle=can+x*16.21-y*7.46;
        V pot=new V(63.54,1.1+6.81*(1-fade),0);
        if(water>.015){
            using(var handle=Ink(0x278286,water,3.38))
            using(var edge=Ink(0x23596b,water,1.42)){
                g.DrawBezier(handle,F(can-x*6-y*6),F(can-x*16-y*8.7),F(can-x*17+y*4.42),F(can-x*5+y*4));
                Patch(g,0x61dfc4,water,edge,can+x*4+y*6,can+x*18-y*6.12,can+x*14.42-y*8.32,can+x*5-y*.42);
                Patch(g,0x41c9b2,water,edge,can-x*7-y*7,can+x*6-y*7,can+x*8+y*6,can-x*8+y*6);
                Dot(g,0xfff5a8,water,can,3.36,3.36);
                Dot(g,0xff9046,water,can,1.72,1.72);
                Dot(g,0x257b7e,water,nozzle,3.79,2.97);
            }
            for(int i=0;i<13;i++){
                double t=(u-.327-i*.018)/.089;
                if(t<=0||t>=1)continue;
                V end=pot+V.X*(i%3*5.2-5.2);
                V q=V.Quad(nozzle,nozzle+new V(6.1,2.72,0),end,t);
                Dot(g,0x348acd,water,q,1.78,2.66);
                Dot(g,0xbafbff,water,q-V.Y*.53,.76,1.17);
            }
        }
        Dot(g,0x583125,.19*fade,pot+V.Y*12.98,14.61,3.32);
        using(var clay=Ink(0x8e4136,fade,1.56)){
            Patch(g,0xec7d55,fade,clay,pot-V.X*10.7,pot+V.X*10.7,pot+new V(7.84,11.82,0),pot+new V(-7.84,11.82,0));
            Dot(g,0xb75b41,fade,pot,12.17,4.66);
            Dot(g,0xffad65,fade,pot-V.Y*.46,11.82,4.3);
            Dot(g,0x794430,fade,pot-V.Y*.72,9.52,2.6);
        }
        double up=Bud(u),flower=Ease.Ramp(u,.63,.742)+.18*Beat(u,.747,.059);
        if(up<.02)return;
        V bud=pot+new V(2.86*Wave(u*3.63),-26.83,0)*up;
        using(var stem=Ink(0x409448,fade,2.68)){
            g.DrawBezier(stem,F(pot),F(pot+new V(-5,-15,0)*up),F(bud+new V(3.5,6.6,0)*up),F(bud));
            for(int s=-1;s<=1;s+=2){
                V baseLeaf=V.Mix(pot,bud,.38+s*.108);
                Patch(g,0x83cf44,fade,stem,baseLeaf,baseLeaf+new V(9.14*s,-1.76,0)*up,
                    baseLeaf+new V(12.32*s,-8.53,0)*up,baseLeaf+new V(4.15*s,-6.51,0)*up);
            }
        }
        Dot(g,0x91d854,fade,bud,up*4.22,up*4.9);
        for(int i=0;i<5;i++){
            double turn=i*.2+.16*flower;
            V petal=bud+new V(Wave(turn),Wave(turn+.25),0)*(5.84*flower);
            Dot(g,0xe14f6d,fade,petal,5.41*flower,5.41*flower);
            Dot(g,0xff8297,fade,petal-V.Y*.37,4.51*flower,4.47*flower);
        }
        Dot(g,0xffdf45,fade,bud,4.53*flower,4.53*flower);
        double pop=Beat(u,.8,.092)*fade;
        Tick(g,bud+new V(12,-11,0),3.91*pop,0xffbc2d,pop);
        Tick(g,bud+new V(-12,-8,0),3.41*pop,0xffbc2d,pop);
    }

    static void PaperSwallow(Graphics g,View view,double u)
    {
        double fade=view.visible*Reach(u,.065,.182,.839,.937);
        if(fade<.025)return;
        double lift=Reach(u,.142,.337,.694,.893),pull=KitePull(u);
        double loop=(u-.329)*2.43;
        V q=V.Mix(view.left+new V(12,-12,0),
            new V(55.41+9.53*Wave(loop),-102.68-8.31*Wave(loop+.25)+4.71*pull,0),lift);
        q.y+=13.4*view.Overhead*lift*Ease.Ramp(Math.Abs(view.tip.x-q.x),43,21);
        using(var paper=Ink(0xfff3b9,fade*.5,2.66))
        using(var line=Ink(0x516e84,fade*.94,1.15)){
            V handle=view.right;
            var a=F(view.left);var b=F(V.Mix(view.left,q,.36)+new V(6,12,0)*(1-pull));
            var c=F(V.Mix(view.left,q,.66)+new V(14,19,0)*(1-pull));var d=F(q);
            g.DrawLine(paper,F(handle),a);g.DrawBezier(paper,a,b,c,d);
            g.DrawLine(line,F(handle),F(view.left));
            g.DrawBezier(line,a,b,c,d);
            Dot(g,0x945243,fade,handle,5.56,5.56);
            Dot(g,0xffc75b,fade,handle,3.87,3.87);
            Dot(g,0x93524a,fade,handle,1.62,1.62);
        }
        double tilt=Wave(loop-.16)*.48;
        V x=new V(Math.Cos(tilt),Math.Sin(tilt),0),y=new V(-x.y,x.x,0);
        for(int s=-1;s<=1;s+=2){
            V wing=x*s;
            V tail=q+wing*7.27+y*12.91;
            V end=tail+y*11+V.X*(5*Wave(u*5.67+s*.31));
            using(var thread=Ink(s==1?0xed5455:0xeba638,fade,1.75))
                g.DrawBezier(thread,F(tail),F(tail+V.X*4),F(end-V.X*5),F(end));
            using(var rim=Ink(0x253859,fade,1.48)){
                Patch(g,0x186e96,fade,rim,q-y*9.84,q+wing*15.76-y*9.15,
                    q+wing*11.81+y*1.13,q+wing*4.9+y*2.83,tail,q+y*6.53,q);
                Patch(g,0xffc23c,fade,null,q+wing*2.77-y*6.93,q+wing*13.26-y*7.33,q+wing*8.91-y*.38);
                Dot(g,0xe84e42,fade,q+wing*8.85-y*4.89,1.91,1.91);
            }
        }
        Dot(g,0x253859,fade,q-y*7.5,5.41,6.94);
        Dot(g,0xfff5c3,fade,q,4.14,5.86);
        Dot(g,0xe84e42,fade,q-y*3.71,3.82,2.68);
        Dot(g,0xfffbdb,fade,q-y*9.42+x*2.25,1.09,1.19);
        Dot(g,0xfffbdb,fade,q-y*9.42-x*2.25,1.09,1.19);
    }
}
#endif
