#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Pocket;

// Run with a scratch directory and optionally --desktop or --wardrobe. The album, renderer
// and desktop pixels are off-screen. No shell, overlay, user data or audio.
internal sealed partial class Cat
{
    internal struct FitMask
    {
        internal int Hat,Neck,Edge;
        internal double X,Y;
    }
    static bool FitHat(int n){
        return n>=HBase&&n<=HGlow||n>=HatCloth&&n<=HatLight||n==HatDark;
    }
    static bool FitNeck(int n){
        return n>=NBase&&n<=NGlow||n>=Cloth&&n<=Charm||n==NeckDark;
    }
    internal FitMask MeasureFit(){
        FitMask mask=new FitMask();double z=0;
        for(int y=yMin;y<=yMax;y++){
            for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
                if(FitHat(parts[i])){mask.Hat++;mask.X+=x;mask.Y+=y;z+=depth[i];}
                else if(FitNeck(parts[i]))mask.Neck++;
                else continue;
                if(x<=radius+1||x>=w-radius-2||y<=radius+1||y>=h-radius-2)mask.Edge++;
            }
        }
        if(mask.Hat>0){
            // A head shake moves the hat in screen space by design.
            // Track the visible surface in the head's own coordinates.
            var center=new V((mask.X/mask.Hat+.5)/samples-X0,
                (mask.Y/mask.Hat+.5)/samples-Y0,z/mask.Hat);
            V local=face.Inverse(center-head);
            mask.X=local.x;mask.Y=local.y;
        }
        return mask;
    }
    // Compare eye pixels in the same pose with and without the garments.
    // Some eyes are laid out on the skull, others have raised lids.
    internal void FitEyes(List<int> eyes){
        eyes.Clear();
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int n=parts[i];
            if(tide==0){
                if(n==WEye)eyes.Add(i);
                continue;
            }
            if(n==TSkull){
                V q=face.Inverse(new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i])-head);
                int dye=TideFossil?TideFossilMask(q):TideFlight?TideBirdMask(q):TideWaterMask(q);
                if(dye==TEye||dye==TGlint||dye==TJet)eyes.Add(i);
            }else if(n==TEye||n==TGlint)eyes.Add(i);
            else if(n==TJet){
                V q=face.Inverse(new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i])-head);
                if(Math.Abs(q.x)>3&&q.y>-1.8&&q.z>2)eyes.Add(i);
            }
        }
    }
    internal double Occluded(List<int> eyes){
        int hits=0;
        foreach(int i in eyes)if(FitHat(parts[i])||FitNeck(parts[i]))hits++;
        return hits/(double)Math.Max(1,eyes.Count);
    }
}

internal sealed partial class CardRoom
{
    internal void FitCheck(string dest){
        int count=0,covered=0,missing=0,edges=0;
        var eyes=new List<int>();
        using(var file=new StreamWriter(Path.Combine(dest,"wardrobe.csv"),false,new UTF8Encoding(true)))
        using(var frame=new Bitmap(267,267))
        using(var g=Graphics.FromImage(frame)){
            PenKit.Quality(g);
            file.WriteLine("model,angle,hat,neck,hatPixels,neckPixels,eyes,covered,cropped");
            var models=new List<Tuple<string,int,PetLook>>();
            foreach(int n in CardWearFitChecks.Marine)
                models.Add(Tuple.Create("T"+n,CardTide.BaseId(n),CardTide.Look(n)));
            for(int id=AnimalBook.First;id<Cat.CoatCount;id++){
                var frog=AnimalBook.Get(id);
                if(frog!=null&&frog.Kind=="frog")models.Add(Tuple.Create("A"+id,id,PetLook.Original(id)));
            }
            if(models.Count<CardWearFitChecks.Marine.Length+3)throw new InvalidDataException("Missing frog packs");
            foreach(var entry in models){
                int id=entry.Item2;
                PetLook original=entry.Item3;
                int a=0;
                foreach(double angle in new[]{0,-.32,-1.36,-2.93}){
                    entered=0;now=.23+a*.82;mx=315+(float)(260*Math.Sin(now*1.3));
                    var box=new RectangleF(0,0,267,267);
                    ResetFrame();
                    MovingPet(g,id,original,box,angle,RewardKind.Head,false);
                    renderer.FitEyes(eyes);
                    for(int k=0;k<CardWear.HeadCount+4;k++){
                        var v=original;
                        int hat=CardWearFitChecks.Hat(k),neck=CardWearFitChecks.Neck(k);
                        Rewards.Wear(ref v,RewardKind.Head,hat);Rewards.Wear(ref v,RewardKind.Neck,neck);
                        ResetFrame();g.Clear(Color.Transparent);
                        MovingPet(g,id,v,box,angle,RewardKind.Head,false);
                        var m=renderer.MeasureFit();
                        double loss=renderer.Occluded(eyes);
                        if(m.Edge>0)edges++;
                        if(a<3&&(m.Hat==0||m.Neck==0))missing++;
                        if(a<3&&eyes.Count>=16&&loss>.05)covered++;
                        file.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7:F4},{8}",entry.Item1,a,hat,neck,m.Hat,m.Neck,eyes.Count,loss,m.Edge);
                        count++;
                    }
                    a++;
                }
            }
        }
        Console.WriteLine("Wardrobe: {0} poses, {1} missing front, diagonal or side, {2} eyes obscured >5%, {3} cropped",
            count,missing,covered,edges);
        if(missing+covered+edges!=0)throw new InvalidDataException("See wardrobe.csv");
    }
}

