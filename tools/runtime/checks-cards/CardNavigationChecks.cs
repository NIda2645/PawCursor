#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

// Randomized navigation uses the real form hit map, a deterministic clock
// and a separate local collection. There is no desktop, file dialog,
// speaker, real pointer or global key input in this test.
internal static class CardNavigationChecks
{
    [STAThread] static int Main(string[] args){
        try{
            if(args.Length<1)throw new ArgumentException("Pass a test output directory");
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dir=Path.Combine(Path.GetFullPath(args[0]),"navigation-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);Outfits.Load(dir);
            int cycles=args.Length>1?int.Parse(args[1]):12;
            int turns=args.Length>2?int.Parse(args[2]):80;
            var dice=new Random(args.Length>3?int.Parse(args[3]):8203);
            var commands=new Dictionary<string,int>();
            var stats=new int[7];var reports=new List<string>();
            using(var p=Process.GetCurrentProcess()){
                p.PriorityClass=ProcessPriorityClass.BelowNormal;
                using(var log=File.CreateText(Path.Combine(dir,"journey.txt"))){
                    log.AutoFlush=true;
                    var b=new CardBook(dir,dice);
                    for(int i=0;i<16;i++){
                        b.Tear(i%4);for(int j=0;j<5;j++)b.Flip(j);b.Collect();
                    }
                    for(int i=0;i<cycles;i++){
                        var loaded=new CardBook(dir,dice);
                        if(loaded.Seen!=b.Seen||loaded.Mask!=b.Mask||loaded.Cards.Count!=b.Cards.Count||
                            !loaded.Known.SetEquals(b.Known)||loaded.Silent!=b.Silent)
                            throw new Exception("roundtrip failed at "+i);
                        b=loaded;
                        var wardrobe=CardCloset.Live=new CardCloset(dir);
                        using(var room=new CardRoom(b,i%4==1,0,i%Cat.CoatCount,wardrobe)){
                            room.Wander(i,dice,turns,log,dir,commands,stats,reports);
                        }
                        if(i%5==0)Console.WriteLine("Navigation {0}/{1}, {2} draws, {3} cards, {4} commands",i+1,cycles,stats[0],b.Seen,commands.Count);
                    }
                    foreach(var pair in commands)log.WriteLine("{0}  {1}",pair.Key,pair.Value);
                }
            }
            File.WriteAllLines(Path.Combine(dir,"layout.txt"),reports);
            Console.WriteLine("PASS {0} repaints, {1} hit targets, {2} saved looks, {3} portraits, {4} wishes, {5} selections, {6} searches, {7} commands, {8} layout warnings.",
                stats[0],stats[1],stats[2],stats[3],stats[4],stats[5],stats[6],commands.Count,reports.Count);
            Console.WriteLine(dir);
            return reports.Count==0?0:1;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
sealed partial class CardRoom
{
    static readonly string[] words={"水母","小狗","三花","小熊猫","长毛 仓鼠","白","奶蛙","月","虹","小乌龟","鳍","zZZQ","企鹅","星","动作","海","狸花","狗","狐狸","","",""};
    static string Category(string op){
        return op.TrimEnd('0','1','2','3','4','5','6','7','8','9');
    }
    void CheckNavigation(string op){
        if(book.Cards.Count%5!=0||book.Pending&&book.Visible(book.Cards.Count-1)!=book.IsOpen(4))
            throw new InvalidOperationException("partial pack "+op);
        if(flip>=0&&(!book.Pending||!book.IsOpen(flip)))throw new InvalidOperationException("stale reveal "+op);
        if(selected!=null&&selected.Number>0&&!book.Visible(selected.Number-1))
            throw new InvalidOperationException("revealed pending card "+op);
        if(!target.IsMount||target.Id<0||!Rewards.ValidLook(target.Id,draft))
            throw new InvalidOperationException("invalid body "+op+" "+target.Title);
        if(page<0||page>=Pages||pickPage<0||slotPage<0)throw new InvalidOperationException("page "+op);
        if(Ready&&target.Trial||proof!=null&&paper==3&&OnlyTrial)throw new InvalidOperationException("trial "+op);
        if(checkingLook&&!onShelf||onShelf&&(styling||picker)||onShelf&&tab!=Dress)
            throw new InvalidOperationException("drawer "+op);
        if(tab==Dress&&selected==null&&!picker&&!styling&&!onShelf&&
            slotPage>Math.Max(0,(choices.Count-1)/8))throw new InvalidOperationException("wardrobe "+op);
        if(!book.Pending&&automatic)throw new InvalidOperationException("stale auto "+op);
        if(queuedTurn!=null&&(!book.Pending||book.Complete||tab!=Pack||selected!=null||automatic))
            throw new InvalidOperationException("stale early turn "+op);
        if(Choice!=null&&(Choice.IsItem||Choice.Trial||Choice.Id<0))throw new InvalidOperationException("bad confirm "+op);
    }
    internal void Wander(int turn,Random random,int count,StreamWriter trace,string dir,Dictionary<string,int> used,
        int[] stats,List<string> reports){
        double t=2;Advance(t);
        Do("tab"+(turn%4));
        PrepareChoice=delegate(PetCard who){
            if(!who.IsFigure)closet.Wear(who);
            return true;
        };
        float scale=new[]{.63f,.83f,1f,1.25f,1.5f,2f}[turn%6];
        int w=(int)Math.Ceiling(W*scale),h=(int)Math.Ceiling(H*scale);
        ClientSize=new Size(w,h);
        scale=ScaleUi;
        using(var bitmap=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(bitmap)){
            try{
                for(int i=0;i<count;i++){
                    t+=random.Next(8)==0?random.Next(2,9):.018+random.NextDouble()*.675;
                    Advance(t);PaintRoom(g,scale);stats[0]++;
                    CheckNavigation("paint");
                    var allowed=new List<string>();
                    foreach(var hbox in hits){
                        string action=hbox.Value;
                        if(action=="photoSave"||action=="studio"||action=="seal"||action=="search")continue;
                        if(action=="back"&&proof==null&&selected==null&&tab==Pack)continue;
                        var r=hbox.Key;
                        float x=r.Left+r.Width*.5f,y=r.Top+r.Height*.5f;
                        if(x<0||x>W||y<0||y>H||Hit(x,y)!=action){
                            // During a deal, less than a full card width may
                            // be visible. These slots aren't clickable yet.
                            if(!Dealing&&flip<0&&now-burstAt>.85&&reports.Count<100)
                                reports.Add(turn+"/"+i+" "+action+" "+r+" -> "+Hit(x,y));
                            continue;
                        }
                        stats[1]++;
                        var name=Category(action);
                        int seen;
                        used.TryGetValue(name,out seen);
                        int weight=seen==0?6:1;
                        if(action=="sound"||action=="listen")weight=1;
                        if(action=="open"||action=="next"||action=="all"||action=="keep"||action=="myLooks"||
                            action=="needList"||action=="picker"||action=="try"||action=="looks"||action=="details")weight+=5;
                        if(name=="tab"&&i%10!=0)weight=1;
                        if(action=="back"||action=="cancelPick"||action=="toWardrobe")weight+=2;
                        for(int j=0;j<weight;j++)allowed.Add(action);
                    }
                    if(allowed.Count==0)continue;
                    string op=allowed[random.Next(allowed.Count)];
                    if(Searchable&&random.Next(9)==0)op="query";
                    if(tab==Pack&&selected==null&&proof==null&&i%2==0){
                        if(!book.Pending&&allowed.Contains("open"))op="open";
                        else if(book.Complete&&allowed.Contains("collect"))op="collect";
                        else if(allowed.Contains("all"))op="all";
                    }
                    if(op=="keep")stats[2]++;
                    if(op=="camera")stats[3]++;
                    if(op=="wish"||op=="outfitWish"||op.StartsWith("wantNo"))stats[4]++;
                    string key=Category(op);int n;
                    used.TryGetValue(key,out n);used[key]=n+1;
                    trace.WriteLine("{0}/{1} {2:F3} page={3}.{4} {5} {6} : {7}",turn,i,now,tab,page,selected==null?"—":selected.Name,target.Name,op);
                    if(op=="query"){
                        var word=words[random.Next(words.Length)];trace.WriteLine(word);
                        Search(word);stats[6]++;
                    }else{
                        var box=hits.FindLast(z=>z.Value==op).Key;
                        int x=(int)Math.Round((box.Left+.5f*box.Width)*scale);
                        int y=(int)Math.Round((box.Top+.5f*box.Height)*scale);
                        OnMouseMove(new MouseEventArgs(MouseButtons.None,0,x,y,0));
                        if(over!=op||Hit(mx,my)!=op)throw new InvalidOperationException("pixel target "+op+" -> "+over);
                        var click=new MouseEventArgs(MouseButtons.Left,1,x,y,0);
                        OnMouseDown(click);OnMouseUp(click);
                        if(op=="rename"&&selected!=null){
                            input.Text="云朵"+(1+random.Next(99));Do(random.Next(2)==0?"cancel":"save");
                        }
                    }
                    CheckNavigation(op);
                    if(Choice!=null){
                        stats[5]++;PaintRoom(g,scale);
                        break;
                    }
                }
            }catch{
                bitmap.Save(Path.Combine(dir,"before.png"),ImageFormat.Png);
                throw;
            }
        }
    }
}
#endif
