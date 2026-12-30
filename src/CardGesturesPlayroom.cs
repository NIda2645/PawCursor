#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal static partial class CardGestures
{
    static void Tower(Graphics g,View v,double u)
    {
        for(int i=0;i<3;i++){
            double press=Beat(u,.258+.214*i,.043);
            double fade=v.visible*Reach(u,.056+i*.214,.133+i*.214,.841+.013*i,.957+.013*i);
            if(fade<.026)continue;
            double drop=CupDrop(i,u);
            int s=i==1?-1:1;
            V onPaw=(s>0?v.left:v.right)+new V(0,6.71,0);
            V stack=v.drum+new V(i==2?0:11.31*s,12.74-(i==2?16.31:0),0);
            V q=V.Mix(onPaw,stack,Ease.Ramp(drop,.39,1));
            var state=g.Save();
            g.TranslateTransform((float)q.x,(float)q.y);
            g.RotateTransform((float)(s*(1-drop)*-23));
            float scale=(float)(.66+.34*fade);
            g.ScaleTransform(scale,scale*(float)(1-.14*press));
            int color=i==0?0x48c6c0:i==1?0xff876c:0xffc334;
            using(var cup=new GraphicsPath())
            using(var fill=new SolidBrush(Tint(color,fade)))
            using(var edge=Ink(0x543855,fade,1.57)){
                cup.AddBezier(-10,0,-10,4,10,4,10,0);
                cup.AddLine(10,0,7,-14);
                cup.AddBezier(7,-14,7,-17,-7,-17,-7,-14);
                cup.CloseFigure();
                g.FillPath(fill,cup);g.DrawPath(edge,cup);
                Dot(g,0xfff1c0,fade,new V(0,-14,0),6.57,1.69);
                using(var white=Ink(0xfff7e8,fade,1.63)){
                    g.DrawArc(white,-9,-4.31f,18,4.33f,0,180);
                    g.DrawLine(white,-5.77f,-10.83f,-6.74f,-5.39f);
                }
                if(i==2)Tick(g,new V(0,-6.51,0),3.61,0xfffbe8,fade);
                else{
                    Dot(g,0x4b364b,fade,new V(-2.61,-7.36,0),1.1,1.17);
                    Dot(g,0x4b364b,fade,new V(2.61,-7.36,0),1.1,1.17);
                    g.DrawArc(edge,-1.53f,-6.5f,3.06f,2.37f,0,180);
                }
            }
            g.Restore(state);
            double cheer=Beat(u,.753,.114)*fade;
            if(cheer>.07){
                V spark=stack+new V(i==2?0:16.81*s,i==2?-22.56:-12.69,0);
                Tick(g,spark,4.31*cheer,0xffa427,cheer);
            }
        }
    }

    static void Bellows(Graphics g,View v,double u)
    {
        double show=Reach(u,.074,.172,.791,.935)*v.visible;
        if(show<.02)return;
        V mid=NearStage(v.Both+new V(0,2.36,0),17.57);
        V d=v.left-v.right;
        float span=(float)Ease.Bound(.5*Math.Sqrt(d.x*d.x+d.y*d.y),12.13,27.67);
        float width=2*span-10.11f;
        var state=g.Save();
        g.TranslateTransform((float)mid.x,(float)mid.y);
        g.RotateTransform((float)(Math.Atan2(d.y,Math.Max(7,d.x))*180/Math.PI));
        g.ScaleTransform(1,(float)(.49+.51*show));
        using(var outline=Ink(0x422242,show,1.68))
        using(var paper=new SolidBrush(Tint(0xffedc8,show)))
        using(var shadow=new SolidBrush(Tint(0x403057,show)))
        using(var red=new SolidBrush(Tint(0xe94757,show)))
        using(var key=new SolidBrush(Tint(0x211e3e,show)))
        using(var ridge=Ink(0x7ce8df,show,1.91)){
            g.FillRectangle(shadow,-span+3,-8.61f,2*span-6,17.22f);
            for(int i=0;i<6;i++){
                float x=-width*.5f+(i+.5f)*width/6;
                g.DrawLine(ridge,x,-8.78f,x,8.78f);
            }
            for(int sign=-1;sign<=1;sign+=2){
                float x=sign*span-5.47f;
                g.FillRectangle(red,x,-10.43f,10.94f,20.86f);
                g.DrawRectangle(outline,x,-10.43f,10.94f,20.86f);
                if(sign==1){
                    for(int i=0;i<7;i++){
                        float row=-8.73f+i*2.56f;
                        int depressed=(int)(u*26)%7;
                        g.FillRectangle(paper,x+(depressed==i?3.31f:2.12f),row,6.77f,2.13f);
                        if(i%3!=2)g.FillRectangle(key,x+2.02f,row+1.37f,3.1f,1.18f);
                    }
                }else{
                    for(int i=0;i<6;i++)
                        Dot(g,0xffda73,show,new V(x+3.19+(i%2)*4.11,5.31*(i/2-1),0),1.37,1.41);
                }
                for(int k=-1;k<=1;k+=2)Dot(g,0xffcc72,show,new V(x+5.42,10.11*k,0),3.81,1.31);
            }
        }
        g.Restore(state);
        // Only a visual flourish. The instrument has no audio track.
        for(int j=0;j<5;j++){
            double h=(u-.137-.127*j)/.251;
            if(h<=0||h>=1)continue;
            double f=show*Math.Sin(h*Math.PI);
            int s=j%2==0?1:-1;
            V loc=NearStage(mid+new V(s*(span+7.68+17.61*h),-9.81-36.14*h,0),10.31);
            var mark=g.Save();
            g.TranslateTransform((float)loc.x,(float)loc.y);
            g.RotateTransform((float)(15*Wave(h+j*.31)));
            int color=s>0?0xf25176:0x1dafad;
            using(var stem=Ink(color,f,2.11)){
                Dot(g,color,f,new V(-4.29,2.53,0),3.46,2.44);
                g.DrawLine(stem,-1.61f,2.04f,-1.61f,-7.51f);
                g.DrawLine(stem,-1.61f,-7.51f,6.71f,-8.86f);
                g.DrawLine(stem,6.71f,-8.86f,6.71f,.62f);
                Dot(g,color,f,new V(4.11,1.32,0),3.41,2.46);
            }
            g.Restore(mark);
        }
    }

    static void Raindrops(Graphics g,View v,double u)
    {
        double show=Reach(u,.067,.151,.838,.948)*v.visible;
        if(show<.02)return;
        double open=ParasolOpen(u),shake=ShakeDrops(u),rain=Reach(u,.296,.387,.608,.694)*show;
        V grip=v.left;
        // Raise the canopy above the fitted ears or hat. The pole passes
        // beside the cheek so a looking-up expression remains readable.
        double y=Math.Max(-100.63,v.roof-7.84);
        double near=Math.Max(grip.x+4.17,v.head.x+26.71);
        double topX=Ease.Bound(Ease.Mix(near,v.head.x+18.63,open)+3.71*shake,-34,42);
        // In smart mode a resting place can be just below the pointer.
        // Tilt the umbrella back and let the ribs open flatter there.
        double shallow=0;
        if(v.tip.z>0){
            double nearTop=Ease.Ramp(Math.Abs(v.tip.x-topX),63,38)*Ease.Ramp(-v.tip.y,92,108);
            shallow=nearTop*Ease.Limit((v.tip.y+28-y)/14);
            topX-=4.31*shallow*open;
            y+=Math.Max(0,v.tip.y+21.82-y)*nearTop;
        }
        V hub=new V(topX,Ease.Mix(grip.y-30.51,y,open)+1.01*shake,0);
        double width=5.68+37.38*open;
        using(var bar=Ink(0x4d3753,show,3.64))
        using(var line=Ink(0xffda8c,show,1.74))
        using(var hook=Ink(0xcb574e,show,3.79)){
            V basePt=grip+V.Y*4.81;
            g.DrawLine(bar,F(hub),F(basePt));
            g.DrawLine(line,F(hub),F(basePt));
            g.DrawArc(hook,(float)grip.x-9.18f,(float)grip.y-.11f,9.51f,10.67f,0,187);
            Dot(g,0xffca4b,show,grip,2.66,2.14);
        }
        var state=g.Save();
        g.TranslateTransform((float)hub.x,(float)hub.y);
        g.RotateTransform((float)(-4.23*open+6.46*shake));
        float w=(float)width,h=(float)((18.31-6.18*shallow)*open+2.16);
        float hang=(float)(16.73*(1-open));
        using(var seam=Ink(0x944465,show,1.46))
        using(var top=new SolidBrush(Tint(0xff6977,show)))
        using(var light=new SolidBrush(Tint(0xffcf91,show))){
            for(int i=0;i<6;i++){
                float from=w*(i-3)/3,to=w*(i-2)/3;
                float mid=.5f*(from+to);
                using(var panel=new GraphicsPath()){
                    panel.AddBezier(0,-h,.59f*from,-h,from,-.57f*h,from,hang);
                    panel.AddBezier(from,hang,mid,hang-5.11f,mid,hang-5.11f,to,hang);
                    panel.AddBezier(to,hang,to,-.57f*h,.59f*to,-h,0,-h);
                    panel.CloseFigure();
                    g.FillPath(i%2==0?top:light,panel);g.DrawPath(seam,panel);
                }
                Dot(g,0xffc561,show,new V(from,hang,0),1.63,1.92);
                if(open>.62)Tick(g,new V(mid*.79,-h*.41,0),2.52,0xfff4c7,open*show);
            }
            Dot(g,0xffc561,show,new V(w,hang,0),1.63,1.92);
            Dot(g,0x8d3955,show,new V(0,-h-.62,0),2.36,3.42);
            Dot(g,0xffbe51,show,new V(0,-h-1.71,0),1.49,1.71);
        }
        g.Restore(state);
        if(rain>.02){
            using(var wet=Ink(0x49afdc,rain*.88,1.67))
            using(var glint=Ink(0x9aeafa,rain*.73,1.43)){
                for(int j=0;j<17;j++){
                    double x=7.24*(j-8),age=Ease.Fraction(13.17*u+j*.381);
                    if(v.tip.z>0){
                        double dx=hub.x+x-2.59-v.tip.x;
                        x+=(dx<0?-8:8)*Ease.Ramp(Math.Abs(dx),14,1)*Ease.Ramp(-v.tip.y,92,108);
                    }
                    double roof=hub.y-23+21*Math.Pow(Ease.Limit(Math.Abs(x)/width),2);
                    double bottom=Math.Abs(x)<width+3?roof:Math.Min(1,hub.y+45);
                    V drop=NearStage(new V(hub.x+x-3.81*age,Ease.Mix(-123,bottom,age),0),3.81);
                    if(drop.y>=bottom-2.71)continue;
                    g.DrawLine(j%3==0?glint:wet,F(drop),F(drop+new V(-1.36,4.46,0)));
                }
            }
        }
        for(int j=0;j<8;j++){
            double age=(u-.627-.013*j)/.165;
            if(age<=0||age>=1)continue;
            int s=j%2==0?1:-1;
            double r=2.62*Math.Sin(age*Math.PI);
            V drop=NearStage(hub+new V(s*(width+17.43*age),age*(53.11*age-25.71)+3.71*(j%3),0),4.21);
            Dot(g,0x3eacdc,show,drop,r,r*1.31);
            Dot(g,0xe6fffd,show,drop-V.Y*r*.42,.45*r,.46*r);
        }
    }
}
#endif
