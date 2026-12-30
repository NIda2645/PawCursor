#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Pocket;

// A ball should be present in the actual depth buffer, not just have a
// nonzero input weight. A swimming companion plays with a floating bubble.
internal sealed partial class Cat
{
    // Use a separating plane in head space. A bubble in front of the face
    // may overlap it on the screen while remaining outside the 3D surface.
    static double ToySeparation(V center,V radii,double radius){
        V n=center.Unit(V.Y);
        double extent=new V(n.x*radii.x,n.y*radii.y,n.z*radii.z).Length;
        return center.Length-extent-radius;
    }
    internal double BubbleGap(){
        if(bubbleSize<=0)return p.stretch>.5?double.NegativeInfinity:double.PositiveInfinity;
        V center=face.Inverse(bubbleCenter-head);
        if(Grove.Marine(animal.Guest))
            return ToySeparation(center,new V(marineWidth,marineHeight,marineDepth),bubbleSize);
        var skull=new V(16.94,11.03,15.64);
        double gap=Math.Min(ToySeparation(center,skull,bubbleSize),
            ToySeparation(center-new V(0,-2.47,4),new V(16.94*.91,11.03*.731,15.64*.829),bubbleSize));
        for(int i=0;i<2;i++){
            V wrist=face.Inverse(paws[i]+body.up*.69-head);
            gap=Math.Min(gap,ToySeparation(wrist,skull,animal.Guest==GroveKind.Turtle?3.71:2.61));
        }
        return gap;
    }
    internal double PlayCoverage(bool swim,out int n,out double radius){
        int target=swim?MBubble:Yarn;
        radius=swim?bubbleSize:yarnRadius;n=0;
        for(int y=0;y<h;y++)
            for(int z=y*w,i=z;i<z+w;i++)if(parts[i]==target)n++;
        return n/(Math.PI*Math.Max(.2,radius*radius)*samples*samples);
    }
}

