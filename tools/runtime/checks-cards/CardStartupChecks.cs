using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

// All shortcut operations use a private temporary folder. The dummy targets
// contain no executable code, and navigation goes to a recorder, never the OS.
internal static class CardStartupChecks
{
    internal static void Expect(bool value,string why)
    {
        if(!value)throw new InvalidOperationException(why);
    }
    internal static string Stub(string folder,string name)
    {
        Directory.CreateDirectory(folder);
        string file=Path.Combine(folder,name+".exe");
        File.WriteAllText(file,"Empty test target");return file;
    }
    static WindowsStartup Edition(string folder,string app,bool lab)
    {
        return new WindowsStartup(folder,app,lab?"PawCursor-CardLab":"PawCursorFusion",
            lab?"PawCursor Card Lab":"PawCursor",delegate{return false;},delegate{throw new InvalidOperationException();});
    }
    static void Lifecycle(string root)
    {
        string folder=Path.Combine(root,"测试 Startup");
        string first=Stub(Path.Combine(root,"伙伴 A + 100%"),"桌宠 启动器");
        string second=Stub(Path.Combine(root,"更新 (B)"),"PawCursor");
        var release=Edition(folder,first,false);
        var preview=Edition(folder,second,true);
        var off=release.Read();
        Expect(off.State==WindowsStartup.LinkState.Off&&!Directory.Exists(folder),"read must be side-effect free");
        Expect(release.Change(off,true)==WindowsStartup.Result.Done,"add release");
        var added=release.Read();
        Expect(added.State==WindowsStartup.LinkState.Current&&added.Target==first,"Unicode and spaces");
        string link=Path.Combine(folder,release.Name);
        string original=Convert.ToBase64String(File.ReadAllBytes(link));
        File.AppendAllText(first,"v2");
        Expect(release.Change(added,true)==WindowsStartup.Result.Done&&
            original==Convert.ToBase64String(File.ReadAllBytes(link)),"update in place must not rewrite");
        Expect(preview.Read().State==WindowsStartup.LinkState.Off,"independent editions");
        Expect(preview.Change(preview.Read(),true)==WindowsStartup.Result.Done &&
            Directory.GetFiles(folder).Length==2,"two independent shortcuts");
        string previewLink=Path.Combine(folder,preview.Name);
        byte[] previewBytes=File.ReadAllBytes(previewLink);
        var other=Edition(folder,second,false);
        var moved=other.Read();
        Expect(moved.State==WindowsStartup.LinkState.Different&&moved.Target==first,"detect other copy");
        Expect(other.Change(off,true)==WindowsStartup.Result.Changed,"stale action");
        Expect(original==Convert.ToBase64String(File.ReadAllBytes(link)),"no automatic takeover");
        File.Delete(first);
        Expect(other.Read().State==WindowsStartup.LinkState.Different,"missing old executable");
        var pausedOld=new WindowsStartup(folder,second,"PawCursorFusion","PawCursor",delegate{return true;},delegate{});
        var locked=pausedOld.Read();
        Expect(locked.Paused&&locked.State==WindowsStartup.LinkState.Different&&
            pausedOld.Change(locked,true)==WindowsStartup.Result.Failed&&
            Convert.ToBase64String(File.ReadAllBytes(link))==original,"do not replace a paused old path");
        var missing=Edition(folder,first+"-absent.exe",false);
        Expect(missing.Change(missing.Read(),true)==WindowsStartup.Result.Failed &&
            original==Convert.ToBase64String(File.ReadAllBytes(link)),"failed repair preserves existing shortcut");
        Expect(other.Change(moved,true)==WindowsStartup.Result.Done&&other.Read().Target==second,"explicit relocation");
        Expect(release.Change(added,false)==WindowsStartup.Result.Changed,"avoid stale removal");
        Expect(other.Change(other.Read(),false)==WindowsStartup.Result.Done&&!File.Exists(link),"remove release");
        Expect(preview.Read().State==WindowsStartup.LinkState.Current &&
            Convert.ToBase64String(previewBytes)==Convert.ToBase64String(File.ReadAllBytes(previewLink)),"preview untouched");
        File.Copy(previewLink,link);
        var wrong=release.Read();
        Expect(wrong.State==WindowsStartup.LinkState.Conflict,"wrong channel");
        Expect(release.Change(wrong,false)==WindowsStartup.Result.Failed&&File.Exists(link),"protect other channel");
        File.WriteAllText(link,"User-owned file");
        var conflict=other.Read();
        Expect(!conflict.Owned&&other.Change(conflict,true)==WindowsStartup.Result.Failed &&
            File.ReadAllText(link)=="User-owned file","protect same-name foreign file");
        File.Delete(link);
        Directory.CreateDirectory(link);
        Expect(other.Read().State==WindowsStartup.LinkState.Conflict,"protect same-name folder");
        Directory.Delete(link);
        File.Delete(previewLink);
        Expect(preview.Read().State==WindowsStartup.LinkState.Off&&Directory.GetFileSystemEntries(folder).Length==0,
            "manual removal or orphaned temporary file");
        var invalid=Edition("",second,false);
        Expect(invalid.Read().State==WindowsStartup.LinkState.Unavailable&&
            invalid.Change(invalid.Read(),true)==WindowsStartup.Result.Failed,"no relative fallback");
        Expect(!invalid.Open(false)&&!other.Open(true)&&!other.Open(false),"missing folder or blocked navigation");
        Expect(WindowsStartup.DisabledValue(new byte[]{3,0,0,0,2,3,4,5,6,7,8,9}) &&
            WindowsStartup.DisabledValue(new byte[]{7,0,0,0,0,0,0,0,0,0,0,0}) &&
            !WindowsStartup.DisabledValue(null)&&!WindowsStartup.DisabledValue(new byte[]{3})&&
            !WindowsStartup.DisabledValue(new byte[]{2,0,0,0,0,0,0,0,0,0,0,0}),"disabled hint");
        Console.WriteLine("Shortcut lifecycle passed. Updates, moved apps, failures, collisions and edition isolation.");
    }

