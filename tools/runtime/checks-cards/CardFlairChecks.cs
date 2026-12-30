#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

internal static class CardFlairChecks
{
    static void Require(bool ok,string text){if(!ok)throw new InvalidOperationException(text);}
    static Color ColorOf(int c){return Color.FromArgb(unchecked((int)0xff000000)|c);}
    [STAThread] static int Main(string[] args){
        try{
            string folder=Path.GetFullPath(args[0]);
            Directory.CreateDirectory(folder);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(folder,Guid.NewGuid().ToString("N")));
            if(args.Length>1&&args[1]=="--range"){Range();return 0;}
            Walks(folder,args.Length>1&&args[1]=="--film");
            Flairs(folder,args.Length>1&&args[1]=="--film");
            Console.WriteLine("Wardrobe and effects checks passed");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
    static PetLook Outfit(int i,out int id){
        int[] values={8,14,9,11,16,7};
        PetLook v;
        if(i==0){id=1;v=Outfits.Saved[id];v.CardHead=1;v.CardNeck=3;}
        else if(i==1){id=AnimalBook.Mist;v=Outfits.Saved[id];}
        else if(i==2){id=AnimalBook.First;v=Outfits.Saved[id];}
        else if(i==3){id=CardMyths.BaseId(1);v=CardMyths.Look(1);}
        else if(i==4){id=CardMyths.BaseId(5);v=CardMyths.Look(5);}
        else{id=CardMyths.BaseId(4);v=CardMyths.Look(4);}
        v.CardTrail=(byte)values[i];
        return v;
    }
    static unsafe Rectangle Ink(Bitmap b){
        int left=b.Width,top=b.Height,right=0,bt=0;
        var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,b.PixelFormat);
        try{
            for(int y=0;y<b.Height;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=0;x<b.Width;x++)if(row[x]>>24>70){
                    left=Math.Min(left,x);top=Math.Min(top,y);right=Math.Max(x,right);bt=Math.Max(bt,y);
                }
            }
        }finally{b.UnlockBits(data);}
        return Rectangle.FromLTRB(left,top,right+1,bt+1);
    }
    static void Range(){
        using(var cat=new Cat(2))
        using(var view=new Bitmap(332,277,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(view)){
            int fails=0;
            PenKit.Quality(g);
            double[] times={.55,.7,.84,.96,1.07,1.2,1.3,2.6,2.78,2.9,3.06,3.25};
            int total=Cat.CoatCount+CardMyths.Count+CardHome.Count+CardTide.Count;
            int frames=0;
            for(int i=0;i<total;i++){
                int myth=i-Cat.CoatCount+1;
                int home=myth-CardMyths.Count,tide=home-CardHome.Count;
                int id=tide>0?CardTide.BaseId(tide):home>0?CardHome.BaseId(home):myth>0?CardMyths.BaseId(myth):i;
                PetLook look=tide>0?CardTide.Look(tide):home>0?CardHome.Look(home):myth>0?CardMyths.Look(myth):Outfits.Saved[id];
                look.CardTrail=8;
                int clipped=0;
                bool longTail=home==CardHome.Collie||home==CardHome.Jerboa||home==CardHome.Anteater||home==CardHome.Persian||
                    home==CardHome.SnowLeopard||home==CardHome.Wolf;
                bool wide=look.Myth==CardMyths.Tiger||look.Myth==CardMyths.Pegasus||
                    look.Myth==CardMyths.Eclipse||look.Myth==CardMyths.Ember||
                    tide==CardTide.Luna||tide==CardTide.Manta||tide==CardTide.Hummer;
                int count=longTail||wide?246:times.Length;
                for(int k=0;k<count;k++){
                    double t=count>times.Length?k/60.0:times[k];
                    frames++;
                    g.Clear(Color.Transparent);
                    CardTrailPreview.Walk(g,new RectangleF(0,0,332,277),cat,id,look,t,false);
                    g.Flush();
                    var ink=Ink(view);
                    if(ink.Left==0||ink.Top==0||ink.Bottom==277||ink.Right==332){
                        if(clipped==0)Console.WriteLine("First edge "+t+" "+ink);clipped++;
                    }
                }
                if(clipped==0)continue;
                var spec=AnimalBook.Get(id);
                Console.WriteLine(id+" "+(spec==null?"base":spec.Kind+"/"+spec.Group)+" myth="+look.Myth+" buddy="+look.Buddy+" "+clipped);
                fails++;
            }
            Console.WriteLine("Across "+total+" bodies, "+frames+" frames, edge hits "+fails);
            Require(fails==0,"wardrobe silhouette clipped");
        }
    }
    static void Walks(string folder,bool film){
        var cats=new Cat[6];
        string target=Path.Combine(folder,"wardrobe-frames");
        if(film)Directory.CreateDirectory(target);
        try{
            for(int i=0;i<6;i++)cats[i]=new Cat(2);
            using(var sheet=new Bitmap(1056,596))
            using(var g=Graphics.FromImage(sheet))
            using(var view=new Bitmap(352,298,PixelFormat.Format32bppPArgb))
            using(var painter=Graphics.FromImage(view))
            using(var back=new SolidBrush(ColorOf(0x293853))){
                PenKit.Quality(g);PenKit.Quality(painter);
                int[] edges=new int[6];
                int frames=film?123:41;
                for(int f=0;f<frames;f++){
                    double time=f/(film?30.0:10.0);
                    g.Clear(ColorOf(0x20273c));
                    for(int i=0;i<cats.Length;i++){
                        int id;var look=Outfit(i,out id);
                        int x=i%3*352,y=i/3*298;
                        painter.Clear(Color.Transparent);
                        string original=cats[i].CardState;
                        var rect=new RectangleF(10,10,332,277);
                        CardTrailPreview.Walk(painter,rect,cats[i],id,look,time,false);
                        Require(cats[i].Preview==null&&cats[i].CardState==original,"leaked outfit");
                        painter.Flush();
                        var active=Ink(view);
                        Require(active.Width>28&&active.Height>29,"empty preview");
                        Require(rect.Contains(active),"outside stage "+i+" "+active);
                        if(active.Left<=10||active.Right>=342||active.Top<=10||active.Bottom>=287)edges[i]++;
                        g.FillRectangle(back,x+10,y+10,332,277);
                        g.DrawImageUnscaled(view,x,y);
                    }
                    if(film)sheet.Save(Path.Combine(target,f.ToString("000")+".png"),ImageFormat.Png);
                    if(f==0||f==frames/5||f==frames/2)sheet.Save(Path.Combine(folder,"wardrobe-"+f+".png"),ImageFormat.Png);
                }
                for(int i=0;i<edges.Length;i++)Require(edges[i]==0,"wardrobe edge "+i);
                foreach(float scale in new[]{.75f,1.25f,1.75f}){
                    int id;
                    PetLook look=Outfit(4,out id);
                    using(var canvas=new Bitmap(780,660,PixelFormat.Format32bppPArgb))
                    using(var ctx=Graphics.FromImage(canvas)){
                        ctx.TranslateTransform(12,17);ctx.ScaleTransform(scale,scale);
                        CardTrailPreview.Walk(ctx,new RectangleF(35,32,332,277),cats[4],id,look,.2,true);
                        using(var m=ctx.Transform)Require(m.OffsetX==12&&m.OffsetY==17,"changed caller transform");
                        var extent=Ink(canvas);
                        Require(extent.Left>=12+34*scale&&extent.Right<=12+368*scale,"DPI clip");
                    }
                }
            }
        }finally{foreach(var c in cats)if(c!=null)c.Dispose();}
    }

    static Posture Pose(int id,int style,double time,bool still){
        Posture p=CardFlairs.PreviewPose(style,id,time,still);
        p.yaw+=CardFlairs.State(style)=="run"?1.04:.28;
        return p;
    }
    static unsafe long FlairDraw(int style,string state,Posture p,double time,bool reduced){
        using(var b=new Bitmap(268,268,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(b)){
                g.TranslateTransform(134,198);g.ScaleTransform(1.36f,1.36f);
                CardFlairs.Paint(g,style,1,p,time,state,reduced);
                using(var m=g.Transform)Require(m.OffsetX==134&&m.OffsetY==198,"flair transform");
            }
            long hash=0;
            var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,b.PixelFormat);
            try{
                for(int y=0;y<b.Height;y++){
                    uint* src=(uint*)((byte*)d.Scan0+y*d.Stride);
                    for(int x=0;x<b.Width;x++)if(src[x]!=0){
                        hash=unchecked(hash*17+src[x]+x+y*2);
                        Require(x>0&&y>0&&x<b.Width-1&&y<b.Height-1,"off canvas "+style+" "+state);
                    }
                }
            }finally{b.UnlockBits(d);}
            return hash;
        }
    }
    static void Flairs(string folder,bool film){
        string target=Path.Combine(folder,"flair-frames");
        if(film)Directory.CreateDirectory(target);
        var arts=new System.Collections.Generic.HashSet<long>();
        for(int i=1;i<=CardFlairs.Count;i++){
            string state=CardFlairs.State(i);
            var pose=Pose(1,i,.73,true);
            long still=FlairDraw(i,state,pose,0,true);
            Require(still!=0&&arts.Add(still),"blank or duplicate "+i);
            Require(FlairDraw(i,state,pose,3.22,true)==still,"reduced motion "+i);
            Require(FlairDraw(i,state,pose,.37,false)!=FlairDraw(i,state,pose,.79,false),"inert "+i);
            Require(FlairDraw(i,"stretch",pose,.45,false)==0,"wrong state "+i);
            if(state=="sit")Require(FlairDraw(i,"idle",pose,.35,false)!=0,"missing idle "+i);
            Require(CardFlairs.Tier(i)>0&&CardFlairs.Tier(i)<=5,"tier");
        }
        var tap=Pose(1,1,.43,true);
        Require(FlairDraw(1,"pawRight",tap,.54,false)!=0&&FlairDraw(1,"pawBoth",tap,.54,false)!=0,"paw aliases");
        const int w=270,h=258;
        using(var cat=new Cat(2))
        using(var sheet=new Bitmap(w*6,h*((CardFlairs.Count+5)/6)))
        using(var canvas=Graphics.FromImage(sheet))
        using(var font=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var paper=new SolidBrush(ColorOf(0xfff9f1)))
        using(var blue=new SolidBrush(ColorOf(0x28334d))){
            PenKit.Quality(canvas);
            for(int f=-1;f<(film?123:1);f++){
                double t=f==-1?.73:f/30.0;
                for(int i=1;i<=CardFlairs.Count;i++){
                    int x=(i-1)%6*w,y=(i-1)/6*h;
                    bool dark=i%2==0;
                    canvas.FillRectangle(dark?blue:paper,x,y,w,h);
                    canvas.DrawString(CardFlairs.Name(i),font,dark?paper:blue,x+12,y+9);
                    string kind=CardFlairs.State(i);
                    var pose=Pose(1,i,t,f<0);
                    var look=Outfits.Saved[1];
                    look.CardAura=(byte)i;
                    cat.Preview=look;cat.CardState=kind;cat.CardReduced=f<0;cat.CardSeconds=-1;
                    var state=canvas.Save();
                    canvas.SetClip(new Rectangle(x,y,w,h),CombineMode.Intersect);
                    canvas.TranslateTransform(x+w*.5f,y+211);
                    canvas.ScaleTransform(1.38f,1.38f);
                    cat.Draw(canvas,1,pose,t);
                    canvas.Restore(state);
                }
                if(f==-1)sheet.Save(Path.Combine(folder,"06-flairs.png"),ImageFormat.Png);
                if(film&&f>=0)sheet.Save(Path.Combine(target,f.ToString("000")+".png"),ImageFormat.Png);
            }
        }
        Console.WriteLine(CardFlairs.Count+" effects, activation, aliases, static and animation checked");
    }
}
#endif
