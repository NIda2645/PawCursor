#if PAW_CARD_LAB
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Pocket;

internal sealed partial class Cat
{
    internal RectangleF ReelBox(){
        float k=1f/samples;
        return RectangleF.FromLTRB((xMin-radius-1)*k-X0,(yMin-radius-1)*k-Y0,
                                   (xMax+radius+1)*k-X0,(yMax+radius+1)*k-Y0);
    }
}

// Render to an off-screen bitmap. With an optional ffmpeg path, also stream
// the same frames to a silent H.264 movie. No installed settings are loaded.
internal static class CardHomeReel
{
    const int Width=1600,Height=900,Fps=24,Frames=132;
    static readonly string[] Title={"狗狗见面会","小小室友","原野与牧场","猫狗一家亲","林地与山野","林间小路",
        "月牙和花瓣","锦鲤与极光","夏日野餐","流光花窗","云斑与星砂","花色试衣间","出门前的搭配","散步小分队"};
    static readonly string[] Note={
        "柯基摇摇短尾，腊肠犬低下头闻一闻。",
        "蜜袋鼯伸开双臂，豚鼠还在嚼那片菜叶。",
        "看一看双峰驼背上的两座小沙丘。",
        "哈士奇仰起头，比熊也举起爪子来打招呼。",
        "一对大耳朵先听见你来了。",
        "矮脚马敲了两下前蹄，棕熊捂着嘴打了个哈欠。",
        "弯弯的月亮落在黑猫眉间。",
        "转个身，看看背上的金鳞和星光。",
        "瓜皮、樱桃、蜂蜜，还有一枝垂下来的紫藤。",
        "云纹、气泡和羽眼上的亮光会跟着呼吸慢慢游走。",
        "黑冰小丑穿着白腰带，蝠鲼的胸鳍上落满了星砂。",
        "给豚鼠试试琥珀三花，看看刺鲀鼓起肚皮时的小斑点。",
        "小伙伴戴上帽子，花色也可以配上颈饰。",
        "戴好小帽子，转个弯，再跟上来。"};
    static readonly int[] First={1,9,17,25,31,37,1,8,15,21,27,1,0,1};
    static readonly int[] Count={8,8,8,6,6,6,7,7,6,6,6,8,8,6};
    static readonly int[] InkColors={0xb64e22,0x7653a4,0x316d56,0xb2414a,0x2f6d83,0x526e23,
        0x61449b,0x3c56a1,0xab493c,0x246b74,0x19667a,0x8b4325,0x8450a0,0x186b60};
    static readonly int[] Pastel={0xffe8cd,0xeee4ff,0xe2f0dd,0xffe5dc,0xdbedef,0xe6eed3,
        0xece2ff,0xdfeaff,0xffe6d8,0xdaf1ec,0xd6f0ed,0xf6e5d1,0xf4e6fc,0xdaf1e6};
    static readonly int[] Nature={29,13,17,30,113,112};
    static readonly int[] Change={13,10,29,1,3,20,111,134};
    static readonly int[] ChangeCoat={27,28,28,29,29,30,32,32};
    static readonly int[] ChangeHat={19,5,10,6,4,7,2,23};
    static readonly int[] ChangeNeck={7,4,12,3,18,5,14,17};
    static readonly int[] FinalHome={25,26,28,35,0,0,0,0};
    static readonly int[] FinalCoat={0,0,0,0,20,25,16,24};
    static readonly int[] FinalBase={0,0,0,0,20,12,34,18};
    static readonly int[] FinalHat={22,15,13,24,17,21,14,19};
    static readonly int[] FinalNeck={17,13,10,20,12,18,11,14};
    static readonly int[] WalkHome={1,3,17,20,27,30};
    static readonly int[] WalkHat={25,26,11,23,18,6};
    static readonly int[] WalkNeck={16,23,22,24,15,21};

    static Color Ink(int color){return Color.FromArgb(color|unchecked((int)0xff000000));}
    static Font Face(int size,bool bold){
        return new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
    }
    static void Panel(Graphics g,Brush brush,float x,float y,float w,float h){
        const int d=46;
        using(var path=new GraphicsPath()){
            path.AddArc(x,y,d,d,180,90);
            path.AddArc(x+w-d,y,d,d,270,90);
            path.AddArc(x+w-d,y+h-d,d,d,0,90);
            path.AddArc(x,y+h-d,d,d,90,90);path.CloseFigure();
            g.FillPath(brush,path);
        }
    }

