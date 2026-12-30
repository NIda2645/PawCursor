#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Pocket;

internal static class CardDailyChecks
{
    static readonly DateTime Start=new DateTime(2026,1,12,8,0,0);
    internal static void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);}
    [STAThread] static int Main(string[] args){
        try{
            string app=AppDomain.CurrentDomain.BaseDirectory;
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(app,"Companions")).Scan());
            var dir=Path.Combine(args[0],"daily-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            TestNetworkDate(Path.Combine(dir,"source"));
            TestJournal(Path.Combine(dir,"journal"));
            TestUpgrade(Path.Combine(dir,"upgrade"));
            TestClock(Path.Combine(dir,"clock"));
            TestLedger(Path.Combine(dir,"locks"));
            TestClockViews(Path.Combine(dir,"views"),dir);
            TestPlacement(dir);
            TestCourier(Path.Combine(dir,"courier"));
            TestRoom(Path.Combine(dir,"room"),dir);
            TestCeiling(Path.Combine(dir,"season"));
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
    static int Minutes(CompanionPacks p,DateTime start,ref long t,int count){
        int granted=0;
        for(int i=0;i<count*6;i++){
            t+=10000;
            granted+=p.Pulse(start.AddMilliseconds(t),t,0,true);
        }
        return granted;
    }
    static void TestJournal(string dir){
        string main=Path.Combine(dir,"companion-packs.v1");
        string aux=Path.Combine(dir,"companion-packs.receipt");
        var p=new CompanionPacks(dir);long tick=0;
        Check(p.Pulse(Start,tick,0,true)==1,"initial signed grant");
        string first=File.ReadAllText(main);
        Check(Minutes(p,Start,ref tick,20)==1,"signed second grant");
        p.Stop();
        string second=File.ReadAllText(main);
        foreach(int field in new[]{1,2,3,4,5}){
            string[] data=second.Split('|');
            data[field]=field==1?"20260110":field==2?"3500000":field==3?"1":field==4?"20000":"0";
            File.WriteAllText(main,string.Join("|",data));
            var edited=new CompanionPacks(dir);
            Check(edited.Error&&edited.Balance(0)==0&&edited.Pulse(Start,10,0,true)==0,"deny changed signed field "+field);
        }
        foreach(string replay in new[]{first,"PCD1|20250101|0|1|99|1",null}){
            if(replay==null)File.Delete(main);else File.WriteAllText(main,replay);
            var restored=new CompanionPacks(dir);
            Check(!restored.Error&&restored.Today==2&&restored.Issued==2&&restored.Pulse(Start,20,0,true)==0,"honor latest receipt");
        }
        File.WriteAllText(main,second);
        string proof=File.ReadAllText(aux);
        File.Delete(aux);
        Check(new CompanionPacks(dir).Error,"missing verification material cannot mint");
        File.WriteAllText(aux,proof);
        Check(p.Pulse(Start,tick,0,true)==0,"resume once after administrative stop");
        using(File.Open(aux,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
            Check(Minutes(p,Start,ref tick,40)==1&&p.Today==3,"commit despite busy secondary");
        }
        p=new CompanionPacks(dir);
        Check(p.Pulse(Start,0,0,true)==0&&p.Issued==3&&p.SetPrompts(false),"power loss after primary commit");
        File.WriteAllText(main,first);
        var copy=new CompanionPacks(dir);
        Check(copy.Today==3&&copy.Issued==3&&!copy.Prompts,"reconcile interrupted receipt");
        Console.WriteLine("PASS modified date, duration, count, total, prompts, legacy replay, deletion and receipt repair");
    }
    static void TestNetworkDate(string dir){
        var clock=new PackDayClock(System.Diagnostics.Stopwatch.StartNew(),true);
        const string header="Wed, 30 Dec 2026 15:59:58 GMT";
        DateTime utc;
        Check(!PackDayClock.Parse(302,header,null,80,out utc)
            &&!PackDayClock.Parse(200,null,null,10,out utc)
            &&!PackDayClock.Parse(200,"12/30/2026 23:59",null,50,out utc)
            &&!PackDayClock.Parse(200,header,"55",200,out utc)
            &&!PackDayClock.Parse(200,header,"0",4500,out utc)
            &&!PackDayClock.Parse(200,"Fri, 01 Jan 2010 00:00:00 GMT","0",200,out utc),
            "reject redirect, missing, local, cached, stale and late sources");
        Check(PackDayClock.Parse(200,header,"0",280,out utc)&&utc.Kind==DateTimeKind.Utc,"origin time");
        var p=new CompanionPacks(dir);
        Check(clock.At(300)==null&&p.Pulse(null,300,0,true,true)==0&&p.Phase==PackPhase.Checking,"cold start never guesses date");
        clock.Accept(default(DateTime),400);
        Check(clock.Offline&&clock.At(550)==null&&p.Pulse(null,550,0,true,true,true)==0&&p.Phase==PackPhase.Offline,"no offline first credit");
        clock.Accept(utc,1000);
        var date=new DateTime(2026,12,30);
        Check(!clock.Offline&&!clock.At(999).HasValue&&clock.At(1000)==date.AddDays(1).AddSeconds(-2),"fixed UTC+8 day");
        Check(p.Pulse(clock.At(1000),1000,0,true)==1&&p.Day==date,"first verified credit");
        Check(p.Pulse(clock.At(2999),2999,0,true)==0&&p.Elapsed==1999,"same day keeps advancing without requests");
        Check(!clock.At(3000).HasValue&&!clock.At(86401000).HasValue,"midnight cannot mint next date");
        Check(p.Pulse(clock.At(3000),3000,0,true)==0&&p.Issued==1,"suspend at midnight");
        clock.Accept(default(DateTime),4000);
        Check(p.Pulse(clock.At(5500),5500,0,true,false,true)==0&&p.Elapsed==1999&&p.Balance(0)==1,"outage preserves progress and stash");
        p.Stop();p=new CompanionPacks(dir);
        Check(p.Pulse(null,0,0,true,true,true)==0&&p.Elapsed==1999&&p.Issued==1,"offline restart");
        Check(p.Pulse(date.AddDays(-1),550,0,true)==0&&p.Phase==PackPhase.Behind&&p.Issued==1,"replayed older day");
        clock.Accept(utc.AddSeconds(5),2000);
        Check(p.Pulse(clock.At(2000),2000,0,true)==1&&p.Elapsed==0&&p.Issued==2&&p.Day==date.AddDays(1),"fresh next date");
        for(int i=0;i<10;i++){
            p.Stop();p=new CompanionPacks(dir);
            Check(p.Pulse(clock.At(3000+i),i,0,true,true)==0&&p.Issued==2,"relaunch cannot farm daily pack");
        }
        Console.WriteLine("PASS HTTPS Date, fixed UTC+8 midnight, offline, replay and repeated restarts");
    }
    static void TestUpgrade(string root){
        foreach(int minutes in new[]{0,19,20,59,60,119,120,179,180,359,360}){
            string dir=Path.Combine(root,minutes.ToString());Directory.CreateDirectory(dir);
            string file=Path.Combine(dir,"companion-packs.v1");
            int n=minutes<60?1:minutes<180?2:minutes<360?3:4;
            int expected=minutes<20?1:minutes<60?2:minutes<120?3:4;
            string row="PCD1|20260112|"+(minutes*60000)+"|"+n+"|"+(n+15)+"|0";
            File.WriteAllText(file,row);
            var p=new CompanionPacks(dir);
            Check(p.Pulse(null,0,0,true)==0&&p.Balance(11)==n+4&&!p.Prompts&&File.ReadAllText(file)==row,"no offline migration");
            if(minutes==120){
                using(File.Open(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
                    Check(p.Pulse(Start,20,0,true)==0&&p.Error&&p.Issued==n+15,"migration failed atomically");
                }
            }
            Check(p.Pulse(Start,8000,0,true)==expected-n&&p.Balance(11)==expected+4&&p.Today==expected&&!p.Prompts,"exact catch-up "+minutes);
            p.Stop();p=new CompanionPacks(dir);
            Check(p.Pulse(Start,0,0,true)==0&&p.Today==expected&&p.Issued==expected+15&&
                p.Elapsed==Math.Min(120,minutes)*60000,"upgrade once "+minutes);
        }
        File.WriteAllText(Path.Combine(root,"companion-packs.v1"),"PCD1|20260111|10680000|2|10|1");
        var previous=new CompanionPacks(root);
        Check(previous.Pulse(Start,0,0,true)==1&&previous.Today==1&&previous.Issued==11,"previous day has no catch-up");
        Console.WriteLine("PASS Local 12 data at 11 time boundaries, atomic retry, no duplicated or retroactive credit");
    }
    static void TestClock(string dir){
        var p=new CompanionPacks(dir);
        long t=0;
        Check(p.Pulse(Start,t,0,false)==0&&p.Today==0,"pause before first meeting");
        Check(p.Pulse(Start,t,0,true)==1&&p.Today==1&&p.UntilMinutes==20&&p.Countdown=="20:00","first grant");
        Check(p.Pulse(Start,t=999,0,true)==0&&p.Countdown=="20:00","no rounding to early zero");
        Check(p.Pulse(Start,t=1000,0,true)==0&&p.Countdown=="19:59","visible second");
        Check(Minutes(p,Start,ref t,19)==0&&p.Countdown=="00:59"&&p.Elapsed==19*60000+1000,"19 min");
        for(int i=0;i<5;i++)p.Pulse(Start,t+=10000,0,true);
        Check(p.Pulse(Start,t+=8999,0,true)==0&&p.Countdown=="00:01"&&p.Today==1,"last millisecond");
        Check(p.Pulse(Start,t+=1,0,true)==1&&p.Today==2&&p.Countdown=="40:00","20 min");
        p.Stop();p=new CompanionPacks(dir);
        Check(p.Pulse(Start.AddMinutes(20),t,0,true,true)==0&&p.Today==2&&p.Elapsed==1200000,"same day restart");
        Check(Minutes(p,Start,ref t,39)==0&&p.UntilMinutes==1,"59 min");
        Check(Minutes(p,Start,ref t,1)==1&&p.Today==3&&p.Countdown=="60:00","60 min");
        Check(Minutes(p,Start,ref t,59)==0&&p.UntilMinutes==1,"119 min");
        Check(Minutes(p,Start,ref t,1)==1&&p.Today==4&&p.Elapsed==7200000&&p.UntilMinutes==0&&p.Phase==PackPhase.Full,"120 min");
        Check(Minutes(p,Start,ref t,360)==0&&p.Elapsed==7200000&&p.Issued==4,"8h cap");
        Check(p.SetPrompts(false),"quiet on");p.Stop();p=new CompanionPacks(dir);
        DateTime day=Start.Date.AddDays(1);
        Check(p.Pulse(day,t+10,1800,true)==0&&p.Issued==4,"no unattended midnight grant");
        t+=4000;
        Check(p.Pulse(day.AddSeconds(4),t,280,true)==1&&p.Elapsed==0&&p.Balance(0)==5&&!p.Prompts,"stored packs and preference across midnight");
        Check(p.Pulse(day.AddHours(1),t+=3600000,300,true)==0&&p.Elapsed==0,"sleep and missed frames");
        for(int i=1;i<=65;i++)p.Pulse(day.AddHours(1),t+=10000,i*10000,true);
        Check(p.Elapsed==600000,"ten minute idle cap");
        p.Pulse(day.AddHours(1),t+=10000,0,true);
        Check(p.Elapsed==600000,"resume does not bill absence");
        p.Pulse(day.AddHours(1),t+=10000,0,true);
        p.Pulse(day.AddHours(1),t+=10000,0,false);
        p.Pulse(day.AddHours(1),t+=10000,0,true);
        Check(p.Elapsed==610000,"manual pause");
        p.Stop();p.Pulse(day.AddHours(1),t+=9000,0,true);
        Check(p.Elapsed==610000,"session lock");
        p.Pulse(day.AddHours(1),t+=10000,-1,true);
        Check(p.Elapsed==610000,"no input sensor");
        Check(p.Pulse(Start,t+=10000,0,true)==0&&p.Day==day,"calendar rollback");
        Check(p.Pulse(day.AddDays(31),t+=10000,0,true)==1&&p.Issued==6&&p.Elapsed==0,"one pack only after absence");
        Check(p.Balance(6)==0&&p.Balance(7)==0&&p.Balance(3)==3,"debit floor");
        Console.WriteLine("PASS 0/20/60/120 min, 4/day, resume, idle, pause, sleep, midnight, rollback and absence");
    }
    static void TestLedger(string dir){
        Directory.CreateDirectory(dir);
        var earlier=new CardBook(dir,new Random(212));
        Check(earlier.Tear(0),"old first");earlier.FileFan();
        Check(earlier.Tear(2)&&earlier.Flip(2),"old partial");
        var p=new CompanionPacks(dir);
        Check(p.Issued==2&&p.Pulse(Start,0,0,true)==1,"prior pack credit");
        var b=new CardBook(dir,new Random(435),p);
        Check(b.Banked==1&&b.Mask==4&&b.Seen==6&&!b.Tear(3),"legacy pending");
        b.FileFan();
        var file=Path.Combine(dir,"companion-packs.v1");
        long t=0;
        using(File.Open(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
            var locked=new CompanionPacks(dir);
            Check(locked.Error&&locked.Pulse(Start,0,0,true)==0&&locked.Balance(2)==0,"locked ledger");
            Check(!p.SetPrompts(false)&&p.Prompts,"setting rollback");
        }
        Check(p.Pulse(Start,t,0,true)==0&&p.Ready,"retry setting");
        Check(Minutes(p,Start,ref t,19)==0,"advance to second pack");
        for(int i=0;i<5;i++)p.Pulse(Start,t+=10000,0,true);
        using(File.Open(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){
            Check(p.Pulse(Start,t+=10000,0,true)==0&&p.Error&&p.Today==1&&b.Banked==1,"locked grant not visible");
        }
        p.Pulse(Start,t+=6000,0,true);p.Pulse(Start,t+=1000,0,true);
        Check(p.Ready&&b.Banked==2&&p.Today==2,"one retry");
        using(File.Open(Path.Combine(dir,"album.v2"),FileMode.Open,FileAccess.Read,FileShare.None)){
            bool refused=false;try{b.Tear(1);}catch(IOException){refused=true;}
            Check(refused&&!b.Pending&&b.Banked==2,"failed tear keeps credit");
        }
        Check(b.Tear(1)&&b.Banked==1&&b.Pending,"debit once");
        var snap=File.ReadAllText(file);
        File.WriteAllText(file,"PCD1|invalid");
        var invalid=new CompanionPacks(dir);
        Check(!invalid.Ready&&invalid.Error&&invalid.Pulse(Start,1,0,true)==0&&File.ReadAllText(file)=="PCD1|invalid","corrupt ledger not overwritten");
        File.WriteAllText(file,snap);
        Check(invalid.Pulse(Start,8000,0,true)==0&&invalid.Ready&&invalid.Balance(3)==1,"recover without extra credit");
        Console.WriteLine("PASS legacy album, file locks, interrupted mint, failed save and corrupt-ledger recovery");
    }
    static void TestClockViews(string dir,string save){
        Directory.CreateDirectory(dir);Outfits.Load(dir);CardCloset.Live=new CardCloset(dir);
        var p=new CompanionPacks(dir);p.Pulse(null,0,0,true,false,true);
        var b=new CardBook(dir,new Random(985),p);CardCloset.Live.Reconcile(b);
        using(var r=new CardRoom(b,false,0,0,CardCloset.Live)){
            r.JoinHome(null,new Roster().Current,true,null);
            r.NetworkPreview(save);
            Check(p.Pulse(Start,0,0,true)==1,"online welcome");
            r.PackRefresh(true);p.Pulse(Start,1000,0,true);
            p.Pulse(Start,1000,0,false);r.PackRefresh(false,true);
            r.SamplePause(save);
            p.Pulse(Start,1000,0,true);r.PackRefresh(false,true);
            r.CheckSecondPaint();
        }
        Console.WriteLine("PASS cold, offline, pause and pixel-accurate one-second refresh across five scales");
    }
    static void TestCourier(string dir){
        Directory.CreateDirectory(dir);
        var day=new DateTime(2026,12,30,8,0,0);
        var p=new CompanionPacks(dir);
        Check(p.Pulse(day,0,0,true)==1&&p.OfferPending,"credit queues desktop delivery");
        long now=0;
        Check(Minutes(p,day,ref now,1)==0&&p.OfferPending,"busy delay cannot lose offer");
        p.Stop();
        p=new CompanionPacks(dir);
        Check(p.Pulse(day.AddMinutes(1),0,0,true)==0&&p.OfferPending,"resume unpresented pack");
        var desk=new Rectangle(-1600,0,1600,900);
        foreach(int x in new[]{-1588,-14}){
            Point pt=new Point(x,24);
            using(var prompt=CompanionDrop.TryCreate(desk,pt,Rectangle.Empty,"小黑",1,0,1.5f,false,delegate{}))
            using(var gift=new PackGift(0,desk,prompt.Target,prompt.Aim(pt),1.5f))
            using(var surface=new Bitmap(gift.Bounds.Width,gift.Bounds.Height))
            using(var g=Graphics.FromImage(surface)){
                g.TranslateTransform(-gift.Bounds.Left,-gift.Bounds.Top);
                foreach(int ms in new[]{210,960,1650,2100,2230,2490,2710,2810}){
                    gift.Advance(ms);g.Clear(Color.Transparent);gift.Draw(g);
                    if(ms==1650)Check(gift.Bounds.Contains(Point.Round(gift.Grip))&&gift.WidthAt(gift.Time)>31,"courier grip");
                    if(ms>=2100)Check(gift.Bounds.Contains(Point.Round(gift.Position(gift.Time))),"packet in overlay");
                }
                Check(!gift.Arrived&&gift.Position(PackGift.Land)==gift.Destination,"hand-off position");
                gift.Advance(2930);Check(gift.Arrived&&p.OfferPending,"arrived without credit changes");
                prompt.PrepareLanding(2930);
                Check(!prompt.Finished(10999)&&prompt.Finished(11130),"full decision time after jump");
            }
        }
        p.AcknowledgeOffer();
        p=new CompanionPacks(dir);
        Check(p.Pulse(day.AddMinutes(1),0,0,true)==0&&!p.OfferPending&&p.Balance(0)==1,"shown once, saved whole");
        now=0;
        Check(Minutes(p,day.AddMinutes(1),ref now,19)==1&&p.OfferPending,"second genuine grant queues again");
        Check(p.SetPrompts(false)&&p.SetPrompts(true)&&!p.OfferPending&&p.Balance(0)==2,"mute never spends or replays");
        Console.WriteLine("PASS courier, delayed prompt, restart, actual award, no duplicate or debit");
    }
    static void TestPlacement(string save){
        foreach(var desk in new[]{new Rectangle(-1920,0,1920,1040),new Rectangle(0,-1080,1920,1040),new Rectangle(0,0,1024,740)})
        foreach(float dpi in new[]{1f,1.25f,1.5f,2f,3f})
        for(int i=0;i<=6;i++)for(int j=0;j<=4;j++){
            var pt=new Point(desk.X+(desk.Width-1)*i/6,desk.Y+(desk.Height-1)*j/4);
            var r=CompanionDrop.Place(desk,pt,new Rectangle(pt.X-120,pt.Y-80,320,230),dpi);
            Check(r.IsEmpty||(desk.Contains(r)&&!r.IntersectsWith(new Rectangle(pt.X-28,pt.Y-28,56,56))),"cursor clearance");
        }
        using(var drop=CompanionDrop.TryCreate(new Rectangle(-1920,0,1920,1080),new Point(-600,240),Rectangle.Empty,"小黑",2,0,2,true,delegate{})){
            Check(drop!=null&&!drop.Finished(8100)&&drop.Finished(8200),"drop timeout");
            drop.Step(650);
            using(var b=new Bitmap(drop.Width,drop.Height)){drop.DrawToBitmap(b,drop.ClientRectangle);b.Save(Path.Combine(save,"desktop.png"));}
        }
        Console.WriteLine("PASS 525 monitor/DPI/cursor placements, auto-stash timeout");
    }
    static void TestRoom(string dir,string save){
        Directory.CreateDirectory(dir);Outfits.Load(dir);CardCloset.Live=new CardCloset(dir);
        var p=new CompanionPacks(dir);p.Pulse(Start,0,0,true);
        var b=new CardBook(dir,new Random(445),p);CardCloset.Live.Reconcile(b);
        int[] seeds;
        using(var r=new CardRoom(b,false,0,0,CardCloset.Live)){
            r.JoinHome(null,new Roster().Current,true,null);
            r.DailyFirst(save);
            seeds=Enumerable.Range(0,5).Select(j=>b.Current(j).Seed).ToArray();
        }
        p.Stop();p=new CompanionPacks(dir);p.Pulse(Start,0,0,true);
        b=new CardBook(dir,new Random(1061),p);
        Check(b.Mask==5&&b.Banked==0&&seeds.SequenceEqual(Enumerable.Range(0,5).Select(j=>b.Current(j).Seed)),"reopen same partial spread");
        using(var r=new CardRoom(b,false,0,0,CardCloset.Live)){
            r.JoinHome(null,new Roster().Current,true,null);
            r.DailyResume(save);
            long t=0;
            Check(Minutes(p,Start,ref t,48)==1&&p.Pulse(Start,t+=13000,0,true)==0&&p.Countdown=="11:47","second award");
            r.PackRefresh(true);r.DailyProgress(save);
            Check(Minutes(p,Start,ref t,72)==2,"third and fourth");
            r.PackRefresh(true);r.DailyQuiet(save);
        }
        b=new CardBook(dir,new Random(32),new CompanionPacks(dir));
        Check(b.Seen==20&&b.Banked==0&&b.CompletedPacks==4&&!b.Pending&&!b.CanContinue,"cap after reopen");
        Console.WriteLine("PASS daily Studio, click, keyboard, auto-pause, interruption, reduced motion, no credit bypass and replenishment");
    }
    static void TestCeiling(string dir){
        Directory.CreateDirectory(dir);var p=new CompanionPacks(dir);
        CardBook b=null;
        for(int day=0;day<CompanionPacks.FullDays;day++){
            DateTime d=Start.AddDays(day);
            long t=0;p=new CompanionPacks(dir);
            Check(p.Pulse(d,t,0,true)==1&&Minutes(p,d,ref t,120)==3,"4 credits per full day");
            b=new CardBook(dir,new Random(110+day),p);
            Check(b.Banked==4,"exact credit balance");
            for(int draw=0;draw<4;draw++){
                int pack=day*4+draw;
                var pace=b.Pace;
                Check(pace.Shared<=CardPace.Allowance(240-pack)&&pace.Themed<=240-pack,"on track at "+pack);
                Check(b.Tear(3)&&b.Banked==3-draw,"same theme, actual on-disk draw "+pack);
                Check(!b.Tear(2),"cannot double spend");
                Check(Enumerable.Range(0,5).Select(j=>b.Current(j).Plate).Distinct().Count()==5,"distinct cards");
                Check(Enumerable.Range(0,5).Any(j=>b.Current(j).Edition>=1),"guaranteed rarity");
                for(int i=0;i<5;i++)Check(b.Flip(i,true),"reveal "+i);
                Check(!b.Pending&&b.CompletedPacks==pack+1,"settle");
            }
            Check(!b.Tear(0)&&b.Banked==0&&!b.CanContinue,"daily cap");
        }
        Check(p.Issued==240&&b.Cards.Count==1200&&new CardVolumes(b).FirstComplete,"ownership by day 60");
        int ss=319,ts=236;
        for(int rem=239;rem>0;rem--){
            ss-=CardPace.Reserved(ss,rem);
            if(ts>=rem)ts--;
            Check(ss<=CardPace.Allowance(rem-1)&&ts<=rem-1,"worst case bound");
        }
        Check(ss==0&&ts==0,"worst case without a natural new card");
        Console.WriteLine("PASS 60 simulated full days, 240 real packs, 1200 individual disk flips, one theme, 560 first-print designs and worst-case bound");
    }
}

internal sealed partial class CardRoom
{
    static void DailyAssert(bool ok,string detail){CardDailyChecks.Check(ok,detail);}
    void DailyStep(double n){for(int i=0;i<Math.Ceiling(n*40);i++)Advance(now+.025);}
    void DailyPicture(string save,string label){
        using(var b=new Bitmap(1080,720))
        using(var g=Graphics.FromImage(b)){
            PaintHome(g,1);b.Save(Path.Combine(save,label+".png"));
        }
    }
    internal void NetworkPreview(string dest){
        DailyStep(.72);DailyPicture(dest,"offline");
        DailyAssert(Hit(413,47)=="pace"&&ActionName("pace").Contains("联网"),"offline access");
        RunHome("pace");DailyPicture(dest,"offline-panel");
        DailyAssert(modal==3&&book.Schedule.RetryClock&&!book.CanContinue,"manual retry shares the header");
        RunHome("escape");book.Schedule.RetryClock=false;
    }
    internal void SamplePause(string dest){
        DailyStep(.72);DailyPicture(dest,"paused");
        DailyAssert(ActionName("pace").Contains("暂停")&&book.Schedule.Countdown=="19:59","paused caption");
        RunHome("pace");DailyPicture(dest,"paused-panel");
        RunHome("escape");
    }
    internal void CheckSecondPaint(){
        // The low-power path must not replace the live hit list or leave
        // yesterday's digits behind, including at fractional DPI.
        var p=book.Schedule;
        long t=1000;
        foreach(float s in new[]{.8f,1f,1.25f,1.5f,2f}){
            using(var a=new Bitmap((int)(W*s),(int)(H*s)))
            using(var b=new Bitmap(a.Width,a.Height))
            using(var old=Graphics.FromImage(a))
            using(var fresh=Graphics.FromImage(b)){
                PaintHome(old,s);
                int count=hits.Count;
                long next=t+1000;
                string before=p.Countdown;
                p.Pulse(new DateTime(2026,1,12),next,0,true);t=next;
                DailyAssert(p.Countdown!=before,"timer advanced");
                Rectangle rect=Rectangle.Ceiling(R(248*s,32*s,219*s,30*s));
                old.SetClip(rect);
                DailyAssert(ClockRepaint(old,s)&&hits.Count==count&&Hit(352,47)=="pace","clock-only redraw");
                PaintHome(fresh,s);
                for(int x=rect.Left;x<rect.Right;x++)
                for(int y=rect.Top;y<rect.Bottom;y++)
                    DailyAssert(a.GetPixel(x,y).ToArgb()==b.GetPixel(x,y).ToArgb(),"partial repaint matches full at "+s);
            }
        }
    }
    internal void DailyFirst(string dest){
        DailyStep(.8);DailyPicture(dest,"home");
        DailyAssert(DailyMode&&hasGift&&Unopened==1&&book.Seen==0,"first credit");
        DailyAssert(Hit(354,47)=="pace"&&Hit(262,47)=="pace"&&Hit(470,47)=="pace"&&ActionName("pace").Contains("20:00"),"clock, live accessible text and full target");
        RunHome(Hit(354,47));DailyAssert(modal==3&&book.Banked==1,"one click to progress");
        RunHome("escape");
        for(int i=1;i<=3;i++){
            Drawer(i);DailyStep(.8);DailyPicture(dest,"page"+i);
            DailyAssert(Hit(269,47)=="pace"&&Hit(445,47)=="pace","header reachable "+i);
            InvokeHome("pace");DailyAssert(modal==3&&book.Banked==1,"progress from page "+i);RunHome("escape");
        }
        Drawer(0);DailyStep(.8);
        RunHome("gift");RunHome("packNext");RunHome("later");
        DailyAssert(modal==0&&!hasGift&&Unopened==1,"stashing does not spend");
        Drawer(3);DailyStep(.6);DailyPicture(dest,"bank");
        RunHome("pick0");DailyAssert(modal==1&&book.Banked==1,"retrieve");
        RunHome("packPrev");DailyPicture(dest,"wrapper");
        RunHome("reveal");DailyStep(2.6);DailyPicture(dest,"sealed");
        for(int i=0;i<5;i++){
            int d=i-2,x=540+198*d;
            float y=365+d*d*6.2f;
            string op="prize"+i;
            DailyAssert(Hit(x-73,y-126)==op&&Hit(x+73,y-126)==op,"both glints "+op);
            over=op;
            using(var tmp=new Bitmap(1080,720))
            using(var g=Graphics.FromImage(tmp))PaintHome(g,1);
            DailyAssert(Hit(x-70,y-135)==op&&Hit(x+70,y+124)==op,"stable raised target "+op);
            if(i<4)DailyAssert(Hit(x+101,y)=="prize"+(i+1),"adjacent back stays selectable");
            over="";
        }
        DailyAssert(WaitingFan&&book.Shown==0&&book.Seen==0&&book.Banked==0&&!autoFan&&Unopened==1,"no incidental reveal");
        for(int i=0;i<5;i++)DailyAssert(ActionName("prize"+i)=="翻开第 "+(i+1)+" 张卡","no spoilers");
        RunHome("again");RunHome("done");RunHome("gift");
        DailyAssert(WaitingFan&&book.Shown==0&&book.Cards.Count==5,"no skip");
        HomeKey(Keys.D3,false);DailyStep(.12);DailyPicture(dest,"turn");
        DailyAssert(book.Shown==0&&turning==2,"no early reveal");RunHome("prize2");DailyStep(.52);DailyPicture(dest,"one");
        DailyAssert(book.Shown==1&&book.Mask==4&&book.Seen==1&&ActionName("prize2").Contains(prizes[2].Name),"chosen first");
        HomeKey(Keys.Space,true);DailyStep(.65);
        DailyAssert(book.Shown==1,"keyboard repeat guard");
        HomeKey(Keys.Space,false);DailyStep(.68);RunHome("escape");
        DailyAssert(modal==0&&InProgress&&book.Mask==5&&hasGift&&book.Seen==2,"two faces kept on exit");
        RunHome("gift");DailyAssert(modal==2&&book.Mask==5,"instant return to spread");
        DailyStep(.8);RunHome("prize3");DailyStep(.06);RunHome("escape");
        DailyAssert(book.Mask==5,"close during unseen half-turn");
    }
    internal void DailyResume(string dest){
        DailyAssert(hasGift&&InProgress&&book.Shown==2,"resume cue");
        RunHome("gift");DailyStep(.8);DailyPicture(dest,"resumed");
        RunHome("autoFan");DailyStep(.08);RunHome("autoFan");DailyStep(1.15);
        DailyAssert(book.Shown==3&&!autoFan,"pause after current");
        RunHome("prize4");RunHome("prize4");RunHome("prize3");DailyStep(1.5);
        DailyPicture(dest,"filed");
        DailyAssert(book.Seen==5&&!book.Pending&&!WaitingFan&&Unopened==0,"two intentional turns");
        RunHome("again");DailyAssert(modal==2&&book.Cards.Count==5,"out of packs");
        RunHome("done");Drawer(3);DailyStep(.64);DailyPicture(dest,"empty");
        RunHome("pick0");DailyAssert(modal==3,"empty tile leads to progress");
        RunHome("paceOpen");DailyAssert(modal==3,"empty action no overdraw");
        RunHome("escape");RunHome("atlas");RunHome("atlasRead");DailyPicture(dest,"odds");RunHome("atlasRead");
        RunHome("atlasUnwrap");DailyAssert(modal==3&&book.Cards.Count==5,"guide with no credit");
        RunHome("escape");RunHome("gift");DailyAssert(modal==3,"home no credit");
    }
    internal void DailyProgress(string dest){
        DailyStep(.78);DailyPicture(dest,"clock");
        DailyAssert(modal==3&&book.Banked==1&&hasGift,"live refill while open");
        RunHome("escape");Drawer(0);DailyStep(.74);DailyPicture(dest,"countdown");
        FocusOperation("pace");HomeKey(Keys.Enter,false);
        DailyAssert(modal==3&&book.Banked==1,"keyboard from header");
        RunHome("paceOpen");RunHome("reveal");DailyStep(.8);
        RunHome("autoFan");DailyStep(4.8);
        DailyAssert(book.Seen==10&&!book.Pending&&Unopened==0,"auto all");
        RunHome("done");RunHome("pace");DailyAssert(modal==3,"schedule after last pack");
    }
    internal void DailyQuiet(string dest){
        DailyStep(.56);DailyPicture(dest,"full");
        RunHome("escape");Drawer(0);DailyStep(.74);DailyPicture(dest,"capped");
        RunHome(Hit(281,47));DailyAssert(modal==3&&book.Banked==2,"full day still accessible");
        RunHome("paceOpen");RunHome("reveal");DailyStep(.75);
        HostOptions(false,false,true,true);
        RunHome("prize0");DailyAssert(book.Mask==1&&turning<0,"reduced motion instant");
        RunHome("autoFan");DailyStep(.35);DailyAssert(book.Shown==2,"reduced mode still sequential");
        DailyStep(3.2);DailyAssert(!WaitingFan&&book.Banked==1&&book.Seen==15,"reduced auto");
        DailyPicture(dest,"another");RunHome("again");
        DailyAssert(modal==1&&book.Banked==1,"confirm next wrapper");
        HomeKey(Keys.Enter,false);
        for(int i=0;i<5;i++)HomeKey(Keys.Space,false);
        DailyAssert(!book.Pending&&book.Banked==0&&book.Seen==20,"manual awake");
    }
}
#endif
