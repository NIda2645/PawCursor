#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Pocket;

// Standalone offscreen replay. Compile with CardPerformanceChecks.cs for its
// isolated DesktopCat constructor, using /main:CardScreenContinuity.
// Only the Windows monitor, cursor and fullscreen observations are synthetic.
internal static class CardScreenContinuity
{
    [STAThread] static int Main(string[] args){
        try{
            string[] modes={"main","usual","extra","local","local-mid","bend","bend-mid","handoff","offset"};
            if(args.Length!=1||Array.IndexOf(modes,args[0])<0)
                throw new ArgumentException("Expected a replay mode: "+string.Join(", ",modes));
            using(var process=Process.GetCurrentProcess()){
                long mask=process.ProcessorAffinity.ToInt64();
                process.PriorityClass=ProcessPriorityClass.BelowNormal;
                process.ProcessorAffinity=new IntPtr(mask&-mask);
            }
            string root=AppDomain.CurrentDomain.BaseDirectory;
            if(Path.GetFileName(root.TrimEnd('\\'))!="screens-final")throw new ArgumentException("Dedicated output folder required");
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string folder=Path.Combine(root,"profile-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var seed=new Roster();seed.Slots[0].Spot=Partner.Classic;
            File.WriteAllText(Path.Combine(folder,"partners.txt"),seed.Serialize());
            File.WriteAllText(Path.Combine(folder,"settings.txt"),"0,1,0,1,0,1,0,1,1,0,0,0,0,0,2,0,0,1,2,1");
            using(var c=new DesktopCat(new DirectoryInfo(folder))){
                try{c.ScreenReplay(root,new CardBook(folder,new Random(285)),args[0]);}
                finally{c.OffscreenClose();}
            }
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
internal sealed partial class Cat
{
    internal double ScreenTapError(double x,double y,int hit){
        if(hit==0)return -1;
        V pad=hit==3?V.Mix(pawCenters[0],pawCenters[1],.5):pawCenters[hit==2?1:0];
        return Math.Sqrt((x-pad.x)*(x-pad.x)+(y-pad.y)*(y-pad.y));
    }
}
internal sealed partial class Kitten
{
    internal double AuditCoreX {get{return path.center.x;}}
    internal double AuditCoreY {get{return path.center.z*Axes.Below;}}
}
partial class DesktopCat
{
    sealed class DisplayCase
    {
        internal Rectangle work,bounds;
        internal float factor;
        internal DisplayCase(int x,int y,int w,int h,float f){
            work=bounds=new Rectangle(x,y,w,h);factor=f;
        }
    }
    static double Norm(double x,double y){return Math.Sqrt(x*x+y*y);}
    static Point At(double x,double y){return new Point((int)Math.Round(x),(int)Math.Round(y));}
    static DisplayCase[] Panels(string scene){
        var main=new DisplayCase(0,0,1920,1080,1.5f);
        var left=new DisplayCase(-1600,0,1600,1080,1.5f);
        var upper=new DisplayCase(0,-900,1920,900,1.5f);
        if(scene.StartsWith("bend-")){
            int n=scene[5]-'0';
            if((n&1)!=0)left=new DisplayCase(1920,0,1600,1080,1.5f);
            if((n&2)!=0)upper=new DisplayCase(0,1080,1920,900,1.5f);
            return new[]{main,left,upper};
        }
        if(scene.StartsWith("local-"))return new[]{main};
        if(scene=="scale"||scene=="work"){
            main.factor=1.25f;return new[]{main};
        }
        if(scene.StartsWith("mixed")||scene=="resume-mixed")left.factor=1;
        if(scene=="taskbar")left.work.Width-=48;
        if(scene=="stagger"||scene=="stagger-tap")left=new DisplayCase(-1600,245,1600,870,1.5f);
        if(scene=="stagger-reverse")left=new DisplayCase(1920,-35,1600,870,1.5f);
        if(scene.StartsWith("narrow-up"))return new[]{main,new DisplayCase(1862,-1050,1440,1050,1.5f)};
        if(scene.StartsWith("narrow"))left=new DisplayCase(-1600,1022,1600,1040,1.5f);
        if(scene=="upper")return new[]{main,new DisplayCase(432,-1050,1440,1050,1.5f)};
        if(scene=="resume-up")return new[]{main,upper};
        if(scene=="hole"||scene=="hole-tap"||scene=="resume-hole"||scene=="cut-corner")
            return new[]{main,left,upper};
        if(scene=="ring"){
            var northWest=new DisplayCase(-1600,-900,1600,900,1.5f);
            return new[]{main,left,upper,northWest};
        }
        return new[]{main,left};
    }
    static Point PathPoint(string scene,int f,DisplayCase[] displays,out int press,out int hidden){
        hidden=press=0;
        double a=Ease.Ramp(f,21,77),b=Ease.Ramp(f,96,154);
        double x=305-638*(a-b);
        if(scene.StartsWith("bend-")){
            int n=scene[5]-'0',t=f<95?f:190-f;
            int xx=(int)Math.Round(-430+457*Ease.Ramp(t,8,46)),yy=(int)Math.Round(20-431*Ease.Ramp(t,46,85));
            if(scene.EndsWith("tip")){xx=t<46?-1-(46-t)*9:3;yy=t<46?1:-1-(t-46)*8;}
            if(scene.EndsWith("park")){xx=(int)Math.Round(-432+403*Ease.Ramp(t,8,46));yy=7;}
            if(scene.EndsWith("linger")||scene.EndsWith("peck")){
                xx=(int)Math.Round(-432+403*Ease.Ramp(f,8,46))-(f>=161?1:0);yy=7;
                if(scene.EndsWith("peck")&&(f==75||f==139))press=1;
            }
            if(scene.EndsWith("tap")&&(f==40||f==145))press=1;
            return new Point((n&1)==0?xx:1919-xx,(n&2)==0?yy:1079-yy);
        }
        if(scene.StartsWith("local-")){
            if(scene.StartsWith("local-up")){
                if(scene=="local-up"&&(f==44||f==120))press=1;
                return At(948+12*Math.Sin(f*.09),x+545);
            }
            if(scene.StartsWith("local-loop")){
                if(scene=="local-loop"&&(f==41||f==106))press=1;
                double t=(f-11)*.042;
                return At(950+219*Math.Cos(t),533+182*Math.Sin(t));
            }
            double travel=Ease.Ramp(f,28,66)-Ease.Ramp(f,66,107);
            if(scene=="local-reverse"&&(f==61||f==102))press=1;
            return At(752+402*travel,764-481*travel);
        }
        if(scene=="scale"||scene=="work"||scene=="reconfigure"){
            displays[0].factor=f<69?1.25f:f<148?2:1;
            if(scene=="work")displays[0].work.Height=f<69?1080:f<148?998:1050;
            if(scene=="reconfigure"){
                displays[0].factor=1.5f;
                displays[1].factor=f<69?1.5f:f<148?1:1.5f;
                return At(2,569);
            }
            if(f==64||f==165)press=1;
            return scene=="work"?At(1864,1022):At(1090,531);
        }
        if(scene=="upper"){
            if(f==44||f==120)press=1;
            return At(448+12*Math.Sin(f*.09),x);
        }
        if(scene=="stagger")return At(x,247+3*(1+Math.Sin(f*.23)));
        if(scene=="stagger-reverse")return At(1919-x,832-3*(1+Math.Sin(f*.23)));
        if(scene=="stagger-tap"){
            if(f==51||f==124)press=1;
            return At(x,248);
        }
        if(scene.StartsWith("narrow")&&(scene.EndsWith("hold")||scene.EndsWith("jitter")||scene.EndsWith("peck"))){
            bool up=scene.StartsWith("narrow-up");
            int goal=scene.EndsWith("jitter")?0:scene.EndsWith("peck")?-21:up?-109:-142;
            if(scene.EndsWith("peck")&&(f==95||f==153))press=1;
            double end=305+(goal-305)*Ease.Ramp(f,9,55);
            if(f>=122&&f<160)end+=f/3%2==0?1:-1;
            return up?At(1892,end):At(end,1050);
        }
        if(scene=="narrow")return At(x,1050);
        if(scene=="narrow-up")return At(1892,x);
        if(scene=="mixed-jitter")return At(f<36?180-5*f:f<120?((f/3)%2==0?-1:1):1+Math.Min(200,(f-120)*4),541);
        if(scene=="mixed-stop"||scene=="mixed-click"){
            if(scene=="mixed-click"&&(f==36||f==91))press=1;
            return At(f<35?140-4*f:f<90?-2:2+Math.Min(220,Math.Max(0,f-134)*5),541);
        }
        if(scene=="tap-turn"){
            if(f==38||f==100||f==149)press=1;
            double u=f<40?410-10*f:f<72?10+10*(f-40):f<102?330-12*(f-72):
                f<126?-30-8*(f-102):f<151?-222+9*(f-126):3+13*Math.Min(20,f-151);
            return At(u,539+Math.Round(26*Math.Sin(f*.081)));
        }
        if(scene=="seam-tap"){
            if(f==49||f==117||f==168)press=1;
            return At(302-304*Ease.Ramp(f,10,47)+305*Ease.Ramp(f,81,116),504);
        }
        if(scene=="hole"||scene=="hole-tap"){
            int t=f<95?f:190-f;
            if(scene=="hole-tap"&&(f==40||f==145))press=1;
            return At(-430+457*Ease.Ramp(t,8,46),20-431*Ease.Ramp(t,46,85));
        }
        if(scene=="cut-corner"){
            int t=f<95?f:190-f;
            return t<46?At(-1-(46-t)*9,1):At(3,-1-(t-46)*8);
        }
        if(scene=="ring"){
            if(f==41||f==106)press=1;
            double t=(f-11)*.042;
            return At(219*Math.Cos(t),182*Math.Sin(t));
        }
        if(scene.StartsWith("resume-")||scene.StartsWith("hide-")){
            if(scene=="resume-click"&&f==39)press=1;
            if(f>=41&&f<80)hidden=scene=="hide-text"?1:scene=="hide-pointer"?2:scene=="hide-menu"?3:scene=="hide-reserved"?4:5;
            if(f==100||f==154)press=1;
            if(f<41)return scene=="resume-hole"?At(-1150+4*f,571):At(1440+5*f,656);
            if(scene=="resume-same")return At(224+14*Ease.Ramp(f,97,108),331);
            if(scene=="resume-up"||scene=="resume-hole")return At(530,-656);
            return At(-1250+150*Ease.Ramp(f,115,151),442);
        }
        return At(x,541);
    }
    static bool InPanels(int x,int y,DisplayCase[] displays,bool physical){
        for(int j=0;j<displays.Length;j++)if((physical?displays[j].bounds:displays[j].work).Contains(x,y))return true;
        return false;
    }
    unsafe int CountOutside(Point origin,DisplayCase[] displays,out int lost){
        lost=0;
        var rect=new Rectangle(origin.X,origin.Y,side,side);
        foreach(var d in displays)if(d.work.Contains(rect))return 0;
        int* p=(int*)dibPixels;int outside=0;
        for(int j=0;j<side;j++){
            int y=j+origin.Y;
            bool contained=false;
            for(int z=0;z<displays.Length;z++){
                Rectangle r=displays[z].work;
                if(y>=r.Top&&y<r.Bottom&&origin.X>=r.Left&&rect.Right<=r.Right){contained=true;break;}
            }
            if(contained)continue;
            for(int i=0;i<side;i++){
                if(((uint)p[j*side+i]>>24)<240)continue;
                int x=i+origin.X;
                if(!InPanels(x,y,displays,false)){
                    outside++;
                    if(!InPanels(x,y,displays,true))lost++;
                }
            }
        }
        return outside;
    }
    void ChooseScreenActor(CardBook book,int actor,int size){
        var c=actor<=1?book.Entries.Find(e=>e.Kind==RewardKind.Pet&&e.Id==0&&e.Style==0):
            actor==2?book.Extra(RewardKind.Myth,14):
            actor==3?book.Extra(RewardKind.Tide,28):
            actor==4?book.Extra(RewardKind.Home,35):
            actor==5?book.Extra(RewardKind.Myth,26):
            book.Extra(RewardKind.Tide,2);
        var k=c.Make(922,410+actor,c.Series);PetLook look;
        if(!k.Resolve(out look))throw new InvalidDataException();
        if(actor>0){look.CardHead=34;look.CardNeck=30;}
        else look=PetLook.Original(k.Id);
        CardCloset.Live=new CardCloset(null);
        roster.Select(new Partner{Kind=Partner.Cat,Id=k.Id,Size=size,Spot=Partner.Classic});
        if(actor>0)CardCloset.Live.Wear(k.Clothed(look));
    }
    // Mirror RefreshWorkArea's display notification and 80-frame fallback,
    // passing real times and click state through the production handoff.
    // A zero native monitor is intentional: CardMonitorSpace must consume
    // the synthetic map below and never call Screen.AllScreens on the host.
    bool ScreenObserve(DisplayCase[] displays,Point pointer,ref int current,double now,bool interrupt){
        int found=-1;
        for(int j=0;j<displays.Length;j++)if(displays[j].bounds.Contains(pointer)){found=j;break;}
        if(found<0)throw new InvalidDataException("Synthetic pointer entered a physical hole "+pointer);
        bool refresh=displayChanged;
        displayChanged=false;
        if(!ready||current==found||refresh)handoff.Reset();
        bool reset=false;
        if(refresh||!ready||current!=found||count%80==0){
            var d=displays[found];
            if((!ready||current!=found||pocketArea!=d.work||dpi!=d.factor)&&
               !handoff.Hold(pocketArea,d.work,pointer,dpi,d.factor,now,refresh||!ready||interrupt)){
                ready=true;current=found;pocketArea=d.work;dpi=d.factor;reset=true;
            }
        }
        area=pocketArea;
        if(reset)CreateSurface();
        if(reset||panelWork!=area||count%80==0){
            var list=new System.Collections.Generic.List<Rectangle>();
            foreach(var d in displays)if(d.factor==dpi&&d.work!=area)list.Add(d.work);
            var map=new CardMonitorMap(area,list.ToArray());
            cardPanels=map.World==area?null:map;
        }
        return reset;
    }
    internal unsafe void ScreenReplay(string root,CardBook book,string mode){
        if(!shuttingDown||Visible||monitor!=IntPtr.Zero)throw new InvalidOperationException("Host isolation");
        var all=new[]{"scale","work","reconfigure","stagger","stagger-reverse","stagger-tap","upper","narrow","narrow-up","mixed","mixed-jitter","mixed-stop","mixed-click","taskbar",
            "narrow-hold","narrow-up-hold","narrow-jitter","narrow-peck","hole","hole-tap","cut-corner","ring","tap-turn","seam-tap","resume-same","resume-left","resume-click","resume-up","resume-hole","resume-mixed",
            "hide-text","hide-pointer","hide-menu","hide-reserved"};
        int[] actors=mode=="extra"?new[]{4,5,6}:new[]{0,1,2,3};
        if(mode=="handoff")all=new[]{"scale","work","reconfigure","mixed","mixed-jitter","mixed-stop","mixed-click","resume-mixed"};
        if(mode=="offset")all=new[]{"stagger","stagger-reverse","stagger-tap","upper","narrow","narrow-up","narrow-hold","narrow-up-hold","narrow-jitter","narrow-peck","taskbar"};
        if(mode=="local"||mode=="local-mid"){
            all=new[]{"local-up","local-up-clean","local-loop","local-loop-clean","local-reverse","local-reverse-clean"};
            actors=new[]{0,1};
        }
        if(mode=="bend"||mode=="bend-mid"){
            var tracks=new System.Collections.Generic.List<string>();
            string[] kinds={"turn","tip","tap","park","linger","peck"};
            for(int n=0;n<4;n++)foreach(string k in kinds)tracks.Add("bend-"+n+"-"+k);
            all=tracks.ToArray();
        }
        int size=mode=="usual"||mode=="local-mid"||mode=="bend-mid"?1:2;
        int failed=0,frames=0;
        guide.Policy=ClassicFollow.HideOnText|ClassicFollow.NoMark;
        guide.KeepClear=true;reducedMotion=false;yarn=true;
        using(var csv=new StreamWriter(Path.Combine(root,mode+".csv"),false,new UTF8Encoding(true))){
            csv.WriteLine("actor,scene,i,screen,dpi,unit,worldX,worldY,reset,hidden,alpha,cx,cy,fx,fy,gap,step,cursorStep,excess,shiftX,shiftY,hit,tapErr,padErr,footErr,tip,outside,lost,contact,swing,state,coreX,coreY,press");
            foreach(int actor in actors){
                ChooseScreenActor(book,actor,size);
                foreach(string scene in all){
                    DisplayCase[] screens=Panels(scene);
                    double maxExcess=0,maxFootError=0,maxTapError=0;int impacts=0,lostFrames=0,stale=0;
                    int missedReveal=0,hiddenLeak=0,badScale=0,badHandoff=0,workLeak=0,narrowSteps=0;double resume=0;
                    ready=fullscreen=false;count=0;lastCardWorld=panelWork=Rectangle.Empty;
                    displayChanged=false;handoff.Reset();
                    cardPanels=null;previousModel=0;lastCubPointer=Point.Empty;
                    int current=-1,priorAlpha=0;double prevX=0,prevY=0,now=10;
                    Point prior=Point.Empty,click=Point.Empty;
                    for(int i=0;i<=190;i++){
                        int press,hidden;
                        Point pointer=PathPoint(scene,i,screens,out press,out hidden);
                        // WM_SETTINGCHANGE / WM_DPICHANGED. The scale-only
                        // scene deliberately drops these to test polling.
                        if(scene=="work"&&(i==69||i==148))displayChanged=true;
                        double dt=1.0/60;
                        if(hidden==5){
                            // Withdraw() resets ready and ignores press for 125ms.
                            // Calling it directly would poll the system keyboard.
                            if(!fullscreen)ForgetCardMonitors();
                            fullscreen=true;ready=false;now+=.12;priorAlpha=0;continue;
                        }
                        if(hidden==2)pointer=prior;
                        if(fullscreen){
                            fullscreen=false;ready=false;dt=.001;
                            ForgetCardMonitors();
                        }
                        if(press>0)click=pointer;
                        now+=dt;
                        bool reset=ScreenObserve(screens,pointer,ref current,now,press!=0||hidden==2||hidden==3);
                        if(scene=="mixed-jitter"&&current!=0)badHandoff++;
                        if(scene=="mixed-stop"&&(i<40&&current!=0||i>=43&&i<95&&current!=1||i>=98&&current!=0))badHandoff++;
                        if(scene=="mixed-click"&&current!=(i>=36&&i<91?1:0))badHandoff++;
                        var input=new Input{pointer=pointer,time=now,dt=dt,raw=press,press=press,leftHeld=press==1,
                            reset=reset,textPointer=hidden==1,noPointer=hidden==2,menu=hidden==3,obscured=hidden==4,demo=""};
                        var pose=Render(input);bmpGraphics.Flush(FlushIntention.Sync);
                        count++;
                        if(IsHandleCreated||Visible||trailLayer!=null||monitor!=IntPtr.Zero)throw new InvalidOperationException("Not isolated");
                        double x=area.X+kitten.x,y=area.Y+kitten.y,u=scale*dpi;
                        int alpha=guide.Alpha;
                        double gap=Norm(x-pointer.X,y-pointer.Y)/u;
                        double step=priorAlpha==0?0:Norm(x-prevX,y-prevY)/u;
                        double cursorStep=priorAlpha==0?0:Norm(pointer.X-prior.X,pointer.Y-prior.Y)/u;
                        double excess=step-cursorStep;
                        maxExcess=Math.Max(maxExcess,excess);if(pose.hit!=0)impacts++;
                        int col=pointer.X-pose.origin.X,row=pointer.Y-pose.origin.Y;
                        int tip=col>=0&&row>=0&&col<side&&row<side?(int)((uint)((int*)dibPixels)[row*side+col]>>24):0;
                        int lost=0,off=alpha>0?CountOutside(pose.origin,screens,out lost):0;
                        double err=model.ScreenTapError((click.X-x)/u,(click.Y-y)/u,pose.hit);
                        double pad=model.ScreenTapError((pointer.X-x)/u,(pointer.Y-y)/u,pose.hit);
                        double foot=Norm(guide.Footprint.Left+guide.Footprint.Width*.5-x,guide.Footprint.Bottom-15*u-y);
                        frames++;
                        maxFootError=Math.Max(maxFootError,foot);
                        if(lost>0)lostFrames++;
                        if(scene=="seam-tap"&&pose.hit!=0)maxTapError=Math.Max(maxTapError,err);
                        if(scene.StartsWith("resume-")&&i>=80&&i<100&&pose.hit!=0)stale++;
                        if(scene.StartsWith("hide-")&&i>=52&&i<80&&alpha!=0)hiddenLeak++;
                        if((scene.StartsWith("hide-")||scene.StartsWith("resume-"))&&i>=90&&i<100&&(gap>150||alpha!=255))missedReveal++;
                        if((scene=="scale"||scene=="work")&&(i==80&&dpi!=2||i==160&&dpi!=1))badScale++;
                        if(scene=="work"&&(i==69&&dpi!=2||i==148&&dpi!=1))badScale++;
                        if(scene=="work"&&actor>0&&off!=0)workLeak++;
                        if(scene.StartsWith("narrow")&&step>60){
                            narrowSteps++;
                            if(scene.EndsWith("jitter")||(scene.EndsWith("hold")||scene.EndsWith("peck"))&&i>=72)badHandoff++;
                        }
                        if(scene.EndsWith("park")&&i==145||scene.EndsWith("linger")&&i==161)resume=step;
                        csv.WriteLine(string.Join(",",new object[]{actor,scene,i,current,dpi,u,area.Left,area.Top,reset?1:0,hidden,
                            alpha,pointer.X,pointer.Y,x.ToString("F3"),y.ToString("F3"),gap.ToString("F3"),step.ToString("F3"),
                            cursorStep.ToString("F3"),excess.ToString("F3"),cubX.ToString("F2"),cubY.ToString("F2"),pose.hit,
                            err.ToString("F3"),pad.ToString("F3"),foot.ToString("F5"),tip,off,lost,kitten.ContactWeight.ToString("F2"),
                            kitten.SteppingToTap?1:0,pose.state,(area.X+u*kitten.AuditCoreX).ToString("F2"),
                            (area.Y+u*kitten.AuditCoreY).ToString("F2"),press}));
                        prevX=x;prevY=y;priorAlpha=alpha;prior=pointer;
                    }
                    csv.Flush();
                    bool local=mode=="local"&&(scene=="local-up"||scene=="local-loop");
                    bool bend=scene.StartsWith("bend-");
                    bool joined=scene=="ring"||scene=="seam-tap"||scene=="tap-turn";
                    bool offset=scene.StartsWith("stagger")||scene=="upper";
                    if(local&&(maxExcess>=16||impacts!=2)||
                       bend&&(maxExcess>=40||resume>=10)||
                       joined&&maxExcess>=20||offset&&maxExcess>=40||lostFrames>0||maxFootError>.003||
                       narrowSteps>(scene.EndsWith("hold")?1:2)||
                       (scene=="stagger-tap"||scene=="upper"||scene=="narrow-peck")&&impacts!=2||
                       stale>0||missedReveal>0||hiddenLeak>0||badScale>0||badHandoff>0||workLeak>0||
                       actor<=1&&scene=="seam-tap"&&(impacts!=3||maxTapError>=6)){
                        failed++;
                        Console.WriteLine("FAIL {0} actor={1} extra={2:F2} contacts={3} lost={4} offset={5:F5} stale={6} visible={7}/{8} scale={9} resume={10:F2} tap={11:F2} handoff={12} work={13}",
                            scene,actor,maxExcess,impacts,lostFrames,maxFootError,stale,missedReveal,hiddenLeak,badScale,resume,maxTapError,badHandoff,workLeak);
                    }
                }
                Console.WriteLine("Done actor "+actor);
            }
            Console.WriteLine("{0} {1} frames, {2} failures",mode,frames,failed);
            if(failed!=0)throw new InvalidDataException("Replay assertions failed");
        }
    }
}
#endif
