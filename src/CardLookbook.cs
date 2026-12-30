#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Drawing.Drawing2D;

internal sealed partial class CardRoom
{
    sealed class Lookbook
    {
        internal readonly string Title;
        internal readonly int[] Items;
        internal readonly Color Top,Bottom;
        internal Lookbook(string title,int top,int bottom,int coat,int hat,int neck,int trail,int aura,int trick){
            Title=title;Top=C(top);Bottom=C(bottom);Items=new[]{hat,neck,coat,trail,aura,trick};
        }
        // The same combination adapts to different bodies. Never paint over
        // a species-specific coat, and never grant a recipe as an extra card.
        internal PetLook Fit(PetCard who,PetLook start,CardBook book,bool owned,out int got,out int total){
            PetLook next=start;
            total=got=0;
            for(int i=0;i<Items.Length;i++){
                var kind=Rewards.Slots[i];int v=Items[i];
                Rewards.Wear(ref next,kind,0);
                if(v==0||!Rewards.Supports(kind,v,who.Id,next))continue;
                total++;
                bool known=book.Unlocked(kind,v)||Rewards.Wearing(start,kind)==v;
                if(known)got++;
                if(!owned||known)Rewards.Wear(ref next,kind,v);
            }
            return next;
        }
    }

    // Each page is a small scene. Numbers are the persisted item ids.
    static readonly Lookbook[] styles={
        new Lookbook("星夜出发",0x242755,0xa87982,1,1,0,8,0,0),
        new Lookbook("田野摄影师",0x9cd9d2,0xffdf9d,7,11,14,5,9,2),
        new Lookbook("森林慢邮局",0x6aacc1,0xddeea5,17,3,11,4,2,9),
        new Lookbook("风从耳边过",0x6bc4dc,0xfcebaf,3,15,2,12,4,4),
        new Lookbook("晴天飞行员",0x6da5da,0xc1e6f4,11,16,1,12,7,9),
        new Lookbook("晚点的小火车",0x4c456d,0xffac6b,22,19,16,8,8,2),

        new Lookbook("曲奇面包房",0xe9aa79,0xffe6c7,2,13,10,2,1,6),
        new Lookbook("泡泡浴时间",0x52acdd,0xc4f0ff,23,12,3,15,3,5),
        new Lookbook("樱花团子屋",0xf49db0,0xffefd7,5,14,5,5,9,6),
        new Lookbook("松饼和蜂蜜",0xffad56,0xffefb0,18,11,13,4,2,1),
        new Lookbook("草莓生日会",0xea7198,0xffe2c9,16,4,7,15,6,7),
        new Lookbook("萝卜小队长",0x8bb59b,0xffdda4,4,2,9,13,7,2),

        new Lookbook("小小领航员",0x3273aa,0x8edfdc,6,5,1,7,4,2),
        new Lookbook("深海藏宝图",0x294673,0x60d1bb,25,8,18,11,3,10),
        new Lookbook("柠檬汽水",0x58c6b9,0xffec88,15,12,10,7,3,5),
        new Lookbook("雨后蓝莓山",0x5f68b8,0xafe4f2,19,17,12,7,7,1),
        new Lookbook("半岛风暴",0x25355d,0x8d84cc,24,16,3,10,4,9),
        new Lookbook("鱼灯照潮汐",0x0a5969,0xf6b47d,8,21,18,11,2,4),

        new Lookbook("月球值班员",0x393b6d,0x9394e4,13,7,6,14,12,9),
        new Lookbook("云端旅店",0xac90d9,0xffd7bf,11,23,8,12,7,6),
        new Lookbook("星星掉进口袋",0x323a68,0x668fbf,26,24,20,16,12,10),
        new Lookbook("极地观测站",0x18425d,0x8adbd7,14,10,4,9,11,10),
        new Lookbook("十二点的猫头鹰",0x59467e,0xc38ecb,1,20,16,14,10,3),
        new Lookbook("雪天第一封信",0x7fadd4,0xd9edff,9,103,11,6,10,6),

        new Lookbook("新春采青",0xbb3a33,0xffc55f,21,22,17,12,1,7),
        new Lookbook("莲塘月色",0x387f9a,0xa5dbcd,20,21,5,11,2,4),
        new Lookbook("山神的茶会",0x447870,0xded881,17,101,17,4,9,6),
        new Lookbook("追月的小兔",0x443b70,0x92a2d6,9,2,6,13,10,8),
        new Lookbook("花间来信",0x965c96,0xffccbf,19,104,5,5,9,9),
        new Lookbook("金鱼许愿池",0x986364,0xffc384,8,8,6,11,3,10),

        new Lookbook("午夜魔术师",0x302848,0xa06298,13,20,15,14,6,3),
        new Lookbook("南瓜恶作剧",0x4f3468,0xe38435,10,18,15,8,5,3),
        new Lookbook("马戏团团长",0xbc427a,0xffbd92,12,6,7,15,6,8),
        new Lookbook("龙焰护卫队",0x361e4b,0xef5953,10,8,19,8,8,2),
        new Lookbook("彩虹游园会",0x8d91e7,0xffb8d5,12,9,7,15,9,4),
        new Lookbook("最后一颗流星",0x2c376e,0x58c1be,14,24,8,16,11,10),

        new Lookbook("会唱歌的树屋",0x5d9789,0xffde93,17,25,16,18,13,16),
        new Lookbook("蜜蜂的小花房",0xffc15e,0xd2f1a7,18,11,24,20,13,17),
        new Lookbook("风筝飞过山丘",0x67b5d3,0xffe6a8,11,15,2,20,14,18),
        new Lookbook("萤火森林",0x1d365c,0x68b792,19,3,22,19,18,16),
        new Lookbook("蝴蝶来做客",0xa68ce4,0xffd9c4,5,14,5,21,13,14),
        new Lookbook("小竹林早茶",0x68a590,0xffe7bd,17,11,24,18,2,15),

        new Lookbook("潜艇探险日",0x18608c,0x55ced1,6,26,23,17,18,10),
        new Lookbook("纸船过星河",0x1b3d85,0xeba6d2,13,10,23,24,15,16),
        new Lookbook("锦鲤贺新岁",0xad334d,0xffc861,8,22,17,23,1,11),
        new Lookbook("龙灯照夜航",0x166478,0x67c6cc,20,21,22,26,15,13),
        new Lookbook("扭蛋大冒险",0x945cc1,0xffb680,12,6,21,22,16,12),
        new Lookbook("下站是明天",0x262344,0xa088ed,22,19,20,25,17,8),

        new Lookbook("珊瑚寄来的信",0x236385,0x81e2cb,31,27,26,30,19,21),
        new Lookbook("追鲸去",0x17619b,0x8dd8f1,32,28,25,27,22,20),
        new Lookbook("给大海掌灯",0x212c63,0xcb9292,29,30,28,29,24,19),
        new Lookbook("刨冰水族馆",0x4c9aca,0xbeede8,27,29,27,32,23,22),
        new Lookbook("荷塘听雨",0x17596a,0x84c6af,20,33,31,31,20,24),
        new Lookbook("深蓝停泊处",0x112a56,0x547caa,6,26,28,28,21,21),

        new Lookbook("随身听音乐节",0x5a4aba,0xf597a0,24,31,29,25,16,23),
        new Lookbook("气球上的旅行",0x4998c7,0xffd293,28,32,30,12,14,18),
        new Lookbook("旋转木马之夜",0x443373,0xe57b89,26,34,32,26,6,23),
        new Lookbook("湖畔看萤火",0x213c69,0x5bbda7,30,33,30,29,2,19),
        new Lookbook("冰淇淋叠叠乐",0x8774c1,0xffbcac,16,29,26,15,23,22),
        new Lookbook("落日海岸线",0x865580,0xffb572,11,30,25,28,22,24)
    };
    static readonly string[] stylePages={"出门玩","甜品铺","潮汐港","观星台","花灯会","奇幻夜","小花园","冒险岛","深蓝湾","游乐园"};
    int stylePage,styleIndex=-1;
    bool styling,partialStyle;
    // In Studio a suggested outfit must be wearable right now. Collapse
    // suggestions which would become identical after filtering the inventory.
    readonly List<int> styledRows=new List<int>();
    int StylePageCount {get{return session==null?stylePages.Length:Math.Max(1,(styledRows.Count+5)/6);}}
    void IndexStyles(){
        if(session==null)return;
        styledRows.Clear();var seen=new List<PetLook>();
        for(int i=0;i<styles.Length;i++){
            int got,total;var v=styles[i].Fit(target,baseLook,book,true,out got,out total);
            if(got==0||seen.Contains(v)||!CanSave(target,v))continue;
            seen.Add(v);styledRows.Add(i);
        }
        stylePage=Math.Min(stylePage,StylePageCount-1);
    }
    void PutStyle(int index,bool partial){
        if(index<0||index>=styles.Length)return;
        if(session!=null)partial=true;
        var item=styles[index];
        int got,total;
        var next=item.Fit(target,baseLook,book,partial,out got,out total);
        if(total==0||partial&&got==0){
            Notify(session!=null?"这套暂时没有已收集的单品。":"还没有收集这套里的单品，先试穿看看吧。");return;
        }
        styleIndex=index;draft=next;partialStyle=partial;
        angleChoice=0;ResetFrame();entered=now;
        slot=0;slotPage=0;focusReward=0;
        Sound(CardCue.Switch);
    }
    bool StyleCommand(string op){
        if(op=="looks"||op=="details"){
            styling=op=="looks";
            if(!styling)ListSlots();else IndexStyles();
            ClearImages();ResetFrame();return true;
        }
        if(!styling)return false;
        if(op=="prev"||op=="more"||op.StartsWith("chapter")){
            int requested=op.StartsWith("chapter")?int.Parse(op.Substring(7)):stylePage+(op=="more"?1:-1);
            stylePage=Math.Max(0,Math.Min(StylePageCount-1,requested));
            ClearImages();return true;
        }
        if(op.StartsWith("lookNo")){PutStyle(int.Parse(op.Substring(6)),false);return true;}
        if(op=="partial"){PutStyle(styleIndex,!partialStyle);return true;}
        if(op.StartsWith("slot")){styling=false;ListSlots();}
        return false;
    }
    void ShowStyles(Graphics g){
        Label(g,"搭配灵感",R(427,91,184,54),26,ink,true,-1);
        Label(g,(session==null?styles.Length:styledRows.Count)+" 套",R(557,103,107,38),14,soft,false,-1);
        Button(g,R(752,101,123,38),"我的搭配","myLooks",false,15);
        Button(g,R(892,101,144,38),"调整单件  ›","details",false,15);
        if(session==null){
            float step=613f/stylePages.Length;
            for(int j=0;j<stylePages.Length;j++)
                Button(g,R(427+j*step,157,step-4,37),stylePages[j],"chapter"+j,stylePage==j,13);
        }else if(styledRows.Count==0){
            Label(g,"还没有适合它的搭配，收集装扮后再来看看。",R(426,301,615,50),18,ink,true);
            Button(g,R(623,372,220,47),"去卡包图鉴看看","tab2",true);
            return;
        }else if(StylePageCount>1)Pagination(g,stylePage,StylePageCount,154,733);
        for(int i=0;i<6;i++){
            int index=stylePage*6+i;
            if(session!=null){
                if(index>=styledRows.Count)break;
                index=styledRows[index];
            }
            var recipe=styles[index];
            int got,total;
            var v=recipe.Fit(target,baseLook,book,session!=null,out got,out total);
            float x=427+i%3*208,y=208+i/3*187;
            var tile=R(x,y,192,175);
            bool chosenLook=index==styleIndex;
            string op="lookNo"+index;
            Fill(g,tile,milk,17);
            Frame(g,tile,chosenLook?accent:over==op?C(0xec9a5c):line,chosenLook?2.5f:1.2f,17);
            var canvas=R(x+6,y+6,180,129);
            Shade(g,canvas,recipe.Top,recipe.Bottom,66,13);
            var state=g.Save();
            using(var path=Round(canvas,13))g.SetClip(path,CombineMode.Intersect);
            for(int j=0;j<9;j++){
                float u=x+13+(j*59+index*109)%164,b=y+20+(j*33+index*7)%78;
                Spark(g,u,b,j%3==0?5.3f:2.2f,A(milk,j%3==1?135:187));
            }
            Oval(g,A(milk,73),x+151,y+171,135,72);
            Oval(g,A(milk,84),x+11,y+187,154,86);
            if(CardTracks.Wake(target.Id,v.Buddy,v.Myth,null)!=CardWake.Water)
                Oval(g,A(C(0x372a4e),44),x+96,y+115,44,6);
            Portrait(g,5000+index,target.Id,v,R(x+39,y+9,114,114),v.Buddy>100?-.76:-.39);
            if(v.CardTrail>0){
                var sample=R(x+4,y+105,187,33);
                CardTracks.Preview(g,sample,v.CardTrail,now-entered,reduce||over!=op,target.Id,v);
            }
            g.Restore(state);
            Fill(g,R(x+12,y+12,45,22),A(ink,193),11);
            Label(g,session!=null?got+" 件":got==total?"齐了":got+" / "+total,R(x+12,y+12,45,22),12,milk,true);
            if(chosenLook){
                Oval(g,accent,x+168,y+23,11,11);
                Stroke(g,milk,2,P(x+163,y+23),P(x+167,y+27),P(x+173,y+19));
            }
            Label(g,recipe.Title,R(x+5,y+138,182,31),15,chosenLook?accent:ink,true);
            Zone(tile,op);
        }
        string line1="点一套试穿，左侧可逐件细调。";
        string line2=session==null?"数字是已收集的件数。":"只展示已收集的单品。";
        bool subset=false;
        if(styleIndex>=0){
            var selectedStyle=styles[styleIndex];
            int got,total;
            selectedStyle.Fit(target,baseLook,book,false,out got,out total);
            line1=selectedStyle.Title+"    "+got+" / "+total;
            line2=got==total?"这套已集齐。":partialStyle?"已换上收集到的单品。":"正试穿整套，尚缺 "+(total-got)+" 件。";
            if(session!=null){
                line1=selectedStyle.Title+"    "+got+" 件";line2="已换上这套搭配，可以继续微调。";
            }
            subset=session==null&&got>0&&got<total;
        }
        if(target.Trial)line2="这位伙伴还未收集，仅可预览。";
        Label(g,line1,R(428,602,subset?233:370,35),16,ink,true,-1);
        Label(g,line2,R(428,637,subset?233:370,34),14,soft,false,-1);
        if(subset)Button(g,R(668,614,123,46),partialStyle?"试穿整套":"只穿已收集","partial",false,14);
        bool ready=Ready;
        Button(g,R(807,610,225,54),Choice!=null?"去桌面见！":ready?session!=null?"带回预览":"带到桌面":"去拆卡包",ready?"apply":"gotoPack",true,18);
    }
}
#endif
