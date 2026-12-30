#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

internal static class CardFlairRestChecks
{
    internal static void Need(bool ok,string note){
        if(!ok)throw new InvalidOperationException(note);
    }
    static void Limits(){
        var glow=new CardRestGlow();
        var look=CardHome.Look(CardHome.SnowLeopard);
        look.CardAura=11;look.CardTrail=9;
        Point tip=new Point(800,642);
        for(int j=0;j<12;j++){
            PetLook changed=look;
            if(j==0)changed.Buddy++;
            if(j==1)changed.CardAura=12;
            if(j==2)changed.CardTrail=10;
            if(j==3)changed.CardAura=0;
            glow.Hold(2,look,"idle",1,tip,100,200,2,false);
            Need(glow.Hold(2,look,"walk",1.2,tip,106,185,2,false),"lost small correction");
            Need(!glow.Hold(j==4?1:2,changed,j==5?"run":"walk",j==6?1.45:j==7?.9:1.22,
                j==8?new Point(tip.X+1,tip.Y):tip,j==9?132:101,200,j==10?1:2,j==11),"carry "+j);
            Need(!glow.Hold(2,look,"walk",1.23,tip,100,200,2,false),"reappeared "+j);
        }
        for(int n=1;n<=CardFlairs.Count;n++){
            look.CardAura=(byte)n;
            glow.Hold(2,look,"sit",10,tip,100,200,2,false);
            Need(glow.Hold(2,look,"walk",10.06,tip,103,198,2,false)==(CardFlairs.State(n)=="sit"),
                "wrong trigger "+n);
        }
        // Only the classic follower's short pivot can exceed the normal
        // shuffle limit. A free swim cannot pick up the light mid-stroke.
        var path=new Pursuit{cursor=new V(440,0,380)};
        var work=new Size(1920,1080);
        look.CardAura=18;
        for(int mode=0;mode<4;mode++){
            path.pivoting=mode!=1;path.yaw=mode==2?1.3:mode==3?.11:0;
            glow.Hold(2,look,"idle",12,tip,100,200,2,false,path,work);
            if(mode==3)path.yaw=-.02; // the first 20 Hz frame is partway into a wide turn
            Need(glow.Hold(2,look,"walk",12.05,tip,107,200,2,false,path,work)==(mode<2),"initial turn "+mode);
            path.pivoting=true;path.yaw=-.42;
            Need(glow.Hold(2,look,"walk",12.27,tip,162,200,2,false,path,work)==(mode==0),"mid-turn "+mode);
            path.pivoting=false;
            Need(glow.Hold(2,look,"walk",12.41,tip,186,200,2,false,path,work)==(mode==0),"turn end "+mode);
            Need(!glow.Hold(2,look,"walk",12.48,tip,188,200,2,false,path,work),"stuck turn "+mode);
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            string dest=Path.GetFullPath(args[0]);Directory.CreateDirectory(dest);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dest,Guid.NewGuid().ToString("N")));
            CardCloset.Live=new CardCloset(null);
            Limits();
            using(var file=new StreamWriter(Path.Combine(dest,"rest.tsv"))){
                file.WriteLine("fps\tpet\tobserved\tbridged");
                DesktopCat.CheckGlow(file);
            }
            Console.WriteLine("OK rest lights, slow recenter, typing, click marker, cancellation, clothes and model reset");
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}

internal sealed partial class Cat
{
    // Isolate the actual last paint pass to detect a missing overlay even if
    // the 3D model or a built-in animation underneath has no empty pixels.
    internal unsafe bool HasGlowInk(){
        using(var image=new Bitmap(240,240,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(image)){
                g.TranslateTransform(120,162);CardAccents(g);
            }
            var data=image.LockBits(new Rectangle(0,0,240,240),ImageLockMode.ReadOnly,image.PixelFormat);
            try{
                int found=0;
                for(int i=0;i<240*240;i++)
                    if((((uint*)data.Scan0)[i]>>24)>=28&&++found>=12)return true;
                return false;
            }finally{image.UnlockBits(data);}
        }
    }
}
partial class DesktopCat
{
    sealed class GlowProbe{}
    DesktopCat(GlowProbe probe){
        config="";effects=new Effects(true);icon=(Icon)SystemIcons.Application.Clone();
        shuttingDown=true; // no overlay window, tray, hooks, audio or native input
        dpi=2;area=pocketArea=new Rectangle(0,0,1920,1080);
        guide.Policy=ClassicFollow.HideOnText;
    }
    static double GlowSpan(double t,double a,double b){return Ease.Bound((t-a)/(b-a),0,1);}
    static Input GlowPath(int n,int hz){
        double t=n/(double)hz;
        double x=387+184*GlowSpan(t,-1,0)+507*GlowSpan(t,0,2.2)+495*GlowSpan(t,2.2,2.98)-644*GlowSpan(t,3.12,4.36);
        double y=515-55*Ease.Ramp(t,0,2)+76*Ease.Ramp(t,2,3.8);
        return new Input{time=26017.4+t,dt=1.0/hz,pointer=new Point((int)Math.Round(x),(int)Math.Round(y)),
            reset=n==-hz,demo=""};
    }

