#if PAW_CARD_LAB
using System;
using Pocket;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

internal static partial class CardTideCinema
{
    const int Ivory=0xfffbf0,Moon=0xa4dded,Gold=0xffcc70,Ink=0x16364d,Teal=0x2c6975;
    static Color C(int rgb,int a=255){return Color.FromArgb(a,rgb>>16&255,rgb>>8&255,rgb&255);}
    static void Text(Graphics g,string s,RectangleF r,int px,int colour,bool bold,bool middle,bool right=false){
        using(var b=new SolidBrush(C(colour)))
        using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
            fmt.Alignment=middle?StringAlignment.Center:right?StringAlignment.Far:StringAlignment.Near;
            fmt.LineAlignment=StringAlignment.Center;
            fmt.FormatFlags|=StringFormatFlags.NoWrap;
            while(px>=15){
                using(var f=new Font("Microsoft YaHei UI",px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)){
                    if(g.MeasureString(s,f,5000,fmt).Width<=r.Width||px==15){
                        g.DrawString(s,f,b,r,fmt);break;
                    }
                }
                px--;
            }
        }
    }
    static GraphicsPath Round(RectangleF r,float radius){
        var p=new GraphicsPath();float d=2*radius;
        p.AddArc(r.Left,r.Top,d,d,180,90);
        p.AddArc(r.Right-d,r.Top,d,d,270,90);
        p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);
        p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
    }
    static void Pill(Graphics g,int color,float x,float y,float width,float height,int alpha=255){
        if(width<=0)return;
        using(var b=new SolidBrush(C(color,alpha)))
        using(var shape=Round(new RectangleF(x,y,width,height),Math.Min(width,height)*.5f))g.FillPath(b,shape);
    }
    static void Oval(Graphics g,int rgb,float x,float y,float rx,float ry,int alpha=255){
        using(var b=new SolidBrush(C(rgb,alpha)))g.FillEllipse(b,x-rx,y-ry,2*rx,2*ry);
    }
    static void Twinkle(Graphics g,int rgb,float x,float y,float r,int alpha=255){
        using(var b=new SolidBrush(C(rgb,alpha)))
        using(var path=new GraphicsPath()){
            path.AddBezier(x,y-r,x+r*.09f,y-r*.18f,x+r*.21f,y-r*.07f,x+r*.84f,y);
            path.AddBezier(x+r*.84f,y,x+r*.21f,y+r*.07f,x+r*.09f,y+r*.18f,x,y+r);
            path.AddBezier(x,y+r,x-r*.09f,y+r*.18f,x-r*.21f,y+r*.07f,x-r*.84f,y);
            path.AddBezier(x-r*.84f,y,x-r*.21f,y-r*.07f,x-r*.09f,y-r*.18f,x,y-r);
            g.FillPath(b,path);
        }
    }
    static void PawLogo(Graphics g,float x,float y){
        var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(-12);
        Oval(g,Gold,0,9,17,15);Oval(g,Gold,-10,14,11,9);Oval(g,Gold,10,14,11,9);
        Oval(g,Gold,-22,-4,6.5f,8.5f);Oval(g,Gold,22,-4,6.5f,8.5f);
        Oval(g,Gold,-8,-16,7,9);Oval(g,Gold,8,-16,7,9);
        Twinkle(g,Ink,3,10,8,235);g.Restore(state);
    }
    static Bitmap Backdrop(Series series,Chapter item,int page,int total,int count){
        var result=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(result))
        using(var fill=new LinearGradientBrush(new Rectangle(0,0,W,H),C(0x14243d),C(0x152438),52f)){
            PenKit.Quality(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            fill.InterpolationColors=new ColorBlend{Positions=new[]{0f,.48f,1f},
                Colors=new[]{C(0x173753),C(0x14283f),C(0x111e31)}};
            g.FillRectangle(fill,0,0,W,H);
            using(var b=new SolidBrush(C(Moon,9))){
                g.FillEllipse(b,-470,-546,1890,718);g.FillEllipse(b,875,838,1420,760);
            }
            PawLogo(g,91,76);
            string title=series==Series.Pets?"伙伴图鉴":series==Series.Trails?"足迹图鉴":"互动图鉴";
            string sub=count+(series==Series.Pets?" 位伙伴":series==Series.Trails?" 款足迹":" 款特效");
            Text(g,title,new RectangleF(143,34,232,78),50,Ivory,true,false);
            Pill(g,Moon,381,54,3,43,139);
            Text(g,item.Header,new RectangleF(414,38,393,76),38,0x96e1d1,true,false);
            Text(g,"PawCursor",new RectangleF(1111,28,350,58),32,Ivory,true,false,true);
            Text(g,sub,new RectangleF(1111,81,350,36),22,Moon,false,false,true);
            Text(g,(page+1).ToString("00")+" / "+total.ToString("00"),new RectangleF(1550,33,309,55),34,Ivory,true,false,true);
            for(int i=0;i<6;i++){
                float x=797+43*i;
                if(i%2==0)Twinkle(g,Gold,x,46+(i*17%75),i==2?13:7,146);
                else Oval(g,Moon,x,48+(i*27%71),3,3,120);
            }
            for(int i=0;i<item.Values.Length;i++)
                TileArt(g,series,item.Values[i],item.Scene,Tile(series,i,item.Values.Length),i);
        }
        return result;
    }
    static void Progress(Graphics g,int page,int total,float frac){
        float unit=355f/total;
        for(int i=0;i<total;i++){
            float left=1513+i*unit;
            Pill(g,0x43607e,left,97,unit-9,8);
            if(i<=page)Pill(g,i<page?0x80c5c5:Gold,left,97,(unit-9)*(i<page?1:frac),8);
        }
    }
    static void Cloud(Graphics g,float x,float y,float r,int alpha){
        using(var path=new GraphicsPath()){
            path.AddBezier(x-r,y,x-r*1.13f,y-r*.22f,x-r*.73f,y-r*.49f,x-r*.54f,y-r*.37f);
            path.AddBezier(x-r*.54f,y-r*.37f,x-r*.36f,y-r*1.04f,x+r*.33f,y-r*.84f,x+r*.31f,y-r*.42f);
            path.AddBezier(x+r*.31f,y-r*.42f,x+r*.86f,y-r*.46f,x+r*.91f,y-r*.27f,x+r,y);
            path.CloseFigure();
            using(var brush=new SolidBrush(C(Ivory,alpha)))g.FillPath(brush,path);
        }
    }
    static void Shore(Graphics g,float width,float height,int seed,int color,int alpha,float top){
        using(var path=new GraphicsPath())
        using(var fill=new SolidBrush(C(color,alpha))){
            float y=height*top;
            float sign=(seed%2==0?1:-1);
            path.AddBezier(0,y-32*sign,width*.36f,y+47*sign,width*.58f,y-58*sign,width,y-28*sign);
            path.AddLine(width,height+2,-2,height+2);path.CloseFigure();
            g.FillPath(fill,path);
        }
    }
    static void Seaweed(Graphics g,float x,float floor,int seed,int color){
        for(int j=0;j<4;j++){
            float h=42+(seed*61+j*19)%63;
            float d=(j-1.5f)*26;
            using(var leaf=new GraphicsPath())
            using(var fill=new SolidBrush(C(color,38))){
                leaf.AddBezier(x,floor,x+17,floor-h*.4f,x+d-12,floor-h*.61f,x+d,floor-h);
                leaf.AddBezier(x+d,floor-h,x+d+27,floor-h*.64f,x+26,floor-h*.35f,x,floor);
                g.FillPath(fill,leaf);
            }
        }
    }
    static bool Night(Series s,int v){
        if(s==Series.Pets)return v==9||v==10||v==11||v==12||v==13||v==15||v==16||v==22||v==33||v>=34&&v<=36||v>=40;
        if(s==Series.Flairs)return v!=5;
        return v!=1&&v!=2&&v!=3&&v!=4&&v!=17&&v!=18&&v!=20;
    }
    static void TileArt(Graphics g,Series series,int value,int scene,Rectangle box,int i){
        bool dark=Night(series,value);
        bool water=series==Series.Pets?(scene==2||scene==3||scene==6&&value>=40):
            series==Series.Trails?value>=27:value>=19;
        bool marks=series==Series.Trails;
        int w=box.Width,h=box.Height;
        int lightGround=scene==5?0xe8bc8d:scene==4?0xa1c98e:0x8bcabd;
        int pale=scene==5?0xffecd0:scene==4?0xe6f5d9:scene==1?0xd2f6ed:0xd1eefc;
        int deep=water?(scene==3?0x15485d:0x173b62):i%2==0?0x273455:0x1e3f55;
        int deepTop=water?(scene==3?0x22667a:0x2b5d80):i%2==0?0x344768:0x2a5364;
        if(water){
            if(i%3==1){deepTop=scene==3?0x256677:0x2a526c;deep=scene==3?0x154565:0x183454;}
            if(i%3==2){deepTop=scene==3?0x265a75:0x275776;deep=scene==3?0x113f5a:0x1a3357;}
        }else if(!dark){
            if(i%3==1)pale=scene==5?0xffe7c5:scene==4?0xe0f3cc:0xe9f3fa;
            if(i%3==2)pale=scene==5?0xffebd8:scene==4?0xe4f7e1:0xd0f3ef;
        }
        if(scene==6){
            if(i<3){pale=i==0?0xe8f7d9:i==1?0xffefd1:0xd8f6ea;lightGround=0x8ac58b;}
            else{deepTop=i==3?0x266078:i==4?0x37567a:0x334064;deep=0x132a4a;}
        }
        Color a=C(dark?deepTop:pale);
        Color b=C(dark?deep:0xfff8e8);
        var save=g.Save();
        g.TranslateTransform(box.Left,box.Top);
        using(var path=Round(new RectangleF(0,0,w,h),34))
        using(var fill=new LinearGradientBrush(new Rectangle(0,0,w,h),a,b,85f))
        using(var border=new Pen(C(Ivory,dark?46:114),2)){
            g.FillPath(fill,path);g.SetClip(path,CombineMode.Intersect);
            if(water){
                for(int j=0;j<3;j++){
                    float x=w*.47f+69*j+12*(i%3);
                    using(var brush=new SolidBrush(C(Moon,j==0?14:9))){
                        g.FillPolygon(brush,new[]{new PointF(x,0),new PointF(x+28,0),new PointF(x-59,h-47),new PointF(x-136,h-42)});
                    }
                }
                Seaweed(g,17,h-30,i,0x66dac8);
                Seaweed(g,w-64,h-22,i+5,0x87ece2);
                for(int n=0;n<8;n++){
                    float x=n%2==0?w-29-(17*n+11*i)%72:31+(41*n+32*i)%83,y=65+(55*n+21*i)%266,r=3+(i+2*n)%11;
                    using(var pen=new Pen(C(Ivory,54),1.4f))g.DrawEllipse(pen,x-r,y-r,2*r,2*r);
                    Oval(g,Ivory,x-r*.42f,y-r*.43f,.19f*r,.19f*r,90);
                }
                Shore(g,w,h,i,0x85d5d0,22,.93f);
            }else if(dark){
                for(int n=0;n<12;n++){
                    float x=(n%2==0?w-25:25)+(n%2==0?-1:1)*((19*i+n*31)%129);
                    float y=72+(i*41+37*n)%(h-127);
                    if(n%5==0)Twinkle(g,Ivory,x,y,7+n*.5f,32);
                    else Oval(g,Moon,x,y,1.86f,1.86f,69);
                }
                Shore(g,w,h,i,0x828fd9,19,.91f);
            }else{
                float x=w-91-(value*17%60),y=82+17*(i%2);
                if(i%3!=1){
                    Oval(g,0xffecab,x,y,41,41,190);
                    Cloud(g,x+21,y+23,52,172);
                }else Cloud(g,x+32,y+16,110,152);
                if(i%2==0)Cloud(g,w*.11f,h*.33f,70,133);
                else Cloud(g,w*.075f,h*.38f,102,106);
                if(scene==5){
                    using(var peaks=new SolidBrush(C(0xd89c76,41))){
                        g.FillPolygon(peaks,new[]{new PointF(-4,h*.55f),new PointF(33,h*.44f),
                            new PointF(81,h*.67f),new PointF(113,h*.62f),new PointF(215,h*.85f),new PointF(-4,h*.89f)});
                        g.FillPolygon(peaks,new[]{new PointF(w+2,h*.31f),new PointF(w-42,h*.55f),
                            new PointF(w-69,h*.51f),new PointF(w-162,h*.73f),new PointF(w+2,h*.79f)});
                    }
                }
                Shore(g,w,h,i,lightGround,55,.79f);
                Shore(g,w,h,1+i,lightGround,89,.91f);
                if(scene==5||scene==4||scene==6){
                    Seaweed(g,20,h-17,i,0x267955);Seaweed(g,w-53,h-27,i+5,0x3f8c77);
                }
            }
            g.ResetClip();g.DrawPath(border,path);
        }
        int words=dark?Ivory:Ink,details=dark?0xd0ecf7:0x2d535f;
        int number=dark?Gold:Teal;
        Text(g,value.ToString("00"),new RectangleF(29,17,43,41),26,number,true,false);
        Pill(g,number,79,27,2.7f,24,130);
        Text(g,Display(series,value),new RectangleF(98,12,marks?201:w-134,49),31,words,true,false);
        if(marks){
            Text(g,Note(series,value),new RectangleF(300,17,w-335,42),22,details,false,false,true);
        }else{
            Text(g,Note(series,value),new RectangleF(20,h-62,w-40,45),21,details,false,true);
        }
        g.Restore(save);
    }
}
#endif
