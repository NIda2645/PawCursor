#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Pocket;

internal sealed partial class CardRoom
{
    static readonly Color ink=C(0x342729),soft=C(0x836c5e),accent=C(0xea5129),milk=C(0xfffcf3),line=C(0xeadfce);
    static readonly Color[] dark={C(0xb73721),C(0x075e50),C(0x23448c),C(0x703277)};
    static readonly Color[] mid={C(0xff6635),C(0x239c73),C(0x4374d1),C(0xd65f98)};
    static readonly Color[] light={C(0xffcb72),C(0xc3e48b),C(0x90e4ed),C(0xffb9c9)};
    static readonly Color[] pale={C(0xffebc9),C(0xebf5ce),C(0xdff4ff),C(0xffe5e8)};
    static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
    static Color A(Color c,int a){return Color.FromArgb(a,c);}
    static float Sat(double v){return (float)Math.Max(0,Math.Min(1,v));}
    static float EaseOut(double v){return 1-(float)Math.Pow(1-Sat(v),3);}
    static RectangleF R(float x,float y,float w,float h){return new RectangleF(x,y,w,h);}
    static PointF P(float x,float y){return new PointF(x,y);}
    static GraphicsPath Round(RectangleF r,float radius){
        var p=new GraphicsPath();float d=Math.Min(2*radius,Math.Min(r.Width,r.Height));
        if(d<1){p.AddRectangle(r);return p;}
        p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);
        p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);
        p.CloseFigure();return p;
    }
    static void Fill(Graphics g,RectangleF r,Color c,float radius=0){
        using(var b=new SolidBrush(c))using(var p=Round(r,radius))g.FillPath(b,p);
    }
    static void Frame(Graphics g,RectangleF r,Color c,float width,float radius){
        using(var b=new Pen(c,width))using(var p=Round(r,radius))g.DrawPath(b,p);
    }
    static void Shade(Graphics g,RectangleF r,Color a,Color b,float angle,float radius){
        using(var l=new LinearGradientBrush(r,a,b,angle))
        using(var p=Round(r,radius))g.FillPath(l,p);
    }
    static void Oval(Graphics g,Color c,float x,float y,float rx,float ry){
        using(var b=new SolidBrush(c))g.FillEllipse(b,x-rx,y-ry,rx*2,ry*2);
    }
    static void Stroke(Graphics g,Color c,float thickness,params PointF[] pts){
        using(var pen=new Pen(c,thickness){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})g.DrawLines(pen,pts);
    }
    static void Spark(Graphics g,float x,float y,float r,Color c){
        using(var p=new GraphicsPath()){
            p.AddBezier(x,y-r,x+.11f*r,y-.26f*r,x+.15f*r,y-.12f*r,x+.79f*r,y);
            p.AddBezier(x+.79f*r,y,x+.15f*r,y+.12f*r,x+.11f*r,y+.26f*r,x,y+r);
            p.AddBezier(x,y+r,x-.11f*r,y+.26f*r,x-.15f*r,y+.12f*r,x-.79f*r,y);
            p.AddBezier(x-.79f*r,y,x-.15f*r,y-.12f*r,x-.11f*r,y-.26f*r,x,y-r);
            using(var b=new SolidBrush(c))g.FillPath(b,p);
        }
    }
    static void Paw(Graphics g,float x,float y,float size,Color c,float rotate){
        var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(rotate);g.ScaleTransform(size/36,size/36);
        Oval(g,c,-14,-3.5f,3.7f,5.1f);Oval(g,c,-5.6f,-11,4.1f,5.6f);
        Oval(g,c,5.6f,-11,4.1f,5.6f);Oval(g,c,14,-3.5f,3.7f,5.1f);
        using(var path=new GraphicsPath()){
            path.AddBezier(-12,11,-16,5,-5,-4,0,-4);
            path.AddBezier(0,-4,5,-4,16,5,12,11);
            path.AddBezier(12,11,9,16,4,12,0,12);
            path.AddBezier(0,12,-4,12,-9,16,-12,11);
            using(var b=new SolidBrush(c))g.FillPath(b,path);
        }
        g.Restore(state);
    }
    Font Type(int size,bool bold){
        int key=bold?-size:size;Font f;
        if(!fonts.TryGetValue(key,out f))fonts[key]=f=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        return f;
    }
    void Label(Graphics g,string value,RectangleF zone,int size,Color color,bool bold=false,int align=0){
        if(CardCaption.HasIcons(value)){
            CardCaption.Draw(g,value,zone,Type(size,bold),color,align,fonts);
            return;
        }
        using(var brush=new SolidBrush(color))
        using(var fmt=new StringFormat(StringFormat.GenericTypographic)){
            fmt.Alignment=align==0?StringAlignment.Center:align<0?StringAlignment.Near:StringAlignment.Far;
            fmt.LineAlignment=StringAlignment.Center;fmt.FormatFlags|=StringFormatFlags.NoWrap|StringFormatFlags.NoClip;
            var font=Type(size,bold);
            if(value.Length*size>zone.Width){
                float width=g.MeasureString(value,font,2000,fmt).Width;
                if(width>zone.Width)font=Type(Math.Max(9,(int)(size*zone.Width/width)),bold);
            }
            g.DrawString(value,font,brush,zone,fmt);
        }
    }
    static void Drop(Graphics g,RectangleF box,float radius,int strength=1){
        for(int i=10;i>=2;i-=2){
            var r=box;r.Offset(0,i*.64f+1);r.Inflate(i*.6f,i*.6f);
            Fill(g,r,A(C(0x6f4227),(12-i)*strength),radius+i*.6f);
        }
    }
    static void Sheen(Graphics g,RectangleF box,double phase,int alpha,float radius){
        var state=g.Save();
        using(var cut=Round(box,radius))g.SetClip(cut,CombineMode.Intersect);
        float x=box.Left+(box.Width*1.95f)*(float)phase-box.Width*.54f;
        float span=box.Width*.39f;
        var r=R(-span*.5f,-box.Height,span,2*box.Height);
        g.TranslateTransform(x,box.Top+box.Height*.5f);g.RotateTransform(21);
        using(var b=new LinearGradientBrush(r,Color.Transparent,Color.Transparent,0f)){
            b.InterpolationColors=new ColorBlend{
                Positions=new[]{0f,.2f,.5f,.7f,1f},
                Colors=new[]{A(Color.White,0),A(C(0xffeb9f),alpha/2),A(Color.White,alpha),A(C(0xabffff),alpha/2),A(Color.White,0)}};
            g.FillRectangle(b,r);
        }
        g.Restore(state);
    }
    static void Leaf(Graphics g,float x,float y,float r,float angle,Color c){
        var state=g.Save();g.TranslateTransform(x,y);g.RotateTransform(angle);
        using(var p=new GraphicsPath()){
            p.AddBezier(0,0,-r*.6f,-r*.25f,-r*.3f,-r*.85f,0,-r);
            p.AddBezier(0,-r,r*.37f,-r*.68f,r*.35f,-r*.33f,0,0);
            using(var b=new SolidBrush(c))g.FillPath(b,p);
        }
        g.Restore(state);
    }
    // Landscape coordinates always span 240 x 200. Reuse these on the packet
    // and cards so the art direction survives changing format and DPI.
    static void Scene(Graphics g,RectangleF r,int set,int seed,bool gold){
        var s=g.Save();g.SetClip(r,CombineMode.Intersect);
        g.TranslateTransform(r.X,r.Y);g.ScaleTransform(r.Width/240,r.Height/200);
        var a=gold?C(0xf9b943):light[set];var b=gold?C(0xfff5ba):pale[set];
        var d=gold?C(0xad5616):dark[set];var m=gold?C(0xe98b28):mid[set];
        Shade(g,R(0,0,240,200),a,b,90,0);
        float sun=115+seed%16;
        Oval(g,A(milk,186),sun,96,78,78);
        using(var p=new Pen(A(milk,150),1.5f))g.DrawEllipse(p,sun-84,12,168,168);
        if(set==0){
            for(int i=0;i<2;i++){
                float x=i==0?1:209,y=i==0?67:95;
                Oval(g,A(milk,189),x,y,28,13);Oval(g,A(milk,213),x+26,y+2,17,11);
                Fill(g,R(x-19,y+2,60,8),A(milk,220),4);
            }
        }
        if(set==2)for(int i=0;i<7;i++){
            float x=i%2==0?18+3*i:220-i*2,y=35+19*i,radius=3+(i*5)%9;
            using(var p=new Pen(A(milk,202),1.3f))g.DrawEllipse(p,x-radius,y-radius,2*radius,2*radius);
            Oval(g,milk,x-2,y-2,1.5f,1.5f);
        }
        for(int j=0;j<2;j++)for(int i=0;i<5;i++){
            float x=j==0?3+i*10:237-i*10;
            Leaf(g,x,174,((i+1)*17+seed%25)%57+21,(j==0?1:-1)*(i%2==0?15:-24),A(i%2==0?m:d,136));
        }
        Oval(g,A(m,121),-5,206,149,76);Oval(g,A(d,114),231,215,165,77);
        Oval(g,A(b,245),122,206,195,50);
        Oval(g,A(d,48),121,165,70,9);
        for(int i=0;i<8;i++){
            float x=7+(i*63+seed%65)%226;
            Spark(g,x,18+(i*29+seed%37)%114,3+(i*3)%7,milk);
        }
        g.Restore(s);
    }
    void Portrait(Graphics g,int key,int id,PetLook look,RectangleF r,double yaw){
        if(id<0){Paw(g,r.X+r.Width*.5f,r.Y+r.Height*.5f,r.Width*.36f,A(ink,90),-16);return;}
        Bitmap image;
        if(!portraits.TryGetValue(key,out image)){
            if(portraits.Count>=24)ClearImages();
            renderer.CardState="sit";renderer.CardSeconds=-1;
            image=AnimalBook.Portrait(renderer,id,look,yaw,true);portraits[key]=image;
        }
        g.DrawImage(image,r);
    }
    readonly Bitmap[] jackets=new Bitmap[4];
    void Jacket(Graphics g,int k,JacketPose pose){
        if(jackets[k]==null){
            var sheet=new Bitmap(540,772,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using(var printer=Graphics.FromImage(sheet)){
                PenKit.Quality(printer);printer.ScaleTransform(2,2);
                PrintJacket(printer,k);
            }
            jackets[k]=sheet;
        }
        if(!DrawFlatJacket(g,k,pose))g.DrawImage(jackets[k],R(0,0,270,386));
    }
    void PrintJacket(Graphics g,int seriesId){
        int k=seriesId;
        RectangleF outer=R(0,0,270,386);
        Color top=mid[k],low=dark[k];
        Shade(g,outer,top,low,66,4);
        var st=g.Save();g.SetClip(R(5,35,260,314),CombineMode.Intersect);
        Oval(g,A(milk,32),135,184,156,156);
        Oval(g,A(milk,38),135,184,136,136);
        Oval(g,milk,135,185,118,118);
        var crop=g.Save();
        using(var mask=new GraphicsPath()){
            mask.AddEllipse(20,70,230,230);
            g.SetClip(mask,CombineMode.Intersect);
        }
        Scene(g,R(14,70,242,230),k,k*13,false);
        g.Restore(crop);
        var cover=book.Sets[k].Cover(k);
        if(cover==null)Paw(g,135,173,93,low,-18);
        else if(cover.Kind==RewardKind.Figure)Figure(g,cover.Style,R(38,89,194,184));
        else Portrait(g,-cover.Id-2,cover.Id,PetLook.Original(cover.Id),R(30,74,210,210),-.36);
        for(int n=0;n<2;n++){
            float x=n==0?27:242;
            Spark(g,x,n==0?117:230,12,milk);Spark(g,x+6,n==0?99:212,5,milk);
        }
        // Printed pennant crosses the round illustration.
        Shade(g,R(-1,274,272,79),low,top,18,0);
        Fill(g,R(0,272,270,2),A(milk,180));
        Label(g,book.Sets[k].Name,R(16,275,238,49),32,milk,true);
        Label(g,book.Sets[k].Code+"     /     05 CARDS",R(18,319,234,24),12,milk,true);
        g.Restore(st);
        Label(g,"PawCursor",R(48,26,174,36),23,milk,true);
        Paw(g,54,45,19,milk,-18);Spark(g,211,44,9,milk);
        for(int j=0;j<2;j++){
            int y=j==0?0:352;
            Shade(g,R(0,y,270,j==0?22:34),A(ink,60),A(milk,49),90,0);
            for(int i=2;i<269;i+=4){
                Fill(g,R(i,y+1,1,j==0?20:32),A(milk,74));
                Fill(g,R(i+1,y+1,1,j==0?20:32),A(ink,44));
            }
        }
        float[] stops={0,.025f,.056f,.077f,.19f,.43f,.48f,.76f,.93f,.958f,.978f,1};
        using(var b=new LinearGradientBrush(outer,Color.Transparent,Color.Transparent,0f)){
            b.InterpolationColors=new ColorBlend{Positions=stops,
                Colors=new[]{A(ink,82),A(milk,72),A(ink,28),A(milk,22),A(ink,0),A(ink,0),A(milk,19),A(ink,0),A(ink,28),A(milk,88),A(ink,28),A(milk,67)}};
            g.FillRectangle(b,outer);
        }
        Frame(g,outer,A(low,83),1,4);
    }
    void Packet(Graphics g,int k,float cx,float cy,float scale,float tilt,bool active,float rip,float loose=0){
        var s=g.Save();g.TranslateTransform(cx,cy);g.RotateTransform(tilt);g.ScaleTransform(scale,scale);g.TranslateTransform(-135,-193);
        // Don't darken the opening above the torn edge. The opaque body
        // also hides most of the five translucent shadow layers.
        var shade=g.Save();
        g.SetClip(rip>0?R(3,68,264,314):R(3,4,264,378),CombineMode.Exclude);
        if(rip>0)g.SetClip(R(-10,-12,10+270*rip,76),CombineMode.Exclude);
        Drop(g,loose>0?R(0,64,270,322):R(0,0,270,386),5,2);
        g.Restore(shade);
        double sheen=reduce?.34:(now*.23+k*.27)%1;
        if(rip<=0){
            bool sliding=!active&&(book.Pending||Delivering&&scale==.76f);
            bool moving=!reduce&&(active||Delivering&&!sliding);
            Jacket(g,k,sliding?JacketPose.Slide:moving?JacketPose.Tilt:JacketPose.Still);
            Sheen(g,R(0,0,270,386),sheen,active?76:54,3);
        }else{
            float edge=270*rip;
            using(var mask=new GraphicsPath()){
                var pts=new System.Collections.Generic.List<PointF>{P(0,0),P(edge,0),P(edge,63)};
                for(int i=0;i<=42;i++)pts.Add(P(edge*(42-i)/42,62+(i%2)*3));
                mask.AddPolygon(pts.ToArray());
                var part=g.Save();g.SetClip(mask,CombineMode.Exclude);Jacket(g,k,JacketPose.Slide);g.Restore(part);
                part=g.Save();
                if(loose>0){
                    // Release the serrated strip instead of dragging the
                    // detached seal back down with the empty sleeve.
                    g.TranslateTransform((k<2?1:-1)*106*loose,-(cy-341)/scale-296*loose);
                }
                g.TranslateTransform(edge,62);g.RotateTransform(10*rip-24*loose);g.TranslateTransform(-edge,-62);
                Fill(g,R(0,6,edge,61),A(ink,(int)(23*(1-loose))),5);
                g.SetClip(mask,CombineMode.Intersect);
                g.DrawImage(jackets[k],R(0,0,270,68),R(0,0,540,136),GraphicsUnit.Pixel);
                g.Restore(part);
            }
        }
        if(active&&loose<=0){
            using(var pen=new Pen(A(milk,203),1.7f){DashPattern=new[]{3f,3f}})g.DrawLine(pen,270*rip,63,265,63);
            float x=7+256*rip;
            if(rip>.06f&&rip<1&&!reduce){
                for(int i=0;i<11;i++){
                    float age=(float)Ease.Fraction(rip*4+i*.387);
                    float px=x-(18+age*(35+(i*17)%41)),py=61-(float)Math.Sin(age*Math.PI)*(11+i*2)+age*age*36;
                    if(px<0)continue;
                    if(i%3==0)Spark(g,px,py,(1-age)*8+2,milk);
                    else Stroke(g,A(i%2==0?light[k]:milk,191),2,P(px,py),P(px-4,py+(i%2==0?3:-3)));
                }
            }
            Oval(g,A(ink,37),x,65,16,16);Oval(g,milk,x,63,16,16);
            Stroke(g,dark[k],2.4f,P(x-6,63),P(x+6,63));Stroke(g,dark[k],2.4f,P(x+1,58),P(x+6,63),P(x+1,68));
        }
        g.Restore(s);
    }
}
#endif
