#if PAW_CARD_LAB
using System;
using Pocket;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

internal static partial class CardTideCinema
{
    sealed class Lane : IDisposable
    {
        readonly int value,id,rank;
        readonly Series series;
        readonly Cat model;
        readonly PetLook look;
        readonly Kitten kitten;
        readonly CardTrailRun run;
        readonly CardTrailInk brush;
        readonly Graphics g;
        internal readonly Bitmap Panel;
        internal readonly Rectangle Box;
        float zoom,x0,y0,drift;
        double cycle;
        Rectangle extent;
        int marks;
        static readonly int[] cats={1,3,2,5,4,6,7,8,9,10,12,14};
        internal Lane(Series mode,int v,int i,Rectangle box){
            series=mode;value=v;rank=i;Box=box;
            Panel=new Bitmap(box.Width,box.Height,PixelFormat.Format32bppPArgb);
            g=Graphics.FromImage(Panel);PenKit.Quality(g);
            model=new Cat(mode==Series.Pets?4:3);
            PetLook costume;
            if(mode==Series.Pets){
                id=CardTide.BaseId(v);costume=CardTide.Look(v);
            }else if(mode==Series.Trails){
                int water=v==27?CardTide.Humpback:v==28?CardTide.Dolphin:v==29?CardTide.Bobtail:
                    v==30?CardTide.Clownfish:v==31?CardTide.Puffer:v==32?CardTide.Angler:0;
                id=water==0?cats[(v-1)%cats.Length]:CardTide.BaseId(water);
                costume=water==0?Outfits.Saved[id]:CardTide.Look(water);costume.CardTrail=(byte)v;
                run=new CardTrailRun();kitten=new Kitten();brush=new CardTrailInk();
            }else{
                int home=v==2?CardHome.Corgi:v==3?CardHome.Samoyed:v==7?CardHome.Fold:
                    v==8?CardHome.Bengal:v==10?CardHome.Chinchilla:v==14?CardHome.Husky:
                    v==15?CardHome.Persian:v==17?CardHome.SnowLeopard:0;
                int tide=v==9?CardTide.Hummer:v==11?CardTide.Puffin:v==12?CardTide.Dove:
                    v==13?CardTide.HornedFrog:v==16?CardTide.Cockatoo:v==18?CardTide.Clownfish:
                    v==19?CardTide.Seahorse:v==20?CardTide.Narwhal:v==21?CardTide.Dolphin:
                    v==22?CardTide.Mudskipper:v==23?CardTide.Puffer:v==24?CardTide.Bobtail:0;
                if(home!=0){id=CardHome.BaseId(home);costume=CardHome.Look(home);}
                else if(tide!=0){id=CardTide.BaseId(tide);costume=CardTide.Look(tide);}
                else{id=v==1?1:v==4?3:v==5?6:4;costume=Outfits.Saved[id];}
                if(!CardFlairs.Supports(v,id))throw new InvalidOperationException("inactive flair "+v);
                costume.CardAura=(byte)v;
            }
            look=costume;
            if(kitten!=null)kitten.CardRider(look,false);
        }
        static unsafe Rectangle Pixels(Bitmap surface){
            int left=surface.Width,right=-1,top=surface.Height,bottom=-1;
            var data=surface.LockBits(new Rectangle(0,0,surface.Width,surface.Height),ImageLockMode.ReadOnly,surface.PixelFormat);
            try{
                for(int y=0;y<data.Height;y++){
                    uint* row=(uint*)((byte*)data.Scan0+data.Stride*y);
                    for(int x=0;x<data.Width;x++){
                        if(row[x]>>24<38)continue;
                        left=Math.Min(left,x);right=Math.Max(right,x);
                        top=Math.Min(top,y);bottom=Math.Max(bottom,y);
                    }
                }
            }finally{surface.UnlockBits(data);}
            return right<0?Rectangle.Empty:Rectangle.FromLTRB(left,top,right+1,bottom+1);
        }
        static Rectangle Merge(Rectangle current,Rectangle add){
            if(add.IsEmpty)return current;
            return current.IsEmpty?add:Rectangle.Union(current,add);
        }
        // Fit the complete orbit once, never zoom in and out with each step.
        internal void Measure(int frames){
            if(series==Series.Trails){
                zoom=Panel.Height>300?2.26f:1.53f;
                return;
            }
            Rectangle bounds=Rectangle.Empty;
            using(var probe=new Cat(1))
            using(var temp=new Bitmap(274,252,PixelFormat.Format32bppPArgb))
            using(var canvas=Graphics.FromImage(temp)){
                PenKit.Quality(canvas);
                for(int n=0;n<frames;n+=5){
                    canvas.Clear(Color.Transparent);
                    canvas.ResetTransform();canvas.TranslateTransform(137,172);
                    PaintAnimal(probe,canvas,n);canvas.Flush();
                    bounds=Merge(bounds,Pixels(temp));
                }
            }
            if(bounds.IsEmpty)throw new InvalidOperationException("empty orbit");
            drift=series==Series.Pets?19f:0f;
            float width=Box.Width-72-2*drift, height=Box.Height-167;
            zoom=Math.Min(series==Series.Pets?3.98f:3.17f,Math.Min(width/bounds.Width,height/bounds.Height));
            x0=Box.Width*.5f-(.5f*(bounds.Left+bounds.Right)-137)*zoom;
            y0=Box.Height*.499f-(.5f*(bounds.Top+bounds.Bottom)-172)*zoom;
        }
        void PaintAnimal(Cat rig,Graphics canvas,int n){
            double t=n/(double)Fps;
            double time=t+(rank*.093+.23);
            Posture p;
            if(series==Series.Flairs){
                string state=CardFlairs.State(value);
                p=CardFlairs.PreviewPose(value,id,time,false,look.Buddy==0&&look.Myth==0);
                p.yaw+=state=="run"?1.04:state=="pounce"?.61:state=="pawLeft"?-.21:(value==18?-.81:-.4);
                rig.CardState=state;
            }else{
                var animal=AnimalBook.Get(id);
                double arrival=.57+(rank%3)*.13;
                double k=Ease.Window(t,arrival,1.68,4.42,5.49);
                double speed=Ease.Window(t,.94+rank*.047,1.98,4.01,5.2);
                double phase=Ease.Fraction(time*(1.63+value%4*.11)+.073*value);
                p=Moves.Sit(time,false);
                AnimalMotion.Expression(animal,ref p,"sit",time);
                double len=Ease.Mix(animal.Step,animal.Dash,speed);
                var move=Moves.Locomotion(speed,phase,len);
                if(FlightMotion.Winged(value)){
                    // Match the desktop takeoff and wing clock, independent
                    // of the slow turntable motion of each portrait.
                    if(FlightMotion.Hovers(value)){
                        move=Posture.Stand();
                        AnimalMotion.Expression(animal,ref move,"idle",time);
                    }else AnimalMotion.Travel(animal,ref move,phase,0,animal.Step);
                    double takeoff=Ease.Ramp(speed,.19,.67);
                    double airTime=Math.Max(0,t-1.06-rank*.047);
                    double wings=Ease.Fraction(airTime*FlightMotion.Rate(animal,value));
                    double bank=.34*(Ease.Window(t,1.15,1.54,2.13,2.6)-Ease.Window(t,3.01,3.44,4.52,5.06));
                    Posture flying=AnimalMotion.WingPose(animal,value,wings,speed,bank,airTime,false);
                    move=Posture.Mix(move,flying,takeoff);
                }else AnimalMotion.Travel(animal,ref move,phase,speed,len);
                p=Posture.Mix(p,move,k);
                double scan=Ease.Ramp(t,arrival,2.46)-Ease.Ramp(t,3.04,4.98);
                double start=-.84-.084*(value%3);
                p.yaw=start+scan*(2.21+.047*(rank%3))+.17*Math.Sin(time*1.56);
                rig.CardState=k<.01?"sit":speed<.52?"walk":"run";
            }
            rig.Preview=look;rig.CardReduced=false;rig.CardSeconds=-1;
            rig.Draw(canvas,id,p,time);
        }
        internal void Step(int n){
            cycle=n/(double)Fps;
            double t=cycle;
            double shift=.055*(rank%3);
            double outwards=Ease.Ramp(t,.06+shift,2.81+shift);
            double inward=Ease.Ramp(t,3.14+shift,6.01+shift);
            double along=outwards-inward;
            double radius=Panel.Height>300?161:124;
            double x=radius+(Panel.Width-2*radius)*along;
            double y=Panel.Height*(Panel.Height>300?.696:.733)-4*Math.Sin(along*5.91);
            double speed=n==0?0:(x-kitten.x)*Fps;
            double face=Math.Atan2(speed,53);
            double gx=x+Math.Sin(face)*39*zoom,gy=y+Math.Cos(face)*39*zoom*Axes.Below;
            kitten.Step(new FrameInput{
                time=t+8,dt=1.0/Fps,reset=n==0,animal=id,width=Panel.Width,height=Panel.Height,
                unit=zoom,x=gx,y=gy,gazeX=gx,gazeY=gy,classic=true,guided=true,face=face,
                lockX=x,lockY=y,demo="",suppressIdle=true});
            run.Advance(value,t,(float)kitten.x,(float)kitten.y,zoom,2.36f,kitten.state,n==0,CardTracks.Wake(id,look.Buddy,look.Myth,kitten.pose));
            marks=Math.Max(marks,run.Count);
        }
        internal void Draw(int n){
            g.ResetTransform();g.Clear(Color.Transparent);
            if(series==Series.Trails){
                Step(n);
                run.Paint(g,brush,new Rectangle(0,0,Panel.Width,Panel.Height),cycle,Point.Empty,2.36f);
                model.Preview=look;model.CardReduced=false;model.CardSeconds=-1;model.CardState=kitten.state;
                g.TranslateTransform((float)kitten.x,(float)kitten.y);g.ScaleTransform(zoom,zoom);
                Posture p=kitten.pose;
                p.look.x-=.29*Math.Sin(p.yaw);
                model.Draw(g,id,p,cycle);
            }else{
                double u=n/(double)Fps;
                double path=2*Ease.Ramp(u,.79,3.36)-2*Ease.Ramp(u,3.48,5.41)-1;
                g.TranslateTransform(x0+drift*(float)path,y0);g.ScaleTransform(zoom,zoom);
                PaintAnimal(model,g,n);
            }
            g.Flush();
            Rectangle ink=Pixels(Panel);
            if(ink.IsEmpty)throw new InvalidOperationException("blank panel "+value);
            extent=Merge(extent,ink);
        }
        internal void Verify(){
            if(extent.Left<=1||extent.Top<=1||extent.Right>=Panel.Width-1||extent.Bottom>=Panel.Height-1)
                throw new InvalidOperationException("clipping "+value+" "+extent);
            if(series==Series.Trails&&marks<3)throw new InvalidOperationException("no gait "+value);
            if(extent.Top<46||series!=Series.Trails&&extent.Bottom>Panel.Height-51)
                Console.WriteLine("Check title "+value+" extent "+extent);
        }
        public void Dispose(){
            if(brush!=null)brush.Dispose();
            model.Dispose();g.Dispose();Panel.Dispose();
        }
    }
}
#endif
