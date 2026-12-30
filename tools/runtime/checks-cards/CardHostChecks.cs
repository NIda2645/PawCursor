#if PAW_CARD_LAB
using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Pocket;

// Compile as its own STA entry point. Only a fresh, dedicated test folder
// may be initialized. "reload" runs in a new process on that same profile.
internal static class CardHostChecks
{
    internal static int Failures;
    internal static void Check(bool ok,string text){
        Console.WriteLine((ok?"PASS ":"FAIL ")+text);
        if(!ok)Failures++;
    }
    [STAThread] static int Main(string[] args){
        try{
            string folder=Path.GetFullPath(args[0]);
            Guid key;
            string name=Path.GetFileName(folder);
            if(!name.StartsWith("host-test-")||!Guid.TryParseExact(name.Substring(10),"N",out key))
                throw new ArgumentException("Expected a new host-test-<guid> directory");
            MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string marker=Path.Combine(folder,"host-check.txt");
            if(args[1]=="apply"||args[1]=="protection"){
                if(Directory.Exists(folder))throw new InvalidOperationException("Already exists");
                Directory.CreateDirectory(folder);
                File.WriteAllText(marker,name);
                var seed=new Roster();seed.Slots[0].Spot=Partner.Classic;
                File.WriteAllText(Path.Combine(folder,"partners.txt"),seed.Serialize());
                File.WriteAllText(Path.Combine(folder,"settings.txt"),"0,1,0,1,0,1,0,1,1,0,0,0,0,0,2,0,0,1,2,1");
            }
            if(File.ReadAllText(marker)!=name)throw new InvalidOperationException("Not a test profile");
            Console.WriteLine(args[1]+" "+folder);
            using(var host=new DesktopCat(folder)){host.ProbeHost(folder,args[1]);}
            return Failures==0?0:1;
        }catch(Exception e){Console.Error.WriteLine(e);return 2;}
    }
}

