#if PAW_CARD_LAB
using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using Pocket;

// Recreate the illustrated index from the on-device catalogue, including
// installed packs. No exported JPEG, user collection or launcher is read.
internal static class CardAtlasReel
{
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();
            MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dest=Path.GetFullPath(args[0]),scratch=Path.Combine(dest,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(scratch);Outfits.Load(scratch);
            using(var room=new CardRoom(new CardBook(scratch,new Random(35)),true,0))
                room.Atlas(dest);
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
internal sealed partial class CardRoom
{
    static string Brief(PetCard c){
        if(c.IsFigure)return "口袋派对里的经典伙伴。可直接切换到桌面，保留原有的装扮。";
        PetLook v;
        if(c.Kind==RewardKind.Pet&&c.Resolve(out v))return Description(v)+"。在卡册里可以给它起名字，保存单独的搭配。";
        return c.Story;
    }
    static void IndexLine(StreamWriter w,params object[] parts){
        string[] values=Array.ConvertAll(parts,o=>o.ToString().Replace("\r"," ").Replace("\n"," ").Replace("\t"," "));
        w.WriteLine(string.Join("\t",values));
    }
    void CatalogArt(string path,PetCard sample,int seq){
        using(var print=new Bitmap(420,588,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(print)){
                g.Clear(Color.Transparent);PenKit.Quality(g);g.ScaleTransform(1.75f,1.75f);
                Front(g,sample,false);
                // This is a reference book. Don't imply a local save file,
                // an encounter date or ownership of an unrevealed card.
                Fill(g,R(17,281,206,35),sample.Edition==5?C(0xf5fbff):milk);
                Label(g,"PawCursor",R(21,280,121,36),13,deep[sample.Edition],true,-1);
                Label(g,"No. "+seq.ToString("000"),R(125,280,92,36),13,soft,true,1);
            }
            print.Save(path,ImageFormat.Png);
        }
    }
    static void WriteSheet(List<string> images,string dest,int columns,int w,int h){
        using(var b=new Bitmap(w*columns,h*((images.Count+columns-1)/columns),PixelFormat.Format24bppRgb))
        using(var g=Graphics.FromImage(b)){
            g.Clear(C(0xfff6e4));PenKit.Quality(g);
            for(int i=0;i<images.Count;i++){
                using(var src=Image.FromFile(images[i])){
                    float width=w-14,height=width*src.Height/src.Width;
                    g.DrawImage(src,R(i%columns*w+7,i/columns*h+(h-height)/2,width,height));
                }
            }
            b.Save(dest,ImageFormat.Png);
        }
    }
    internal void Atlas(string dest){
        string frames=Path.Combine(dest,"cards");
        Directory.CreateDirectory(frames);
        var groups=new Dictionary<string,List<string>>();
        var friends=new List<string>();
        var hats=new List<string>();
        var models=new List<PetCard>();
        var file=Path.Combine(dest,"index.tsv");
        using(var writer=new StreamWriter(file,false,new UTF8Encoding(false)))
        using(var hi=new Cat(4)){
            cameraLens=hi;now=1.1;
            int no=0;
            foreach(var entry in book.Entries){
                PetCard c=entry.Sample();PetLook l;
                if(!c.Resolve(out l))throw new InvalidOperationException("Unavailable in guide: "+c.Title);
                string tag=c.Kind.ToString(),source=c.Global?"通用奖励":book.Sets[c.Series].Name;
                if(c.Kind==RewardKind.Pet)tag="Set"+c.Series;
                if(!groups.ContainsKey(tag))groups.Add(tag,new List<string>());
                string image=(++no).ToString("000")+".png",path=Path.Combine(frames,image);
                groups[tag].Add(path);CatalogArt(path,c,no);
                if(c.Kind==RewardKind.Myth||Rewards.NewFriend(c.Kind))friends.Add(path);
                if(c.Kind==RewardKind.Neck||c.Kind==RewardKind.Head)hats.Add(path);
                if(c.IsMount&&c.Style==0||Rewards.NewFriend(c.Kind)||c.Kind==RewardKind.Myth)models.Add(c);
                IndexLine(writer,no,image,c.Kind,c.Style,c.Title,c.Category,c.Edition,c.Finish,source,
                    Brief(c),c.Kind==RewardKind.Trick||c.Kind==RewardKind.Aura||c.Kind==RewardKind.Coat?Locale.Get(0).Coats[c.Id]:"",CardTags.Words(entry));
            }
            cameraLens=null;
            Do("tab3");Do("looks");
            for(int i=0;i<styles.Length;i++){
                PetCard chosen=null;int score=-1000;
                for(int p=0;p<models.Count;p++){
                    var c=models[(p+17*i)%models.Count];int got,total;
                    var v=styles[i].Fit(c,closet.Outfit(c),book,false,out got,out total);
                    if(!Rewards.ValidLook(c.Id,v))continue;
                    int rating=total+(v.CardCoat>0?1:0);
                    if(rating>score){score=rating;chosen=c;}
                }
                if(chosen==null)throw new Exception("No viable companion");
                LoadTarget(chosen);PutStyle(i,false);
                string photo=(++no).ToString("000")+".png",name=Path.Combine(frames,photo);
                if(!groups.ContainsKey("Style"))groups.Add("Style",new List<string>());
                groups["Style"].Add(name);
                int sheet=i==0?2:i>=48&&i<54?1:i%3;
                exposed=now;
                using(var large=PrintPhoto(sheet))
                using(var tile=new Bitmap(420,560,PixelFormat.Format24bppRgb)){
                    using(var g=Graphics.FromImage(tile)){
                        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                        g.DrawImage(large,R(0,0,420,560));
                    }
                    tile.Save(name,ImageFormat.Png);
                }
                var recipe=styles[i];var names=new List<string>();
                foreach(var kind in Rewards.Slots){
                    int n=Rewards.Wearing(draft,kind);
                    if(n!=0)names.Add(Rewards.Label(kind,n));
                }
                IndexLine(writer,no,photo,"Style",i,recipe.Title,"穿搭",-1,"搭配灵感",stylePages[i/6],
                    chosen.Title+"穿上了"+string.Join("、",names)+"。不同伙伴会跳过不适用的单品。",chosen.Title,string.Join(" ",names));
            }
            Console.WriteLine("Indexed {0} cards and {1} outfits for {2} bodies",book.Total,styles.Length,models.Count);
        }
        foreach(var tag in groups.Keys)WriteSheet(groups[tag],Path.Combine(dest,tag+".png"),6,179,246);
        WriteSheet(friends,Path.Combine(dest,"120位新伙伴.png"),12,250,350);
        WriteSheet(hats,Path.Combine(dest,"74件穿戴.png"),10,226,316);
    }
}
#endif
