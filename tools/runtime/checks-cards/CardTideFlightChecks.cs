#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Pocket;

// Deterministic rest lottery. This constructor is compiled in this isolated
// test executable only, never into the desktop or Studio.
internal sealed partial class Kitten
{
    public Kitten(){}
    internal Kitten(int seed){rng=new Random(seed);}
    internal bool FlyingNow { get { return flying||airBlend>0; } }
}
internal sealed partial class Cat
{
    internal double FlightClearance(bool dressed){
        if(xMin<=radius||yMin<=radius||xMax>=w-radius-1||yMax>=h-radius-1)
            throw new InvalidOperationException("flight border "+coat+" "+tide);
        double low=999;int cap=0;
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            if(parts[i]==0)continue;
            if(parts[i]>=HBase&&parts[i]<=HGlow)cap++;
            double yWorld=new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up);
            low=Math.Min(low,yWorld);
        }
        if(low>110||double.IsNaN(low)||dressed&&cap==0)
            throw new InvalidOperationException("missing flight silhouette "+coat+"/"+tide);
        return low;
    }
}
internal static class CardTideFlightChecks
{
    const int D=344,Fps=30;
    static int taps,rests,airframes,hats;
    static void Check(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
    internal static FrameInput PathFrame(int id,int f){
        double t=f/(double)Fps;
        double x=390,y=390;
        if(t<2.58)x+=Math.Max(0,t-.45)*86;
        else{
            x+=2.13*86;
            double a=Math.Min(.4,t-2.58);
            x+=86*a+(.5/.4)*(385-86)*a*a;
            x+=385*Ease.Bound(t-2.98,0,1.42);
            if(t>=4.4){
                double theta=Math.PI*Ease.Limit((t-4.4)/.72),r=385*.72/Math.PI;
                x+=r*Math.Sin(theta);y+=r*Axes.Below*(1-Math.Cos(theta));
                x-=385*Ease.Bound(t-5.12,0,1.03);
                double b=Ease.Bound(t-6.15,0,.85);
                x-=385*(b-.5*b*b/.85);
            }
        }
        return new FrameInput{time=t,dt=1.0/Fps,x=x,y=y,width=1760,height=820,unit=1,animal=id,
            reset=f==0,guided=true,tether=true,reach=38,gazeX=x,gazeY=y,demo="",suppressIdle=true};
    }
    static void Idle(int id,int v,PetLook look){
        bool bell=AnimalBook.Get(id).Guest==GroveKind.Jellyfish;
        // Seed one used to produce an idle strike at exactly t=5s.
        for(int seed=0;seed<(bell?80:3);seed++)for(int mode=0;mode<4;mode++){
            var k=new Kitten(seed);k.CardRider(look,false);
            int hits=0;
            for(int n=0;n<287;n++){
                int key=mode==3&&n==158?1+seed%3:0;
                var input=new FrameInput{time=2197+n/30.0,dt=1.0/30,width=1760,height=900,x=490,y=360,
                    lockX=490,lockY=346,gazeX=490,gazeY=360,guided=mode!=0,classic=mode==1,tether=mode==2,
                    animal=id,reach=38,unit=1,reset=n==0,suppressIdle=false,demo="",press=key};
                k.Step(input);
                if(k.hit!=0)hits++;
                if(bell&&(mode!=3||n<158||n>207)){
                    Check(k.pose.wristL==0&&k.pose.wristR==0&&k.pose.stretch==0,"idle arm target "+seed);
                }
            }
            Check(hits==(mode==3?1:0),"idle contact "+id+"/"+v+" mode "+mode+" seed "+seed+" hits "+hits);
            if(mode==3)taps++;else rests++;
        }
    }
    static int freeFlights;
    static void RestPivot(int id,int v,PetLook look){
        // The final 31 pixels are a slow approach. Once settled, the
        // pursuit solver faces the camera without a new pointer sample.
        foreach(int fps in new[]{24,60,144})foreach(bool reduce in new[]{false,true}){
            var k=new Kitten(31);k.CardRider(look,false);
            int launches=0;bool flying=false;
            double flight=0,drift=0;
            for(int n=0;n<fps*7.6;n++){
                double t=n/(double)fps,u=Ease.Bound(t-.56,0,2.44);
                double x=350+302*u+28*Ease.Bound(t-3,0,1.10);
                var f=new FrameInput{time=8393+t,dt=1.0/fps,width=1720,height=920,x=x,
                    y=298+32*Math.Cos(u*4),reach=38,animal=id,unit=1,reset=n==0,
                    suppressIdle=true,demo="",reduced=reduce};
                double beforeX=k.x,beforeY=k.y;
                k.Step(f);
                if(!flying&&k.FlyingNow)launches++;
                if(t>6.1)drift+=Math.Abs(k.x-beforeX)+Math.Abs(k.y-beforeY);
                flying=k.FlyingNow;
                if(flying){
                    Check(t>=.56&&t<5.9,"rest takeoff "+id+" "+v);
                    flight+=f.dt;
                }
            }
            Check(launches==1&&flight>1.5&&drift<1.5,"free follow "+id+" "+v+" "+fps);freeFlights++;
        }
    }
    static int aeroTaps;
    static void AeroTap(int id,int v,PetLook look){
        foreach(int fps in new[]{24,60,144}){
            var k=new Kitten(94);k.CardRider(look,false);
            int hits=0,step=(int)(1.42*fps);
            for(int n=0;n<fps*3.67;n++){
                double t=n/(double)fps,x=350+306*Ease.Bound(t-.56,0,2.1);
                var f=new FrameInput{time=4931+t,dt=1.0/fps,width=1720,height=920,x=x+38,y=395,
                    lockX=x,lockY=395,gazeX=x+38,gazeY=395,face=t<.13?-1.57:1.57,classic=true,
                    guided=true,reach=38,animal=id,unit=1,reset=n==0,suppressIdle=true,demo="",
                    directHit=true,press=n==step?(fps==24?1:fps==60?2:3):0};
                k.Step(f);
                if(k.hit!=0)hits++;
                if(t<.45||t>3.45)Check(!k.FlyingNow,"false takeoff "+id+" "+v+" "+fps+" "+n);
                if(n==step-1||n==(int)(2.47*fps))Check(k.FlyingNow,"grounded "+id+" "+v+" "+fps+" "+n);
            }
            Check(hits==1,"airborne click "+id+" "+v+" "+fps+" "+hits);aeroTaps++;
        }
    }
    static void Audio(int id,PetLook look){
        using(var sound=new Effects(true)){
            sound.SetVolume(100);
            var k=new Kitten(91);k.CardRider(look,false);
            for(int n=0;n<42;n++){
                double x=280+n*5.57;
                var f=new FrameInput{time=768+n/60.0,dt=1.0/60,width=1680,height=880,x=x+38,y=360,
                    lockX=x,lockY=360,gazeX=x+38,gazeY=360,face=1.57,guided=true,classic=true,
                    animal=id,reach=38,unit=1,reset=n==0,suppressIdle=true,demo=""};
                k.Step(f);
                sound.CardStep(id,look,k.state,f.time,k.hit,k.voice,k.motionCue,k.ShoreQuiet);
            }
            Check(k.FlyingNow,"launch "+id);
            Check(!sound.Tested.Contains("step"),"airborne impacts "+id);
            Check(sound.Tested.Contains("wings")&&sound.AuditedClip=="@wings","missing wing cue "+id);
            sound.Tested.Clear();
            sound.CardStep(id,look,"idle",771,0,false,null,false);
            sound.CardStep(id,look,"walk",772,0,false,null,false);
            sound.CardStep(id,look,"walk",772.2,0,false,null,false);
            Check(sound.Tested.Contains("step")&&!sound.Tested.Contains("wings"),"missing step after flight "+id);
        }
    }
    static void Follow(int id,int v,PetLook look,Cat m,IntPtr bits,Graphics g,StreamWriter report){
        var spec=AnimalBook.Get(id);
        var k=new Kitten(71);k.CardRider(look,false);
        var trail=new CardTrailRun();
        string name=v>0?CardTide.Name(v):spec.Label;
        int marks=0,launches=0;bool air=false;
        double low=999,peak=0,wing=-999,minWing=999,pairLow=999,pairHigh=-999;
        m.Preview=look;
        for(int n=0;n<=282;n++){
            var f=PathFrame(id,n);
            k.Step(f);Posture p=k.pose;
            var wake=CardTracks.Wake(id,look.Buddy,look.Myth,p);
            trail.Advance(1,f.time,(float)k.x,(float)k.y,1,1,k.state,n==0,wake);
            if(!air&&k.FlyingNow)launches++;
            air=k.FlyingNow;
            if(n>=36&&n<79&&trail.Count>0)marks++;
            m.CardState=k.state;m.CardSeconds=k.CardSeconds;
            g.Clear(Color.Transparent);g.Flush();
            m.DrawDirect(bits,D,g,D*.5f,D*.7f,1.34f,id,p,f.time);
            double clearance=m.FlightClearance(false);
            if(n>=98&&n<194){
                Check(air&&p.ground<.01&&wake==CardWake.Air,"lost flight "+name+" "+n);
                Check(trail.Count>0,"lost wake "+name+" "+n);
                low=Math.Min(low,clearance);peak=Math.Max(peak,Math.Abs(p.roll));
                double up=p.fl.y-p.chest.y,pair=p.bl.z-p.br.z;
                wing=Math.Max(wing,up);minWing=Math.Min(minWing,up);
                pairLow=Math.Min(pairLow,pair);pairHigh=Math.Max(pairHigh,pair);
                airframes++;
            }
            if(n>253){
                Check(!air&&trail.Count==0,"unsettled "+name);
                if(!FlightMotion.Hovers(v))Check(clearance<3.2,"hover after landing "+name);
            }
            if(n==81||n==97||n==111||n==129||n==139||n==148||n==158||n==177||n==200||n==246){
                foreach(int hat in new[]{28,30,32,34}){
                    var dressed=look;dressed.CardHead=(byte)hat;dressed.CardNeck=(byte)(25+n%8);
                    m.Preview=dressed;
                    g.Clear(Color.Transparent);g.Flush();
                    m.DrawDirect(bits,D,g,D*.5f,D*.7f,1.34f,id,p,f.time);
                    m.FlightClearance(true);hats++;
                }
                m.Preview=look;
            }
        }
        Check(launches==1&&marks>30,"trail reset during hop "+name+" "+marks+" "+launches);
        Check(low>2&&pairHigh-pairLow<.45&&peak>.073,"dragging feet or flat turn "+name+" "+low+" "+peak);
        if(spec.Group=="birds")Check(wing-minWing>29,"frozen wings "+name);
        report.WriteLine(string.Join("\t",id,v,name,launches,marks,low,peak,wing-minWing,pairHigh-pairLow));
    }
    [STAThread] static int Main(string[] args){
        IntPtr pixels=IntPtr.Zero;
        try{
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            string dir=Path.GetFullPath(args[0]);Directory.CreateDirectory(dir);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dir,Guid.NewGuid().ToString("N")));
            pixels=Marshal.AllocHGlobal(D*D*4);int count=0;
            using(var model=new Cat(2))
            using(var image=new Bitmap(D,D,D*4,PixelFormat.Format32bppPArgb,pixels))
            using(var g=Graphics.FromImage(image))
            using(var report=new StreamWriter(Path.Combine(dir,"flight.tsv"),false,new UTF8Encoding(true))){
                PenKit.Quality(g);
                report.WriteLine("id\ttide\tname\tlaunches\tslowTrailFrames\tclearance\tbank\twingTravel\tstepDifference");
                for(int i=AnimalBook.First;i<Cat.CoatCount+CardTide.Count;i++){
                    int v=Math.Max(0,i-Cat.CoatCount+1);
                    int id=v>0?CardTide.BaseId(v):i;
                    var a=AnimalBook.Get(id);
                    if(a==null)continue;
                    var look=v>0?CardTide.Look(v):PetLook.Original(id);
                    if(v>0?CardTide.Swims(v)&&v!=CardTide.Fiddler&&v!=CardTide.Croc&&v!=CardTide.Lobster:
                        a.Guest==GroveKind.Jellyfish||a.Guest==GroveKind.Octopus||a.Guest==GroveKind.Shark)Idle(id,v,look);
                    if(v>0?!FlightMotion.Winged(v):!FlightMotion.Winged(a))continue;
                    if(v==0&&a.Group=="birds")Audio(id,look);
                    RestPivot(id,v,look);AeroTap(id,v,look);
                    Follow(id,v,look,model,pixels,g,report);count++;
                }
            }
            Check(count>=32&&rests>=393&&taps>=131&&aeroTaps>=96&&freeFlights>=192,"missing pack cases");
            Console.WriteLine("{0} flight rigs, {1} sustained air frames, {2} hats, {3} quiet rests, {4} aquatic taps, {5} flying taps, {6} free flights",count,airframes,hats,rests,taps,aeroTaps,freeFlights);
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{if(pixels!=IntPtr.Zero)Marshal.FreeHGlobal(pixels);}
    }
}
#endif
