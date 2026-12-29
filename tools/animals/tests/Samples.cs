using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;
using Pocket;

internal static partial class AnimalAudit
{
    static string dir;
    static Posture Pose(int id,string state,double t)
    {
        Creature spec=AnimalBook.Get(id);
        Posture p;
        switch(state){
            case "idle":p=Moves.Idle(t);break;
            case "sit":p=Moves.Sit(t,false);break;
            case "sleep":p=Moves.Sleep(t);break;
            case "purr360":p=Moves.Purr(t/2.6);break;
            case "walk":
            case "run":
                double g=state=="walk"?0:1,len=spec==null?(g>0?100:40):g>0?spec.Dash:spec.Step;
                p=Moves.Locomotion(g,t,len);
                if(spec!=null)AnimalMotion.Travel(spec,ref p,t,g,len);break;
            default:throw new InvalidDataException(state);
        }
        if(spec!=null)AnimalMotion.Expression(spec,ref p,state,t);
        return p;
    }
    static Kitten Actor(){
        var k=new Kitten();
        typeof(Kitten).GetField("rng",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(k,new Random(711));
        return k;
    }
    static void Advance(Kitten k,int id,string act,int index){
        var f=new FrameInput{time=4+index*.01,dt=.01,unit=1.16,width=1280,height=800,x=640,y=400,
            animal=id,reset=index==-240,onStage=true,demo=index==0?act:""};
        if(act=="pet"){
            // As in smart desktop mode, stroke the back with a moving gaze
            // while the pursuit target stays anchored. Release after 2.4 s.
            f.demo="";f.guided=true;f.allowPet=true;
            f.gazeX=index<0?620:k.x+Math.Sin(index*.078)*13;
            f.gazeY=index<0?400:k.y-36;
            f.pointerSpeed=index>=0&&index<240?Math.Abs(101.4*Math.Cos(index*.078)):0;
        }
        k.Step(f);
    }
    static Posture Capture(int id,string action,int tick){
        var k=Actor();for(int i=-240;i<=tick;i++)Advance(k,id,action,i);
        return k.pose;
    }
    static void Draw(Cat cat,Graphics g,int id,Posture p,float x,float y,float zoom,double t){
        var saved=g.Save();
        g.TranslateTransform(x,y);g.ScaleTransform(zoom,zoom);cat.Draw(g,id,p,t);
        g.Restore(saved);
    }
    static string[] cases={"sit","sit","idle","walk","pawLeft","sleep"};
    static void Samples(){
        using(var model=new Cat(3))
        for(int row=0;row<AnimalBook.Count;row+=4)
        using(var b=new Bitmap(6*212,Math.Min(4,AnimalBook.Count-row)*193))
        using(var g=Graphics.FromImage(b))
        using(var font=new Font("Microsoft YaHei UI",11,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(g);
            g.Clear(Color.FromArgb(249,247,240));
            for(int j=0;j<4 && row+j<AnimalBook.Count;j++){
                int id=AnimalBook.First+row+j;
                for(int i=0;i<cases.Length;i++){
                    var p=i==4?Capture(id,"pawLeft",17):Pose(id,cases[i],i==3?.15:.38);
                    if(i==0)p.yaw=-.295;
                    if(i==1)p.yaw=-1.13;
                    if(i==2)p.yaw=2.14;
                    if(i==3)p.yaw=-1.35;
                    if(i==5)p.yaw=-.42;
                    Draw(model,g,id,p,106+i*212,149+j*193,1.36f,.38);
                }
                g.DrawString(AnimalBook.Get(id).Label,font,Brushes.DimGray,12,166+193*j);
                g.DrawLine(Pens.Gainsboro,0,192+193*j,b.Width,192+193*j);
            }
            b.Save(Path.Combine(dir,"sheet-"+row+".png"));
        }
        using(var s=new StudioWindow()){
            var book=new Roster();book.Select(Partner.New(0,AnimalBook.StartId));
            using(var snap=s.Snapshot(new StudioWindow.State{Book=book,Coat=AnimalBook.First,Lang=0,Size=1,Dpi=1,ArtReady=true},0,false))
                snap.Save(Path.Combine(dir,"studio.png"));
            s.ShootStyles(dir);
            ContactSheet();HamsterBoard();PearlBoard();Friends();
        }
    }
    [STAThread] public static int Main(string[] args){
        try{
        dir=args[0];
        Application.EnableVisualStyles();
        var timer=Stopwatch.StartNew();
#if PAW_PACKS
        int grove=Array.IndexOf(args,"--grove");
        if(grove>=0)LoadGrove(args[grove+1]);
#if PAW_RELEASE_CHANNEL
        if(Array.IndexOf(args,"--bundled-grove")>=0)CheckStarters(dir);
#endif
#endif
        if(Array.IndexOf(args,"--audio")>=0)AudioChecks();
        if(Array.IndexOf(args,"--samples")>=0)Samples();
        if(Array.IndexOf(args,"--check")>=0)RunChecks();
        if(Array.IndexOf(args,"--motion")>=0)Anatomy();
        if(Array.IndexOf(args,"--film")>=0)Film();
        if(Array.IndexOf(args,"--reel")>=0)Reel();
        Console.WriteLine("Review in {0:N2}s",timer.Elapsed.TotalSeconds);
        return 0;
        }catch(Exception e){Console.Error.WriteLine(e.Message);Console.Error.WriteLine(e.StackTrace);return 2;}
    }


}
