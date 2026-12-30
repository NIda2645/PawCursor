#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Pocket;

internal static partial class CardTideCinema
{
    static readonly Chapter[] skyGroups={
        new Chapter("花间小客",0,1,2,3),
        new Chapter("屋檐之上",1,4,5,6),
        new Chapter("湖畔来信",2,7,8,9),
        new Chapter("乘风滑翔",3,10,11,12),
        new Chapter("暮色微光",4,13,14,15)
    };
    static readonly int[] skyTide={0,0,0,20,0,0,0,0,6,8,1,29,18,17,0,39};
    static readonly int[] skyTrails={0,20,5,28,2,16,14,3,24,27,12,8,6,29,25,32};
    static readonly string[] skyLabels={"","小蜜蜂","蓝闪蝶","蓝蜻蜓","小麻雀","鹦鹉","乌鸦","小黄鸭","丹顶鹤","海鹦",
        "白头海雕","翼龙","家燕","红喉蜂鸟","蝙蝠","绿尾大蚕蛾"};
    static readonly string[] skyPhases={"慢移","加速","转身","折返","停下"};
    static readonly int[] skyHigh={0x116461,0x1e5681,0x235580,0x5f4a74,0x182652};
    static readonly int[] skyLow={0x204159,0x37536a,0x215461,0x4b3b58,0x353363};
    static readonly int[] skyGlow={0xd6f8ab,0xa8e9ff,0x92ebe1,0xffc186,0xdac2ff};
    static int AirId(int v){
        if(skyTide[v]>0)return CardTide.BaseId(skyTide[v]);
        string key=v==1?"bee":v==2?"butterfly":v==4?"sparrow":v==5?"parrot":v==6?"crow":"duck";
        for(int id=AnimalBook.First;id<Cat.CoatCount;id++){
            var a=AnimalBook.Get(id);
            if(a!=null&&(v==14?a.Guest==GroveKind.Bat:a.Kind==key&&a.Guest==GroveKind.None))return id;
        }
        throw new InvalidOperationException("missing "+skyLabels[v]);
    }
    static void Cloud(Graphics g,float x,float y,float m,int hue,int alpha){
        using(var path=new GraphicsPath())
        using(var brush=new SolidBrush(C(hue,alpha))){
            path.AddBezier(x,y,x-5*m,y-23*m,x+10*m,y-35*m,x+28*m,y-35*m);
            path.AddBezier(x+28*m,y-35*m,x+48*m,y-83*m,x+113*m,y-81*m,x+127*m,y-36*m);
            path.AddBezier(x+127*m,y-36*m,x+162*m,y-49*m,x+179*m,y-28*m,x+185*m,y-24*m);
            path.AddBezier(x+185*m,y-24*m,x+204*m,y-27*m,x+224*m,y-12*m,x+228*m,y);
            path.CloseFigure();g.FillPath(brush,path);
        }
    }
    static Bitmap SkyArt(Chapter group){
        var page=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        int scene=group.Scene,hue=skyGlow[scene];
        using(var g=Graphics.FromImage(page))
        using(var gradient=new LinearGradientBrush(new Rectangle(0,0,W,H),C(skyHigh[scene]),C(skyLow[scene]),84f)){
            PenKit.Quality(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.FillRectangle(gradient,0,0,W,H);
            float peak=scene==4?1660:scene%2==0?1467:525;
            for(int j=0;j<5;j++){
                float r=149+j*46;
                Oval(g,hue,peak,109,r,r,j==0?33:11);
            }
            using(var band=new SolidBrush(C(0x0d2036,199)))g.FillRectangle(band,0,0,W,122);
            using(var line=new Pen(C(hue,87),1.25f))g.DrawLine(line,0,122,W,122);
            PawLogo(g,84,63);
            Text(g,"飞行伙伴",new RectangleF(137,22,227,76),49,Ivory,true,false);
            Pill(g,Moon,370,42,3,41,147);
            Text(g,group.Header,new RectangleF(403,24,256,76),36,hue,true,false);
            Text(g,"PawCursor",new RectangleF(1240,18,217,51),31,Ivory,true,false,true);
            Text(g,"15 位伙伴",new RectangleF(1240,67,217,37),21,Moon,false,false,true);
            Text(g,(scene+1).ToString("00")+" / 05",new RectangleF(1550,23,309,54),33,Ivory,true,false,true);
            for(int j=0;j<3;j++){
                float y=WaterTop+WaterRow*(j+.5f);
                if(j>0){
                    float h=WaterTop+WaterRow*j;
                    using(var ink=new LinearGradientBrush(new RectangleF(55,h-3,1812,7),C(hue,77),C(hue,12),0f))
                        g.FillRectangle(ink,56,h,1801,1.5f);
                }
                int v=group.Values[j];
                Text(g,v.ToString("00"),new RectangleF(66,y-54,64,45),23,hue,true,false);
                Pill(g,hue,119,y-31,47,2,107);
                Text(g,skyLabels[v],new RectangleF(64,y-16,210,58),35,Ivory,true,false);
                Text(g,CardTracks.Name(skyTrails[v]),new RectangleF(66,y+48,198,38),21,Moon,false,false);
            }
            for(int j=0;j<3;j++){
                float y=963+j*39;
                using(var path=new GraphicsPath())
                using(var brush=new SolidBrush(C(0x091c36,50+j*54))){
                    path.AddBezier(-28,y-36,233,y-84-j*8,501,y+86,740,y+31);
                    path.AddBezier(740,y+31,1132,y-48,1330,y+146,1946,y-62+7*j);
                    path.AddLine(1946,y-62+7*j,1946,H+2);path.AddLine(1946,H+2,-28,H+2);
                    path.CloseFigure();g.FillPath(brush,path);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float x=s<0?1808:53;
                for(int i=0;i<11;i++){
                    float h=41+(i*31+scene*57)%46;
                    float stem=x+s*(i*19-67);
                    using(var pen=new Pen(C(hue,58+i%3*13),2.22f)){
                        g.DrawBezier(pen,stem,1080,stem-s*9,1026,stem+7*s,1080-h,stem+23*s,1072-h);
                        g.DrawBezier(pen,stem+11*s,1085-h,stem+14*s,1069-h,stem+22*s,1060-h,stem+31*s,1059-h);
                    }
                }
            }
        }
        return page;
    }
    static void SkyLight(Graphics g,int scene,int n){
        int active=n<83?0:n<132?1:n<159?2:n<213?3:4,hue=skyGlow[scene];
        for(int k=0;k<skyPhases.Length;k++){
            float x=703+k*97;
            if(k==active)Pill(g,hue,x-3,38,91,48,233);
            Text(g,skyPhases[k],new RectangleF(x-3,35,91,51),23,k==active?Ink:Moon,true,true);
        }
        float t=n/(float)Fps;
        for(int j=0;j<6;j++){
            float x=264+(j*354+scene*53)%1760-(t-4)*(6+3*(j%3));
            float y=203+((j*233+scene*50)%791);
            Cloud(g,x,y,.49f+.41f*(j%3),Ivory,scene==4?9:15);
        }
        for(int j=0;j<39;j++){
            float x=275+(float)Ease.Fraction(j*.319+scene*.173+t*(.005+.002*(j%3)))*1680;
            float y=157+j*159%833+5*(float)Math.Cos(t*.86+j);
            float r=1.06f+(j%3)*.48f;
            int alpha=(int)(32+144*(.5+.5*Math.Sin(j*42+t*1.75)));
            Oval(g,hue,x,y,r,r,alpha);
            if(j%5==0){
                using(var pen=new Pen(C(hue,alpha/3),1.2f)){
                    g.DrawLine(pen,x-4*r,y,x+4*r,y);g.DrawLine(pen,x,y-4*r,x,y+4*r);
                }
            }
        }
    }
}
#endif
