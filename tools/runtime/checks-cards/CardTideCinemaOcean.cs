#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Pocket;

internal static partial class CardTideCinema
{
    static readonly int[] waterA={0x145572,0x195978,0x145d69,0x135862,0x184866,0x24375e};
    static readonly int[] waterB={0x10263f,0x1e2541,0x172c3f,0x112e38,0x14213d,0x171a39};
    static readonly int[] waterGlow={0x88efea,0xffccad,0x97edde,0xc7ecc1,0x83dde8,0xc4b5ff};
    static readonly string[] legs={"慢游","加速","转身","折返","悬停"};
    static readonly string[] coastPhases={"慢行","入水","转身","折返","停下"};
    static Bitmap WaterArt(Chapter group,bool coast){
        int laneHeight=WaterRow*3/group.Values.Length;
        int scene=group.Scene;
        var result=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        int hue=waterGlow[scene];
        using(var g=Graphics.FromImage(result))
        using(var gradient=new LinearGradientBrush(new Rectangle(0,0,W,H),C(waterA[scene]),C(waterB[scene]),83f)){
            PenKit.Quality(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.FillRectangle(gradient,0,0,W,H);
            // Shafts of light fade with depth, keeping the middle clear.
            for(int j=0;j<8;j++){
                float x=320+(j*313+211*scene)%1850;
                float spread=31+(j*173)%129;
                float skew=300+90*(j%3);
                using(var b=new LinearGradientBrush(new Rectangle(0,0,W,H),C(hue,8+3*(j%4)),C(hue,0),90f))
                    g.FillPolygon(b,new[]{new PointF(x,100),new PointF(x+spread,100),
                        new PointF(x-skew+spread*1.57f,H),new PointF(x-skew-126,H)});
            }
            for(int k=0;k<4;k++){
                using(var line=new Pen(C(hue,23-3*k),1.7f)){
                    float y=139+k*8;
                    g.DrawBezier(line,-65,y+28,435,y-129,1186,y+107+12*k,W+26,y-31);
                }
            }
            using(var b=new SolidBrush(C(0x101d33,167)))g.FillRectangle(b,0,0,W,122);
            using(var pen=new Pen(C(hue,56),1.5f))g.DrawLine(pen,0,122,W,122);
            PawLogo(g,84,63);
            Text(g,coast?"水边伙伴":"水中伙伴",new RectangleF(137,22,227,76),49,Ivory,true,false);
            Pill(g,Moon,370,42,3,41,147);
            Text(g,group.Header,new RectangleF(403,24,256,76),36,hue,true,false);
            Text(g,"PawCursor",new RectangleF(1240,18,217,51),31,Ivory,true,false,true);
            Text(g,coast?"5 位伙伴":"18 位伙伴",new RectangleF(1240,67,217,37),21,Moon,false,false,true);
            Text(g,(scene+1).ToString("00")+(coast?" / 02":" / 06"),new RectangleF(1550,23,309,54),33,Ivory,true,false,true);
            for(int j=0;j<group.Values.Length;j++){
                float y=WaterTop+laneHeight*(j+.5f);
                if(j>0){
                    float line=WaterTop+laneHeight*j;
                    using(var b=new LinearGradientBrush(new RectangleF(55,line-2,1802,4),C(hue,68),C(hue,9),0f))
                        g.FillRectangle(b,56,line,1800,1.5f);
                }
                int index=3*scene+j+1;
                Text(g,index.ToString("00"),new RectangleF(66,y-50,64,45),23,hue,true,false);
                Pill(g,hue,119,y-26,47,2,107);
                Text(g,coast?coastNames[index]:CardTide.Name(group.Values[j]),new RectangleF(64,y-10,200,58),35,Ivory,true,false);
                if(coast)Text(g,coastMoves[index],new RectangleF(66,y+52,193,38),22,Moon,false,false);
            }
            // Hand-drawn reef line with two depths of kelp and corals.
            for(int j=0;j<3;j++){
                float baseY=1033+j*16;
                using(var path=new GraphicsPath())
                using(var brush=new SolidBrush(C(j==2?0x081727:0x104056,83+56*j))){
                    path.AddBezier(-40,baseY-33,430,baseY-56+30*j,530,baseY+69,984,baseY-4);
                    path.AddBezier(984,baseY-4,1332,baseY-41,1446,baseY+31,2002,baseY-65);
                    path.AddLine(2002,baseY-65,2002,H+2);path.AddLine(2002,H+2,-40,H+2);
                    path.CloseFigure();g.FillPath(brush,path);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float baseX=s==1?119:1826;
                for(int i=0;i<15;i++){
                    float x=baseX+s*(i*18-144);
                    float height=36+((i*31+scene*19)%53)+(i<5?78:0);
                    float y=1050-(float)Math.Cos(i*.73)*19;
                    using(var path=new GraphicsPath())
                    using(var brush=new SolidBrush(C(i%3==0?hue:0x72b9c2,26+14*(i%3)))){
                        float sway=s*(14+6*(i%3));
                        path.AddBezier(x,y,x-sway*1.3f,y-height*.48f,x+sway*.69f,y-height*.72f,x+sway,y-height);
                        path.AddBezier(x+sway,y-height,x+sway*.44f,y-height*.43f,x-sway*.32f,y-height*.26f,x+6*s,y);
                        g.FillPath(brush,path);
                    }
                }
                using(var coral=new Pen(C(hue,77),5f)){
                    coral.StartCap=coral.EndCap=LineCap.Round;
                    float x=baseX+s*58;
                    g.DrawBezier(coral,x,1060,x+s*8,1012,x-15*s,980,x-10*s,941);
                    g.DrawBezier(coral,x-8*s,986,x-31*s,984,x-47*s,978,x-49*s,956);
                    g.DrawBezier(coral,x-38*s,975,x-54*s,973,x-65*s,976,x-65*s,963);
                    g.DrawBezier(coral,x-5*s,1009,x+28*s,1003,x+41*s,992,x+31*s,969);
                    g.DrawBezier(coral,x+26*s,994,x+35*s,990,x+54*s,990,x+54*s,973);
                }
            }
        }
        return result;
    }
    static void WaterLight(Graphics g,int p,int n,bool coast){
        int active=n<83?0:n<132?1:n<159?2:n<213?3:4;
        int hue=waterGlow[p];
        for(int k=0;k<legs.Length;k++){
            float x=703+k*97;
            if(k==active)Pill(g,hue,x-3,38,91,48,233);
            Text(g,coast?coastPhases[k]:legs[k],new RectangleF(x-3,35,91,51),23,k==active?Ink:Moon,true,true);
        }
        double t=n/(double)Fps;
        using(var rim=new Pen(C(hue,85),1.4f))
        using(var glint=new Pen(C(Ivory,146),1.6f)){
            for(int j=0;j<69;j++){
                double a=j*762.349+p*38.8;
                float x=44+(float)((j*307+77*p)%1820)+10*(float)Math.Sin(.61*t+a*.87);
                float y=1028-900*(float)Ease.Fraction(a*.016+t*(.013+.0042*(j%5)));
                double fade=Ease.Window(y,130,206,951,1028);
                if(fade<=0||x<270&&y>193)continue;
                if(j%6==0){
                    float r=(float)((4+1.79*(j%4))*fade);
                    if(r<.61f)continue;
                    g.DrawEllipse(rim,x-r,y-r,2*r,2*r);
                    g.DrawArc(glint,x-.69f*r,y-.69f*r,1.38f*r,1.38f*r,198,63);
                }else{
                    float size=(float)(1.17+1.42*(.5+.5*Math.Cos(a*1.29+t*1.7)));
                    Oval(g,hue,x,y,size,size,(int)(fade*(j%3==0?48:101)));
                }
            }
        }
    }
}
#endif