internal static class CardWearFitChecks
{
    internal static readonly int[] Marine={CardTide.Dolphin,CardTide.Humpback,CardTide.Manta,
        CardTide.Clownfish,CardTide.Salamander,CardTide.Fiddler,CardTide.Dragonfly,CardTide.Narwhal,
        CardTide.Mudskipper,CardTide.HornedFrog,CardTide.Croc,CardTide.Lobster,CardTide.Sunfish,
        CardTide.Hammerhead,CardTide.Manatee};
    internal static int Hat(int i){
        return i<CardWear.HeadCount?i+1:101+i-CardWear.HeadCount;
    }
    internal static int Neck(int i){
        int n=CardWear.NeckCount+4;
        int k=(i+n/2)%n;
        return k<CardWear.NeckCount?k+1:101+k-CardWear.NeckCount;
    }
    static string Picture(Cat lens,Graphics canvas,Bitmap stamp,bool top,int value){
        canvas.Clear(Color.Transparent);
        lens.WearPreview(canvas,new RectangleF(0,0,stamp.Width,stamp.Height),top,value,.43,true);
        canvas.Flush();
        using(var bits=new MemoryStream()){
            stamp.Save(bits,ImageFormat.Png);
            return Convert.ToBase64String(bits.GetBuffer(),0,(int)bits.Length);
        }
    }
    static int Find(GroveKind kind){
        for(int id=AnimalBook.First;id<Cat.CoatCount;id++){
            var spec=AnimalBook.Get(id);
            if(spec!=null&&spec.Guest==kind)return id;
        }
        throw new InvalidDataException("Missing reference pack "+kind);
    }
    static void Lens(){
        int count=0;
        var ids=new[]{Find(GroveKind.Hermit),AnimalBook.First+7,Find(GroveKind.Shark),
            CardTide.BaseId(CardTide.Manta),CardMyths.BaseId(CardMyths.Merling),
            CardHome.BaseId(CardHome.Beagle),CardTide.BaseId(CardTide.Sunfish)};
        var pets=new[]{PetLook.Original(ids[0]),PetLook.Original(ids[1]),PetLook.Original(ids[2]),
            CardTide.Look(CardTide.Manta),CardMyths.Look(CardMyths.Merling),CardHome.Look(CardHome.Beagle),CardTide.Look(CardTide.Sunfish)};
        using(var stamp=new Bitmap(184,184))
        using(var g=Graphics.FromImage(stamp))
        using(var clean=new Cat(2))using(var borrowed=new Cat(2)){
            PenKit.Quality(g);
            foreach(bool top in new[]{true,false}){
                int max=top?CardWear.HeadCount:CardWear.NeckCount;
                for(int i=0;i<max+4;i++){
                    int value=i<max?i+1:101+i-max;
                    string reference=Picture(clean,g,stamp,top,value);
                    for(int j=0;j<pets.Length;j++){
                        var state=g.Save();g.TranslateTransform(92,142);
                        borrowed.Preview=pets[j];borrowed.Draw(g,ids[j],Moves.Sit(.77,false),.77);
                        g.Restore(state);borrowed.ReleasePicture();
                        if(Picture(borrowed,g,stamp,top,value)!=reference)
                            throw new InvalidDataException("Reused lens altered "+(top?"hat ":"neck ")+value+" after "+ids[j]);
                        count++;
                    }
                }
            }
        }
        Console.WriteLine("Postcards: {0} identical new/reused lens pairs",count);
    }