internal static class CardToyChecks
{
    const int Tile=192;
    static readonly double[] view={0,-.75,.75,-1.48,1.48,Math.PI};
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            var root=AppDomain.CurrentDomain.BaseDirectory;
            string dir=Path.GetFullPath(args[0]);Directory.CreateDirectory(dir);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            Outfits.Load(Path.Combine(dir,Guid.NewGuid().ToString("N")));
            return Run(dir,Array.IndexOf(args,"--all")>=0);
        }catch(Exception e){Console.Error.WriteLine(e);return 2;}
    }
    static void Need(bool b,string why){if(!b)throw new InvalidOperationException(why);}
    static void SwimTurns(){
        int count=0,frames=0;
        double min=double.PositiveInfinity;
        using(var model=new Cat(1))
        using(var tile=new Bitmap(240,240))
        using(var g=Graphics.FromImage(tile)){
            g.TranslateTransform(120,163);
            for(int id=0;id<Cat.CoatCount;id++){
                var a=AnimalBook.Get(id);
                if(a==null||!Grove.Swimmer(a.Guest))continue;
                count++;
                for(int mode=0;mode<10;mode++){
                    var player=new Kitten();
                    int held=0;
                    model.Preview=GroveCoat.Select(PetLook.Original(id),mode%3);
                    for(int i=0;i<610;i++){
                        double t=i/60.0,rate=.95+mode*.55;
                        double x=550+(170+40*(mode%7))*Math.Sin(t*rate),y=360+180*Math.Sin(t*(.7+mode*.43)+mode*1.62);
                        bool drag=i>11&&i<160||i>182&&i<386||i>395&&i<545;
                        player.Step(new FrameInput{animal=id,width=1360,height=750,time=t+100,dt=1/60.0,unit=1,
                            x=x,y=y,gazeX=x,gazeY=y,demo="",reset=i==0,canGrab=true,grab=drag,
                            dragging=drag,leftHeld=drag,suppressIdle=true,reduced=mode%3==2});
                        if(player.pose.stretch<=0)continue;
                        model.CardState=player.state;model.Draw(g,id,player.pose,t);
                        double gap=model.BubbleGap();
                        if(!(gap>0))throw new InvalidDataException("Bubble or wrist through head "+a.Guest+" "+mode+" at "+i+" gap "+gap);
                        if(!double.IsInfinity(gap)){min=Math.Min(gap,min);held++;frames++;}
                    }
                    Need(held>310&&player.pose.stretch<.1,"short or stuck bubble hold "+a.Guest);
                }
            }
        }
        Need(count>=6,"missing swimmers");
        Console.WriteLine("Bubble clearance: {0} swimmers, {1} held frames, min {2:F3} model units",count,frames,min);
    }
    static int Run(string dir,bool all){
        if(all)SwimTurns();
        int failures=0,frames=0,missing=0,badPose=0,rounds=0;
        var seen=new HashSet<string>();
        var ids=new List<int>();
        for(int id=0;id<Cat.CoatCount;id++){
            var c=AnimalBook.Get(id);
            if(c==null&&id!=0&&id!=Cat.Cameo&&!all)continue;
            string key=c==null?id.ToString():c.Guest==GroveKind.None?c.Kind:c.Guest.ToString();
            if(all||seen.Add(key))ids.Add(id);
        }
        using(var actor=new Cat(2))
        using(var screen=new Bitmap(310,310,PixelFormat.Format32bppPArgb))
        using(var surface=Graphics.FromImage(screen))
        using(var sheet=new Bitmap(Tile*6,Tile*5))
        using(var canvas=Graphics.FromImage(sheet))
        using(var tag=new Font("Microsoft YaHei UI",12))
        using(var log=new StreamWriter(Path.Combine(dir,"carry.tsv"))){
            PenKit.Quality(surface);PenKit.Quality(canvas);
            log.WriteLine("id\tname\tfront\tquarter\tprofile\trear\tminWeight\tcontact");
            for(int j=0;j<ids.Count;j++){
                if(j%5==0)canvas.Clear(Color.FromArgb(252,249,238));
                int id=ids[j];
                actor.Preview=PetLook.Original(id);
                var c=AnimalBook.Get(id);
                bool swim=c!=null&&Grove.Swimmer(c.Guest);
                string title=Locale.Get(0).Coats[id];
                var min=new[]{2.0,2,2,2};
                double weight=1;
                int contacts=0;
                var player=new Kitten();
                for(int f=0;f<=185;f++){
                    double t=f/60.0,x=566+Math.Min(t,1.875)*64,y=305+26*Math.Sin(t*1.3);
                    var input=new FrameInput{
                        width=1360,height=750,animal=id,time=t+100,dt=1/60.0,unit=1,demo="",reset=f==0,
                        x=x,y=y,gazeX=x,gazeY=y,grab=f>=24&&f<142,canGrab=true,dragging=f>=24&&f<142,
                        leftHeld=f>=24&&f<142,suppressIdle=true
                    };
                    player.Step(input);
                    if(f==185)Need(player.pose.stretch<.10,"stuck hold "+title);
                    if(f<50||f>=141||(f-50)%(all?15:30)!=0)continue;
                    weight=Math.Min(weight,player.pose.stretch);rounds++;
                    for(int k=0;k<view.Length;k++){
                        Posture pose=player.pose;pose.yaw=view[k];
                        surface.Clear(Color.Transparent);
                        var state=surface.Save();surface.TranslateTransform(155,219);surface.ScaleTransform(1.48f,1.48f);
                        actor.CardState=player.state;actor.Draw(surface,id,pose,t);
                        surface.Restore(state);surface.Flush();
                        double r;int n;double coverage=actor.PlayCoverage(swim,out n,out r);
                        frames++;
                        if(n>0)contacts++;
                        int m=k==0?0:k<3?1:k<5?2:3;
                        min[m]=Math.Min(min[m],coverage);
                        if(f==80){
                            int left=Tile*k,top=Tile*(j%5);
                            canvas.DrawImage(screen,new Rectangle(left,top-4,Tile,Tile),new Rectangle(30,29,250,250),GraphicsUnit.Pixel);
                            if(k==0)canvas.DrawString(id+" "+title,tag,Brushes.Black,left+5,top+Tile-23);
                        }
                    }
                }
                if(contacts==0)missing++;
                // The cat deliberately carries at 90% to retain its sway.
                double required=c==null?.89:.94;
                if(weight<required)badPose++;
                if(contacts==0||weight<required||min[0]<.12||min[1]<.06)failures++;
                log.WriteLine(string.Format(CultureInfo.InvariantCulture,"{0}\t{1}\t{2:F3}\t{3:F3}\t{4:F3}\t{5:F3}\t{6:F3}\t{7}",
                    id,title,min[0],min[1],min[2],min[3],weight,contacts));
                if(j%5==4||j==ids.Count-1)
                    sheet.Save(Path.Combine(dir,"carry-"+(j/5).ToString("00")+".png"),ImageFormat.Png);
            }
        }
        Console.WriteLine("{0} bodies, {1} poses, {2} frames, missing {3}, grip {4}, failures {5}",ids.Count,rounds,frames,missing,badPose,failures);
        return failures==0?0:1;
    }
}
#endif
