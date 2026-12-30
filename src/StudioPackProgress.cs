#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Windows.Forms;
using Pocket;

// CardRoom and the settings page share the host's schedule. A sleeping
// Studio refreshes just its small countdown once per displayed second.
internal sealed partial class CardRoom
{
    internal bool DailyMode {get{return book.Schedule!=null;}}
    internal bool PackNotices {get{return DailyMode&&book.Schedule.Prompts;}}
    internal bool SwitchPackNotices(){
        return DailyMode&&book.Schedule.SetPrompts(!PackNotices);
    }
    bool ScheduledGift {get{return book.CanContinue&&(InProgress||session.Prefs.Held<0);}}
    int Unopened {get{return book.Banked+(InProgress?1:0);}}
    bool FixedTheme {get{return InProgress||!DailyMode&&session.Prefs.Held>=0;}}
    internal void PackRefresh(bool gift,bool changed=false){
        if(IsDisposed||session==null||!DailyMode)return;
        if(gift){
            hasGift=book.CanContinue;
            if(drawer==StudioIndex.Album&&modal!=2)FillStrip(false);
        }
        if(gift||changed||book.Schedule.UntilSeconds%60==0)shelfEpoch++;
        if(parked||!Visible||!StudioPage)return;
        if(gift||modal==3||changed||drawer==StudioIndex.Album&&book.Schedule.UntilSeconds%60==0){Invalidate();return;}
        if(atlasOpen||modal!=0||popup!="")return;
        float s=ScaleUi;
        Invalidate(Rectangle.Ceiling(R(248*s,32*s,219*s,30*s)));
    }
    internal void ReceiveDesktopPack(){
        if(IsDisposed||session==null||modal!=0||!book.CanContinue)return;
        if(atlasOpen)CloseAtlas();
        if(detailed)return;
        OpenWrapper();
    }
    void OpenSchedule(){
        if(!DailyMode)return;
        if(book.Schedule.Phase==PackPhase.Offline)book.Schedule.RetryClock=true;
        FinishEdit(true);CancelHomeDrag();popup="";modal=3;tabStopKey="";hits.Clear();over="";RedrawHome();
    }
    void DrawWaitClock(Graphics g,float x,float y,bool hot){
        var w=book.Schedule;
        bool full=w.Phase==PackPhase.Full;
        var color=full?C(0x44816b):hot?sienna:C(0xb3693b);
        Oval(g,full?C(0xe7f2e6):C(0xf8e9d7),x,y,37,37);
        using(var pen=new Pen(A(color,74),2.4f))g.DrawEllipse(pen,x-28,y-28,56,56);
        if(full)Glyph(g,"tick",x,y,color);
        else{
            float fraction=IntervalProgress(w);
            using(var pen=new Pen(color,3))if(fraction>0)g.DrawArc(pen,x-28,y-28,56,56,-90,360*fraction);
            Stroke(g,color,2.4f,P(x,y-14),P(x,y+1),P(x+10,y+6));
        }
    }
    // The first reading is always the time to the next pack, followed by
    // today's progress. The whole chip is a single keyboard/mouse target.
    static readonly RectangleF RewardChip=R(238,26,250,42);
    static float IntervalProgress(CompanionPacks w){
        if(!w.HasToday)return 0;
        if(w.Today>=CompanionPacks.DailyLimit)return 1;
        int a=CompanionPacks.Minutes[w.Today-1],b=CompanionPacks.Minutes[w.Today];
        return Sat((w.Elapsed/(float)CompanionPacks.Minute-a)/(b-a));
    }
    void HeaderClock(Graphics g,bool register){
        var w=book.Schedule;
        var state=w.Phase;
        bool hot=over=="pace",full=state==PackPhase.Full,paused=state==PackPhase.Paused;
        var accent=full?C(0x33745b):paused?C(0x776b61):C(0xa94c1a);
        var chip=RewardChip;
        Color paper=full?hot?C(0xe1f1e7):C(0xf2f9f3):hot?C(0xffefd9):C(0xfffbf4);
        Fill(g,chip,paper,21);
        Frame(g,chip,hot?A(accent,110):C(0xeadccc),1,21);
        const float x=262,y=47;
        if(full){
            Oval(g,C(0xd8ecdf),x,y,12,12);Glyph(g,"tick",x,y,accent);
        }else{
            using(var pen=new Pen(A(accent,51),2.1f)){
                g.DrawEllipse(pen,x-10.5f,y-10.5f,21,21);
                pen.Color=accent;
                pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;
                float fraction=IntervalProgress(w);
                if(fraction>.002f)g.DrawArc(pen,x-10.5f,y-10.5f,21,21,-90,360*fraction);
                if(paused){g.DrawLine(pen,x-2,y-3,x-2,y+3);g.DrawLine(pen,x+2,y-3,x+2,y+3);}
                else Stroke(g,accent,1.65f,P(x,y-5),P(x,y),P(x+4,y+2.2f));
            }
        }
        string right;
        if(state==PackPhase.Counting||paused){
            Label(g,paused?"已暂停":"下一包",R(279,30,50,33),14,night,true);
            Label(g,w.Countdown,R(329,30,61,33),18,accent,true);
            right="今日 "+w.Today+"/4";
        }else{
            string title;
            switch(state){
                case PackPhase.Full:title="今日已领满";right=Unopened>0?"待拆 "+Unopened+" 包":"明天见";break;
                case PackPhase.Checking:title="正在校时";right="陪伴卡包";break;
                case PackPhase.Offline:title="等待联网";right="重新校时";break;
                case PackPhase.Error:title="保存中断";right="自动重试";break;
                case PackPhase.Behind:title="日期待确认";right="查看进度";break;
                default:title="等待陪伴";right="见面包";break;
            }
            Label(g,title,R(277,30,113,33),15,accent,true);
        }
        Stroke(g,A(accent,49),1,P(397,39),P(397,55));
        Label(g,right,R(401,30,65,33),13,full?accent:C(0x716153));
        Glyph(g,"next",472,47,hot?accent:C(0x937b68));
        if(register)Zone(chip,"pace");
    }
    bool ClockRepaint(Graphics g,float scale){
        if(!DailyMode||modal!=0||atlasOpen||popup!=""||heldTile!=null||notice!=""||hits.Count==0)return false;
        // Only the clock face and labels change each second. Keep the live
        // scene, tab order, drag zones and cached shelves entirely untouched.
        if(!R(237*scale,25*scale,253*scale,45*scale).Contains(g.VisibleClipBounds))return false;
        var save=g.Save();
        try{PenKit.Quality(g);g.ScaleTransform(scale,scale);HeaderClock(g,false);}
        finally{g.Restore(save);}
        return true;
    }
    void SchedulePanel(Graphics g){
        var w=book.Schedule;
        var paper=R(166,111,748,491);
        Drop(g,paper,30);Fill(g,paper,C(0xfffcf7),30);
        Label(g,"陪伴卡包",R(210,145,240,40),18,sienna,true,-1);
        int today=w.HasToday?w.Today:0;
        Label(g,w.HasToday?"今天已领  "+today+" / 4":"待拆 "+Unopened+" 包",R(611,145,254,40),16,warm,true,1);
        Label(g,w.Status,R(188,192,704,52),w.Status.Length>=16?22:27,night,true);
        float mid=320;
        Fill(g,R(299,mid-2,480,4),C(0xeee3d6),2);
        int stage=Math.Max(0,today-1);
        float ratio=stage;
        if(today>0&&today<4)ratio+=IntervalProgress(w);
        if(ratio>.01f)Fill(g,R(300,mid-2,160*ratio,4),C(0x539076),2);
        for(int i=0;i<4;i++){
            bool earned=i<today;
            float x=300+i*160;
            Color color=earned?C(0x35725a):i==today?sienna:warm;
            Label(g,i==0?"首次见面":CompanionPacks.TimeText(CompanionPacks.Minutes[i]),R(x-70,260,140,35),16,color,true);
            Oval(g,C(0xfffcf7),x,mid,23,23);
            Oval(g,earned?C(0x438167):C(0xf5e9da),x,mid,17,17);
            if(earned)Glyph(g,"tick",x,mid,Color.White);
            else Label(g,(i+1).ToString(),R(x-18,mid-17,36,33),15,color,true);
            Label(g,earned?"已领取":"第 "+(i+1)+" 包",R(x-70,346,140,31),14,color);
        }
        int minutes=w.Elapsed/CompanionPacks.Minute;
        Label(g,w.HasToday?"今天已累计 "+CompanionPacks.TimeText(minutes)+"   ·   待拆 "+Unopened+" 包":
            w.Phase==PackPhase.Offline?"恢复联网后自动重试，已收到的卡包可以照常拆开":"每日首次见面送一包，陪满两小时可领满四包",R(220,389,640,37),16,night,true);
        Label(g,"北京时间零点刷新。锁屏、睡眠、手动暂停或连续 10 分钟未操作时暂停计时。",R(200,435,680,30),14,warm);
        Label(g,"卡包不会过期。每天领满 4 包，60 天拆完 240 包，初册 560 款必齐。",R(200,463,680,30),14,warm);
        bool open=book.CanContinue;
        HomeButton(g,R(448,518,184,46),open?InProgress?"继续上次的卡包":"去拆一包":"知道了",open?"paceOpen":"paceDone",true);
    }
}
#endif
