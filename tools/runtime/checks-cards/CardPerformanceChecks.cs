#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Pocket;

// Standalone STA entry point for -CardLab -Tests. Use a dedicated perf-audit
// runtime directory with its own Content, Companions and native libraries.
// Completely offline. No Start(), Show(), message pump, SendInput or layered window.
// Wall time includes scheduler pauses. Native input and DWM are excluded.
// Run winraw before winfast to create the paired image references. The other
// modes are sweep, matrix, actions, longrun, hour, hourprobe, switches, active,
// resize, churn, windows, windowsdeep and library.
internal static class CardPerformanceChecks
{
    internal static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
#if PAW_PERF_SERIAL
    static readonly bool serial=true;
#else
    static readonly bool serial=false;
#endif
    internal static readonly string CycleFile=serial?"cycles-serial":"cycles";
    static readonly Process self=Process.GetCurrentProcess();
    internal static Func<long> Alloc;
    [DllImport("user32.dll")] static extern uint GetGuiResources(IntPtr p,uint flag);
    [DllImport("kernel32.dll")] static extern bool QueryProcessCycleTime(IntPtr process,out ulong cycles);
    internal static ulong Cycles(){
        ulong result;if(!QueryProcessCycleTime(self.Handle,out result))throw new InvalidOperationException("CPU cycles");
        return result;
    }
    internal static double Millis(long ticks){return ticks*(1000.0/Stopwatch.Frequency);}
    internal static StreamWriter Csv(string f){return new StreamWriter(Path.Combine(Root,f+".csv"),false,new UTF8Encoding(true));}
    static StreamWriter memory;
    internal static void Save(string phase,int n,bool force){
        if(force){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();}
        self.Refresh();
        memory.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14}",
            phase,n,force?1:0,self.TotalProcessorTime.TotalSeconds,GC.GetTotalMemory(false),self.PrivateMemorySize64,
            self.WorkingSet64,self.HandleCount,GetGuiResources(self.Handle,0),GetGuiResources(self.Handle,1),
            GC.CollectionCount(0),GC.CollectionCount(1),GC.CollectionCount(2),Alloc(),self.Threads.Count);
        memory.Flush();
    }
    internal static string Summary(double[] t,int n){
        if(n==0)return "0,0,0,0,0,0,0,0";
        Array.Sort(t,0,n);double total=0;int a=0,b=0,c=0;
        for(int i=0;i<n;i++){total+=t[i];if(t[i]>1000/60.0)a++;if(t[i]>1000/30.0)b++;if(t[i]>1000/24.0)c++;}
        return string.Format("{0:F4},{1:F4},{2:F4},{3:F4},{4:F4},{5},{6},{7}",total/n,t[(n-1)/2],t[(int)Math.Ceiling(.95*n)-1],t[(int)Math.Ceiling(.99*n)-1],t[n-1],a,b,c);
    }
    [STAThread]
    static int Main(string[] args){
        try{
            if(args.Length!=1||Path.GetFileName(Root.TrimEnd('\\'))!="perf-audit")throw new ArgumentException();
            long bits=self.ProcessorAffinity.ToInt64();
            self.PriorityClass=ProcessPriorityClass.BelowNormal;
            self.ProcessorAffinity=new IntPtr(bits&-bits);
            string mode=args[0];
            if(serial&&mode=="hourprobe")mode="hourserial";
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            var m=typeof(GC).GetMethod("GetAllocatedBytesForCurrentThread",Type.EmptyTypes);
            if(m!=null)Alloc=(Func<long>)Delegate.CreateDelegate(typeof(Func<long>),m);
            else {AppDomain.MonitoringIsEnabled=true;Alloc=delegate{return AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize;};}
            long start=Alloc();var probe=new byte[1000000];long calibration=Alloc()-start;GC.KeepAlive(probe);
            start=Alloc();for(int i=0;i<10000;i++)Alloc();long noise=Alloc()-start;
            string info=string.Format("CLR {0}; {1}; {2}; affinity {3}; timer {4}; allocation {5}; calibration 1MB={6}; 10k empty calls={7}",
                Environment.Version,Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER"),self.PriorityClass,self.ProcessorAffinity,
                Stopwatch.Frequency,m==null?"AppDomain":"thread",calibration,noise);
            info+="; CLR visible processors="+Environment.ProcessorCount;
            info+="; drawing="+(serial?"single-worker control":"standard");
#if PAW_RUST
            info+="; raster="+(Cat.PocketRasterEntry!=IntPtr.Zero);
#else
            info+="; raster=reference";
#endif
            Console.WriteLine(info);
            File.WriteAllText(Path.Combine(Root,serial?"environment-serial.txt":"environment.txt"),info);
            string folder=Path.Combine(Root,"profile-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var seed=new Roster();seed.Slots[0].Spot=Partner.Classic;
            File.WriteAllText(Path.Combine(folder,"partners.txt"),seed.Serialize());
            File.WriteAllText(Path.Combine(folder,"settings.txt"),"0,1,0,1,0,1,0,1,1,0,0,0,0,0,2,0,0,1,2,1");
            Application.EnableVisualStyles();
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(Root,"Companions")).Scan());
            using(memory=Csv(mode+"-resources")){
                memory.WriteLine("phase,n,forced,cpu_s,managed,private_bytes,working_bytes,handles,gdi,user,gc0,gc1,gc2,allocated,threads");
                Save("start",0,true);
                using(var host=new DesktopCat(new DirectoryInfo(folder))){
                    var book=new CardBook(folder,new Random(331));
                    Save("host",0,true);
                    try{host.OffscreenAudit(mode,book);}finally{host.OffscreenClose();}
                    Save("finish",0,false);Save("finish",0,true);
                }
                Save("disposed",0,true);
            }
            Console.WriteLine("Completed "+mode);
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}

