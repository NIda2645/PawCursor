#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using Pocket;

// Drive real Kitten input transitions with no forced action or demo field.
internal static class CardFlairSpeciesChecks
{
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException(text);}
    sealed class Actions
    {
        internal readonly HashSet<string> Seen=new HashSet<string>();
        internal double Height;
        internal bool Contact;
        internal void Exercise(int id,int mode){
            var kitty=new Kitten();
            int frames=mode==0?440:mode==1?90:mode==2?70:160;
            for(int i=0;i<frames;i++){
                double x=350,y=310,eye=350;
                var frame=new FrameInput{time=1+i/60.0,dt=1.0/60,animal=id,unit=1,
                    reset=i==0,suppressIdle=true,width=1536,height=800,guided=true,
                    smartGestures=true,demo=""};
                if(mode==0){frame.tether=true;frame.reach=38;}
                else if(mode==1){
                    if(i==21)frame.press=1;
                    if(i==48)frame.volume=1;
                }
                else if(mode==2&&i>=21&&i<30)eye+=i%2==1?69:-69;
                else if(mode==3&&i>=21){x=eye=840;frame.fastPull=i==21;}
                frame.x=x;frame.y=y;frame.gazeX=eye;frame.gazeY=y;
                kitty.Step(frame);
                Seen.Add(kitty.state);
                if(kitty.state=="pounce")Height=Math.Max(Height,kitty.pose.offset.y);
                if(kitty.state=="pawLeft"&&kitty.hit!=0)Contact=true;
            }
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            string dest=Path.GetFullPath(args[0]);Directory.CreateDirectory(dest);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(dest,Guid.NewGuid().ToString("N")));
            var bodies=new List<Actions>();
            using(var file=new StreamWriter(Path.Combine(dest,"action-coverage.tsv"),false,new System.Text.UTF8Encoding(true))){
                file.WriteLine("id\tkind\tgroup\tguest\tgait\theight\tcontact\tstates");
                for(int id=0;id<Cat.CoatCount;id++){
                    var test=new Actions();
                    for(int i=0;i<4;i++)test.Exercise(id,i);
                    bodies.Add(test);
                    var spec=AnimalBook.Get(id);
                    file.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5:F1}\t{6}\t{7}",id,spec==null?"cat":spec.Kind,
                        spec==null?"base":spec.Group,spec==null?"-":spec.Guest.ToString(),spec==null?"-":spec.Gait.ToString(),
                        test.Height,test.Contact,string.Join(",",test.Seen));
                }
            }
            Confirm(dest,bodies);
            Audit(dest,args.Length>1?args[1]:"");
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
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
        return left>=b.Width?Rectangle.Empty:Rectangle.FromLTRB(left,top,right+1,bt+1);
    }

    static void Audit(string dest,string mode){
        var book=new CardBook(Path.Combine(dest,Guid.NewGuid().ToString("N")),new Random(3));
        Cat cat;
        using(var room=new CardRoom(book,true,0))
        using(var view=new Bitmap(328,328,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(view)){
            cat=room.FlairRig;
            var look=Outfits.Saved[1];look.CardTrail=9;
            PenKit.Quality(g);
            CardTrailPreview.Walk(g,new RectangleF(0,0,320,262),cat,1,look,.46,false);
            if(mode=="--full"||mode=="--bonus"){
                int total=0;
                for(int v=1;v<=CardFlairs.Count;v++){
                    Rectangle extent=Rectangle.Empty;
                    int count=0;
                    int last=Cat.CoatCount+CardMyths.Count+CardHome.Count+CardTide.Count;
                    for(int i=mode=="--bonus"?Cat.CoatCount:0;i<last;i++){
                        int myth=i-Cat.CoatCount+1;
                        int home=myth-CardMyths.Count;
                        int tide=home-CardHome.Count;
                        int id=tide>0?CardTide.BaseId(tide):home>0?CardHome.BaseId(home):myth>0?CardMyths.BaseId(myth):i;
                        look=tide>0?CardTide.Look(tide):home>0?CardHome.Look(home):myth>0?CardMyths.Look(myth):Outfits.Saved[id];
                        bool ok=CardFlairs.Supports(v,id);
                        Check(Rewards.Supports(RewardKind.Aura,v,id,look)==ok,"reward gate differs");
                        g.Clear(Color.Transparent);
                        var state=g.Save();g.TranslateTransform(164,245);
                        CardFlairs.Paint(g,v,id,CardFlairs.PreviewPose(v,id,.73,true),.73,CardFlairs.State(v),true);
                        g.Restore(state);g.Flush();
                        Check(ok!=Ink(view).IsEmpty,"effect draw gate "+v+"/"+id);
                        if(!ok)continue;
                        look.CardAura=(byte)v;
                        g.Clear(Color.Transparent);
                        var source=room.FlairFace(g,id,look);
                        g.Flush();
                        var ink=Ink(view);
                        Check(!ink.IsEmpty,"blank card");
                        var reach=Ink(source);
                        if(ink.Top==0||ink.Left==0||ink.Right==view.Width||ink.Bottom==view.Height){
                            Console.WriteLine("CROP {0}/{1} myth={2} buddy={3} source={4}",v,id,look.Myth,look.Buddy,reach);
                            count++;
                        }
                        extent=extent.IsEmpty?reach:Rectangle.Union(extent,reach);
                        total++;
                    }
                    Console.WriteLine("{0} face edge hits {1} bounds {2}",CardFlairs.Name(v),count,extent);
                    Check(count==0,"flair clipped "+v);
                }
                Console.WriteLine(total+" cards including mythical variants");
            }
        }
        Check(!CardTrailPreview.Release(cat),"CardRoom.Dispose retained a walker");
        Console.WriteLine("CardRoom.Dispose release OK");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference MakePreview(bool explicitRelease){
        var c=new Cat(2);
        var weak=new WeakReference(c);
        using(c)
        using(var image=new Bitmap(332,277))
        using(var g=Graphics.FromImage(image)){
            var v=Outfits.Saved[1];v.CardTrail=8;
            CardTrailPreview.Walk(g,new RectangleF(0,0,332,277),c,1,v,.4,false);
            if(explicitRelease)Check(CardTrailPreview.Release(c)&&!CardTrailPreview.Release(c),"preview was not released");
        }
        return weak;
    }
    static void Confirm(string dest,List<Actions> bodies){
        var first=MakePreview(true);
        var second=MakePreview(false);
        GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
        Check(!first.IsAlive&&!second.IsAlive,"preview cache retains a disposed rig");
        Console.WriteLine("Explicit preview release and weak cache collection OK");
        int[] counts=new int[CardFlairs.Count+1];
        int pairs=0;
        for(int id=0;id<bodies.Count;id++){
            Actions test=bodies[id];
            for(int v=1;v<=CardFlairs.Count;v++){
                bool allowed=CardFlairs.Supports(v,id);
                if(v==4||v==17)Check(allowed==(test.Height>6),"unexpected ground/flight mode "+id);
                if(!allowed)continue;
                Check(test.Seen.Contains(CardFlairs.State(v)),"unreachable effect "+id+"/"+v);
                if(v==1)Check(test.Contact,"no actual hit "+id);
                var p=CardFlairs.PreviewPose(v,id,.71,true);
                if(v==4||v==17)Check(p.offset.y>3,"no takeoff in preview "+id);
                Check(!double.IsNaN(p.head.y)&&p.scale>0,"invalid pose");
                counts[v]++;pairs++;
            }
        }
        Check(!CardFlairs.Supports(0,1)&&!CardFlairs.Supports(1,-1)&&!CardFlairs.Supports(1,Cat.CoatCount),"invalid ids");
        Console.WriteLine("Active pairs "+pairs+" across "+bodies.Count+" actual desktop rigs.");
        for(int i=1;i<counts.Length;i++)Console.WriteLine(i+" "+CardFlairs.Name(i)+" "+counts[i]);
        string[] groups={"cat","snake","birds","frog","insects","gecko","hamster","mustelid"};
        int[] values={1,4,6,8,3,5};
        const int w=164,h=157;
        using(var sheet=new Bitmap(110+w*values.Length,42+h*groups.Length))
        using(var g=Graphics.FromImage(sheet))
        using(var cat=new Cat(2))
        using(var f=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var dark=new SolidBrush(Color.FromArgb(41,48,66)))
        using(var light=new SolidBrush(Color.FromArgb(243,245,252))){
            PenKit.Quality(g);g.Clear(Color.FromArgb(29,36,55));
            var labels=Locale.Get(0).Coats;
            for(int j=0;j<values.Length;j++)g.DrawString(CardFlairs.Name(values[j]),f,light,122+j*w,12);
            for(int i=0;i<groups.Length;i++){
                int id=1;
                if(i>0)for(int k=AnimalBook.First;k<bodies.Count;k++){
                    var animal=AnimalBook.Get(k);
                    if(animal!=null&&animal.Group==groups[i]){id=k;break;}
                }
                int y=42+i*h;
                g.DrawString(labels[id].Split('·')[0],f,light,7,y+55);
                for(int j=0;j<values.Length;j++){
                    int x=110+j*w,v=values[j];bool pale=(i+j)%2==0;
                    g.FillRectangle(pale?light:dark,x,y,w,h);
                    if(!CardFlairs.Supports(v,id)){
                        g.DrawString("不适用",f,pale?dark:light,x+57,y+59);continue;
                    }
                    var p=CardFlairs.PreviewPose(v,id,.73,true);
                    p.yaw+=CardFlairs.State(v)=="run"?1.04:-.36;
                    var look=Outfits.Saved[id];look.CardAura=(byte)v;
                    cat.Preview=look;cat.CardState=CardFlairs.State(v);cat.CardReduced=true;
                    var saved=g.Save();
                    g.SetClip(new Rectangle(x,y,w,h),System.Drawing.Drawing2D.CombineMode.Intersect);
                    g.TranslateTransform(x+w*.5f,y+124);g.ScaleTransform(.87f,.87f);
                    cat.Draw(g,id,p,.73);g.Restore(saved);
                }
            }
            sheet.Save(Path.Combine(dest,"08-species.png"),ImageFormat.Png);
        }
    }
}

internal sealed partial class CardRoom
{
    internal Cat FlairRig {get{return renderer;}}
    internal Bitmap FlairFace(Graphics g,int id,PetLook look){
        MovingPet(g,id,look,new RectangleF(0,0,328,328),-.36,RewardKind.Aura,true);
        return live;
    }
}
#endif