    const int Side=304,Tile=204,Row=184;
    static int Subject(int k,out PetLook value,out string name){
        if(k<Marine.Length){
            int tide=Marine[k];
            value=CardTide.Look(tide);name=CardTide.Name(tide);
            return CardTide.BaseId(tide);
        }
        k-=Marine.Length;
        GroveKind[] coast={GroveKind.Otter,GroveKind.Platypus,GroveKind.Hermit,
            GroveKind.Beaver,GroveKind.Shark,GroveKind.Seal,GroveKind.Jellyfish};
        if(k<coast.Length){
            int id=Find(coast[k]);value=PetLook.Original(id);name=AnimalBook.Get(id).Label;
            return id;
        }
        k-=coast.Length;
        if(k==0||k==1||k==2||k==3){
            int id=k==0?0:AnimalBook.First+(k==1?4:k==2?6:7);
            value=PetLook.Original(id);name=id==0?"黑猫":AnimalBook.Get(id).Label;
            return id;
        }
        int[] breeds={CardHome.Papillon,CardHome.Corgi,CardHome.Fold,CardHome.BatFox,
            CardHome.Sphynx,CardHome.Retriever,CardHome.Persian,CardHome.Wolf,
            CardHome.Donkey,CardHome.Pony,CardHome.Poodle,CardHome.Lynx};
        int n=breeds[(k-4)%breeds.Length];
        value=CardHome.Look(n);name=CardHome.Name(n);return CardHome.BaseId(n);
    }
    // A continuous chase across the waterline, a smooth return, then
    // enough time for the swimming solver to blend back to a rest.
    static FrameInput Motion(int id,bool chase,int i){
        const double fps=30;
        double t=i/fps,x=360,y=310;
        if(chase){
            x+=318*Ease.Bound(t-.6,0,2.54);
            double progress=Ease.Limit((t-3.14)/.9);
            double r=318*.9/Math.PI;
            x+=r*Math.Sin(progress*Math.PI)-318*Ease.Bound(t-4.04,0,1.67);
            y+=r*Axes.Below*(1-Math.Cos(progress*Math.PI));
        }
        string demo=chase?"":i==7?"earScratch":i==86?"peekBug":i==176?"wash":"";
        return new FrameInput{time=t,dt=1/fps,reset=i==0,animal=id,x=x,y=y,gazeX=x,gazeY=y,
            width=1760,height=820,unit=1,guided=true,tether=chase,classic=!chase,
            face=chase?0:.54*Math.Sin(1.32*t),lockX=x,lockY=y,reach=38,demo=demo,suppressIdle=true};
    }

