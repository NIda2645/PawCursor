#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal sealed partial class CardRoom
{
    void PopupCard(Graphics g,RectangleF box){
        Drop(g,box,22,2);Fill(g,box,C(0xfffdf9),22);
        Frame(g,box,Color.White,1.2f,22);Zone(box,"blank");
    }
    void MenuHome(Graphics g){
        hits.Clear();Zone(R(0,0,W,H),"dismiss");
        if(popup=="filter"){
            var options=StudioIndex.Filters[drawer];
            float h=options.Length*31+20,y=412-h;
            PopupCard(g,R(48,y,178,h));
            for(int n=0;n<options.Length;n++){
                var row=R(57,y+10+n*31,160,31);
                string op="kind"+n;
                if(category==n||over==op)Fill(g,row,category==n?C(0xf7e8d3):C(0xfcf3e7),10);
                Label(g,options[n],R(71,row.Top,110,31),14,category==n?sienna:night,category==n,-1);
                if(category==n)Glyph(g,"tick",194,row.Top+16,sienna);
                Zone(row,op);
            }
            return;
        }
        var updater=parentStudio==null?null:parentStudio.UpdateOptions;
        if(popup=="updates"&&updater!=null){
            UpdatePanel(g,updater);return;
        }
        if(popup=="rotation"&&DailyMode){RotationPanel(g,book.Schedule.Rotation);return;}
        if(popup=="settings"){
            PopupCard(g,R(770,77,277,(updater==null?302:348)+(DailyMode?44:0)));
            HomeIcon(g,"settings","gear",1005,47,"",true);
            Label(g,"预览大小",R(797,94,127,30),15,night,true,-1);
            Label(g,Zoom+"%",R(930,94,88,30),14,warm,false,1);
            float f=(Zoom-78)/32f;
            Fill(g,R(805,143,181,5),C(0xeee7dd),3);
            if(f>0)Fill(g,R(805,143,181*f,5),C(0xe99d55),3);
            var knob=R(796+181*f,136.5f,18,18);
            Drop(g,knob,9);Fill(g,knob,Color.White,9);Frame(g,knob,C(0xe8a76b),1.5f,9);
            Zone(R(793,127,205,34),"zoom");
            OptionHome(g,186,"身体描边","outline",Cat.BodyOutline);
            OptionHome(g,231,"减弱动态","motion",reduce);
            OptionHome(g,276,HostSilent?"卡包音效 · 已静音":"卡包音效","quiet",Audible);
            Fill(g,R(796,303,220,1),line);
            var more=R(785,315,246,49);
            if(over=="moreSettings")Fill(g,more,C(0xf8efe3),14);
            Label(g,"更多设置",R(798,313,83,49),15,night,true,-1);
            Label(g,"指针、跟随、自启",R(875,313,115,49),12,warm,false,1);
            Glyph(g,"next",1008,338,warm);Zone(more,"moreSettings");
            if(updater!=null)CheckRow(g,385,"软件更新","主程序、小伙伴","updates");
            if(DailyMode)CheckRow(g,updater==null?385:429,"随机换伙伴",book.Schedule.Rotation.Label,"rotation");
            return;
        }
        if(ResolvingOptions){
            bool commit=popup=="commitOptions";
            PopupCard(g,R(308,445,464,155));
            string title=commit?"应用这次修改并结束首页试搭？":"要放弃尚未应用的修改吗？";
            string detail=commit?"首页的试穿和改名还没应用，拆到的卡片会保留":"首页试搭和已生效的设置都会保留";
            Label(g,title,R(325,461,430,32),18,night,true);
            Label(g,detail,R(319,497,442,23),14,warm);
            HomeButton(g,R(408,541,126,40),"继续编辑","dismiss",false);
            HomeButton(g,R(546,541,126,40),commit?"替换并应用":"放弃并返回","acceptOptions",true);
            return;
        }
        bool switchPet=popup=="offer"&&offer!=null&&alternative!=null;
        var area=R(312,446,456,155);PopupCard(g,area);
        string question=switchPet?"用「"+alternative.Title+"」试试这张卡？":"要放弃这次预览吗？";
        string hint=switchPet?"「"+offer.Title+"」不适合当前伙伴，桌面暂时不会变":"桌面保持原样，拆到的卡片会保留";
        Label(g,question,R(332,461,416,32),18,night,true);
        Label(g,hint,R(329,496,422,23),14,warm);
        HomeButton(g,R(417,541,114,40),switchPet?"先不用":"继续预览","dismiss",false);
        HomeButton(g,R(546,541,114,40),switchPet?"换一位试试":"放弃预览",switchPet?"confirm":"abandon",true);
    }
    void CheckRow(Graphics g,float y,string title,string subtitle,string op){
        var r=R(785,y-21,246,42);
        if(over==op)Fill(g,r,C(0xf8efe3),12);
        Label(g,title,R(798,y-21,131,42),15,night,true,-1);
        Label(g,subtitle,R(871,y-21,119,42),12,warm,false,1);
        Glyph(g,"next",1008,y,warm);Zone(r,op);
    }
    int rotationChoices;
    void RotationPanel(Graphics g,CompanionRotation policy){
        PopupCard(g,R(770,77,277,390));
        HomeIcon(g,"settings","gear",1005,47,"",true);
        var back=R(784,92,66,35);
        if(over=="rotationBack")Fill(g,back,C(0xf8efe3),11);
        Label(g,"‹  设置",back,14,sienna,true);Zone(back,"rotationBack");
        Label(g,"随机换伙伴",R(855,92,159,35),17,night,true,-1);
        if(policy.Unread){
            Label(g,"偏好暂时无法读取，已保留原设置",R(790,150,236,35),13,warm);
            return;
        }
        int i=0;
        foreach(int m in CompanionRotation.Options){
            int y=152+42*i++;
            var row=R(785,y-19,246,38);
            string op="rotate"+m;
            bool on=policy.Mode==m;
            if(on||over==op)Fill(g,row,on?C(0xfae7d2):C(0xf8efe3),11);
            Label(g,CompanionRotation.Caption(m),R(798,y-19,178,38),15,on?sienna:night,on,-1);
            if(on)Glyph(g,"tick",1006,y,sienna);
            Zone(row,op);
        }
        Fill(g,R(796,306,220,1),line);
        OptionHome(g,334,"只选星标伙伴","rotateStars",policy.Stars);
        if(rotationChoices>0){
            Label(g,"另有 "+rotationChoices+" 款可选",R(798,354,124,30),13,warm,false,-1);
            var tryOne=R(930,353,92,32);
            Fill(g,tryOne,over=="rotateTry"?C(0xf9dbb8):C(0xfaeade),12);
            Label(g,"随机预览",tryOne,13,sienna,true);Zone(tryOne,"rotateTry");
        }else{
            string why=session.Pair?"双伙伴模式下暂停更换":
                policy.Stars?"请先在「换伙伴」里星标其他伙伴":"拆包获得其他伙伴后就能轮换了";
            Label(g,why,R(798,355,232,26),13,sienna,true,-1);
        }
        string timing=policy.Mode==CompanionRotation.Daily?"次日首次陪伴时换，需联网确认日期":
            policy.Mode==0?"只从已获得的伙伴中选择":"按陪伴时长累计，手动换后重新计时";
        Label(g,timing,R(798,390,237,23),12,warm,false,-1);
        Label(g,"全屏或打开 Studio 时会等一等",R(798,414,229,23),12,warm,false,-1);
    }
    void UpdatePanel(Graphics g,UpdatePreferences prefs){
        PopupCard(g,R(770,77,277,372));
        HomeIcon(g,"settings","gear",1005,47,"",true);
        var back=R(784,92,66,35);
        if(over=="updateBack")Fill(g,back,C(0xf8efe3),11);
        Label(g,"‹  设置",back,14,sienna,true);Zone(back,"updateBack");
        Label(g,"软件更新",R(855,92,148,35),17,night,true,-1);
        CheckRow(g,153,"检查主程序更新","正式版","updateApp");
        CheckRow(g,197,"检查小伙伴更新","独立更新","updatePets");
        Fill(g,R(796,223,220,1),line);
        OptionHome(g,252,"每天自动检查一次","updateDaily",prefs.Automatic);
        Label(g,"发现新版会先提示，确认后才下载",R(798,272,232,23),12,warm,false,-1);
        Label(g,"优先来源",R(798,305,109,29),14,night,true,-1);
        Label(g,prefs.Saved?(prefs.Preferred==UpdateFeed.Gitee?"Gitee":"GitHub"):"保存失败",R(913,305,103,29),13,sienna,false,1);
        var names=new[]{"自动","Gitee","GitHub"};
        for(int i=0;i<3;i++){
            string op="updateSource"+i;
            var chip=R(795+i*76,342,71,34);
            bool on=prefs.Source==i;
            Fill(g,chip,on?C(0xfae3ca):over==op?C(0xf8efe3):C(0xf5f2ed),12);
            Label(g,names[i],chip,13,on?sienna:night,on);Zone(chip,op);
        }
        Label(g,"自动按系统地区选择，失败时换源",R(798,384,231,22),12,warm,false,-1);
        Label(g,"本机  "+System.Windows.Forms.Application.ProductVersion,R(798,410,220,23),12,warm,false,-1);
    }
    void OptionHome(Graphics g,float y,string text,string op,bool on){
        var r=R(785,y-20,246,40);Zone(r,op);
        if(over==op)Fill(g,r,C(0xf8efe3),12);
        Label(g,text,R(798,y-20,160,40),15,night,false,-1);
        Fill(g,R(980,y-11,38,22),on?C(0xe18143):C(0xd8cfc6),11);
        Oval(g,Color.White,on?1007:991,y,8,8);
    }
    // These elements do not move relative to the card. Share the backing
    // among cards of the same rarity and rotate the finished paper as a unit.
    void PlatePaper(Graphics g,RectangleF box,int grade,float r,bool big){
        string key=(big?"paper-large-":"paper-mini-")+grade;
        var b=CachedArt(key);
        int pad=big?16:4;
        if(b==null){
            int w=(int)box.Width+2*pad,h=(int)box.Height+2*pad;
            b=new Bitmap(w*3/2,h*3/2,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using(var ctx=Graphics.FromImage(b)){
                Pocket.PenKit.Quality(ctx);ctx.ScaleTransform(1.5f,1.5f);
                PaintPaper(ctx,R(pad,pad,box.Width,box.Height),grade,r,big);
            }
            RememberArt(key,b);
        }
        box.Inflate(pad,pad);
        var sample=g.InterpolationMode;
        g.InterpolationMode=InterpolationMode.Bilinear;
        g.DrawImage(b,box);g.InterpolationMode=sample;
    }
    static void PaintPaper(Graphics g,RectangleF box,int grade,float r,bool big){
        int k=Math.Max(0,Math.Min(cardPaper.Length-1,grade));
        if(big)Drop(g,box,r,2);
        Shade(g,box,C(cardPaper[k]),C(cardEdge[k]),55,r);
        var save=g.Save();
        using(var cut=Round(box,r))g.SetClip(cut,CombineMode.Intersect);
        float x=box.Left+box.Width/2,y=box.Top+box.Height*.528f,radius=box.Width*.60f;
        if(k>=4){
            Shade(g,box,A(C(0xffed86),12),A(C(0xfff7b4),169),128,0);
            Shade(g,box,A(C(0xbebeff),93),A(C(0xffc3df),58),27,0);
        }
        using(var ball=new GraphicsPath()){
            ball.AddEllipse(x-radius,y-radius,radius*2,radius*2);
            using(var shine=new PathGradientBrush(ball)){
                shine.CenterColor=A(Color.White,big?154:128);
                shine.SurroundColors=new[]{A(Color.White,4)};
                g.FillPath(shine,ball);
            }
        }
        for(int i=0;i<2;i++){
            float w=box.Width*(.42f+.083f*i);
            using(var pen=new Pen(A(Color.White,125-i*52),big?1.7f:.85f))g.DrawEllipse(pen,x-w,y-w,w*2,w*2);
        }
        Shade(g,R(box.X,box.Bottom-box.Height*.25f,box.Width,box.Height*.25f),A(Color.White,0),A(Color.White,100),90,0);
        g.Restore(save);
        Frame(g,box,k>=4?C(0xfff8c9):Color.White,big?3.5f:2,r);
    }
    void PaintUnwrap(Graphics g){
        Zone(R(0,0,W,87),"drag");
        HomeIcon(g,"escape","x",1030,47,modal==1?"返回":"收起",true);
        if(modal==3){SchedulePanel(g);return;}
        if(modal==1){
            var guide=R(34,27,144,42);
            Fill(g,guide,over=="atlas"?C(0xfde6ca):A(Color.White,201),20);
            Label(g,"卡包图鉴  ›",guide,15,sienna,true);Zone(guide,"atlas");
            bool change=!FixedTheme&&book.Pace.Cycle(ChosenPack,1)!=ChosenPack;
            int dry=book.DrySharedPacks;
            if(!InProgress&&remainingGeneral>0&&(dry>0||book.FreshSlot)){
                bool due=book.FreshSlot;
                string tip=due?"本包至少有 "+book.Pace.GeneralSlots+" 款通用新卡":"最多再拆 "+(CardBook.FreshInterval-dry)+" 包，就有通用新卡";
                var status=R(375,34,330,36);
                if(due)Fill(g,status,C(0xfde6ca),18);
                Label(g,tip,status,15,due?sienna:warm,due);
            }
            if(book.Pace.ThemeDue&&!InProgress&&!book.FreshSlot&&dry==0)
                Label(g,"初册补齐中，优先拆还有缺卡的主题",R(301,34,478,36),15,sienna,true);
            float lift=reduce?0:3*(float)Math.Sin(now*2.4);
            float tilt=(1-tear)*-4;
            int set=ChosenPack;
            Packet(g,set,540,311+lift,.962f,tilt,true,tear);
            Zone(R(374,107,328,410),"tear");
            if(change){
                HomeIcon(g,"packPrev","prev",311,310,"上一个主题",true,23);
                HomeIcon(g,"packNext","next",769,310,"下一个主题",true,23);
            }
            Label(g,InProgress?"继续打开上次的卡包":"向右撕开，或轻点卡包",R(320,525,440,38),17,night,true);
            Zone(R(372,524,336,42),"reveal");
            var later=R(468,571,144,40);
            Label(g,session.Prefs.Held>=0?"放回卡册":"稍后再拆",later,15,over=="later"?sienna:warm);
            Zone(later,"later");
            if(!book.WelcomeDone||book.Wish!=null){
                string hint=!book.WelcomeDone?"见面礼 · 五张固定新手卡":book.Wish.Global?"心愿「"+book.Wish.Title+"」可在对应等级遇见":
                    "心愿「"+book.Wish.Title+"」在「"+book.Sets[book.Wish.Series].Name+"」";
                Label(g,hint,R(250,632,580,25),13,warm);
            }
            return;
        }
        double time=now-revealedAt;
        float spread=reduce?1:EaseOut((time-.09)/.59);
        for(int j=0;j<13;j++){
            int tone=j%3;
            float x=134+(j*217)%836;
            float y=67+(j*43)%464+Sat(time/1.9)*38;
            if(Math.Abs(x-540)<183&&y<195)continue;
            Spark(g,x,y,(3+j%5)*spread,A(C(cardEdge[tone+1]),120));
        }
        if(WaitingFan){
            Label(g,autoFan?"正在逐张揭晓":book.Shown==0?"先翻哪一张？":"再翻一张吧",R(214,94,652,65),36,night,true);
            Label(g,"已翻 "+book.Shown+" / 5    ·    "+(autoFan?"点卡片可改成手动翻":"轻点卡背，或按空格翻下一张"),R(180,159,720,33),16,warm);
        }else{
            Label(g,firstCompleted?"初册集齐啦！":fanNew>0?"收到了 "+fanNew+" 款新卡":"又见到老朋友了",R(214,94,652,65),36,night,true);
            string note="已收进卡册，点一张就能试";
            if(collectionComplete)note="当前的卡都收齐了，点一张试试吧";
            else if(remainingGeneral>0&&book.FreshSlot)note="下一包会有通用新卡";
            else if(fanNew==0&&remainingGeneral>0)note="最多再拆 "+(CardBook.FreshInterval-book.DrySharedPacks)+" 包，就有通用新卡";
            Label(g,note,R(240,159,600,33),16,warm);
        }
        for(int i=0;i<5;i++){
            int d=i-2;string op="prize"+i;
            float x=540+d*198*spread;
            float entrance=reduce?1:EaseOut((time-.085-i*.065)/.46);
            bool hover=!reduce&&(over==op||tabStopKey==op||turnAfter==i)&&(!WaitingFan||!book.IsOpen(i));
            float y=365+d*d*6.2f*spread+(1-entrance)*50;
            FanCard(g,i,x,y-(hover?9:0),entrance,spread);
            // Use the resting lane even during hover. The rotated top corner
            // and its glint remain clickable without reaching adjacent cards.
            if(spread>.93)Zone(R(x-99*spread,y-140,198*spread,270),op);
        }
        if(WaitingFan){
            HomeButton(g,R(464,567,152,43),autoFan?"暂停自动翻":"自动逐张翻","autoFan",false);
            int hoverFace=over.StartsWith("prize",StringComparison.Ordinal)?Suffix(over,5):-1;
            bool preview=hoverFace>=0&&hoverFace<5&&book.IsOpen(hoverFace);
            Label(g,preview?"这张已收好，翻完就能试用":"随时收起，下次接着翻",R(284,621,512,30),14,warm);
            return;
        }
        if(DailyMode&&book.CanContinue){
            HomeButton(g,R(372,567,152,43),"回到伙伴身边","done",false);
            HomeButton(g,R(541,567,163,43),"再拆一包 · "+Unopened,"again",true);
        }else HomeButton(g,R(464,567,152,43),"回到伙伴身边","done",true);
    }
}
#endif
