#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Pocket;

internal sealed partial class Cat
{
    internal double KappaSwimWeight {get{return cubSwim;}}
}

// Reproduce the short walk made by the classic follower when a downward
// swim ends. A standing kappa should keep its snack and the rest lights.
internal static class CardKappaChecks
{
    static readonly Rectangle Work=new Rectangle(0,0,1920,1080);
    static void Require(bool ok,string why){
        if(!ok)throw new InvalidOperationException(why);
    }
    static double Ramp(double n,double a,double b){return Ease.Bound((n-a)/(b-a),0,1);}
    static FrameInput Sample(double n,int hz,float unit){
        double x=682+82*Ramp(n,18,62)+320*Ramp(n,152,238)-304*Ramp(n,363,400);
        double y=237+545*Ramp(n,18,62)-211*Ramp(n,363,400);
        bool down=n>=354&&n<410;
        return new FrameInput{time=27134.78+n/60,dt=1d/hz,unit=unit,reset=n==0,demo="",
            width=Work.Width,height=Work.Height,x=Math.Round(x),y=Math.Round(y),
            press=down&&n<354+60d/hz?1:0,leftHeld=down,dragging=down&&n>=363,
            grab=down&&n>=363,canGrab=true};
    }
    static unsafe bool Lamp(Cat model,Graphics canvas,IntPtr dib,int side){
        canvas.ResetTransform();canvas.Clear(Color.Transparent);
        canvas.TranslateTransform(side/2,side*.7f);
        model.DrawCardGlow(canvas);canvas.Flush();
        int found=0;
        for(int i=0;i<side*side;i++)
            if((((uint*)dib)[i]>>24)>=28&&++found>=12)return true;
        return false;
    }
    static void Trace(int id,PetLook look,int hz,byte glow,IntPtr dib,int side,Graphics g){
        bool kappa=look.Myth==CardMyths.Kappa;
        look.CardAura=glow;
        var role=Partner.New(Partner.Cat,id);
        role.Size=2;role.Spot=Partner.Classic;
        const float dpi=1.32f;
        float unit=dpi*role.ClassicScale;
        var guide=DesktopGuide.ForDesktop();
        var k=new Kitten();
        var carry=new CardRestGlow();
        int held=0,vertical=0,horizontal=0,wide=0,drag=0;
        double prior=0;
        using(var model=new Cat(2)){
            model.Preview=look;model.DeferCardGlow=true;
            for(int step=0;step<=7*hz;step++){
                double n=step*60d/hz;
                var input=Sample(n,hz,unit);
                var point=new Point((int)input.x,(int)input.y);
                k.CardRider(look,false);
                guide.Cat(k,role,Work,dpi,input);
                var p=k.pose;
                if(k.state=="idle"||k.state=="sit")CardManner.Idle(ref p,look.Mark,input.time);
                model.CardState=k.state;model.CardSeconds=k.CardSeconds;
                model.CardRestWalk=carry.Hold(id,look,k.state,input.time,point,k.x,k.y,unit,
                    input.reset||input.leftHeld||input.dragging||input.press!=0,k.path,Work.Size);
                g.ResetTransform();g.Clear(Color.Transparent);g.Flush();
                model.DrawDirect(dib,side,g,side*.5f,side*.7f,unit,id,p,input.time);
                double swim=model.KappaSwimWeight;
                if(kappa)Require(Math.Abs(swim-prior)<=3.89/hz,"abrupt pose change at "+n);
                prior=swim;
                bool travel=kappa?swim>.9:k.state=="walk"||k.state=="run";
                if(n>=48&&n<62&&travel)vertical++;
                if(n>=195&&n<238&&travel)horizontal++;
                if(n>=92&&n<152&&k.state=="walk"){
                    Require(model.CardRestWalk&&(!kappa||swim<.06),"lost short turn after stop at "+n);
                    Require(Lamp(model,g,dib,side)==(glow!=0),"incorrect rest effect at "+n);
                    held++;
                }
                if(n>=152&&n<238){
                    Require(!model.CardRestWalk,"ordinary travel mistaken for a turn");
                    if(travel)Require(!Lamp(model,g,dib,side),"lamp during swim");
                }
                if(n>=269&&n<354&&k.path.pivoting&&k.state=="walk"){
                    Require(!model.CardRestWalk,"wide arc mistaken for short adjustment");
                    Require(!Lamp(model,g,dib,side),"lamp during wide turn");
                    if(travel)wide++;
                }
                if(input.leftHeld)Require(!model.CardRestWalk,"held on drag");
                if(k.ball)drag++;
            }
        }
        Console.WriteLine("id={0} buddy={1} myth={2} {3} Hz glow={4} initial={5} turn={6} swim={7} wide={8} drag={9}",
            id,look.Buddy,look.Myth,hz,glow,vertical,held,horizontal,wide,drag);
        Require(held>0&&vertical>0&&horizontal>0&&wide>0&&drag>0,"path missed a phase");
    }
    // The kappa can also volunteer a swim while the pointer stays still.
    // Let Kitten choose its ordinary seated trick, without a demo request.
    static void FreeSwim(IntPtr dib,int side,Graphics g){
        int id=CardMyths.BaseId(CardMyths.Kappa);
        var look=CardMyths.Look(CardMyths.Kappa);
        look.CardTrick=CardGestures.Ripple;look.CardAura=18;
        Require(CardGestures.Fits(look.CardTrick,id,look),"kappa ripple no longer available");
        var role=Partner.New(Partner.Cat,id);
        role.Size=2;role.Spot=Partner.Classic;
        var guide=DesktopGuide.ForDesktop();
        var kitten=new Kitten();
        var carry=new CardRestGlow();
        int high=0;
        using(var model=new Cat(2)){
            model.Preview=look;
            for(int n=0;n<360;n++){
                var f=Sample(n,60,role.ClassicScale);
                f.x=764;f.y=782;f.leftHeld=false;f.press=0;
                kitten.CardRider(look,false);
                guide.Cat(kitten,role,Work,1,f);
                model.CardState=kitten.state;model.CardSeconds=kitten.CardSeconds;
                model.CardRestWalk=carry.Hold(id,look,kitten.state,f.time,new Point(764,782),
                    kitten.x,kitten.y,role.ClassicScale,f.reset,kitten.path,Work.Size);
                if(kitten.CardSeconds<0)continue;
                Require(!model.CardRestWalk,"spontaneous swim misidentified as adjustment");
                g.ResetTransform();g.Clear(Color.Transparent);g.Flush();
                model.DrawDirect(dib,side,g,side*.5f,side*.7f,role.ClassicScale,id,kitten.pose,f.time);
                if(model.KappaSwimWeight>.9)high++;
            }
        }
        Require(high>20,"spontaneous swim missing");
        Console.WriteLine("Kappa spontaneous swim high={0}",high);
    }
    static void Boundaries(){
        int id=CardMyths.BaseId(CardMyths.Kappa);
        var path=new Pursuit{pivoting=true,yaw=0,cursor=new V(440,0,380),
            RestRadius=AnimalMotion.Reach(AnimalBook.Get(id))};
        var look=CardMyths.Look(CardMyths.Kappa);
        var start=new Point(462,370);
        for(int test=0;test<6;test++){
            var hold=new CardRestGlow();
            hold.Hold(id,look,"idle",1,start,500,340,1,false,path,Work.Size);
            Require(hold.Hold(id,look,"walk",1.12,start,506,340,1,false,path,Work.Size),"expected short pivot");
            var tip=test==0?new Point(463,370):start;
            if(test==5)look.CardAura=18;
            Require(!hold.Hold(id,look,test==1?"run":"walk",test==2?1.49:1.23,tip,
                test==3?541:512,340,1,test==4,path,Work.Size),"overheld turn "+test);
            Require(!hold.Hold(id,look,"walk",1.57,start,502,340,1,false,path,Work.Size),"stale hold");
        }
        foreach(byte aura in new byte[]{0,18}){
            look.CardAura=aura;
            var hold=new CardRestGlow();
            hold.Hold(id,look,"sit",2,start,500,340,1,false);
            Require(!hold.Hold(id,look,"walk",2.12,start,503,340,1,false),"free swim held on land");
            path.pivoting=false;
            hold.Hold(id,look,"sit",3,start,500,340,1,false,path,Work.Size);
            Require(!hold.Hold(id,look,"walk",3.12,start,503,340,1,false,path,Work.Size),"straight swim held");
        }
    }
    static int Main(string[] args){
        const int side=448;
        IntPtr dib=IntPtr.Zero;
        try{
            string folder=Path.Combine(Path.GetFullPath(args[0]),"kappa-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(folder);
            Boundaries();
            dib=Marshal.AllocHGlobal(side*side*4);
            using(var bitmap=new Bitmap(side,side,side*4,PixelFormat.Format32bppPArgb,dib))
            using(var g=Graphics.FromImage(bitmap)){
                foreach(int hz in new[]{20,30,60,120})
                    foreach(byte aura in new byte[]{0,18})
                        Trace(CardMyths.BaseId(CardMyths.Kappa),CardMyths.Look(CardMyths.Kappa),hz,aura,dib,side,g);
                foreach(string key in new[]{"grove.jellyfish-moon","grove.octopus-mochi"}){
                    int id=PawCatalog.IdFor(key);
                    Require(id>=0,"missing test pack "+key);
                    Trace(id,PetLook.Original(id),60,18,dib,side,g);
                }
                Trace(CardTide.BaseId(CardTide.Clownfish),CardTide.Look(CardTide.Clownfish),60,18,dib,side,g);
                FreeSwim(dib,side,g);
            }
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{if(dib!=IntPtr.Zero)Marshal.FreeHGlobal(dib);}
    }
}
#endif
