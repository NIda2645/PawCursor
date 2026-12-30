#if PAW_CARD_LAB
using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

// Separate offline entry point. No installed profile, live desktop, or audio.
// Pass an output directory for contact sheets, plus ffmpeg.exe for the film.
internal sealed partial class Cat
{
    internal RectangleF WardrobeBounds()
    {
        float k=1f/samples;
        return RectangleF.FromLTRB((xMin-radius-1)*k-X0,(yMin-radius-1)*k-Y0,
            (xMax+radius+1)*k-X0,(yMax+radius+1)*k-Y0);
    }
}

internal static class CardWearReel
{
    const int W=1920,H=1080,Rate=30,Frames=144,Mix=10;
    const PixelFormat Format=PixelFormat.Format32bppPArgb;
    // A positive pet is a Home partner. Zero and negative numbers address
    // stock coats. Each item appears exactly once on its model and again
    // on the shelf directly under that model, in the same simulation time.
    static readonly string[] Chapters={
        "游乐园开门啦","甜点出炉","果园来信","风吹向日葵","蘑菇小径","花房下午茶",
        "向灯塔出发","浪花与纸船","珊瑚海底","池塘月色","第一场雪","唱片小店",
        "森林列车","魔法夜游","新春马戏团","云端旅行","星际漫游","小小发饰","彩虹与月亮"};
    static readonly int[,] Cast={
        { 0,34,32,  1,32,14}, { 7,13,10,  2, 4, 7}, {10, 1,11, 40,17,13},
        { 6,11, 2, 13,15, 5}, { 8, 2, 9, 33, 3,22}, { 9,14,27, 30, 8,24},
        {25, 5,25, 27,30,28}, {26,12, 3, 18,28,23}, {-3,26,26, 29,27,18},
        {35,33,31, 28,21, 1}, { 5,29, 4,  4,103,101}, {38,31,29, 3,102,104},
        {34,19,30, 32,25,16}, {-1,18,15, 36,20,19}, {17,22,17, 37, 6,21},
        {31,16,102,11,23,12}, {20, 7, 6, 42,24,20}, {12,101,0, 19,104,0},
        {39, 9, 8, -2,10,103}
    };
    static readonly int[] Theme={0,1,2,2,1,0,3,3,3,4,3,0,2,4,1,3,4,2,4};
    static readonly int[] Sky={0xffddc8,0xffd8d9,0xe4ecc9,0xc5e8f5,0xe0dcfa};
    static readonly int[] Accent={0xa44332,0xad3e5e,0x406e45,0x256b80,0x6850a1};
    static readonly int[] Edge={0xee8961,0xf18a8c,0x95b875,0x64b9ce,0xaf96df};
    static readonly int[] Floor={0xffedda,0xffedde,0xffefcf,0xf8f1dc,0xfce9df};
    static readonly int[] Tint={0xffefd9,0xffefdf,0xf8f2cb,0xffefc8,0xfaebff};
    static readonly Color Milk=Color.FromArgb(255,253,246),Ink=Color.FromArgb(46,45,67);
    static Color C(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
    static Color A(Color c,int a){return Color.FromArgb(a,c);}
    static Color Blend(Color a,Color b,double t){
        return Color.FromArgb((int)Ease.Mix(a.R,b.R,t),(int)Ease.Mix(a.G,b.G,t),(int)Ease.Mix(a.B,b.B,t));
    }
    static void Quality(Graphics g){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.CompositingQuality=CompositingQuality.HighQuality;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode=PixelOffsetMode.HighQuality;
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
    }
    static void Oval(Graphics g,Color c,float x,float y,float rx,float ry){
        using(var brush=new SolidBrush(c))g.FillEllipse(brush,x-rx,y-ry,rx*2,ry*2);
    }
    static void Stroke(Graphics g,Color c,float line,float x,float y,float u,float v){
        using(var pen=new Pen(c,line){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(pen,x,y,u,v);
    }
    static void Text(Graphics g,string text,Color c,float size,float x,float y,bool bold=true,float max=600){
        using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
        using(var brush=new SolidBrush(c))
        using(var face=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)){
            float length=g.MeasureString(text,face,900,format).Width;
            if(length>max)throw new InvalidOperationException(text+" too wide "+length+" > "+max);
            g.DrawString(text,face,brush,x,y,format);
        }
    }
    static void Paw(Graphics g,float x,float y,float scale,Color c){
        var previous=g.Save();g.TranslateTransform(x,y);g.RotateTransform(-16);g.ScaleTransform(scale,scale);
        for(int i=0;i<4;i++){
            bool edge=i==0||i==3;
            Oval(g,c,(i-1.5f)*13,edge?-4:-15,edge?5.4f:6.1f,edge?7.8f:8.8f);
        }
        using(var p=new GraphicsPath())using(var brush=new SolidBrush(c)){
            p.AddBezier(-14,6,-7,-6,6,-6,14,6);
            p.AddBezier(14,6,25,25,9,21,0,19);
            p.AddBezier(0,19,-10,21,-25,24,-14,6);g.FillPath(brush,p);
        }
        g.Restore(previous);
    }
    static void Star(Graphics g,float x,float y,float r,Color c){
        var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(r,r);
        using(var p=new GraphicsPath())using(var brush=new SolidBrush(c)){
            p.AddBezier(0,-1,.11f,-.22f,.20f,-.16f,.83f,0);
            p.AddBezier(.83f,0,.20f,.16f,.11f,.22f,0,1);
            p.AddBezier(0,1,-.11f,.22f,-.20f,.16f,-.83f,0);
            p.AddBezier(-.83f,0,-.20f,-.16f,-.11f,-.22f,0,-1);
            g.FillPath(brush,p);
        }
        g.Restore(s);
    }
    static void Leaf(Graphics g,float x,float y,float turn,float scale,Color c){
        var s=g.Save();g.TranslateTransform(x,y);g.RotateTransform(turn);g.ScaleTransform(scale,scale);
        using(var p=new GraphicsPath())using(var brush=new SolidBrush(c)){
            p.AddBezier(0,0,-26,-7,-37,-48,-3,-83);
            p.AddBezier(-3,-83,25,-73,31,-18,0,0);g.FillPath(brush,p);
        }
        Stroke(g,A(Milk,94),2,0,-4,-1,-54);g.Restore(s);
    }
    static void Fronds(Graphics g,bool mirror,Color edge){
        var s=g.Save();
        if(mirror){g.TranslateTransform(W,0);g.ScaleTransform(-1,1);}
        Color sage=Blend(C(0x65aa8a),edge,.14);
        Leaf(g,58,644,12,2.87f,Blend(sage,Milk,.37));
        Leaf(g,65,640,-26,2.32f,sage);
        Leaf(g,65,653,38,2.05f,Blend(sage,Milk,.11));
        Leaf(g,49,654,68,1.97f,Blend(sage,Milk,.45));
        Leaf(g,61,653,-45,1.53f,Blend(sage,Milk,.29));
        using(var brush=new SolidBrush(Blend(edge,C(0xe97645),.37))){
            g.FillPolygon(brush,new[]{new PointF(-20,638),new PointF(124,638),new PointF(102,721),new PointF(2,721)});
            g.FillRectangle(brush,-10,622,140,20);
        }
        Stroke(g,A(Milk,184),4,0,645,115,645);
        g.Restore(s);
    }

    static void Window(Graphics g,int x,Color sky,Color tint){
        using(var arch=new GraphicsPath()){
            arch.AddArc(x-392,133,784,548,180,180);
            arch.AddLine(x+392,407,x+392,596);
            arch.AddLine(x+392,596,x-392,596);
            arch.CloseFigure();
            var region=g.Save();g.SetClip(arch);
            using(var wash=new LinearGradientBrush(new Point(0,130),new Point(0,601),sky,Blend(Milk,tint,.48)))
                g.FillRectangle(wash,x-396,128,792,472);
            for(int i=0;i<2;i++){
                float a=x+(i==0?-260:266),b=330+66*i;
                Color cloud=A(Milk,157);
                using(var puff=new GraphicsPath(FillMode.Winding))using(var brush=new SolidBrush(cloud)){
                    puff.AddEllipse(a-111,b-27,173,51);puff.AddEllipse(a-57,b-63,79,81);
                    puff.AddEllipse(a-102,b-49,73,62);g.FillPath(brush,puff);
                }
            }
            using(var sheen=new SolidBrush(A(Milk,56)))
                for(int i=0;i<2;i++){
                    int k=x+126+i*99,h=i==0?72:25;
                    g.FillPolygon(sheen,new[]{new Point(k,130),new Point(k+h,130),new Point(k+h-290,597),new Point(k-290,597)});
                }
            Oval(g,A(sky,132),x-210,626,395,154);Oval(g,A(Blend(sky,Milk,.39),201),x+290,645,489,138);
            Stroke(g,A(Milk,205),10,x-386,432,x+386,432);
            Stroke(g,A(Milk,205),10,x,141,x,594);
            g.Restore(region);
            using(var rim=new Pen(Blend(sky,Milk,.49),22))g.DrawPath(rim,arch);
            using(var trim=new Pen(Milk,12))g.DrawPath(trim,arch);
        }
    }
    static void Dais(Graphics g,int x,Color edge){
        for(int i=15;i>=0;i--)Oval(g,A(C(0x91523d),4),x,714,368+3*i,71+2*i);
        using(var band=new LinearGradientBrush(new Point(x-407,0),new Point(x+410,0),edge,Milk)){
            var mix=new ColorBlend(5);
            mix.Positions=new[]{0,.22f,.5f,.85f,1};
            mix.Colors=new[]{Blend(edge,Milk,.38),Blend(edge,Milk,.69),Blend(edge,Milk,.86),Blend(edge,Milk,.69),Blend(edge,Milk,.43)};
            band.InterpolationColors=mix;
            g.FillEllipse(band,x-395,629,790,147);
            g.FillRectangle(band,x-395,664,790,39);
        }
        using(var glow=new LinearGradientBrush(new Point(0,571),new Point(0,735),Milk,Blend(Milk,edge,.11))){
            g.FillEllipse(glow,x-395,582,790,143);
        }
        using(var pen=new Pen(Milk,5))g.DrawEllipse(pen,x-393,583,786,142);
        using(var pen=new Pen(A(edge,86),2))g.DrawEllipse(pen,x-363,590,726,127);
    }
    static void ShelfItem(Graphics g,bool top,int key,float x,float width,Color edge){
        float r=width>600?106:99;
        var tint=top?C(0xffedd9):C(0xe0f2f1);
        var label=top?C(0xa54a28):C(0x20726e);
        string title=Rewards.Label(top?RewardKind.Head:RewardKind.Neck,key);
        Oval(g,tint,x,932,r,r);
        using(var pen=new Pen(A(Milk,166),3))g.DrawEllipse(pen,x-r+8,940-r,2*r-16,2*r-16);
        Text(g,top?"头饰":"颈饰",label,24,x+152,899);
        Stroke(g,A(label,84),2,x+193,899,x+244,899);
        float len=title.Length*(width>600?40:35);
        Text(g,title,Ink,width>600?40:35,x+127+len/2,955,true,width-221);
    }
    static void DrawRoom(Graphics g,int page,Actor[] pair){
        Quality(g);
        int k=Theme[page];
        Color sky=C(Sky[k]),edge=C(Edge[k]),ink=C(Accent[k]),tint=C(Tint[k]);
        using(var wall=new LinearGradientBrush(new Point(0,0),new Point(0,610),Milk,Blend(Milk,sky,.56)))
            g.FillRectangle(wall,0,0,W,617);
        foreach(int x in new[]{498,1422})Window(g,x,sky,tint);
        using(var wood=new LinearGradientBrush(new Point(0,576),new Point(0,822),Blend(C(Floor[k]),edge,.23),C(Floor[k])))
            g.FillRectangle(wood,0,575,W,260);
        for(int i=-5;i<=5;i++)Stroke(g,A(Milk,81),3,960+i*193,578,960+i*267,815);
        Stroke(g,Milk,10,0,575,1920,575);
        Stroke(g,A(edge,79),3,0,582,1920,582);
        for(int sign=0;sign<2;sign++){
            float l=sign==0?61:1859;
            Stroke(g,Blend(edge,Milk,.24),3,l,0,l,215);
            Star(g,l,224,26,edge);Star(g,l+(sign==0?29:-29),264,11,edge);
            Fronds(g,sign!=0,edge);
        }
        foreach(int x in new[]{498,1422}){
            Dais(g,x,edge);
            string animal=pair[x<960?0:1].Name;
            Text(g,animal,ink,28,x,750,true,421);
            float dx=animal.Length*14+32;
            Oval(g,edge,x-dx,751,4,4);Oval(g,edge,x+dx,751,4,4);
        }
        Paw(g,135,64,1.05f,C(0xf16a38));
        Text(g,"PawCursor",Ink,35,270,61);
        Stroke(g,A(Ink,63),2,392,43,392,80);
        Text(g,"伙伴衣橱",ink,29,477,63);
        Text(g,Chapters[page],Ink,54,960,61);
        Star(g,960-Chapters[page].Length*27-51,60,21,edge);
        Star(g,960+Chapters[page].Length*27+51,60,21,edge);
        Text(g,(page+1).ToString("00")+"  /  "+Chapters.Length,ink,28,1740,61);
        for(int i=0;i<Chapters.Length;i++){
            float x=1391+i*13.1f;
            Oval(g,i<=page?ink:Blend(Milk,ink,.20),x,62,4.3f,4.3f);
        }
        using(var brush=new SolidBrush(Milk))g.FillRectangle(brush,0,812,W,H-812);
        Stroke(g,edge,5,0,813,W,813);
        for(int i=0;i<2;i++){
            var actor=pair[i];
            ShelfItem(g,true,actor.Head,actor.RackX(true),actor.Neck==0?810:447,edge);
            if(actor.Neck!=0)ShelfItem(g,false,actor.Neck,actor.RackX(false),447,edge);
        }
        Stroke(g,A(ink,65),2,960,862,960,1009);
    }
    sealed class Actor:IDisposable
    {
        internal readonly int Head,Neck,Side,Pet,Id;
        internal readonly string Name;
        readonly double offset;
        readonly PetLook look;
        readonly Cat model=new Cat(6);
        readonly Cat display=new Cat(3);
        readonly int mid;
        readonly float span;
        readonly bool right;
        readonly int page;
        float x,y,zoom;
        internal float RackX(bool head){return (Side==0?164:1088)+(Neck==0?196:head?0:441);}
        internal Actor(int page,int side){
            Side=side;this.page=page;right=side!=0;mid=right?1422:498;
            Pet=Cast[page,side*3];Head=Cast[page,side*3+1];Neck=Cast[page,side*3+2];
            Id=Pet>0?CardHome.BaseId(Pet):-Pet;
            Name=Pet>0?CardHome.Name(Pet):Locale.Get(0).Coats[Id];
            var costume=Pet>0?CardHome.Look(Pet):PetLook.Original(Id);
            Rewards.Wear(ref costume,RewardKind.Head,Head);
            Rewards.Wear(ref costume,RewardKind.Neck,Neck);
            // Match the classic shelf swatches, including a species whose
            // normal scarf or ribbon would otherwise inherit a different dye.
            if(Head>=101)costume[6]=PetLook.Original(0).Colour(0,6);
            if(Neck>=101)costume[7]=PetLook.Original(0).Colour(0,7);
            if(!Rewards.ValidLook(Id,costume))throw new InvalidOperationException("Unavailable outfit "+Name+" "+Head+" / "+Neck);
            look=costume;offset=.18+.19*side+.053*(page%6);
            span=(float)(.97+.05*((page+side)%4));
            model.Preview=costume;
        }
        Posture Pose(Cat cat,double t){
            double clock=t+offset,delay=Side*.19+.03*(page%3);
            double turn=Ease.Window(t,.96+delay,2.49+delay,2.85+delay,4.32+delay);
            double height=.12+.68*Ease.Window(t,.84+delay,2.23+delay,3.04+delay,4.37+delay);
            var pose=Moves.Sit(clock,false);
            var stand=Moves.Idle(clock);
            var spec=AnimalBook.Get(Id);
            if(spec!=null){
                AnimalMotion.Expression(spec,ref pose,"sit",clock);
                AnimalMotion.Expression(spec,ref stand,"idle",clock);
            }
            pose=Posture.Mix(pose,stand,height);
            double sign=right?-1:1;
            pose.yaw=sign*(.125+span*turn+.115*Math.Sin(clock*1.67));
            pose.look.x+=sign*.083*Math.Sin(2.07*clock+.9);
            pose.look.y-=.055+.045*Math.Sin(2.6*clock+.63);
            pose.look.z+=.071*Math.Sin(clock*1.84);
            pose.open*=1-.99*Ease.Pulse(t,.77+.47*Side+.043*(page%4),.115);
            pose.open*=1-.97*Ease.Pulse(t,3.82-.45*Side+.05*(page%4),.118);
            cat.CardState=height>.47?"idle":"sit";cat.CardSeconds=-1;cat.CardReduced=false;
            return pose;
        }
        internal void Measure(Cat scout,Graphics scratch){
            RectangleF union=RectangleF.Empty;
            scout.Preview=look;
            for(int i=0;i<=24;i++){
                double t=i*.2;
                scout.Draw(scratch,Id,Pose(scout,t),t+offset);
                var box=scout.WardrobeBounds();
                union=i==0?box:RectangleF.Union(union,box);
            }
            zoom=Math.Min(7.22f,Math.Min(727/union.Width,522/union.Height));
            x=mid-(union.Left+union.Right)*zoom*.5f;
            y=697-union.Bottom*zoom;
        }
        internal void Draw(Graphics g,int tick){
            double t=tick/(double)Rate;
            var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(zoom,zoom);
            model.Draw(g,Id,Pose(model,t),t+offset);g.Restore(s);
            var box=model.WardrobeBounds();
            if(box.Left*zoom+x<mid-414||box.Right*zoom+x>mid+414||box.Top*zoom+y<124||box.Bottom*zoom+y>726)
                throw new InvalidOperationException("Tight model "+Name+" "+tick+" "+(box.Top*zoom+y)+" / "+(box.Bottom*zoom+y));
            float r=Neck==0?102:94;
            display.WearPreview(g,new RectangleF(RackX(true)-r,932-r,r*2,r*2),true,Head,t+offset,false);
            if(Neck!=0)display.WearPreview(g,new RectangleF(RackX(false)-r,932-r,r*2,r*2),false,Neck,t+offset,false);
        }
        public void Dispose(){model.Dispose();display.Dispose();}
    }

    sealed class Scene:IDisposable
    {
        readonly Actor[] pair;
        readonly Bitmap room=new Bitmap(W,H,Format);
        internal Scene(int page){
            pair=new[]{new Actor(page,0),new Actor(page,1)};
            using(var scout=new Cat(2))using(var temp=new Bitmap(12,12,Format))using(var test=Graphics.FromImage(temp)){
                foreach(var actor in pair)actor.Measure(scout,test);
            }
            using(var g=Graphics.FromImage(room))DrawRoom(g,page,pair);
        }
        internal void Frame(Graphics g,int frame){
            g.DrawImageUnscaled(room,0,0);
            foreach(var actor in pair)actor.Draw(g,frame);
            g.Flush();
        }
        public void Dispose(){foreach(var actor in pair)actor.Dispose();room.Dispose();}
    }
    static void Inventory(){
        var worn=new HashSet<int>();
        if(Chapters.Length!=Cast.GetLength(0)||Theme.Length!=Chapters.Length)throw new InvalidDataException();
        for(int page=0;page<Chapters.Length;page++)for(int column=0;column<2;column++)
            for(int slot=0;slot<2;slot++){
                int id=Cast[page,column*3+slot+1];
                if(id==0)continue;
                if(!Rewards.Valid(slot==0?RewardKind.Head:RewardKind.Neck,id)||!worn.Add(slot*1000+id))
                    throw new InvalidDataException("Duplicate or invalid item "+id);
            }
        if(worn.Count!=CardWear.HeadCount+CardWear.NeckCount+8)throw new InvalidDataException("Missing item");
        Console.WriteLine("Validated "+worn.Count+" distinct items in "+Chapters.Length+" scenes");
    }
    static void Dissolve(Graphics g,Bitmap previous,int frame){
        var alpha=new ColorMatrix();alpha.Matrix33=(float)(1-Ease.Ramp(frame+1,0,Mix+1));
        using(var attrs=new ImageAttributes()){
            attrs.SetColorMatrix(alpha);
            g.DrawImage(previous,new Rectangle(0,0,W,H),0,0,W,H,GraphicsUnit.Pixel,attrs);
        }
        g.Flush();
    }
    static void Render(string dest,Stream pipe){
        Inventory();
        int written=0;
        var clock=Stopwatch.StartNew();
        int[] samples={13,77};
        var data=pipe==null?null:new byte[W*H*4];
        var area=new Rectangle(0,0,W,H);
        using(var sheet=new Bitmap(4*480,5*270,Format))
        using(var full=Graphics.FromImage(sheet))
        using(var layer=new Bitmap(W,H,Format))
        using(var before=new Bitmap(W,H,Format))
        using(var back=Graphics.FromImage(before))
        using(var canvas=Graphics.FromImage(layer)){
            full.Clear(Milk);Quality(full);Quality(canvas);Quality(back);
            Scene previous=null;
            try{
                for(int page=0;page<Chapters.Length;page++){
                    var current=new Scene(page);
                    try{
                        int limit=Frames-(page+1==Chapters.Length?0:Mix);
                        for(int i=0;i<limit;i++){
                            if(pipe==null&&Array.IndexOf(samples,i)<0)continue;
                            current.Frame(canvas,i);
                            if(pipe!=null&&previous!=null&&i<Mix){
                                previous.Frame(back,Frames-Mix+i);
                                Dissolve(canvas,before,i);
                                if(i==Mix-1){previous.Dispose();previous=null;}
                            }
                            if(i==13){
                                full.DrawImage(layer,new Rectangle(page%4*480,page/4*270,480,270),area,GraphicsUnit.Pixel);
                                if(page==0||page==7||page==12||page==18)
                                    layer.Save(Path.Combine(dest,"试衣-"+(page+1).ToString("00")+".png"),ImageFormat.Png);
                            }
                            if(i==77&&page==6)layer.Save(Path.Combine(dest,"航海-转身.png"),ImageFormat.Png);
                            if(pipe==null)continue;
                            var pixels=layer.LockBits(area,ImageLockMode.ReadOnly,Format);
                            try{Marshal.Copy(pixels.Scan0,data,0,data.Length);}finally{layer.UnlockBits(pixels);}
                            pipe.Write(data,0,data.Length);written++;
                        }
                    }
                    catch{current.Dispose();throw;}
                    if(previous!=null)previous.Dispose();previous=current;
                    Console.WriteLine("Scene "+(page+1)+" / "+Chapters.Length+"   "+Chapters[page]+"   "+written+" frames   "+clock.Elapsed.TotalSeconds.ToString("F1")+" s");
                }
            }finally{if(previous!=null)previous.Dispose();}
            int count=Frames*Chapters.Length-Mix*(Chapters.Length-1);
            if(pipe!=null&&written!=count)throw new InvalidDataException("Incomplete reel");
            Text(full,"PawCursor   ·   伙伴衣橱",Ink,30,1680,1189);
            Text(full,"38 件头饰   /   36 件颈饰",C(0x9f4a40),24,1680,1240);
            full.Flush();sheet.Save(Path.Combine(dest,"穿戴全览.png"),ImageFormat.Png);
            Console.WriteLine("Duration "+count/(double)Rate+" s at "+Rate+" fps");
        }
    }

    [STAThread] static int Main(string[] args){
        try{
            var root=AppDomain.CurrentDomain.BaseDirectory;
            var dir=Path.GetFullPath(args.Length>0?args[0]:Path.Combine(root,"wear-reel"));
            Directory.CreateDirectory(dir);
            if(args.Length<2){Render(dir,null);return 0;}
            string output=Path.Combine(dir,"PawCursor-74件穿戴.mp4");
            string flags="-hide_banner -loglevel error -y -f rawvideo -pix_fmt bgra -video_size "+
                W+"x"+H+" -framerate "+Rate+" -i pipe:0 -an -c:v libx264 -preset veryfast "+
                "-threads 4 -crf 16 -pix_fmt yuv420p -vf scale=out_color_matrix=bt709:out_range=tv "+
                "-colorspace bt709 -color_primaries bt709 -color_trc bt709 -color_range tv -movflags +faststart \""+output+"\"";
            using(var ff=Process.Start(new ProcessStartInfo(args[1],flags){
                UseShellExecute=false,RedirectStandardInput=true,CreateNoWindow=true})){
                try{Render(dir,ff.StandardInput.BaseStream);}
                finally{ff.StandardInput.Close();ff.WaitForExit();}
                if(ff.ExitCode!=0)throw new InvalidOperationException("ffmpeg exit "+ff.ExitCode);
            }
            Console.WriteLine(output);return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
#endif
