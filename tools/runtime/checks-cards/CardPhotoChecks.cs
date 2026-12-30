#if PAW_CARD_LAB
using System;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Pocket;

internal static class CardPhotoChecks
{
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dir=Path.Combine(Path.GetFullPath(args[0]),Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);Outfits.Load(dir);
            var starter=new CardBook(Path.Combine(dir,"starter"),new Random(118));
            using(var room=new CardRoom(starter,false,0))room.FirstOutfitProof();
            var album=new CardBook(dir,new Random(331));
            for(int i=0;i<album.Entries.Count;i++){
                var e=album.Entries[i];album.Known.Add(e.Plate);album.Cards.Add(e.Make(324+i,i+1,e.Series));
            }
            using(var room=new CardRoom(album,false,0))room.Proofs(dir,Array.IndexOf(args,"--all")>=0);
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
internal sealed partial class CardRoom
{
    [DllImport("user32.dll",EntryPoint="GetGuiResources")] static extern int PhotoHandles(IntPtr p,int type);
    static void ExpectProof(bool valid,string why){if(!valid)throw new Exception(why);}
    static unsafe void Pixels(Bitmap b,bool transparent,string name){
        ExpectProof(b.Width==1200&&(b.Height==1600||transparent&&b.Height==1680),"ratio "+name);
        var lockBox=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,b.PixelFormat);
        int inked=0,empty=0;
        try{
            for(int i=0;i<b.Height;i+=9){
                byte* row=(byte*)lockBox.Scan0+lockBox.Stride*i+3;
                for(int x=0;x<b.Width;x+=9){
                    if(row[4*x]>=200)inked++;
                    if(row[4*x]<20)empty++;
                }
            }
        }finally{b.UnlockBits(lockBox);}
        ExpectProof(inked>400&&(transparent?empty>30:empty==0),"ink alpha "+name+" "+inked+" "+empty);
    }
    // The camera frames each print with a normal-resolution render before
    // drawing it again at print density. Compare that pose, including the face,
    // to an independent view at the angle the fitting room promises.
    void CheckOutfitView(double yaw,RewardKind focus,bool trial){
        var old=draft;
        using(var scratch=new Bitmap(267,267))
        using(var g=Graphics.FromImage(scratch)){
            MovingPet(g,target.Id,draft,R(0,0,267,267),yaw,focus,true);
            using(var expected=(Bitmap)live.Clone()){
                Do("camera");
                ExpectProof(proof!=null&&OnlyTrial==trial,"outfit trial label "+focus);
                string match="outfit camera angle "+focus;
                for(int y=2;y<expected.Height;y+=4)for(int x=2;x<expected.Width;x+=4)
                    ExpectProof(live.GetPixel(x,y)==expected.GetPixel(x,y),match);
            }
        }
        Do("photo3");
        ExpectProof((paper==3)==!trial,"trial must retain the printed label");
        Do("back");
        ExpectProof(draft.Equals(old)&&book.Seen==5&&Choice==null,"photo changed the outfit or granted an item");
    }
    internal void FirstOutfitProof(){
        Advance(2);Do("open");Advance(4);
        for(int i=0;i<5;i++){Do("next");Advance(now+1);}
        ExpectProof(book.Complete,"first pack");
        Do("flip1");Do("try");
        ExpectProof(tab==Dress&&Ready&&draft.CardHead==1,"starter headwear");
        Do("looks");Do("lookNo0");Do("details");
        ExpectProof(Ready&&draft.CardHead==1&&draft.CardCoat==1&&draft.CardTrail==8,"starter outfit");
        CheckOutfitView(-.32,RewardKind.Head,false);
        Do("slot2");CheckOutfitView(-.32,RewardKind.Coat,false);
        Do("angle");Do("angle");CheckOutfitView(-2.93,RewardKind.Coat,false);
        Do("slot4");CheckOutfitView(-.24,RewardKind.Aura,false);
        Do("slot5");CheckOutfitView(-.24,RewardKind.Trick,false);
        Do("slot3");CheckOutfitView(-.24,RewardKind.Trail,false);
        Do("slot0");CheckOutfitView(-2.93,RewardKind.Head,false);
        Do("walk");ExpectProof(walking,"walking preview");
        CheckOutfitView(-.24,RewardKind.Head,false);
        Do("walk");CheckOutfitView(-2.93,RewardKind.Head,false);
        Do("looks");Do("lookNo1");Do("details");Do("slot4");
        ExpectProof(!Ready&&draft.CardAura>0,"uncollected effect");
        CheckOutfitView(-.24,RewardKind.Aura,true);
    }
    internal void Proofs(string folder,bool full){
        var clock=Stopwatch.StartNew();var before=new System.Collections.Generic.HashSet<string>(book.Known);
        int gs=-1,us=-1,k=0;long peak=0,managed=0;
        int lastGrade=-1;
        string targetPath=Path.Combine(folder,"case 长路径 ~.png");
        using(var process=Process.GetCurrentProcess()){
            Do("tab2");Advance(1.77);
            foreach(var c in book.Cards){
                if(!full&&c.Number%10!=1&&c.Number!=book.Total)continue;
                Inspect(c);
                string original=c.Outfit;now+=.15;Do("camera");
                ExpectProof(proof!=null,"camera "+c.Title);
                ++k;Pixels(proof,false,c.Title);
                if(lastGrade<c.Edition){
                    lastGrade=c.Edition;
                    proof.Save(Path.Combine(folder,"grade"+lastGrade+".png"),ImageFormat.Png);
                }
                if(k==1){
                    string nick=c.Nick;c.Nick="A:B*?<>|/\\";
                    ExpectProof(PhotoName().IndexOfAny(Path.GetInvalidFileNameChars())<0,"filename");
                    c.Nick=nick;
                    WritePhoto(targetPath,proof);
                    using(var loaded=new Bitmap(targetPath))ExpectProof(loaded.Height==1600,"round trip");
                    using(var stream=new FileStream(targetPath,FileMode.Open,FileAccess.Read,FileShare.Read)){
                        bool blocked=false;
                        try{WritePhoto(targetPath,proof);}catch(IOException){blocked=true;}catch(UnauthorizedAccessException){blocked=true;}
                        ExpectProof(blocked,"locked file");
                    }
                    using(var loaded=new Bitmap(targetPath))ExpectProof(loaded.Height==1600,"old file preserved");
                }
                Do("photo3");++k;Pixels(proof,true,c.Title);
                ExpectProof(proof.Height==1680,"raw card");
                if(k==2){
                    WritePhoto(targetPath,proof);
                    using(var loaded=new Bitmap(targetPath))ExpectProof(loaded.Height==1680,"overwritten");
                }
                Do("tab1");ExpectProof(selected==c&&tab==Guide,"modal cannot navigate underlying form");
                Do("back");ExpectProof(proof==null&&selected==c&&c.Outfit==original,"original preserved");
                Do("back");
                if(k==12){gs=PhotoHandles(process.Handle,0);us=PhotoHandles(process.Handle,1);}
                if(k%4==0){
                    process.Refresh();peak=Math.Max(peak,process.PrivateMemorySize64);managed=Math.Max(managed,GC.GetTotalMemory(false));
                }
            }
            Do("tab3");Do("looks");
            for(int i=0;i<styles.Length;i+=full?1:7){
                Do("chapter"+(i/6));Do("lookNo"+i);
                if(i%2==0)Do("slot5");
                var original=draft;Do("camera");
                ExpectProof(Ready&&proof!=null,"outfit "+i);
                Do("photo"+(i%3));Pixels(proof,false,styles[i].Title);
                Do("photo3");Pixels(proof,true,"cutout "+i);
                Do("back");ExpectProof(draft.Equals(original),"wardrobe unaffected");
                if(!styling)Do("looks");
                k+=2;
            }
            Do("tab2");var sample=book.Entries.Find(e=>e.Kind==RewardKind.Pet&&e.Style==0).Sample();Inspect(sample);Do("camera");
            ExpectProof(proof==null,"no unowned collectible");
            Do("try");Do("camera");Do("photo3");
            ExpectProof(proof!=null&&!OnlyTrial&&paper==3&&target.Number<0,"using the built-in pet never needs a numbered copy");
            Do("back");Do("tab2");Inspect(book.Extra(RewardKind.Tide,CardTide.Clownfish).Sample());
            Do("camera");ExpectProof(proof==null,"no unowned new companion card");
            Do("try");Do("camera");Do("photo3");ExpectProof(proof!=null&&OnlyTrial&&paper!=3,"trial stays labeled");
            Do("back");
            ExpectProof(book.Known.SetEquals(before)&&Choice==null,"no granting");
            int gn=PhotoHandles(process.Handle,0),un=PhotoHandles(process.Handle,1);
            Console.WriteLine("{0} print modes, {1:N1}s, peak private {2:F1} MiB, managed {3:F1}, GDI {4}->{5}, USER {6}->{7}, Gen2 {8}",
                k,clock.Elapsed.TotalSeconds,peak/1048576.0,managed/1048576.0,gs,gn,us,un,GC.CollectionCount(2));
            ExpectProof(gn<=gs+5&&un<=us+5,"handles grew");
        }
    }
}
#endif
