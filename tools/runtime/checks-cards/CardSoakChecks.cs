#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// Real-time, low-priority soak. Runs offscreen in an isolated directory.
// It never starts the host, plays audio or touches the mouse. A one-minute
// invocation also provides a short smoke test of all stages.
internal static class CardSoakChecks
{
    const int size=310;
    [DllImport("user32.dll")] static extern int GetGuiResources(IntPtr proc,int kind);
    [STAThread] static int Main(string[] args){
        try{
            int seconds=args.Length>1?Math.Max(1,int.Parse(args[1])):60;
            string root=AppDomain.CurrentDomain.BaseDirectory;
            string dest=Path.Combine(args.Length>0?Path.GetFullPath(args[0]):Path.Combine(root,"soak"),"run-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dest);
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            Outfits.Load(dest);
            using(var proc=Process.GetCurrentProcess())
            using(var report=new StreamWriter(Path.Combine(dest,"life.csv"))){
                proc.PriorityClass=ProcessPriorityClass.BelowNormal;
                report.AutoFlush=true;
                Run(dest,proc,seconds,report,Array.IndexOf(args,"--surfaces")>=0);
            }
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void Need(bool b,string step){if(!b)throw new InvalidOperationException(step);}
    static unsafe void Run(string dir,Process proc,int seconds,StreamWriter report,bool surfaces){
        var watch=Stopwatch.StartNew();
        var rng=new Random(316);
        int steps=0,frames=0,visits=0,last=-1,body=-1,inks=0,inputs=0,swaps=0;
        bool tapped=false;
        var book=new CardBook(dir,rng);
        var people=book.Entries.FindAll(e=>e.Kind==RewardKind.Pet&&e.Style==0||e.Kind==RewardKind.Myth||Rewards.NewFriend(e.Kind));
        var wardrobe=CardCloset.Live=new CardCloset(dir);
        var actor=new Kitten();
        PetLook chosen=new PetLook();
        string title="";
        IntPtr memory=Marshal.AllocHGlobal(size*size*4);
        report.WriteLine("utc,sec,steps,frames,colors,wardrobe,seen,unique,privateMB,managedMB,handles,gdi,user,cpuSec");
        int baseGdi=-1,baseUser=-1,maxGdi=0,maxUser=0,cycles=0;
        try{
            using(var b=new Bitmap(size,size,size*4,PixelFormat.Format32bppPArgb,memory))
            using(var g=Graphics.FromImage(b))
            using(var model=new Cat(2)){
                Console.WriteLine("Started {0} seconds, {1} models, native={2}: {3}",seconds,people.Count,Cat.PocketRasterEntry!=IntPtr.Zero,dir);
                while(watch.Elapsed.TotalSeconds<seconds){
                    double elapsed=watch.Elapsed.TotalSeconds;
                    int turn=(int)(elapsed/12);
                    bool reset=turn!=last;
                    if(reset){
                        last=turn;swaps++;tapped=false;
                        // Reopen from disk every minute. Keep successive packs
                        // and outfits instead of wiping the shelf between cycles.
                        if(turn%5==0){
                            var reloaded=new CardBook(dir,rng);
                            Need(!reloaded.Pending&&reloaded.Seen==book.Seen&&reloaded.Known.SetEquals(book.Known),"lost collection "+turn);
                            book=reloaded;wardrobe=CardCloset.Live=new CardCloset(dir);
                            using(var room=new CardRoom(book,visits%7==6,0,0,wardrobe))room.SoakRound(visits++,surfaces);
                            Application.DoEvents();
                        }
                        // 47 is coprime to the stock + guest count. Rotate
                        // the wearables every time a body returns.
                        var e=people[turn*47%people.Count];var c=e.Make(1+turn,0,0);body=c.Id;title=c.Title;
                        Need(c.Resolve(out chosen),"look "+title);
                        int slot=turn/people.Count;
                        var styles=new[]{1+(turn*11+slot)%CardWear.HeadCount,1+(turn*13+slot)%CardWear.NeckCount,
                            1+(turn*7+slot)%CardSkins.Count,1+(turn*11+slot)%CardTracks.Count,
                            1+(turn*5+slot)%CardFlairs.Count,1+(turn*7+slot)%CardGestures.Count};
                        for(int i=0;i<styles.Length;i++){
                            var kind=Rewards.Slots[i];if(Rewards.Supports(kind,styles[i],body,chosen))Rewards.Wear(ref chosen,kind,styles[i]);
                        }
                        Need(Rewards.ValidLook(body,chosen),"bad dynamic wardrobe "+title);
                        model.Preview=chosen;actor=new Kitten();actor.CardRider(chosen,turn%19==18);
                        if(turn%5==0){
                            // Log retained Windows handles after disposing each
                            // hidden window. Sample process memory without GC.
                            proc.Refresh();
                            int gd=GetGuiResources(proc.Handle,0),us=GetGuiResources(proc.Handle,1);
                            if(turn>=10&&baseGdi<0){baseGdi=gd;baseUser=us;}
                            maxGdi=Math.Max(gd,maxGdi);maxUser=Math.Max(us,maxUser);cycles++;
                            report.WriteLine(string.Format(CultureInfo.InvariantCulture,
                                "{0:O},{1:0.00},{2},{3},{4},{5},{6},{7},{8:F2},{9:F2},{10},{11},{12},{13:F2}",
                                DateTime.UtcNow,elapsed,steps,frames,turn+1,visits,book.Seen,book.Known.Count,
                                proc.PrivateMemorySize64/1048576.0,GC.GetTotalMemory(false)/1048576.0,proc.HandleCount,gd,us,proc.TotalProcessorTime.TotalSeconds));
                            if(baseGdi>=0)Need(gd<baseGdi+100&&us<baseUser+50,"window resources increasing");
                        }
                    }
                    double age=elapsed%12;
                    for(int i=0;i<6;i++){
                        double t=age+i/60.0;
                        double sx=Math.Min(4.23,t),x=530-265*Math.Cos(2.22*sx),y=403+81*Math.Sin(1.82*sx);
                        bool click=!tapped&&t>=4.4;
                        if(click){tapped=true;inputs++;}
                        int mode=turn%3;
                        double reach=Pursuit.Radius;
                        var species=AnimalBook.Get(body);
                        if(species!=null&&AnimalMotion.UsesOwnStrike(species))reach=AnimalMotion.Reach(species);
                        var f=new FrameInput{time=steps/60.0,dt=1/60.0,animal=body,x=x,y=y,gazeX=x,gazeY=y,
                            width=1300,height=820,unit=1,reset=i==0&&reset,reach=reach,tether=mode==0,guided=mode!=1,
                            directHit=mode!=1,classic=mode==2,anchored=mode==2,face=-Math.PI/4,
                            lockX=x+reach*Math.Sqrt(.5),lockY=y-reach*Axes.Below*Math.Sqrt(.5),
                            press=click?1:0,reduced=turn%19==18,demo=""};
                        if(surfaces){
                            f.canGrab=true;
                            f.leftHeld=f.grab=f.dragging=t>=1.44&&t<3.7;
                        }
                        actor.Step(f);steps++;
                        var pose=actor.pose;
                        double value=pose.head.x+pose.chest.y+pose.hips.z+actor.x+actor.y+pose.yaw+pose.look.z;
                        if(double.IsNaN(value)||double.IsInfinity(value))throw new Exception("non finite "+title);
                    }
                    g.Clear(Color.Transparent);g.Flush();
                    model.CardReduced=turn%19==18;model.CardSeconds=actor.CardSeconds;model.CardState=actor.state;
                    model.DrawDirect(memory,size,g,155,213,1.33f,body,actor.pose,steps/60.0);g.Flush();
                    int count=0;
                    uint* pixels=(uint*)memory;
                    for(int p=0;p<size*size;p+=19)if((pixels[p]>>24)>110)count++;
                    if(count<12)throw new Exception("lost visible body "+title+" frame "+frames);
                    inks+=count;frames++;
                    int delay=(int)Math.Max(0,Math.Min(100,(elapsed+.1-watch.Elapsed.TotalSeconds)*1000));
                    if(delay>0)Thread.Sleep(delay);
                }
            }
        }finally{Marshal.FreeHGlobal(memory);}
        var after=new CardBook(dir,rng);
        Need(after.Seen==visits*5&&inks>0&&!after.Pending,"final restore");
        Need(inputs>0||seconds<6,"input simulation");
        string result=string.Format(CultureInfo.InvariantCulture,"PASS {0:F1}s, {1} physics, {2} desktop, {3} swaps, {4} form lifetimes, {5} cards, peak sampled GDI {6} USER {7}, CPU {8:F1}s, {9} clicks",
            watch.Elapsed.TotalSeconds,steps,frames,swaps,cycles,after.Seen,maxGdi,maxUser,proc.TotalProcessorTime.TotalSeconds,inputs);
        File.WriteAllText(Path.Combine(dir,"result.txt"),result);Console.WriteLine(result);
    }
}

internal sealed partial class CardRoom
{
    internal void SoakRound(int n,bool surfaces){
        using(var b=new Bitmap(648,432))
        using(var g=Graphics.FromImage(b)){
            Action draw=delegate{Advance(now+1.4);PaintRoom(g,.6f);};
            if(surfaces){
                // Exercise the partly torn packet, light field and full-size
                // back surfaces, not only settled frames at thumbnail scale.
                float dpi=new[]{1f,1.25f,1.5f,1.75f,2f}[n%5];
                using(var full=new Bitmap((int)(W*dpi),(int)(H*dpi),PixelFormat.Format32bppPArgb))
                using(var canvas=Graphics.FromImage(full)){
                    Action<double> stage=delegate(double t){Advance(t);PaintRoom(canvas,dpi);};
                    Advance(2);Do("set"+(n%book.Sets.Length));
                    mx=135+232*series;stage(now+.2);mx+=61;stage(now+.06);
                    dragging=true;tear=.19f;stage(now+.04);
                    tear=.78f;stage(now+.09);dragging=false;
                    Do("open");tear=0;
                    stage(opened+.14);stage(opened+.24);stage(fanAt+.25);stage(fanAt+.73);
                    for(int i=0;i<5;i++){
                        Do("flip"+((n+i)%5));
                        stage(flipped+Duration*.21);stage(flipped+Duration*.68);
                        stage(flipped+Duration+.08);stage(now+.97);
                    }
                    canvas.Flush();
                }
            }else{
                draw();Do("set"+(n%book.Sets.Length));Do("open");draw();
                for(int i=0;i<5;i++){Do("flip"+((n+i)%5));draw();}
            }
            if(!book.Complete)throw new Exception("deal");
            Do("collect");draw();
            if(stackable>0){Do("stack");draw();Do("stack");}
            Do("item0");draw();
            if(selected==null||selected.Trial)throw new Exception("album selection");
            if(siblings.Count>1){var previous=selected;Do("older");draw();Do("newer");if(selected!=previous)throw new Exception("serial");}
            if(surfaces&&!selected.IsItem){
                string nick=(n%2==0?"小桃🍑":"团团🐾")+selected.Number;
                book.Edit(selected,selected.Pinned,nick);
                draw();
                if(new CardBook(book.Folder,new Random(2)).Cards[selected.Number-1].Nick!=nick)
                    throw new Exception("lost nickname");
            }
            if(n%4==1)Do("pin");
            Do("camera");draw();Do("photo"+(n%4));draw();Do("back");Do("back");
            Do("tab2");Do("set"+(n%Rewards.Categories.Length));draw();
            Do("tab3");Do("looks");Do("chapter"+(n%stylePages.Length));
            Do("lookNo"+(6*(n%stylePages.Length)+n%6));draw();Do("walk");draw();
            Do("keep");Do("myLooks");draw();
            if(!onShelf||savedLooks.Items.Count==0||new CardSavedLooks(book.Folder).Locate(book,target,draft)<0)
                throw new Exception("lost saved outfit");
            if(!Ready){
                Do("needList");draw();
                if(!checkingLook||needed.Count==0)throw new Exception("missing recipe list");
                if(n%3==0)Do("wantNo0");
                Do("back");
            }
            if(savedLooks.Items.Count>6){Do("more");draw();Do("prev");draw();}
            Do("toWardrobe");
            Do("camera");draw();Do("back");
            Do("picker");draw();Do("cancelPick");Do("details");Do("slot"+(n%6));draw();
        }
    }
}
#endif