    static void Direct(string dest,IntPtr buffer){
        int count=0,cropped=0,abrupt=0,diving=0;
        using(var frame=new Bitmap(Side,Side,Side*4,PixelFormat.Format32bppPArgb,buffer))
        using(var canvas=Graphics.FromImage(frame))
        using(var result=new Bitmap(Tile*6,Row*6))
        using(var page=Graphics.FromImage(result))
        using(var font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var model=new Cat(2))
        using(var csv=new StreamWriter(Path.Combine(dest,"desktop.csv"),false,new UTF8Encoding(true))){
            csv.WriteLine("pet,hat,neck,frame,state,yaw,roll,headPixels,neckPixels,edge,jump");
            PenKit.Quality(canvas);PenKit.Quality(page);
            int[] wet={12,42,61,100,131,206},dry={14,37,71,113,131,199};
            int max=CardWear.HeadCount+4;
            for(int k=0;k<max;k++){
                PetLook v;string name;
                int id=Subject(k,out v,out name);
                var animal=AnimalBook.Get(id);
                int h=Hat(k),c=Neck(k);
                Rewards.Wear(ref v,RewardKind.Head,h);Rewards.Wear(ref v,RewardKind.Neck,c);
                if(!Rewards.ValidLook(id,v))throw new InvalidDataException(name+" invalid combination");
                var actor=new Kitten();actor.CardRider(v,true);
                bool chase=k<Marine.Length+7||animal!=null&&ShoreMotion.Candidate(animal);
                int y=k%6*Row;
                if(y==0)page.Clear(Color.FromArgb(248,244,237));
                if(k%2==1)page.FillRectangle(Brushes.AliceBlue,0,y,result.Width,Row);
                page.DrawString(name+"   "+h+" / "+c,font,Brushes.MidnightBlue,9,y+3);
                model.Preview=v;
                Cat.FitMask previous=new Cat.FitMask();
                for(int i=0;i<224;i++){
                    FrameInput f=Motion(id,chase,i);actor.Step(f);
                    var p=actor.pose;
                    model.CardState=actor.state;model.CardSeconds=actor.CardSeconds;
                    canvas.Clear(Color.Transparent);canvas.Flush();
                    model.DrawDirect(buffer,Side,canvas,Side*.5f,Side*.67f,1.18f,id,p,f.time);
                    var mask=model.MeasureFit();
                    if(mask.Edge>0)cropped++;
                    if(p.shoreSwim>.9&&Math.Abs(p.roll)>1.9)diving++;
                    double dx=mask.X-previous.X,dy=mask.Y-previous.Y;
                    double jump=previous.Hat<120||mask.Hat<120?0:Math.Sqrt(dx*dx+dy*dy);
                    if(jump>8)abrupt++;
                    csv.WriteLine("{0},{1},{2},{3},{4},{5:F3},{6:F3},{7},{8},{9},{10:F3}",
                        name,h,c,i,actor.state,p.yaw,p.roll,mask.Hat,mask.Neck,mask.Edge,jump);
                    int shot=Array.IndexOf(chase?wet:dry,i);
                    if(shot>=0){
                        var rect=new Rectangle(shot*Tile,y+14,Tile,Row-16);
                        page.SetClip(rect);page.DrawImageUnscaled(frame,rect.Left+(Tile-Side)/2,y-60);page.ResetClip();
                    }
                    previous=mask;count++;
                }
                if((k+1)%6==0||k+1==max){
                    page.Flush();
                    var box=new Rectangle(0,0,result.Width,y+Row);
                    using(var strip=result.Clone(box,result.PixelFormat))
                        strip.Save(Path.Combine(dest,"direct-"+(1+k/6)+".png"),ImageFormat.Png);
                }
            }
        }
        Console.WriteLine("Desktop: {0} poses, {1} cropped, {2} otter back-glide frames, {3} large local silhouette shifts",
            count,cropped,diving,abrupt);
        if(cropped!=0||diving==0||abrupt!=0)throw new InvalidDataException("See desktop.csv");
    }

    [STAThread] static int Main(string[] args){
        IntPtr dib=IntPtr.Zero;
        try{
            System.Threading.Thread.CurrentThread.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;
            if(args.Length<1||args.Length>2||args.Length==2&&args[1]!="--desktop"&&args[1]!="--wardrobe")
                throw new ArgumentException("CardWearFitChecks.exe outputDir [--desktop | --wardrobe]");
            string dest=Path.GetFullPath(args[0]);
            Directory.CreateDirectory(dest);
            string local=Path.Combine(dest,Guid.NewGuid().ToString("N"));
            string packs=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions");
            PawCatalog.Publish(new CompanionLibrary(packs).Scan());
            Outfits.Load(local);CardCloset.Live=new CardCloset(local);
            if(Array.IndexOf(args,"--desktop")<0){
                Lens();
                using(var room=new CardRoom(new CardBook(local,new Random(70)),false,0,0,CardCloset.Live))
                    room.FitCheck(dest);
            }
            if(Array.IndexOf(args,"--wardrobe")<0){
                dib=Marshal.AllocHGlobal(Side*Side*4);Direct(dest,dib);
            }
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{if(dib!=IntPtr.Zero)Marshal.FreeHGlobal(dib);CardWear.ReleasePreview();}
    }
}
#endif
