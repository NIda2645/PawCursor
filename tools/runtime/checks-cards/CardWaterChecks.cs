#if PAW_CARD_LAB
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;

internal static class CardWaterChecks
{
    static readonly GroveKind[] kinds={GroveKind.Jellyfish,GroveKind.Octopus,GroveKind.Seal,GroveKind.Shark,GroveKind.Axolotl,GroveKind.Turtle};
    static readonly int[] species=new int[kinds.Length];
    static string dest;
    static int failures;
    static void Check(bool ok,string why){if(!ok&&failures++<9)Console.WriteLine(why);}
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();MediaStore.VerifyAll();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            dest=Path.GetFullPath(args.Length>0?args[0]:Path.Combine(root,"water"));
            Directory.CreateDirectory(dest);
            Outfits.Load(Path.Combine(dest,Guid.NewGuid().ToString("N")));
            for(int n=0;n<kinds.Length;n++){
                species[n]=-1;
                for(int i=0;i<Cat.CoatCount;i++){
                    var a=AnimalBook.Get(i);
                    if(a!=null&&a.Guest==kinds[n]){species[n]=i;break;}
                }
                if(species[n]<0)throw new Exception("Unresolved "+kinds[n]);
            }
            Samples();
            Validate(Array.IndexOf(args,"--all")>=0);
            return failures==0?0:1;
        }catch(Exception ex){Console.WriteLine(ex);return 1;}
    }
    static FrameInput Move(int id,int index,double dt,double since,bool spot){
        double t=index*dt;
        double a=t*1.38;
        double x=spot?280+Math.Min(2,t)*132:400-244*Math.Cos(a);
        double y=spot?245:224-22*Math.Sin(2*a);
        double velocity=spot?170:244*1.38*Math.Sin(a);
        double yaw=Math.Atan2(velocity,70);
        double px=x+Math.Sin(yaw)*39,py=y+Math.Cos(yaw)*39*Axes.Below;
        return new FrameInput{dt=dt,time=since+t,x=px,y=py,gazeX=px,gazeY=py,width=1080,height=640,
            animal=id,reset=index==0,classic=true,guided=true,lockX=x,lockY=y,face=yaw,demo="",unit=1,suppressIdle=true};
    }
    static FrameInput PathCase(int id,int f,int fps,int mode){
        double t=(double)f/fps;
        // Start still, cruise slowly, accelerate, bank through a round turn,
        // coast down and settle. Use the same virtual cursor on every machine.
        double u=Ease.Bound(t-.5,0,2),v=Ease.Bound(t-2.5,0,.8);
        double x=360+u*68+68*v+(.5/.8)*(339-68)*v*v+339*Ease.Bound(t-3.3,0,1.32);
        double a=Ease.Ramp(t,4.62,5.58)*Math.PI,r=76;
        x+=r*Math.Sin(a)-339*Ease.Bound(t-5.58,0,.87);
        double b=Ease.Bound(t-6.45,0,1.45);
        x-=339*(b-b*b/(2*1.45));
        double y=418+r*(1-Math.Cos(a))*Axes.Below;
        bool tether=mode==0;
        return new FrameInput{time=48133.2+t,dt=1.0/fps,x=x,y=y,gazeX=x,gazeY=y,
            width=1720,height=930,unit=1,reset=f==0,animal=id,tether=tether,reach=38,
            guided=tether,demo="",suppressIdle=true,reduced=mode==2};
    }
    const int D=304;
    static readonly int[] reference=new int[D*D];
    static unsafe void Inspect(Cat model,Cat peer,Graphics g,IntPtr dib,int id,Posture p,double time,ref double low,ref int nb){
        g.Clear(Color.Transparent);g.Flush();
        model.DrawDirect(dib,D,g,152,203,1.53f,id,p,time);g.Flush();
        low=Math.Min(low,model.LowWater());nb++;
        var kind=AnimalBook.Get(id).Guest;
        if(kind!=GroveKind.Jellyfish&&kind!=GroveKind.Octopus)return;
        if(p.stretch>0||p.gesture>0||p.wristL>0||p.wristR>0)return;
        System.Runtime.InteropServices.Marshal.Copy(dib,reference,0,reference.Length);
        // Deliberately feed impossible toe coordinates. A free-swimming arm
        // must render exactly the same way, including its soft shadow.
        for(int k=0;k<4;k++)p.Put(k,new V(k%2==0?-43:27,k+4,39-k*9));
        g.Clear(Color.Transparent);g.Flush();
        peer.DrawDirect(dib,D,g,152,203,1.53f,id,p,time);g.Flush();
        int* pixels=(int*)dib;
        for(int i=0;i<reference.Length;i++)if(reference[i]!=pixels[i])
            throw new InvalidOperationException("Strand followed a walking leg "+id+" at "+time);
    }
    static void Validate(bool full){
        var dib=System.Runtime.InteropServices.Marshal.AllocHGlobal(D*D*4);
        int nb=0,simulated=0,pressed=0;
        try{
            using(var image=new Bitmap(D,D,4*D,PixelFormat.Format32bppPArgb,dib))
            using(var g=Graphics.FromImage(image))
            using(var model=new Cat(2))
            using(var peer=new Cat(2))
            using(var report=new StreamWriter(Path.Combine(dest,"water-steps.tsv"))){
                report.WriteLine("name\tfps\tmode\tminY\tpeakHead60\twrist60\tidleSpan\teffortMax\teffortEnd");
                for(int n=0;n<kinds.Length;n++){
                    var id=species[n];string name=kinds[n].ToString();
                    var spec=AnimalBook.Get(id);
                    model.Preview=peer.Preview=PetLook.Original(id);
                    foreach(int fps in new[]{24,30,60,144})for(int mode=0;mode<3;mode++){
                        var k=new Kitten();
                        double low=100,headStep=0,frontStep=0,slow=1000,high=-1000,effort=0,off=1;
                        Posture prev=Posture.Stand();
                        for(int i=0;i<=12*fps;i++){
                            var f=PathCase(id,i,fps,mode);
                            double age=(double)i/fps;
                            k.Step(f);var p=k.pose;simulated++;
                            Check(p.ground<.003,name+" walking weight "+p.ground);
                            Check(!Double.IsNaN(p.head.x+p.chest.y+p.hips.y+p.look.z+p.scale),name+" bad coordinates");
                            if(i>1){
                                headStep=Math.Max(headStep,(p.head-prev.head).Length*fps/60.0);
                                frontStep=Math.Max(frontStep,(p.fl-prev.fl).Length*fps/60.0);
                            }
                            prev=p;
                            if(age>=9.5){
                                slow=Math.Min(slow,p.head.y);high=Math.Max(high,p.head.y);
                                off=p.cradle.z;
                            }
                            effort=Math.Max(effort,p.cradle.z);
                            if(full||fps==30&&mode==0||i%fps==0)
                                Inspect(model,peer,g,dib,id,p,f.time,ref low,ref nb);
                        }
                        report.WriteLine(String.Join("\t",name,fps,mode,low,headStep,frontStep,high-slow,effort,off));
                        string at=name+" "+fps+"Hz mode "+mode;
                        Check(low>1,at+" low "+low);
                        Check(headStep<1.65,at+" head jerk "+headStep);
                        Check(frontStep<2.2,at+" step jerk "+frontStep);
                        Check(high-slow>.34,at+" rigid idle "+(high-slow));
                        Check(effort>.16&&off<.13,at+" effort "+effort+" end "+off);
                    }
                    // Contacts are permitted on a deliberate tap. They must
                    // complete, retract and not bring back a grounded pose.
                    foreach(int paw in new[]{1,2,3}){
                        var k=new Kitten();bool tapped=false;double low=100;
                        for(int i=0;i<290;i++){
                            var f=Move(id,i,1.0/60,146250,true);
                            if(i==181)f.press=paw;
                            k.Step(f);simulated++;
                            if(k.hit!=0)tapped=true;
                            if(i>163&&(full||i%6==0))Inspect(model,peer,g,dib,id,k.pose,f.time,ref low,ref nb);
                            if(i>265)Check(k.pose.wristL==0&&k.pose.wristR==0&&k.pose.ground<.001,"arm retraction "+name);
                        }
                        Check(tapped,"missed tap "+name+" "+paw);
                        if(tapped)pressed++;
                    }
                }
            }
        }finally{System.Runtime.InteropServices.Marshal.FreeHGlobal(dib);}
        Console.WriteLine("Water: "+simulated+" simulation frames, "+nb+" native renders, "+pressed+" explicit taps. Failures "+failures);
    }
    static void Samples(){
        using(var cat=new Cat(3))
        using(var sheet=new Bitmap(1184,kinds.Length*160,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(sheet)){
            g.Clear(Color.FromArgb(234,247,252));
            for(int n=0;n<kinds.Length;n++){
                int id=species[n];var k=new Kitten();
                double low=1000,high=-1000,vmax=0;V last=V.Z;
                for(int j=0;j<=120;j++){
                    var input=Move(id,j,1.0/60,8155,true);
                    k.Step(input);var p=k.pose;
                    if(j>=31){
                        low=Math.Min(low,p.fl.y);
                        high=Math.Max(high,p.fl.y);
                        vmax=Math.Max(vmax,(p.fl-last).Length);
                    }
                    last=p.fl;
                    if(j>=36&&j%12==0){
                        var state=g.Save();
                        g.TranslateTransform((j/12-3)*148+74,160*n+122);
                        g.ScaleTransform(1.24f,1.24f);
                        cat.Preview=PetLook.Original(id);cat.CardState=k.state;
                        cat.Draw(g,id,p,input.time);
                        g.Restore(state);
                    }
                }
                Console.WriteLine("{0}: Y {1:F2}..{2:F2}, max step {3:F2}, state {4}",kinds[n],low,high,vmax,k.state);
            }
            sheet.Save(Path.Combine(dest,"swim.png"),ImageFormat.Png);
        }
    }
}
internal sealed partial class Cat
{
    internal double LowWater(){
        if(xMin<=radius||yMin<=radius||xMax>=w-radius-1||yMax>=h-radius-1)
            throw new InvalidOperationException("Clipped swimmer "+coat);
        double low=200;
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            if(parts[i]==0)continue;
            low=Math.Min(low,new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up));
        }
        if(low>=100||double.IsNaN(low))throw new InvalidOperationException("Invisible swimmer "+coat);
        return low;
    }
}
#endif
