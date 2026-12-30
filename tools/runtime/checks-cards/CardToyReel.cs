#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Pocket;

// A replay of 60 Hz virtual drag input. The same kitten/renderer objects
// process every frame of a lane, including pick-up and release.
internal static class CardToyReel
{
    const int W=1920,H=1080,FPS=30,Length=209,Tile=648;
    static readonly string[] order={"black","hamster-syrian","ferret","Chameleon","Hermit","Mantis",
        "duck","parrot","sparrow","Jellyfish","Octopus","Seal","Axolotl","Turtle","Shark"};
    static readonly int[] swimmers={CardTide.Fiddler,CardTide.Seahorse,CardTide.Bobtail};
    static readonly int[] spirits={CardMyths.Dragon,CardMyths.Tortoise,CardMyths.CloudWhale,
        CardMyths.KunPeng,CardMyths.Merling,CardMyths.Kappa};
    static readonly string[] names={"小黑猫","叙利亚仓鼠","雪貂","变色龙","寄居蟹","螳螂",
        "小黄鸭","鹦鹉","小麻雀","水母","章鱼","海豹","六角恐龙","小海龟","鲨鱼","招潮蟹","海马","耳乌贼",
        "沧海灵龙","莲池玄武","晴空云鲸","云海鲲鹏","月泉鲛灵","荷盘河童"};
    static readonly string[] sub={"前爪轮流拨","小爪抱紧","趴低了再推","脚趾轻拨","双螯夹住","前足勾住",
        "扁嘴叼线","弯喙衔起","线头轻轻晃","触手托起","腕足捧住","用鳍接住","小爪托在下巴底下","两边一起划","鼻尖往前顶","举起大螯","卷尾巴也来玩","小耳朵跟着摆",
        "龙须轻晃","背上的小蛇也在看","两片胸鳍抱住","金翅收一收","捧在掌心","先把黄瓜放一边"};
    static readonly string[] title={"毛线球，接住！","谁说小手都一样？","嘴里叼一根线","水下换成了气泡","小心，别戳破啦","泡泡借我玩一下","云海里来了三位客人","连河童都放下了黄瓜"};
    static readonly int[] paper={0xfff5e6,0xe9f5e8,0xeef2ff,0x123652,0x103950,0x102f42,0x15254b,0x282450};
    static readonly int[] tint={0xf57047,0x268265,0x7352ad,0x63eadb,0x97eed5,0x8be2fc,0xa8dfec,0xffca84};
    static readonly int[] stage={0xffe1b3,0xc5e6df,0xf9dcc8,0xd4efd3,0xf6dda7,0xd3e5f3,0xd2e4fa,0xe8d7f6,0xffe6c8,0x356f97,0x237e98,0x307faa,
        0x286a84,0x226887,0x2d6d87,0x176e7a,0x2c7ba3,0x3e6c98,0x224781,0x1f5f77,0x345384,0x244a74,0x3d5083,0x305571};
    static Color C(int n){return Color.FromArgb(unchecked((int)0xff000000)|n);}
    static int Find(string key){
        if(key=="black")return 0;
        for(int id=AnimalBook.First;id<Cat.CoatCount;id++){
            var a=AnimalBook.Get(id);
            if(a!=null && (a.Kind==key&&a.Guest==GroveKind.None||a.Guest.ToString()==key))return id;
        }
        throw new InvalidDataException("Missing model "+key);
    }
    static void RoundBox(Graphics g,RectangleF r,float radius,Color fill){
        float d=radius*2;
        using(var p=new GraphicsPath()){
            p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);
            p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();
            using(var b=new SolidBrush(fill))g.FillPath(b,p);
        }
    }
    static void Label(Graphics g,string text,float x,float y,float size,Color color,bool middle=false,bool heavy=true){
        using(var f=new Font("Microsoft YaHei UI",size,heavy?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(color))using(var format=new StringFormat()){
            format.Alignment=middle?StringAlignment.Center:StringAlignment.Near;
            format.LineAlignment=StringAlignment.Center;
            g.DrawString(text,f,b,x,y,format);
        }
    }
    static void Back(Graphics g,int page){
        PenKit.Quality(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        bool sea=page>=3;Color text=C(sea?0xf5ffff:0x392e36),accent=C(tint[page]);
        Color shadow=C(sea?0x98d6d3:0x736665);
        g.Clear(C(paper[page]));
        RoundBox(g,new RectangleF(99,76,62,9),4,accent);
        Label(g,"PawCursor    /    伙伴卡册",185,79,29,shadow);
        Label(g,title[page],93,162,69,text);
        Label(g,"拖动鼠标",1504,148,31,text);
        Label(g,"0"+(page+1)+"   /   0"+title.Length,1707,148,27,accent);
        for(int lane=0;lane<3;lane++){
            int k=page*3+lane,left=94+lane*584,cx=left+282;
            var r=new RectangleF(left,253,564,655);
            RoundBox(g,new RectangleF(left,261,564,655),41,Color.FromArgb(14,text));
            RoundBox(g,r,41,sea?C(0x163147):C(0xfffcf5));
            RoundBox(g,new RectangleF(left+14,267,536,480),32,C(stage[k]));
            if(!sea){
                using(var b=new SolidBrush(Color.FromArgb(74,Color.White))){
                    g.FillEllipse(b,cx-204,307,408,408);
                }
            }else{
                for(int i=0;i<4;i++){
                    float s=i*18+15;
                    using(var p=new Pen(Color.FromArgb(35,Color.White),2))
                        g.DrawBezier(p,left+44,280+s,left+136,244+s,left+426,358+s,left+514,291+s);
                }
            }
            Label(g,names[k],cx,799,41,text,true);
            Label(g,sub[k],cx,859,28,shadow,true,false);
        }
        Label(g,"在「指针」里开启「拖动鼠标时显示毛线球或气泡」，再按住左键拖动试试。",96,994,26,shadow,false,false);
    }
    sealed class Player:IDisposable{
        readonly Kitten player=new Kitten();
        readonly Cat pet=new Cat(4);
        readonly IntPtr memory=Marshal.AllocHGlobal(Tile*Tile*4);
        readonly Bitmap b;
        readonly Graphics g;
        readonly int k,id;
        readonly float scale;
        internal Player(int n){
            k=n;
            PetLook v;
            if(n<order.Length){
                id=Find(order[n]);v=PetLook.Original(id);
            }else if(n<order.Length+swimmers.Length){
                int species=swimmers[n-order.Length];
                id=CardTide.BaseId(species);v=CardTide.Look(species);
            }else{
                int species=spirits[n-order.Length-swimmers.Length];
                id=CardMyths.BaseId(species);v=CardMyths.Look(species);
            }
            scale=n==21?2.68f:n==18?2.70f:n==20?2.88f:n>=18?3.08f:
                n==14?3.12f:n==15?3.25f:n==4?3.14f:n==0||n==2?2.95f:n>=9?3.58f:n>=6?3.08f:3.24f;
            b=new Bitmap(Tile,Tile,4*Tile,PixelFormat.Format32bppPArgb,memory);
            g=Graphics.FromImage(b);PenKit.Quality(g);
            pet.Preview=v;
            player.CardRider(v,false);
        }
        int edge=Tile;
        internal unsafe bool Draw(Graphics frame,int f,bool show){
            double az=0;bool holding=false;
            for(int i=0;i<2;i++){
                double t=(f*2+i)/60.0;
                double offset=.11*(k%3);
                double u=Ease.Smooth((t-.72-offset)/4.43);
                az=-.28-.86*Math.Sin(2*Math.PI*u+.1*k);
                double cx=620-27*Math.Sin(Math.PI*2*u),cy=415+5*Math.Sin(Math.PI*4*u);
                holding=t>.73+offset&&t<5.22+offset;
                var input=new FrameInput{width=1280,height=820,time=100+t,dt=1.0/60,animal=id,
                    unit=1,x=cx+Math.Sin(az)*36,y=cy+Math.Cos(az)*36*Axes.Below,
                    classic=true,guided=true,anchored=true,lockX=cx,lockY=cy,face=az,canGrab=true,
                    reset=f==-30&&i==0,grab=holding,dragging=holding,leftHeld=holding,demo="",suppressIdle=true};
                input.gazeX=input.x;input.gazeY=input.y;
                player.Step(input);
            }
            if(!show)return holding;
            g.Clear(Color.Transparent);g.Flush();
            pet.CardState=player.state;pet.CardSeconds=player.CardSeconds;
            pet.DrawDirect(memory,Tile,g,324,427,scale,id,player.pose,f/30.0);g.Flush();
            int mid=376+(k%3)*584;
            float dx=(float)((player.x-620)*1.06),dy=(float)(player.y-415);
            int left=(int)Math.Round(mid+dx-Tile/2.0+10);
            int baseline=k==18?653:k==20?655:k==21?673:k==22?659:k==0?628:k>=9?631:596;
            int top=(int)Math.Round(baseline+dy-427);
            uint* bits=(uint*)memory;
            for(int y=0;y<Tile;y++){
                int v=top+y;
                int margin=Math.Min(v-269,745-v);
                for(int x=0;x<Tile;x++)if(bits[y*Tile+x]>=0x63000000u)
                    edge=Math.Min(edge,Math.Min(margin,267-Math.Abs(left+x-mid)));
            }
            var crop=frame.Save();
            frame.SetClip(new Rectangle(mid-267,269,534,477),CombineMode.Intersect);
            if(k>=9){
                for(int j=0;j<18;j++){
                    float x=(float)(mid-237+(j*43+k*23)%470+13*Math.Sin(.043*f+j));
                    float y=(float)(763-519*Ease.Fraction(.113*j+f*(.0018+j%4*.0005)));
                    using(var line=new Pen(Color.FromArgb(81,Color.White),2))frame.DrawEllipse(line,x,y,6+j%4*4,6+j%4*4);
                }
            }
            frame.DrawImageUnscaled(b,left,top);frame.Restore(crop);
            return holding;
        }
        public void Dispose(){
            Console.WriteLine(names[k]+" margin "+edge);
            g.Dispose();b.Dispose();pet.Dispose();Marshal.FreeHGlobal(memory);
            if(edge<0)throw new InvalidDataException("play area too small for "+names[k]);
        }
    }

    static void Render(string dest,Stream output){
        var data=output==null?null:new byte[W*H*4];
        for(int page=0;page<title.Length;page++){
            using(var back=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
            using(var canvas=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(canvas))
            using(var a=new Player(page*3))using(var b=new Player(page*3+1))using(var c=new Player(page*3+2)){
                using(var f=Graphics.FromImage(back))Back(f,page);
                Color accent=C(tint[page]);
                PenKit.Quality(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                for(int frame=-30;frame<Length;frame++){
                    bool snap=frame==34||frame==64||frame==119||frame==147||frame==187;
                    bool show=frame>=0&&(output!=null||snap);
                    if(show)g.DrawImageUnscaled(back,0,0);
                    bool down=a.Draw(g,frame,show);
                    b.Draw(g,frame,show);c.Draw(g,frame,show);
                    if(!show)continue;
                    var ink=C(page>=3?0x123652:0xffffff);
                    RoundBox(g,new RectangleF(1420,960,400,66),33,accent);
                    Label(g,down?"按住  ·  拖动":frame<22?"准备好了吗？":"松开  ·  回到身边",1620,992,27,ink,true);
                    if(snap)canvas.Save(Path.Combine(dest,string.Format("play-{0}-{1:000}.png",page,frame)),ImageFormat.Png);
                    if(output!=null){
                        g.Flush();
                        var bits=canvas.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,canvas.PixelFormat);
                        try{Marshal.Copy(bits.Scan0,data,0,data.Length);}finally{canvas.UnlockBits(bits);}
                        output.Write(data,0,data.Length);
                    }
                }
            }
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            string dir=Path.GetFullPath(args[0]);Directory.CreateDirectory(dir);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dir,Guid.NewGuid().ToString("N")));
            if(args.Length==1){Render(dir,null);return 0;}
            string output=Path.Combine(dir,"PawCursor-拖动鼠标.mp4");
            var flags="-v error -nostdin -y -f rawvideo -framerate 30 -pixel_format bgra -video_size 1920x1080 -i pipe:0 -an -c:v libx264 -threads 4 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart \""+output+"\"";
            var start=new ProcessStartInfo(args[1],flags){CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true};
            using(var ff=Process.Start(start)){
                try{Render(dir,ff.StandardInput.BaseStream);}
                finally{ff.StandardInput.Close();ff.WaitForExit();}
                if(ff.ExitCode!=0)throw new InvalidOperationException("Video encoder error "+ff.ExitCode);
            }
            Console.WriteLine("{0} real-time frames, {1} companions.",title.Length*Length,names.Length);return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
#endif
