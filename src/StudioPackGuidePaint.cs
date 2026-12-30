#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Pack navigation and disclosure share the Studio palette and thumbnail
// cache. The view is static between input events, even for animated cards.
internal sealed partial class CardRoom
{
    static readonly Color[] setInk={C(0x9e421f),C(0x2c6c54),C(0x226987),C(0x71488e)};
    static readonly Color[] setPaper={C(0xfbe6cf),C(0xe2f0df),C(0xdaeff6),C(0xf2e7f7)};
    static readonly Color[] gradeInk={C(0x4275a6),C(0x8650b3),C(0xa37114),C(0xc44140),C(0x9a387e),C(0x1b776f)};
    void PaintPackGuide(Graphics g){
        Zone(R(0,0,W,85),"drag");
        HomeIcon(g,"atlasBack","prev",52,47,"",true,21);
        Label(g,"卡包图鉴",R(90,21,172,49),27,night,true,-1);
        Label(g,atlasProgress,R(238,29,362,37),14,warm,false,-1);
        var bar=R(610,26,389,43);
        bool hot=over=="atlasSearch"||editing=="atlasSearch";
        Fill(g,bar,hot?Color.White:A(Color.White,211),21);
        Frame(g,bar,hot?C(0xe7a86c):Color.White,1.2f,21);
        Glyph(g,"lens",633,48,warm);Zone(bar,"atlasSearch");
        if(editing=="atlasSearch")PlaceEditor();
        else if(atlasText.Length!=0)Label(g,ShortName(atlasText,19),R(655,27,303,40),14,night,false,-1);
        else{
            Label(g,"搜遍所有卡包，试试「柯基」",R(655,26,250,42),14,warm,false,-1);
            Label(g,"Ctrl + F",R(907,26,69,42),12,warm,false,1);
        }
        if(atlasText!=""||editing=="atlasSearch")HomeIcon(g,"atlasClear","x",976,47,"",false,15);
        HomeIcon(g,"atlasClose","x",1030,47,"",false,18);
        PackRail(g);
        var panel=R(270,91,780,595);
        Drop(g,panel,26,2);Fill(g,panel,A(C(0xfffdf9),252),26);Frame(g,panel,Color.White,1.4f,26);
        Zone(panel,"blank");
        if(atlasInfo)PackRules(g);
        else if(atlasDetail!=null)PackDetail(g);
        else PackPool(g);
    }
    void PackRail(Graphics g){
        var rail=R(30,91,222,595);
        Drop(g,rail,26,1);Fill(g,rail,A(C(0xfffcf5),231),26);Frame(g,rail,Color.White,1,26);
        for(int i=0;i<book.Sets.Length;i++){
            var r=R(41,106+i*109,200,101);string tag="atlasSet"+i;
            bool on=!AtlasSearch&&!atlasInfo&&atlasSet==i;
            if(on||over==tag)Fill(g,r,on?setPaper[i]:A(Color.White,211),18);
            if(on)Frame(g,r,A(setInk[i],50),1,18);
            Packet(g,i,r.X+42,r.Y+50,.198f,on?-7:-3,false,0);
            Label(g,book.Sets[i].Name,R(122,r.Y+16,116,33),17,on?setInk[i]:night,true,-1);
            int count=book.Progress(i),total=book.Sets[i].Pool.Count;
            Label(g,count+" / "+total,R(123,r.Y+46,104,24),13,warm,false,-1);
            Fill(g,R(123,r.Y+76,94,4),A(setInk[i],32),2);
            if(count>0&&total>0)Fill(g,R(123,r.Y+76,Math.Max(4,94f*count/total),4),setInk[i],2);
            Zone(r,tag);
        }
        Fill(g,R(55,552,171,1),C(0xece2d5),0);
        Label(g,"四包共有",R(58,560,85,37),13,warm,false,-1);
        Label(g,book.Progress(-1)+" / "+book.Extras.Count,R(141,560,81,37),13,night,true,1);
        HomeButton(g,R(50,615,181,48),atlasInfo?"回到卡包内容":"概率与获取","atlasRead",atlasInfo);
    }
    void PackPool(Graphics g){
        bool search=AtlasSearch;
        string name=search?"全图鉴搜索":book.Sets[atlasSet].Name;
        string sub=search?"共 "+atlasRows.Count+" 款  ·  含所有主题和共有奖励":
            AtlasWelcome?(book.WelcomeDone?"首包回顾  ·  已领取，后续按常规包计算":"第一次拆包，选定主题后固定获得以下五张"):
            InProgress?"上次的卡包已经抽好，拆完后更新下包概率":
            !book.Pace.Selectable(atlasSet)?"本轮先补齐其他主题的初册卡":chances.Protected?"下一包至少补 "+chances.Reserved+" 款通用新卡":(book.WelcomeDone?"常规包":"首包后")+"  ·  2 张主题卡 ＋ 3 张通用卡";
        Label(g,name,R(301,106,174,43),23,night,true,-1);
        Label(g,sub,R(439,109,404,41),13,warm,false,-1);
        if(!search)HomeButton(g,R(860,109,159,40),AtlasOpenCaption,"atlasUnwrap",true);
        else Label(g,"按名称搜索所有卡包",R(821,108,194,42),13,warm,false,1);
        if(!search){
            float x=301;
            for(int i=0;i<3;i++){
                string op="atlasTab"+i;
                bool on=atlasTab==i;
                int n=i==0?book.Sets[atlasSet].Pool.Count:i==1?book.Extras.Count:5;
                float width=i==2?125:122;
                var r=R(x-6,158,width,39);
                Label(g,sourceLabels[i]+"  "+n,R(x,156,width,38),14,on?setInk[atlasSet]:over==op?night:warm,on,-1);
                if(on)Fill(g,R(x,196,i==2?91:83,3),setInk[atlasSet],1);
                Zone(r,op);x+=width+8;
            }
        }else{
            Label(g,"点击卡片查看来源和获得方式",R(302,156,381,38),14,night,true,-1);
        }
        if(!AtlasWelcome){
            var categoryBox=R(771,158,122,34);
            Fill(g,categoryBox,atlasFilter!=0?C(0xfce8ce):over=="atlasFilter"?C(0xf1e8db):C(0xf8f3ec),14);
            Label(g,groupLabels[atlasFilter],R(779,158,83,34),13,night,true);
            Glyph(g,atlasMenu==""?"down":"up",871,175,warm);Zone(categoryBox,"atlasFilter");
            var toggle=R(906,157,112,37);
            var check=R(911,168,15,15);
            Fill(g,check,atlasMissing?night:Color.White,5);
            Frame(g,check,atlasMissing?night:over=="atlasMissing"?sienna:C(0xc5b6a3),1.2f,5);
            if(atlasMissing)Glyph(g,"tick",918.5f,175.5f,Color.White);
            Label(g,"只看未收集",R(934,157,92,36),13,atlasMissing?night:warm,atlasMissing,-1);Zone(toggle,"atlasMissing");
        }
        Fill(g,R(299,199,721,1),C(0xebe1d3),0);
        if(AtlasWelcome){WelcomePool(g);return;}
        if(atlasRows.Count==0){
            Glyph(g,"lens",661,352,warm);
            Label(g,atlasMissing?"没有符合条件的未收集卡片":"没有找到匹配的卡片",R(300,383,720,38),18,night,true);
            HomeButton(g,R(589,449,145,41),"清空筛选","atlasAll",false);
        }else{
            int start=atlasPage*GuideSize;
            for(int i=start;i<Math.Min(start+GuideSize,atlasRows.Count);i++)PackTile(g,i);
        }
        Fill(g,R(299,625,721,1),C(0xeee4d8),0);
        string caption=InProgress?"当前包已确定，翻完再看下一包的概率":!book.WelcomeDone?"按当前收藏估算常规包，首包结束后重算":"百分比是每款在一整包里出现的概率";
        Label(g,caption,R(302,630,380,45),13,warm,false,-1);
        if(AtlasPages>1){
            Label(g,(atlasPage+1)+"  /  "+AtlasPages,R(852,632,116,42),14,night,true);
            if(atlasPage>0)HomeIcon(g,"atlasPrev","prev",839,653,"",false,18);
            if(atlasPage<AtlasPages-1)HomeIcon(g,"atlasNext","next",981,653,"",false,18);
        }
        if(atlasMenu!="")GuideGroups(g);
    }
    void GuideGroups(Graphics g){
        hits.Clear();Zone(R(0,0,W,H),"atlasDismiss");
        var box=R(747,199,164,328);Drop(g,box,18,2);Fill(g,box,Color.White,18);Zone(box,"blank");
        for(int i=0;i<groupLabels.Length;i++){
            var r=R(756,207+i*34.5f,146,33);string op="atlasGroup"+i;
            if(atlasFilter==i||over==op)Fill(g,r,C(0xf9ecdc),10);
            Label(g,groupLabels[i],R(770,r.Y,95,33),14,atlasFilter==i?sienna:night,atlasFilter==i,-1);
            if(atlasFilter==i)Glyph(g,"tick",881,r.Y+17,sienna);Zone(r,op);
        }
    }
    void PackTile(Graphics g,int index){
        var e=atlasRows[index];
        int n=index%GuideSize;
        var r=R(295+n%GuideColumns*122,207+n/GuideColumns*138,116,133);
        float x=r.Left+58,y=r.Y;
        string op="atlasCard"+index;
        if(over==op||tabStopKey==op)Fill(g,r,C(0xf7efe4),16);
        TileArt(g,strip.Display(e),R(x-37,y+2,74,74));
        if(book.Known.Contains(e.Plate)){
            Oval(g,C(0x49856d),x-40,y+15,8.5f,8.5f);
            Glyph(g,"tick",x-40,y+15,Color.White);
        }else if(book.Wish==e)Bookmark(g,x-40,y+15,8.7f,true,C(0xe6902f));
        Label(g,ShortName(e.Title,8),R(r.X+1,y+76,114,26),13,night,true);
        string chance=GuideRate(e);
        if(AtlasSearch){
            Label(g,GuideLocation(e)+"  "+chance,R(r.X-1,y+100,118,26),11,e.Global?warm:setInk[e.Series]);
        }else{
            var color=chance=="0%"?warm:gradeInk[e.Edition];
            Label(g,e.Global?Rewards.Grades[e.Edition]+"  "+chance:chance,R(r.X+1,y+98,114,27),13,color);
        }
        Zone(r,op);
    }
    void WelcomePool(Graphics g){
        Label(g,"一份见面礼",R(304,251,710,45),24,night,true);
        Label(g,"伙伴跟着主题换，另外四张每个主题都送。",R(310,295,698,35),14,warm);
        for(int i=0;i<atlasRows.Count;i++){
            var e=atlasRows[i];
            var r=R(307+i*142,356,134,178);
            var op="atlasCard"+i;
            Fill(g,r,over==op?setPaper[atlasSet]:A(C(cardPaper[e.Edition]),136),19);
            TileArt(g,strip.Display(e),R(r.X+15,r.Y+7,104,104));
            Label(g,ShortName(e.Title,8),R(r.X+1,r.Y+110,132,28),14,night,true);
            Label(g,"100%",R(r.X+1,r.Y+138,132,29),14,gradeInk[e.Edition],true);Zone(r,op);
        }
        Label(g,book.WelcomeDone?"每个存档只有一份见面礼。切换主题可查看其他首包的内容。":"见面礼只送一次，这些卡片在常规包中也有机会获得。",R(302,579,716,45),14,warm);
    }
    void PackDetail(Graphics g){
        var e=atlasDetail;
        bool owned=book.Known.Contains(e.Plate),wishing=book.Wish==e;
        int set=e.Global?atlasSet:e.Series;
        string grade=Rewards.Grades[e.Edition];
        Label(g,"卡片详情",R(305,110,210,42),20,night,true,-1);
        HomeButton(g,R(878,111,136,39),"回到列表","atlasList",false);
        var box=R(313,193,271,336);
        Drop(g,box,22,2);PaintPaper(g,box,e.Edition,23,false);
        Label(g,grade,R(335,202,143,40),16,gradeInk[e.Edition],true,-1);
        TileArt(g,strip.Display(e),R(334,236,228,228));
        Label(g,Rewards.Types[(int)e.Kind],R(320,465,256,40),17,night,true);
        Label(g,owned?"已收集":wishing?"当前心愿":"未收集",R(313,543,271,34),15,owned?C(0x31745c):wishing?sienna:warm,true);
        Label(g,e.Title,R(623,185,391,55),e.Title.Length>12?21:26,night,true,-1);
        Label(g,e.Global?"四种主题都能开出":"主题限定  ·  "+GuideLocation(e),R(625,241,389,38),16,setInk[set],true,-1);
        var area=R(619,297,396,172);
        Fill(g,area,C(0xf8f2e9),19);
        Label(g,AtlasWelcome?"首包出现概率":InProgress?"卡包已抽好":chances.Protected?"含补新位的整包概率":"常规包抽中概率",R(642,311,344,29),14,warm,false,-1);
        Label(g,GuideRate(e),R(640,340,347,56),32,night,true,-1);
        string line1,line2;
        if(AtlasWelcome){
            line1=e.Global?"四份固定礼物之一。":"选择这个主题时，第一包一定会送它。";
            line2=book.WelcomeDone?"首包已领取，后续按常规包计算。":"许愿不会改变首包内容。";
        }else if(InProgress){
            line1="翻完上一包，再来查看下一包的概率。";
            line2="设心愿也不会改变已抽好的卡。";
        }else{
            int left=chances.Remaining(e);
            if(wishing){
                line1=e.Global?"抽到"+grade+"通用卡时，优先给你这一张。":book.Pace.Selectable(e.Series)?"下一包选这个主题，一定有它。":"初册补齐后，选这个主题就能拿到。";
                if(e.Global&&chances.ForInitial&&!CardVolumes.Original(e.Plate))line1="初册补新位以外，抽到同品质时优先给你。";
                line2=e.Global?"设心愿不会提高该品质的概率。":"其他主题不会消耗这份心愿。";
            }else if(!e.Global&&!book.Pace.Selectable(e.Series)){
                line1="这个主题的初册已集齐。";
                line2="初册补齐期间，先拆仍有缺卡的主题。";
            }else if(!e.Global){
                line1=left==0?"这个主题已集齐，两张都随机抽取。":"本主题还差 "+left+" 款，先补 1 款，再随机抽 1 款。";
                line2=left==1&&!owned?"这是最后一款，选对主题就能拿到。":"选其他主题不会抽到这张卡。";
            }else if(e.Edition==CardBook.CollectorGrade&&left>0){
                line1="典藏还差 "+left+" 款，抽到典藏时优先补新。";
                line2=owned?"还有新款可选时，先把机会留给它们。":"典藏心愿优先，同一包不会重复。";
            }else{
                line1=grade+"通用卡共 "+chances.Count(e.Edition)+" 款，还差 "+left+" 款。";
                line2=chances.Protected?(owned?"补新位只出新款，其他位置照常抽。":"下一包有补新位，已计入上方概率。"):
                    "先抽品质，再在同品质里随机选款。";
            }
        }
        Label(g,line1,R(642,393,360,30),14,night,false,-1);
        Label(g,line2,R(642,421,360,30),13,warm,false,-1);
        string note=AtlasWelcome?"常规包内出现概率   "+(InProgress?"开完当前包再算":CardPackOdds.Percent(chances.Chance(e))):
            !book.WelcomeDone&&InWelcome(e)?(e.Global?"首包选任意主题都能获得这张卡。":"首包选择「"+GuideLocation(e)+"」就能获得这张卡。"):
            !book.WelcomeDone?"按当前收藏预估，拆完见面礼后会重新计算。":"";
        if(!InProgress&&!owned&&book.Wish!=null&&!wishing)note="设置后会替换「"+ShortName(book.Wish.Title,10)+"」的心愿。";
        if(note!="")Label(g,note,R(622,479,392,54),13,warm,false,-1);
        if(!owned&&!InProgress)HomeButton(g,R(621,555,164,46),AtlasWishLabel,"atlasWish",false);
        if(owned&&!atlasFromDetail){
            HomeButton(g,R(621,555,177,46),AtlasOpenCaption,"atlasUnwrap",false);
            HomeButton(g,R(809,555,193,46),Rewards.Item(e.Kind)?"试用这件装扮":"换它试试","atlasTry",true);
        }else HomeButton(g,R(798,555,205,46),AtlasOpenCaption,"atlasUnwrap",true);
        if(AtlasSearch||AtlasWelcome){
            var link=R(338,586,224,41);
            Label(g,"看这张卡所在的卡池  ›",link,14,over=="atlasLocate"?night:sienna,true);
            Zone(link,"atlasLocate");
        }
    }
    void PackRules(Graphics g){
        Label(g,"每包 5 张，怎么抽？",R(304,108,399,44),22,night,true,-1);
        bool boost=chances.Protected;
        string status=InProgress?"拆完手里的包再更新概率":!book.WelcomeDone?"首包固定 5 张，以下是常规包":
            chances.MissingShared==0?"通用卡都集齐了":boost?"下包至少补 "+chances.Reserved+" 款通用新卡":
            "通用卡还差 "+chances.MissingShared+" 款";
        Label(g,status,R(661,111,354,38),14,boost?sienna:warm,boost,1);
        Label(g,"2 张主题卡，3 张通用卡。至少 1 张稀有或以上，同包不重复。",R(306,150,711,34),15,warm,false,-1);
        var table=R(302,197,716,250);
        Fill(g,table,C(0xf7f1e9),18);
        string[] headers=boost?new[]{"品质","通用款数","补新位",chances.Reserved==2?"补新位":"常规位","保底位","整包至少 1 张"}:
            new[]{"品质","通用款数","常规位 × 2","保底位","整包至少 1 张"};
        int[] centers=boost?new[]{372,492,606,716,824,941}:new[]{377,517,660,794,939};
        for(int j=0;j<headers.Length;j++)
            Label(g,headers[j],R(centers[j]-60,201,120,35),14,boost&&j>=2&&j<2+chances.Reserved?sienna:warm,true);
        for(int i=0;i<Rewards.Grades.Length;i++){
            float y=239+i*33;
            if(i%2==0)Fill(g,R(314,y,690,33),A(Color.White,176),9);
            Oval(g,gradeInk[i],centers[0]-29,y+16,4,4);
            Label(g,Rewards.Grades[i],R(centers[0]-14,y,62,32),14,gradeInk[i],true,-1);
            Label(g,chances.Count(i).ToString(),R(centers[1]-52,y,104,32),14,warm);
            for(int s=boost?0:1;s<3;s++){
                float x=centers[(boost?2:1)+s];
                Label(g,CardPackOdds.Percent(chances.Slot(i,s)),R(x-53,y,106,32),14,s<chances.Reserved?sienna:night,s<chances.Reserved);
            }
            Label(g,CardPackOdds.Percent(chances.AnyOfGrade(i)),R(centers[centers.Length-1]-62,y,124,32),14,night,true);
        }
        string detail=InProgress?"这是常规包的基础概率，手里这包的内容已经确定。":
            chances.ForInitial?"初册补新位按缺卡数分配，同包不重复。最右列已计入补新机会。":
            boost?"补新位按各品质的缺卡数分配概率，替代一个常规位。整包概率已更新。":
            "表中只统计通用卡。各位置单独抽取，最后一列是整包抽到该品质的概率。";
        Label(g,detail,R(306,451,715,36),14,boost?sienna:warm,false,-1);
        Label(g,"优先补新",R(306,493,105,30),15,night,true,-1);
        Label(g,"主题没集齐时，2 张里至少 1 张新卡。典藏集齐前优先出新。",R(414,493,598,30),14,night,false,-1);
        Label(g,"通用保底",R(306,529,105,30),15,boost?sienna:night,true,-1);
        Label(g,"连续两包没出通用新卡，下包补缺。拆满 240 包一定集齐初册 560 款。",R(414,529,598,30),14,night,false,-1);
        Label(g,"一张心愿",R(306,565,105,30),15,night,true,-1);
        Label(g,"主题心愿下次拆对应常规包必得。通用心愿在抽中该品质时兑现。",R(414,565,598,30),14,night,false,-1);
        Fill(g,R(304,601,710,1),C(0xeee4d8),0);
        Label(g,"获取方式",R(306,617,112,31),15,sienna,true,-1);
        Label(g,"首次见面、陪伴 20 分钟、1 小时、2 小时各得一包。每天 4 包，可留着拆。",R(414,617,603,31),14,night,false,-1);
    }
}
#endif
