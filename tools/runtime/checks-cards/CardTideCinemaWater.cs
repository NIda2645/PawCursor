#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Pocket;

internal static partial class CardTideCinema
{
    // This reel uses the same timestamped path as CardTideSwimChecks. There
    // is no camera capture, pointer movement or control of a running pet.
    const int WaterFrames=283,WaterTop=154,WaterRow=286;
    static readonly Chapter[] water={
        new Chapter("海湾晨光",0,9,10,22),
        new Chapter("珊瑚浅滩",1,13,11,16),
        new Chapter("潮汐之间",2,15,23,33),
        new Chapter("水草深处",3,21,36,31),
        new Chapter("远洋洄游",4,12,34,35),
        new Chapter("深海微光",5,40,41,42)
    };
    static readonly Chapter[] coastGroups={
        new Chapter("溪流三友",0,1,2,3),new Chapter("浪花边上",1,4,5)
    };
    static readonly string[] coastNames={"","鸭嘴兽","水獭","河狸","企鹅","寄居蟹"};
    static readonly string[] coastMoves={"","前蹼轮划","仰泳片刻","宽尾掌舵","双鳍齐划","贴底横行"};
    static readonly int[] coastTrails={0,3,27,2,28,29};
    static int CoastId(int n){
        GroveKind guest=n==1?GroveKind.Platypus:n==2?GroveKind.Otter:n==3?GroveKind.Beaver:
            n==5?GroveKind.Hermit:GroveKind.None;
        for(int id=AnimalBook.First;id<Cat.CoatCount;id++){
            var a=AnimalBook.Get(id);
            if(a!=null&&(n==4?a.Group=="penguin":a.Guest==guest))return id;
        }
        throw new InvalidOperationException("missing "+coastNames[n]);
    }
    sealed class School : IDisposable
    {
        const int Size=740;
        readonly IntPtr bits;
        readonly Cat model;
        readonly Kitten kitten=new Kitten();
        readonly int id,value,row,lane,style;
        readonly CardTrailRun trail;
        readonly CardTrailInk brush;
        readonly Graphics g;
        readonly PetLook look;
        readonly Bitmap dib;
        readonly float zoom,yCenter,xCenter;
        int ox,oy;
        // Choose a single framing scale from every frame of the real
        // pursuit, so a fast tail, long horn or deep fin never gets cut.
        internal School(int v,int i,bool coast,int lanes,bool sky){
            value=v;row=i;lane=WaterRow*3/lanes;
            if(sky){
                id=AirId(v);look=skyTide[v]>0?CardTide.Look(skyTide[v]):PetLook.Original(id);
                style=skyTrails[v];
            }else{
                id=coast?CoastId(v):CardTide.BaseId(v);look=coast?PetLook.Original(id):CardTide.Look(v);
                style=coast?coastTrails[v]:0;
            }
            look.CardTrail=(byte)style;
            kitten.CardRider(look,false);
            if(style>0){trail=new CardTrailRun();brush=new CardTrailInk();}
            const int side=228;
            IntPtr pixels=Marshal.AllocHGlobal(side*side*4);
            Rectangle bounds=Rectangle.Empty;
            try{
                using(var frame=new Bitmap(side,side,side*4,PixelFormat.Format32bppPArgb,pixels))
                using(var screen=Graphics.FromImage(frame))
                using(var probe=new Cat(1)){
                    var follower=new Kitten();follower.CardRider(look,false);probe.Preview=look;
                    for(int n=0;n<WaterFrames;n++){
                        var frameInput=CardTideSwimChecks.PathFrame(id,n);
                        follower.Step(frameInput);
                        screen.Clear(Color.Transparent);screen.Flush();
                        probe.CardState=follower.state;probe.CardSeconds=follower.CardSeconds;
                        probe.DrawDirect(pixels,side,screen,114,160,1,id,follower.pose,frameInput.time);
                        Rectangle r=Extent(pixels,side);
                        if(r.IsEmpty)throw new InvalidOperationException("invisible swimmer "+v);
                        bounds=bounds.IsEmpty?r:Rectangle.Union(r,bounds);
                    }
                }
            }finally{Marshal.FreeHGlobal(pixels);}
            zoom=Math.Min(lanes==2?4.18f:3.41f,Math.Min((lanes==2?397f:326f)/bounds.Width,(lane-60f)/bounds.Height));
            xCenter=(bounds.Left+bounds.Right)*.5f-114;
            yCenter=(bounds.Top+bounds.Bottom)*.5f-160;
            bits=Marshal.AllocHGlobal(Size*Size*4);
            dib=new Bitmap(Size,Size,Size*4,PixelFormat.Format32bppPArgb,bits);
            g=Graphics.FromImage(dib);PenKit.Quality(g);
            model=new Cat(4);model.Preview=look;
        }
        static unsafe Rectangle Extent(IntPtr bits,int size){
            uint* source=(uint*)bits;
            int x0=size,y0=size,x1=-1,y1=-1;
            for(int y=0;y<size;y++){
                int x=0;
                for(;x<size;x++)if((source[y*size+x]>>24)>39)break;
                if(x==size)continue;
                x0=Math.Min(x0,x);y0=Math.Min(y0,y);y1=y;
                for(x=size-1;x>=0;x--)if((source[y*size+x]>>24)>39)break;
                x1=Math.Max(x1,x);
            }
            return x1<0?Rectangle.Empty:Rectangle.FromLTRB(x0,y0,x1+1,y1+1);
        }
        internal void Step(int n){
            var f=CardTideSwimChecks.PathFrame(id,n);
            kitten.Step(f);
            model.CardState=kitten.state;model.CardSeconds=kitten.CardSeconds;
            float x=470+1.365f*((float)kitten.x-390)-zoom*xCenter;
            float y=WaterTop+(row+.5f)*lane+.338f*((float)kitten.y-415)-zoom*yCenter;
            if(trail!=null){
                // Follow the fast leg with the camera. Keep the slow part at
                // real scale, so a planted foot never slides across the lane.
                float dx=(float)kitten.x-390;
                float stride=Math.Min(zoom,3.08f);
                float fast=(1130-177*stride)/735;
                float path=dx<177?stride*dx:177*stride+fast*(dx-177);
                x=494+path-zoom*xCenter;
                var wake=CardTracks.Wake(id,look.Buddy,look.Myth,kitten.pose);
                trail.Advance(style,f.time,x,y,zoom,1.86f,kitten.state,n==0,wake);
            }
            ox=(int)Math.Round(x-Size*.5f);oy=(int)Math.Round(y-Size*.7f);
            g.Clear(Color.Transparent);g.Flush();
            model.DrawDirect(bits,Size,g,x-ox,y-oy,zoom,id,kitten.pose,f.time);
            Rectangle r=Extent(bits,Size);r.Offset(ox,oy);
            int top=WaterTop+row*lane;
            if(r.IsEmpty||r.Top<top+3||r.Bottom>top+lane-3||r.Left<268||r.Right>W-27)
                throw new InvalidOperationException("swim extent "+value+" frame "+n+" "+r);
        }
        internal void Show(Graphics canvas,int n){
            if(trail!=null){
                var state=canvas.Save();
                canvas.SetClip(new Rectangle(268,WaterTop+row*lane,W-277,lane));
                trail.Paint(canvas,brush,new Rectangle(0,0,W,H),n/(double)Fps,Point.Empty,1.86f);
                canvas.Restore(state);
            }
            canvas.DrawImageUnscaled(dib,ox,oy);
        }
        public void Dispose(){
            if(brush!=null)brush.Dispose();
            model.Dispose();g.Dispose();dib.Dispose();Marshal.FreeHGlobal(bits);
        }
    }
    static void Aquarium(string area,string program,bool proof,int only,bool coast,bool sky){
        string stem=sky?"06-flight":coast?"05-shore":"04-swimming";
        Chapter[] groups=sky?skyGroups:coast?coastGroups:water;
        var shown=new bool[CardTide.Count+1];
        foreach(var ch in water)foreach(int v in ch.Values){
            if(!CardTide.Swims(v)||shown[v])throw new InvalidOperationException("invalid swimmer "+v);
            shown[v]=true;
        }
        for(int i=1;i<shown.Length;i++)if(shown[i]!=CardTide.Swims(i))throw new InvalidOperationException("missing "+i);
        using(var encoder=proof?null:new Encoder(program,Path.Combine(area,stem+".mp4")))
        using(var page=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var prior=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(page))
        using(var pg=Graphics.FromImage(prior))
        using(var fade=new ImageAttributes()){
            var opacity=new ColorMatrix();PenKit.Quality(g);
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            for(int p=0;p<groups.Length;p++){
                if(only>=0&&p!=only)continue;
                var group=groups[p];
                using(var backdrop=sky?SkyArt(group):WaterArt(group,coast)){
                    var fish=new School[group.Values.Length];
                    try{
                        Parallel.For(0,fish.Length,i=>fish[i]=new School(group.Values[i],i,coast,fish.Length,sky));
                        for(int n=0;n<WaterFrames;n++){
                            Parallel.For(0,fish.Length,i=>fish[i].Step(n));
                            bool still=n==58||n==(coast||sky?121:118)||n==145||n==266;
                            if(proof&&!still)continue;
                            g.DrawImageUnscaled(backdrop,0,0);
                            if(sky)SkyLight(g,p,n);else WaterLight(g,p,n,coast);
                            for(int i=0;i<fish.Length;i++)fish[i].Show(g,n);
                            Progress(g,p,groups.Length,n/(WaterFrames-1f));
                            if(p>0&&n<11&&!proof){
                                opacity.Matrix33=(float)(1-Ease.Smooth((n+1)/12.0));
                                fade.SetColorMatrix(opacity);
                                g.DrawImage(prior,new Rectangle(0,0,W,H),0,0,W,H,GraphicsUnit.Pixel,fade);
                            }
                            g.Flush();
                            if(still)page.Save(Path.Combine(area,stem+"-"+(p+1)+"-"+n+".png"),ImageFormat.Png);
                            if(!proof)encoder.Put(page);
                        }
                        pg.DrawImageUnscaled(page,0,0);pg.Flush();
                    }finally{foreach(var item in fish)if(item!=null)item.Dispose();}
                }
                Console.WriteLine("{0} {1}/{2} {3}",stem,p+1,groups.Length,group.Header);
            }
        }
    }
}
#endif
