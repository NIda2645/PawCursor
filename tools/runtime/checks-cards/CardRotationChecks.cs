#if PAW_CARD_LAB
using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using Pocket;

internal static class CardRotationChecks
{
    internal static readonly DateTime Start=new DateTime(2026,12,31,10,0,0);
    internal static void Require(bool ok,string name){
        if(!ok)throw new InvalidOperationException(name);
    }
    [STAThread] static int Main(string[] args){
        try{
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            Application.EnableVisualStyles();
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            string save=Path.GetFullPath(args[0]),local=Path.Combine(save,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(local);
            Hours(Path.Combine(local,"offline"));
            Days(Path.Combine(local,"daily"));
            Pool(local,save);
            using(var host=new DesktopCat(local))host.RotationHandoff();
            Console.WriteLine("PASS #16: rotation, daily and active time, saved choices, Studio and Windows handoff");
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void Hours(string dir){
        var p=new CompanionPacks(dir);
        var r=p.Rotation;
        long tick=0;
        p.Pulse(null,0,700,true);
        Require(!r.Due&&r.Mode==0&&!r.Stars&&!Directory.Exists(dir),"new profiles opt out");
        r.Configure(2,true);
        p.Pulse(null,tick,700,true);
        // No sleep credit, no credit across a pause or a long idle interval.
        for(int i=0;i<4;i++)p.Pulse(null,tick+=7200000,700,true);
        p.Pulse(null,tick+=10000,700,false);
        p.Pulse(null,tick+=10000,700,true);
        p.Pulse(null,tick+=10000,900000,true);
        p.Pulse(null,tick+=10000,700,true);
        for(int i=0;i<360;i++)p.Pulse(null,tick+=10000,700,true);
        Require(!r.Due,"suspension does not advance hour counter");
        p.Stop();
        p=new CompanionPacks(dir);r=p.Rotation;
        Require(r.Mode==2&&r.Stars,"reload hourly preference");
        tick=0;p.Pulse(null,tick,700,true);
        for(int i=0;i<359;i++)p.Pulse(null,tick+=10000,700,true);
        Require(!r.Due,"one sample short after restart");
        string file=Path.Combine(dir,"rotation.v1");
        var checkpoint=File.GetLastWriteTimeUtc(file);
        p.Pulse(null,tick+=1000,0,true);
        Require(File.GetLastWriteTimeUtc(file)==checkpoint,"offline polling does not rewrite preferences each tick");
        p.Pulse(null,tick+=9000,0,true);Require(!r.Due,"postpone while typing");
        p.Pulse(null,tick+=1000,700,true);
        Require(r.Due&&p.Issued==0,"hourly can run offline without issuing packs");
        r.Manual();p.Pulse(null,tick+=1000,700,true);
        Require(!r.Due,"manual selection cancels pending rotation");
        r.Configure(4,false);
        tick=0;p.Pulse(Start,0,700,true);
        for(int i=0;i<1440;i++)p.Pulse(Start,tick+=10000,700,true);
        Require(r.Due&&p.Today==4,"four hours continue past final pack");
        r.Configure(0,false);p.Stop();
        Require(new CompanionRotation(dir).Mode==0&&!r.Due,"turn off immediately");
        var path=Path.Combine(dir,"rotation.v1");
        File.WriteAllText(path,"PCR2|2|1|20261231|1000");
        var later=new CompanionRotation(dir);
        Require(later.Unread&&later.Mode==0&&File.ReadAllText(path).StartsWith("PCR2"),"leave unknown profiles intact");
    }
    static void Days(string dir){
        Directory.CreateDirectory(dir);
        var p=new CompanionPacks(dir);
        var r=p.Rotation;
        r.Configure(1,true);
        p.Pulse(null,0,800,true);
        p.Pulse(Start,1000,800,true);
        Require(!r.Due,"first trusted date anchors offline setup");
        p.Pulse(Start.AddDays(-1),2000,800,true);
        Require(!r.Due,"no clock rollback");
        p.Pulse(Start.AddDays(1),3000,800,false);
        Require(!r.Due,"no switching on pause");
        p.Pulse(Start.AddDays(1),4000,800,true);
        Require(r.Due,"next confirmed date");
        var closet=new CardCloset(dir);
        var role=Partner.New(Partner.Cat,0);
        bool called=false;
        Require(!r.TrySwitch(p,closet,role,true,delegate{called=true;return true;})&&!called&&!r.Due,
            "empty star pool never falls back to other companions");
        p=new CompanionPacks(dir);r=p.Rotation;
        p.Pulse(Start.AddDays(1),0,800,true);
        Require(!r.Due,"relaunch same day");
        p.Pulse(Start.AddDays(6),1000,900,true);
        Require(r.Due,"returning after a break");
        r.Manual();p.Pulse(Start.AddDays(6),2000,900,true);
        Require(!r.Due,"keep today's manual choice");
    }
    static void Pool(string dir,string save){
        Outfits.Load(dir);
        var closet=CardCloset.Live=new CardCloset(dir);
        var b=new CardBook(dir,new Random(639));
        var role=Partner.New(Partner.Cat,0);
        var s=new StudioSession(b,closet,role);
        Require(b.Tear(0)&&CompanionRotation.Choices(s,true,false).Count==0,"no unturned card");
        b.FileFan();
        for(int i=0;i<48;i++){
            Require(b.Tear(i%4),"open fixtures");b.FileFan();
        }
        var found=new HashSet<string>();
        var all=CompanionRotation.Choices(s,true,false);
        PetCard choice=null;
        int figures=0;
        foreach(var c in all){
            Require(!c.IsItem&&c.Number>0&&c.Plate!=s.Applied.Who.Plate&&s.Earned(c)&&found.Add(c.Plate),"only unique unlocked appearances");
            if(c.IsFigure)figures++;
            else if(choice==null&&c.Id!=0)choice=c;
        }
        Require(figures>0&&choice!=null&&all.Count>20&&
            CompanionRotation.Choices(s,false,false).Count==all.Count-figures,"respect optional resources");
        b.Edit(choice,true,"团子");
        var pins=CompanionRotation.Choices(s,true,true);
        Require(pins.Count==1&&pins[0]==choice,"only selected favorite");
        s.Pair=true;Require(CompanionRotation.Choices(s,true,false).Count==0,"duo is preserved");
        var pace=new CompanionPacks(dir);
        pace.Pulse(Start,0,800,true);
        var book=new CardBook(dir,new Random(919),pace);
        closet.Reconcile(book);
        using(var window=new StudioWindow())
        using(var room=new CardRoom(book,false,0,0,closet)){
            window.UpdateOptions=new UpdatePreferences(dir);
            room.JoinHome(window,role,true,null);room.CheckRotationPanel(save);
        }
        Console.WriteLine("PASS owned pool {0}, including {1} figures and 1 favorite",all.Count,figures);
    }
}

internal sealed partial class CardRoom
{
    internal void CheckRotationPanel(string folder){
        ClientSize=new Size(1080,720);Advance(.73);
        RunHome("settings");RotationImage(folder,"01-settings");
        CardRotationChecks.Require(Hit(911,385)=="updates"&&Hit(911,429)=="rotation","updater and rotation are separate buttons");
        RunHome(Hit(911,429));RotationImage(folder,"02-rotation");
        CardRotationChecks.Require(Hit(911,194)=="rotate1"&&Hit(911,334)=="rotateStars","frequency and filter");
        RunHome("rotate1");RunHome("rotateStars");
        RotationImage(folder,"03-stars");
        CardRotationChecks.Require(ActionName("rotate1").Contains("已选中")&&rotationChoices==1&&
            ActionName("rotateStars").Contains("已开启")&&!session.Changed,"accessible preferences and no immediate switch");
        CardRotationChecks.Require(Hit(966,369)=="rotateTry","preview in rotation menu");
        var old=session.Applied.Who.Plate;
        RunHome("rotateTry");
        CardRotationChecks.Require(popup==""&&session.Changed&&session.Active.Who.Pinned&&
            session.Applied.Who.Plate==old&&!book.Schedule.Rotation.Due,"preview never applies to desktop");
        RunHome("undo");
        CardRotationChecks.Require(!session.Changed&&session.Active.Who.Plate==old,"undo preview");
        RunHome("settings");RunHome("rotation");
        RunHome("escape");CardRotationChecks.Require(popup=="settings","back");
        RunHome("updates");CardRotationChecks.Require(popup=="updates","updater preserved");
        RunHome("escape");RunHome("escape");CardRotationChecks.Require(popup=="","return home");
    }
    void RotationImage(string folder,string name){
        using(var bmp=new Bitmap(ClientSize.Width,ClientSize.Height)){
            using(var g=Graphics.FromImage(bmp))PaintHome(g,ScaleUi);
            bmp.Save(Path.Combine(folder,name+".png"));
        }
    }
}

partial class DesktopCat
{
    internal DesktopCat(string dir){
        watchedSessions=new string[0];
        config=Path.Combine(dir,"settings.txt");
        icon=(Icon)SystemIcons.Application.Clone();
        effects=new Effects(true);Outfits.Load(dir);CardCloset.Live=new CardCloset(dir);
        ConnectPartners();LoadOptions();
        companionPacks=new CompanionPacks(dir);
    }
    internal void RotationHandoff(){
        var dir=Path.GetDirectoryName(config);
        var source=Path.Combine(dir,"album.v2");
        var before=File.ReadAllText(source);
        var p=companionPacks;var r=p.Rotation;
        var day=CardRotationChecks.Start.AddDays(1);
        p.Pulse(day,0,900,true);
        CardRotationChecks.Require(r.Due&&r.Stars&&r.Mode==1,"configured in Studio, due after restart");
        dragging=true;CardRotationChecks.Require(!CanRotate(),"drag guard");dragging=false;
        gameHidden=true;CardRotationChecks.Require(!CanRotate(),"hidden cursor guard");gameHidden=false;
        menuOpen=true;CardRotationChecks.Require(!CanRotate(),"context menu guard");menuOpen=false;
        fullscreen=true;CardRotationChecks.Require(!CanRotate(),"fullscreen guard");fullscreen=false;
        var role=roster.Current;
        using(File.Open(source,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
            CardRotationChecks.Require(!r.TrySwitch(p,CardCloset.Live,role,artReady,RotateStudioFit)&&
                role.Equals(roster.Current),"locked file must not change role");
        }
        var backup=source+".bak";
        File.Copy(source,backup,true);
        File.WriteAllText(source,"interrupted-write");
        p.Pulse(day,60001,900,true);
        CardRotationChecks.Require(!r.TrySwitch(p,CardCloset.Live,role,artReady,RotateStudioFit)&&
            File.ReadAllText(source)=="interrupted-write","automatic rotation never repairs the album in the background");
        File.WriteAllText(source,before);
        p.Pulse(day,121000,900,true);
        CardRotationChecks.Require(r.Due&&!r.TrySwitch(p,CardCloset.Live,role,artReady,delegate{return false;}),"failed handoff");
        p.Pulse(day,182000,900,true);
        CardRotationChecks.Require(r.Due&&r.TrySwitch(p,CardCloset.Live,role,artReady,RotateStudioFit),"successful retry");
        var savedRoster=new Roster();
        CardRotationChecks.Require(savedRoster.Parse(File.ReadAllText(PartnerFile))&&
            savedRoster.Current.Equals(roster.Current)&&!role.Equals(roster.Current),"choice reaches the Windows roster");
        var book=new CardBook(dir,new Random());
        var choice=CardCloset.Live.Current(book,roster.Current.Id);
        CardRotationChecks.Require(choice.Nick=="团子"&&choice.Pinned&&File.ReadAllText(source)==before,"no album or alias mutation");
        p=new CompanionPacks(dir);p.Pulse(day,0,900,true);
        CardRotationChecks.Require(!p.Rotation.Due,"never reroll after restart");
    }
}
#endif
