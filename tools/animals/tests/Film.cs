using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

// A deterministic recording of the actual editor. The click path targets
// rendered hit zones and never sends input to the desktop or writes settings.
internal static partial class AnimalAudit
{
    static void Film(){using(var w=new StudioWindow())w.RecordDemo(dir);}
}
sealed partial class StudioWindow
{
    struct Stop{
        internal double time;
        internal string tag;
        internal int k;
        internal Stop(double t,string name,int i){time=t;tag=name;k=i;}
    }
    PointF Destination(Stop s){
        foreach(var z in zones)
            if(z.Tag==s.tag&&z.Index==s.k)return new PointF(z.Rect.Left+.63f*z.Rect.Width,z.Rect.Top+.59f*z.Rect.Height);
        throw new Exception("Demo control not found: "+s.tag+s.k);
    }
    static void Arrow(Graphics g,PointF a,double hit){
        g.TranslateTransform(a.X,a.Y);
        if(hit>=0&&hit<.36){
            float r=8+16*(float)Ease.Ramp(hit,0,.35);
            using(var pen=new Pen(Color.FromArgb((int)(220*Ease.Ramp(hit,.34,.05)),C(0xc9480b)),2.3f))
                g.DrawEllipse(pen,-r,-r,r*2,r*2);
            float squash=(float)(1-.18*Ease.Pulse(hit,.035,.13));
            g.ScaleTransform(squash,squash);
        }
        PointF[] pts={new PointF(0,0),new PointF(2.1f,20),new PointF(7,15.3f),new PointF(11.4f,23.8f),
            new PointF(15.1f,21.95f),new PointF(10.9f,13.7f),new PointF(17.8f,13.1f)};
        using(var pen=new Pen(Color.White,2.4f){LineJoin=LineJoin.Round})g.DrawPolygon(pen,pts);
        using(var b=new SolidBrush(C(0x232538)))g.FillPolygon(b,pts);
    }
    internal void RecordDemo(string folder){
        const int fps=30,duration=44;
        const float scale=1.5f;
        int rodent=IndexOf("hamster"),milk=IndexOf("milkfrog");
        int entry=AnimalBook.Groups[rodent].Presets[0];
        var book=new Roster();book.Select(Partner.New(0,entry));
        var route=new[]{
            new Stop(.9,"lookSpecies",rodent),new Stop(1.96,"role",entry+3),
            new Stop(2.93,"lookLong",1),new Stop(3.91,"lookView",2),
            new Stop(5.31,"cat",1),new Stop(8.05,"lookBreed",3),
            new Stop(9.22,"cat",3),new Stop(10.64,"lookAll",0),
            new Stop(11.59,"lookCast",1),new Stop(12.52,"lookTab",1),
            new Stop(13.44,"lookPaint",12),new Stop(14.23,"lookTab",2),
            new Stop(15.13,"lookHat",2),new Stop(16.05,"lookNeck",1),
            new Stop(16.91,"move",1),new Stop(18.48,"lookAll",0),
            new Stop(19.28,"lookCast",2),new Stop(20.16,"lookTheme",2),
            new Stop(21.12,"move",4),new Stop(23.21,"lookAll",0),
            new Stop(23.63,"lookTopic",(int)GalleryMap.Theme.Dusk),new Stop(24.34,"lookSpecies",IndexOf("frog")),new Stop(25.05,"cat",3),
            new Stop(26.22,"lookAll",0),new Stop(26.83,"lookTopic",(int)GalleryMap.Theme.Home),new Stop(27.57,"lookSpecies",milk),
            new Stop(28.42,"role",AnimalBook.Groups[milk].Presets[1]),new Stop(29.5,"lookTab",1),
            new Stop(30.56,"lookPrint",(int)PrintType.Wingmark),
            new Stop(31.95,"lookView",2),new Stop(32.89,"lookView",4),new Stop(33.88,"lookView",1),
            new Stop(35.2,"cat",3),new Stop(37.45,"cat",1),new Stop(40.25,"cat",8),
            new Stop(43.35,"apply",0)};
        using(var recording=new RecordedEffects(duration)){
        int frame=0;
        RolePreviewed+=delegate(int kind){recording.Mixer.ResetScene();};
        PreviewSound+=delegate(Kitten cat,int id){
            recording.Mixer.PartnerStep(id,cat.state,now,cat.hit,cat.voice,cat.motionCue);
            recording.Harvest(frame/(double)fps);
        };
        FigureSound+=delegate(Pocket.Cue cue){
            recording.Mixer.FigureCue(Selection,cue,now);
            recording.Harvest(frame/(double)fps);
        };
        using(var initial=Snapshot(new State{Book=book,Coat=entry,Lang=0,Size=1,Dpi=1,ArtReady=true},0,false)){}
        var start=new PointF(438,202);
        var target=Destination(route[0]);
        int next=0;
        double last=-.46;
        string path=Path.Combine(folder,"steps-images.mp4");
        var psi=new ProcessStartInfo(Environment.GetEnvironmentVariable("PAW_REVIEW_ENCODER"),
            "-hide_banner -loglevel error -nostdin -y -f rawvideo -pix_fmt bgra -video_size 1476x975 -framerate 30 -i pipe:0 "+
            "-vf pad=1476:976:0:0:white,format=yuv420p -an -c:v libx264 -threads 4 -preset veryfast -crf 16 -movflags +faststart \""+path+"\"");
        psi.UseShellExecute=false;psi.RedirectStandardInput=true;psi.CreateNoWindow=true;
        byte[] data=new byte[1476*975*4];
        using(var encode=Process.Start(psi)){
            using(var stream=encode.StandardInput.BaseStream){
                for(int i=0;i<fps*duration;i++){
                    frame=i;
                    double t=i/(double)fps;
                    if(next<route.Length-1&&t>=route[next].time){
                        var hit=route[next];ClickCard(hit.tag,hit.k);
                        start=target;last=t;next++;target=Destination(route[next]);
                    }
                    double e=Ease.Ramp(t,Math.Max(last+.13,route[next].time-.62),route[next].time-.085);
                    var pos=new PointF((float)Ease.Mix(start.X,target.X,e),(float)(Ease.Mix(start.Y,target.Y,e)-13*Math.Sin(e*Math.PI)));
                    FindZone(Point.Round(pos),out hoverTag,out hoverIndex);
                    StepPreview(1.0/fps);
                    using(var b=Frame(scale,false)){
                        using(var g=Graphics.FromImage(b)){
                            g.ScaleTransform(scale,scale);SetQuality(g);Arrow(g,pos,t-last);
                        }
                        if(i==126||i==195||i==288||i==506||i==650||i==766||i==938||i==1073||i==1156||i==1220)b.Save(Path.Combine(folder,"step-"+i+".png"),ImageFormat.Png);
                        var rect=new Rectangle(0,0,b.Width,b.Height);
                        var block=b.LockBits(rect,ImageLockMode.ReadOnly,b.PixelFormat);
                        try{Marshal.Copy(block.Scan0,data,0,data.Length);}finally{b.UnlockBits(block);}
                        stream.Write(data,0,data.Length);
                    }
                }
            }
            encode.WaitForExit();if(encode.ExitCode!=0)throw new InvalidDataException("Export failed");
        }
        recording.Finish(folder,"steps");
        Console.WriteLine("Recorded {0} native editor frames with {1} studio sounds.",fps*duration,recording.count);
        }
    }
}
