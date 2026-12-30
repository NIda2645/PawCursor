#if PAW_CARD_LAB
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Pocket;

// Offline 1080p product reels. Render the same Cat, movement, contact buffer
// and effects used by the desktop. The only input is a timed virtual cursor.
// Compile with CardTideCinema*.cs and CardTideSwimChecks.cs /main:CardTideCinema.
internal static partial class CardTideCinema
{
    const int W=1920,H=1080,Fps=30;
    enum Series {Pets,Trails,Flairs}
    sealed class Chapter
    {
        internal readonly string Header;
        internal readonly int[] Values;
        internal readonly int Scene;
        internal Chapter(string name,int scene,params int[] values){Header=name;Values=values;Scene=scene;}
    }
    static readonly Chapter[] pets={
        new Chapter("晴空羽翼",0,1,2,3,4,5,6),
        new Chapter("掠过水面",1,7,8,17,18,19,20),
        new Chapter("远洋之旅",2,9,10,12,22,35,36),
        new Chapter("珊瑚浅湾",3,11,13,15,16,33,34),
        new Chapter("海岸伙伴",4,14,21,23,24,31,32),
        new Chapter("远古山谷",5,25,26,27,28,29,30),
        new Chapter("微光奇遇",6,37,38,39,40,41,42)
    };
    static readonly Chapter[] trails={
        new Chapter("最初的脚印",4,1,2,3,4),
        new Chapter("风雪与火光",0,5,6,7,8,9,10),
        new Chapter("云端入梦",2,11,12,13,14,15,16),
        new Chapter("林间来信",4,17,18,19,20),
        new Chapter("奇妙旅程",3,21,22,23,24,25,26),
        new Chapter("掠水留光",3,27,28,29,30,31,32)
    };
    static readonly Chapter[] flairs={
        new Chapter("身边的小惊喜",0,1,2,3,4,5,6),
        new Chapter("追逐星光",2,7,8,9,10,11,12),
        new Chapter("风里有故事",3,13,14,15,16,17,18),
        new Chapter("海底来信",3,19,20,21,22,23,24)
    };
    static string Display(Series series,int v){
        return series==Series.Pets?CardTide.Name(v):series==Series.Trails?CardTracks.Name(v):CardFlairs.Name(v);
    }
    static string Note(Series series,int v){
        string note=series==Series.Pets?CardTide.Description(v):series==Series.Trails?CardTracks.Description(v):CardFlairs.Description(v);
        return note.TrimEnd('。');
    }
    static Rectangle Tile(Series series,int i,int num){
        int columns=series==Series.Trails?2:3;
        int rows=num/columns;
        int width=(1800+24)/columns-24,height=(878+24)/rows-24;
        return new Rectangle(60+(i%columns)*(width+24),150+(i/columns)*(height+24),width,height);
    }
    sealed class Encoder : IDisposable
    {
        readonly byte[] bytes=new byte[W*H*4];
        readonly Process encoder;
        readonly Stream stream;
        internal Encoder(string program,string output){
            if(!File.Exists(program))throw new FileNotFoundException(program);
            var info=new ProcessStartInfo(program,"-loglevel error -y -f rawvideo -pixel_format bgra -video_size 1920x1080 -framerate 30 -i pipe:0 -an -c:v libx264 -threads 5 -preset veryfast -crf 15 -pix_fmt yuv420p -movflags +faststart \""+output+"\""){
                UseShellExecute=false,RedirectStandardInput=true,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};
            encoder=Process.Start(info);stream=encoder.StandardInput.BaseStream;
        }
        internal void Put(Bitmap frame){
            var data=frame.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,frame.PixelFormat);
            try{Marshal.Copy(data.Scan0,bytes,0,bytes.Length);}
            finally{frame.UnlockBits(data);}
            stream.Write(bytes,0,bytes.Length);
        }
        public void Dispose(){
            stream.Dispose();encoder.WaitForExit();
            int code=encoder.ExitCode;encoder.Dispose();
            if(code!=0)throw new InvalidOperationException("encode failed "+code);
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            string area=Path.GetFullPath(args[0]);
            Directory.CreateDirectory(area);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(area,Guid.NewGuid().ToString("N")));
            Series series=args[1]=="pets"?Series.Pets:args[1]=="trails"?Series.Trails:Series.Flairs;
            string program=args[2];
            bool proof=args.Length>3&&args[3]=="proof";
            int only=args.Length>4?int.Parse(args[4]):-1;
            if(args[1]=="swim"||args[1]=="shore"||args[1]=="flight")
                Aquarium(area,program,proof,only,args[1]=="shore",args[1]=="flight");
            else Make(area,series,program,proof,only);
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static void Make(string area,Series series,string program,bool proof,int only){
        Chapter[] list=series==Series.Pets?pets:series==Series.Trails?trails:flairs;
        string stem=series==Series.Pets?"01-companions":series==Series.Trails?"02-trails":"03-flairs";
        int count=series==Series.Pets?CardTide.Count:series==Series.Trails?CardTracks.Count:CardFlairs.Count;
        int frames=series==Series.Pets?180:series==Series.Trails?189:198;
        var shown=new bool[count+1];
        foreach(var ch in list)foreach(int v in ch.Values){
            if(v<1||v>count||shown[v])throw new InvalidOperationException("invalid entry "+v);
            shown[v]=true;
        }
        for(int v=1;v<=count;v++)if(!shown[v])throw new InvalidOperationException("missing "+v);
        var watch=Stopwatch.StartNew();
        using(var encoder=proof?null:new Encoder(program,Path.Combine(area,stem+".mp4")))
        using(var page=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var last=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(page))
        using(var previous=Graphics.FromImage(last))
        using(var fade=new ImageAttributes()){
            PenKit.Quality(g);
            var opacity=new ColorMatrix();
            for(int p=0;p<list.Length;p++){
                if(only>=0&&p!=only)continue;
                Chapter chapter=list[p];
                var items=new Lane[chapter.Values.Length];
                using(var backdrop=Backdrop(series,chapter,p,list.Length,count)){
                    try{
                        for(int i=0;i<items.Length;i++)
                            items[i]=new Lane(series,chapter.Values[i],i,Tile(series,i,items.Length));
                        Parallel.For(0,items.Length,i=>items[i].Measure(frames));
                        for(int n=0;n<frames;n++){
                            bool poster=n==(series==Series.Trails?69:series==Series.Pets?20:27);
                            bool action=n==(series==Series.Trails?156:series==Series.Pets?69:74);
                            if(proof&&!poster&&!action){
                                if(series==Series.Trails)for(int i=0;i<items.Length;i++)items[i].Step(n);
                                continue;
                            }
                            Parallel.For(0,items.Length,i=>items[i].Draw(n));
                            g.DrawImageUnscaled(backdrop,0,0);
                            foreach(var item in items)g.DrawImageUnscaled(item.Panel,item.Box.Location);
                            Progress(g,p,list.Length,n/(float)(frames-1));
                            if(p>0&&n<11&&!proof){
                                opacity.Matrix33=(float)(1-Ease.Smooth((n+1)/12.0));
                                fade.SetColorMatrix(opacity);
                                g.DrawImage(last,new Rectangle(0,0,W,H),0,0,W,H,GraphicsUnit.Pixel,fade);
                            }
                            g.Flush();
                            if(poster||action){
                                string file=stem+"-"+(p+1)+(poster?"a":"b")+".png";
                                page.Save(Path.Combine(area,file),ImageFormat.Png);
                            }
                            if(!proof)encoder.Put(page);
                        }
                        previous.DrawImageUnscaled(page,0,0);previous.Flush();
                        foreach(var item in items)item.Verify();
                    }finally{
                        foreach(var item in items)if(item!=null)item.Dispose();
                    }
                }
                Console.WriteLine("{0} {1}/{2} {3} {4:F1}s",stem,p+1,list.Length,chapter.Header,watch.Elapsed.TotalSeconds);
            }
        }
    }
}
#endif