partial class DesktopCat
{
    // Keep production serialization and rendering, without calling Start,
    // creating a tray icon, showing windows or tracking any real input.
    internal DesktopCat(string folder){
        watchedSessions=new string[0]; // Keep the real desktop out of this temporary profile.
        config=Path.Combine(folder,"settings.txt");
        if(!File.Exists(config)||!File.Exists(PartnerFile))throw new InvalidDataException();
        effects=new Effects(true);icon=(Icon)SystemIcons.Application.Clone();
        shuttingDown=true;   // skip Rearm / polling native input and restoring cursor
        Outfits.Load(folder);CardCloset.Live=new CardCloset(folder);
        ConnectPartners();LoadOptions();
        studio.OpenTestDraft(BuildStudioState(1));
    }
    static void Expect(bool ok,string text){CardHostChecks.Check(ok,text);}
    PetLook CurrentOutfit {get{return CardCloset.Display(DesktopRole.Id,Outfits.Saved[DesktopRole.Id]);}}
    void AdoptTestCard(CardBook book,Action<CardRoom> command){
        studio.OpenTestDraft(BuildStudioState(1));
        using(var room=new CardRoom(book,true,0,roster.Slots[0].Id,CardCloset.Live)){
            room.PrepareChoice=delegate(PetCard item){
                var candidate=roster.Slots[item.Family];candidate.Id=item.Id;
                return ValidateRole(candidate)&&PrepareAlbumOutfit(item,room);
            };
            command(room);
            if(room.Choice==null)throw new InvalidDataException("No choice");
            ChooseFromAlbum(room.Choice);
        }
    }
    void VerifyChoice(CardBook book,PetCard chosen,PetLook outfit){
        Expect(DesktopRole.Id==chosen.Id&&DesktopRole.Spot==Partner.Classic,"selected "+chosen.Name+" "+DesktopRole.Id);
        Expect(CurrentOutfit.Equals(outfit),"saved outfit (myth="+CurrentOutfit.Myth+", hat="+CurrentOutfit.CardHead+", trail="+CurrentOutfit.CardTrail+")");
        Expect(CardCloset.Live.Current(book,chosen.Id).Number==chosen.Number,"current individual");
        Expect(tray.Text.Contains(chosen.Name),"tray "+tray.Text);
        Expect(Outfits.Saved[chosen.Id].Myth==0&&Outfits.Saved[chosen.Id].CardHead==0,"base animal preserved");
    }
    public void ProbeHost(string folder,string phase){
        var book=new CardBook(folder,new Random(1289));
        if(phase=="protection"){
            CheckCardHandoff(book,folder);
            EndRenderer();
            Expect(!Visible&&!studio.Visible&&!tray.Visible&&!IsHandleCreated,"headless");
            return;
        }
        if(phase=="apply")AdoptTestCard(book,r=>r.WelcomeChoice());
        var chosen=book.Cards[4];
        PetLook plain;if(!chosen.Resolve(out plain))throw new InvalidDataException("Invalid card");
        PetLook dressed=plain;
        Rewards.Wear(ref dressed,RewardKind.Head,1);
        Rewards.Wear(ref dressed,RewardKind.Trail,8);
        if(phase=="apply"||phase=="reload")VerifyChoice(book,chosen,plain);
        if(phase=="reload"){
            AdoptTestCard(book,r=>r.DressChoice());
            VerifyChoice(book,chosen,dressed);
        }
        if(phase=="wardrobe"){
            VerifyChoice(book,chosen,dressed);
            CheckLayer();
            RenderScales(folder,chosen.Id,dressed);
            CheckFitting(dressed);
            Role(10,2,Partner.Smart);
            Expect(DesktopRole.Id==10&&CurrentOutfit.Equals(Outfits.Saved[10]),"switch to ordinary role");
            ReturnToPrevious();
            Expect(DesktopRole.Id==10,"old tray action ignored during shutdown");
            // This isolated renderer keeps shuttingDown set to suppress all
            // native input. Exercise the same selection after its UI guard.
            RestorePriorCompanion();
            Expect(DesktopRole.Id==chosen.Id&&CurrentOutfit.Equals(dressed),"switch back via tray");
            Expect(tray.Text.Contains(chosen.Name),"restored tray caption "+tray.Text);
            Role(chosen.Id,2,Partner.Classic);
        }
        if(phase=="edited"){
            VerifyChoice(book,chosen,dressed);
            Expect(DesktopRole.Size==2,"preserve size after restart");
            studio.OpenTestDraft(BuildStudioState(1));
            var look=studio.EditForTest();
            Expect(look.Myth==0 && look.Hat==HatType.Beret&&look[0]!=0,"manual editor uses stock slot");
            Expect(CurrentOutfit.Equals(look),"manual edit takes priority over card");
            Expect(CardCloset.Live.Outfit(chosen).Equals(dressed),"individual kept after manual edit");
            Expect(!tray.Text.Contains(chosen.Name),"manual edit updates tray title (found "+tray.Text+")");
        }
        if(phase=="restore"){
            Expect(CurrentOutfit.Hat==HatType.Beret&&CurrentOutfit.Myth==0,"manual edit survives restart");
            var edits=Outfits.Saved[chosen.Id];
            AdoptTestCard(book,r=>r.Pick(chosen));
            VerifyChoice(book,chosen,dressed);
            Expect(Outfits.Saved[chosen.Id].Equals(edits),"re-adoption keeps manual edits intact");
            AdoptTestCard(book,r=>r.Pick(book.Cards[0]));
            Expect(DesktopRole.Id==book.Cards[0].Id,"switch via second card");
            ReturnToPrevious();
            Expect(DesktopRole.Id==book.Cards[0].Id,"old tray action ignored for second card");
            RestorePriorCompanion();
            Expect(DesktopRole.Id==chosen.Id&&CurrentOutfit.Equals(dressed),"tray restores prior individual after second card");
        }
        if(phase=="coverage"){
            CheckLayer();
            PointerCoverage(book,folder);
        }
        if(phase=="motion"||phase=="audit"||phase=="daily"||phase=="trace")
            EdgeMotion(book,folder,phase=="audit"||phase=="trace",phase=="daily"||phase=="trace");
        if(phase=="companions")PointerCoverage(book,folder,true);
        if(phase=="costumes")DressedCorners(book,folder);
        if(phase=="tall"||phase=="tallstock"||phase=="talllegacy"||phase=="stockcaps")TallWalk(book,folder,phase);
        if(phase=="screens")ScreenWalk(book,folder);
#if PAW_CARD_CHALLENGE
        if(phase.StartsWith("challenge"))MotionChallenge(book,folder,phase);
#endif
        EndRenderer();
        Expect(!Visible&&!studio.Visible&&!tray.Visible&&!IsHandleCreated,"headless");
    }
    void CheckCardHandoff(CardBook book,string folder){
        roster.Levels[Partner.Cat]=0;
        roster.Levels[Partner.Bubu]=2;
        roster.Select(roster.Slots[Partner.Bubu]);
        SaveOptions();
        int heard=0;
        using(cards=CreateAlbum(book)){
            cards.ObserveAudio(35,delegate{heard++;});
            cards.TryPaper();Expect(heard==1,"album uses the active Bubu level, not the muted animal level");
            ToggleMute();cards.TryPaper();Expect(heard==1&&roster.Muted&&!book.Silent,"mute an open album from tray");
            TogglePause();ToggleMute();cards.TryPaper();Expect(heard==1&&paused&&!roster.Muted,"pause survives unmute");
            TogglePause();cards.TryPaper();Expect(heard==2&&!paused,"unpause restores sound");
            book.Sound();ToggleMute();ToggleMute();cards.TryPaper();
            Expect(heard==2&&book.Silent,"tray changes preserve the album mute choice");
            book.Sound();
        }
        cards=null;
        TogglePause();
        using(cards=CreateAlbum(book)){
            cards.ObserveAudio(35,delegate{heard++;});
            cards.TryPaper();Expect(heard==2,"open muted during pause");
            TogglePause();cards.TryPaper();Expect(heard==3,"resume without reopening the album");
        }
        cards=null;
        roster.Select(roster.Slots[Partner.Cat]);SyncCoat();SaveOptions();
        studio.OpenTestDraft(BuildStudioState(1));
        Expect(book.Tear(0),"new pack");
        for(int i=0;i<5;i++)Expect(book.Flip(i),"reveal "+i);
        var item=book.Cards[4];
        string settings=File.ReadAllText(config),partners=File.ReadAllText(PartnerFile);
        string closet=Path.Combine(folder,"closet.v2");
        using(cards=CreateAlbum(book)){
            cards.ObserveAudio(0,delegate{heard++;});
            cards.TryPaper();Expect(heard==3,"the active animal group is muted");
            cards.PrepareChoice=delegate(PetCard p){return PrepareAlbumOutfit(p,cards);};
            foreach(string filename in new[]{PartnerFile,config}){
                using(File.Open(filename,FileMode.Open,FileAccess.ReadWrite,FileShare.None))cards.Pick(item);
                Expect(cards.RefusedBusy()&&book.Complete&&!File.Exists(closet),"busy "+Path.GetFileName(filename)+" keeps the pack and outfit");
                Expect(File.ReadAllText(config)==settings&&File.ReadAllText(PartnerFile)==partners,"no partial profile writes");
            }
            cards.Pick(item);
            Expect(cards.Choice!=null&&!book.Pending&&File.Exists(closet),"unlocked selection can be retried in the same window");
            ChooseFromAlbum(cards.Choice);
        }
        cards=null;
        var reloaded=new Roster();
        Expect(saved&&reloaded.Parse(File.ReadAllText(PartnerFile))&&reloaded.Current.Id==item.Id&&
            new CardCloset(folder).Current(new CardBook(folder,new Random(42)),item.Id).Number==item.Number,"reopened individual after retry");
    }
    void CheckLayer(){
        int flags=0x80000|0x20|0x80|0x08000000;
        using(var trails=new CardTrailLayer(this)){
            foreach(Form layer in new Form[]{this,overlay,laserOverlay,trails}){
                var spec=BindingFlags.NonPublic|BindingFlags.Instance;
                Type type=layer.GetType();
                object[] args={Message.Create(IntPtr.Zero,0x84,IntPtr.Zero,IntPtr.Zero)};
                type.GetMethod("WndProc",spec).Invoke(layer,args);
                var point=(Message)args[0];
                var cp=(CreateParams)type.GetProperty("CreateParams",spec).GetValue(layer,null);
                var quiet=(bool)type.GetProperty("ShowWithoutActivation",spec).GetValue(layer,null);
                Expect(point.Result.ToInt32()==-1&&quiet&&(cp.ExStyle&flags)==flags&&!layer.Visible&&!layer.IsHandleCreated,
                    type.Name+" transparent layered tool window without activation");
            }
        }
    }
    void Role(int id,int size,int spot){
        studio.OpenTestDraft(BuildStudioState(1));
        studio.RoleForTest(id,size,spot);
        if(DesktopRole.Id!=id||DesktopRole.Size!=size||DesktopRole.Spot!=spot)
            throw new InvalidOperationException("Selection not applied");
    }
    unsafe int Coverage(){
        int n=0;int* data=(int*)dibPixels;
        for(int j=0;j<side*side;j++)if(((uint)data[j]>>24)>=160)n++;
        return n;
    }
    void CheckFitting(PetLook dressed){
        studio.OpenTestDraft(BuildStudioState(1));
        studio.FittingForTest(true);
        try{
            CreateSurface();
            Render(new Input{pointer=new Point(677,412),dt=1.0/60,time=12,reset=true,demo=""});
            Expect(model.ReadTestLook().Equals(dressed),"fitting renders current outfit");
        }finally{studio.FittingForTest(false);}
    }
    unsafe void DressedCorners(CardBook book,string folder){
        area=pocketArea=new Rectangle(0,0,1600,900);
        ready=true;guide.Policy=ClassicFollow.HideOnText;
        var live=CardCloset.Live;CardCloset.Live=new CardCloset(null);
        int frames=0,blank=0,wrong=0,covered=0,cropped=0,physical=0;
        using(var log=new StreamWriter(Path.Combine(folder,"costumes.csv"))){
            log.WriteLine("kind,n,hat,neck,dpi,corner,alpha,offscreen,physical");
            foreach(var kind in new[]{RewardKind.Myth,RewardKind.Home,RewardKind.Tide}){
                for(int n=1;n<=Rewards.Count(kind);n++){
                    var card=book.Extra(kind,n).Make(712,100+n,0);
                    int id=Rewards.BaseId(kind,n);
                    Role(id,2,Partner.Classic);
                    PetLook look=kind==RewardKind.Home?CardHome.Look(n):kind==RewardKind.Tide?CardTide.Look(n):CardMyths.Look(n);
                    float oldScale=0;
                    for(int hat=1;hat<=CardWear.HeadCount;hat++){
                        dpi=hat<=13?1f:2f;
                        if(oldScale!=dpi){CreateSurface();oldScale=dpi;}
                        look.CardHead=(byte)hat;
                        look.CardNeck=(byte)(1+(hat*5+n)%CardWear.NeckCount);
                        CardCloset.Live.Wear(card.Clothed(look));
                        for(int i=0;i<4;i++){
                            Point cursor=new Point((i&1)==0?2:1597,i<2?1:898);
                            var r=Render(new Input{pointer=cursor,dt=1.0/30,time=1.76+.16*i,reset=true,demo=""});frames++;
                            PetLook actual=model.ReadTestLook();
                            if(actual.Myth!=look.Myth||actual.Buddy!=look.Buddy||actual.CardHead!=hat||actual.CardNeck!=look.CardNeck)wrong++;
                            int col=cursor.X-r.origin.X,row=cursor.Y-r.origin.Y;
                            int* pixels=(int*)dibPixels;
                            int alpha=col>=0&&row>=0&&col<side&&row<side?(int)((uint)pixels[row*side+col]>>24):0;
                            if(alpha>=160)covered++;
                            int visible=0,outside=0;
                            for(int y=0;y<side;y++)
                            for(int x=0;x<side;x++){
                                if(((uint)pixels[y*side+x]>>24)<240)continue;
                                visible++;
                                if(!area.Contains(r.origin.X+x,r.origin.Y+y))outside++;
                            }
                            if(visible==0||guide.Alpha==0)blank++;
                            if(outside>0)cropped++;
                            Rectangle box=model.MythLimits(kitten.x,kitten.y,DesktopRole.ClassicScale*dpi,area.Size);
                            bool clipped=!area.Contains(box);if(clipped)physical++;
                            if(alpha>=160||outside>0||clipped)
                                log.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8}",kind,n,hat,look.CardNeck,dpi,i,alpha,outside,clipped);
                        }
                    }
                    log.Flush();
                }
                Console.WriteLine("Checked "+kind+" / "+frames+" frames, "+wrong+" wrong, "+physical+" physical, "+covered+" covered");
            }
        }
        CardCloset.Live=live;
        Console.WriteLine("Costumes total {0} blank {1} wrong {2} pointer {3} clipped ink {4} physical {5}",
            frames,blank,wrong,covered,cropped,physical);
        Expect(physical+wrong+blank+covered==0,"dressed corner checks");
    }
    unsafe bool InkOutside(Point origin,Rectangle a,Rectangle b){
        Rectangle dib=new Rectangle(origin,new Size(side,side));
        if(a.Contains(dib)||b.Contains(dib))return false;
        int* data=(int*)dibPixels;
        for(int y=0;y<side;y++){
            int sy=origin.Y+y;
            if((a.Contains(origin.X,sy)&&a.Contains(dib.Right-1,sy))||
               (b.Contains(origin.X,sy)&&b.Contains(dib.Right-1,sy)))continue;
            for(int x=0;x<side;x++)
                if(((uint)data[y*side+x]>>24)>=240&&!a.Contains(origin.X+x,sy)&&!b.Contains(origin.X+x,sy)){
                    if(kitten.hit!=0&&model.CardModelKey!=0){
                        Rectangle box=model.MythLimits(kitten.x,kitten.y,dpi*scale,area.Size);
                        Console.WriteLine("Impact outside {0},{1} {2:X8}, bounds {3} in {4} / {5}",
                            origin.X+x,sy,data[y*side+x],box,area,cardPanels==null?area:cardPanels.Fit(box,lastCubPointer));
                    }
                    return true;
                }
        }
        return false;
    }
    // Inline synthetic monitors. No system display settings or input are
    // changed. Crossing the seam sets the same reset bit as RefreshWorkArea.
    unsafe void ScreenWalk(CardBook book,string folder){
        ready=true;guide.Policy=ClassicFollow.HideOnText|ClassicFollow.NoMark;
        var live=CardCloset.Live;
        Rectangle first=new Rectangle(0,0,1920,1080);
        Rectangle left=new Rectangle(-1600,0,1600,1080),upper=new Rectangle(0,-900,1920,900);
        Rectangle stagger=new Rectangle(-1600,185,1600,846),none=Rectangle.Empty;
        Rectangle taskbar=new Rectangle(-1600,0,1552,1080),gap=new Rectangle(-1600,495,1600,970);
        Rectangle tower=new Rectangle(480,-900,1440,900),corner=new Rectangle(-1600,-900,1600,900);
        int total=0,lost=0,pops=0,swats=0;
        double nativeTap=0;
        var block=new CardMonitorMap(first,new[]{first,left,upper,corner});
        Expect(!block.Staggered&&block.World==new Rectangle(-1600,-900,3520,1980),"four-screen grid joins cleanly");
        Expect(new CardMonitorMap(first,new[]{first,taskbar}).World==first,"taskbar gap remains closed");
        using(var csv=new StreamWriter(Path.Combine(folder,"screens.csv"))){
            csv.WriteLine("actor,layout,frame,cx,cy,x,y,step,cubX,cubY,hit,foot,tip,crop,contact,state");
            for(int actor=0;actor<4;actor++){
                CardCloset.Live=new CardCloset(null);
                int id=actor<2?0:actor==2?CardMyths.BaseId(14):CardTide.BaseId(28);
                var entry=actor<2?book.Entries.Find(e=>e.Kind==RewardKind.Pet&&e.Id==0):
                    actor==2?book.Extra(RewardKind.Myth,14):book.Extra(RewardKind.Tide,28);
                var v=actor<2?PetLook.Original(id):actor==2?CardMyths.Look(14):CardTide.Look(28);
                if(actor>0){v.CardHead=34;v.CardNeck=30;}
                CardCloset.Live.Wear(entry.Make(919,108+actor,0).Clothed(v));
                Role(id,2,Partner.Classic);
                for(int layout=0;layout<12;layout++){
                    Rectangle second=layout==0||layout==6?none:layout==1||layout==9?left:layout==2?upper:
                        layout==7?gap:layout==8?taskbar:layout==10?tower:stagger;
                    dpi=1.5f;CreateSurface();
                    double px=0,py=0;
                    Rectangle last=none;
                    for(int i=0;i<300;i++){
                        double t=i/60.0;
                        double u=Ease.Ramp(t,.25,1.81)-Ease.Ramp(t,3.13,4.65);
                        int x=(int)Math.Round(370-760*u),y=537;
                        if(layout==0)x+=916;
                        if(layout==2){y=x;x=926;}
                        if(layout==4)y=207;
                        if(layout==5)y=1016;
                        if(layout==6){x=(int)Math.Round(1+1916*u);y=2;}
                        if(layout==7){x=(int)Math.Round(625-624*u);y=18;}
                        if(layout==10){y=x;x=516;}
                        if(layout==11){x=(int)Math.Round(375-380*u);y=461;}
                        Point cursor=new Point(x,y);
                        area=pocketArea=first.Contains(cursor)?first:second;
                        bool reset=area!=last;last=area;
                        if(reset){
                            dpi=layout==9&&area==left?1:1.5f;
                            CreateSurface();
                            cardPanels=second.IsEmpty||layout==9?null:new CardMonitorMap(area,new[]{first,second});
                        }
                        bool tap=i==141;
                        var r=Render(new Input{pointer=cursor,dt=1.0/60,time=t+1,reset=reset,demo="",raw=tap?1:0,leftHeld=tap});
                        double fx=kitten.x+area.Left,fy=kitten.y+area.Top;
                        double d=i==0?0:Math.Sqrt((fx-px)*(fx-px)+(fy-py)*(fy-py))/(scale*dpi);
                        px=fx;py=fy;
                        int col=x-r.origin.X,row=y-r.origin.Y;
                        int alpha=col>=0&&row>=0&&col<side&&row<side?(int)((uint)((int*)dibPixels)[row*side+col]>>24):0;
                        bool outside=InkOutside(r.origin,first,second);
                        if(actor>0&&outside)lost++;
                        double strike=r.hit==0?0:model.StrikeDistance((x-fx)/(scale*dpi),(y-fy)/(scale*dpi),r.hit);
                        if(actor==0&&layout==0&&r.hit!=0)nativeTap=strike;
                        if(actor!=0&&layout==7&&Math.Abs(fy-y)>250)
                            throw new InvalidOperationException("Pulled into adjacent monitor at exposed corner");
                        if(actor==1&&r.hit!=0&&(layout<=3||layout==5||layout==11)){
                            swats++;
                            if(Math.Abs(nativeTap-strike)>1)throw new InvalidOperationException("Changed tap at "+layout);
                        }
                        if(actor!=0&&i>0&&((reset&&layout!=8&&layout!=9)||tap)&&d>18)pops++;
                        csv.WriteLine("{0},{1},{2},{3},{4},{5:f2},{6:f2},{7:f3},{8:f2},{9:f2},{10},{11:f2},{12},{13},{14:f3},{15}",
                            actor,layout,i,x,y,fx,fy,d,cubX,cubY,r.hit,strike,alpha,outside?1:0,kitten.ContactWeight,r.state);
                        total++;
                    }
                    csv.Flush();
                }
            }
        }
        CardCloset.Live=live;
        Expect(pops==0&&swats==6,swats+" matching taps, "+pops+" abrupt steps at seams");
        Expect(lost==0,total+" moving and click frames, "+lost+" clipped");
    }
    unsafe void TallWalk(CardBook book,string folder,string phase){
        area=pocketArea=new Rectangle(0,0,1920,1080);
        ready=true;dpi=1.75f;guide.Policy=ClassicFollow.HideOnText;
        var live=CardCloset.Live;CardCloset.Live=new CardCloset(null);
        int frames=0,solid=0,wrong=0,covered=0,acted=0;
        using(var log=new StreamWriter(Path.Combine(folder,"tall.csv"))){
            log.WriteLine("kind,n,hat,action,mode,sec,state,x,y,tip,clipped,edge");
            int[] actors=phase=="tallstock"||phase=="stockcaps"?new[]{301,314,317,319,321,323}:
                phase=="talllegacy"?new[]{12,27,113,123,130,135,228}:new[]{1,9,14,26,34,101,135,202,210,228};
            int[] hats=phase=="tallstock"?new[]{5,8,30,34,103}:
                phase=="talllegacy"||phase=="stockcaps"?new[]{101,102,103,104}:new[]{28,30,32,34};
            foreach(int k in actors){
                var kind=k>300?RewardKind.Pet:k>200?RewardKind.Tide:k>100?RewardKind.Home:RewardKind.Myth;
                int n=k%100,id=kind==RewardKind.Pet?n-1:Rewards.BaseId(kind,n);
                var entry=kind==RewardKind.Pet?book.Entries.Find(e=>e.Kind==kind&&e.Id==id):book.Extra(kind,n);
                var card=entry.Make(712,100+k,0);
                foreach(int mode in new[]{Partner.Classic,Partner.Smart}){
                    Role(id,2,mode);CreateSurface();
                    foreach(int hat in hats){
                        var look=kind==RewardKind.Pet?PetLook.Original(id):
                            kind==RewardKind.Myth?CardMyths.Look(n):kind==RewardKind.Home?CardHome.Look(n):CardTide.Look(n);
                        look.CardHead=hat>100?(byte)0:(byte)hat;
                        look.Hat=hat>100?(HatType)(hat-100):HatType.None;
                        look.CardNeck=(byte)(25+(k+hat)%8);
                        int v=hat==28?20:hat==30?8:hat==32?21:24;
                        if(!CardGestures.Fits(v,id,look))v=CardGestures.Fits(20,id,look)?20:19;
                        look.CardTrick=(byte)v;
                        if(phase=="stockcaps"){look.CardTrick=0;look.CardNeck=0;}
                        CardCloset.Live.Wear(card.Clothed(look));
                        bool triggered=false;
                        for(int i=0;i<324;i++){
                            double t=i/24.0;
                            double u=Ease.Ramp(t,1,2)-Ease.Ramp(t,2.3,3.3)+Ease.Ramp(t,4.6,5.3);
                            double down=Ease.Ramp(t,.21,1.42)-Ease.Ramp(t,2.44,3.45);
                            Point cursor=new Point(1+(int)Math.Round(1916*u),2+(int)Math.Round(1074*down));
                            var pose=Render(new Input{pointer=cursor,dt=1.0/24,time=t+1,reset=i==0,demo=""});
                            frames++;
                            if(kitten.CardSeconds>=0)triggered=true;
                            PetLook actual=model.ReadTestLook();
                            if(phase=="stockcaps"&&model.CardModelKey==0)wrong++;
                            if(actual.Myth!=look.Myth||actual.Buddy!=look.Buddy||actual.CardHead!=look.CardHead||
                               actual.Hat!=look.Hat||actual.CardNeck!=look.CardNeck)wrong++;
                            int col=cursor.X-pose.origin.X,row=cursor.Y-pose.origin.Y;
                            int* pixels=(int*)dibPixels;
                            int alpha=col>=0&&row>=0&&col<side&&row<side?(int)((uint)pixels[row*side+col]>>24):0;
                            if(mode==Partner.Classic&&alpha>=160)covered++;
                            bool lost=false;
                            for(int y=0;y<side&&!lost;y++)for(int x=0;x<side;x++){
                                if(((uint)pixels[y*side+x]>>24)>=240&&!area.Contains(pose.origin.X+x,pose.origin.Y+y)){lost=true;break;}
                            }
                            bool edge=model.TallMask();
                            if(lost||edge)solid++;
                            if(alpha>=160||lost||edge)
                                log.WriteLine("{0},{1},{2},{3},{4},{5:f3},{6},{7},{8},{9},{10},{11}",kind,n,hat,v,mode,t,pose.state,cursor.X,cursor.Y,alpha,lost,edge);
                        }
                        if(triggered)acted++;
                    }
                }
                log.Flush();
            }
        }
        CardCloset.Live=live;
        Console.WriteLine("{0} tall moving frames, {1} sequences played, {2} wrong, {3} classic pointer contacts, {4} clipped",frames,acted,wrong,covered,solid);
        int expected=phase=="stockcaps"?0:frames/324;
        Expect(wrong+covered+solid==0&&acted==expected,"moving outfits");
    }
    unsafe void EdgeMotion(CardBook book,string folder,bool diagnostics,bool daily=false){
        area=pocketArea=new Rectangle(0,0,1600,900);
        ready=true;dpi=1;
        var live=CardCloset.Live;CardCloset.Live=new CardCloset(null);
        int frames=0;
        using(var log=new StreamWriter(Path.Combine(folder,"motion.csv"))){
            log.WriteLine("myth,gesture,x,y,maxCorrectionStep,totalTravel,covered,offscreen,starts");
            int end=CardMyths.Count+(daily?CardHome.Count+CardTide.Count:0);
            for(int k=1;k<=end;k++){
                var kind=k<=CardMyths.Count?RewardKind.Myth:k<=CardMyths.Count+CardHome.Count?RewardKind.Home:RewardKind.Tide;
                int n=kind==RewardKind.Myth?k:kind==RewardKind.Home?k-CardMyths.Count:k-CardMyths.Count-CardHome.Count;
                int myth=n+(kind==RewardKind.Home?100:kind==RewardKind.Tide?200:0);
                if(diagnostics&&(daily?myth!=8&&myth!=11&&myth!=16&&myth!=1:myth!=13&&myth!=14&&myth!=20&&myth!=1))continue;
                int id=Rewards.BaseId(kind,n);
                Role(id,1,Partner.Classic);CreateSurface();
                var card=book.Extra(kind,n).Make(712,101+myth,0);
                for(int trick=daily?19:0;trick<=CardGestures.Count;trick++){
                    if(!daily&&diagnostics&&trick>1&&trick!=17)continue;
                    var look=kind==RewardKind.Myth?CardMyths.Look(n):kind==RewardKind.Home?CardHome.Look(n):CardTide.Look(n);
                    if(!CardGestures.Fits(trick,id,look)&&trick!=0)continue;
                    look.CardTrick=(byte)trick;
                    if(daily){
                        look.CardHead=(byte)(1+(n*5+trick*7)%CardWear.HeadCount);
                        look.CardNeck=(byte)(1+(n*7+trick*11)%CardWear.NeckCount);
                    }
                    CardCloset.Live.Wear(card.Clothed(look));
                    foreach(Point cursor in new[]{daily?new Point(1,898):new Point(785,480),new Point(1597,1),new Point(1,1)}){
                        double lastX=0,lastY=0,worst=0,travel=0;
                        int over=0,lost=0,starts=0;
                        bool playing=false;
                        int hz=daily?24:30;
                        for(int i=0;i<(daily?160:200);i++){
                            var f=new Input{pointer=cursor,dt=1.0/hz,time=1+i/(double)hz,reset=i==0,demo=""};
                            var r=Render(f);frames++;
                            int* data=(int*)dibPixels;
                            int col=cursor.X-r.origin.X,row=cursor.Y-r.origin.Y;
                            if(col>=0&&row>=0&&row<side&&col<side&&((uint)data[row*side+col]>>24)>=160)over++;
                            bool off=false;
                            for(int py=0;py<side&&!off;py++)
                            for(int px=0;px<side;px++)
                                if(((uint)data[py*side+px]>>24)>=240&&!area.Contains(r.origin.X+px,r.origin.Y+py)){off=true;break;}
                            if(off){
                                if(diagnostics&&lost==0){
                                    Rectangle box=model.MythLimits(kitten.x,kitten.y,DesktopRole.ClassicScale,area.Size);
                                    Console.WriteLine("Clipped {0} act {1} age {2:f2} cursor {3} frame {4} model {5}, origin {6}",
                                        myth,trick,kitten.CardSeconds,cursor,i,box,r.origin);
                                    bitmap.Save(Path.Combine(folder,"edge-"+myth+"-"+trick+"-"+cursor.X+".png"));
                                }
                                lost++;
                            }
                            if(kitten.CardSeconds>=0&&!playing)starts++;
                            playing=kitten.CardSeconds>=0;
                            double delta=Math.Sqrt((cubX-lastX)*(cubX-lastX)+(cubY-lastY)*(cubY-lastY));
                            if(daily&&diagnostics&&i>=hz&&delta>4.5)
                                Console.WriteLine("m{0} v{1} {2},{3} t={4:F3} yaw={5:F2} s={6:F2} pos {7:F1} {8:F1} d=({9:F1},{10:F1}) to ({11:F1},{12:F1})",
                                    myth,trick,cursor.X,cursor.Y,kitten.CardSeconds,kitten.pose.yaw,DesktopRole.ClassicScale,
                                    kitten.x-cubX,kitten.y-cubY,cubX-lastX,cubY-lastY,cubX,cubY);
                            if(i>=hz){worst=Math.Max(worst,delta);travel+=delta;}
                            lastX=cubX;lastY=cubY;
                        }
                        log.WriteLine("{0},{1},{2},{3},{4:f2},{5:f2},{6},{7},{8}",myth,trick,cursor.X,cursor.Y,worst,travel,over,lost,starts);
                    }
                }
                if(daily&&k%10==0)log.Flush();
            }
        }
        CardCloset.Live=live;
        Console.WriteLine(frames+" gesture frames near edges");
    }
    unsafe void PointerCoverage(CardBook book,string folder,bool companions=false){
        area=pocketArea=new Rectangle(0,0,1600,900);
        ready=true;dpi=1;
        var live=CardCloset.Live;CardCloset.Live=new CardCloset(null);
        guide.Policy=ClassicFollow.HideOnText;
        int blank=0,frames=0;
        using(var log=new StreamWriter(Path.Combine(folder,"coverage.csv"))){
            log.WriteLine("mode,myth,segment,frames,blank,opaqueAtPointer,clipped,worstFraction,solid,physical");
            for(int k=companions?1:0;k<=(companions?CardHome.Count+CardTide.Count:CardMyths.Count);k++){
                var kind=companions?(k<=CardHome.Count?RewardKind.Home:RewardKind.Tide):RewardKind.Myth;
                int number=kind==RewardKind.Tide?k-CardHome.Count:k;
                int myth=kind==RewardKind.Tide?100+number:number;
                int id=k==0?0:Rewards.BaseId(kind,number);
                if(k!=0)CardCloset.Live.Wear(book.Extra(kind,number).Make(712,100+myth,0));
                foreach(int mode in new[]{Partner.Classic,Partner.Smart}){
                    Role(id,1,mode);CreateSurface();
                    int over=0,lost=0,empty=0,solid=0,physical=0;
                    double worst=0;
                    for(int segment=0;segment<5;segment++){
                        int n=segment==4?120:56;
                        for(int i=0;i<n;i++){
                            int x=segment==1?3:segment==2?1597:785;
                            int y=segment==0?438:segment==3?898:1;
                            if(segment==4){x+=(int)(285*Math.Sin(i*.042));y=400+(int)(165*Math.Cos(i*.053));}
                            var f=new Input{pointer=new Point(x,y),dt=1.0/30,time=1+i/30.0,reset=i==0,demo=""};
                            var r=Render(f);frames++;
                            int outside=0,total=0;
                            bool opaque=false;
                            int* data=(int*)dibPixels;
                            for(int py=0;py<side;py++)
                            for(int px=0;px<side;px++){
                                if(((uint)data[py*side+px]>>24)<160)continue;
                                total++;
                                if(!area.Contains(r.origin.X+px,r.origin.Y+py)){
                                    outside++;
                                    if(((uint)data[py*side+px]>>24)>=240)opaque=true;
                                }
                            }
                            int col=x-r.origin.X,row=y-r.origin.Y;
                            if(col>=0&&row>=0&&row<side&&col<side&&((uint)data[row*side+col]>>24)>=160)over++;
                            if(total==0||guide.Alpha==0){blank++;empty++;}
                            if(opaque)solid++;
                            if(!area.Contains(model.MythLimits(kitten.x,kitten.y,scale*dpi,area.Size)))physical++;
                            if(outside>0){
                                lost++;double fraction=outside/(double)Math.Max(1,total);
                                if(fraction>worst){worst=fraction;bitmap.Save(Path.Combine(folder,"clip-"+mode+"-"+myth+"-"+segment+".png"));}
                            }
                        }
                        log.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7:f3},{8},{9}",mode,myth,segment,n,
                            empty,over,lost,worst,solid,physical);
                        over=lost=empty=solid=physical=0;worst=0;
                    }
                }
            }
        }
        CardCloset.Live=live;
        Expect(blank==0,frames+" corner, center and moving renders, blank "+blank);
    }
    void RenderScales(string folder,int id,PetLook expected){
        int rendered=0,blank=0,wrong=0;
        area=pocketArea=new Rectangle(0,0,1600,900);
        ready=true;
        foreach(int mode in new[]{Partner.Classic,Partner.Smart,Partner.Playful,0}){
            for(int size=0;size<3;size++){
                Role(id,size,mode);
                foreach(float monitorScale in new[]{1f,1.5f,2f}){
                    dpi=monitorScale;
                    CreateSurface();
                    float target=mode==Partner.Classic?DesktopRole.ClassicScale:DesktopRole.CatScale;
                    if(side!=Math.Min(960,(int)Math.Ceiling(216*target*dpi)))throw new InvalidDataException("surface dimensions");
                    for(int i=0;i<4;i++){
                        var f=new Input{pointer=new Point(677,412),dt=1.0/60,time=1+i/60.0,reset=i==0,demo=""};
                        Render(f);rendered++;
                        if(guide.Alpha==0||Coverage()<60)blank++;
                        if(!model.ReadTestLook().Equals(expected))wrong++;
                        if(i==0&&dpi==1)bitmap.Save(Path.Combine(folder,"mode"+mode+"-size"+size+".png"));
                    }
                }
            }
        }
        Expect(blank==0&&wrong==0,rendered+" startup DIBs from size, mode and DPI changes. Blank "+blank+", wrong look "+wrong);
        Role(id,1,Partner.Classic);dpi=1;CreateSurface();
        guide.Policy=ClassicFollow.HideOnText;
        int strikes=0,visible=0;
        for(int i=0;i<78;i++){
            var f=new Input{pointer=new Point(677,412),dt=1.0/60,time=8+i/60.0,reset=i==0,demo="",
                textPointer=i<24,raw=i==7||i==45?1:0};
            var p=Render(f);
            if(p.hit!=0)strikes++;
            if(i>=5&&i<24&&guide.Alpha!=0)visible++;
        }
        Expect(strikes==1&&visible==0&&guide.Alpha==255,"text guard hides and suppresses tap, then restores exactly one ordinary tap");
    }
}

