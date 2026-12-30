#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.IO;
using Pocket;

// Exercise the same guide and clocks as Tick with simulated input only.
// No Forms, cursor APIs or code that loads a saved user configuration.
internal static class CardGestureRhythm
{
    const int MainId=10;
    static readonly RectangleF Work=new RectangleF(0,0,1600,900);
    static int failures;
    static bool verbose;
    static void Check(bool yes,string label){
        if(yes)return;
        failures++;if(failures<16)Console.WriteLine("FAIL "+label);
    }
    static void Run(StreamWriter csv,int spot,int act,string mode,int size)
    {
        var actor=new Kitten();
        var guide=DesktopGuide.ForDesktop();
        int id=act==20?23:MainId;
        var p=Partner.New(Partner.Cat,id);p.Size=size;p.Spot=spot;
        string name=spot+" act "+act+" "+mode+" "+size;
        double first=-1,last=-1,finish=-1,seen=0,duration=CardGestures.Duration(act);
        double time=0,dt=.016,next=-1,interrupt=-1,sleep=-1,woke=-1,minGap=999;
        int starts=0,complete=0,brief=0,hit=0,hidden=0;
        bool playing=false,cut=false;
        string previous="";
        double length=mode=="steady"?42:mode=="cycles"||mode=="work"?105:
            mode=="burst"?31:mode=="after"?25:18;
        while(time<length){
            var f=new FrameInput{time=1+time,dt=dt,animal=p.Id,x=645,y=482,width=1600,height=900,
                unit=spot==Partner.Classic?p.ClassicScale:p.CatScale,demo="",reset=time==0};
            if(mode=="cycles"||mode=="work"){
                double every=mode=="cycles"?9.3:13.8;
                double turn=time/every;
                double phase=Ease.Ramp(turn-Math.Floor(turn),.89,1);
                f.x+=467*((int)turn%2==0?phase:1-phase);
                f.y-=147*((int)turn%2==0?phase:1-phase);
            }
            if(mode=="burst"){
                int k=Math.Min(5,(int)(time/2.32));
                f.x+=421*(k%2);f.y-=173*(k%2);
            }
            if(mode=="nudge"&&time>3)f.x+=1;
            if(mode=="creep"&&time>2.6)f.x+=Math.Min(44,(int)((time-2.6)*20));
            if(mode=="typing"&&time<5){f.textPointer=true;f.precision=true;}
            if(mode=="after"&&time<15){f.noPointer=true;}
            if(mode=="hold")f.leftHeld=true;
            if(mode=="menu")f.menu=true;
            if(mode=="reduced")f.reduced=true;
            if(mode=="wheel"||mode=="click"||mode=="move"||mode=="change"||mode=="same"||mode=="equip"){
                if(!cut&&actor.CardSeconds>.16){
                    cut=true;interrupt=time;
                    if(mode=="wheel")f.scroll=1;
                    if(mode=="click")f.press=1;
                    if(mode=="change"){p.Id=act==20?80:12;f.reset=true;}
                    if(mode=="same")f.reset=true;
                    if(mode=="equip")act=act==1?3:1;
                }
                if(cut&&mode=="move")f.x+=547;
            }
            actor.CardEquipped=act;
            guide.Cat(actor,p,Work,1,f);
            bool active=actor.CardSeconds>=0;
            if(verbose){
                string state=actor.state+(active?" SHOW":"");
                if(state!=previous||active!=playing){
                    Console.WriteLine("{0,6:f2} {1,-13} pos={2,4:f0},{3,3:f0} {4}",time,state,actor.x,actor.y,actor.RhythmInfo());
                    previous=state;
                }
            }
            if(actor.state=="sleep"){
                if(sleep<0)sleep=time;
            }else if(sleep>=0&&woke<0)woke=time;
            if(actor.hit!=0)hit++;
            if(active){
                if(guide.Alpha<175||f.BusyForIdle)hidden++;
                if(!playing||f.reset){
                    if(first<0)first=time;
                    else{
                        if(next<0)next=time;
                        minGap=Math.Min(minGap,time-last);
                    }
                    last=time;starts++;
                }
                duration=CardGestures.Duration(act);seen=actor.CardSeconds;
            }
            if(playing&&(!active||f.reset)){
                if(finish<0)finish=time;
                if(seen>=duration-.068)complete++;
                else if(seen<duration*.3)brief++;
            }
            playing=active;
            double timer=actor.state=="sleep"?.048:
                actor.state=="idle"||actor.state=="sit"?(spot==Partner.Classic?.018:.022):.010;
            dt=guide.Alpha==0?.036:timer;time+=dt;
        }
        if(mode=="steady"){
            Check(starts==1&&complete==1&&first>=1&&first<5,"first round "+name+" "+first+" complete="+complete);
            Check(sleep>0&&woke<0,"sleep preserved "+name);
        }
        if(mode=="cycles"||mode=="work"){
            if(spot<0)Check(complete>=2,"repeat "+name+" "+complete);
            if(starts>1)Check(minGap>=19,"repeat too often "+name);
        }
        if(mode=="change"||mode=="same")Check(starts==2&&complete==1,"fresh switch "+name);
        if(mode=="wheel"||mode=="click"||mode=="move"&&spot<0)Check(finish==interrupt,"late interruption "+name);
        if(mode=="click"&&spot<0)Check(hit>0,"click lost "+name);
        if(mode=="nudge"&&spot!=Partner.Playful)Check(starts==1&&complete==1,"jitter "+name);
        if(mode=="creep"&&spot<0)Check(finish<3.3,"slow movement ignored "+name);
        if(mode=="click"||mode=="move"||mode=="wheel"||mode=="equip"||mode=="typing"||mode=="burst")
            Check(complete==1&&starts<=2,"lost or repeated performance "+name+" "+starts+" / "+complete);
        if(mode=="menu"||mode=="hold"||mode=="reduced")Check(starts==0,"unexpected "+name);
        Check(hidden==0,"invisible "+name);
        csv.WriteLine("{0},{1},{2},{3},{4:F3},{5:F3},{6:F3},{7},{8},{9},{10:F3},{11:F3},{12:F3},{13},{14}",
            spot,act,mode,size,first,finish,next,starts,complete,brief,sleep,woke,minGap,hit,hidden);
    }
    static void WakeRun(StreamWriter csv,int id,int spot,int size,bool asleep, bool equipped)
    {
        var actor=new Kitten{CardEquipped=equipped?19:0};
        var guide=DesktopGuide.ForDesktop();
        var role=Partner.New(Partner.Cat,id);role.Spot=spot;role.Size=size;
        double start=asleep?15.8:2.28,dt=.016,t=0,lastX=0;
        int rises=0,strides=0;
        string before="",last="";
        double latency=-1,range=0;
        while(t<start+4.1){
            if(t<start){before=actor.state;lastX=actor.x;}
            double move=Ease.Ramp(t-start,0,.27);
            var f=new FrameInput{time=1+t,dt=dt,animal=id,x=565+move*507,y=492-171*move,width=1600,height=900,
                unit=spot==Partner.Classic?role.ClassicScale:role.CatScale,demo="",reset=t==0};
            guide.Cat(actor,role,Work,1,f);
            if(t>=start){
                if(actor.state=="rise"&&last!="rise")rises++;
                if(actor.state=="walk"||actor.state=="run")strides++;
                range=Math.Max(range,actor.x-lastX);
                if(latency<0&&range>35)latency=t-start;
            }
            last=actor.state;
            dt=actor.state=="sleep"?.048:actor.state=="idle"||actor.state=="sit"?
                (spot==Partner.Classic?.018:.022):.010;
            t+=dt;
        }
        var a=AnimalBook.Get(id);
        string kind=a==null?"cat":a.Guest==GroveKind.None?a.Kind:a.Guest.ToString();
        csv.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7:F3},{8:F1},{9},{10}",id,kind,spot,size,asleep,equipped,before,latency,range,rises,strides);
        string key=kind+" "+id+" "+spot+"/"+size+" "+before+" equipped="+equipped;
        if(asleep&&equipped)Check(before=="sleep","did not sleep "+key);
        Check(latency>=0&&latency<2.2&&range>199&&rises<=2,"failed pursuit "+key+" range="+range+" rises="+rises);
    }
    static void WakeSet(StreamWriter csv)
    {
        PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
        int n=0,low=0;
        csv.WriteLine("id,kind,spot,size,asleep,equipped,before,latency,range,rises,strides");
        for(int id=0;id<Cat.CoatCount;id++){
            var a=AnimalBook.Get(id);
            bool special=a!=null&&(Grove.Swimmer(a.Guest)||a.Guest==GroveKind.Beaver||
                a.Guest==GroveKind.Otter||a.Guest==GroveKind.Hermit||a.Guest==GroveKind.Platypus||a.Kind=="penguin");
            if(special)low++;
            foreach(int spot in new[]{Partner.Smart,Partner.Playful,Partner.Classic})
                for(int size=0;size<=2;size++)foreach(bool asleep in new[]{false,true}){
                    WakeRun(csv,id,spot,size,asleep,true);n++;
                    if(special){WakeRun(csv,id,spot,size,asleep,false);n++;}
                }
            csv.Flush();
        }
        Check(low>=11,"missing packs "+low);
        Console.WriteLine("{0} pursuit runs on {1} original actors, {2} low rigs also run without an equipped card",n,Cat.CoatCount,low);
    }
    static int Main(string[] args)
    {
        using(var csv=new StreamWriter(args[0])){
            if(Array.IndexOf(args,"--wake")>0){WakeSet(csv);return failures==0?0:1;}
            if(args.Length>1){
                verbose=true;
                Run(csv,Int32.Parse(args[1]),Int32.Parse(args[2]),args[3],Int32.Parse(args[4]));
                return 0;
            }
            csv.WriteLine("spot,act,mode,size,first,finish,next,starts,complete,brief,sleep,woke,minGap,hit,hidden");
            foreach(int spot in new[]{Partner.Classic,Partner.Smart,Partner.Playful,0}){
                for(int act=1;act<=CardGestures.Count;act++)
                    foreach(string mode in new[]{"steady","cycles","work","burst","click","move"})
                        Run(csv,spot,act,mode,act%3);
                foreach(int act in new[]{1,10,20,24})
                    foreach(string mode in new[]{"nudge","creep","change","same","equip","wheel","typing","after","hold","menu","reduced"})
                        Run(csv,spot,act,mode,1);
                csv.Flush();
            }
        }
        Console.WriteLine("{0} trigger assertions failed",failures);
        return failures==0?0:1;
    }
}

internal sealed partial class Kitten
{
    internal string RhythmInfo(){
        return string.Format("age={0:f2} rest={1:f2} tried={2} ready={3:f2} turn={4} speed={5:f0}",age,rest,idleQuirkTried,cardCooldown,path.pivoting,path.screenSpeed);
    }
}
#endif