    // Race two fresh portable copies at the same empty slot. Never allow
    // one copy's click to replace what the other has just registered.
    static void ConcurrentAdds(string root)
    {
        string folder=Path.Combine(root,"Concurrent Startup");
        var apps=new[]{
            Edition(folder,Stub(Path.Combine(root,"Copy A"),"Desktop pet"),false),
            Edition(folder,Stub(Path.Combine(root,"Copy B"),"Desktop pet"),false)};
        for(int test=0;test<8;test++)
        {
            var result=new WindowsStartup.Result[2];
            var threads=new Thread[2];
            using(var start=new ManualResetEvent(false))
            {
                for(int i=0;i<2;i++)
                {
                    int index=i;
                    var snapshot=apps[i].Read();
                    Expect(snapshot.State==WindowsStartup.LinkState.Off,"empty race slot");
                    threads[i]=new Thread(new ThreadStart(delegate{
                        start.WaitOne();result[index]=apps[index].Change(snapshot,true);
                    }));
                    threads[i].SetApartmentState(ApartmentState.STA);
                    threads[i].Start();
                }
                start.Set();
                foreach(var thread in threads)Expect(thread.Join(10000),"timeout creating link");
            }
            int winner=result[0]==WindowsStartup.Result.Done?0:1;
            var entry=apps[winner].Read();
            Expect(result[winner]==WindowsStartup.Result.Done&&result[1-winner]!=WindowsStartup.Result.Done&&
                entry.State==WindowsStartup.LinkState.Current&&Directory.GetFiles(folder).Length==1,"race winner");
            Expect(apps[winner].Change(entry,false)==WindowsStartup.Result.Done,"remove race link");
        }
        Console.WriteLine("Concurrent setup passed. Eight races, one shortcut each, no temporary files left.");
    }

    [STAThread] static int Main(string[] args)
    {
        var temp=Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar);
        string child="PawCursor-Login-"+Guid.NewGuid().ToString("N");
        var root=Path.GetFullPath(Path.Combine(temp,child));
        try
        {
            string dest=Path.GetFullPath(args.Length==0?Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"startup-checks"):args[0]);
            Directory.CreateDirectory(root);Directory.CreateDirectory(dest);
            Lifecycle(root);
            ConcurrentAdds(root);
            DesktopCat.CheckStartupFlags();
            Application.EnableVisualStyles();
#if PAW_ANIMALS
            Outfits.Load(root);
#endif
#if PAW_CARD_LAB
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            CardCloset.Live=new CardCloset(root);
#endif
            using(var window=new StudioWindow())window.TestStartup(root,dest);
            Console.WriteLine("All checks passed. No live startup item, login, application launch or system settings changes.");
            return 0;
        }
        catch(Exception error){Console.Error.WriteLine(error);return 1;}
        finally
        {
            if(Directory.Exists(root)&&Path.GetDirectoryName(root)==temp&&Path.GetFileName(root)==child&&
                (File.GetAttributes(root)&FileAttributes.ReparsePoint)==0)Directory.Delete(root,true);
        }
    }
}

