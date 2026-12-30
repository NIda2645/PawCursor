using System;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;
using Pocket;

internal static class CardChecks
{
    internal static void Assert(bool check,string message){if(!check)throw new Exception("Card check failed: "+message);}
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();
            MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dest=args.Length==0?Path.Combine(root,"screens"):Path.GetFullPath(args[0]);
            string scratch=Path.Combine(dest,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(scratch);
            Outfits.Load(scratch);
            CardCloset.Live=new CardCloset(scratch);
            if(args.Length>1 && (args[1]=="--demo"||args[1]=="--aurora")){
                using(var demo=new CardRoom(new CardBook(scratch,new Random(433)),false,35))
                    demo.Record(dest,args.Length>2&&args[2]=="--dry",args[1]=="--aurora");
                return 0;
            }
            var book=new CardBook(scratch,new Random(433));
            Console.WriteLine("Models "+Cat.CoatCount+"  plates "+book.Total);
            foreach(var set in book.Sets)Console.WriteLine(set.Name+" "+set.Pool.Count);
            var previous=(PetLook[])Outfits.Saved.Clone();
            InspectCatalog(book,dest);
            using(var card=new CardRoom(book,false,0,0,CardCloset.Live))card.Snapshots(dest);
            DesktopCat.CheckTransfer(book.Cards[4],dest);
            using(var studio=new StudioWindow()){
                using(var b=studio.Snapshot(new StudioWindow.State{Book=new Roster(),Dpi=1,Lang=0,ArtReady=true},0,false))
                    b.Save(Path.Combine(dest,"07-studio.png"),System.Drawing.Imaging.ImageFormat.Png);
                var pick=book.Cards[4];
                Assert(studio.WearCard(pick,null),"wear");
                Outfits.Load(scratch);
                CardCloset.Live=new CardCloset(scratch);
                Assert(CardCloset.Display(pick.Id,Outfits.Saved[pick.Id]).Pack()==pick.Outfit,"myth saved");
                Assert(CardCloset.Live.Current(book,pick.Id).Number==5,"correct starred card restored");
            }
            Archive(book,scratch,dest);
            Interruption(Path.Combine(scratch,"resume"));
            Migrate(Path.Combine(scratch,"v1"));
            CheckSound(Path.Combine(scratch,"sound"));
            foreach(bool quiet in new[]{false,true})for(int theme=0;theme<4;theme++){
                string run=Path.Combine(scratch,"opening-"+theme+"-"+quiet);
                using(var ui=new CardRoom(new CardBook(run,new Random(294)),quiet,35))
                    ui.EarlyChoices(dest,theme);
            }
            Console.WriteLine("4 themes, both motion settings, tear continuation, buffered numbered flips, cancellation, focus and batch reveal OK");
            for(int i=0;i<previous.Length;i++)Assert(previous[i].Equals(Outfits.Saved[i]),"changed default look "+i);
            Console.WriteLine("Card checks OK");
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void CheckSound(string path){
        int total=0;
        var seen=new HashSet<string>();
        foreach(CardCue cue in Enum.GetValues(typeof(CardCue))){
            var clip=PackSounds.Clip(cue,100);
            var soft=PackSounds.Clip(cue,35);
            int peak=0;
            for(int k=44;k<clip.Length;k+=2){
                int n=BitConverter.ToInt16(clip,k);
                Assert(BitConverter.ToInt16(soft,k)==n*35/100,"volume "+cue);
                peak=Math.Max(peak,Math.Abs(n));
            }
            Assert(clip.Length>4000 && peak>2500 && peak<28000,"level "+cue);
            Assert(BitConverter.ToInt16(clip,44)==0 && BitConverter.ToInt16(clip,clip.Length-2)==0,"fade "+cue);
            Assert(seen.Add(Convert.ToBase64String(clip)),"duplicate sound "+cue);total+=clip.Length;
        }
        var reveals=new HashSet<CardCue>();
        for(int edition=1;edition<=5;edition++){
            var highlight=PackSounds.Reveal(edition);
            Assert(PackSounds.Channel(highlight)==1 && reveals.Add(highlight),"unique highlight "+edition);
        }
        var album=new CardBook(path,new Random(433));
        using(var ui=new CardRoom(album,false,35))ui.AudioCheck();
        Console.WriteLine("Verified "+seen.Count+" embedded sounds, "+total+" bytes, volume, start/end, reveal sync, silence");
    }
    static void InspectCatalog(CardBook book,string folder){
        int[] tiers=new int[6];
        var unique=new HashSet<string>();var models=new HashSet<int>();
        var kinds=new Dictionary<RewardKind,int>();
        var summary=new System.Text.StringBuilder("id\tkind\tname\ttier\tsource\n");
        foreach(var e in book.Entries){
            var c=e.Sample();
            Assert(unique.Add(e.Plate)&&e.Title.Length>0,"unique plate "+e.Plate);
            tiers[c.Edition]++;
            if(!kinds.ContainsKey(c.Kind))kinds.Add(c.Kind,0);
            kinds[c.Kind]++;
            PetLook v;
            Assert(c.Id>=0&&c.Trial&&c.Resolve(out v),"resolve "+e.Plate);
            if(!e.Global)Assert(e.Edition==0,"non-blue existing model");
            if(c.IsMount){
                c.Resolve(out v);
                Assert(v.Print!=PrintType.WhiteHeart,"heart must be optional");
                if(c.Kind==RewardKind.Pet&&c.Style==0)models.Add(c.Id);
                if(c.Kind==RewardKind.Myth)Assert(v.Myth==c.Style&&v.Myth>0,"myth look");
            }
            if(c.IsItem){
                var look=Rewards.Model(c.Kind,c.Style,c.Id);
                Assert(Rewards.Supports(c.Kind,c.Style,c.Id,look),"missing item preview "+e.Plate);
                Rewards.Wear(ref look,c.Kind,c.Style);
                Assert(Rewards.Wearing(look,c.Kind)==c.Style&&PetLook.Read(c.Id,look.Pack(),out v)&&look.Equals(v),"roundtrip "+e.Plate);
                Rewards.Wear(ref look,c.Kind,0);Assert(Rewards.Wearing(look,c.Kind)==0,"remove "+e.Plate);
            }
            summary.AppendLine(e.Plate+"\t"+c.Category+"\t"+c.Title+"\t"+c.Finish+"\t"+(e.Global?"所有主题":book.Sets[e.Series].Name));
        }
        File.WriteAllText(Path.Combine(folder,"catalogue.tsv"),summary.ToString(),System.Text.Encoding.UTF8);
        Assert(models.Count==Cat.CoatCount&&kinds[RewardKind.Figure]==Shelf.Count-2,"all original companions");
        for(int i=0;i<Cat.CoatCount;i++){
            foreach(var print in AnimalBook.Patterns(i))if(print!=PrintType.Natural){
                var e=book.Extra(RewardKind.Coat,100+(int)print);
                Assert(e!=null&&e.Edition==0,"all original prints");
            }
            for(int n=1;n<=2;n++)if(GroveCoat.Get(AnimalBook.Get(i),n)!=null){
                int id=i,style=n;
                Assert(book.Entries.Exists(e=>e.Kind==RewardKind.Pet&&e.Id==id&&e.Style==style),"all original variants");
            }
        }
        foreach(int count in tiers)Assert(count>0,"missing tier");
        Console.WriteLine("Six grades "+string.Join("/",tiers));
        foreach(var pair in kinds)Console.WriteLine("  "+pair.Key+" "+pair.Value);
    }
    static string Enc(string v){return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(v));}
    static void Migrate(string folder){
        Directory.CreateDirectory(folder);
        string old=Path.Combine(folder,"album.v1");
        var lines=new List<string>{"PC01|21|1|5"};
        var first=new List<string>();
        for(int i=0;i<5;i++){
            int id=i==4?Cat.Cameo:i;
            var look=i==4?CardBook.Snow(1):PetLook.Original(id);
            look.Mark=(byte)(31+i);look[3]=Color.FromArgb(255,223-i,211,36+i).ToArgb();
            first.Add(look.Pack());
            lines.Add("0|"+(432+i)+"|"+(i==4?2:i%2)+"|"+(i==4?3:0)+"|"+(i==4?1:0)+
                "|20261225|"+Enc("#"+id)+"|"+Enc("原卡 "+i)+"|"+Enc(look.Pack())+"|"+Enc(i==4?"老朋友":""));
        }
        File.WriteAllLines(old,lines);
        string source=File.ReadAllText(old);
        var book=new CardBook(folder,new Random(2));
        Assert(book.Mask==21&&book.Seen==3&&book.Silent&&!book.WelcomeDone,"v1 mask");
        for(int i=0;i<5;i++)Assert(book.Cards[i].Edition==0&&book.Cards[i].Outfit==first[i],"never reroll a v1 look");
        var recovered=new CardBook(folder,new Random(2));
        Assert(recovered.Current(4).Nick=="老朋友"&&recovered.Current(4).Pinned&&recovered.Current(4).Legacy==2,"old signature");
        recovered.Flip(1);recovered.Flip(3);recovered.Collect();
        Assert(recovered.Tear(0)&&recovered.Current(4).Kind==RewardKind.Myth,"exactly one v2 starter");
        Assert(File.ReadAllText(old)==source,"old copy unchanged");
        Console.WriteLine("v1 migration incl. individual pigments, nickname, legacy signature, favorites, mute and 3/5 pending OK");
    }
    static void Archive(CardBook source,string path,string dest){
        var book=new CardBook(path,new Random(154));
        Assert(book.Seen==5&&!book.Pending&&book.Cards[4].Pinned&&book.WelcomeDone,"saved starter");
        var numbers=new HashSet<int>();
        int count=0;
        for(int k=0;k<4;k++){
            int rounds=0;
            while(book.Progress(k)<book.Sets[k].Pool.Count||rounds<5){
                int before=book.Progress(k);
                Assert(book.Tear(k)&&!book.Tear(k),"only one pending pack");
                var plates=new HashSet<string>();
                int basic=0,best=0;
                for(int n=0;n<5;n++){
                    var c=book.Current(n);
                    Assert(plates.Add(c.Plate),"duplicate in pack");
                    Assert(book.Flip(n)&&!book.Flip(n),"no double claim");
                    Assert(numbers.Add(c.Number),"serial");
                    Assert(c.Series==k,"theme");
                    best=Math.Max(best,c.Edition);
                    if(c.Kind==RewardKind.Pet||c.IsFigure)basic++;
                    PetLook look;
                    Assert(c.Resolve(out look),"lost "+c.Title);
                    if(c.IsMount)Assert(look.Pack()==c.Outfit&&(look.Mark-1)%6==c.Mood,"unmodified individual");
                }
                Assert(best>=1&&basic==2,"guarantee and theme count");
                book.Collect();count++;
                Assert(book.Progress(k)>before||before==book.Sets[k].Pool.Count,"unseen until theme complete");
                Assert(++rounds<=book.Sets[k].Pool.Count,"eventual collection");
            }
        }
        var loaded=new CardBook(path,new Random(173));
        Assert(loaded.Cards.Count==book.Cards.Count&&loaded.Known.Count==book.Known.Count,"full persistence");
        Console.WriteLine(count+" random packs checked, "+loaded.Cards.Count+" cards, "+loaded.Known.Count+" unique");
        using(var room=new CardRoom(loaded,true,0,0,CardCloset.Live))room.Full(dest);
        var catalog=PawCatalog.Current;
        var external=loaded.Cards.Find(c=>c.IsMount&&c.Id>=PawCatalog.BuiltInCount);
        var reordered=new List<CompanionPack>(catalog.Extras);
        reordered.Reverse();
        try{
            PawCatalog.Publish(new PawCatalog.Snapshot(reordered,0,null));
            PetLook v;
            Assert(external.Resolve(out v)&&PawCatalog.KeyFor(external.Id)==external.Key,"stable pack key");
            PawCatalog.Publish(new PawCatalog.Snapshot(new CompanionPack[0],0,null));
            Assert(!external.Resolve(out v),"unavailable model cannot borrow another appearance");
        }finally{PawCatalog.Publish(catalog);}
        Assert(external.Id>=0,"restored model");
        Console.WriteLine("Reordered, absent and restored pack OK");
    }
    static void Interruption(string path){
        var book=new CardBook(path,new Random(3));
        Assert(book.Tear(1)&&book.Flip(4)&&book.Flip(2),"partial pack");
        var c=book.Current(4);
        book.Edit(c,true,"  云朵  ");
        book.Sound();
        var resume=new CardBook(path,new Random(1));
        Assert(resume.Current(4).Nick=="云朵" && resume.Current(4).Pinned && resume.Silent,"metadata");
        Assert(resume.Mask==20 && resume.Seen==2 && resume.Current(4).Outfit==c.Outfit && !resume.Tear(2),"preserved pending pack");
        resume.Collect();
        Assert(resume.Pending,"can't skip hidden cards");
        for(int i=0;i<5;i++)resume.Flip(i);
        var ready=new CardBook(path,new Random(2));
        Assert(ready.Complete && ready.Seen==5,"all exposed");
        ready.Collect();
        File.WriteAllText(Path.Combine(path,"album.v2"),"cut");
        var backup=new CardBook(path,new Random(3));
        Assert(backup.Recovered && backup.Seen==5 && backup.Current(4).Pinned,"backup recovery");
        string fail=Path.Combine(path,"blocked");
        File.WriteAllText(fail,"blocked");
        var blocked=new CardBook(fail,new Random());
        try{blocked.Tear(0);throw new Exception("Expected failure");}catch(IOException){}
        Assert(!blocked.Pending&&blocked.Cards.Count==0&&!blocked.WelcomeDone,"rollback write failures");
        Console.WriteLine("Resume, pin, rename, mute, recovery, rollback OK");
    }
}

