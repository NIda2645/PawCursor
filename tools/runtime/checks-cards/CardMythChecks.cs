#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

// Runs entirely against an isolated runtime. The desktop is never opened.
internal static class CardMythChecks
{
    static readonly string[] poses={"sit","idle","run","sleep","pounce","roll","pet"};
    static int first=1,last=CardMyths.Count;
    static void Require(bool ok,string what){if(!ok)throw new InvalidOperationException(what);}

    static Posture Pose(int id,string state,double t,double yaw)
    {
        var spec=AnimalBook.Get(id);
        Posture pose=state=="sleep"?Moves.Sleep(t):state=="idle"?Moves.Idle(t):
            state=="roll"?Moves.Roll(t):state=="pounce"?Moves.Pounce(t,28):
            state=="pet"?Moves.Pet(t,.25,true):state=="run"?Moves.Locomotion(.8,t,spec.Dash):
            Moves.Sit(t,false);
        if(state=="walk")AnimalMotion.Travel(spec,ref pose,t,.1,spec.Dash*.4);
        else if(state=="run")AnimalMotion.Travel(spec,ref pose,t,.8,spec.Dash);
        else AnimalMotion.Expression(spec,ref pose,state,t,t);
        pose.yaw=yaw;
        return pose;
    }

    static Bitmap Frame(Cat cat,int m,string state,double time,double yaw,PetLook look)
    {
        int id=CardMyths.BaseId(m);
        var b=new Bitmap(448,396,PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(b)){
            PenKit.Quality(g);
            g.TranslateTransform(224,278);g.ScaleTransform(2,2);
            cat.Preview=look;cat.CardState=state;cat.CardSeconds=-1;
            cat.Draw(g,id,Pose(id,state,time,yaw),time);
        }
        return b;
    }

