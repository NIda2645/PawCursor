#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// A classic follower briefly recentres its feet after the pointer has
// stopped. Keep an already visible rest effect through that small correction.
// The timer belongs to one desktop follower, never to a thumbnail renderer.
internal struct CardRestGlow
{
    bool lit,stepping,shortTurn;
    int owner;
    PetLook outfit;
    Point cursor;
    double at,x,y,restYaw;
    float size;

    internal bool Hold(int id,PetLook look,string state,double t,Point point,
        double px,double py,float unit,bool cancel,Pursuit classic=null,Size work=default(Size)){
        // The kappa also uses this flag to stay upright. Free movement
        // must keep its swimming pose whether or not a light is equipped.
        bool kappa=look.Myth==CardMyths.Kappa;
        if(cancel||(kappa?classic==null:look.CardAura==0||CardFlairs.State(look.CardAura)!="sit")){
            lit=false;return false;
        }
        if(state=="idle"||state=="sit"){
            lit=true;stepping=false;owner=id;outfit=look;at=t;cursor=point;x=px;y=py;size=unit;
            restYaw=classic==null?0:classic.yaw;
            return false;
        }
        lit=lit&&state=="walk"&&owner==id&&outfit.Equals(look)&&point==cursor&&
            size==unit&&unit>0&&t>=at;
        if(!lit)return false;
        // Measure once from the last stationary heading. At low frame rates
        // the first step may have already covered several degrees.
        if(!stepping){
            stepping=true;
            shortTurn=classic!=null&&classic.pivoting;
            if(shortTurn){
                double goal=classic.FacingAtRest(work.Width/unit,work.Height/unit);
                if(Math.Abs(Ease.Delta(goal-restYaw))>.80)lit=false;
            }else if(kappa)lit=false;
        }
        // A long reach draws a wider arc, including the pointer clearance.
        // Ordinary shuffles still have the tighter distance and time limit.
        double dx=px-x,dy=py-y;
        double range=shortTurn&&classic!=null?Math.Max(39,classic.RestRadius+3):15;
        lit=lit&&t-at<=(shortTurn?.46:.38)&&dx*dx+dy*dy<=range*range*unit*unit;
        return lit;
    }
}

#if !PAW_PORTABLE
partial class DesktopCat
{
    CardRestGlow restGlow;
    bool carryRestGlow;
    void StepRestGlow(PetLook look,Input input,float unit){
        bool cancel=test||input.reset||reducedMotion||guide.Alpha!=255||input.menu||
            input.obscured||input.textPointer||input.noPointer||input.dragging||input.precision||
            input.raw!=0||input.leftHeld||input.scroll!=0||input.volume!=0||input.grab||
            !String.IsNullOrEmpty(input.demo)||kitten.pose.shoreSwim>.12;
        carryRestGlow=restGlow.Hold(DesktopRole.Id,look,kitten.state,input.time,input.pointer,
            kitten.x,kitten.y,unit,cancel,DesktopRole.Spot==Partner.Classic?kitten.path:null,area.Size);
    }
}

#endif
internal static class CardFlairs
{
    internal const int Count=24;
    static readonly string[] names={
        "无特效","拍爪星芒","薄荷萤火","泡泡酣眠","疾风飞扑","晕头小鸟","风铃和声",
        "云上小憩","流焰疾行","蝶影花园","银河摇篮","极光垂幕","星座巡游",
        "雨后新芽","追风纸鸢","梦里行舟","彩虹回声","跃过星门","浮游夜灯",
        "贝壳藏珠","水纹回声","海萤晚安","飞鱼伴航","旋转泡圈","深海天窗"
    };
    static readonly string[] notes={
        "保留伙伴原本的动作","拍爪时，金星沿着爪尖跳开","休息时，青绿色萤火在身旁闪烁",
        "睡着后，呼吸吹出一串小泡泡","飞扑时，身后掠过几缕青风","转晕时，小黄鸟绕着脑袋飞",
        "按下音量键，彩色音符向上飘","休息时，两朵小云在脚边盘旋","疾行时，身后拖着琥珀色火花",
        "休息时，彩蝶在花朵间穿梭","睡熟后，弯月和小星球缓缓摇摆","休息时，极光在身旁流动",
        "休息时，群星连成星座，流星划过",
        "休息时，云朵飘来细雨，脚边长出新芽","疾行时，身后的纸鸢迎风扬起","熟睡时，纸船在微光里摇曳",
        "按下音量键，彩色声波一圈圈传开","飞扑时，脚下星环转动，碎光跃起","休息时，两只发光水母在身旁浮游",
        "休息时，贝壳打开，悄悄托起一颗珍珠","按下音量键，清亮水波一圈圈传开","睡着后，小小的海萤在身边忽明忽暗",
        "疾行时，小飞鱼跃起展鳍，滑翔一小段","转晕时，头顶绕起一圈透明的泡泡","休息时，光从水面洒下，照亮浮游的微尘"
    };
    static readonly string[] states={
        "idle","pawLeft","sit","sleep","pounce","spinFall","meow","sit","run","sit","sleep","sit","sit",
        "sit","run","sleep","meow","pounce","sit",
        "sit","meow","sleep","run","spinFall","sit"
    };
    static int Index(int value){return value>=1&&value<=Count?value:0;}
    internal static string Name(int value){return names[Index(value)];}
    internal static string Description(int value){return notes[Index(value)];}
    internal static string State(int value){return states[Index(value)];}
    internal static int Tier(int value){
        if(value>=19&&value<=Count)return value==19?1:value==20?2:value==21?3:value<=23?4:5;
        if(value>=13&&value<=Count)return value==13?1:value<=15?2:value==16?3:value==17?4:5;
        return value<1||value>Count?0:value<=3?1:value<=6?2:value<=9?3:value<=11?4:5;
    }
    internal static bool Supports(int value,int id){
        if(value<1||value>Count||id<0||id>=Cat.CoatCount)return false;
        var a=AnimalBook.Get(id);
        if(a==null)return id<AnimalBook.First;
        // The shared state name describes input timing. Some rigs tap with
        // their nose, wings or fins, or keep all four feet down during a dash.
        if(value==1)return a.Gait!=GaitType.Slither && a.Gait!=GaitType.Waddle &&
            a.Group!="insects" && a.Guest!=GroveKind.Mantis && a.Guest!=GroveKind.Hermit &&
            !Grove.Swimmer(a.Guest) && !AnimalMotion.GroundedGuest(a.Guest);
        if(value==4||value==17)return a.Gait!=GaitType.Slither && a.Gait!=GaitType.Creep &&
            !AnimalMotion.GroundedGuest(a.Guest);
        return true;
    }