internal sealed partial class Cat
{
    internal double StrikeDistance(double x,double y,int hit){
        V pad=hit==3?V.Mix(pawCenters[0],pawCenters[1],.5):pawCenters[hit==2?1:0];
        return Math.Sqrt((x-pad.x)*(x-pad.x)+(y-pad.y)*(y-pad.y));
    }
    internal bool TallMask(){
        int d=radius+1;
        for(int x=d;x<w-d;x++)if(parts[w*d+x]!=0||parts[(h-1-d)*w+x]!=0)return true;
        for(int y=d;y<h-d;y++)if(parts[y*w+d]!=0||parts[(y+1)*w-d-1]!=0)return true;
        return false;
    }
    internal PetLook ReadTestLook(){return look;}
}

sealed partial class StudioWindow
{
    internal void OpenTestDraft(State state){BeginDraft(state);}
    // BeginTry normally resizes a visible Form. Exercise its renderer states
    // directly to avoid changing window layout or invoking system input.
    internal void FittingForTest(bool value){Trying=value;Outfits.Fitting=value?looks:null;}
    internal void RoleForTest(int id,int size,int spot){
        Dispatch("family",Partner.Cat);Dispatch("role",id);
        Dispatch("size",size);Dispatch("spot",spot);Dispatch("apply",0);
    }
    internal PetLook EditForTest(){
        int id=Selection.Id;
        Dispatch("lookTab",1);Dispatch("lookPart",0);Dispatch("lookPaint",14);
        Dispatch("lookTab",2);Dispatch("lookHat",2);
        Dispatch("lookUndo",0);Dispatch("lookRedo",0);
        Dispatch("apply",0);
        return looks[id];
    }
}

internal sealed partial class CardRoom
{
    internal void ObserveAudio(int volume,Action cue){
        if(level!=volume)throw new InvalidOperationException("Unexpected album volume: "+level);
        play=delegate{cue();};
    }
    internal void TryPaper(){Sound(CardCue.Fan);}
    internal bool RefusedBusy(){return Choice==null&&notice.Contains("占用");}
    internal void WelcomeChoice(){
        Do("open");
        for(int i=0;i<5;i++){Do("flip"+i);Advance(now+.11);}
        Do("flip4");Do("choose");
    }
    internal void DressChoice(){
        Do("tab3");Do("slot0");Do("wear1");Do("slot3");Do("wear8");Do("apply");
    }
    internal void Pick(PetCard item){Inspect(item);Do("choose");}
}
#endif
