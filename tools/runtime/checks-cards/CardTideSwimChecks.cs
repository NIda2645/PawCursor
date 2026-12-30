#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Pocket;

// Drive the real pointer follower and the desktop's premultiplied alpha
// render path offscreen. This never captures or touches the live desktop.
internal sealed partial class Cat
{
    // Follow the connected silhouette from the shell. A detached leg can
    // survive a bounding-box test even when there is a visible gap at its tip.
    internal int HermitGaps(int[] queue,int[] marks){
        int first=0,after=0,tips=0;
        Array.Clear(marks,0,w*h);
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            if(parts[i]==MicroShell){marks[i]=1;queue[after++]=i;}
            if(parts[i]==WFoot)tips++;
        }
        if(after==0)throw new InvalidOperationException("empty hermit shell");
        while(first<after){
            int at=queue[first++];
            for(int row=-w;row<=w;row+=w)for(int dx=-1;dx<=1;dx++){
                int i=at+row+dx;
                if(marks[i]!=0||parts[i]==0)continue;
                marks[i]=1;queue[after++]=i;
                if(parts[i]==WFoot)tips--;
            }
        }
        return tips;
    }
    internal double ShoreLow(bool hat){
        if(xMin<=radius||yMin<=radius||xMax>=w-radius-1||yMax>=h-radius-1)
            throw new InvalidOperationException("clipped shore model "+coat);
        double low=999;int cap=0;
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            if(parts[i]==0)continue;
            if(parts[i]>=HBase&&parts[i]<=HGlow)cap++;
            double height=new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up);
            low=Math.Min(low,height);
        }
        if(low>100||double.IsNaN(low)||hat&&cap==0)
            throw new InvalidOperationException("missing shore silhouette "+coat+" "+cap);
        return low;
    }
    internal int ShoreRaster {get{return w*h;}}
    internal void SwimMetrics(out double drive,out double turn,out double low,out double headY,out double drift){
        if(tide==0||!CardTide.Swims(tide)||p.ground>.01)throw new InvalidOperationException("grounded swim model");
        for(int i=0;i<4;i++)
            if(paws[i].Dot(Axes.Camera.up)<=25||pawCenters[i].Dot(Axes.Camera.up)<=25)
                throw new InvalidOperationException("foot contact "+tide);
        if(xMin<=radius||yMin<=radius||xMax>=w-radius-1||yMax>=h-radius-1)
            throw new InvalidOperationException("clipped swim model "+tide);
        drive=tideDrive;turn=tideTurn;drift=tideBuoy;
        headY=head.Dot(Axes.Camera.up);low=200;
        for(int y=yMin;y<=yMax;y++)
            for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
                if(parts[i]<TBody||parts[i]>THoney)continue;
                double floor=new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up);
                low=Math.Min(low,floor);
            }
        if(low>100||double.IsNaN(low))throw new InvalidOperationException("no swim model "+tide);
    }
}
internal static class CardTideSwimChecks
{
    const int D=408,Fps=30,End=282,TW=286,TH=244,Left=151,Top=98;
    const float Unit=1.77f;
    static readonly int[] frames={58,118,145,167,208,266};
    static readonly string[] headings={"慢游","快游","转身","折返","滑行","停下浮沉"};
    static void Check(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
    internal static FrameInput PathFrame(int id,int f){
        double t=f/(double)Fps;
        double x=390,y=390;
        if(t<2.58)x+=Math.Max(0,t-.45)*86;
        else{
            x+=2.13*86;
            double a=Math.Min(.4,t-2.58);
            x+=86*a+(.5/.4)*(385-86)*a*a;
            x+=385*Ease.Bound(t-2.98,0,1.42);
            if(t>=4.4){
                double theta=Math.PI*Ease.Limit((t-4.4)/.72),r=385*.72/Math.PI;
                x+=r*Math.Sin(theta);y+=r*Axes.Below*(1-Math.Cos(theta));
                x-=385*Ease.Bound(t-5.12,0,1.03);
                double b=Ease.Bound(t-6.15,0,.85);
                x-=385*(b-.5*b*b/.85);
            }
        }
        return new FrameInput{time=t,dt=1.0/Fps,x=x,y=y,width=1760,height=820,unit=1,animal=id,
            reset=f==0,guided=true,tether=true,reach=38,gazeX=x,gazeY=y,demo="",suppressIdle=true};
    }
    static readonly int[] reference=new int[D*D];
    static unsafe void CheckUnplanted(Cat peer,Graphics paint,IntPtr dib,int id,Posture pose,double t){
        Marshal.Copy(dib,reference,0,reference.Length);
        // Elevate and reverse all four support targets. A rendered swimmer
        // without an explicit tap must be completely insensitive to these.
        for(int k=0;k<4;k++)pose.Put(k,new V(k%2==0?-39:42,37+4*k,29-15*k));
        paint.Clear(Color.Transparent);paint.Flush();
        peer.DrawDirect(dib,D,paint,D*.5f,D*.7f,Unit,id,pose,t);
        int* pixels=(int*)dib;
        for(int i=0;i<reference.Length;i++)if(reference[i]!=pixels[i])
            throw new InvalidOperationException("step target changed the swimming silhouette "+id+" @ "+t);
    }
    static unsafe void CellBounds(IntPtr dib,int v,int frame){
        uint* pixels=(uint*)dib;
        for(int y=0;y<D;y++)for(int x=0;x<D;x++){
            if(pixels[y*D+x]>>24<75)continue;
            int row=y+TH/2-(int)(D*.7f)+79;
            if(row<=1||row>=TH-1||Math.Abs(x-D/2)>=TW/2-1)
                throw new InvalidOperationException("crop "+v+" @ "+frame+" y="+row);
        }
    }
    static void Row(Graphics g,int row,int v,StreamWriter csv,Bitmap image,Graphics paint,IntPtr dib){
        int id=CardTide.BaseId(v);
        int y=Top+row*TH;
        using(var paper=new SolidBrush(row%2==0?Color.FromArgb(23,49,72):Color.FromArgb(215,236,239)))
        using(var ink=new SolidBrush(row%2==0?Color.FromArgb(222,249,244):Color.FromArgb(30,65,85)))
        using(var name=new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel)){
            g.FillRectangle(paper,0,y,Left+TW*6,TH);
            g.DrawString(CardTide.Name(v),name,ink,21,y+TH*.43f);
        }
        var k=new Kitten();k.CardRider(CardTide.Look(v),false);
        double peakTurn=0,slow=0,fast=0,halt=0,floor=100,minFloat=99,maxFloat=-99,prior=0,maxStep=0;
        string states="";
        using(var model=new Cat(2))
        using(var peer=new Cat(2)){
            model.Preview=peer.Preview=CardTide.Look(v);
            for(int f=0;f<=End;f++){
                var input=PathFrame(id,f);
                double t=input.time;
                k.Step(input);
                model.CardState=peer.CardState=k.state;
                model.CardSeconds=peer.CardSeconds=k.CardSeconds;
                paint.Clear(Color.Transparent);paint.Flush();
                model.DrawDirect(dib,D,paint,D*.5f,D*.7f,Unit,id,k.pose,t);
                double drive,turn,low,headY,drift;
                model.SwimMetrics(out drive,out turn,out low,out headY,out drift);
                floor=Math.Min(low,floor);
                if(f!=0)maxStep=Math.Max(maxStep,Math.Abs(headY-prior));prior=headY;
                if(f>127&&f<169)peakTurn=Math.Max(peakTurn,Math.Abs(turn));
                if(f==frames[0])slow=drive;
                if(f==frames[1])fast=drive;
                if(f>257){halt=Math.Max(halt,drive);minFloat=Math.Min(minFloat,drift);maxFloat=Math.Max(maxFloat,drift);}
                csv.WriteLine("{0}\t{1}\t{2:F4}\t{3}\t{4:F2}\t{5:F2}\t{6:F4}\t{7:F4}\t{8:F4}\t{9:F4}\t{10:F4}\t{11:F4}\t{12:F4}",
                    v,CardTide.Name(v),t,k.state,k.x,k.y,k.pose.yaw,k.pose.cradle.z,drive,turn,low,headY,drift);
                int column=Array.IndexOf(frames,f);
                if(column>=0){
                    CellBounds(dib,v,f);
                    states+=k.state+" ";
                    g.SetClip(new Rectangle(Left+column*TW,y,TW,TH));
                    g.DrawImageUnscaled(image,Left+column*TW+(TW-D)/2,y+TH/2-(int)(D*.7f)+79);
                    g.ResetClip();g.Flush();
                }
                CheckUnplanted(peer,paint,dib,id,k.pose,t);
                TallHat(model,paint,dib,CardTide.Look(v),id,k.pose,f);
            }
        }
        Console.WriteLine("{0} {1} {2} drive {3:F2}/{4:F2}/{5:F2} bank {6:F2} floor {7:F2} bob {8:F2} spike {9:F2}",
            v,CardTide.Name(v),states,slow,fast,halt,peakTurn,floor,maxFloat-minFloat,maxStep);
        Check(slow>.23&&fast>slow+.12&&halt<.1,"drive "+v);
        Check(peakTurn>.25&&maxFloat-minFloat>.4,"turn or bob "+v);
        Check(floor>1&&maxStep<2.8,"ground or jump "+v);
    }
    static void ShoreInputs(int id){
        int taps=0;
        foreach(int fps in new[]{24,60,144})for(int mode=0;mode<2;mode++)for(int key=1;key<=3;key++){
            var k=new Kitten();
            bool classic=mode==1,hit=false,entered=false,returned=false;
            int launch=(int)Math.Round(3.1*fps);
            string label=id+" "+fps+"Hz "+(classic?"classic":"tether")+" "+key;
            for(int f=0;f<7*fps;f++){
                double t=f/(double)fps;
                double x=300+263*Ease.Bound(t-1.3,0,1.08)+117*Ease.Bound(t-2.38,0,.56)
                    +288*Ease.Bound(t-2.94,0,1.84);
                // A pure pivot reaches the classic gait's maximum turn rate.
                double face=t<.28?-.5*Math.PI:.5*Math.PI;
                var input=new FrameInput{animal=id,reset=f==0,unit=1,time=1488+t,dt=1.0/fps,
                    x=x+38,y=395,width=1792,height=920,gazeX=x+38,gazeY=395,face=face,
                    guided=true,tether=!classic,classic=classic,lockX=x,lockY=395,reach=38,
                    suppressIdle=true,demo="",directHit=true,press=f==launch?key:0};
                k.Step(input);
                double w=k.pose.shoreSwim;
                if(t<1.20)Check(w==0,"swim during pivot "+label);
                if(t>1.9&&t<2.34&&w>.995)entered=true;
                if(t>2.45&&t<2.9)Check(w>.995,"mid-speed flicker "+label);
                if(k.hit!=0){
                    hit=true;Check(w<.01,"land before contact "+label);
                }
                if(t>4.3&&t<4.72&&w>.995)returned=true;
                if(t>6.27)Check(w==0&&!k.ShoreQuiet,"stuck in water "+label);
            }
            Check(hit&&entered&&returned,"missed input "+label+" "+hit+" "+entered+" "+returned);
            taps++;
        }
        Check(taps==18,"tap coverage");
    }
    static int TallHat(Cat model,Graphics paint,IntPtr dib,PetLook rider,int id,Posture p,int n){
        if(n!=30&&n!=93&&n!=113&&n!=131&&n!=145&&n!=172&&n!=209&&n!=231&&n!=265)return 0;
        foreach(int hat in new[]{28,30,32,34}){
            var dressed=rider;
            dressed.CardHead=(byte)hat;dressed.CardNeck=(byte)(25+n%8);
            model.Preview=dressed;
            paint.Clear(Color.Transparent);paint.Flush();
            model.DrawDirect(dib,D,paint,D*.5f,D*.7f,Unit,id,p,n/(double)Fps);
            model.ShoreLow(true);
        }
        model.Preview=rider;
        return 4;
    }
    static void ShoreTrial(int id,IntPtr dib,Graphics paint,StreamWriter log){
        var a=AnimalBook.Get(id);
        ShoreInputs(id);
        bool crab=a.Guest==GroveKind.Hermit;
        var action=new Kitten();
        var borrowed=new Kitten();
        var quiet=new Kitten();
        var rider=PetLook.Original(id);
        var other=new PetLook{Myth=13};
        int commits=0,dry=0,wet=0,gaps=0;
        double prior=0,wave=0,dive=0,turn=0,low=999;
        int hats=0;
        using(var native=new Cat(2))
        using(var sound=new Effects(true)){
            int[] queue=crab?new int[native.ShoreRaster]:null;
            int[] marked=crab?new int[native.ShoreRaster]:null;
            sound.SetVolume(100);
            for(int n=0;n<=End;n++){
                var f=PathFrame(id,n);
                action.CardRider(rider,false);action.Step(f);
                borrowed.CardRider(other,false);borrowed.Step(f);
                var plain=f;plain.reduced=true;
                quiet.CardRider(rider,true);quiet.Step(plain);
                Check(borrowed.pose.shoreSwim==0&&!borrowed.ShoreQuiet,"borrowed rig "+id);
                Posture p=action.pose;
                double weight=p.shoreSwim;
                Check(Math.Abs(weight-prior)<.2,"transition jump "+id+" frame "+n);
                if(weight>.12&&prior<=.12)commits++;
                prior=weight;
                CardWake wake=CardTracks.Wake(id,0,0,p);
                if(n>=30&&n<70){
                    Check(weight==0&&wake==(crab?CardWake.Glide:CardWake.Ground),"land "+id);
                    dry++;
                }
                if(n>=98&&n<=217){
                    Check(weight>.995&&action.ShoreQuiet&&wake==CardWake.Water,"lost swim "+id+" frame "+n);
                    Check(crab||p.ground==0,"ground solver "+id);
                    Check(Math.Abs(quiet.pose.roll)<.45,"reduced motion roll "+id);
                    turn=Math.Max(turn,Math.Abs(p.shoreTurn));
                    dive=Math.Max(dive,Math.Abs(p.roll));
                    wave=Math.Max(wave,Math.Abs(p.fl.y-p.fr.y)+Math.Abs(p.bl.z-p.br.z));
                    wet++;
                }
                if(n>245)Check(weight==0&&!action.ShoreQuiet,"failed landing "+id);
                native.Preview=rider;native.CardState=action.state;native.CardSeconds=action.CardSeconds;
                paint.Clear(Color.Transparent);paint.Flush();
                native.DrawDirect(dib,D,paint,D*.5f,D*.7f,Unit,id,p,f.time);
                double height=native.ShoreLow(false);
                if(crab)gaps+=native.HermitGaps(queue,marked);
                if(wet>0&&n<=217)low=Math.Min(low,height);
                hats+=TallHat(native,paint,dib,rider,id,p,n);
                log.WriteLine("{0}\t{1}\t{2}\t{3}\t{4:F4}\t{5:F4}\t{6:F4}\t{7:F4}\t{8:F4}",
                    id,n,action.state,wake,weight,p.shoreStroke,p.shoreTurn,p.roll,height);
            }
            Check(commits==1&&dry==40&&wet==120&&turn>.42,"stroke timing "+id);
            Check(crab?low<3:low>2,"floor "+id+" "+low);
            Check(gaps==0,"hermit disconnected pixels "+gaps);
            if(a.Guest==GroveKind.Otter)Check(dive>1.94,"no back glide");
            if(a.Group!="penguin")Check(wave>3,"frozen limbs "+id);
            var reset=PathFrame(id,105);reset.reset=true;action.Step(reset);
            Check(action.pose.shoreSwim==0&&!action.ShoreQuiet,"reset "+id);
            sound.CardStep(id,rider,"run",1,0,false,null,true);
            sound.CardStep(id,rider,"run",1.2,0,false,null,true);
            sound.CardStep(id,rider,"walk",1.4,0,false,null,false);
            Check(!sound.Tested.Contains("step"),"wet step "+id);
            sound.CardStep(id,rider,"idle",2,0,false,null,false);
            sound.CardStep(id,rider,"walk",3,0,false,null,false);
            sound.CardStep(id,rider,"walk",3.2,0,false,null,false);
            Check(sound.Tested.Contains("step"),"missing dry step "+id);
            Console.WriteLine("Shore {0} {1} slow {2} swim {3} turn {4:F2} low {5:F1} hat poses {6} gaps {7}",
                id,a.Guest==GroveKind.None?a.Group:a.Guest.ToString(),dry,wet,turn,low,hats,gaps);
        }
    }
    static void ShoreChecks(string path,IntPtr dib,Graphics paint){
        int n=0,groups=0;
        using(var file=new StreamWriter(Path.Combine(path,"shore-swimming.tsv"),false,new UTF8Encoding(true))){
            file.WriteLine("id\tframe\tstate\twake\tweight\tstroke\tbank\troll\tfloor");
            for(int id=AnimalBook.First;id<Cat.CoatCount;id++){
                var a=AnimalBook.Get(id);
                if(!ShoreMotion.Candidate(a))continue;
                if(a.Group!="penguin")groups++;
                ShoreTrial(id,dib,paint,file);n++;
            }
        }
        // Original packs are optional for the end user. The offline checks
        // always load the complete reference collection of signed packs.
        Check(groups==4&&n>groups,"missing shore animals");
    }
    [STAThread] static int Main(string[] args){
        IntPtr dib=IntPtr.Zero;
        try{
            System.Threading.Thread.CurrentThread.CurrentCulture=CultureInfo.InvariantCulture;
            string path=Path.GetFullPath(args[0]);
            Directory.CreateDirectory(path);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(path,Guid.NewGuid().ToString("N")));
            dib=Marshal.AllocHGlobal(D*D*4);
            using(var image=new Bitmap(D,D,D*4,PixelFormat.Format32bppPArgb,dib))
            using(var paint=Graphics.FromImage(image))
            using(var sheet=new Bitmap(Left+TW*6,Top+TH*6,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(sheet))
            using(var head=new Font("Microsoft YaHei UI",23,FontStyle.Bold,GraphicsUnit.Pixel))
            using(var secondary=new Font("Microsoft YaHei UI",15,GraphicsUnit.Pixel))
            using(var light=new SolidBrush(Color.FromArgb(118,214,225)))
            using(var csv=new StreamWriter(Path.Combine(path,"12-swimming.tsv"),false,new UTF8Encoding(true))){
                csv.WriteLine("v\tname\ttime\tstate\tx\ty\tyaw\tinput\tdrive\tturn\tfloor\theadHeight\tbuoyancy");
                PenKit.Quality(g);PenKit.Quality(paint);
                ShoreChecks(path,dib,paint);
                int n=0;
                for(int v=1;v<=CardTide.Count;v++){
                    if(!CardTide.Swims(v))continue;
                    if(n%6==0){
                        g.Clear(Color.FromArgb(15,34,52));
                        g.DrawString("水中伙伴",head,Brushes.White,20,18);
                        g.DrawString("桌面跟随   0"+(1+n/6),secondary,light,20,56);
                        for(int j=0;j<6;j++){
                            string label=headings[j];
                            int cx=Left+TW*j+TW/2;
                            g.DrawString(label,head,Brushes.White,cx-g.MeasureString(label,head).Width/2,18);
                            g.DrawString((frames[j]/(double)Fps).ToString("0.00")+" s",secondary,light,cx-24,56);
                        }
                    }
                    Row(g,n%6,v,csv,image,paint,dib);
                    csv.Flush();
                    n++;
                    if(n%6==0)sheet.Save(Path.Combine(path,"12-swimming-"+n/6+".png"),ImageFormat.Png);
                }
                Check(n==18,"update swim inventory "+n);
                Console.WriteLine("{0} desktop frames, native raster {1}",n*(End+1),Cat.PocketRasterEntry!=IntPtr.Zero);
            }
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{if(dib!=IntPtr.Zero)Marshal.FreeHGlobal(dib);}
    }
}
#endif
