#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Stable numbers are worn in PetLook and stored in the collection.
internal enum CardWake { Ground, Water, Air, Glide }
internal static class CardTracks
{
    internal const int Count=32;
    static readonly string[] names={
        "无足迹","墨点爪","灰绒爪","鸭蹼印","小芽步","樱吹雪","初雪印","水花步",
        "踏火","冰晶簇","雷光步","步步生莲","卷祥云","月兔跃","星河轨迹","彩虹泡泡","极光星尘",
        "潮汐拾贝","墨竹听风","夜光蘑菇","蒲公英信","破茧成蝶","金焰礼花","锦鲤跃水","浪花卷卷","时空漩涡","碧水游龙",
        "鲸息泡环","双弦尾流","蓝眼泪","珊瑚花园","银鱼列队","珠光水幕"
    };
    static readonly string[] notes={
        "不留下足迹","黑爪落地，溅起两滴墨","软软的小灰爪，一左一右","三趾小鸭蹼，甩掉小水珠",
        "一脚一棵嫩芽，慢慢舒展","落地扬起樱花，花瓣随风打转","踩开雪粉，雪花缓缓旋落","小水珠跳出一圈涟漪",
        "橘红火苗带起点点金星","冰晶从爪下长出，折出蓝光","爪尖落下时溅出蓝紫色电弧","一步一朵莲，水面漾开金波",
        "青云卷起，拖出一缕金风","兔爪轻点，月光绕成一道金弧","流星牵起银河，星光在脚下散开","彩色泡泡轻轻升起",
        "极光沿着脚步流动，星尘缓缓升起",
        "踩开细沙，潮水漫过小贝壳","墨色细竹抽芽，一片竹叶随风飘走","小伞一朵朵撑开，抖落发亮的孢子",
        "一阵风吹散蒲公英的绒毛","一只金斑蝶从足下振翅飞出","火星跃起，绽成一簇金色烟花",
        "小锦鲤跃出水面，摆尾溅起水花","浪峰一路向前，白沫在身后散开","荧光旋涡向内收拢，留下一颗星",
        "金角小龙沿足迹游动，追着一点星光",
        "透明泡环轻轻上浮，散成细碎的小气泡","两道细浪向外展开，白沫渐渐平息","每一次掠过都唤醒一片发光的浮游生物",
        "珊瑚枝从水流里舒展，顶端开出小花","几尾银鱼摆尾结队，沿来时的路跟上","一排水珠串起流动的珍珠光泽"
    };
    internal static string Name(int value){return names[value>=1&&value<=Count?value:0];}
    internal static string Description(int value){return notes[value>=1&&value<=Count?value:0];}
    internal static int Tier(int value){
        if(value>=27&&value<=Count)return value==27?1:value==28?2:value<=30?3:value==31?4:5;
        if(value>16&&value<=Count)return value<19?1:value<22?2:value<24?3:value<26?4:5;
        return value<1||value>Count?0:value<=4?0:value<=7?1:value<=10?2:value<=13?3:value<=15?4:5;
    }
    internal static bool Linked(int value){return value==14||value==16||value==24||value==26||value==28||value==32;}
    internal static CardWake Wake(int id,int buddy,int myth,Posture? posture){
        if(myth>0){
            if(CardMyths.Aquatic(myth))return CardWake.Water;
            return CardMyths.Floats(myth)?CardWake.Air:CardWake.Ground;
        }
        int v=buddy-100;
        if(CardTide.Swims(v))return CardWake.Water;
        if(FlightMotion.Hovers(v))return CardWake.Air;
        var animal=AnimalBook.Get(id);
        if(animal==null)return CardWake.Ground;
        if(Grove.Swimmer(animal.Guest))return CardWake.Water;
        if(buddy==0){
            if(posture.HasValue&&posture.Value.shoreSwim>.12)return CardWake.Water;
            if(animal.Guest==GroveKind.Hermit)return CardWake.Glide;
        }
        // A sparrow's paired hop has no ground contact for part of every
        // stride. Only the actual wing extension changes the trail medium.
        if(FlightMotion.Winged(animal)&&(!posture.HasValue||posture.Value.cradle.z>.12))return CardWake.Air;
        return animal.Gait==GaitType.Slither?CardWake.Glide:CardWake.Ground;
    }
    internal static void Preview(Graphics g,RectangleF box,int value,double time,bool still){
        Preview(g,box,value,time,still,CardWake.Ground);
    }
    internal static void Preview(Graphics g,RectangleF box,int value,double time,bool still,int id,PetLook look){
        Preview(g,box,value,time,still,Wake(id,look.Buddy,look.Myth,null));
    }
    static void Preview(Graphics g,RectangleF box,int value,double time,bool still,CardWake wake)
    {
        if(value<1 || value>Count || box.Width<1 || box.Height<1)return;
        var state=g.Save();
        try{
            g.SetClip(box,CombineMode.Intersect);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.PixelOffsetMode=PixelOffsetMode.HighQuality;
            using(var ink=new CardTrailInk())
            using(var matrix=g.Transform){
                var trail=new CardTrailRun();
                trail.Sample(g,ink,matrix,value,box,still?.43:time,still,wake);
            }
        }finally{g.Restore(state);}
    }
}

