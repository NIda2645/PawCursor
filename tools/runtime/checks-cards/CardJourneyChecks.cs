#if PAW_CARD_LAB
using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Pocket;

// Exercise actual album persistence and room/studio event handlers. Never
// attach to the running desktop, start an updater or use a real profile.
internal static class CardJourneyChecks
{
    internal static void Check(bool ok,string step){if(!ok)throw new InvalidOperationException(step);}
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();
            MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dest=args.Length>0?Path.GetFullPath(args[0]):Path.Combine(root,"journey");
            string folder=Path.Combine(dest,"session-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            Outfits.Load(folder);CardCloset.Live=new CardCloset(folder);
            var scratch=Path.Combine(folder,"room");
            var book=new CardBook(scratch,new Random(921));
            using(var room=new CardRoom(book,false,0,0,CardCloset.Live))room.Journey(dest,scratch);
            var fitting=new CardBook(Path.Combine(folder,"fitting"),new Random(707));
            using(var room=new CardRoom(fitting,false,0,0,CardCloset.Live))room.FittingJourney(dest);
            var full=Collect(folder);
            TryIndividuals(full,folder,dest);
            using(var room=new CardRoom(full,false,0,0,CardCloset.Live))room.Recipes(dest);
            Churn(full,args.Length>1?Math.Max(5,int.Parse(args[1])):8);
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static CardBook Collect(string folder){
        var watch=Stopwatch.StartNew();
        var rng=new Random(941);
        var b=new CardBook(folder,rng);
        var remaining=new HashSet<string>();
        foreach(var e in b.Entries)Check(remaining.Add(e.Plate),"ambiguous entry "+e.Plate);
        int packs=0,max=0;
        // All releases must be obtainable by natural draws alone; a wish
        // may speed this up but cannot manufacture an otherwise locked card.
        while(remaining.Count>0&&packs<2300){
            int set=packs%b.Sets.Length;
            bool fresh=b.Progress(set)<b.Sets[set].Pool.Count;
            int seen=b.Seen;
            var ids=new HashSet<string>();
            Check(b.Tear(set)&&!b.Tear(set)&&b.Seen==seen,"tear and resume");
            int best=0,global=0,found=0;
            for(int i=0;i<5;i++){
                var c=b.Current((i+2)%5);
                Check(ids.Add(c.Plate)&&c.Series==set&&c.Number==seen+1+(i+2)%5,"draw invariant");
                if(c.Global)global++;else if(c.First)found++;
                best=Math.Max(c.Edition,best);
                Check(c.First==remaining.Remove(c.Plate),"wrong first flag "+c.Title);
                if(i==2&&packs%97==0){
                    b=new CardBook(folder,rng);
                    Check(b.Seen==seen+2&&b.Shown==2&&b.Current(4).Plate==c.Plate,"resume after 2 cards");
                }
                Check(b.Flip((i+2)%5)&&!b.Flip((i+2)%5),"cannot double flip");
            }
            Check((!fresh||found>0)&&best>0&&global==(packs==0?4:3),"draw guarantee "+packs);
            Check(b.Complete&&b.Seen==seen+5,"five revealed");
            b.Collect();packs++;
            if(remaining.Count==1)max++;
        }
        Check(remaining.Count==0,"unreachable plates "+string.Join(", ",remaining));
        b.Edit(b.Cards[0],true,"小松子");
        b=new CardBook(folder,rng);
        Check(b.Known.Count==b.Total&&b.Cards.Count==5*packs&&b.Cards[0].Name=="小松子"&&b.Cards[0].Pinned,"collected on disk");
        Console.WriteLine("{0} naturally collected in {1} packs ({2} waiting for last), {3} cards, {4:N1}s",b.Total,packs,max,b.Cards.Count,watch.Elapsed.TotalSeconds);
        return b;
    }
    static void TryIndividuals(CardBook b,string folder,string dest){
        var friends=new Dictionary<int,PetCard>();
        PetCard a=null,z=null;
        foreach(var c in b.Cards){
            if(c.Kind!=RewardKind.Home)continue;
            if(friends.TryGetValue(c.Id,out a)&&a.Style!=c.Style){z=c;break;}
            friends[c.Id]=c;
        }
        Check(a!=null&&z!=null,"two species using same base");
        var role=Partner.New(Partner.Cat,a.Id);
        b.Edit(a,true,"大福");b.Edit(z,true,"糯米");
        PetLook va,vz;Check(a.Resolve(out va),"A look");Check(z.Resolve(out vz),"B look");
        Rewards.Wear(ref va,RewardKind.Head,28);Rewards.Wear(ref vz,RewardKind.Neck,25);
        var closet=CardCloset.Live;
        closet.Wear(a.Clothed(va),true);
        Check(CardCloset.Name(role,"")=="大福"&&CardCloset.Display(a.Id,Outfits.Saved[a.Id]).Equals(va),"wear A");
        closet.Wear(z.Clothed(vz),true);
        Check(CardCloset.Name(role,"")=="糯米"&&CardCloset.PreviousName(role)=="大福","wear B");
        closet=CardCloset.Live=new CardCloset(folder);
        Check(closet.Swap(role)&&closet.Current(b,a.Id).Number==a.Number&&closet.Outfit(a).Equals(va),"restore A");
        b.Edit(a,true,"豆花");closet.Retitle(a);
        Check(closet.Swap(role)&&CardCloset.PreviousName(role)=="豆花","rename active");
        closet=CardCloset.Live=new CardCloset(folder);
        Check(CardCloset.Name(role,"")=="糯米"&&CardCloset.PreviousName(role)=="豆花","restart B");
        Check(closet.Outfit(a).Equals(va)&&closet.Outfit(z).Equals(vz),"separate wardrobes");
        using(var s=new StudioWindow())s.JourneyCompare(role,vz,dest);
        closet=CardCloset.Live=new CardCloset(folder);
        Check(CardCloset.Display(a.Id,Outfits.Saved[a.Id]).Equals(Outfits.Saved[a.Id]),"original persisted");
        Check(closet.Swap(role)&&CardCloset.Name(role,"")=="糯米","swap after reset");
        Console.WriteLine("Distinct wardrobe, names, preview/cancel/apply and same-rig restore: OK");
    }
    [DllImport("user32.dll")]
    static extern int GetGuiResources(IntPtr process,int kind);
    static void Churn(CardBook b,int loops){
        int g0=0,u0=0;long m0=0;
        using(var p=Process.GetCurrentProcess()){
            for(int i=0;i<=loops+2;i++){
                using(var room=new CardRoom(b,false,0,0,CardCloset.Live))room.BrowseCycle(i);
                Application.DoEvents();
                if(i!=2&&i!=loops+2)continue;
                GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
                p.Refresh();int g=GetGuiResources(p.Handle,0),u=GetGuiResources(p.Handle,1);
                long m=p.PrivateMemorySize64;
                if(i==2){g0=g;u0=u;m0=m;continue;}
                Console.WriteLine("After {0} full room cycles: GDI {1}->{2}, USER {3}->{4}, private bytes {5:N1}->{6:N1} MiB",loops,g0,g,u0,u,m0/1048576.0,m/1048576.0);
                Check(g<=g0+8&&u<=u0+8,"window or brush handles leaked");
            }
        }
    }
}
sealed partial class StudioWindow
{
    internal void JourneyCompare(Partner role,PetLook worn,string folder){
        var roster=new Roster();roster.Select(role);
        var s=new State{Book=roster,ArtReady=true,Dpi=1,Lang=0};
        using(var img=Snapshot(s,0,false))img.Save(Path.Combine(folder,"compare-card.png"),ImageFormat.Png);
        CardJourneyChecks.Check(CompareStock&&!ShowStock&&PreviewOutfit(role.Id).Equals(worn),"selected card in studio");
        Dispatch("stockPreview",0);StepPreview(.07);
        CardJourneyChecks.Check(ShowStock&&PreviewOutfit(role.Id).Equals(Outfits.Saved[role.Id]),"preview base");
        using(var img=Frame(1,false))img.Save(Path.Combine(folder,"compare-original.png"),ImageFormat.Png);
        CardJourneyChecks.Check(CardCloset.Display(role.Id,Outfits.Saved[role.Id]).Equals(worn),"preview did not commit");
        Dispatch("stockPreview",0);
        CardJourneyChecks.Check(!ShowStock&&PreviewOutfit(role.Id).Equals(worn),"toggle back");
        Dispatch("stockPreview",0);
        BeginDraft(s);
        CardJourneyChecks.Check(!ShowStock&&PreviewOutfit(role.Id).Equals(worn),"cancel leaves no stale preview");
        Dispatch("stockPreview",0);Dispatch("apply",0);
        CardJourneyChecks.Check(!ShowStock&&!CompareStock&&PreviewOutfit(role.Id).Equals(Outfits.Saved[role.Id]),"confirm base");
    }
}
internal sealed partial class CardRoom
{
    void Require(bool ok,string step){CardJourneyChecks.Check(ok,step);}
    void JourneyShot(string root,string name){
        Advance(now+.92);
        using(var b=new Bitmap(W,H)){
            using(var g=Graphics.FromImage(b))PaintRoom(g,1);
            if(root!=null)b.Save(Path.Combine(root,name+".png"),ImageFormat.Png);
        }
    }
    internal void Journey(string path,string folder){
        Advance(2.1);Do("open");Advance(3.31);
        for(int i=0;i<5;i++){Do("next");Advance(now+.88);}
        Require(book.Complete,"starter completion");
        int attempts=0;
        PrepareChoice=delegate(PetCard c){attempts++;return false;};
        Do("flip4");Do("choose");
        Require(Choice==null&&attempts==1&&book.Complete,"cancelled desktop adoption cannot file");
        Do("back");Do("collect");Do("tab3");Do("looks");Do("lookNo0");
        Require(Ready&&draft.CardHead==1&&draft.CardTrail==8&&draft.CardCoat==1,"starter entire outfit");
        Do("walk");Require(walking,"walk preview");
        Do("chapter8");Do("lookNo49");
        Require(!Ready&&draft.CardHead==28&&draft.CardNeck==25,"try locked outfit");
        Do("slot0");Do("outfitWish");
        Require(book.Wish==book.Extra(RewardKind.Head,28),"wish from dressing room");
        var copy=new CardBook(folder,new Random(2));
        Require(copy.Wish!=null&&copy.Wish.Plate==book.Wish.Plate,"wish persisted");
        Do("outfitWish");Require(book.Wish==null,"wish removable");
        Do("apply");Require(Choice==null&&attempts==1,"locked outfit never saved");
        Do("picker");Do("pickFilter1");
        Require(bodies.Count==2&&bodies.TrueForAll(c=>c.Number>0),"owned filter");
        Do("pickFilter2");Require(bodies.Count==0,"empty favorites");
        book.Edit(book.Cards[4],true,"兔圆圆");Do("pickFilter2");Search("圆圆");
        Require(bodies.Count==1&&bodies[0].Name=="兔圆圆","favorite and nickname");
        Do("body0");Require(target.Name=="兔圆圆"&&!picker&&query=="","select filtered pet");
        Do("tab2");Search("鲲鹏");Do("missing");
        Require(plates.Count>0&&plates.TrueForAll(e=>!book.Known.Contains(e.Plate)),"uncollected myth by name");
        Do("item0");Do("wish");Require(selected.Trial&&selected.Plate==book.Wish.Plate,"wish via guide");
        Do("find");Require(tab==Pack,"wish -> pack");
        Do("wishInfo");Do("wish");Require(book.Wish==null,"remove from pack");
        Do("back");
        foreach(int code in new[]{31,32}){
            Do("tab2");Search(book.Extra(RewardKind.Coat,code).Title);Do("item0");
            Require(selected.Style==code&&modelCard!=null&&modelCard.Trial&&modelCard.Kind==RewardKind.Tide,"water coat host");
            Require(modelLook.CardCoat==code&&Rewards.ValidLook(modelCard.Id,modelLook),"water coat model");
            JourneyShot(path,"water-coat-"+code);Do("needPartner");Do("wish");
            Require(selected.Trial&&book.Wish!=null&&book.Wish.Kind==RewardKind.Tide&&selected.Plate==book.Wish.Plate,"needed water host wish");
            Do("try");Require(!Ready&&target.Trial,"trial partner never applied");
        }
        Do("tab2");Search("");Do("missing");Do("item0");
        Require(selected.Trial&&!selected.Global,"theme wish");var wanted=selected.Plate;
        Do("wish");Do("find");Do("open");Advance(now+1.12);
        int win=-1;for(int i=0;i<5;i++)if(book.Current(i).Plate==wanted)win=i;
        Require(win>=0&&book.Wish!=null,"no early credit");
        Do("flip"+win);Require(book.Granted==wanted&&book.Wish==null,"theme wish collected once");
        string file=Path.Combine(folder,"album.v2");
        var stable=new CardBook(folder,new Random(2));
        Require(stable.Shown==1&&stable.Wish==null,"revealed progress");
        book.Sound();
        File.WriteAllText(file,"PC02|invalid-test");
        var recovered=new CardBook(folder,new Random(2));
        Require(recovered.Recovered&&recovered.Shown==1&&recovered.Known.SetEquals(stable.Known)&&
            Directory.GetFiles(folder,"album.v2.broken-*").Length==1,"retain corrupted primary and restore previous flip");
        Console.WriteLine("Starter, cancellation, picker, wishes, underwater hosts and recovery: OK");
    }
    internal void FittingJourney(string path){
        Advance(2.1);Do("open");Advance(3.31);
        for(int n=0;n<5;n++){Do("next");Advance(now+.92);}
        Do("collect");Do("tab2");
        var free=book.Entries.Find(c=>c.Kind==RewardKind.Pet&&c.Style==0&&!book.Known.Contains(c.Plate));
        Inspect(free.Sample());Do("try");
        Require(!target.Trial&&target.Number<0&&Ready&&!book.Known.Contains(free.Plate),"stock pets remain free without unlocking a card");
        Do("tab2");Search("黑冰");Do("item0");Do("try");
        Require(target.Trial&&!Ready&&draft.CardCoat==31,"aquatic preview entered");
        Do("picker");Do("fits");Require(matchOnly&&bodies.Count==0,"no owned aquatic host");
        Do("pickFilter3");
        Require(bodies.Count>0&&bodies.TrueForAll(c=>c.Trial&&FitsPicked(c)),"compatible unowned aquarium");
        Do("body0");Require(!picker&&draft.CardCoat==31&&target.Trial,"trial colour kept after switch");
        Do("looks");Do("chapter8");Do("lookNo48");var first=target;
        Do("picker");Do("pickFilter3");Search("新伙伴");
        Require(bodies.Count>6,"keyword aliases and trial search");
        Do("body5");Require(!picker&&target.Plate!=first.Plate&&styleIndex==48&&query.Length==0,"transferred a recipe");
        int got,total;
        Require(styles[48].Fit(target,baseLook,book,false,out got,out total).Pack()==draft.Pack(),"transferred fit");
        Do("tab2");Search("二哈");Require(plates.Count!=0,"breed nickname");
        Search("仓鼠");int count=plates.Count;
        Search("长毛 仓鼠");Require(plates.Count>0&&plates.Count<count,"two word narrowing");
        int fluffy=plates.Count;
        Search("长毛仓鼠");Require(plates.Count==fluffy,"natural hamster phrase");
        Search("罗伯罗夫斯基仓鼠");Require(plates.Count==5,"hamster full breed");
        Search("屋檐下");Require(plates.Count==book.Sets[0].Pool.Count,"search by theme");
        Search("gecko");Require(plates.Count==3&&plates.TrueForAll(c=>c.Title.Contains("守宫")||c.Title.Contains("壁虎")),"no gecko donor rig");
        Search("raccoon");Require(plates.Count==3&&plates.TrueForAll(c=>c.Title.Contains("浣熊")),"no raccoon donor rig");
        Search("SPARROW");Require(plates.Count==2&&plates.TrueForAll(c=>c.Title.Contains("麻雀")),"no sparrow donor rig");
        Search("bat");Require(plates.Count==3&&plates.TrueForAll(c=>c.Title.Contains("蝙蝠")),"bat, not wombat");
        Search("bee");Require(plates.Count==1&&plates[0].Title.Contains("蜜蜂"),"bee, not beetle or firefly");
        Search("鸟类");Require(plates.Exists(c=>c.Title.Contains("企鹅"))&&!plates.Exists(c=>c.Title.Contains("蝙蝠")),"birds by species");
        Search("会飞");Require(plates.Exists(c=>c.Title.Contains("蝙蝠"))&&!plates.Exists(c=>c.Title.Contains("企鹅")),"flight by motion");
        Search("会游泳的神兽");Require(plates.Count==6&&plates.TrueForAll(c=>c.Kind==RewardKind.Myth&&CardMyths.Aquatic(c.Style)),"aquatic myths");
        Search("火焰脚印");Require(plates.Count==1&&plates[0].Kind==RewardKind.Trail&&plates[0].Style==8,"flame footprints");
        Search("corgi");Require(plates.Count==1&&plates[0].Title=="柯基","new companion alias");
        Search("猫猫");Require(plates.Exists(c=>c.Title=="黑猫")&&plates.Exists(c=>c.Title=="波斯猫"),"cats in both collections");
        Search("狗狗");Require(plates.Exists(c=>c.Title.Contains("黑柴"))&&plates.Exists(c=>c.Title=="柯基"),"dogs in both collections");
        Search("水母");Require(plates.Count>=2&&plates.Exists(c=>c.Style!=0&&c.Kind==RewardKind.Pet),"jellyfish variations");
        var pending=plates.Find(c=>c.Style!=0&&c.Kind==RewardKind.Pet);
        Inspect(pending.Sample());Do("try");Do("wear1");Do("outfitWish");
        Require(!Ready&&draft.CardHead==1&&book.Wish==pending,"head on an uncollected partner");
        Do("gotoPack");Do("open");Advance(now+1.2);
        Require(book.Pending&&target.Trial&&!Ready,"no credit before reveal");
        for(int i=0;i<5;i++){Do("next");Advance(now+.91);}
        PetLook original;
        Require(target==book.Owned(pending.Plate)&&target.Resolve(out original)&&draft.Mark==original.Mark&&Ready&&
            draft.CardHead==1&&FreshFit(),"active trial keeps outfit on actual individual");
        JourneyShot(path,"granted-fit");Do("resumeFit");
        Require(!book.Pending&&tab==Dress&&Ready&&draft.CardHead==1,"return to newly usable outfit");
        var obtained=target;
        Do("tab2");Inspect(pending.Sample());
        // An inactive draft must also follow the first numbered copy.
        var later=book.Entries.Find(e=>e.Kind==RewardKind.Pet&&e.Style>0&&!book.Known.Contains(e.Plate));
        Do("back");Inspect(later.Sample());Do("try");Do("wear1");Do("outfitWish");
        Do("tab2");Inspect(obtained);Do("try");Require(target==obtained&&draft.CardHead==1,"active draft survives round trip");
        Do("gotoPack");Do("open");Advance(now+1.2);
        for(int i=0;i<5;i++){Do("next");Advance(now+.9);}
        Do("collect");var last=book.Owned(later.Plate);Require(last!=null,"second wish earned");
        Inspect(last);Do("try");Require(target==last&&draft.CardHead==1&&Ready,"inactive trial converted");
        Do("undo");Require(draft.CardHead==0,"revert to original");
        Console.WriteLine("Native pets, targeted trials, recipes, discovery and serial adoption: OK");
    }
    internal void Recipes(string dest){
        Require(styles.Length==stylePages.Length*6,"six recipes per chapter");
        var catalog=new HashSet<string>();var people=new List<PetCard>();
        for(int id=0;id<Cat.CoatCount;id++)people.Add(PetCard.Native(id));
        foreach(var e in book.Extras)if(!Rewards.Item(e.Kind)){
            PetCard owned=book.Owned(e.Plate);
            if(owned!=null&&owned.IsMount)people.Add(owned);
        }
        foreach(var item in styles){
            Require(catalog.Add(item.Title),"recipe name repeated");
            foreach(var p in people){
                int count,total;
                var v=item.Fit(p,closet.Outfit(p),book,false,out count,out total);
                Require(count==total&&total>=1&&Rewards.ValidLook(p.Id,v)&&CanSave(p,v),"bad recipe "+item.Title+" on "+p.Name);
            }
        }
        Do("tab2");Do("missing");Require(plates.Count==0,"guide must be complete");
        Do("tab3");Do("looks");
        for(int j=0;j<stylePages.Length;j++){
            Do("chapter"+j);Do("lookNo"+(6*j+2));
            Require(Ready&&stylePage==j,"chapter "+j);
            JourneyShot(dest,"outfit-"+j);
        }
        Do("tab2");
        foreach(int code in new[]{31,32}){
            Search(book.Extra(RewardKind.Coat,code).Title);Do("item0");
            Require(!selected.Trial&&!modelCard.Trial&&modelCard.Kind==RewardKind.Tide&&CanSave(modelCard,modelLook),"ready water host");
            Do("back");
        }
        Console.WriteLine("Recipes: {0} x {1} bodies, no unwearable combinations.",styles.Length,people.Count);
    }
    internal void BrowseCycle(int n){
        for(int k=1;k<4;k++){
            Do("tab"+k);
            if(k==3){Do("looks");Do("chapter"+(n%stylePages.Length));Do("lookNo"+(n%styles.Length));}
            JourneyShot(null,null);
            if(k!=3){Do("more");JourneyShot(null,null);Do("item"+(n%12));JourneyShot(null,null);Do("back");}
        }
    }
}
#endif