// Fixed off-screen equivalent of the 640px trail surface, its cadence and
// coverage pass. The main host stays shuttingDown, so never makes a Form for it.
internal sealed class OffscreenTracks:IDisposable
{
    readonly IntPtr buffer=Marshal.AllocHGlobal(640*640*4);
    readonly CardTrailInk ink=new CardTrailInk();
    readonly Bitmap image;
    readonly Graphics g;
    readonly CardTrailRun run=new CardTrailRun();
    DesktopCat.CardTrailPace pace;
    internal OffscreenTracks(){
        image=new Bitmap(640,640,640*4,PixelFormat.Format32bppPArgb,buffer);
        g=Graphics.FromImage(image);g.SmoothingMode=SmoothingMode.AntiAlias;
        g.PixelOffsetMode=PixelOffsetMode.HighQuality;
    }
    public void Dispose(){g.Dispose();ink.Dispose();image.Dispose();Marshal.FreeHGlobal(buffer);}
    internal unsafe bool Draw(PetLook look,int id,string state,double time,float x,float y,float unit,float dpi,Rectangle screen,Point pointer,Posture p,bool reset){
        if(reset){run.Clear();pace=new DesktopCat.CardTrailPace();}
        if(look.CardTrail==0)return false;
        run.Advance(look.CardTrail,time,x,y,unit,dpi,state,reset,CardTracks.Wake(id,look.Buddy,look.Myth,p));
        if(run.Count==0){pace=new DesktopCat.CardTrailPace();return false;}
        if(!pace.Ready(time))return false;
        Rectangle box=run.Bounds(640,screen);if(box.Width<1||box.Height<1)return false;
        long start=Stopwatch.GetTimestamp();
        for(int row=0;row<box.Height;row++){
            long* q=(long*)((uint*)buffer+row*640);int n=box.Width>>1;
            while(n>=4){q[0]=q[1]=q[2]=q[3]=0;q+=4;n-=4;}
            while(n-- >0)*q++=0;
            if((box.Width&1)!=0)*(uint*)q=0;
        }
        run.Paint(g,ink,box,time,pointer,dpi);
        g.Flush(FlushIntention.Sync);
        DesktopCat.CardTrailLayer.ClearTip(buffer,640*4,box,pointer,dpi);
        pace.Record(time,(Stopwatch.GetTimestamp()-start)/(double)Stopwatch.Frequency);
        return true;
    }
}

internal sealed partial class Cat
{
#if PAW_PERF_SERIAL
    // Diagnostic build only. Exercise the existing low-core PaintRows branch
    // without changing the process affinity, native library or production code.
    static class Environment {
        internal static int ProcessorCount{get{return 1;}}
        internal static OperatingSystem OSVersion{get{return System.Environment.OSVersion;}}
    }
#endif
    internal PetLook AuditLook(){return look;}
}

