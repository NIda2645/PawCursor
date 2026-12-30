#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

// Each rendering rig owns one short-lived preview path. No scene is kept alive
// after its Cat goes away. Time is supplied by the wardrobe, including replay.
internal static class CardTrailPreview
{
    static readonly ConditionalWeakTable<Cat,Walker> walkers=new ConditionalWeakTable<Cat,Walker>();
    static readonly Rectangle stageArea=new Rectangle(0,0,332,277);
    sealed class Walker
    {
        readonly Kitten kitten=new Kitten();
        internal readonly CardTrailRun Run=new CardTrailRun();
        int owner=-1,trail=-1,myth=-1,buddy=-1;
        double last,radius;
        internal float Size,X,Y;
        internal Posture Pose;
        internal string State;
        void Tick(int id,int value,double time,double dt,bool reset){
            double a=1.56*time+.36;
            double x=166+radius*Math.Sin(a);
            double y=198-3.7*Math.Sin(2*a);
            double speed=radius*1.56*Math.Cos(a);
            double face=Math.Atan2(speed,52);
            double gx=x+Math.Sin(face)*39*Size,gy=y+Math.Cos(face)*39*Size*Axes.Below;
            // The same ground lock, foot solver and species gait as on desktop.
            var f=new FrameInput{
                time=time+12,dt=dt,animal=id,reset=reset,width=332,height=277,unit=Size,
                x=gx,y=gy,gazeX=gx,gazeY=gy,classic=true,guided=true,face=face,
                lockX=x,lockY=y,demo="",suppressIdle=true
            };
            kitten.Step(f);
            Pose=kitten.pose;
            Pose.look.x-=.25*Math.Sin(Pose.yaw);
            X=(float)kitten.x;Y=(float)kitten.y;
            State=kitten.state;
            Run.Advance(value,time,X,Y,Size,1.23f,State,reset,CardTracks.Wake(id,buddy,myth,Pose));
            last=time;
        }
        internal void Advance(int id,PetLook look,double time){
            int value=look.CardTrail;
            if(owner!=id||trail!=value||myth!=look.Myth||buddy!=look.Buddy||time<last||time-last>.25){
                owner=id;trail=value;myth=look.Myth;buddy=look.Buddy;
                kitten.CardRider(look,true);
                var spec=AnimalBook.Get(id);
                bool fan=look.Myth==CardMyths.Fox||look.Myth==CardMyths.Dragon||look.Myth==CardMyths.Qilin||
                    look.Myth==CardMyths.Tiger||look.Myth==CardMyths.Pegasus||
                    look.Myth==CardMyths.Eclipse||look.Myth==CardMyths.Ember||
                    buddy==100+CardTide.Manta||buddy==100+CardTide.Luna||(spec!=null&&spec.Group=="mustelid");
                bool panda=AnimalBook.Rig(id)==Cat.RedPanda;
                bool other=spec!=null;
                // Leave space for long tails on the outside of each turn.
                // Keep the same apparent size as the shorter-tailed breeds.
                bool longer=buddy==CardHome.Collie||buddy==CardHome.Jerboa||buddy==CardHome.Anteater||buddy==CardHome.Persian||
                    buddy==CardHome.SnowLeopard||buddy==CardHome.Wolf;
                radius=longer?59:myth==CardMyths.Ember?61:fan?68:panda?72:other?77:81;
                float normal=fan?1.16f:panda?1.24f:other?1.31f:1.51f;
                Size=normal*(float)Ease.Bound(AnimalBook.Scale(id),.9,1.01);
                Tick(id,value,time-1.16,1.0/60,true);
            }
            // Warm in from the preceding stride on a replay or a long pause.
            while(time-last>1.0/60+.00001)Tick(id,value,last+1.0/60,1.0/60,false);
            if(time>last+.00001)Tick(id,value,time,time-last,false);
        }
    }
    internal static bool Release(Cat cat){return cat!=null&&walkers.Remove(cat);}
    internal static void Walk(Graphics g,RectangleF stage,Cat cat,int id,PetLook look,double time,bool still){
        if(stage.Width<=0||stage.Height<=0)return;
        Walker scene=walkers.GetOrCreateValue(cat);
        double t=still?.14:time;
        scene.Advance(id,look,t);
        var saved=g.Save();
        PetLook? preview=cat.Preview;
        string state=cat.CardState;
        double seconds=cat.CardSeconds;
        bool reduce=cat.CardReduced;
        try{
            g.SetClip(stage,CombineMode.Intersect);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.PixelOffsetMode=PixelOffsetMode.HighQuality;
            float zoom=Math.Min(stage.Width/332,stage.Height/277);
            g.TranslateTransform(stage.Left+stage.Width*.5f,stage.Top+stage.Height*.5f);
            g.ScaleTransform(zoom,zoom);g.TranslateTransform(-166,-138.5f);
            using(var basis=g.Transform)
            using(var ink=new CardTrailInk()){
                scene.Run.Render(g,ink,stageArea,t,Point.Empty,1,basis);
                g.Transform=basis;
            }
            cat.Preview=look;cat.CardState=scene.State;cat.CardSeconds=-1;cat.CardReduced=still;
            g.TranslateTransform(scene.X,scene.Y);g.ScaleTransform(scene.Size,scene.Size);
            cat.Draw(g,id,scene.Pose,t);
        }finally{
            cat.Preview=preview;cat.CardReduced=reduce;
            cat.CardState=state;cat.CardSeconds=seconds;
            g.Restore(saved);
        }
    }
}
#endif