// Keep a short sequence of world positions. Travel and elapsed time govern
// the footprint density and fade across different desktop refresh rates.
internal sealed class CardTrailRun
{
    internal const int Limit=8;
    internal const double Life=1.02;
    internal struct Contact
    {
        internal float X,Y,Angle,Speed,MidX,MidY;
        internal int Number;
        internal int Hand;
        internal bool BreakBefore;
        internal double Time;
    }
    readonly Contact[] marks=new Contact[Limit];
    int first,hand=1,serial;
    CardWake wake;
    float x,y,remaining;
    double last;
    bool started,walking,interrupted;
    internal int Value {get;private set;}
    internal float Scale {get;private set;}
    internal int Count {get;private set;}
    internal Contact At(int i){return marks[(first+i)%Limit];}
    internal void Clear(){
        first=Count=Value=serial=0;hand=1;started=walking=interrupted=false;
    }
    internal void Advance(int value,double time,float px,float py,float unit,float dpi,string state,bool reset,CardWake motion=CardWake.Ground){
        if(value<1||value>CardTracks.Count){Clear();return;}
        float size=Math.Min(2.35f,Math.Max(.62f,.62f*dpi+.5f*unit));
        float dx=px-x,dy=py-y;
        double dt=time-last;
        float length=(float)Math.Sqrt(dx*dx+dy*dy);
        bool gait=state=="walk"||state=="run";
        if(!started||reset||motion!=wake||Value!=value||size!=Scale||dt<0||dt>.2||
            length>Math.Min(115*dpi,16*dpi+2000*dpi*dt)){
            Clear();
            wake=motion;started=true;Value=value;Scale=size;remaining=15*size;
        }else{
            while(Count>0 && time-At(0).Time>=Life){first=(first+1)%Limit;Count--;}
            if(!walking||!gait){
                remaining=15*size;
                // Keep a fading trail on the old side of a tap, leap or pause.
                // No connecting stroke should span the gap on resuming a walk.
                interrupted=Count>0;
            }
            else if(length>.12f*size){
                remaining-=length;
                if(remaining<=0 && (Count==0||time-At(Count-1).Time>=.060)){
                    // One impression at most per frame, even during catch-up.
                    // Offset the hind pair on opposite sides of the walking axis.
                    float ux=dx/length,uy=dy/length;
                    float back=13*unit+Math.Min(-remaining,length);
                    if(value==26)back+=26*size; // Clear the hind feet before the dragon's whiskers unfold.
                    // A swimmer leaves a single central wake, a flying pet
                    // sheds particles from its slipstream, not from its feet.
                    bool raised=wake==CardWake.Water||wake==CardWake.Air;
                    bool joined=wake!=CardWake.Ground||value>=27;
                    if(raised)back+=18*unit;
                    float center=py-(raised?(wake==CardWake.Water?22:26)*unit:0);
                    float side=joined?0:hand*(3.48f+2.64f*Math.Abs(uy))*size;
                    if(Count==Limit){first=(first+1)%Limit;Count--;}
                    marks[(first+Count++)%Limit]=new Contact{
                        X=px-ux*back-uy*side,Y=center-uy*back+ux*side,Hand=hand,Time=time,BreakBefore=interrupted,
                        MidX=px-ux*back,MidY=center-uy*back,Speed=(float)Math.Min(1,length/(Math.Max(.001,dt)*320*dpi)),Number=serial++,
                        Angle=90+hand*9+(float)(Math.Atan2(dy,dx)*180/Math.PI)
                    };
                    interrupted=false;hand=-hand;remaining=27*size-Math.Min(-remaining,length);
                }
            }
        }
        x=px;y=py;last=time;walking=gait;
    }
    // Keep the newest marks when a very fast run spans the buffer.
    internal Rectangle Bounds(int maximum,Rectangle screen){
        int pad=(int)Math.Ceiling(40*Scale)+2;
        Rectangle box=Rectangle.Empty;
        for(int i=Count-1;i>=0;i--){
            Contact m=At(i);
            var r=new Rectangle((int)Math.Floor(m.X)-pad,(int)Math.Floor(m.Y)-pad,2*pad+1,2*pad+1);
            Rectangle union=i==Count-1?r:Rectangle.Union(box,r);
            if(union.Width>maximum || union.Height>maximum)break;
            box=union;
        }
        return Rectangle.Intersect(box,screen);
    }
    internal void Sample(Graphics g,CardTrailInk ink,Matrix basis,int value,RectangleF box,double time,bool still,CardWake motion=CardWake.Ground){
        wake=motion;
        bool compact=box.Width/box.Height<1.65f;
        int n=compact?(box.Width<100?2:3):Math.Max(4,Math.Min(7,(int)Math.Round(box.Width/box.Height*1.75)));
        bool ribbon=CardTracks.Linked(value);
        if(ribbon&&compact)n=box.Width<100?3:5;
        float gap=ribbon&&compact?19:compact?27:26;
        bool joined=wake!=CardWake.Ground||value>=27;
        float margin=value<3&&!joined?13:value==20?26:value==26?23:ribbon?17:23;
        Scale=Math.Min(box.Width/((n-1)*gap+margin*2),box.Height/(value<4&&!joined?35:value==20?71:value==15||value>=17?60:54));
        float step=(box.Width-2*margin*Scale)/(n-.28f);
        Count=n;Value=value;
        double cycle=time*(compact?2.31:4.15);
        float shift=still?.48f:(float)(cycle-Math.Floor(cycle));
        for(int i=0;i<n;i++){
            int number=(int)Math.Floor(cycle)+i;
            int side=(number&1)==0?1:-1;
            float age=(n-1-i+shift)/(n+.1f);
            float midX=box.Width-margin*Scale-(n-1-i+shift)*step;
            float yOffset=compact?(age-.5f)*box.Height*.21f:Scale*2.75f*SinStep(age*6);
            float midY=box.Height*.5f+Scale*(value<4&&!joined?0:8)+yOffset;
            marks[i]=new Contact{X=midX,Y=midY+(joined?0:Scale*side*(value<4?3.6f:2.3f)),MidX=midX,MidY=midY,
                Angle=(compact?56:80)+side*9,Speed=.73f,Number=number,Hand=side,Time=time-age*Life};
        }
        if(value==28||value==31){
            for(int j=0;j<n;j++){
                var left=marks[Math.Max(0,j-1)];
                var right=marks[Math.Min(n-1,j+1)];
                double tangent=Math.Atan2(right.MidY-left.MidY,right.MidX-left.MidX);
                marks[j].Angle=90+marks[j].Hand*9+(float)(180*tangent/Math.PI);
            }
        }
        g.TranslateTransform(box.X,box.Y);
        using(var transform=g.Transform){
            Render(g,ink,new Rectangle(0,0,(int)Math.Ceiling(box.Width),(int)Math.Ceiling(box.Height)),
                time,Point.Empty,1,transform);
        }
        g.Transform=basis;
    }
    static float SinStep(float f){return (float)Math.Cos(.84*f);}
    internal void Paint(Graphics g,CardTrailInk ink,Rectangle box,double time,Point cursor,float dpi){
        Render(g,ink,box,time,cursor,dpi,null);
        g.ResetTransform();
    }
    internal void Render(Graphics g,CardTrailInk ink,Rectangle box,double time,Point cursor,float dpi,Matrix basis,bool desktop=false){
        bool preview=basis!=null&&!desktop;
        bool ribbon=CardTracks.Linked(Value);
        float prior=0;
        for(int i=0;i<Count;i++){
            Contact m=At(i);
            float age=(float)((time-m.Time)/Life);
            float dx=m.X-cursor.X,dy=m.Y-cursor.Y;
            float clear=preview?1:Math.Min(1,((float)Math.Sqrt(dx*dx+dy*dy)-19*Scale-7*dpi)/(12*dpi));
            // Speed up the tail fade before the fixed ring wraps on a dash.
            float progress=walking?Math.Min(1,Math.Max(0,1-remaining/(27*Scale))):0;
            float room=(Limit-Count+i+1-progress)/2.65f;
            float fade=Math.Min(Math.Min(1,room),(1-age)*1.64f);
            fade*=fade*(3-2*fade)*clear;
            if(preview)fade*=Math.Min(1,age*20);
            if(fade<.02f||age>=1||age<0||!box.Contains((int)m.X,(int)m.Y)){prior=0;continue;}
            if(ribbon&&prior>0&&!m.BreakBefore){
                Contact prev=At(i-1);
                float vx=m.MidX-prev.MidX,vy=m.MidY-prev.MidY;
                float distance=vx*vx+vy*vy;
                float t=Math.Max(0,Math.Min(1,((cursor.X-prev.MidX)*vx+(cursor.Y-prev.MidY)*vy)/Math.Max(1,distance)));
                float rx=prev.MidX+t*vx-cursor.X,ry=prev.MidY+t*vy-cursor.Y;
                if(distance<140*140*Scale*Scale && (preview||rx*rx+ry*ry>800*dpi*dpi)){
                    if(basis!=null)g.Transform=basis;else g.ResetTransform();
                    float progressToStep=(float)((time-m.Time)/Math.Max(.04,m.Time-prev.Time));
                    ink.Link(g,Value,prev.MidX-box.X,prev.MidY-box.Y,m.MidX-box.X,m.MidY-box.Y,Scale,
                        m.Number,Math.Max(prior,fade),time,prior,fade,i==1||prev.BreakBefore,
                        i==Count-1||At(i+1).BreakBefore,progressToStep,
                        (float)((time-prev.Time)/Life),age,
                        prev.Angle-9*prev.Hand-90,m.Angle-9*m.Hand-90);
                }
            }
            if(basis!=null)g.Transform=basis;else g.ResetTransform();
            ink.Stamp(g,Value,m.X-box.Left,m.Y-box.Top,Scale,m.Angle,m.Hand,age,fade,m.Speed,m.Number,wake);
            prior=fade;
        }
    }
}
#endif
