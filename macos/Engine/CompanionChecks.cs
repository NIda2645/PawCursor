using System;
using Pocket;

// Replay the same ABI packets the AppKit and GTK hosts send. No screen
// capture, real pointer events, user settings or audio output are required.
internal static class CompanionChecks
{
    static void Require(bool test,string name)
    {
        if(!test)throw new InvalidOperationException("Companion: "+name);
    }
    static Tick Payload(int hz=60,int size=1,int kind=Partner.Cat,int spot=Partner.Smart) => new() {
        Width=1440,Height=860,Scale=2,Delta=1d/hz,Size=size,Spot=spot,
        X=712,Y=448,Kind=kind,Volume=35,PinX=374,PinY=581
    };
    static void Wait(Simulation sim,in Tick q,double duration)
    {
        for(int i=0;i<(int)Math.Round(duration/q.Delta);i++)sim.Advance(q);
    }
    static void Swats(int flag)
    {
        using var sim=new Simulation();
        var q=Payload();
        Wait(sim,q,2.5);
        q.Buttons=1;
        q.Flags=flag|Tick.Held;
        sim.Advance(q);
        q.Buttons=0;
        for(int i=0;i<10;i++) {
            if(flag==Tick.Drag)q.X+=22;
            sim.Advance(q);
            Require(sim.CatState!="pawLeft","tap fired before release");
        }
        q.Flags=flag&~Tick.Drag;
        Wait(sim,q,1.5);
        int sound=sim.Render(q).Sounds;
        Require(((sound&4)!=0)==(flag==0),$"left click/drag suppression {flag} {sound}");
        if(flag!=0)return;
        foreach(int mask in new[]{2,4}) {
            q.Buttons=mask;
            sim.Advance(q);
            q.Buttons=0;
            Wait(sim,q,1.8);
            Require((sim.Render(q).Sounds&(mask==2?8:16))!=0,"right/middle tap "+mask);
        }
    }
    static void Orbit(int hz,int size,int direction,bool pair,bool stage)
    {
        using var sim=new Simulation();
        var q=Payload(hz,size,pair?Partner.Pair:Partner.Cat);
        if(stage) {
            q.Flags=Tick.Stage|Tick.Inside;
            q.Width=508;q.Height=408;q.X=275;q.Y=265;
        }
        Wait(sim,q,3);
        var role=Partner.New(q.Kind,0);role.Size=size;
        double u=pair?role.DollScale:stage?size switch {0=>1.16,1=>1.38,_=>1.56}:role.CatScale;
        var center=sim.CatFoot-new Vec(0,42*u);
        double start=Math.Atan2(q.Y-center.Y,q.X-center.X);
        int fell=-1;
        for(int i=0;i<=hz;i++) {
            double angle=start+direction*i*2*Math.PI/hz;
            q.X=Math.Round(center.X+Math.Cos(angle)*81*u);
            q.Y=Math.Round(center.Y+Math.Sin(angle)*65*u);
            sim.Advance(q);
            if(sim.CatState=="spinFall" && fell<0)fell=i;
        }
        string which=$"{hz}Hz size {size} dir {direction} pair {pair} stage {stage}";
        Require(fell>=hz*.67 && fell<=hz,$"orbit {which} frame {fell}");
        Require((sim.Render(q).Sounds&256)!=0,"fall cue "+which);
        Wait(sim,q,4);
        Require(sim.CatState!="spinFall" && !sim.Crossing,"recovery "+which);
    }
    static void Flight(int hz,int size,int direction)
    {
        using var sim=new Simulation();
        var q=Payload(hz,size);
        q.X=direction>0?232:1192;
        q.Y=458;
        double first=q.X;
        Wait(sim,q,2.5);
        bool ran=false,clicked=false;
        double height=0;
        for(int i=0;i<4*hz;i++) {
            double v=Math.Min(1,i/(hz*.19));
            q.X=first+direction*877*v*v*(3-2*v);
            q.Y=458-116*v*v*(3-2*v);
            bool press=!clicked && sim.CatState=="pounce" && sim.Lift>22;
            if(press)clicked=true;
            q.Flags=press?Tick.Held:0;
            q.Buttons=press?1:0;
            sim.Advance(q);
            if(sim.CatState=="run" && height==0)ran=true;
            if(sim.CatState=="pounce")height=Math.Max(height,sim.Lift);
        }
        var frame=sim.Render(q);
        Require(ran && height>32 && clicked && sim.CatState!="pounce" && (frame.Sounds&68)==68,
            $"run, jump, buffered swat and landing {hz}/{size}/{direction} lift {height} sounds {frame.Sounds}");
        Require(frame.Alpha==1 && !sim.Footprint.Contains((float)q.X,(float)q.Y),"covered pointer");
    }
    static void Fixed()
    {
        using var sim=new Simulation();
        foreach(int kind in new[]{Partner.Cat,Partner.Pair,Partner.Bubu,Partner.Balls}) {
            for(int spot=0;spot<=4;spot++) {
                var q=Payload(60,1,kind,spot);
                if(kind==Partner.Balls)q.Id=40;
                Wait(sim,q,2);
                var origin=sim.Foot;
                q.X=-330;q.Y=800;q.Flags=Tick.NoPointer;
                Wait(sim,q,1.5);
                Require((origin-sim.Foot).Length<1,"fixed spot "+kind+"/"+spot);
            }
        }
    }
    public static void Verify()
    {
        foreach(int block in new[]{0,Tick.Drag,Tick.Reduce,Tick.NoPointer,Tick.Menu,Tick.Precision})Swats(block);
        foreach(int hz in new[]{30,60,120})for(int size=0;size<3;size++)foreach(int sign in new[]{-1,1}) {
            Flight(hz,size,sign);
            Orbit(hz,size,sign,false,false);
            Orbit(hz,size,sign,true,false);
            Orbit(hz,size,sign,false,true);
        }
        Fixed();
        Console.WriteLine("Companion: buttons, drag, menus, 18 flights, 54 orbits, sound, recovery and 20 pins OK.");
    }
}
