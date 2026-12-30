#if PAW_CARD_LAB
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Runtime.InteropServices;

// Playback of the desktop position solver in an isolated presentation scene.
// The two animals get only a cursor (no edited poses or time-stretched frames).
internal static class CardWaterReel
{
    const int Width=1920,Height=1080,Frames=360,Rate=30,Side=658;
    static readonly GroveKind[] order={GroveKind.Jellyfish,GroveKind.Octopus,GroveKind.Seal,GroveKind.Shark,GroveKind.Axolotl,GroveKind.Turtle};
    static readonly string[] names={"水母","章鱼","海豹","鲨鱼","美西螈","小乌龟"};
    static readonly string[] notes={"收伞，滑行，再舒展","腕足随水流向后卷","前鳍划水，后鳍摆动","尾鳍左右摆动","收起小脚，长尾推水","前后脚在水里划桨"};
    static readonly string[] topics={"月光浅湾","穿过蓝海","溪流来客"};
    static readonly Color[] top={C(0x246481),C(0x138aaa),C(0x288888)};
    static readonly Color[] bottom={C(0x22294b),C(0x142d53),C(0x183949)};
    static readonly Color[] accent={C(0xbff4ed),C(0xf5dc97),C(0xc6f8ae)};
    static int Id(GroveKind kind){
        for(int i=0;i<Cat.CoatCount;i++){
            var a=AnimalBook.Get(i);if(a!=null&&a.Guest==kind)return i;
        }
        throw new InvalidDataException(kind.ToString());
    }
    static Color C(int x){return Color.FromArgb(unchecked((int)0xff000000)|x);}
    static void Text(Graphics g,string text,float s,float x,float y,Color c,bool strong=true){
        using(var font=new Font("Microsoft YaHei UI",s,strong?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(c))g.DrawString(text,font,brush,x,y);
    }
    static void Dot(Graphics g,float x,float y,float r,Color c){
        using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,r*2,r*2);
    }
    static void Kelp(Graphics g,float x,float y,float len,float lean,float width,Color tint){
        using(var path=new GraphicsPath())
        using(var b=new SolidBrush(tint)){
            path.AddBezier(x,y,x+lean-width,y-len*.33f,x-width,y-len*.67f,x+lean,y-len);
            path.AddBezier(x+lean,y-len,x+width,y-len*.66f,x+lean+width,y-len*.35f,x,y);
            g.FillPath(b,path);
        }
    }
    static void Reef(Graphics g,int page){
        Rectangle frame=new Rectangle(0,0,Width,Height);
        using(var b=new LinearGradientBrush(frame,top[page],bottom[page],90f))g.FillRectangle(b,frame);
        g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        var rnd=new Random(435+page);
        for(int k=0;k<10;k++){
            int x=66+k*226+rnd.Next(156),w=rnd.Next(36,155);
            var a=Color.FromArgb(rnd.Next(6,26),accent[page]);
            using(var ray=new LinearGradientBrush(frame,a,Color.Transparent,70f)){
                g.FillPolygon(ray,new[]{new Point(x,0),new Point(x+w,0),new Point(x-323+w*2,1080),new Point(x-355,1080)});
            }
        }
        for(int i=0;i<12;i++){
            float y=53+i*6;
            using(var pen=new Pen(Color.FromArgb(9+i%2*3,accent[page]),2)){
                g.DrawBezier(pen,0,y,620,y-90+i*8,1034,y+64,Width,y-34);
            }
        }
        for(int i=0;i<3;i++){
            Color dark=Color.FromArgb(45+55*i,C(0x091d38));
            using(var b=new SolidBrush(dark)){
                g.FillEllipse(b,-125,955+38*i,1227,312);
                g.FillEllipse(b,490,911+i*56,1630,355);
            }
        }
        for(int i=0;i<50;i++){
            float x=rnd.Next(410),h=(float)(.31+.69*Math.Pow((410-x)/410.0,2))*rnd.Next(80,310);
            if(i%2==1)x=Width-x;
            float dir=x<Width/2?1:-1;
            Kelp(g,x,1082,h,dir*rnd.Next(-77,110),rnd.Next(9,29),Color.FromArgb(rnd.Next(60,147),i%3==0?C(0x3691a4):C(0x0c526a)));
        }
        for(int i=0;i<2;i++){
            float y=348+421*i;
            Text(g,"0"+(page*2+i+1),25,103,y-93,accent[page]);
            using(var pen=new Pen(Color.FromArgb(77,accent[page]),2))g.DrawLine(pen,153,y-74,285,y-74);
            Text(g,names[page*2+i],51,97,y-48,Color.White);
            Text(g,notes[page*2+i],25,102,y+39,Color.FromArgb(221,Color.White),false);
        }
        using(var pen=new Pen(Color.FromArgb(33,Color.White),1.76f))g.DrawLine(pen,105,567,1814,567);
        using(var b=new SolidBrush(Color.FromArgb(147,C(0x082236))))g.FillRectangle(b,0,0,Width,121);
        Dot(g,124,68,14,C(0xffbb55));
        for(int i=0;i<4;i++)Dot(g,106+i*12,i==0||i==3?53:44,5.4f,C(0xffbb55));
        Text(g,"PawCursor",33,156,36,Color.White);
        Text(g,"水中伙伴",36,415,33,Color.White);
        Text(g,"/    "+topics[page],31,618,37,accent[page]);
        Text(g,"0"+(page+1)+"   /   03",27,1681,40,Color.White);
        Text(g,"实际跟随动作 · 水下背景仅用于演示",20,790,1016,Color.FromArgb(179,Color.White),false);
    }
    static void Sand(Graphics g,double t,int page){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        for(int i=0;i<79;i++){
            float x=386+(i*157%1440)+13*(float)Math.Cos(t*.51+i*3.7);
            float y=142+854*(float)Ease.Fraction(.84+i*.344-t*(.013+.012*(i%3)));
            int a=(int)(Ease.Window(y,145,211,925,988)*(23+11*(1+Math.Sin(t*.89+i))));
            if(i%9==3)using(var ring=new Pen(Color.FromArgb(a*2,accent[page]),1.7f))g.DrawEllipse(ring,x-7,y-7,14,14);
            else Dot(g,x,y,1+i%4*.77f,Color.FromArgb(a,accent[page]));
        }
    }
    sealed class Player:IDisposable{
        readonly Kitten kitten=new Kitten();
        readonly Cat cat=new Cat(4);
        readonly int id,lane,num;
        readonly float unit;
        readonly IntPtr ptr=Marshal.AllocHGlobal(4*Side*Side);
        readonly Bitmap layer;
        readonly Graphics draw;
        int first=1;
        double lastX,lastY;
        internal Player(int n){
            num=n;lane=n%2;
            id=Id(order[n]);
            unit=n==0?3.42f:n==3?3.39f:n==4?3.7f:3.76f;
            cat.Preview=PetLook.Original(id);
            layer=new Bitmap(Side,Side,Side*4,PixelFormat.Format32bppPArgb,ptr);
            draw=Graphics.FromImage(layer);
        }
        static double Glide(double t,double a,double b){
            return .5-.5*Math.Cos(Ease.Limit((t-a)/(b-a))*Math.PI);
        }
        internal void Render(Graphics g,int frame,bool drawIt){
            double t=frame/(double)Rate;
            double z=(t<0?t+12:t)-.24*lane;
            double r=.5+.47*Glide(z,.13,3.24)-.94*Glide(z,3.38,6.94)+.47*Glide(z,7.1,10.13);
            double y=(lane==1?920:num==0?467:452)+(lane==0?1:-1)*19*Math.Sin(6.1*r+lane*.81);
            double x=lane==0?613+1044*r:1670-1030*r;
            var f=new FrameInput{time=47745+t,dt=1.0/Rate,x=x,y=y,gazeX=x,gazeY=y,animal=id,width=1920,height=1080,
                unit=unit,tether=true,guided=true,reach=38,demo="",reset=first!=0,suppressIdle=true};
            first=0;
            kitten.Step(f);
            if(frame>0&&Math.Abs(kitten.x-lastX)+Math.Abs(kitten.y-lastY)>74)throw new Exception("Sudden displacement "+num+" at "+frame);
            lastX=kitten.x;lastY=kitten.y;
            if(!drawIt)return;
            draw.ResetTransform();draw.Clear(Color.Transparent);draw.Flush();
            cat.CardState=kitten.state;
            int ax=Side/2,ay=438;
            cat.DrawDirect(ptr,Side,draw,ax,ay,unit,id,kitten.pose,f.time);
            draw.Flush();
            int ox=(int)Math.Round(kitten.x)-ax,oy=(int)Math.Round(kitten.y)-ay;
            Verify(ox,oy,frame);
            g.DrawImageUnscaled(layer,ox,oy);
        }
        unsafe void Verify(int x,int y,int frame){
            uint* pixels=(uint*)ptr;
            int count=0;
            for(int j=0;j<Side;j++)for(int i=0;i<Side;i++){
                if((*pixels++>>24)<100)continue;
                count++;
                if(j<1||i<1||i>=Side-1||j>=Side-1||x+i<365||x+i>1909||
                    y+j<(lane==0?124:568)||y+j>=(lane==0?562:1002))
                    throw new InvalidDataException("frame "+frame+" actor "+num+" lane overflow at "+(x+i)+"/"+(y+j));
            }
            if(count<1450)throw new InvalidDataException("missing actor "+num);
        }
        public void Dispose(){
            draw.Dispose();layer.Dispose();Marshal.FreeHGlobal(ptr);cat.Dispose();
        }
    }
    static void Render(string dir,Stream stream){
        var data=new byte[Width*Height*4];
        using(var canvas=new Bitmap(Width,Height,PixelFormat.Format32bppRgb))
        using(var g=Graphics.FromImage(canvas))
        using(var scene=new Bitmap(Width,Height,PixelFormat.Format32bppRgb)){
            for(int page=0;page<3;page++){
                using(var paper=Graphics.FromImage(scene))Reef(paper,page);
                using(var upper=new Player(2*page))
                using(var lower=new Player(2*page+1)){
                    for(int f=-Frames;f<Frames;f++){
                        bool snap=f==0||f==359||f==12||f==72||f==155||f==204||f==305;
                        bool draw=f>=0&&(snap||stream!=null);
                        if(draw){
                            g.DrawImageUnscaled(scene,0,0);Sand(g,f/(double)Rate,page);
                        }
                        upper.Render(g,f,draw);lower.Render(g,f,draw);
                        if(!draw)continue;
                        if(snap)canvas.Save(Path.Combine(dir,"page-"+(page+1)+"-"+f+".png"),ImageFormat.Png);
                        if(stream!=null){
                            g.Flush();
                            var bits=canvas.LockBits(new Rectangle(0,0,Width,Height),ImageLockMode.ReadOnly,canvas.PixelFormat);
                            try{Marshal.Copy(bits.Scan0,data,0,data.Length);}finally{canvas.UnlockBits(bits);}
                            stream.Write(data,0,data.Length);
                        }
                    }
                }
                Console.WriteLine("Swam "+names[page*2]+" / "+names[page*2+1]);
            }
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            string dir=Path.GetFullPath(args[0]);Directory.CreateDirectory(dir);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dir,Guid.NewGuid().ToString("N")));
            if(args.Length<2){Render(dir,null);return 0;}
            string output=Path.Combine(dir,"PawCursor-水中伙伴.mp4");
            var flags="-v error -nostdin -y -f rawvideo -framerate 30 -pixel_format bgra -video_size 1920x1080 -i pipe:0 -an -c:v libx264 -threads 4 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart \""+output+"\"";
            var start=new ProcessStartInfo(args[1],flags){CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true};
            using(var ff=Process.Start(start)){
                try{Render(dir,ff.StandardInput.BaseStream);}
                finally{ff.StandardInput.Close();ff.WaitForExit();}
                if(ff.ExitCode!=0)throw new InvalidOperationException("Video encoder error "+ff.ExitCode);
            }
            return 0;
        }catch(Exception ex){Console.WriteLine(ex);return 1;}
    }
}
#endif