partial class DesktopCat
{
    internal static WindowsStartup SampleStartup(string folder,string path,Func<string,bool> policy,Action<string> navigate)
    {
        return new WindowsStartup(folder,path,Profile,ProductLabel,policy,navigate);
    }
    internal static void CheckStartupFlags()
    {
        bool login;
        CardStartupChecks.Expect(WindowsStartup.Parse(new[]{"--desktop","--login="+Profile},Profile,out login)&&login,"login");
        CardStartupChecks.Expect(!WindowsStartup.Parse(new[]{"--desktop","--login=Other"},Profile,out login),"wrong edition");
        CardStartupChecks.Expect(!WindowsStartup.Parse(new[]{"--login="+Profile,"--login="+Profile},Profile,out login),"duplicate login argument");
        CardStartupChecks.Expect(WindowsStartup.Parse(new[]{"--desktop"},Profile,out login)&&!login,"manual desktop");
        CardStartupChecks.Expect(WindowsStartup.Parse(new string[0],Profile,out login)&&!login,"ordinary start");
        CardStartupChecks.Expect(WindowsStartup.DesktopMode(true,new string[0])&&
            WindowsStartup.DesktopMode(true,new[]{"--studio"})&&
            WindowsStartup.DesktopMode(false,new[]{"--desktop"})&&
            !WindowsStartup.DesktopMode(false,new string[0]),"login must skip automatic album launch");
        for(int mask=0;mask<16;mask++)
        {
            bool requested=(mask&1)!=0,legacy=(mask&2)!=0,first=(mask&4)!=0,desktop=(mask&8)!=0;
            CardStartupChecks.Expect(!WindowsStartup.ShowStudio(true,requested,legacy,first,desktop),"login must stay on desktop");
            CardStartupChecks.Expect(WindowsStartup.ShowStudio(false,requested,legacy,first,desktop)==
                (requested||legacy||first&&!desktop),"manual behavior changed");
        }
        using(var signals=new LaunchSignals(null))
        {
            signals.Claim();
            signals.NotifyExisting(true,false,true);
            CardStartupChecks.Expect(!signals.Quit.WaitOne(0)&&!signals.Open.WaitOne(0)&&!signals.Desktop.WaitOne(0),"duplicate login touched existing window");
            signals.NotifyExisting(false,false,true);
            CardStartupChecks.Expect(signals.Desktop.WaitOne(0),"desktop shortcut");
            signals.NotifyExisting(false,false,false);
            CardStartupChecks.Expect(signals.Open.WaitOne(0),"manual activation");
            signals.NotifyExisting(false,true,false);
            CardStartupChecks.Expect(signals.Quit.WaitOne(0),"manual quit");
        }
        // The first login is still starting while a second launch arrives
        // and exits. With only Exit held, its Open signal used to vanish.
        string prefix=@"Local\PawCursor.StartupCheck."+Guid.NewGuid().ToString("N")+".";
        using(var owner=new LaunchSignals(prefix))
        {
            foreach(string command in new[]{"Open","Desktop"})
            {
                EventWaitHandle receiver;
                CardStartupChecks.Expect(EventWaitHandle.TryOpenExisting(prefix+command,out receiver),
                    command+" receiver must exist before claiming the session");
                receiver.Dispose();
            }
            EventWaitHandle marker;
            bool published=EventWaitHandle.TryOpenExisting(prefix+"Exit",out marker);
            if(marker!=null)marker.Dispose();
            CardStartupChecks.Expect(!published&&owner.Claim(),"premature or missing instance marker");
            for(int n=0;n<20;n++)
            {
                using(var second=new LaunchSignals(prefix))
                {
                    CardStartupChecks.Expect(!second.Claim(),"two owners");
                    second.NotifyExisting(false,false,false);
                }
                CardStartupChecks.Expect(owner.Open.WaitOne(0)&&!owner.Open.WaitOne(0)&&
                    !owner.Desktop.WaitOne(0)&&!owner.Quit.WaitOne(0),"manual request lost before startup completed");
            }
            using(var second=new LaunchSignals(prefix))
            {
                CardStartupChecks.Expect(!second.Claim(),"lost active session");
                second.NotifyExisting(true,false,true);
                CardStartupChecks.Expect(!owner.Desktop.WaitOne(0)&&!owner.Open.WaitOne(0)&&!owner.Quit.WaitOne(0),
                    "duplicate login interrupted an existing process");
                second.NotifyExisting(false,false,true);
            }
            CardStartupChecks.Expect(owner.Desktop.WaitOne(0)&&!owner.Open.WaitOne(0)&&!owner.Quit.WaitOne(0),
                "desktop request lost before startup completed");
        }
        using(var next=new LaunchSignals(prefix))
            CardStartupChecks.Expect(next.Claim()&&!next.Open.WaitOne(0),"stale owner or open request");
        // Issue --exit and immediately relaunch in this test namespace.
        // The previous instance may only poll its exit request at 110 ms.
        for(int i=0;i<8;i++){
            using(var previous=new LaunchSignals(prefix))
            using(var sender=new LaunchSignals(prefix))
            using(var started=new ManualResetEvent(false)){
                CardStartupChecks.Expect(previous.Claim()&&!sender.Claim(),"bad shutdown fixture");
                sender.NotifyExisting(true,true,true);
                CardStartupChecks.Expect(!previous.Quit.WaitOne(0),"login forwarded an exit request");
                var exit=new Thread(new ThreadStart(delegate{sender.NotifyExisting(false,true,false);}));
                exit.Start();
                CardStartupChecks.Expect(previous.Quit.WaitOne(2400),"missing shutdown request");
                using(var next=new LaunchSignals(prefix)){
                    bool claimed=false;
                    var launch=new Thread(new ThreadStart(delegate{started.Set();claimed=next.Claim();}));
                    launch.Start();
                    CardStartupChecks.Expect(started.WaitOne(2400),"missing restart");
                    bool early=launch.Join(i==7?110:15);
                    previous.Dispose();
                    CardStartupChecks.Expect(exit.Join(1200)&&launch.Join(1200)&&claimed&&!early,
                        "new launch lost while waiting for exit");
                    CardStartupChecks.Expect(!next.Quit.WaitOne(0)&&!next.Open.WaitOne(0),"stale restart signals");
                }
            }
        }
        EventWaitHandle latch;
        CardStartupChecks.Expect(!EventWaitHandle.TryOpenExisting(prefix+"Closing",out latch),"stale shutdown handshake");
#if PAW_CARD_LAB
        // Remap the whole predecessor list, including our own session, into
        // one isolated namespace. Never open an event belonging to a live app.
#if PAW_RELEASE_CHANNEL
        const string expectedProfile="PawCursorFusion", otherChannel="PawCursor.CardLab.";
#else
        const string expectedProfile="PawCursor-CardLab", otherChannel="PawCursor.Fusion.";
#endif
        CardStartupChecks.Expect(Profile==expectedProfile&&UpdateFeed.Channel=="stable"&&UpdateFeed.Branch=="main","wrong profile or update channel");
        const string scope=@"Local\";
        string[] others=Array.ConvertAll(predecessors,name=>prefix+name.Substring(scope.Length));
        using(var lab=new LaunchSignals(prefix+Channel.Substring(scope.Length)))
        {
            CardStartupChecks.Expect(lab.Claim()&&!CheckPredecessors(others,false),"preview detected itself");
            using(var release=new LaunchSignals(prefix+otherChannel))
            {
                CardStartupChecks.Expect(release.Claim()&&CheckPredecessors(others,false),
                    "release started after album opened");
                CardStartupChecks.Expect(!release.Quit.WaitOne(0)&&!release.Open.WaitOne(0)&&!lab.Quit.WaitOne(0),
                    "checking for another edition must not signal it");
            }
            CardStartupChecks.Expect(!CheckPredecessors(others,false),"release lock still present after exit");
        }
#endif
        Console.WriteLine("Login dispatch passed for "+Profile+". 20 early manual launches retained.");
    }
#if PAW_CARD_LAB
    internal static void CheckPrevious(StudioWindow studio,CardRoom room,Action edit,Action undo)
    {
        int applied=0;
        for(int language=0;language<5;language++)
        {
            var words=new Words(language);
            CardRoom active=null;
            Func<string> reason=delegate{return PreviousBlock(active,studio,words);};
            Action select=delegate{applied++;};
            using(var old=PreviousCommand(words.Switch,reason,select))
            {
                CardStartupChecks.Expect(old.Enabled,"clean Studio blocked previous");
                active=room;
                old.PerformClick();
                using(var item=PreviousCommand(words.Switch,reason,select))
                    CardStartupChecks.Expect(!item.Enabled&&item.Text.Contains(words.CloseAlbum),"album reason missing");
                active=null;
                edit();
                old.PerformClick();
                using(var item=PreviousCommand(words.Switch,reason,select))
                    CardStartupChecks.Expect(!item.Enabled&&item.Text.Contains(words.FinishEdit),"edit reason missing");
                undo();
                CardStartupChecks.Expect(applied==language,"stale previous acted on pending state");
                old.PerformClick();
                CardStartupChecks.Expect(applied==language+1,"previous not restored after edit");
            }
        }
    }
#endif
}

