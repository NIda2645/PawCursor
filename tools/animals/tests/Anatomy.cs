using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using Pocket;

internal sealed partial class Cat
{
    static double Ellipsoid(V point,V radius){
        return Math.Sqrt(point.x*point.x/(radius.x*radius.x)+point.y*point.y/(radius.y*radius.y)+point.z*point.z/(radius.z*radius.z));
    }
    // Deliberately use physical model coordinates, never projected pixels.
    // An arm in front of the cheek in a two-dimensional frame is not an
    // intersection. The joint must cross the surface of the 3D skull.
    internal void AnatomyScan(Action<string,double> report){
        V r=Posture.SkullRadii*headSize;
        if(IsWild)r=Pear?new V(10.35,10.59,10.51):Insect?new V(14.4,12.4,12.64):
            animal.Gait==GaitType.Leap?new V(20,11.5,14.3):new V(16.94,11.03,15.64);
        if(IsWild&&animal.Gait==GaitType.Slither){
            report("coilFloor",Math.Min(0,hips.Dot(Axes.Camera.up)-6.1));
            for(int i=16;i<SpiralCount;i++)report("coilFace",Ellipsoid(face.Inverse(snakePath[i]-head),r));
            return;
        }
        for(int i=0;i<4;i++){
            if(i<2&&Bird&&animal.Group=="birds")continue;
            V point=IsWild||Bird?paws[i]:pawCenters[i];
            report(i<2?"forehead":"hindhead",Ellipsoid(face.Inverse(point-head),r));
            if(!IsWild&&!Bird&&i<2){
                report("elbowHead",Ellipsoid(face.Inverse(knees[i]-head),r));
            }
            if(Pear&&i<2){
                var v=body.Inverse(point-pearBelly);
                report("palm",Ellipsoid(v,new V(pearRadius,20.76*squish,pearRadius*1.012)));
            }
        }
        if(!Bird&&!Insect)report("leftRight",(paws[1]-paws[0]).Length);
        if(!IsWild)return;
        if(Insect){
            for(int i=0;i<4;i++){
                if(wingSize[i].x<=0)continue;
                // Sample both wing centre and the edge closest to the eyes.
                var basis=wings[i];V c=hinges[i],d=wingSize[i];
                for(int j=0;j<18;j++){
                    double angle=j*Ease.Tau/18;
                    V q=c+basis.Project(.968*d.x*Math.Cos(angle),0,.968*d.z*Math.Sin(angle));
                    V v=face.Inverse(q-head);
                    report("wingSkull",Ellipsoid(v,r));
                    report("wingEye",new V(Math.Abs(v.x)-6.7,v.y-.36,v.z-11.1).Length);
                }
            }
        }
    }
}
internal static partial class AnimalAudit
{
    static readonly string[] anatomyList={"idle","walk","run","sit","wash","knead","meow","pawLeft","pawRight","pawBoth","roll","purr360","spinFall","sleep","wake","pounce","swats3","stretch","earScratch","peekBug","pet","startle","lieDown","loading"};
    static int LengthOf(string cmd){
        switch(cmd){
            case "pawLeft":case "pawRight":case "pawBoth":case "startle":case "pounce":return 110;
            case "meow":return 150;
            case "roll":case "swats3":return 203;
            case "spinFall":return 405;
            case "sleep":case "sit":return 455;
            case "walk":case "run":return 129;
            case "idle":return 148;
            default:return 316;
        }
    }
    static void Anatomy(){
        string custom=Environment.GetEnvironmentVariable("PAW_CAPTURE");
        if(!String.IsNullOrEmpty(custom)){Strips(custom);return;}
        var timer=Stopwatch.StartNew();
        var seen=new HashSet<string>();
        var labels=new SortedDictionary<string,Dictionary<string,string>>();
        var mins=new Dictionary<string,double>();
        var anomalies=new List<string>();
        int current=0,frame=0,total=0,variants=0,clipped=0;
        string label="",cmd="";
        Action<string,double> track=delegate(string name,double value){
            if(double.IsNaN(value)||double.IsInfinity(value))throw new InvalidDataException("Invalid joint "+label+" "+cmd+" "+frame+"/"+name);
            string category=label+" "+cmd,key=category+" "+name;
            double old;
            if(mins.TryGetValue(key,out old)&&old<=value)return;
            mins[key]=value;
            Dictionary<string,string> row;
            if(!labels.TryGetValue(category,out row))labels[category]=row=new Dictionary<string,string>();
            row[name]=value.ToString("F3",CultureInfo.InvariantCulture)+"@"+current+"."+frame;
        };
        string subset=Environment.GetEnvironmentVariable("PAW_SUBSET");
        using(var cat=new Cat(1))for(current=0;current<Cat.CoatCount;current++){
            if(!String.IsNullOrEmpty(subset)&&Array.IndexOf(subset.Split(','),current.ToString())<0)continue;
            Creature sp=AnimalBook.Get(current);
            bool hamster=sp!=null&&sp.Ham!=null;
            bool guest=sp!=null&&sp.Guest!=GroveKind.None;
            for(int appearance=0;appearance<(guest?3:hamster?2:1);appearance++){
                int hair=hamster?appearance:0;
                label=sp==null?AnimalBook.Rig(current)==Cat.RedPanda?"panda":current==Cat.Cameo?"maine":"cat":sp.Kind;
                if(guest)label="guest-"+sp.Guest+"-"+appearance;
                if(hamster)label+=hair==1?"-long":"-short";
                if(sp!=null&&sp.Gait==GaitType.Pear)label+="-"+sp.Layout;
                PetLook look=PetLook.Original(current);
                if(guest&&appearance>0)look=GroveCoat.Select(look,appearance);
                look.Long=hair==1;
                variants++;
                for(int side=0;side<2;side++){
                    cmd="idle-gesture-"+side;
                    for(frame=0;frame<=108;frame+=3){
                        double t=frame/108.0,time=4+t*1.8;
                        var p=Pose(current,"sit",time);
                        if(AnimalBook.Rig(current)==Cat.RedPanda)PandaMotion.AtRest(ref p,"sit",time,false);
                        var neutral=p;
                        bool handled=MammalEggs.Apply(current,sp,ref p,t,side) ||
                            WildEggs.Apply(current,sp,ref p,t,side);
                        Require(handled,"missing idle gesture "+current);
                        if(frame==0 || frame==108)Require(p.Equals(neutral),"idle seam "+current+" "+frame);
                        if(sp!=null)AnimalMotion.ProtectContacts(sp,ref p,"sit");
                        p.yaw+=t*Ease.Tau+.217*current;
                        look.Hat=(HatType)((frame+current)%5);
                        look.Collar=(CollarType)((frame/3+side)%5);
                        Require(cat.AuditPose(current,p,time,look),"idle gesture clipped "+current);
                        cat.AnatomyScan(track);total++;
                    }
                }
                for(int index=0;index<anatomyList.Length;index++){
                    cmd=anatomyList[index];
                    var k=Actor();int hits=0,until=LengthOf(cmd);
                    double high=0;
                    for(frame=-240;frame<=until;frame++){
                        Advance(k,current,cmd,frame);
                        if(frame<0)continue;
                        if(k.hit>0)hits++;
                        var p=k.pose;
                        if(p.offset.y>high)high=p.offset.y;
                        if(k.state==cmd||cmd=="swats3"&&k.hit>0||cmd=="stretch"&&p.stretch>.2)seen.Add(current+"/"+cmd);
                        if(frame%4!=0&&k.hit==0&&frame!=until)continue;
                        int ordinal=(frame/4+index+current)%5;
                        look.Hat=(HatType)ordinal;look.Collar=(CollarType)((index+frame/12+hair)%5);
                        // At least one complete turn for any action and id.
                        p.yaw+=frame*Ease.Tau/until+.217*current;
                        if(!cat.AuditPose(current,p,frame*.01,look)){
                            if(clipped<24)anomalies.Add("clipped "+current+" "+cmd+"@"+frame);
                            clipped++;
                        }
                        cat.AnatomyScan(track);
                        total++;
                    }
                    if((cmd=="swats3"&&hits!=3||cmd.StartsWith("paw")&&hits!=1)&&anomalies.Count<30)
                        anomalies.Add(current+" "+cmd+" hits="+hits);
                    if(sp!=null&&sp.Gait==GaitType.Slither&&high>.5&&anomalies.Count<30)
                        anomalies.Add("airborne snake "+cmd+"@"+high);
                }
            }
        }
        string[] names={"forehead","hindhead","elbowHead","leftRight","palm","coilFace","wingSkull","wingEye","coilFloor"};
        using(var csv=new StreamWriter(Path.Combine(dir,"motion.csv"))){
            csv.WriteLine("kind,action,"+String.Join(",",names));
            foreach(var row in labels){
                var fields=new List<string>(row.Key.Split(' '));
                foreach(var name in names)fields.Add(row.Value.ContainsKey(name)?row.Value[name]:"");
                csv.WriteLine(string.Join(",",fields.ToArray()));
            }
        }
        Console.WriteLine("Motion: {0} appearances, {1} commands, {2} sampled 3D frames. Clipped={3}. Entered {4} states. {5:N2} s",variants,anatomyList.Length,total,clipped,seen.Count,timer.Elapsed.TotalSeconds);
        var missed=new HashSet<string>();
        for(int i=0;i<Cat.CoatCount;i++){
            if(!String.IsNullOrEmpty(subset)&&Array.IndexOf(subset.Split(','),i.ToString())<0)continue;
            foreach(string m in anatomyList)if(!seen.Contains(i+"/"+m))missed.Add(i+"/"+m);
        }
        if(missed.Count>0)anomalies.Add("Unentered commands "+string.Join(", ",missed));
        // Joints and wingtips are expressed in radii of the skull or belly.
        // Separation between two legs, an eye and a wing, or a coil and the
        // supporting plane is reported in model units.
        double[] bounds={1.04,1.04,1.02,5,1.055,1.05,1.02,5,-.02};
        foreach(string key in mins.Keys){
            string metric=key.Substring(key.LastIndexOf(' ')+1);
            int column=Array.IndexOf(names,metric);
            if(column<0)throw new InvalidDataException("Unknown contact "+metric);
            if(mins[key]<bounds[column]&&anomalies.Count<30)
                anomalies.Add("Intersection "+key+" "+labels[key.Substring(0,key.LastIndexOf(' '))][metric]);
        }
        if(anomalies.Count>0)throw new InvalidDataException(string.Join(", ",anomalies));
    }
    static void Strips(string spec){
        var rows=spec.Split(',');
        int col=7;
        using(var b=new Bitmap(col*168,rows.Length*161))
        using(var g=Graphics.FromImage(b))
        using(var font=new Font("Microsoft YaHei UI",11,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var c=new Cat(2)){
            PenKit.Quality(g);g.Clear(Color.FromArgb(248,246,240));Cat.BodyOutline=false;
            for(int y=0;y<rows.Length;y++){
                string[] a=rows[y].Split('/');
                int id=int.Parse(a[0]);string name=a[1];
                int middle=a.Length>2?int.Parse(a[2]):LengthOf(name)/2;
                int step=a.Length>3?int.Parse(a[3]):LengthOf(name)/8;
                for(int i=0;i<col;i++){
                    int tick=Math.Max(0,middle+(i-3)*step);
                    var p=Capture(id,name,tick);
                    if(a.Length>4&&a[4]!="live")p.yaw=double.Parse(a[4],CultureInfo.InvariantCulture);
                    var v=PetLook.Original(id);
                    if(a.Length>5){v.Hat=HatType.Knit;v.Collar=CollarType.Scarf;}
                    c.Preview=v;
                    Draw(c,g,id,p,i*168+84,117+161*y,1.11f,tick*.01);
                    g.DrawString(id+" "+name+" "+tick,font,Brushes.DimGray,16+i*168,140+y*161);
                }
            }
            b.Save(Path.Combine(dir,"strip.png"),ImageFormat.Png);
        }
    }
}