    static unsafe long Hash(Bitmap b)
    {
        var r=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,b.PixelFormat);
        try{
            long value=7;
            for(int y=0;y<b.Height;y++){
                int* row=(int*)((byte*)r.Scan0+y*r.Stride);
                for(int x=0;x<b.Width;x++)value=unchecked(value*31+row[x]);
            }
            return value;
        }finally{b.UnlockBits(r);}
    }

    static void Sheet(Cat cat,string dest,string file,string[] states,double[] times,double[] angles,int wear)
    {
        int tile=232,n=states.Length;
        using(var board=new Bitmap(tile*n,(tile+26)*(last-first+1)))
        using(var g=Graphics.FromImage(board))
        using(var font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(g);
            for(int m=first;m<=last;m++){
                var v=CardMyths.Look(m);
                int y=(tile+26)*(m-first);
                for(int j=0;j<n;j++){
                    if(wear>0){v.CardHead=(byte)(wear+j*2);v.CardNeck=(byte)(1+(j+4*(wear-1))%8);}
                    int x=j*tile;
                    bool dark=j==n-1;
                    var ink=dark?Brushes.WhiteSmoke:Brushes.MidnightBlue;
                    using(var bg=new SolidBrush(Color.FromArgb(unchecked((int)(dark?0xff26344d:(j+m)%2==0?0xfffff8ef:0xffedf4fc)))))
                        g.FillRectangle(bg,x,y,tile,tile+26);
                    using(var b=Frame(cat,m,states[j],times[j],angles[j],v)){
                        var crop=AnimalBook.PortraitBox(b);
                        g.DrawImage(b,new Rectangle(x,y,tile,tile),crop,GraphicsUnit.Pixel);
                    }
                    if(j==0)g.DrawString(CardMyths.Name(m),font,ink,x+12,y+tile-2);
                }
            }
            board.Save(Path.Combine(dest,file+".png"),ImageFormat.Png);
        }
    }

    static unsafe void DesktopSizes(Cat cat,string dest)
    {
        const int side=208;
        using(var board=new Bitmap((last-first+1)*side,side*3))
        using(var g=Graphics.FromImage(board)){
            PenKit.Quality(g);g.Clear(Color.FromArgb(255,246,247,252));
            g.FillRectangle(Brushes.MidnightBlue,0,side,board.Width,side);
            for(int m=first;m<=last;m++){
                int id=CardMyths.BaseId(m);
                cat.Preview=CardMyths.Look(m);
                for(int n=0;n<3;n++)
                fixed(int* pixels=new int[side*side])
                using(var tile=new Bitmap(side,side,side*4,PixelFormat.Format32bppPArgb,(IntPtr)pixels)){
                    using(var t=Graphics.FromImage(tile)){
                        cat.CardState=n==1?"run":"sit";
                        PenKit.Quality(t);
                        cat.DrawDirect((IntPtr)pixels,side,t,104,n==2?132:148,n==2?.72f:1.18f,id,
                            Pose(id,n==1?"run":"sit",.38,n==1?1.23:-.32),.38);
                    }
                    g.DrawImageUnscaled(tile,(m-first)*side,n*side);
                }
            }
            board.Save(Path.Combine(dest,"desktop.png"),ImageFormat.Png);
        }
    }

    static void Verify(Cat cat)
    {
        for(int i=first;i<=last;i++){
            PetLook value;
            var v=CardMyths.Look(i);
            int id=CardMyths.BaseId(i);
            Require(id>=0&&id<PawCatalog.BuiltInCount&&v.Myth==i,"id "+i);
            Require(PetLook.Read(id,v.Pack(),out value)&&value.Equals(v)&&value.Pack()==v.Pack(),"roundtrip "+i);
            using(var a=Frame(cat,i,"sit",.38,-.32,v))
            using(var b=Frame(cat,i,"sit",.38,-.32,PetLook.Original(id)))
            using(var c=Frame(cat,i,"sit",.38,-.32,v))
            using(var d=Frame(cat,i,"sit",.93,-.32,v)){
                Require(Hash(a)!=Hash(b)&&Hash(a)==Hash(c)&&Hash(a)!=Hash(d),"render "+i);
            }
            Console.WriteLine("{0}  id={1}  {2}",i,id,CardMyths.Name(i));
        }
    }

    static void CheckTurns(Cat cat)
    {
        int frames=0,hits=0;
        for(int m=first;m<=last;m++){
            for(int phase=0;phase<12;phase++){
                double angle=(phase-5)*Math.PI/6;
                foreach(string state in poses){
                    double t=state=="pounce"?.45+.07*(phase%3):(phase+.25)/12;
                    using(var b=Frame(cat,m,state,t,angle,CardMyths.Look(m))){
                        frames++;
                        if(cat.TouchesMythEdge()){
                            Console.WriteLine("Clipped "+m+" "+state+" "+phase);hits++;
                        }
                    }
                }
            }
        }
        Console.WriteLine("{0} turn frames, {1} edge contacts",frames,hits);
        Require(hits==0,"visible frame edge");
    }

    // Exercise the peak of each flourish, tall hats in a jump, and the
    // widest airborne gesture. Check the solid part mask before the crop.
    static void CheckFittings(Cat cat)
    {
        int frames=0,hits=0;
        using(var b=new Bitmap(448,396,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b)){
            PenKit.Quality(g);
            g.TranslateTransform(224,278);g.ScaleTransform(2,2);
            for(int m=first;m<=last;m++){
                int id=CardMyths.BaseId(m);
                PetLook look=CardMyths.Look(m);
                for(int h=0;h<=CardWear.HeadCount;h++){
                    look.CardHead=(byte)h;
                    look.CardNeck=(byte)(1+(h*3+m)%CardWear.NeckCount);
                    for(int k=0;k<8;k++){
                        string mode=k<4||k==7?"sit":k==6?"roll":"pounce";
                        double t=k<4?1.26+.29*k:k==6?.36:k==7?.51*CardGestures.Duration(12):k==4?.45:.52;
                        double yaw=(h*3+k*5)*Math.PI/11;
                        int trick=k==7&&CardGestures.Fits(12,id,look)?12:0;
                        look.CardTrick=(byte)trick;
                        Posture pose=Pose(id,mode,t,yaw);
                        if(trick>0)CardGestures.Pose(trick,id,ref pose,t);
                        cat.Preview=look;cat.CardState=mode;cat.CardSeconds=trick>0?t:-1;
                        cat.Draw(g,id,pose,t);frames++;
                        if(cat.TouchesMythEdge()){
                            Console.WriteLine("Clipped {0} hat {1} neck {2} pose {3} t {4} yaw {5:f2} trick {6}",
                                m,h,look.CardNeck,mode,t,yaw,trick);hits++;
                        }
                    }
                }
            }
        }
        Console.WriteLine("{0} fitted frames, {1} edge contacts",frames,hits);
        Require(hits==0,"visible frame edge");
    }

    static void CheckGlide(Cat cat,string dest)
    {
        int[] ids={4,6,8,9,11,13,14,15,16,22,24,26,28,30,34,35,36};
        int clipped=0,low=0,frames=0;
        const int cell=194,row=174;
        for(int page=0;page<3;page++){
            using(var board=new Bitmap(cell*6,row*Math.Min(6,ids.Length-6*page)))
            using(var g=Graphics.FromImage(board))
            using(var font=new Font("Microsoft YaHei UI",11,FontStyle.Bold,GraphicsUnit.Pixel)){
                g.Clear(Color.AliceBlue);PenKit.Quality(g);
                for(int k=page*6;k<Math.Min(page*6+6,ids.Length);k++){
                    int m=ids[k],y=row*(k%6);
                    var look=CardMyths.Look(m);
                    double flight=100,rest=100;
                    bool hop=CardGestures.Fits(12,CardMyths.BaseId(m),look);
                    Require(!hop,"grounded hop "+m);
                    foreach(string mode in new[]{"sit","walk","run"}){
                        for(int i=0;i<28;i++){
                            double yaw=i%4==0?1.49:Ease.Tau*i/17;
                            using(var frame=Frame(cat,m,mode,.16*i,yaw,look)){
                                double cm=cat.MythFloorHeight();frames++;
                                if(mode=="sit")rest=Math.Min(rest,cm);
                                else{
                                    if(cm<1.5)low++;
                                    flight=Math.Min(flight,cm);
                                }
                                if(cat.TouchesMythEdge())clipped++;
                            }
                        }
                    }
                    Console.WriteLine("{0} {1} rest {2:f2} moving {3:f2}",m,CardMyths.Name(m),rest,flight);
                    for(int j=0;j<6;j++){
                        int x=j*cell;
                        using(var frame=Frame(cat,m,j==0?"sit":j<3?"walk":"run",.31+j*.217,j==0?-.54:j==5?.41:1.34,look)){
                            g.DrawLine(Pens.LightSkyBlue,x,y+133,x+cell,y+133);
                            g.DrawImage(frame,new Rectangle(x-15,y-6,224,198));
                        }
                        if(j==0)g.DrawString(CardMyths.Name(m),font,Brushes.MidnightBlue,x+8,y+row-20);
                    }
                }
                board.Save(Path.Combine(dest,"glide-"+(page+1)+".png"),ImageFormat.Png);
            }
        }
        Console.WriteLine("{0} glide frames, {1} edge contacts, {2} near floor",frames,clipped,low);
        Require(clipped+low==0,"glide clearance");
    }

    static int Main(string[] args)
    {
        string dest=Path.GetFullPath(args[0]);Directory.CreateDirectory(dest);
        int range=Array.IndexOf(args,"--batch");
        if(range>0){
            first=Int32.Parse(args[range+1]);last=Int32.Parse(args[range+2]);
            Require(first>0&&first<=last&&last<=CardMyths.Count,"batch range");
        }
        if(args.Length>1&&args[1]=="--rigs"){
            for(int i=AnimalBook.First;i<PawCatalog.BuiltInCount;i++){
                var a=AnimalBook.Get(i);
                Console.WriteLine("{0} {1} {2} {3} {4}",i,a.Kind,a.Guest,a.Gait,a.Ears);
            }
            return 0;
        }
        using(var cat=new Cat(2)){
            if(Array.IndexOf(args,"--glide")>0){CheckGlide(cat,dest);return 0;}
            if(Array.IndexOf(args,"--sweep")>0){CheckFittings(cat);return 0;}
            Verify(cat);
            Sheet(cat,dest,"portraits",new[]{"sit","sit","idle","idle","sleep"},new[]{.38,.38,.42,.53,1.2},
                new[]{-.30,-.95,1.48,2.92,-.62},0);
            Sheet(cat,dest,"poses",poses,new[]{.88,.33,.22,.34,.48,.35,.75},new[]{.19,-.31,.9,-1.1,1.3,.3,-.7},0);
            Sheet(cat,dest,"signature",new[]{"sit","sit","sit","sit","sit","sit"},
                first==26?new[]{.21,.98,1.23,1.6,2.13,2.34}:first==29?
                    new[]{.21,1.11,1.38,1.62,2.13,2.42}:new[]{.21,.85,1.25,1.6,1.92,2.63},
                new[]{-.51,-.51,-.51,-.51,-.51,-.51},0);
            if(Array.IndexOf(args,"--wear")>0)for(int w=1;w<=2;w++)Sheet(cat,dest,w==1?"wardrobe":"wardrobe2",
                new[]{"sit","sit","sit","sit","sit"},new[]{.38,.38,.38,.38,.38},new[]{-.27,-.49,-.66,-.80,-.94},w);
            DesktopSizes(cat,dest);
            if(Array.IndexOf(args,"--turns")>0)CheckTurns(cat);
        }
        Console.WriteLine("Myth checks passed");
        return 0;
    }
}

internal sealed partial class Cat
{
    internal double MythFloorHeight()
    {
        double min=Double.MaxValue;
        for(int y=yMin;y<=yMax;y++){
            double projected=((y+.5)/samples-Y0)*(-Axes.Across);
            for(int x=xMin;x<=xMax;x++){
                int n=y*w+x;
                if(parts[n]!=0)min=Math.Min(min,projected+Axes.Below*depth[n]);
            }
        }
        return min;
    }

    internal bool TouchesMythEdge()
    {
        int d=radius+1,l=w-1-d,b=h-1-d;
        for(int i=d;i<=b;i++)if(parts[w*i+d]!=0||parts[w*i+l]!=0)return true;
        for(int i=d;i<=l;i++)if(parts[w*d+i]!=0||parts[w*b+i]!=0)return true;
        return false;
    }
}
#endif