sealed partial class StudioWindow
{
#if PAW_CARD_LAB
    void LoginHandover(string dest,int language,string locale)
    {
        var state=new State{Lang=language,Dpi=1,Legacy=true,HasKey=false,HasPause=false};
        BeginDraft(state);
        using(var canvas=Frame(1,false)){
            ExpectLogin(LoginZone("legacy")>=0&&zones[LoginZone("apply")].Label==words.HideToTray,
                "old app active on first entry");
        }
        Dispatch("size",2);
        foreach(float scale in new[]{.8f,1f,1.75f}){
            using(var canvas=Frame(scale,scale>1))
            using(var g=Graphics.FromImage(canvas)){
                g.ScaleTransform(scale,scale);SetQuality(g);
                string label=zones[LoginZone("apply")].Label;
                ExpectLogin(label==words.SaveForLater&&label!=words.Select&&PendingAtLaunch,
                    "Studio promised an immediate switch while another edition was running");
                // Reserve room on both sides for the white arrow.
                ExpectLogin(g.MeasureString(label,TypeFace(15,true),1000,centered).Width<=LeftW-84,
                    "delayed switch caption touches the arrow: "+label);
                ExpectLogin(g.MeasureString(words.OldHint,TypeFace(12,false),1000,centered).Width<=LeftW,
                    "handover help clipped: "+words.OldHint);
                if(scale==.8f)canvas.Save(Path.Combine(dest,"startup-switch-"+locale+".png"),ImageFormat.Png);
            }
        }
        state.Legacy=false;state.HasKey=state.HasPause=true;SyncState(state);
        using(var canvas=Frame(1,false)){
            ExpectLogin(LoginZone("legacy")<0&&Selection.Size==2&&zones[LoginZone("apply")].Label==words.Select,
                "old app exited but Studio did not restore the pending desktop action");
        }
    }
    void LoginThenAlbum(string root,string dest,string folder,string app,Func<string,bool> state,Action<string> navigate)
    {
        startup=DesktopCat.SampleStartup(folder,app,state,navigate);
        BeginDraft(new State{Lang=0,Dpi=1,ArtReady=true,Saved=true});
        Dispatch("tab",3);Dispatch("preferences",WindowsPage);
        using(var canvas=Frame(1,false))LoginClick("startupToggle");
        var installed=startup.Read();
        ExpectLogin(installed.State==WindowsStartup.LinkState.Current,"simulated login missing");
        int opened=0;
        Action album=delegate{
            using(var cards=new CardRoom(new CardBook(root,new Random(251)),true,0,0,CardCloset.Live))
                cards.LoginAlbumFrame(dest);
            opened++;
        };
        RequestCards+=album;
        try{
            // The production button dispatches the event. Replace only the
            // modal host with an off-screen card room, never a live window.
            foreach(int tab in new[]{3,0}){
                Dispatch("tab",tab);
                using(var canvas=Frame(1,false)){
                    ExpectLogin(LoginZone("cards")>=0,"no album button");
                    if(tab==0)canvas.Save(Path.Combine(dest,"startup-manual-studio.png"),ImageFormat.Png);
                }
                LoginClick("cards");
                ExpectLogin(activeTab==tab&&startup.Read().Same(installed),"album affected startup or studio tab");
            }
            ExpectLogin(opened==2,"missing or duplicate manual album event");
            ExpectLogin(!PendingAtLaunch,"a clean Studio draft should permit the album");
            ExpectLogin(!HoldCatalog(true),"a clean Studio draft should permit pack refresh");
            DesktopCat.RouteManualOpen(null,null,album);
            DesktopCat.RouteManualOpen(null,this,album);
            ExpectLogin(opened==4,"a repeated ordinary launch must open the album");
            using(var active=new CardRoom(new CardBook(root,new Random(71)),true,0,0,CardCloset.Live)){
                DesktopCat.RouteManualOpen(active,this,album);
                var before=drafts[0];
                DesktopCat.CheckPrevious(this,active,delegate{drafts[0].Id=1;},delegate{drafts[0]=before;});
            }
            ExpectLogin(opened==4,"duplicated album");
            var saved=looks[0];
            looks[0][0]=unchecked((int)0xffbe8115);
            ExpectLogin(PendingAtLaunch,"pending colour edit");
            DesktopCat.RouteManualOpen(null,this,album);
            ExpectLogin(looks[0][0]==unchecked((int)0xffbe8115),"draft colour was lost");
            looks[0]=saved;
            Book.HasPrevious=true;Book.Previous=Book.Current;Book.Previous.Id=2;
            using(var canvas=Frame(1,false))ExpectLogin(LoginZone("previous")>=0,"missing previous in Studio");
            var draft=drafts[0];drafts[0].Id=1;
            ExpectLogin(PendingAtLaunch,"pending partner choice");
            ExpectLogin(HoldCatalog(true)&&!HoldCatalog(false),"pack import must wait for a visible unconfirmed choice");
            DesktopCat.RouteManualOpen(null,this,album);
            ExpectLogin(drafts[0].Id==1,"pending partner lost");
            using(var canvas=Frame(1,false)){
                ExpectLogin(LoginZone("previous")<0,"previous could discard a Studio draft");
                canvas.Save(Path.Combine(dest,"startup-pending-choice.png"),ImageFormat.Png);
            }
            drafts[0]=draft;
            ExpectLogin(!HoldCatalog(true),"pack import still blocked after canceling choice");
            using(var canvas=Frame(1,false))ExpectLogin(LoginZone("previous")>=0,"previous did not return after edit");
            Book.HasPrevious=false;
            pinAt=watch.Elapsed.TotalSeconds+3;
            ExpectLogin(PendingAtLaunch,"pending placement");
            DesktopCat.ToggleExistingStudio(this);
            ExpectLogin(pinAt>0,"tray or hotkey dismissed pending placement");pinAt=0;
            previousStudioBounds=Bounds;
            Trying=true;ExpectLogin(PendingAtLaunch,"pending try-on");
            DesktopCat.ToggleExistingStudio(this);
            ExpectLogin(!Trying,"tray or hotkey failed to end try-on");
#if PAW_PACKS
            choosingColour=true;ExpectLogin(PendingAtLaunch,"colour picker");choosingColour=false;
#endif
            ExpectLogin(!PendingAtLaunch&&opened==4&&!Visible,"draft recovery or pending launch");
        }
        finally{RequestCards-=album;}
        ExpectLogin(startup.Change(installed,false)==WindowsStartup.Result.Done,"remove test shortcut");
        Console.WriteLine("Manual album after login: two Studio actions and two relaunches. Existing album and drafts protected.");
    }
#endif
    void ExpectLogin(bool value,string why){CardStartupChecks.Expect(value,why);}
    int LoginZone(string tag){return zones.FindIndex(z=>z.Tag==tag);}
    void LoginClick(string tag)
    {
        int index=LoginZone(tag);
        ExpectLogin(index>=0&&CanFocusZone(index),"Missing action "+tag);
        InvokeZone(index);
    }
    void LoginRender(string dest,string name,float scale,bool darkMode)
    {
        using(var image=Frame(scale,darkMode))
        {
            int tabs=0;
            using(var g=Graphics.FromImage(image))
            {
                g.ScaleTransform(scale,scale);SetQuality(g);
#if PAW_CARD_LAB
                ExpectLogin(g.MeasureString(words.FinishEdit,TypeFace(11.5f,false),1000,centered).Width<=199,
                    "previous hint too wide "+words.FinishEdit);
#endif
                foreach(string hint in new[]{words.StartupWillAdd,words.StartupWillRemove,words.StartupSystemHint,
                    words.StartupPausedHint,words.StartupOldPaused,words.StartupMovedHint,words.StartupConflictHint,
                    words.StartupFailed,words.StartupChanged,words.StartupOpenFailed})
                    ExpectLogin(g.MeasureString(hint,TypeFace(10,false),1000,centered).Width<=Rw-1,"truncated hint "+hint);
                ExpectLogin(g.MeasureString(words.StartupHint,TypeFace(10,false),1000,centered).Width<=356,"truncated caption");
                foreach(var z in zones)
                {
                    if(z.Tag!="preferences"&&!z.Tag.StartsWith("startup",StringComparison.Ordinal))continue;
                    ExpectLogin(z.Rect.Left>=Rx&&z.Rect.Right<=Rx+Rw+.1&&z.Rect.Bottom<545,"zone bounds "+z.Tag);
                    if(z.Tag=="preferences")tabs++;
                    if(z.Tag=="startupToggle")continue;
                    float width=g.MeasureString(z.Label,TypeFace(10,true),1000,centered).Width;
                    ExpectLogin(width<=z.Rect.Width+.5,"truncated label "+z.Label+" "+width+" / "+z.Rect.Width);
                }
            }
            ExpectLogin(tabs==5,"settings page count");
            if(name!=null)image.Save(Path.Combine(dest,name+".png"),ImageFormat.Png);
        }
    }
    internal void TestStartup(string root,string dest)
    {
        string folder=Path.Combine(root,"Studio 启动");
        string first=CardStartupChecks.Stub(Path.Combine(root,"Studio A"),"桌面宠物");
        string second=CardStartupChecks.Stub(Path.Combine(root,"Studio B"),"桌面宠物");
        bool paused=false;int reads=0;string opened=null;
        Func<string,bool> policy=delegate(string name){reads++;return paused;};
        Action<string> navigate=delegate(string address){opened=address;};
        Func<string,WindowsStartup> use=delegate(string exe){return new WindowsStartup(folder,exe,"PawCursorFusion","PawCursor",policy,navigate);};
        startup=use(first);
        BeginDraft(new State{Lang=0,Dpi=1,ArtReady=true,Saved=true});
        Dispatch("tab",3);Dispatch("preferences",WindowsPage);
        LoginRender(dest,null,1,false);
        int flag=LoginZone("startupToggle");
        ExpectLogin(flag>=0&&!zones[flag].On&&!Directory.Exists(folder),"unrequested file changes");
        var accessible=AccessibilityObject.GetChild(ChildIndex(flag));
        ExpectLogin(accessible.Role==AccessibleRole.CheckButton&&(accessible.State&AccessibleStates.Checked)==0,"switch accessibility");
        accessible.DoDefaultAction();
        LoginRender(dest,null,1,false);
        flag=LoginZone("startupToggle");
        ExpectLogin(flag>=0&&zones[flag].On&&startup.Read().Owned&&
            (AccessibilityObject.GetChild(ChildIndex(flag)).State&AccessibleStates.Checked)!=0,"switch on");
        int count=reads;
        LoginRender(dest,null,1,false);LoginRender(dest,null,1,false);
        ExpectLogin(count==reads,"shortcut read during painting");
        LoginClick("startupManage");
        ExpectLogin(opened==WindowsStartup.SettingsUri,"settings navigation");
        LoginClick("startupFolder");
        ExpectLogin(opened==folder,"folder navigation");
        paused=true;
        string path=Path.Combine(folder,startup.Name);
        string before=Convert.ToBase64String(File.ReadAllBytes(path));
        LoginClick("startupToggle");
        ExpectLogin(startupError==words.StartupChanged&&startupEntry.Paused,"stale button");
        ReadStartup();LoginRender(dest,null,1,false);
        ExpectLogin(LoginZone("startupToggle")<0&&LoginZone("startupManage")>=0,"Windows pause state");
        startup=use(second);ReadStartup();LoginRender(dest,null,1,false);
        ExpectLogin(LoginZone("startupRepair")<0&&startup.Change(startupEntry,true)==WindowsStartup.Result.Failed&&
            Convert.ToBase64String(File.ReadAllBytes(path))==before,"neither replace nor re-enable disabled item");
        paused=false;ReadStartup();LoginRender(dest,null,1,false);
        LoginClick("startupRepair");LoginRender(dest,null,1,false);
        ExpectLogin(startup.Read().Target==second,"repair target");
        paused=true;ReadStartup();LoginRender(dest,null,1,false);LoginClick("startupRemove");
        ExpectLogin(!File.Exists(path)&&paused,"explicit removal does not touch Windows state");
        paused=false;
        for(int cycle=0;cycle<20;cycle++){
            LoginRender(dest,null,1,false);LoginClick("startupToggle");
            ExpectLogin(startup.Read().State==WindowsStartup.LinkState.Current&&
                Directory.GetFiles(folder).Length==1,"enable "+cycle);
            LoginRender(dest,null,1,false);LoginClick("startupToggle");
            ExpectLogin(startup.Read().State==WindowsStartup.LinkState.Off&&
                Directory.GetFiles(folder).Length==0,"disable "+cycle);
        }
        Console.WriteLine("20 Studio on/off cycles passed. No duplicate or leftover links.");
        string[] languages={"zh","tw","en","ja","ko"};
        int frames=0;
        for(int language=0;language<languages.Length;language++)
        {
            BeginDraft(new State{Lang=language,Dpi=1,ArtReady=true,Saved=true});
            activeTab=3;settingsTab=WindowsPage;
            const string app=@"D:\桌面应用\PawCursor\PawCursor.exe";
            const string previous=@"E:\应用备份\2025\Desktop Companions\旧位置\PawCursor\PawCursor.exe";
            // A synthetic path keeps screenshots independent of user names.
            // No operation is dispatched against these illustrative entries.
            startup=DesktopCat.SampleStartup(folder,app,policy,navigate);
            var examples=new[]{
                new WindowsStartup.Entry(WindowsStartup.LinkState.Off),
                new WindowsStartup.Entry(WindowsStartup.LinkState.Current,app),
                new WindowsStartup.Entry(WindowsStartup.LinkState.Current,app,true),
                new WindowsStartup.Entry(WindowsStartup.LinkState.Different,previous),
                new WindowsStartup.Entry(WindowsStartup.LinkState.Conflict),
                new WindowsStartup.Entry(WindowsStartup.LinkState.Unavailable),
                new WindowsStartup.Entry(WindowsStartup.LinkState.Different,previous,true)};
            string[] names={"off","on","disabled","moved","occupied","unavailable","old-disabled"};
            for(int j=0;j<examples.Length;j++)foreach(bool dim in new[]{false,true})
            {
                hoverTag="";focus=-1;startupError=null;startupEntry=examples[j];
                string output=(language==0||j==1||j==2)&&dim==(j%2!=0)?"startup-"+languages[language]+"-"+names[j]:null;
                LoginRender(dest,output,1,dim);frames++;
                LoginRender(dest,null,1.25f,dim);frames++;
                LoginRender(dest,null,1.5f,dim);frames++;
                LoginRender(dest,null,1.75f,dim);frames++;
                LoginRender(dest,null,2f,dim);frames++;
            }
        }
        Console.WriteLine("Windows page passed. "+frames+" renders, five languages, seven states, light/dark, 100/125/150/175/200%.");
#if PAW_CARD_LAB
        for(int language=0;language<languages.Length;language++)LoginHandover(dest,language,languages[language]);
        Console.WriteLine("Handover labels passed. Five languages, 80/100/175%, pending edits retained.");
        LoginThenAlbum(root,dest,folder,first,policy,navigate);
#endif
    }
}

#if PAW_CARD_LAB
sealed partial class CardRoom
{
    internal void LoginAlbumFrame(string dest)
    {
        using(var canvas=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var graphics=Graphics.FromImage(canvas)){
            now=2;PaintRoom(graphics,1);
            CardStartupChecks.Expect(hits.Exists(pair=>pair.Value=="studio")&&book.Cards.Count==0&&Choice==null,
                "manual card room or existing session changed");
            canvas.Save(Path.Combine(dest,"startup-manual-album.png"),ImageFormat.Png);
        }
    }
}
#endif