    unsafe int CheckRing(Pose pose,Input f,bool enabled){
        using(var image=new Bitmap(side,side,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(image))
            using(var m=bmpGraphics.Transform){
                g.SmoothingMode=bmpGraphics.SmoothingMode;g.PixelOffsetMode=bmpGraphics.PixelOffsetMode;
                g.Transform=m;
                guide.Mark(g,pose.origin.X,pose.origin.Y);
                using(var done=g.Transform)CardFlairRestChecks.Need(done.Equals(m),"changed graphics transform");
            }
            var b=image.LockBits(new Rectangle(0,0,side,side),ImageLockMode.ReadOnly,image.PixelFormat);
            int count=0,xs=0,ys=0;
            try{
                for(int y=0;y<side;y++)for(int x=0;x<side;x++){
                    if((((uint*)b.Scan0)[y*side+x]>>24)<40)continue;
                    count++;xs+=x;ys+=y;
                }
            }finally{image.UnlockBits(b);}
            if(!enabled)CardFlairRestChecks.Need(count==0,"disabled mark");
            else{
                CardFlairRestChecks.Need(count>=80,"missing click ring");
                double x=pose.origin.X+xs/(double)count,y=pose.origin.Y+ys/(double)count;
                CardFlairRestChecks.Need(Math.Abs(x-f.pointer.X)<=1&&Math.Abs(y-f.pointer.Y)<=1,"misplaced click ring");
            }
            return count;
        }
    }
    void CheckMarkedClick(int hz,int id,PetLook look){
        int ink=0;
        for(int pass=0;pass<4;pass++){
            var equipped=look;bool on=pass<2;
            bool tap=CardFlairs.Supports(1,id);
            if((pass&1)!=0)equipped.CardAura=0;
            else if(tap)equipped.CardAura=1;
            Outfits.Saved[id]=equipped;
            guide.Policy=ClassicFollow.HideOnText|(on?0:ClassicFollow.NoMark);
            var f=GlowPath(6*hz+1+pass,hz);f.raw=1;
            var p=Render(f);
            if(pass==0&&tap)CardFlairRestChecks.Need(model.HasGlowInk(),"missing tap effect at click");
            int pixels=CheckRing(p,f,on);
            if(pass==0)ink=pixels;
            if(pass==1)CardFlairRestChecks.Need(pixels==ink,"aura changes marker size");
        }
        Outfits.Saved[id]=look;guide.Policy=ClassicFollow.HideOnText;
    }
    internal static void CheckGlow(TextWriter file){
        int count=0;
        foreach(int hz in new[]{30,60})
        foreach(bool wet in new[]{false,true})
        using(var host=new DesktopCat(new GlowProbe())){
            int id=wet?CardTide.BaseId(CardTide.Clownfish):CardHome.BaseId(CardHome.SnowLeopard);
            var look=wet?CardTide.Look(CardTide.Clownfish):CardHome.Look(CardHome.SnowLeopard);
            look.CardAura=(byte)(wet?19:11);look.CardTrail=(byte)(wet?30:9);
            var role=Partner.New(Partner.Cat,id);role.Size=2;role.Spot=Partner.Classic;
            host.roster.Select(role);Outfits.Saved[id]=look;host.CreateSurface();
            int seen=0,bridged=0;
            try{
                for(int n=-hz;n<=6*hz;n++){
                    var f=GlowPath(n,hz);var state=host.Render(f).state;
                    if(n<4.36*hz)continue;
                    if(state=="idle"||state=="sit")seen++;
                    if(seen==0)continue;
                    if(state=="walk"){
                        CardFlairRestChecks.Need(host.model.CardRestWalk&&host.model.CardState=="walk","walk continuity "+n);
                        CardFlairRestChecks.Need(host.model.HasGlowInk(),"empty correction "+n);
                        bridged++;
                    }
                }
                CardFlairRestChecks.Need(seen>0&&host.model.HasGlowInk(),"missing rest");
                host.CheckMarkedClick(hz,id,look);
                for(int n=5;n<=hz/3+4;n++){
                    var f=GlowPath(6*hz+n,hz);f.textPointer=f.precision=true;
                    host.Render(f);CardFlairRestChecks.Need(!host.model.CardRestWalk,"typing");
                }
                CardFlairRestChecks.Need(host.guide.Alpha==0&&!host.Visible&&!host.IsHandleCreated&&host.trailLayer==null,
                    "headless hide");
                file.WriteLine("{0}\t{1}\t{2}\t{3}",hz,wet?"fish":"leopard",seen,bridged);count+=bridged;
            }finally{host.EndRenderer();}
        }
        CardFlairRestChecks.Need(count>0,"test did not reach a correction");
    }
}
#endif
