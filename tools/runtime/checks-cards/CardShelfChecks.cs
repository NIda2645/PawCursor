#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

internal static class CardShelfChecks
{
    internal static void Check(bool ok,string note){if(!ok)throw new InvalidOperationException(note);}
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dest=args.Length==0?Path.Combine(root,"looks"):Path.GetFullPath(args[0]);
            string folder=Path.Combine(dest,"wardrobe-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            Outfits.Load(folder);
            var idle=new CardBook(Path.Combine(folder,"idle"),new Random(333));
            using(var room=new CardRoom(idle,false,0))room.CheckRest();
            var test=new CardBook(folder,new Random(552));
            using(var room=new CardRoom(test,false,0))room.SavePreview(dest);
            Check(test.Known.Count==0&&test.Cards.Count==0,"no grants");
            test=new CardBook(folder,new Random(288));
            Check(test.Wish!=null&&test.Wish.Kind==RewardKind.Myth&&test.Tear(0),"preview wish");
            for(int i=0;i<4;i++)Check(test.Flip(i),"open");
            test=new CardBook(folder,new Random(296));
            using(var room=new CardRoom(test,true,0))room.ResumePreview(dest);
            test=new CardBook(folder,new Random(529));
            test.Edit(test.Cards[4],true,"我的小兔子");
            var saved=new CardSavedLooks(folder);
            var first=saved.Items[0];
            Check(first.Partner(test)==test.Cards[4]&&first.Partner(test).Name=="我的小兔子","kept first earned id");
            // An unrelated copy, even wearing the same items, stays independent.
            test.Cards.Add(test.Extra(RewardKind.Myth,1).Make(322,6,1));
            Check(first.Partner(test)==test.Cards[4],"trial cannot jump to a new copy");
            PetCard who;PetLook look;int missing,slot;
            Check(first.Fit(test,out who,out look,out missing,out slot),"fit first copy");
            saved.Keep(test,who,look);
            Check(saved.Items.Count==1,"trial rebound once");
            saved.Keep(test,test.Cards[5],look);
            Check(saved.Items.Count==2,"same pieces, different card");
            var seed=test.Cards[5].Seed;
            test.Cards[5].Seed++;
            Check(saved.Items[0].Partner(test)==null,"wrong serial collision");
            test.Cards[5].Seed=seed;
            Check(saved.Items[0].Partner(test)==test.Cards[5],"serial restored");
            test=new CardBook(folder,new Random(530));
            using(var room=new CardRoom(test,false,0))room.AllRecipes(dest);
            var path=Path.Combine(folder,"looks.v1");
            var n=new CardSavedLooks(folder).Items.Count;
            Check(n>=8,"multi-page test");
            File.WriteAllText(path,"truncated");
            saved=new CardSavedLooks(folder);
            Check(saved.Recovered&&!saved.Unavailable&&saved.Items.Count==n-1,"recover backup");
            saved.Remove(0);
            Check(!saved.Recovered&&Directory.GetFiles(folder,"looks.v1.broken-*").Length==1,"keep broken primary");
            Check(new CardSavedLooks(folder).Items.Count==n-2,"new primary");
            File.WriteAllText(path,"incomplete");File.WriteAllText(path+".bak","incomplete");
            saved=new CardSavedLooks(folder);
            Check(saved.Unavailable,"corrupt both files");
            bool refused=false;
            try{saved.Keep(test,PetCard.Native(0),Outfits.Saved[0]);}catch(IOException){refused=true;}
            Check(refused&&saved.Items.Count==0&&File.ReadAllText(path)=="incomplete","no overwrite");
            string block=Path.Combine(folder,"not-a-directory");
            File.WriteAllText(block,"guard");
            saved=new CardSavedLooks(block);refused=false;
            try{saved.Keep(test,PetCard.Native(0),Outfits.Saved[0]);}catch(IOException){refused=true;}
            Check(refused&&saved.Items.Count==0&&File.ReadAllText(block)=="guard","failed write rolls back");
            Check(new CardBook(folder,new Random(4)).Cards.Count==5,"no changes to collection");
            var stacked=new CardBook(Path.Combine(folder,"groups"),new Random(44));
            var cat=stacked.Sets[0].Cover(0);
            var cap=stacked.Extra(RewardKind.Head,1);
            for(int i=0;i<30;i++){
                var entry=i%5==0?cap:i%5==1?stacked.Sets[0].Pool[1+i/5]:cat;
                var c=entry.Make(8001+i,i+1,i%2);
                stacked.Cards.Add(c);stacked.Known.Add(c.Plate);
            }
            stacked.Edit(stacked.Cards[2],true,"小芝团");
            stacked.Edit(stacked.Cards[4],false,"阿布");
            stacked.Edit(stacked.Cards[5],true,"");
            using(var room=new CardRoom(stacked,false,0))room.CheckGroups(dest);
            Console.WriteLine("Saved looks: restore, recovery, isolation, duplicate, missing, trial and identity OK");
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
sealed partial class CardRoom
{
    internal void CheckRest(){
        Advance(2);
        CardShelfChecks.Check(RoomInterval()==40,"living packet");
        Advance(9);
        CardShelfChecks.Check(RoomInterval()==0,"still after idle");
        WakeRoom();
        CardShelfChecks.Check(RoomInterval()==40,"packet resumes");
        dragging=true;pressed="seal";tear=.95f;pulled=true;
        var msg=new Message();
        ProcessCmdKey(ref msg,Keys.Right);ProcessCmdKey(ref msg,Keys.Space);
        CardShelfChecks.Check(!book.Pending&&series==0,"tearing owns keyboard");
        ProcessCmdKey(ref msg,Keys.Escape);
        CardShelfChecks.Check(!dragging&&pressed==""&&tear==0&&!pulled&&!book.Pending,"cancel tear");
        Advance(17);ProcessCmdKey(ref msg,Keys.Enter);
        CardShelfChecks.Check(Dealing&&book.Pending&&RoomInterval()==16,"open from still");
        Advance(now+1.2);Do("all");
        for(int i=0;i<30&&!book.Complete;i++){Advance(now+.3);CardShelfChecks.Check(RoomInterval()>0,"auto awake");}
        Advance(now+2);Do("collect");Advance(now+1);
        CardShelfChecks.Check(!book.Pending&&RoomInterval()==0,"gallery sleeps");
        Do("item0");Advance(now+1);
        CardShelfChecks.Check(selected!=null&&RoomInterval()==40,"detail awake");
        Do("camera");Advance(now+1);
        CardShelfChecks.Check(proof!=null&&RoomInterval()==0,"photo sleeps");
        Do("back");Do("back");Do("tab3");Advance(now+6);
        CardShelfChecks.Check(RoomInterval()==40,"outfit animated");
        Do("picker");Advance(now+1);
        CardShelfChecks.Check(RoomInterval()==0,"picker sleeps");
        Do("cancelPick");Advance(now+1);
        CardShelfChecks.Check(RoomInterval()==40,"picker returns");
        Console.WriteLine("Idle, resume, cancel, picker and continuous reveal clock OK");
    }
    void CheckShelfShot(string folder,string file,string expected){
        Advance(now+3.52);
        using(var bm=new Bitmap(W,H)){
            using(var g=Graphics.FromImage(bm))PaintRoom(g,1);
            bm.Save(Path.Combine(folder,file+".png"),ImageFormat.Png);
            var button=hits.FindLast(v=>v.Value==expected).Key;
            CardShelfChecks.Check(!button.IsEmpty&&Hit(button.X+button.Width/2,button.Y+button.Height/2)==expected,
                "missing control "+expected);
        }
    }
    internal void SavePreview(string dest){
        Advance(2);Do("tab3");Do("myLooks");
        CheckShelfShot(dest,"01-empty","keep");
        Do("keep");Do("keep");CardShelfChecks.Check(savedLooks.Items.Count==1,"no duplicates");
        Do("forget");Do("back");Do("confirmForget");
        CardShelfChecks.Check(savedLooks.Items.Count==1,"cancel removes nothing");
        Do("forget");Do("confirmForget");
        CardShelfChecks.Check(savedLooks.Items.Count==0,"confirmed removal");
        Do("back");Inspect(book.Extra(RewardKind.Myth,1).Sample());Do("try");
        Do("slot0");Do("wear1");Do("keep");Do("myLooks");
        CardShelfChecks.Check(!Ready&&savedLooks.Items.Count==1,"stored unowned");
        CheckShelfShot(dest,"02-stored","needList");
        Do("needList");Do("wantNo1");CardShelfChecks.Check(book.Wish.Kind==RewardKind.Head,"first wish");
        Do("dropWish");CardShelfChecks.Check(book.Wish==null,"cancel");
        Do("wantNo0");CardShelfChecks.Check(needed.Count==2&&book.Wish==needed[0],"two missing");
        CheckShelfShot(dest,"03-needed","wantNo0");
        Do("apply");CardShelfChecks.Check(Choice==null,"preview cannot be applied");
        Do("gotoPack");
        CardShelfChecks.Check(!onShelf&&tab==Pack,"back to pack");
    }
    internal void ResumePreview(string dest){
        Advance(2);
        CardShelfChecks.Check(savedLooks.Items[0].Partner(book).Trial&&!FreshFit(),"unrevealed stays locked");
        Do("next");Advance(2.2);
        CardShelfChecks.Check(savedPrize==0&&prizeComplete&&FreshFit()&&!CurrentFit(),"recognized saved outfit");
        CheckShelfShot(dest,"04-success","resumeFit");
        Do("resumeFit");
        CardShelfChecks.Check(Ready&&onShelf&&!book.Pending&&target==book.Cards[4]&&draft.CardHead==1,"reuse");
        CardShelfChecks.Check(draft.Mark==baseLook.Mark,"preserved individual");
        CheckShelfShot(dest,"05-ready","apply");
        Do("apply");
        CardShelfChecks.Check(Choice!=null&&Choice.Number==5&&Choice.Key==target.Key,"explicit apply");
    }
    internal void CheckGroups(string folder){
        Do("tab1");var pinned=book.Cards[2];
        CardShelfChecks.Check(items.Count==8&&matchedCards==30&&copies[pinned.Plate]==18,"group counts");
        CheckShelfShot(folder,"09-group","stack");
        int ix=items.IndexOf(pinned);
        CardShelfChecks.Check(ix>=0,"pinned exemplar");
        Do("item"+ix);CardShelfChecks.Check(selected==pinned&&siblings.Count==18,"all individuals reachable");
        CheckShelfShot(folder,"10-serial","older");
        var found=new HashSet<int>();
        for(int i=0;i<18;i++){
            CardShelfChecks.Check(found.Add(selected.Number)&&selected.Plate==pinned.Plate,"unique sibling");
            Do("older");
        }
        CardShelfChecks.Check(selected==pinned,"wraparound");
        Do("newer");Do("rename");input.Text="芝团团";Do("save");Do("back");
        CardShelfChecks.Check(pinned.Name=="小芝团","sibling edit isolated");
        Do("stack");CardShelfChecks.Check(items.Count==25,"independent numbered copies");
        Do("stack");Do("stars");CardShelfChecks.Check(items.Count==2&&matchedCards==2,"pin filter");
        Do("item0");CardShelfChecks.Check(siblings.Count==0,"pinned navigation stays inside filter");
        Do("back");Do("reset");Do("source");
        CardShelfChecks.Check(matchedCards==15&&copies[pinned.Plate]==9,"source filter");
        Do("tab2");Search("阿布");
        CardShelfChecks.Check(plates.Count==1,"name beside a pinned copy");
        Do("item0");CardShelfChecks.Check(selected==book.Cards[4]&&siblings.Count==0,"nickname match");
        Do("back");Search("芝团");
        CardShelfChecks.Check(plates.Count==1&&copies[pinned.Plate]==2,"multi match");
        Do("item0");CardShelfChecks.Check(siblings.Count==2&&selected==pinned,"matching co-pins");
        Do("older");CardShelfChecks.Check(selected.Name=="芝团团","show second nickname");
    }
    internal void AllRecipes(string folder){
        int bodies=0,all=0;CardSavedLooks.Recipe ext=null;
        foreach(var e in book.Entries){
            if(Rewards.Item(e.Kind)||e.Kind==RewardKind.Figure)continue;
            bodies++;var who=book.Owned(e.Plate)??e.Sample();
            PetLook original;
            CardShelfChecks.Check(who.Resolve(out original),e.Title);
            foreach(var preset in styles){
                int owned,total,missing,first;PetCard same;PetLook got;
                var sample=preset.Fit(who,original,book,false,out owned,out total);
                var encoded=new CardSavedLooks.Recipe(who,sample);
                var decoded=new CardSavedLooks.Recipe(encoded.Line());
                CardShelfChecks.Check(decoded.Fit(book,out same,out got,out missing,out first)&&
                    same.Plate==who.Plate&&got.Equals(sample)&&missing==total-owned+(same.Trial?1:0),
                    e.Title+" / "+preset.Title+" storage");
                if(ext==null&&e.Kind==RewardKind.Pet&&who.Id>=PawCatalog.BuiltInCount)ext=decoded;
                all++;
            }
        }
        CardShelfChecks.Check(bodies>=318&&ext!=null,"catalog");
        Console.WriteLine(bodies+" distinct companions, "+all+" saved recipes checked");
        var catalog=PawCatalog.Current;
        var order=new List<CompanionPack>(catalog.Extras);order.Reverse();
        PetCard pet;PetLook look;int rest,firstMissing;
        try{
            PawCatalog.Publish(new PawCatalog.Snapshot(order,0,null));
            // A real reopen publishes a fresh catalogue and reloads the album.
            var load=new CardBook(book.Folder,new Random(1));
            CardShelfChecks.Check(ext.Fit(load,out pet,out look,out rest,out firstMissing)&&pet.Key==ext.Key,"pack order");
            PawCatalog.Publish(new PawCatalog.Snapshot(new CompanionPack[0],0,null));
            load=new CardBook(book.Folder,new Random(1));
            CardShelfChecks.Check(!ext.Fit(load,out pet,out look,out rest,out firstMissing),"missing model");
        }finally{PawCatalog.Publish(catalog);}
        CardShelfChecks.Check(ext.Fit(book,out pet,out look,out rest,out firstMissing),"model restored");
        Do("tab3");
        for(int i=0;i<10;i++){
            var entry=book.Extra(i%3==1?RewardKind.Myth:i%3==0?RewardKind.Tide:RewardKind.Home,2+i*3);
            Inspect(entry.Sample());Do("try");Do("looks");Do("lookNo"+(22+i));Do("keep");
        }
        Do("myLooks");Do("savedNo0");CheckShelfShot(folder,"06-list","savedNo5");
        Do("needList");CheckShelfShot(folder,"07-multi","wantNo1");
        Do("back");Do("more");CardShelfChecks.Check(savedPage==1,"turn page");
        Do("savedNo4");CheckShelfShot(folder,"08-unavailable","forget");
        Do("apply");CardShelfChecks.Check(Choice==null,"cannot apply stale copy");
        Do("back");
    }
}
#endif