    // Generate the species' own resting or travelling pose first. Gestures
    // are overlays on that pose, in the same order used in Kitten.Step.
    internal static Posture PreviewPose(int value,int id,double time,bool still,bool native=true){
        if(id<0||id>=Cat.CoatCount)return Moves.Sit(.73,false);
        string state=Supports(value,id)?State(value):"sit";
        var a=AnimalBook.Get(id);
        bool panda=AnimalBook.Rig(id)==Cat.RedPanda;
        double t=still?.73:time;
        double phase=still?.48:Ease.Fraction(t*.55);
        double clock=t;
        string action=state;
        Posture p;
        switch(state){
            case "sleep":p=Moves.Sleep(t);break;
            case "pounce":p=Moves.Pounce(phase,30);clock=phase*.64;break;
            case "spinFall":
                clock=still?.67*3.6:Ease.Fraction(t/3.6)*3.6;
                p=Moves.Stumble(clock/3.6);break;
            case "pawLeft":action="idle";p=Moves.Idle(t);break;
            case "run":
                double rate=a!=null&&Grove.Swimmer(a.Guest)?AnimalMotion.SwimRate(a.Guest,1):2.7;
                double stride=Ease.Fraction(t*rate);
                double length=a==null?(panda?96:100):a.Dash;
                p=Moves.Locomotion(1,stride,length);
                if(panda)PandaMotion.Travel(ref p,stride,1);
                if(a!=null)AnimalMotion.Travel(a,ref p,stride,1,length);
                break;
            default:action="sit";p=Moves.Sit(t+.38,false);break;
        }
        if(a!=null)AnimalMotion.Expression(a,ref p,action,clock,action=="pounce"?phase:0);
        if(panda)PandaMotion.AtRest(ref p,action,clock,false);
        if(state=="pawLeft"){
            double at=still?.43:phase;
            Posture prior=p;
            Moves.Swat(ref p,1,at,0,0);
            if(a!=null&&AnimalMotion.UsesOwnStrike(a))AnimalMotion.Swipe(a,ref p,prior,1,at);
            if(panda)PandaMotion.ClearCheeks(ref p,1,at);
        }
        if(state=="meow")AnimalMotion.Reply(a,ref p,still?.39:phase,1);
        if(a!=null)AnimalMotion.ProtectContacts(a,ref p,action);
        if(native&&state=="run")ShoreMotion.Preview(a,ref p,t);
        return p;
    }
    internal static void Paint(Graphics g,int value,int id,Posture pose,double time,string state,bool reduce){
        if(!Supports(value,id))return;
        if(states[value]=="sit"&&pose.shoreSwim>.12)return;
        if(state!=states[value] && !(states[value]=="sit"&&state=="idle")
            && !(value==1&&(state=="pawRight"||state=="pawBoth")))return;
        var save=g.Save();
        try{
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.PixelOffsetMode=PixelOffsetMode.HighQuality;
            using(var ink=new CardTrailInk())ink.Flair(g,value,id,pose,reduce?.67:time,state,reduce);
        }finally{g.Restore(save);}
    }
}
#endif