partial class DesktopCat
{
    internal static void CheckTransfer(PetCard card,string folder){
        using(var app=new DesktopCat(null,null,true)){
#if PAW_RELEASE_CHANNEL
            const string profile="PawCursorFusion";
#else
            const string profile="PawCursor-CardLab";
#endif
            CardChecks.Assert(Path.GetFileName(Path.GetDirectoryName(app.config))==profile&&app.test,"test mode and edition profile");
            app.roster.Slots[0].Size=2;app.roster.Slots[0].Spot=Partner.Classic;
            app.studio.BeginCardCheck(app.roster);
            CardChecks.Assert(app.studio.WearCard(card,null),"wear selection");
            app.ChooseFromAlbum(card);
            var role=app.roster.Current;
            CardChecks.Assert(role.Id==card.Id && role.Kind==0 && role.Size==2 && role.Spot==Partner.Classic,"transfer to desktop");
            using(var model=new Cat(2))
            using(var frame=new Bitmap(384,350)){
                using(var g=Graphics.FromImage(frame)){
                    PenKit.Quality(g);g.TranslateTransform(192,281);g.ScaleTransform(2.7f,2.7f);
                    model.Preview=CardCloset.Display(role.Id,Outfits.Saved[role.Id]);
                    CardChecks.Assert(model.Preview.Value.Myth==1,"live myth costume");
                    model.Draw(g,role.Id,Moves.Sit(.38,false),.38);
                }
                frame.Save(Path.Combine(folder,"10-live.png"),System.Drawing.Imaging.ImageFormat.Png);
            }
            Console.WriteLine("DesktopCat selected #"+role.Id+" and kept size and follow mode");
        }
    }
}
sealed partial class StudioWindow
{
    internal void BeginCardCheck(Roster roster){
        BeginDraft(new State{Book=roster,ArtReady=true,Dpi=1});
    }
}
internal sealed partial class CardRoom
{
    internal void EarlyChoices(string dest,int theme){
        var cues=new List<CardCue>();play=cues.Add;
        Advance(2);Do("set"+theme);
        using(var bitmap=new Bitmap(W,H))
        using(var g=Graphics.FromImage(bitmap)){
            PaintRoom(g,1);
            if(theme%2==0){
                int x=57+theme*251;
                var start=new MouseEventArgs(MouseButtons.Left,1,x,220,0);
                var end=new MouseEventArgs(MouseButtons.Left,1,x+152,220,0);
                OnMouseDown(start);OnMouseMove(end);OnMouseUp(end);
                CardChecks.Assert(openingRip>.65&&openingRip<.8&&tear==0,"partial seal retained");
            }else Do("open");
            CardChecks.Assert(openingWelcome&&book.Pending&&book.Current(0).Series==theme,"starter wrapper");
            double tearAt=now;
            if(!reduce)for(int k=0;k<=8;k++){
                Advance(tearAt+k*.04);PaintRoom(g,1);
                if(k==4)bitmap.Save(Path.Combine(dest,"opening-"+theme+".png"),ImageFormat.Png);
                CardChecks.Assert(!hits.Exists(h=>h.Value=="open"||h.Value=="seal"),"no reopening in transition");
            }
            var m=new Message();
            if(!reduce){
                Advance(tearAt+.44);
                ProcessCmdKey(ref m,Keys.D5);
                CardChecks.Assert(queuedTurn=="flip4"&&book.Shown==0,"early choice held");
                CancelTear();Advance(tearAt+.56);
                CardChecks.Assert(queuedTurn==null&&book.Shown==0,"deactivation drops early choice");
            }
            ProcessCmdKey(ref m,Keys.D3);
            if(!reduce)Advance(tearAt+1.01);
            CardChecks.Assert(book.Shown==1&&book.IsOpen(2)&&flip==2,"numbered choice");
            Do("flip2");CardChecks.Assert(queuedTurn==null,"same card double click");
            for(int i=0;i<16;i++)ProcessCmdKey(ref m,Keys.Space);
            CardChecks.Assert(queuedTurn=="next"&&book.Shown==1,"one turn buffer");
            Advance(now+.85);
            CardChecks.Assert(book.Shown==2&&book.IsOpen(0)&&flip==0,"one turn consumed");
            Do("flip4");Do("tab1");Advance(now+2.5);
            CardChecks.Assert(queuedTurn==null&&book.Shown==2&&flip<0,"no delayed reveal after tab switch");
            Do("tab0");Do("flip4");Do("all");
            for(int i=0;i<15;i++)Advance(now+.54);
            CardChecks.Assert(book.Complete&&book.Seen==5&&!automatic&&queuedTurn==null,"batch reveal");
            CardChecks.Assert(cues.FindAll(c=>c==CardCue.Tear).Count==1,"one tear");
            Do("again");Do("open");CardChecks.Assert(!openingWelcome&&book.Pending,"normal wrapper");
            Do("all");for(int i=0;i<17;i++)Advance(now+.54);
            CardChecks.Assert(book.Complete&&book.Cards.Count==10,"all during deal");
        }
    }
    internal void AudioCheck(){
        var played=new List<CardCue>();
        play=played.Add;
        Advance(2);Do("open");
        Advance(2.29);CardChecks.Assert(played.Count==1 && played[0]==CardCue.Tear,"tear");
        Advance(2.34);CardChecks.Assert(played.Count==2 && played[1]==CardCue.Fan,"fan");
        Advance(3.1);
        var variants=new HashSet<CardCue>();
        for(int i=0;i<5;i++){
            played.Clear();Do("next");
            CardChecks.Assert(played.Count==1 && variants.Add(played[0]),"independent turns");
            Advance(flipped+Duration*.43);
            CardChecks.Assert(played.Count==1,"no early shimmer");
            Advance(flipped+Duration*.55);
            CardChecks.Assert(played.Count==(book.Current(i).Edition>0?2:1),"foil sync");
            if(book.Current(i).Edition>0)CardChecks.Assert(played[1]==PackSounds.Reveal(book.Current(i).Edition)
                && PackSounds.Channel(played[1])!=PackSounds.Channel(played[0]),"matching reveal "+i);
            Advance(flipped+.8);
        }
        Do("sound");played.Clear();Do("again");Do("open");Advance(now+.36);Advance(now+1);
        Do("all");for(int i=0;i<10;i++)Advance(now+.95);
        CardChecks.Assert(played.Count==0 && book.Complete,"mute survives next pack");
    }
    void Snap(string dest,string name,double time){
        Advance(time);
        using(var b=new Bitmap(W,H)){
            using(var g=Graphics.FromImage(b))PaintRoom(g,1);
            b.Save(Path.Combine(dest,name+".png"),System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    internal void Snapshots(string dest){
        Snap(dest,"00-delivery",.72);
        Snap(dest,"01-pack",1.72);
        Do("open");Snap(dest,"02-backs",2.92);
        for(int i=0;i<5;i++){Do("next");Advance(now+.85);}
        Snap(dest,"03-cards",now+.15);
        Do("flip4");Snap(dest,"04-rabbit",now+.84);
        Do("pin");Do("back");Do("flip2");
        Snap(dest,"05-trail",now+1.16);
        Do("try");Snap(dest,"06-fire",now+1.23);
        Do("slot0");Do("wear1");Do("slot2");Do("wear1");
        Snap(dest,"08-outfit",now+.37);
        CardChecks.Assert(Ready&&draft.CardHead==1&&draft.CardCoat==1&&draft.CardTrail==8,"three items on black cat");
        Do("slot5");Do("wear10");Snap(dest,"09-stargazer",now+1.63);
        CardChecks.Assert(!Ready&&draft.CardTrick==10,"try before unlock");
        Do("apply");CardChecks.Assert(Choice==null,"no grant for trials");
        Do("off");CardChecks.Assert(Ready&&draft.CardHead==1&&draft.CardTrail==8,"remove just one");
        Do("picker");Snap(dest,"11-picker",now+3.5);
        Do("cancelPick");
        Do("tab0");Do("collect");Snap(dest,"12-album",now+.4);
        Do("tab2");Do("set7");Snap(dest,"13-myths",now+.6);
        Do("item4");Do("choose");
        CardChecks.Assert(selected.Trial&&Choice==null,"locked myth details");
        Do("try");CardChecks.Assert(target.Trial&&!Ready,"locked myth restyling");
        Do("tab2");Do("grade5");Snap(dest,"14-aurora",now+.7);
        Do("reset");Do("set4");Snap(dest,"15-tracks",now+.8);
        Do("set3");Snap(dest,"16-wear",now+.6);
        Do("set6");Snap(dest,"17-tricks",now+.8);
        Do("set5");Snap(dest,"18-flairs",now+.8);
        Do("tab0");Do("set3");Snap(dest,"19-party",now+.9);
    }
    internal void Full(string dest){
        Do("tab1");Do("stars");CardChecks.Assert(items.Count==1,"pinned only");
        Do("item0");Do("rename");input.Text="云朵";Do("save");Do("back");
        Do("tab2");
        using(var b=new Bitmap(W,H))
        using(var g=Graphics.FromImage(b)){
            int visits=0;
            while(true){
                PaintRoom(g,1);
                visits+=Math.Min(12,plates.Count-page*12);
                CardChecks.Assert(faces.Count<=32,"bounded artwork cache");
                if(page+1>=Pages)break;
                Do("more");
            }
            CardChecks.Assert(visits==book.Total,"every card rendered");
            Console.WriteLine("Guide rendered "+visits+" cards");
            for(int i=0;i<6;i++){
                Do("reset");Do("grade"+i);PaintRoom(g,1);
                CardChecks.Assert(plates.Count>0&&!plates.Exists(e=>e.Edition!=i),"grade filter");
            }
            Do("reset");Do("set7");CardChecks.Assert(plates.Count==CardMyths.Count,"all myth cards");
            Do("tab1");Do("set3");
            var compact=new HashSet<string>();
            foreach(var c in items)CardChecks.Assert(compact.Add(c.Plate),"no duplicate gear clutter");
            Do("tab3");Do("stock");
            Do("slot0");Do("wear1");Do("slot2");Do("wear1");Do("slot3");Do("wear8");
            CardChecks.Assert(Ready,"all owned");
            var sibling=PetCard.Native(0);
            var active=sibling.Clothed(draft);
            closet.Wear(active);
            CardChecks.Assert(CardCloset.Display(0,Outfits.Saved[0]).CardTrail==8,"worn trail");
            Do("slot3");Do("off");CardChecks.Assert(draft.CardTrail==0&&draft.CardCoat==1,"only trail removed");
            Do("undo");CardChecks.Assert(draft.CardTrail==8,"undo");
            Do("clear");CardChecks.Assert(draft.Equals(Outfits.Saved[0]),"clear to original");
            Do("tab0");PaintRoom(g,1);
        }
        OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,52,220,0));
        OnMouseMove(new MouseEventArgs(MouseButtons.Left,1,232,220,0));
        OnMouseUp(new MouseEventArgs(MouseButtons.Left,1,232,220,0));
        CardChecks.Assert(book.Pending,"seal gesture");
        Do("all");for(int i=0;i<8;i++)Advance(now+.8);
        CardChecks.Assert(book.Complete,"auto reveal");
        int basic=0;while(basic<5&&!book.Current(basic).IsMount)basic++;
        Do("flip"+basic);Do("choose");
        CardChecks.Assert(Choice!=null&&!book.Pending,"choice from deal");
    }
    // Deterministic input replay on the very same form. Neither the system
    // pointer nor live settings and speakers are touched when recording.
    // Film an earned wish, with normal pack generation. Rehearse the
    // seeded sequence in a different, empty book so the recording can
    // start after the uninteresting packs, with the right flip order.
    void PlanAurora(string dest,List<int> schedule,List<string> events){
        int batch=0,hit=-1;
        series=2;
        var wish=book.Extra(RewardKind.Myth,CardMyths.CloudWhale);
        string rehearsal=Path.Combine(dest,"rehearsal-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(rehearsal);
        var probe=new CardBook(rehearsal,new Random(433));
        probe.Want(wish.Plate);
        while(batch<300){
            CardChecks.Assert(probe.Tear(series),"rehearsal pack");
            for(int i=0;i<5;i++)if(probe.Current(i).Plate==wish.Plate)hit=i;
            if(hit>=0)break;
            CardChecks.Assert(book.Tear(series),"prior pack");
            for(int i=0;i<5;i++){
                CardChecks.Assert(book.Current(i).Plate==probe.Current(i).Plate,"unchanged earlier roll");
                probe.Flip(i);book.Flip(i);
            }
            probe.Collect();book.Collect();batch++;
        }
        CardChecks.Assert(hit>=0&&wish.Edition==5,"natural aurora roll");
        Console.WriteLine("First eligible pack {0}, card {1}",batch+1,hit+1);
        StartPage(Guide);filter=7;grade=5;Reindex();
        int cell=plates.FindIndex(e=>e.Plate==wish.Plate);
        CardChecks.Assert(cell>=0,"find wish in guide");
        page=cell/12;
        schedule.AddRange(new[]{62,110,159,214,255,284,314,345,388,456,491,530,565,606,651,697,733,772,819,884,925});
        events.AddRange(new[]{"item"+(cell%12),"wish","find","open"});
        for(int i=0;i<5;i++)if(i!=hit)events.Add("flip"+i);
        int head=0;
        for(int i=0;i<5;i++)if(probe.Current(i).Kind==RewardKind.Head)head=probe.Current(i).Style;
        CardChecks.Assert(head>0,"a wearable in this same pack");
        events.AddRange(new[]{"flip"+hit,"flip"+hit,"pin","turn","turn","camera","photo1","back","try","wear"+head,"walk","keep","apply"});
    }
    internal void Record(string dest,bool dryRun,bool rare=false){
        string dir=Path.Combine(dest,"frames");
        Directory.CreateDirectory(dir);
        const int fps=30,hz=PackSounds.Rate;
        int frames=rare?951:1412;
        var pcm=new[]{new short[hz*frames/fps],new short[hz*frames/fps]};
        var ends=new int[2];
        play=delegate(CardCue cue){
            var wave=PackSounds.Clip(cue,level);
            int head=(int)Math.Round(now*hz),index=PackSounds.Channel(cue);
            var track=pcm[index];
            if(ends[index]>head)Array.Clear(track,head,ends[index]-head);
            for(int j=44;j<wave.Length && head<track.Length;j+=2)track[head++]=BitConverter.ToInt16(wave,j);
            ends[index]=head;
        };
        // Times are frame numbers at 30 fps. Resolve targets from the live UI
        // on approach and check the actual hit before pressing, not a script
        // that silently selects cards while the pointer is somewhere else.
        int[] at={60,77,117,143,172,208,246,302,338,369,408,432,458,489,521,557,590,624,659,689,715,740,762,820,849,879,916,946,971,1002,1047,1074};
        string[] ops={"seal","drag","flip0","flip1","flip2","flip3","flip4","flip4","pin","camera","back","back","collect",
            "tab2","set8","set7","more","item0","wish","back","tab3","looks","lookNo0","walk","chapter8","lookNo49",
            "walk","chapter9","lookNo56","camera","back","keep"};
        var schedule=new List<int>(at);
        var events=new List<string>(ops);
        schedule.AddRange(new[]{1100,1133,1168,1202,1228,1252,1276,1297,1325,1351,1386});
        events.AddRange(new[]{"myLooks","needList","wantNo0","shelfBack","toWardrobe",
            "looks","chapter0","lookNo0","keep","myLooks","apply"});
        if(rare){schedule.Clear();events.Clear();PlanAurora(dest,schedule,events);}
        CardChecks.Assert(events.Count==schedule.Count,"cue count");
        const float scale=1.5f;
        int key=0,x=814,y=524,fromX=x,fromY=y,toX=x,toY=y,lastTap=-20;
        int start=0,tapX=0,tapY=0;
        bool moving=false;
        using(var image=new Bitmap((int)(W*scale),(int)(H*scale))){
            for(int f=0;f<frames;f++){
                Advance(f/(double)fps);
                if(key<events.Count){
                    string op=events[key];int end=schedule[key];
                    if(!moving&&end-f<=(key==0?13:key==1?15:Math.Min(14,end-schedule[key-1]-5))){
                        moving=true;start=f;fromX=x;fromY=y;
                        if(op=="seal"){toX=53;toY=220;}
                        else if(op=="drag"){toX=268;toY=220;}
                        else{
                            var r=hits.FindLast(h=>h.Value==op).Key;
                            CardChecks.Assert(!r.IsEmpty,"no UI target "+op+" at "+f);
                            toX=(int)(r.Left+r.Width*.51);toY=(int)(r.Top+r.Height*.57);
                        }
                    }
                    if(moving){
                        double u=Ease.Smooth((f-start)/(double)Math.Max(1,end-start));
                        double arc=Math.Min(20,Math.Abs(toX-fromX)*.041)*Math.Sin(Math.PI*u);
                        x=(int)Math.Round(fromX+(toX-fromX)*u);
                        y=(int)Math.Round(fromY+(toY-fromY)*u+(key==1?-arc*.31:arc));
                    }
                    var evt=new MouseEventArgs(MouseButtons.Left,1,x,y,0);
                    if(f>=47)OnMouseMove(evt);
                    if(f==end){
                        CardChecks.Assert(op=="drag"||Hit(x,y)==op,"hit "+op+" resolved to "+Hit(x,y)+" on "+f);
                        if(op!="drag")OnMouseDown(evt);
                        if(op!="seal")OnMouseUp(evt);
                        if(op=="drag"||op=="open")CardChecks.Assert(book.Pending,"tear not completed");
                        if(rare&&(op=="camera"||op=="photo1")){
                            CardChecks.Assert(proof!=null&&book.Granted==selected.Plate,"wish granted and printable");
                            proof.Save(Path.Combine(dest,PhotoName()),ImageFormat.Png);
                        }
                        tapX=x;tapY=y;lastTap=f;
                        moving=false;key++;
                    }
                }
                using(var g=Graphics.FromImage(image)){
                    PaintRoom(g,scale);
                    if(f>=47&&Choice==null){
                        int dt=f-lastTap;
                        if(dt<10){
                            float r=9+dt*2.5f;
                            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                            using(var pen=new Pen(Color.FromArgb(224-22*dt,247,100,48),3))
                                g.DrawEllipse(pen,tapX*scale-r,tapY*scale-r,2*r,2*r);
                        }
                        Cursors.Arrow.DrawStretched(g,new Rectangle((int)(x*scale),(int)(y*scale),38,38));
                    }
                }
                if(!dryRun||f%30==0)image.Save(Path.Combine(dir,f.ToString("0000")+".png"),ImageFormat.Png);
            }
        }
        CardChecks.Assert(key==events.Count&&Choice!=null&&!book.Pending&&tab==Dress,"recorded journey");
        PetLook ready;CardChecks.Assert(Choice.Resolve(out ready),"final outfit");
        if(rare){
            CardChecks.Assert(ready.Myth==CardMyths.CloudWhale&&ready.CardHead!=0&&Choice.Edition==5&&book.Wish==null&&
                book.Owned(Choice.Plate).Pinned&&savedLooks.Items.Count==1,"earned and saved aurora");
        }else{
            CardChecks.Assert(Choice.Id==0&&book.Wish!=null&&book.Seen==5&&book.Cards[4].Pinned&&
                savedLooks.Items.Count==2&&ready.CardTrail==8&&ready.CardHead==1&&ready.CardCoat==1,"starter outfit");
        }
        using(var stream=File.Create(Path.Combine(dest,"opening.pcm")))
        using(var w=new BinaryWriter(stream))for(int i=0;i<pcm[0].Length;i++){
            int n=pcm[0][i]+pcm[1][i];
            CardChecks.Assert(n>=short.MinValue && n<=short.MaxValue,"recording clipped");
            w.Write((short)n);
        }
        Console.WriteLine("Recorded {0} frames with {1} UI interactions, {2} Hz",frames,key,hz);
    }
}