partial class DesktopCat
{
    internal DesktopCat(DirectoryInfo audit){
        config=Path.Combine(audit.FullName,"settings.txt");
        if(!File.Exists(config)||!File.Exists(PartnerFile))throw new InvalidDataException();
        effects=new Effects(true);icon=(Icon)SystemIcons.Application.Clone();
        shuttingDown=true;
        Outfits.Load(audit.FullName);CardCloset.Live=new CardCloset(null);
        LoadOptions();
    }
    unsafe bool AuditVisible(){
        int* data=(int*)dibPixels;
        for(int j=0;j<side*side;j++)if(((uint)data[j]>>24)>=160)return true;
        return false;
    }
    static void AuditWear(ref PetLook v,int id,RewardKind k,int first){
        int n=Rewards.Count(k);
        for(int i=0;i<n;i++){
            int style=1+(first+i-1)%n;
            if(Rewards.Supports(k,style,id,v)){Rewards.Wear(ref v,k,style);return;}
        }
    }
    PetLook AuditChoose(CardSeries.Entry entry,int i,int set,int spot,int size,float factor,string scenario){
        var c=entry.Make(1+i,10+i,entry.Series);PetLook look;
        if(!c.Resolve(out look))throw new ArgumentException("Card "+entry.Title);
        int id=c.Id;
        if(set==0&&entry.Kind==RewardKind.Pet)look=PetLook.Original(id);
        if(set>0){
            AuditWear(ref look,id,RewardKind.Head,new[]{34,30,32,28}[i%4]);
            AuditWear(ref look,id,RewardKind.Neck,1+i*5);
            AuditWear(ref look,id,RewardKind.Coat,1+i*11);
        }
        bool action=scenario.StartsWith("action-",StringComparison.Ordinal);
        if(set>=2)AuditWear(ref look,id,RewardKind.Aura,scenario=="sleep"?10:scenario=="still"||action?11:1+i*7);
        if(set>=3)AuditWear(ref look,id,RewardKind.Trail,i+1);
        if(action)Rewards.Wear(ref look,RewardKind.Trick,int.Parse(scenario.Substring(7)));
        else if(set>=4)AuditWear(ref look,id,RewardKind.Trick,1+i%CardGestures.Count);
        if(!Rewards.ValidLook(id,look))throw new ArgumentException("Incompatible "+entry.Title);
        roster.Select(new Partner{Kind=Partner.Cat,Id=id,Size=size,Spot=spot});dpi=factor;
        if(DesktopRole.Id!=id||DesktopRole.Size!=size||DesktopRole.Spot!=spot)throw new InvalidDataException("Partner");
        if(set!=0||entry.Kind!=RewardKind.Pet)CardCloset.Live.Wear(c.Clothed(look));
        else CardCloset.Live=new CardCloset(null);
        CreateSurface();
        return look;
    }
    static Point AuditPointer(int f,double dt,bool corner){
        double t=f*dt;
        return corner?new Point(3839-(int)(100*(1+Math.Cos(t*6))),(int)(70*(1+Math.Sin(t*8)))):
            new Point(1920+(int)(1210*Math.Sin(t*1.85)),1080+(int)(625*Math.Sin(t*3.7)));
    }
    void AuditBatch(StreamWriter log,OffscreenTracks tracks,CardSeries.Entry entry,int i,int set,int spot,int size,
        float factor,int n,int warm,string scenario,int fps){
        PetLook look=AuditChoose(entry,i,set,spot,size,factor,scenario);
        int id=DesktopRole.Id;
        double[] hostMs=new double[n],trailMs=new double[n],allMs=new double[n];
        ulong[] work=n>=72000?new ulong[n]:null;
        int[] collections=work==null?null:new int[n];
        int draws=0,active=0,sleep=0,tricks=0,g0=0,g1=0,g2=0;
        long hostBytes=0,trailBytes=0;
        Func<long> alloc=CardPerformanceChecks.Alloc;
        double dt=1.0/fps;
        bool action=scenario.StartsWith("action-",StringComparison.Ordinal);
        bool still=scenario=="still"||scenario=="sleep"||action,corner=scenario=="corner";
        for(int f=-warm;f<n;f++){
            if(n>=4000&&f>=0&&f%1200==0)CardPerformanceChecks.Save(scenario,f,false);
            if(f==0){g0=GC.CollectionCount(0);g1=GC.CollectionCount(1);g2=GC.CollectionCount(2);}
            var input=new Input{pointer=still?new Point(1950,1080):AuditPointer(f,dt,corner),time=10+(warm+f)*dt,dt=dt,reset=f==-warm,demo=""};
            int collectionsBefore=work!=null?GC.CollectionCount(0):0;
            ulong cycles=work!=null?CardPerformanceChecks.Cycles():0;
            long b0=alloc(),t0=Stopwatch.GetTimestamp();
            Render(input);bmpGraphics.Flush(FlushIntention.Sync);
            long t1=Stopwatch.GetTimestamp(),b1=alloc();
            bool drawn=tracks.Draw(look,id,kitten.state,input.time,(float)kitten.x,(float)kitten.y,scale*dpi,dpi,area,input.pointer,kitten.pose,input.reset);
            long t2=Stopwatch.GetTimestamp(),b2=alloc();
            if(f<0)continue;
            if(work!=null){
                work[f]=CardPerformanceChecks.Cycles()-cycles;
                collections[f]=GC.CollectionCount(0)-collectionsBefore;
            }
            if(drawn)draws++;
            if(kitten.state=="walk"||kitten.state=="run")active++;
            if(kitten.state=="sleep")sleep++;
            if(kitten.CardSeconds>0)tricks++;
            hostMs[f]=CardPerformanceChecks.Millis(t1-t0);
            trailMs[f]=CardPerformanceChecks.Millis(t2-t1);
            allMs[f]=CardPerformanceChecks.Millis(t2-t0);
            hostBytes+=b1-b0;trailBytes+=b2-b1;
        }
        PetLook actual=model.AuditLook();
        if(look.Buddy!=actual.Buddy||look.Myth!=actual.Myth||look.CardHead!=actual.CardHead||look.CardNeck!=actual.CardNeck||
           look.CardCoat!=actual.CardCoat||look.CardAura!=actual.CardAura||look.CardTrail!=actual.CardTrail||look.CardTrick!=actual.CardTrick||
           !AuditVisible()||Visible||trailLayer!=null||!shuttingDown)
            throw new InvalidOperationException("Surface "+entry.Title+" expected="+look.Pack()+" actual="+actual.Pack());
        int d0=GC.CollectionCount(0)-g0,d1=GC.CollectionCount(1)-g1,d2=GC.CollectionCount(2)-g2;
        if(work!=null)using(var events=CardPerformanceChecks.Csv(CardPerformanceChecks.CycleFile)){
            events.WriteLine("frame,ms,cycles,gc0");
            for(int iFrame=0;iFrame<n;iFrame++)
                if(iFrame%120==0||collections[iFrame]>0||allMs[iFrame]>=4)
                    events.WriteLine("{0},{1:F4},{2},{3}",iFrame,allMs[iFrame],work[iFrame],collections[iFrame]);
        }
        log.WriteLine(string.Join(",",new object[]{i,entry.Kind,entry.Style,id,entry.Title.Replace(","," "),scenario,
            spot==Partner.Classic?"classic":"smart",fps,size,dpi,side,density,scale*dpi,set,look.CardHead,look.CardNeck,look.CardCoat,
            look.CardAura,look.CardTrail,look.CardTrick,n,active,sleep,tricks,draws,kitten.state,d0,d1,d2,
            (hostBytes/(double)n).ToString("F1"),(trailBytes/(double)n).ToString("F1"),CardPerformanceChecks.Summary(hostMs,n),
            CardPerformanceChecks.Summary(trailMs,n),CardPerformanceChecks.Summary(allMs,n)}));
        if(action&&tricks==0)throw new InvalidDataException("Action did not start "+scenario);
        if(scenario=="sleep"&&sleep!=n)throw new InvalidDataException("Not continuously asleep");
    }
    internal void OffscreenClose(){EndRenderer();}
    internal void OffscreenAudit(string mode,CardBook book){
        var people=book.Entries.FindAll(e=>e.Kind==RewardKind.Pet&&e.Style==0||e.Kind==RewardKind.Myth||Rewards.NewFriend(e.Kind));
        Console.WriteLine("Entries="+book.Entries.Count+" actors="+people.Count);
        if(people.Count!=245)throw new InvalidDataException("Need all companions");
        if(!shuttingDown||Visible||monitor!=IntPtr.Zero)throw new InvalidOperationException("Not isolated");
        area=pocketArea=new Rectangle(0,0,3840,2160);ready=true;yarn=true;
        guide.Policy=ClassicFollow.HideOnText|ClassicFollow.NoMark;CardCloset.Live=new CardCloset(null);
        if(mode=="windows"||mode=="windowsdeep"||mode=="library"||mode=="active"||mode=="winraw"||mode=="winfast"||mode=="resize"||mode=="churn"){
            CardRoom.AuditRoom(mode,book);return;
        }
        using(var log=CardPerformanceChecks.Csv(mode))
        using(var tracks=new OffscreenTracks()){
            log.Write("index,kind,style,id,title,phase,follow,fps,size,dpi,side,density,unit,set,head,neck,coat,aura,trail,trick,n,moving,asleep,playing,painted,last,gc0,gc1,gc2,hostB,trailB");
            foreach(string channel in new[]{"host","trail","sum"})
                foreach(string stat in new[]{"avg","p50","p95","p99","max","late60","late30","late24"})log.Write(","+channel+"_"+stat);
            log.WriteLine();
            if(mode=="pilot"||mode=="sweep"){
                foreach(int i in new[]{0,125,168,205,232})AuditBatch(log,tracks,people[i],i,4,Partner.Classic,2,2,8,8,"jit",30);
                CardPerformanceChecks.Save(mode,0,true);
                for(int i=0;i<people.Count;i++){
                    if(mode=="pilot"&&i%31!=0)continue;
                    AuditBatch(log,tracks,people[i],i,4,Partner.Classic,2,2,36,10,"move",30);
                    if(i%20==19){CardPerformanceChecks.Save(mode,i+1,false);Console.WriteLine(mode+" "+(i+1));log.Flush();}
                }
            }else if(mode=="matrix"){
                foreach(int i in new[]{0,14,27,118,141,191,213,234}){
                    foreach(float scaleFactor in new[]{1.25f,1.50f,1.75f,2f}){
                        foreach(int set in new[]{0,4})
                            AuditBatch(log,tracks,people[i],i,set,Partner.Classic,2,scaleFactor,84,12,"move",60);
                    }
                    AuditBatch(log,tracks,people[i],i,4,Partner.Classic,1,2,96,20,"move",60);
                    AuditBatch(log,tracks,people[i],i,4,Partner.Smart,2,2,96,20,"move",60);
                    AuditBatch(log,tracks,people[i],i,4,Partner.Classic,2,2,96,20,"corner",60);
                    AuditBatch(log,tracks,people[i],i,4,Partner.Classic,2,2,132,32,"still",30);
                    AuditBatch(log,tracks,people[i],i,4,Partner.Classic,2,2,72,320,"sleep",20);
                    CardPerformanceChecks.Save(mode,i,false);Console.WriteLine(mode+" "+i);log.Flush();
                }
            }else if(mode=="actions"){
                for(int v=1;v<=CardGestures.Count;v++){
                    int id=Rewards.Host(RewardKind.Trick,v);
                    int i=people.FindIndex(e=>e.Kind==RewardKind.Pet&&e.Id==id);
                    if(i<0)throw new InvalidDataException("Action model "+v);
                    // Start the measured interval just before the earliest trick.
                    AuditBatch(log,tracks,people[i],i,4,Partner.Classic,2,2,(int)Math.Ceiling(30*(1.2+CardGestures.Duration(v))),32,"action-"+v,30);
                    log.Flush();
                }
            }else if(mode=="hour"||mode=="hourprobe"||mode=="hourserial"){
                int i=people.FindIndex(e=>e.Kind==RewardKind.Myth&&e.Style==CardMyths.CloudWhale);
                AuditBatch(log,tracks,people[i],i,4,Partner.Classic,1,1.5f,72,320,"sleep",20);
                CardPerformanceChecks.Save("baseline",0,true);
                AuditBatch(log,tracks,people[i],i,4,Partner.Classic,1,1.5f,72000,320,"sleep",20);
                CardPerformanceChecks.Save("hour",72000,false);CardPerformanceChecks.Save("hour",72000,true);
            }else if(mode=="longrun"){
                AuditBatch(log,tracks,people[213],213,4,Partner.Classic,2,2,60,20,"jit",60);
                CardPerformanceChecks.Save("baseline",0,true);
                AuditBatch(log,tracks,people[213],213,4,Partner.Classic,2,2,7200,32,"move",60);
                CardPerformanceChecks.Save("move",7200,false);
                AuditBatch(log,tracks,people[213],213,4,Partner.Classic,2,2,6000,320,"sleep",20);
                CardPerformanceChecks.Save("sleep",6000,false);
                AuditBatch(log,tracks,people[213],213,4,Partner.Classic,2,2,4800,40,"corner",60);
                CardPerformanceChecks.Save("corner",4800,false);
                CardPerformanceChecks.Save("corner",4800,true);
            }else if(mode=="switches"){
                int i=213;PetLook look=AuditChoose(people[i],i,4,Partner.Classic,2,2,"move");
                using(var detail=CardPerformanceChecks.Csv("surface")){
                    detail.WriteLine("n,dpi,side,density,ms,bytes,steadyMs,gc0,gc1,gc2");
                    int f=0;
                    for(int j=0;j<96;j++){
                        float factor=new[]{1.25f,1.50f,1.75f,2f}[j%4];
                        var first=new Input{pointer=AuditPointer(f,1.0/60,false),time=2+f/60.0,dt=1.0/60,demo="",reset=true};
                        int g0=GC.CollectionCount(0),g1=GC.CollectionCount(1),g2=GC.CollectionCount(2);
                        long b=CardPerformanceChecks.Alloc(),t=Stopwatch.GetTimestamp();
                        dpi=factor;CreateSurface();Render(first);bmpGraphics.Flush(FlushIntention.Sync);
                        double ms=CardPerformanceChecks.Millis(Stopwatch.GetTimestamp()-t);long bytes=CardPerformanceChecks.Alloc()-b;
                        int d0=GC.CollectionCount(0)-g0,d1=GC.CollectionCount(1)-g1,d2=GC.CollectionCount(2)-g2;
                        f++;t=Stopwatch.GetTimestamp();
                        for(int k=0;k<35;k++,f++){
                            Render(new Input{pointer=AuditPointer(f,1.0/60,false),time=2+f/60.0,dt=1.0/60,demo=""});
                            bmpGraphics.Flush(FlushIntention.Sync);
                        }
                        double steady=CardPerformanceChecks.Millis(Stopwatch.GetTimestamp()-t)/35;
                        if(Visible||trailLayer!=null||model.AuditLook().Myth!=look.Myth)throw new InvalidDataException();
                        detail.WriteLine("{0},{1},{2},{3},{4:F4},{5},{6:F4},{7},{8},{9}",j,dpi,side,density,ms,bytes,steady,d0,d1,d2);
                        if(j%8==7)CardPerformanceChecks.Save(mode,j+1,false);
                    }
                }
            }else throw new ArgumentException(mode);
        }
    }
}
internal sealed partial class CardRoom
{
    static void AuditEvent(StreamWriter log,string page,int n,int amount,float density,Action action){
        int g0=GC.CollectionCount(0),g1=GC.CollectionCount(1),g2=GC.CollectionCount(2);
        long b=CardPerformanceChecks.Alloc(),t=Stopwatch.GetTimestamp();
        action();
        double ms=CardPerformanceChecks.Millis(Stopwatch.GetTimestamp()-t);long bytes=CardPerformanceChecks.Alloc()-b;
        log.WriteLine("{0},{1},{2},{3},{4:F4},{5},{6},{7},{8}",
            n,amount,density,page,ms,bytes,GC.CollectionCount(0)-g0,GC.CollectionCount(1)-g1,GC.CollectionCount(2)-g2);
    }
    static void AuditFill(CardBook b,int copies){
        b.Cards.Clear();b.Known.Clear();b.WelcomeDone=true;
        for(int c=0;c<copies;c++)foreach(var item in b.Entries){
            b.Known.Add(item.Plate);
            b.Cards.Add(item.Make(392+b.Cards.Count,1+b.Cards.Count,Math.Max(0,item.Series)));
        }
    }
    void AuditLiving(StreamWriter log,Graphics g,float density){
        Action<string,Action> measure=delegate(string name,Action paint){
            for(int j=-2;j<14;j++){
                int n=j;
                AuditEvent(log,name,n,book.Cards.Count,density,delegate{
                    Advance(now+.04);paint();g.Flush(FlushIntention.Sync);
                });
            }
        };
        Action full=delegate{PaintRoom(g,density);};
        measure("market",full);
        measure("paper",delegate{wash.Paint(g,density);});
        var state=g.Save();g.ScaleTransform(density,density);PenKit.Quality(g);
        measure("background",delegate{g.Clear(milk);Shade(g,R(0,0,W,H),C(0xfffdf7),C(0xfff1dc),90,0);});
        measure("header",delegate{hits.Clear();Header(g);});
        measure("packets",delegate{
            for(int i=0;i<4;i++)Packet(g,i,164+251*i,i==0?341:360,i==0?.89f:.76f,i==0?0:(i-1.5f)*2.1f,i==0,0);
        });
        Action covers=delegate{
            for(int i=0;i<4;i++){
                var tr=g.Save();g.TranslateTransform(164+251*i,i==0?341:360);g.RotateTransform(i==0?0:(i-1.5f)*2.1f);
                g.ScaleTransform(i==0?.89f:.76f,i==0?.89f:.76f);g.TranslateTransform(-135,-193);
                // Measure GDI+ on the raw print, independent of the tilt
                // sampler and display-scale surfaces used in "packets".
                g.DrawImage(jackets[i],R(0,0,270,386));g.Restore(tr);
            }
        };
        measure("covers",covers);
        g.InterpolationMode=InterpolationMode.Bilinear;
        measure("covers-bilinear",covers);
        g.Restore(state);
        Do("tab1");measure("album",full);
        Inspect(book.Cards.Find(c=>c.Kind==RewardKind.Myth&&c.Style==5));
        measure("detail",full);
        Do("back");Do("tab2");measure("guide",full);
        Do("tab3");measure("dress",full);
        Do("walk");measure("walk",full);
        Do("picker");measure("picker",full);
        if(Visible||IsHandleCreated||Audible)throw new InvalidOperationException("UI escaped");
    }
    static void AuditCompare(string mode,Bitmap frame,StreamWriter log,string key){
        string dir=Path.Combine(CardPerformanceChecks.Root,"reference");
        Directory.CreateDirectory(dir);
        string path=Path.Combine(dir,key+".png");
        if(mode=="winraw"){frame.Save(path,ImageFormat.Png);return;}
        using(var before=new Bitmap(path))AuditDiff(before,frame,log,key);
    }
    static unsafe void AuditDiff(Bitmap before,Bitmap frame,StreamWriter log,string key){
            var rect=new Rectangle(0,0,frame.Width,frame.Height);
            var a=before.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
            var b=frame.LockBits(rect,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
            int changed=0,worst=0,visible=0;long sum=0;
            try{
                for(int y=0;y<rect.Height;y++){
                    byte* p=(byte*)a.Scan0+y*a.Stride;byte* q=(byte*)b.Scan0+y*b.Stride;
                    for(int x=0;x<rect.Width;x++,p+=4,q+=4){
                        int delta=0;
                        for(int j=0;j<3;j++){int d=Math.Abs(p[j]-q[j]);delta=Math.Max(delta,d);sum+=d;}
                        if(delta!=0)changed++;
                        if(delta>2)visible++;
                        worst=Math.Max(worst,delta);
                    }
                }
            }finally{before.UnlockBits(a);frame.UnlockBits(b);}
            log.WriteLine("{0},{1},{2},{3},{4},{5}",key,frame.Width*frame.Height,changed,visible,worst,sum);
            if(worst>8||visible>frame.Width*frame.Height/1000)throw new InvalidDataException("Image mismatch "+key+" delta "+worst+" changed "+visible);
    }
    long AuditCacheBytes(){
        long bytes=0;
        var field=typeof(FlatJacket).GetField("image",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        foreach(var slot in flatJackets)if(slot!=null){
            var bitmap=(Bitmap)field.GetValue(slot);
            if(bitmap!=null)bytes+=(long)bitmap.Width*bitmap.Height*4;
        }
        if(bytes>6L*1024*1024)throw new InvalidOperationException("Exceeded 6 MiB");
        return bytes;
    }
    void AuditForms(string mode,StreamWriter log,StreamWriter pixels,float dpi){
        FitTo(new Rectangle(0,0,3840,2160),dpi);
        skipFlatJackets=mode=="winraw";
        var bounds=ClientRectangle;
        using(var image=new Bitmap(bounds.Width,bounds.Height,PixelFormat.Format32bppRgb))
        using(var sink=Graphics.FromImage(image))
        using(var buffers=new BufferedGraphicsContext()){
            buffers.MaximumBuffer=new Size(bounds.Width+1,bounds.Height+1);
            string phase=reduce?"quiet":"motion";
            Action paint=delegate{
                Advance(now+.04);
                using(var buf=buffers.Allocate(sink,bounds)){
                    using(var e=new PaintEventArgs(buf.Graphics,bounds))OnPaint(e);
                    buf.Render(sink);sink.Flush(FlushIntention.Sync);
                }
                if(Visible||IsHandleCreated||Audible)throw new InvalidOperationException("UI escaped");
            };
            for(int i=-2;i<20;i++){
                AuditEvent(log,phase,i,book.Cards.Count,dpi,paint);
                if(i==3)AuditCompare(mode,image,pixels,phase+"-"+dpi+"-still");
            }
            long cached=AuditCacheBytes();
            if((mode=="winraw")!=(cached==0))throw new InvalidDataException("Wrong cache state");
            for(int k=0;k<4;k++){
                series=k;mx=150+243*k;over="set"+((k+1)%4);
                AuditEvent(log,phase+"-over",k,book.Cards.Count,dpi,paint);
                AuditCompare(mode,image,pixels,phase+"-"+dpi+"-"+k);
            }
            tear=.63f;over="seal";paint();AuditCompare(mode,image,pixels,phase+"-"+dpi+"-rip");
            Console.WriteLine("{0} {1} {2} -> {3} cache bytes / {4}x{5}",phase,dpi,cached,AuditCacheBytes(),bounds.Width,bounds.Height);
            StartPage(Album);
            if(AuditCacheBytes()!=0)throw new InvalidOperationException("Page leak");
        }
    }
    void AuditResize(StreamWriter log){
        int n=0;
        foreach(float dpi in new[]{1f,1.25f,1.5f,1.75f,2f,2.5f,3f,1.25f,2f,1f}){
            int w=(int)(W*dpi),h=(int)(H*dpi);
            using(var before=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
            using(var after=new Bitmap(w,h,PixelFormat.Format32bppPArgb)){
                before.SetResolution(96*dpi,96*dpi);after.SetResolution(96*dpi,96*dpi);
                using(var a=Graphics.FromImage(before))using(var b=Graphics.FromImage(after)){
                    series=n%4;
                    for(int i=0;i<3;i++){
                        Advance(now+.09);
                        mx=65+113*i;over=i==1?"set"+((series+1)%4):"";
                        if(i==2){var clip=new Rectangle(50,h/3,w-111,h/3);a.SetClip(clip);b.SetClip(clip);}
                        skipFlatJackets=true;PaintRoom(a,dpi);a.Flush(FlushIntention.Sync);
                        skipFlatJackets=false;PaintRoom(b,dpi);b.Flush(FlushIntention.Sync);
                        long cached=AuditCacheBytes();
                        AuditDiff(before,after,log,(reduce?"quiet":"motion")+"-"+n+"-"+dpi+"-"+i+"-"+cached);
                    }
                }
            }
            n++;
        }
    }
    static void AuditCacheChurn(CardBook book,StreamWriter log){
        using(var image=new Bitmap(W*2,H*2,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(image)){
            for(int n=0;n<160;n++){
                bool cache=(n/40)%2==1;
                var room=new CardRoom(book,n%2==1,0,0,new CardCloset(null));
                try{
                    room.skipFlatJackets=!cache;
                    room.series=n%4;
                    AuditEvent(log,cache?"cached":"raw",n,book.Cards.Count,2,delegate{
                        room.Advance(2);room.PaintRoom(g,2);g.Flush(FlushIntention.Sync);
                    });
                    if((room.AuditCacheBytes()>0)!=cache)throw new InvalidOperationException("Wrong cache state");
                    if(n%3==0)room.StartPage(Album);
                    if(room.Visible||room.IsHandleCreated)throw new InvalidOperationException("UI escaped");
                }finally{room.Dispose();}
                if(room.AuditCacheBytes()!=0)throw new InvalidDataException("Disposed cache");
                if(n%8==7){
                    CardPerformanceChecks.Save(cache?"cached":"raw",n+1,false);
                    CardPerformanceChecks.Save(cache?"cached":"raw",n+1,true);
                    log.Flush();
                }
            }
        }
    }
    internal static void AuditRoom(string mode,CardBook b){
        using(var log=CardPerformanceChecks.Csv(mode)){
            if(mode=="resize"){
                log.WriteLine("scene,pixels,changed,delta3,worst,rgb_error");
                AuditFill(b,1);
                foreach(bool quiet in new[]{false,true})using(var room=new CardRoom(b,quiet,0,0,new CardCloset(null)))room.AuditResize(log);
                return;
            }
            log.WriteLine("round,cards,dpi,page,ms,bytes,gc0,gc1,gc2");
            if(mode=="churn"){AuditFill(b,1);AuditCacheChurn(b,log);return;}
            if(mode=="winraw"||mode=="winfast"){
                AuditFill(b,1);
                using(var pixels=CardPerformanceChecks.Csv(mode+"-pixels")){
                    pixels.WriteLine("scene,pixels,changed,delta3,worst,rgb_error");
                    foreach(float dpi in new[]{1.25f,1.50f,1.75f,2f})foreach(bool quiet in new[]{false,true}){
                        using(var room=new CardRoom(b,quiet,0,0,new CardCloset(null)))room.AuditForms(mode,log,pixels,dpi);
                        CardPerformanceChecks.Save(quiet?"quiet":"motion",(int)(dpi*100),true);
                        log.Flush();pixels.Flush();
                    }
                }
                return;
            }
            if(mode=="active"){
                AuditFill(b,1);
                foreach(float dpi in new[]{1.25f,2f}){
                    using(var image=new Bitmap((int)(W*dpi),(int)(H*dpi),PixelFormat.Format32bppPArgb))
                    using(var g=Graphics.FromImage(image))
                    using(var room=new CardRoom(b,false,0,0,new CardCloset(null))){
                        room.FitTo(new Rectangle(0,0,3840,2160),dpi);
                        room.AuditLiving(log,g,dpi);
                    }
                    log.Flush();
                }
                return;
            }
            if(mode=="library"){
                foreach(int copies in new[]{1,5,10,20}){
                    AuditFill(b,copies);
                    CardPerformanceChecks.Save("start",b.Cards.Count,true);
                    using(var room=new CardRoom(b,false,0,0,new CardCloset(null))){
                        room.Do("tab1");
                        for(int n=0;n<10;n++){
                            AuditEvent(log,"reindex",n,b.Cards.Count,1,room.Reindex);
                            AuditEvent(log,"category",n,b.Cards.Count,1,delegate{room.Do("tab2");});
                            AuditEvent(log,"outfits",n,b.Cards.Count,1,delegate{room.Do("tab3");});
                            AuditEvent(log,"album",n,b.Cards.Count,1,delegate{room.Do("tab1");});
                        }
                    }
                    CardPerformanceChecks.Save("end",b.Cards.Count,true);log.Flush();
                }
                return;
            }
            AuditFill(b,1);var list=b.Cards.FindAll(c=>c.IsMount&&!c.IsFigure);
            CardPerformanceChecks.Save(mode,0,true);
            int rounds=mode=="windowsdeep"?144:64;
            for(int n=0;n<rounds;n++){
                float density=1.25f+(n%4)*.25f;
                using(var image=new Bitmap((int)(W*density),(int)(H*density),PixelFormat.Format32bppPArgb))
                using(var g=Graphics.FromImage(image)){
                CardRoom room=null;
                try{
                    AuditEvent(log,"open",n,b.Cards.Count,density,delegate{
                        room=new CardRoom(b,false,0,0,new CardCloset(null));
                        room.FitTo(new Rectangle(0,0,3840,2160),density);
                    });
                    // No handle or message pump. Use real paint and route commands.
                    Action draw=delegate{
                        room.Advance(room.now+1.05);room.PaintRoom(g,density);
                        g.Flush(FlushIntention.Sync);
                        if(room.Visible||room.IsHandleCreated||room.Audible)throw new InvalidOperationException("UI escaped");
                    };
                    AuditEvent(log,"market",n,b.Cards.Count,density,draw);
                    AuditEvent(log,"album",n,b.Cards.Count,density,delegate{room.Do("tab1");draw();});
                    AuditEvent(log,"album-hot",n,b.Cards.Count,density,draw);
                    AuditEvent(log,"detail",n,b.Cards.Count,density,delegate{room.Inspect(list[(217+37*n)%list.Count]);draw();});
                    AuditEvent(log,"detail-hot",n,b.Cards.Count,density,draw);
                    if(n%2==0){
                        AuditEvent(log,"camera",n,b.Cards.Count,density,delegate{room.Do("camera");draw();});
                        if(room.proof==null)throw new InvalidDataException("No proof");
                        AuditEvent(log,"postcard",n,b.Cards.Count,density,delegate{room.Do("photo"+((n/2)%4));draw();});
                        room.Do("back");
                    }
                    room.Do("back");
                    AuditEvent(log,"guide",n,b.Cards.Count,density,delegate{
                        room.Do("tab2");room.page=(n*7)%room.Pages;draw();
                    });
                    AuditEvent(log,"dress",n,b.Cards.Count,density,delegate{room.Do("tab3");draw();});
                    AuditEvent(log,"walk",n,b.Cards.Count,density,delegate{room.Do("walk");draw();});
                    AuditEvent(log,"picker",n,b.Cards.Count,density,delegate{room.Do("picker");draw();});
                    if(!room.picker)throw new InvalidDataException("No picker");
                }finally{
                    if(room!=null)AuditEvent(log,"dispose",n,b.Cards.Count,density,room.Dispose);
                }
                }
                if(n%4==3){
                    CardPerformanceChecks.Save(mode,n+1,false);
                    if(n%16==15)CardPerformanceChecks.Save(mode,n+1,true);
                    log.Flush();Console.WriteLine(mode+" "+(n+1));
                }
            }
        }
    }
}
#endif