    sealed class Scene : IDisposable
    {
        readonly Cat model=new Cat(3);
        readonly Cat[] swimmers=new Cat[8];
        readonly Cat[] walkers=new Cat[WalkHome.Length];
        readonly Bitmap stage=new Bitmap(462,254,PixelFormat.Format32bppPArgb);
        readonly Graphics canvas;
        readonly Font heading=Face(42,true),name=Face(25,true),body=Face(21,false),number=Face(19,true),tag=Face(17,false);
        readonly StringFormat center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};
        readonly SolidBrush dark=new SolidBrush(Ink(0x342c3e)),muted=new SolidBrush(Ink(0x675e6b)),
            paper=new SolidBrush(Ink(0xfffdfa)),accent=new SolidBrush(Color.Black),wash=new SolidBrush(Color.White);
        readonly Color ground=Ink(0xf7f3ed);
        RectangleF actorBox;
        internal int clipped;
        internal Scene(){canvas=Graphics.FromImage(stage);PenKit.Quality(canvas);}

        // Use the actual dressing-room walker, including its gait solver and
        // turn interpolation. Keep a separate motion history for every tile.
        unsafe bool TightWalk(){
            int w=stage.Width,h=stage.Height;
            var data=stage.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,stage.PixelFormat);
            try{
                byte* first=(byte*)data.Scan0+3;
                byte* last=first+data.Stride*(h-1);
                for(int x=0;x<w*4;x+=4)if(first[x]>95||last[x]>95)return true;
                for(int y=0;y<h;y++,first+=data.Stride)if(first[0]>95||first[(w-1)*4]>95)return true;
                return false;
            }finally{stage.UnlockBits(data);}
        }
        void Walk(Graphics g,int slot,double t,float mid,float y){
            int buddy=WalkHome[slot],id=CardHome.BaseId(buddy),hat=WalkHat[slot],neck=WalkNeck[slot];
            var v=CardHome.Look(buddy);
            Rewards.Wear(ref v,RewardKind.Head,hat);
            Rewards.Wear(ref v,RewardKind.Neck,neck);
            if(!Rewards.ValidLook(id,v))throw new InvalidOperationException("Walk outfit "+buddy);
            var cat=walkers[slot]??(walkers[slot]=new Cat(3));
            canvas.Clear(Color.Transparent);
            CardTrailPreview.Walk(canvas,new RectangleF(0,-32,stage.Width,330),cat,id,v,t+.26*slot,false);
            canvas.Flush();
            if(TightWalk()){
                if(clipped<10)Console.WriteLine("Tight walk {0} / {1:F2}",buddy,t);
                clipped++;
            }
            g.DrawImageUnscaled(stage,(int)(mid-stage.Width*.5f),(int)y+3);
            g.DrawString(CardHome.Name(buddy),name,dark,mid,y+276,center);
            g.DrawString(CardWear.Name(true,hat)+"   ·   "+CardWear.Name(false,neck),tag,muted,mid,y+310,center);
        }

        void Actor(Graphics g,int buddy,int coat,int species,int hat,int neck,int slot,double t,
                   float x,float y,float zoom,bool reverse){
            int id=buddy==0?species:buddy>100?CardTide.BaseId(buddy-100):CardHome.BaseId(buddy);
            var v=buddy==0?PetLook.Original(id):buddy>100?CardTide.Look(buddy-100):CardHome.Look(buddy);
            var actor=buddy<=100?model:swimmers[slot]??(swimmers[slot]=new Cat(3));
            v.Hat=HatType.None;v.Collar=CollarType.None;
            v.CardCoat=(byte)coat;
            if(hat!=0)Rewards.Wear(ref v,RewardKind.Head,hat);
            if(neck!=0)Rewards.Wear(ref v,RewardKind.Neck,neck);
            if(!Rewards.ValidLook(id,v))throw new InvalidOperationException("Incompatible outfit "+buddy+" / "+coat);
            actor.Preview=v;
            double now=t+.053*slot+.01;
            double turn=Ease.Window(t,1.93+.043*slot,3.21+.034*slot,3.96,5.19);
            double stand=Ease.Window(t,1.84+.031*slot,2.72+.05*slot,4.36,5.24);
            double facing=.27+(.89+.046*(slot%4))*turn+.13*Math.Sin(t*1.46+.28*slot);
            if(buddy==112)facing*=.78;
            if(reverse){facing=-2.31+.94*turn;stand=1;}
            var sit=Moves.Sit(now,false);
            var idle=Moves.Idle(now);
            var spec=AnimalBook.Get(id);
            if(spec!=null){
                AnimalMotion.Expression(spec,ref sit,"sit",now);
                AnimalMotion.Expression(spec,ref idle,"idle",now);
            }
            var p=Posture.Mix(sit,idle,stand);
            p.yaw=-facing;p.look.z+=.054*Math.Sin(2.58*now);
            p.open*=1-.92*Ease.Pulse(now,2.48+.14*(slot%4),.128);
            actor.CardState=stand>.5?"idle":"sit";
            if(buddy>100)p.cradle.z=.23+.51*turn;
            var saved=g.Save();
            float left=x-4.31f*zoom;
            if(buddy==21||buddy==22)left-=6.5f;
            g.TranslateTransform(left,y);
            g.ScaleTransform(zoom,zoom);actor.Draw(g,id,p,now);g.Restore(saved);
            RectangleF bounds=actor.ReelBox();
            if(bounds.Left*zoom+left<actorBox.Left||bounds.Right*zoom+left>actorBox.Right||
               bounds.Top*zoom+y<actorBox.Top||bounds.Bottom*zoom+y>actorBox.Bottom){
                if(clipped<10)Console.WriteLine("Tight shot {0} / {1} / {2:F2} margins {3:F1} {4:F1} {5:F1} {6:F1}",
                    buddy,coat,t,bounds.Left*zoom+left-actorBox.Left,bounds.Top*zoom+y-actorBox.Top,
                    actorBox.Right-bounds.Right*zoom-left,actorBox.Bottom-bounds.Bottom*zoom-y);
                clipped++;
            }
        }

        void Tile(Graphics g,int page,int slot,double t){
            int count=Count[page],n=First[page]+slot;
            bool cover=count==7&&slot==0;
            bool final=page==12,change=page==11,nature=page==10;
            int cols=count==6?3:4;
            int col=count==7?(cover?0:1+(slot-1)%3):slot%cols;
            int row=count==7?(slot>3?1:0):slot/cols;
            float span=1516f/cols,w=span-18,x=51+col*span,y=128+row*358,h=cover?698:340;
            float mid=x+w*.5f;
            Panel(g,cover||(row+col)%2==0?wash:paper,x,y,w,h);
            if(page==13){
                g.DrawString(n.ToString("00"),number,accent,x+17,y+14);
                Walk(g,slot,t,mid,y);return;
            }
            int buddy=change?Change[slot]:nature?Nature[slot]:final?FinalHome[slot]:page<6?n:0;
            int coat=change?ChangeCoat[slot]:final?FinalCoat[slot]:page<6?0:n;
            int species=final?FinalBase[slot]:0;
            int hat=change?ChangeHat[slot]:final?FinalHat[slot]:0,neck=change?ChangeNeck[slot]:final?FinalNeck[slot]:0;
            string pet=buddy>100?CardTide.Name(buddy-100):CardHome.Name(buddy);
            string label=buddy==0||nature?CardSkins.Name(coat):pet;
            string info=final?CardWear.Name(true,hat)+"   ·   "+CardWear.Name(false,neck):"";
            if(change)info=CardSkins.Name(coat)+"   ·   "+CardWear.Name(true,hat);
            if(nature)info=pet;
            final=final||change||nature;
            g.DrawString(final&&!nature?(slot+1).ToString("00"):n.ToString("00"),number,accent,x+17,y+14);
            actorBox=new RectangleF(x+9,y+10,w-18,cover?573:final?245:261);
            if(cover){
                Actor(g,buddy,coat,species,hat,neck,slot,t,mid,y+274,2.49f,false);
                Actor(g,buddy,coat,species,hat,neck,slot,t,mid,y+544,2.18f,true);
                g.DrawString(label,heading,dark,mid,y+631,center);
            }else{
                float size=nature?2.25f:final?1.94f:count==6?2.34f:2.28f;
                if(buddy==16||buddy==20||buddy==23||buddy==31||buddy==CardHome.Lynx)size*=.91f;
                if(buddy==CardHome.Papillon||buddy==CardHome.Lemur)size*=.95f;
                if(buddy==3||buddy==21||buddy==22)size*=.88f;
                if(nature&&buddy==CardHome.Bengal)size=2.12f;
                float baseline=final?222:buddy==CardHome.Mole?211:
                    buddy==CardHome.Pony||buddy==CardHome.Labrador?224:buddy==CardHome.Wombat?230:237;
                if(buddy>100){baseline=225;size=buddy==134?1.66f:buddy==111?2.02f:2.77f;}
                if(buddy==112){baseline=229;size=2.36f;}
                Actor(g,buddy,coat,species,hat,neck,slot,t,mid,y+baseline,size,false);
                g.DrawString(label,name,dark,mid,y+(final?276:300),center);
                if(final)g.DrawString(info,tag,muted,mid,y+310,center);
            }
        }

        internal void Draw(Graphics g,int page,int frame){
            double t=(double)frame/Fps;
            g.Clear(ground);
            accent.Color=Ink(InkColors[page]);wash.Color=Ink(Pastel[page]);
            g.DrawString(Title[page],heading,dark,46,34);
            float left=67+g.MeasureString(Title[page],heading).Width;
            g.DrawString(Note[page],body,muted,left,55);
            string category=page<6?"伙伴":page<11?"花色":"衣橱";
            g.DrawString("PawCursor   /   "+category,number,accent,1324,66,center);
            g.DrawString((page+1).ToString("00")+"  /  "+Title.Length,number,dark,1501,66,center);
            for(int i=0;i<Count[page];i++)Tile(g,page,i,t);
            for(int i=0;i<Title.Length;i++){
                float stride=1506f/Title.Length,x=52+i*stride,width=stride-10;
                g.FillRectangle(wash,x,862,width,6);
                if(i<=page)g.FillRectangle(accent,x,862,i<page?width:width*(frame+1)/Frames,6);
            }
            double cover=(page==0?0:1-Ease.Ramp(frame,0,5))+
                         (page==Title.Length-1?0:Ease.Ramp(frame,Frames-6,Frames-1));
            if(cover>0)using(var veil=new SolidBrush(Color.FromArgb((int)(255*cover),ground)))
                g.FillRectangle(veil,0,0,Width,Height);
        }
        public void Dispose(){
            foreach(var cat in walkers)if(cat!=null){CardTrailPreview.Release(cat);cat.Dispose();}
            foreach(var cat in swimmers)if(cat!=null)cat.Dispose();
            canvas.Dispose();stage.Dispose();
            model.Dispose();heading.Dispose();name.Dispose();body.Dispose();number.Dispose();tag.Dispose();
            center.Dispose();dark.Dispose();muted.Dispose();paper.Dispose();accent.Dispose();wash.Dispose();
        }
    }

    static void Snapshot(Bitmap b,string folder,int page,int frame){
        string sample=frame<30?"front":frame<60?"gesture":"side";
        b.Save(Path.Combine(folder,"scene-"+(page+1).ToString("00")+"-"+sample+".png"),ImageFormat.Png);
    }

    static void Render(string folder,Stream stream,bool audit=false){
        bool movie=stream!=null;
        byte[] row=movie?new byte[Width*Height*4]:null;
        var bounds=new Rectangle(0,0,Width,Height);
        using(var b=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b))
        using(var scene=new Scene()){
            PenKit.Quality(g);g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            for(int page=0;page<Title.Length;page++){
                if(audit&&page!=10&&page!=11)continue;
                for(int k=0;k<Frames;k++){
                    bool sample=k==8||k==31||k==87;
                    if(!movie&&!sample&&!audit)continue;
                    scene.Draw(g,page,k);g.Flush();
                    if(sample)Snapshot(b,folder,page,k);
                    if(!movie)continue;
                    var data=b.LockBits(bounds,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                    try{Marshal.Copy(data.Scan0,row,0,row.Length);}
                    finally{b.UnlockBits(data);}
                    stream.Write(row,0,row.Length);
                }
                Console.WriteLine("Rendered "+(page+1)+" / "+Title.Length);
            }
            Console.WriteLine("Tight frames: "+scene.clipped);
            if(scene.clipped>0)throw new InvalidOperationException("Reel subjects overlap their safe margins.");
        }
    }

    [STAThread] static int Main(string[] args){
        try{
            string root=AppDomain.CurrentDomain.BaseDirectory;
            string dest=Path.GetFullPath(args.Length==0?Path.Combine(root,"reel"):args[0]);
            Directory.CreateDirectory(dest);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            if(args.Length<2){Render(dest,null);return 0;}
            if(args[1]=="--audit"){Render(dest,null,true);return 0;}
            string output=Path.Combine(dest,"PawCursor-伙伴与花色.mp4");
            string flags="-hide_banner -loglevel error -y -f rawvideo -pix_fmt bgra -video_size "+
                Width+"x"+Height+" -framerate "+Fps+" -i pipe:0 -an -c:v libx264 -preset veryfast "+
                "-crf 16 -pix_fmt yuv420p -movflags +faststart \""+output+"\"";
            var start=new ProcessStartInfo(args[1],flags){
                CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true
            };
            using(var ff=Process.Start(start)){
                try{Render(dest,ff.StandardInput.BaseStream);}
                finally{ff.StandardInput.Close();ff.WaitForExit();}
                if(ff.ExitCode!=0)throw new InvalidOperationException("ffmpeg returned "+ff.ExitCode);
            }
            Console.WriteLine(output);
            return 0;
        }catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
#endif
