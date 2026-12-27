using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Pocket;

internal static partial class AnimalAudit
{
    const int ReelW=1440,ReelH=900,ReelFPS=30,PageSeconds=7;
    static void Leaf(Graphics g,float x,float y,float dx,float dy,float w,Color color){
        using(var shape=new GraphicsPath())
        using(var brush=new SolidBrush(color)){
            shape.AddBezier(x,y,x+.25f*dx-w,y+.65f*dy,x+.75f*dx-w,y+dy,x+dx,y+dy);
            shape.AddBezier(x+dx,y+dy,x+.74f*dx+w,y+.77f*dy,x+.57f*dx+w,y+.04f*dy,x,y);
            g.FillPath(brush,shape);
        }
    }
    static void Meadow(Graphics g,Encounter e){
        var tint=Pigment(e.Tint);
        var saved=g.Save();
        using(var clip=new GraphicsPath()){
            clip.AddEllipse(658,116,610,610);g.SetClip(clip);
            using(var sky=new LinearGradientBrush(new Rectangle(658,116,610,610),tint,Pigment(0xfffcf6),90)){
                g.FillRectangle(sky,658,116,610,610);
            }
            Dot(g,0xfffaf0,1108,250,68);
            using(var hill=new GraphicsPath())
            using(var brush=new SolidBrush(Color.FromArgb(92,tint))){
                hill.AddBezier(580,427,829,284,945,613,1290,306);
                hill.AddLine(1290,306,1290,776);hill.AddLine(1290,776,580,776);
                g.FillPath(brush,hill);
            }
            using(var hill=new GraphicsPath())
            using(var brush=new SolidBrush(tint)){
                hill.AddBezier(570,350,840,590,1070,396,1330,535);
                hill.AddLine(1330,535,1330,749);hill.AddLine(1330,749,570,749);
                g.FillPath(brush,hill);
            }
            using(var ground=new SolidBrush(Color.FromArgb(107,255,255,255)))g.FillEllipse(ground,486,505,984,333);
            foreach(int sign in new[]{-1,1}){
                int xx=963+sign*199,yy=sign==1?594:540;
                var c=Color.FromArgb(99,Pigment(e.Mark));
                Leaf(g,xx,yy,sign*8,-52,12,c);
                Leaf(g,xx,yy,sign*35,-25,9,c);
                Leaf(g,xx,yy,sign*(-20),-28,8,c);
                using(var pen=new Pen(c,3)){pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,xx-20,yy,xx+23,yy);}
            }
        }
        g.Restore(saved);
    }
    static Bitmap Scenery(int sheet){
        var b=new Bitmap(ReelW,ReelH,PixelFormat.Format32bppPArgb);
        var e=lineup[sheet];
        int n=e.Ids.Length;
        using(var g=Graphics.FromImage(b))
        using(var mini=new Cat(3)){
            PenKit.Quality(g);g.Clear(Pigment(0xfffcf6));
            Signature(g,83,59,224);
            Label(g,"小伙伴图鉴",341,83,20,0x786965,false,false);
            Types(g,"0"+(sheet+1)+"   /   06",1256,83,23,0x474051,true,false);
            Meadow(g,e);
            Types(g,e.En,88,224,22,e.Mark,true,false);
            Label(g,e.Zh,76,307,80,0x272337,true,false);
            float row=606;
            for(int i=0;i<n;i++){
                int id=e.Ids[i];
                float x=150+i*161;
                Dot(g,e.Tint,x,row-15,67);
                mini.Preview=PetLook.Original(id);
                Posture pose=PortraitPose(id,i);
                if(sheet<2)pose.yaw=i==0?.526:i==1?-.18:-.675;
                Draw(mini,g,id,pose,x,row+(sheet<2?22:32),sheet<2?1.44f:1.64f,.5);
                Label(g,e.Names[i],x,row+87,20,0x413747,false,true);
            }
            for(int i=0;i<lineup.Length;i++){
                int x=84+i*214;
                using(var pen=new Pen(Pigment(i<sheet?0xff7c4d:0xe7e0d9),4)){
                    pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,x,786,x+197,786);
                }
                Label(g,lineup[i].Zh,x+98,832,22,i==sheet?0xb4431a:0x796e6c,i==sheet,true);
            }
        }
        return b;
    }
    static void ReelFrame(Graphics g,Cat c,Bitmap card,Kitten k,int index,double t){
        var item=lineup[index];
        PenKit.Quality(g);
        g.DrawImageUnscaled(card,0,0);
        string caption=t<1.35?item.Call:t<4.14?item.Trait:item.Encore;
        float x=84+index*214;
        using(var pen=new Pen(Pigment(0xff5c21),5)){
            pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,x,786,x+(float)(197*t/PageSeconds),786);
        }
        Label(g,caption,125,425,34,item.Mark,true,false);
        const float mid=425;
        for(int i=-2;i<=2;i++){
            float h=(float)((8-2.61*Math.Abs(i))*(1+.62*Math.Sin(t*17+i*.85)));
            using(var pen=new Pen(Pigment(item.Mark),4)){
                pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,101+6*i,mid-h,101+6*i,mid+h);
            }
        }
        var p=k.pose;
        // The stage camera has a fixed heading throughout the shot. Only
        // the actual animal changes its pose or turns about its contacts.
        p.yaw-=k.path.yaw+(index<2?.75:index==3?.22:.524);
        float zoom=index<2?3.63f:index==5?3.77f:4.02f;
        Draw(c,g,item.Ids[0],p,965,index<2?544:562,zoom,t);
    }
    static void Reel(){
        Require(CompleteLineup(),"The reel needs all six friends");
        bool before=Cat.BodyOutline;Cat.BodyOutline=false;
        int duration=PageSeconds*lineup.Length;
        string name="friends";
        var psi=new ProcessStartInfo(Environment.GetEnvironmentVariable("PAW_REVIEW_ENCODER"),
            "-hide_banner -loglevel error -nostdin -y -f rawvideo -pix_fmt bgra -video_size "+ReelW+"x"+ReelH+
            " -framerate "+ReelFPS+" -i pipe:0 -vf format=yuv420p -an -c:v libx264 -threads 4 -preset veryfast -crf 15 -movflags +faststart \""+Path.Combine(dir,name+"-images.mp4")+"\"");
        psi.UseShellExecute=false;psi.RedirectStandardInput=true;psi.CreateNoWindow=true;
        byte[] data=new byte[ReelW*ReelH*4];
        using(var sound=new RecordedEffects(duration))
        using(var image=new Bitmap(ReelW,ReelH,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(image))
        using(var cat=new Cat(4))
        using(var process=Process.Start(psi)){
            using(var output=process.StandardInput.BaseStream){
                for(int page=0;page<lineup.Length;page++){
                    var e=lineup[page];
                    int id=e.Ids[0],start=page*PageSeconds;
                    cat.Preview=PetLook.Original(id);
                    var actor=Actor();int tick=-240;
                    sound.Mixer.ResetScene();
                    int previous=sound.count;
                    using(var card=Scenery(page)){
                        for(int i=0;i<PageSeconds*ReelFPS;i++){
                            double t=i/(double)ReelFPS;
                            while(tick<=(int)Math.Round(t*100)){
                                string cmd=tick==20?"meow":tick==135?"knead":tick==414?"purr360":"";
                                var f=new FrameInput{time=4+tick*.01,dt=.01,unit=1.16,width=1280,height=800,x=640,y=400,
                                    animal=id,reset=tick==-240,onStage=true,demo=cmd};
                                actor.Step(f);
                                if(tick>=0){
                                    double when=start+tick*.01;
                                    sound.Mixer.PartnerStep(id,actor.state,when,actor.hit,actor.voice,actor.motionCue);
                                    sound.Harvest(when);
                                }
                                tick++;
                            }
                            ReelFrame(g,cat,card,actor,page,t);
                            if(i==16||i==80||i==155)image.Save(Path.Combine(dir,"reel-"+page+"-"+i+".png"),ImageFormat.Png);
                            var bits=image.LockBits(new Rectangle(0,0,ReelW,ReelH),ImageLockMode.ReadOnly,image.PixelFormat);
                            try{Marshal.Copy(bits.Scan0,data,0,data.Length);}finally{image.UnlockBits(bits);}
                            output.Write(data,0,data.Length);
                        }
                    }
                    Require(sound.count-previous>=3,"A sound is missing in "+e.Key);
                }
            }
            process.WaitForExit();Require(process.ExitCode==0,"Reel encoder");
            sound.Finish(dir,name);
            Console.WriteLine("Recorded {0} frames / {1} species / {2} live sounds.",duration*ReelFPS,lineup.Length,sound.count);
        }
        Cat.BodyOutline=before;
    }
}
