#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using Pocket;

// The turn after a click borrows clearance from the tracking layer. Check
// the displayed foot at common refresh rates, not just the internal path.
internal static class CardHandoffChecks
{
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}

    static int Seams(){
        var h=new MonitorHandoff();
        var here=new Rectangle(-1400,-1080,1400,1080);
        var beside=new[]{new Rectangle(0,-910,1680,910),new Rectangle(-3010,-1160,1610,1160),
            new Rectangle(-1440,0,1440,800),new Rectangle(-1500,-1960,1500,880)};
        int n=0;
        foreach(float dpi in new[]{1f,1.25f,1.5f,1.75f,2f,2.5f})
            foreach(int hz in new[]{24,30,60,75,90,120,144,165,240})
            for(int side=0;side<4;side++){
                var next=beside[side];
                float scale=dpi==1?2:1;
                Point p=new[]{new Point(0,-495),new Point(-1401,-411),new Point(-670,0),new Point(-466,-1081)}[side];
                int dx=side==0?1:side==1?-1:0,dy=side==2?1:side==3?-1:0;
                int limit=(int)Math.Ceiling(12*dpi);
                Point edge=new Point(p.X+(limit-1)*dx,p.Y+(limit-1)*dy);
                Point outside=new Point(p.X+limit*dx,p.Y+limit*dy);
                Check(!h.Hold(here,next,p,dpi,dpi,0,false),"same scale delayed");
                for(int k=0;k<12;k++){
                    for(int i=0;i<Math.Max(1,hz*6/100);i++)
                        Check(h.Hold(here,next,edge,dpi,scale,k+i/(double)hz,false),"jitter switched too early");
                    h.Reset();
                }
                Check(h.Hold(here,next,p,dpi,scale,91,false),"edge");
                Check(!h.Hold(here,next,p,dpi,scale,91.01,true),"interaction delayed");
                Check(h.Hold(here,next,p,dpi,scale,95,false),"begin");
                Check(!h.Hold(here,next,outside,dpi,scale,95.001,false),"deliberate move delayed");
                int turns=0;
                while(h.Hold(here,next,p,dpi,scale,111+turns/(double)hz,false)&&turns<hz)turns++;
                Check(turns==(int)Math.Ceiling(.1*hz),"time threshold");
                Check(!h.Hold(here,new Rectangle(next.Left+2,next.Top+2,next.Width,next.Height),p,dpi,scale,120,false),"taskbar gap");
                n++;
            }
        return n;
    }
    static double Norm(double x,double y){return Math.Sqrt(x*x+y*y);}
    [STAThread] static int Main(string[] args){
        try{
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            if(args.Length!=1)throw new ArgumentException("Pass an output directory");
            Directory.CreateDirectory(args[0]);
            int seams=Seams();
            var role=new Partner{Id=0,Kind=Partner.Cat,Spot=Partner.Classic,Size=2};
            int tests=0,frames=0,clicked=0,lost=0;
            double worst=0,peakRate=0;
            using(var log=new StreamWriter(Path.Combine(args[0],"turns.csv"))){
                log.WriteLine("hz,dpi,angle,shape,pace,click,hits,peak_i,extra_u,step_u,mouse_u,accel_u,seconds");
                foreach(int hz in new[]{24,30,60,75,120,144,165,240})
                foreach(float dpi in new[]{1f,1.5f,2f})
                for(int j=0;j<16;j++)
                for(int shape=0;shape<3;shape++)
                foreach(double pace in new[]{145,480,855})
                for(int click=0;click<=1;click++){
                    var guide=DesktopGuide.ForDesktop();
                    var pet=new Kitten();
                    double u=1.14*dpi,dt=1.0/hz,angle=j*Math.PI/8;
                    int hits=0,peak=0;
                    double extra=0,maxShift=0,maxCursor=0,maxAccel=0,x=0,y=0,px=0,py=0,lx=0,ly=0;
                    for(int i=-hz/2;i<=hz;i++){
                        double t=i*dt;
                        double d=Math.Min(t,.4),along=d*pace,cross=0;
                        if(shape==1){
                            const double w=5.1;
                            along=pace/w*Math.Sin(d*w);cross=pace/w*(1-Math.Cos(d*w));
                        }
                        if(shape==2&&d>.065)along=(.13-d)*pace;
                        double mx=Math.Round(1900+u*(Math.Cos(angle)*along-Math.Sin(angle)*cross));
                        double my=Math.Round(1600+u*(Math.Sin(angle)*along+Math.Cos(angle)*cross));
                        var f=new FrameInput{time=10+t,dt=dt,x=mx,y=my,unit=u,reset=i==-hz/2,demo="",
                            press=i==0?click:0,leftHeld=i==0&&click!=0};
                        guide.Cat(pet,role,new RectangleF(0,0,3800,3200),dpi,f);
                        if(pet.hit!=0)hits++;
                        double dx=(pet.x-x)/u,dy=(pet.y-y)/u;
                        if(i>=0){
                            double step=Norm(dx,dy),cursor=Norm(mx-px,my-py)/u;
                            if(step-cursor>extra){extra=step-cursor;peak=i;maxShift=step;maxCursor=cursor;}
                            maxAccel=Math.Max(maxAccel,Norm(dx-lx,dy-ly));
                            Check(!double.IsNaN(step)&&!double.IsInfinity(step),"invalid frame");
                        }
                        x=pet.x;y=pet.y;px=mx;py=my;lx=dx;ly=dy;frames++;
                    }
                    log.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8:F3},{9:F3},{10:F3},{11:F3},{12:F4}",
                        hz,dpi,j,shape,pace,click,hits,peak,extra,maxShift,maxCursor,maxAccel,peak*dt);
                    tests++;clicked+=hits;
                    if(click!=hits)lost++;
                    worst=Math.Max(worst,extra);
                    peakRate=Math.Max(peakRate,extra*hz);
                }
            }
            Console.WriteLine("Seams {0}, paths {1}, frames {2}, clicks {3}, missing/duplicate {4}, peak extra {5:F2}u",
                seams,tests,frames,clicked,lost,worst);
            Check(lost==0,"wrong number of strikes");
            // A snap from the borrowed foot is nearly frame-rate independent.
            // A continuous return covers less distance on shorter frames.
            Check(peakRate<1550,"discontinuous return: "+peakRate+" units per second");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
#endif
