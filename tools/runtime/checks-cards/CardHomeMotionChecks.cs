#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using Pocket;

// Drive the actual follow, stop and shortcut path at a repeatable 60 Hz.
// The seeded constructor exists only in this separate offline test binary.
internal sealed partial class Kitten
{
    public Kitten(){}
    internal Kitten(int seed){rng=new Random(seed);}
}

internal sealed partial class Cat
{
    // Soften fills gaps with a neighbour's depth. Rebuild just the solved
    // geometry for any low outline sample, before the coverage pass.
    internal double SolidFloor(){
        Clear();Build();
        double low=200;
        for(int j=yMin;j<=yMax;j++)for(int x=xMin,i=j*w+x;x<=xMax;x++,i++){
            if(parts[i]==0)continue;
            double floor=new V((x+.5)/samples-X0,(j+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up)-p.offset.y;
            low=Math.Min(low,floor);
        }
        return low;
    }
    internal int MotionMargin(){
        int low=radius+1,margin=6;
        if(Math.Min(Math.Min(xMin,w-1-xMax),Math.Min(yMin,h-1-yMax))>=low+margin)return margin;
        for(int j=yMin;j<=yMax;j++){
            int gap=Math.Min(j,h-1-j)-low;
            for(int x=xMin;x<=xMax;x++){
                if(gap>=margin&&x>=low+margin&&x<w-low-margin){x=w-low-margin-1;continue;}
                if(parts[j*w+x]==0)continue;
                margin=Math.Min(margin,Math.Min(gap,Math.Min(x,w-1-x)-low));
                if(margin==0)return 0;
            }
        }
        return margin;
    }
    internal string InspectMotion(V[] points,ref double floor,ref int part,ref bool clipped){
        points[0]=body.Inverse(head-center);
        for(int i=0;i<4;i++)points[i+1]=body.Inverse(paws[i]-center);
        int n=0;
        floor=200;
        for(int j=yMin;j<=yMax;j++)for(int x=xMin,i=j*w+x;x<=xMax;x++,i++){
            if(parts[i]==0)continue;
            if(x<=radius+1||x>=w-radius-2||j<=radius+1||j>=h-radius-2)clipped=true;
            double y=new V((x+.5)/samples-X0,(j+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up)-p.offset.y;
            if(y<floor){floor=y;part=parts[i];}
            n++;
        }
        return string.Format("{0},{1:F3},{2:F3},{3:F3},{4:F3},{5:F3},{6:F3},{7:F3},{8:F3},{9:F3},{10:F3},{11:F3},{12:F3},{13:F3},{14:F3},{15:F3},{16:F3},{17:F3},{18:F3},{19:F3},{20:F3}",
          n,homeWake,homeHop,p.snooze,p.slapL+p.slapR,p.groom,p.gesture,p.ground,p.fl.y,p.fr.y,p.bl.y,p.br.y,p.chest.y,p.head.y,p.scale,points[1].y,points[1].z,points[3].y,points[3].z,p.tailRise,p.tailSide);
    }
}

internal static class CardHomeMotionChecks
{
    static readonly int[] marks={33,43,57,96,122,230,316,402,544,605};
    static readonly string[] labels={"追赶","跨步","收腿","减速","停步","睡着","飞扑","擦脸","出爪","回应"};
    const int End=660;
    static string directory;
    static Kitten Make(int id){return new Kitten(71+id);}

    static void Advance(Kitten cat,int id,int frame,double angle){
        double t=frame/60.0;
        double d=365*(t<0?0:t<1.28?t:t<1.66?t-(t-1.28)*(t-1.28)/.76:1.47);
        double x=960+Math.Sin(angle)*d,y=430+Math.Cos(angle)*d*Axes.Below;
        double gx=x+Math.Sin(angle)*39,gy=y+Math.Cos(angle)*39*Axes.Below;
        string cmd=frame==146?"sleep":frame==285?"pounce":frame==374?"wash":frame==531?"pawLeft":frame==591?"meow":"";
        cat.Step(new FrameInput{
            time=t+12,dt=1.0/60,animal=id,reset=frame==-24,width=2160,height=1200,unit=1,
            x=gx,y=gy,gazeX=gx,gazeY=gy,classic=true,guided=true,face=angle,
            lockX=x,lockY=y,demo=cmd,suppressIdle=true
        });
    }
    static void Frame(Cat model,Graphics g,Kitten actor,int id,int n,int k,float x,float y,float zoom){
        model.CardState=actor.state;model.CardSeconds=actor.CardSeconds;model.Preview=CardHome.Look(n);
        var saved=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(zoom,zoom);
        model.Draw(g,id,actor.pose,k/60.0+12);
        g.Restore(saved);
    }

    static Color Ink(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
    static void Study(int start,bool brief){
        const int w=194,h=191;
        using(var b=new Bitmap(116+w*marks.Length,48+h*6))
        using(var page=Graphics.FromImage(b))
        using(var small=new Bitmap(192,184))
        using(var g=Graphics.FromImage(small))
        using(var heading=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var text=new SolidBrush(Ink(0x254354)))
        using(var model=new Cat(2))
        using(var trace=new StreamWriter(Path.Combine(directory,"body-"+start.ToString("00")+".csv"),false,new System.Text.UTF8Encoding(true))){
            trace.WriteLine("pet,tick,state,headDelta,foreDelta,hindDelta,floor,part,area,wake,hop,sleep,swat,groom,gesture,ground,fl,fr,bl,br,chest,head,scale,pawY,pawZ,rearY,rearZ,rise,side,solidRecheck");
            page.Clear(Ink(0xe9f1f4));
            page.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            for(int j=0;j<marks.Length;j++)page.DrawString(labels[j],heading,text,183+j*w,10);
            for(int n=start;n<=Math.Min(start+5,CardHome.Count);n++){
                int id=CardHome.BaseId(n),ty=(n-start)*h+38;
                page.DrawString(CardHome.Name(n),heading,text,8,ty+93);
                var run=Make(id);
                var points=new V[5];var prior=new V[5];
                for(int k=-24;k<End;k++){
                    Advance(run,id,k,-1.1);
                    if(k<0)continue;
                    int column=Array.IndexOf(marks,k);
                    if(column<0&&brief)continue;
                    if(column<0)Frame(model,g,run,id,n,k,96,127,1);
                    else Frame(model,page,run,id,n,k,193+column*w,ty+159,1.18f);
                    double y=0;int part=0;bool edge=false;
                    string details=model.InspectMotion(points,ref y,ref part,ref edge);
                    double delta=(points[0]-prior[0]).Length;
                    double fore=Math.Max((points[1]-prior[1]).Length,(points[2]-prior[2]).Length);
                    double rear=Math.Max((points[3]-prior[3]).Length,(points[4]-prior[4]).Length);
                    double solid=y<0?model.SolidFloor():y;
                    trace.WriteLine("{0},{1},{2},{3:F3},{4:F3},{5:F3},{6:F3},{7},{8},{9}",n,k,run.state,delta,fore,rear,y,part,details,
                        y<0?solid.ToString("F3"):"");
                    if(solid<-.03||y<-1.15)throw new InvalidOperationException("Floor at "+n+"/"+k+" = "+solid);
                    if(edge||details.StartsWith("0,"))throw new InvalidOperationException("Missing or clipped at "+n+"/"+k);
                    var temp=prior;prior=points;points=temp;
                }
            }
            b.Save(Path.Combine(directory,"sequence-"+start.ToString("00")+".png"),ImageFormat.Png);
        }
    }
    static int Loft(bool exhaustive){
        int failures=0,frames=0;
        using(var model=new Cat(1))
        using(var b=new Bitmap(210,198))
        using(var g=Graphics.FromImage(b))
        using(var csv=new StreamWriter(Path.Combine(directory,"loft.csv"),false,new System.Text.UTF8Encoding(true))){
            csv.WriteLine("pet,hat,phase,angle,margin");
            for(int n=1;n<=CardHome.Count;n++){
                int id=CardHome.BaseId(n);
                var spec=AnimalBook.Get(id);
                model.CardState="pounce";
                for(int h=0;h<=CardWear.HeadCount+4;h++){
                    int hat=h<=CardWear.HeadCount?h:100+h-CardWear.HeadCount;
                    if(!exhaustive&&hat!=0&&hat!=8&&hat!=28&&hat!=30&&hat!=32&&hat!=34)continue;
                    var look=CardHome.Look(n);
                    if(hat!=0)Rewards.Wear(ref look,RewardKind.Head,hat);
                    model.Preview=look;
                    for(int j=0;j<8;j++)for(int k=0;k<7;k++){
                        double phase=.34+k*.045;
                        var p=Moves.Pounce(phase,52);
                        if(spec!=null)AnimalMotion.Expression(spec,ref p,"pounce",phase*.64,phase);
                        p.yaw=Ease.Tau*j/8;
                        model.Draw(g,id,p,phase);
                        int margin=model.MotionMargin();frames++;
                        if(margin<=0)failures++;
                        if(margin<=5)csv.WriteLine("{0},{1},{2:F3},{3},{4}",n,hat,phase,j,margin);
                    }
                }
            }
        }
        Console.WriteLine("Pounce: "+frames+" frames, "+failures+" close to edge.");
        return failures;
    }
    static readonly int[][] groups={
        new[]{CardHome.Jerboa,CardHome.Glider,CardHome.Lemur,CardHome.Anteater,CardHome.Mole,CardHome.Badger},
        new[]{CardHome.Camel,CardHome.Donkey,CardHome.Pony,CardHome.Bear,CardHome.Porcupine,CardHome.Wombat}
    };
    const int CanvasW=1600,CanvasH=920;
    static string SceneLabel(int k){
        if(k<90)return "快速追赶";
        if(k<146)return "减速停步";
        if(k<285)return "收腿入睡";
        if(k<374)return "起身飞跃";
        if(k<531)return "擦脸";
        if(k<591)return "主动出爪";
        return "昂头回应";
    }
    static double Angle(int n){
        return n==CardHome.Glider?-.28:n==CardHome.Lemur?-1.22:n==CardHome.Bear?-.64:
               n==CardHome.Mole?-.55:n==CardHome.Anteater?-1.28:-1.01;
    }
    static float Scale(int n){
        return n==CardHome.Anteater?1.32f:n==CardHome.Jerboa||n==CardHome.Lemur?1.42f:
               n==CardHome.Camel||n==CardHome.Pony?1.61f:1.74f;
    }
    sealed class Scene : IDisposable
    {
        readonly Cat[] rigs=new Cat[6];
        readonly Kitten[] actors=new Kitten[6];
        readonly Font large=new Font("Microsoft YaHei UI",34,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font name=new Font("Microsoft YaHei UI",23,FontStyle.Bold,GraphicsUnit.Pixel);
        readonly Font tag=new Font("Microsoft YaHei UI",17,FontStyle.Regular,GraphicsUnit.Pixel);
        readonly Brush dark=new SolidBrush(Ink(0x123d43)),ink=new SolidBrush(Ink(0x226d61));
        readonly Brush ivory=new SolidBrush(Ink(0xfffcf2)),dull=new SolidBrush(Ink(0x857458));
        readonly Brush green=new SolidBrush(Ink(0xdceee1)),accent=new SolidBrush(Ink(0xed9250));
        readonly StringFormat mid=new StringFormat{Alignment=StringAlignment.Center};
        readonly int chapter;
        internal Scene(int chapterIndex){
            chapter=chapterIndex;
            for(int i=0;i<6;i++){
                rigs[i]=new Cat(2);
                actors[i]=Make(CardHome.BaseId(groups[chapter][i]));
            }
        }
        internal void Paint(Graphics g,int k,bool show){
            if(show&&g!=null){
                g.FillRectangle(dark,0,0,CanvasW,111);
                g.DrawString("伙伴动作对照",large,ivory,40,23);
                g.DrawString(chapter==0?"01   跃起与收拢":"02   蹄步与重心",name,ivory,327,34);
                g.DrawString(SceneLabel(k),name,ivory,1358,24);
                g.DrawString((k>=302&&k<332||k>=526&&k<556)?"半速回放":"原速回放",tag,green,1359,63);
                g.FillRectangle(accent,0,106,CanvasW*(k+1)/End,5);
            }
            for(int i=0;i<6;i++){
                int n=groups[chapter][i],id=CardHome.BaseId(n);
                var run=actors[i];
                Advance(run,id,k,Angle(n));
                if(k<0)continue;
                bool paint=g!=null;
                if(!paint)continue;
                int x=30+i%3*518,y=133+i/3*363;
                if(show){
                    g.FillRectangle(ivory,x+254,y,251,345);
                    g.DrawString(CardHome.Name(n),name,dark,x+252,y+11,mid);
                    g.DrawString("调整前",tag,dull,x+125,y+305,mid);
                    g.FillRectangle(green,x+320,y+301,115,32);
                    g.DrawString("调整后",tag,ink,x+378,y+305,mid);
                }else g.FillRectangle(ivory,x,y,251,345);
                float shift=n==CardHome.Jerboa?-17:n==CardHome.Anteater||n==CardHome.Lemur?-11:0;
                Frame(rigs[i],g,run,id,n,k,x+(show?378:125)+shift,y+261,Scale(n));
            }
            if(show&&g!=null){
                g.DrawString("同一条鼠标轨迹和快捷动作   /   每秒 60 次模拟，飞跃与出爪局部慢放",tag,dull,32,869);
                g.DrawString("PawCursor     /     0"+(chapter+1),tag,ink,1380,869);
            }
        }
        public void Dispose(){
            foreach(var rig in rigs)rig.Dispose();
            large.Dispose();name.Dispose();tag.Dispose();mid.Dispose();
            ink.Dispose();dark.Dispose();dull.Dispose();ivory.Dispose();green.Dispose();accent.Dispose();
        }
    }
    static void Playback(string cache,Stream output){
        bool show=output!=null;
        int seen=0;
        Directory.CreateDirectory(cache);
        var bounds=new Rectangle(0,0,CanvasW,CanvasH);
        byte[] buffer=show?new byte[CanvasW*CanvasH*4]:null;
        using(var frame=new Bitmap(CanvasW,CanvasH,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(frame)){
            PenKit.Quality(g);
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            for(int page=0;page<groups.Length;page++)using(var scene=new Scene(page)){
                for(int k=-24;k<End;k++){
                    bool sample=k>=0&&(k%2==0||k>=302&&k<332||k>=526&&k<556);
                    if(!sample){scene.Paint(null,k,show);continue;}
                    string path=Path.Combine(cache,"home-"+page+"-"+k.ToString("000")+".png");
                    if(show){
                        using(var old=Image.FromFile(path))g.DrawImageUnscaled(old,0,0);
                    }else g.Clear(Ink(0xeee9db));
                    scene.Paint(g,k,show);
                    g.Flush();
                    if(!show)frame.Save(path,ImageFormat.Png);
                    else{
                        if(k==34||k==120||k==228||k==316||k==382||k==541||k==604)
                            frame.Save(Path.Combine(directory,"review-"+(page+1)+"-"+k.ToString("000")+".png"),ImageFormat.Png);
                        var data=frame.LockBits(bounds,ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
                        try{System.Runtime.InteropServices.Marshal.Copy(data.Scan0,buffer,0,buffer.Length);}
                        finally{frame.UnlockBits(data);}
                        output.Write(buffer,0,buffer.Length);
                    }
                    seen++;
                }
            }
        }
        if(seen!=720)throw new InvalidDataException("Wrong number of movie frames: "+seen);
        Console.WriteLine("Review: 12 subjects / "+seen+" frames.");
    }
    static void Compare(string cache,string encoder){
        string target=Path.Combine(directory,"PawCursor-动作前后对照.mp4");
        string args="-hide_banner -loglevel error -y -f rawvideo -pix_fmt bgra -video_size "+CanvasW+"x"+CanvasH+
            " -framerate 30 -i pipe:0 -an -c:v libx264 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart \""+target+"\"";
        var input=new System.Diagnostics.ProcessStartInfo(encoder,args){
            CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=true};
        using(var ff=System.Diagnostics.Process.Start(input)){
            try{Playback(cache,ff.StandardInput.BaseStream);}
            finally{ff.StandardInput.Close();ff.WaitForExit();}
            if(ff.ExitCode!=0)throw new InvalidOperationException("Video encoder returned "+ff.ExitCode);
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            string root=AppDomain.CurrentDomain.BaseDirectory;
            directory=Path.GetFullPath(args.Length==0?Path.Combine(root,"motion-checks"):args[0]);
            Directory.CreateDirectory(directory);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            if(args.Length>=3&&args[1]=="--reference"){Playback(args[2],null);return 0;}
            if(args.Length>=4&&args[1]=="--compare"){Compare(args[2],args[3]);return 0;}
            if(Array.IndexOf(args,"--loft")>=0)return Loft(Array.IndexOf(args,"--all")>=0)==0?0:1;
            bool brief=Array.IndexOf(args,"--brief")>=0;
            for(int n=1;n<=CardHome.Count;n+=6)Study(n,brief);
            Console.WriteLine("Engine frames: "+(CardHome.Count*End)+", sampled "+(CardHome.Count*(brief?marks.Length:End))+".");
            return 0;
        }catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
#endif
