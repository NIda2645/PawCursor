using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using Pocket;

internal sealed partial class Cat
{
    public int[] Colours(int id,Posture p,PetLook v){
        AuditPose(id,p,.43,v);
        int[] codes=new int[parts.Length];
        for(int row=yMin;row<=yMax;row++)
            for(int x=xMin,k=row*w+x;x<=xMax;x++,k++)if(parts[k]!=0)
                codes[k]=Pigment((x+.5)/samples-X0,(row+.5)/samples-Y0,depth[k],parts[k],0);
        return codes;
    }
    internal bool AuditPose(int id,Posture posture,double t,PetLook v){
        p=posture;coat=id;beat=t;Preview=v;Clear();Solve();Palette();Build();
        if(xMin>xMax || yMin>yMax || !Finite(head)||!Finite(chest)||!Finite(hips))throw new InvalidDataException("Empty/non-finite model "+id);
        for(int j=0;j<4;j++)if(!Finite(paws[j])||!Finite(knees[j]))throw new InvalidDataException("Inverse kinematics");
        dirtyX0=xMin;dirtyX1=xMax;dirtyY0=yMin;dirtyY1=yMax;
        int near=radius+1;
        for(int x=xMin;x<=xMax;x++)if(parts[near*w+x]!=0||parts[(h-near-1)*w+x]!=0)return false;
        for(int y=yMin;y<=yMax;y++)if(parts[y*w+near]!=0||parts[y*w+w-near-1]!=0)return false;
        return true;
    }
    static bool Finite(V q){return q.Squared<1000000;}
    public bool HasHat(){
        for(int i=0;i<parts.Length;i++)if((parts[i]>=HatCloth&&parts[i]<=HatLight)||parts[i]==HatDark)return true;
        return false;
    }
    public bool HasNeck(){
        for(int i=0;i<parts.Length;i++)if((parts[i]>=Cloth&&parts[i]<=Charm)||parts[i]==NeckDark)return true;
        return false;
    }
    public bool SameGeometry(Cat b){
        for(int k=0;k<parts.Length;k++)if(parts[k]!=b.parts[k]||(parts[k]!=0&&depth[k]!=b.depth[k]))return false;
        return true;
    }
}
internal static partial class AnimalAudit
{
    static void Require(bool test,string msg){if(!test)throw new InvalidDataException(msg);}
    static void Monitors(){
        // These are virtual working areas. Windows chooses which physical
        // monitor owns the reference point before DesktopGuide is called.
        Rectangle[] boxes={new Rectangle(0,0,2560,1392),new Rectangle(-1920,-120,1920,1040),
            new Rectangle(2560,216,2160,3750),new Rectangle(-360,-2200,3840,2120)};
        float[] scales={1.25f,1,1.5f,2};
        int transitions=0,held=0,frames=0,edge=0;
        foreach(int id in new[]{0,Cat.RedPanda,AnimalBook.First,Cat.CoatCount-1})
        foreach(int spot in new[]{Partner.Smart,Partner.Playful,0,1,2,3,Partner.Custom})
        foreach(int size in new[]{0,1,2}){
            Partner role=Partner.New(0,id);role.Spot=spot;role.Size=size;
            var guide=new DesktopGuide();var k=Actor();
            for(int turn=0;turn<boxes.Length;turn++){
                Rectangle area=boxes[turn];
                float dpi=scales[turn],u=dpi*role.CatScale;
                role.Pin=new Point(area.X+area.Width/3,area.Y+area.Height/2);
                var zero=new DesktopGuide();var refCat=Actor();
                var local=role;local.Pin=new Point(role.Pin.X-area.X,role.Pin.Y-area.Y);
                double firstX=0,firstY=0;
                for(int i=0;i<152;i++){
                    var other=boxes[(turn+1)%boxes.Length];
                    int px=i<46?area.Left+area.Width/2:i<113?area.Left+3:area.Right-3;
                    int py=i<46?area.Top+area.Height/2:i<113?area.Top+5:area.Bottom-6;
                    if(role.Fixed){px=other.Left+other.Width/3+i;py=other.Top+other.Height/2;}
                    var f=new FrameInput{time=2+(turn*152+i)/60.0,dt=1.0/60,x=px,y=py,unit=u,reset=i==0};
                    guide.Cat(k,role,area,dpi,f);
                    f.x-=area.X;f.y-=area.Y;
                    zero.Cat(refCat,local,new RectangleF(0,0,area.Width,area.Height),dpi,f);
                    if(i==0){firstX=k.x;firstY=k.y;if(turn>0)transitions++;}
                    if(i<42||role.Fixed)Require(Math.Abs(k.x-refCat.x)<.03&&Math.Abs(k.y-refCat.y)<.03,"Cross-display reset/offset "+id+"/"+spot+"/"+turn+"@"+i);
                    Require(Math.Abs(guide.Footprint.Left+guide.Footprint.Width*.5-area.Left-k.x)<.02,"x origin");
                    Require(guide.Alpha==255&&Math.Abs(k.y-area.Height*.5)<area.Height,"Invisible/out of range");
                    if(spot==Partner.Smart||role.Fixed){
                        Require(k.x>=0&&k.y>=0&&k.x<=area.Width&&k.y<=area.Height,"Wrong monitor "+spot+" "+k.x+" "+k.y);
                    }
                    if(spot==Partner.Playful&&(k.x<0||k.y<0||k.x>=area.Width||k.y>=area.Height))edge++;
                    if(i==151&&role.Fixed){
                        Require(Math.Abs(k.x-firstX)<u*20&&Math.Abs(k.y-firstY)<u*15,"Pin drift "+id+"/"+spot+"/"+turn);
                        held++;
                    }
                    frames++;
                }
            }
        }
        Console.WriteLine("Monitor simulation: {0} layouts, {1} switches, {2} pin cases, {3} frames; playful center outside work area in {4} frames",boxes.Length,transitions,held,frames,edge);
    }
    static readonly string[] gestures={"wash","knead","pounce","meow","pawLeft","pawRight","pawBoth","roll","purr360","spinFall","sleep","wake","walk","run"};
    // Leopard + tangerine are two coats on a clawed foot. The climbing
    // gecko has separate toes and a lifting pad, so it is a distinct model.
    static string ShapeKey(Creature a){
        if(a.Guest!=GroveKind.None)return "guest-"+a.Guest;
        bool separate=a.Gait==GaitType.Pear||a.Layout==SurfaceLayout.Tree||a.Layout==SurfaceLayout.Lagoon;
        return separate?a.Kind+"-"+a.Layout:a.Kind;
    }
    static void Assets(){
        int poses=0,truncated=0,pairs=0,stamps=0;
        var errors=new List<string>();
        var signatures=new Dictionary<string,int>();
        using(var c=new Cat(1))
        using(var same=new Cat(1)){
            foreach(var group in AnimalBook.Groups){
                foreach(int id in group.Presets){
                    var look=PetLook.Original(id);
                    for(int i=0;i<5;i++)for(int j=0;j<5;j++){
                        look.Hat=(HatType)i;look.Collar=(CollarType)j;
                        Posture p=Pose(id,"sit",.24);p.yaw=-.45;
                        Require(c.AuditPose(id,p,.24,look),"Sitting clipped "+id);
                        Require(c.HasHat()==(i!=0),"Hat hidden "+id+"/"+i);
                        Require(c.HasNeck()==(j!=0),"Collar hidden "+id+"/"+j);
                        stamps++;
                    }
                    var a=AnimalBook.Get(id);
                    if(a!=null){
                        int old;
                        string model=ShapeKey(a);
                        if(signatures.TryGetValue(model,out old)){
                            for(int j=0;j<12;j++){
                                Posture p=Pose(id,"walk",j/12.0);p.yaw=j*.502;
                                c.AuditPose(id,p,.1,look);same.AuditPose(old,p,.1,look);
                                Require(c.SameGeometry(same),"Different geometry on recolor "+a.Label);
                            }
                            pairs++;
                        }else signatures.Add(model,id);
                    }
                }
            }
            var rigs=new HashSet<string>();
            for(int id=0;id<Cat.CoatCount;id++){
                var a=AnimalBook.Get(id);
                string kind=a==null?AnimalBook.Rig(id)==Cat.RedPanda?"panda":id==Cat.Cameo?"maine":"cat":ShapeKey(a);
                if(!rigs.Add(kind))continue;
                foreach(string act in gestures){
                    var k=Actor();
                    for(int j=-240;j<=285;j++){
                        Advance(k,id,act,j);
                        if(j<0||j%10!=0)continue;
                        var look=PetLook.Original(id);
                        look.Hat=HatType.Knit;look.Collar=CollarType.Scarf;
                        var p=k.pose;
                        if(!c.AuditPose(id,p,j*.01,look)){
                            if(errors.Count<14)errors.Add(kind+"."+act+"@"+j);
                            truncated++;
                        }
                        poses++;
                    }
                }
            }
            Console.WriteLine("{0} physical models x {1} actions = {2} sampled poses; clipped poses {3}. {4} outfit pairs. {5} same-rig skin comparisons",rigs.Count,gestures.Length,poses,truncated,stamps,pairs);
        }
        Require(truncated==0,"Model clipped at "+string.Join(", ",errors));
    }
    static void AreaChanges(){
        int tests=0;
        var absent=new List<string>();
        using(var c=new Cat(1)){
            for(int id=0;id<Cat.CoatCount;id++){
                var spec=AnimalBook.Get(id);
                int varieties=spec!=null&&spec.Guest!=GroveKind.None?3:1;
                for(int coat=0;coat<varieties;coat++)
                foreach(var skinPrint in AnimalBook.Patterns(id)){
                var baseLook=PetLook.Original(id);
                if(coat>0)baseLook=GroveCoat.Select(baseLook,coat);
                baseLook.Print=skinPrint;
                string key=coat==0?id.ToString():spec.Guest+"-"+coat;
                baseLook.Hat=HatType.Beret;baseLook.Collar=CollarType.Bow;
                var options=new List<PetLook>();
                var labels=new List<string>();
                for(int k=0;k<(baseLook.Print==PrintType.Natural?8:9);k++){
                    var v=baseLook;
                    v[k]=unchecked((int)0xff23fd71);options.Add(v);labels.Add(key+"/"+skinPrint+" color "+k);
                }
                if(skinPrint==PrintType.Natural)foreach(var pattern in AnimalBook.Patterns(id)){
                    if(pattern==baseLook.Print)continue;
                    var patternLook=baseLook;patternLook.Print=pattern;
                    options.Add(patternLook);labels.Add(key+" print "+pattern);
                }
                int[] count=new int[options.Count];
                foreach(double yaw in new[]{-.15,-1.4,2.79}){
                    var pose=Pose(id,"idle",.31);
                    pose.yaw=yaw;
                    var prev=c.Colours(id,pose,baseLook);
                    for(int j=0;j<count.Length;j++){
                        var curr=c.Colours(id,pose,options[j]);
                        for(int n=0;n<prev.Length;n++)if(prev[n]!=curr[n])count[j]++;
                    }
                }
                for(int j=0;j<count.Length;j++){
                    tests++;if(count[j]<6)absent.Add(labels[j]+"="+count[j]);
                }
                }
            }
        }
        Console.WriteLine("{0} visual channel or pattern edits tested in 3 views, no visible change for {1}",tests,absent.Count);
        Require(absent.Count==0,"No effect: "+string.Join(", ",absent));
    }
    static void RunChecks(){
        IdleChecks();
        CheckOutline();
        AudioChecks();
        AreaChanges();
        Monitors();
        Assets();
        using(var s=new StudioWindow()){
            int total=s.CheckStyleRoute(dir);
            Require(total==Cat.CoatCount,"Missing preset");
            Console.WriteLine("{0} presets reachable. Per-group edit, undo, redo, reset, save, reload and hex validated.",total);
        }
        Console.WriteLine("Checks passed");
    }
}
