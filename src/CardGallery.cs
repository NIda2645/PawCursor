#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal sealed partial class CardRoom
{
    void Pagination(Graphics g,int index,int pages,float y,float cx){
        if(index>0)Button(g,R(cx-184,y,112,39),"上一页","prev",false,14);
        Label(g,(index+1)+"   /   "+pages,R(cx-70,y,140,39),15,soft,true);
        if(index+1<pages)Button(g,R(cx+72,y,112,39),"下一页","more",false,14);
    }
    void AlbumView(Graphics g){
        bool atlas=tab==Guide;
        int n=atlas?plates.Count:items.Count,seen=book.Progress(-1);
        for(int i=0;i<book.Sets.Length;i++)seen+=book.Progress(i);
        Label(g,atlas?"全图鉴":"我的收藏",R(41,87,117,47),22,ink,true,-1);
        Label(g,atlas?seen+" / "+book.Total+" 款":"共 "+book.Seen+" 张",R(158,90,145,43),15,soft,false,-1);
        for(int i=0;i<6;i++){
            var r=R(302+85*i,94,78,35);
            bool active=grade==i;
            string op="grade"+i;
            Fill(g,r,active?deep[i]:over==op?sky[i]==sky[5]?C(0xe0f3fc):sky[i]:milk,18);
            Frame(g,r,A(rim[i],active?238:140),1.1f,18);
            if(i<4)Oval(g,active?gleam[i]:rim[i],r.X+16,r.Y+17,5,5);
            else Spectrum(g,R(r.X+10,r.Y+11,12,12),i==4?prism:aurora,35,6);
            Label(g,Rewards.Grades[i],R(r.X+26,r.Y,43,35),14,active?milk:deep[i],true);
            Zone(r,op);
        }
        Button(g,R(822,93,111,37),byFinish?"高阶优先":atlas?"默认排序":"最近获得","order",byFinish,14);
        Button(g,R(942,93,97,37),"重置","reset",false,14);
        for(int i=0;i<Rewards.Categories.Length;i++)
            Button(g,R(41+i*81,146,74,38),Rewards.Categories[i],"set"+i,filter==i,14);
        if(!atlas)Button(g,R(777,146,110,38),pinnedOnly?"已筛星标":"只看星标","stars",pinnedOnly,14);
        if(atlas||filter<=1)Button(g,R(898,146,141,38),source<0?"全部主题  ›":book.Sets[source].Name+"  ›","source",source>=0,14);
        else Label(g,n+" 款",R(904,146,132,38),15,soft,true);
        if(atlas)Button(g,R(777,146,110,38),missingOnly?"仅未收集":"看未收集","missing",missingOnly,14);
        SearchField(g);
        var wish=book.Wish;
        if(n==0){
            Paw(g,540,340,92,A(accent,79),-12);
            Label(g,book.Seen==0&&!atlas?"还没有拆过卡包":"没有符合筛选的卡片",R(252,408,576,45),23,ink,true);
            bool first=book.Seen==0&&!atlas;
            Button(g,R(426,474,228,50),first?"去拆第一包":"清除筛选",first?"tab0":"reset",true);
            return;
        }
        for(int i=0;i<12;i++){
            int index=page*12+i;
            if(index>=n)break;
            PetCard card;
            if(!atlas)card=items[index];
            else if(!examples.TryGetValue(plates[index].Plate,out card))card=plates[index].Sample();
            string op="item"+i;
            float left=47+168*i%1008,top=201+224*(i/6)-(over==op&&!reduce?5:0);
            var state=g.Save();
            g.TranslateTransform(left,top);g.ScaleTransform(.612f,.612f);
            Drop(g,R(2,2,236,333),17,1);
            Front(g,card,false);
            g.Restore(state);
            int got;
            if(!atlas&&(card.IsItem||stackCards)&&copies.TryGetValue(card.Plate,out got)&&got>1){
                float width=got<100?43:58;
                var badge=R(left+138-width,top+117,width,21);
                Fill(g,badge,A(deep[card.Edition],223),11);
                Label(g,"× "+got,badge,12,milk,true);
            }
            if(over==op)Frame(g,R(left-3,top-3,153,212),A(accent,185),2,14);
            if(atlas&&wish!=null&&wish.Plate==card.Plate){
                Fill(g,R(left+92,top+115,47,22),deep[card.Edition],11);
                Label(g,"心愿",R(left+92,top+115,47,22),12,milk,true);
            }
            Zone(R(left,top,148,208),op);
        }
        Label(g,n+(atlas?" 款":" 项"),R(283,653,66,39),13,soft);
        Pagination(g,page,Pages,653,540);
        if(!atlas&&stackable>0){
            Label(g,matchedCards+" 张 · "+n+" 项",R(729,653,172,39),14,soft,false,1);
            Button(g,R(913,653,125,39),stackCards?"展开同款":"叠放同款","stack",false,14);
        }else Label(g,atlas?"点卡片预览，滚轮翻页":"相同装扮合并显示",R(776,653,260,39),14,soft,false,1);
    }

    bool Strolling {get{return slot<3&&walking&&!reduce;}}
    bool CanTurnOutfit {get{return slot<3&&!Strolling;}}
    // Walking and action previews hide the angle control. Pose their prints
    // facing forward, and keep the last turn for when the control returns.
    double DressingYaw(){
        if(!CanTurnOutfit)return -.24;
        return angleChoice==0?-.32:angleChoice==1?-1.36:angleChoice==2?-2.93:0;
    }

    // Wardrobe previews use the same rig and the same rendered item data as
    // the live overlay. Only the final confirmation writes the independent set.
    void DressingView(Graphics g){
        if(picker){PickPartner(g);return;}
        if(choices.Count==0||choices[0].Kind!=Slot)ListSlots();
        var left=R(35,102,360,579);
        Drop(g,left,24);Fill(g,left,milk,24);Frame(g,left,line,1.3f,24);
        Label(g,target.Name,R(57,117,147,45),21,ink,true,-1);
        Button(g,R(210,122,66,35),"拍照","camera",false,14);
        Button(g,R(282,122,92,35),"换个伙伴","picker",false,14);
        var stage=R(49,174,332,277);
        bool night=draft.CardAura>0||draft.CardTrail>0||draft.CardCoat==1;
        var medium=CardTracks.Wake(target.Id,draft.Buddy,draft.Myth,null);
        var saved=g.Save();
        using(var p=Round(stage,16))g.SetClip(p,CombineMode.Intersect);
        if(medium==CardWake.Water)WaterScene(g,stage,night,reduce?0:now,target.Seed);
        else{
            Shade(g,stage,night?C(0x3f506d):C(0xcde7f4),night?C(0x242940):C(0xffedca),85,17);
            for(int i=0;i<14;i++)Spark(g,60+(i*79)%311,192+(29*i)%187,2+i%3,A(milk,night?84:159));
            Oval(g,A(night?C(0x687499):milk,99),176,498,262,123);
        }
        bool trail=draft.CardTrail!=0;
        if(Strolling||trail&&Slot==RewardKind.Trail)
            CardTrailPreview.Walk(g,stage,renderer,target.Id,draft,now-entered,reduce);
        else{
            MovingPet(g,target.Id,draft,trail?R(102,178,228,228):R(81,178,267,267),DressingYaw(),Slot,reduce);
            if(trail)CardTracks.Preview(g,R(73,387,288,63),draft.CardTrail,now-entered,reduce,target.Id,draft);
        }
        g.Restore(saved);
        Zone(stage,"replay");
        if(slot<3&&!reduce){
            Fill(g,R(58,184,73,29),A(milk,over=="walk"?253:216),15);
            string motion=medium==CardWake.Water?"游一圈":medium==CardWake.Air?"飞一圈":
                medium==CardWake.Glide?"动一动":"走两步";
            Label(g,Strolling?"停一下":motion,R(58,184,73,29),13,over=="walk"?accent:ink,true);
            Zone(R(58,184,73,29),"walk");
        }
        if(CanTurnOutfit){
            string legend=angleChoice==0?"看侧面":angleChoice==1?"看背面":angleChoice==2?"看正面":"看斜侧";
            Fill(g,R(299,184,73,29),A(milk,over=="angle"?253:216),15);
            Label(g,legend+" ›",R(299,184,73,29),13,over=="angle"?accent:ink,true);
            Zone(R(299,184,73,29),"angle");
        }
        for(int i=0;i<6;i++){
            RewardKind k=Rewards.Slots[i];
            int n=Rewards.Wearing(draft,k);
            float x=56+162*(i%2),y=468+43*(i/2);
            string op="slot"+i;
            bool active=i==slot&&!styling;
            Fill(g,R(x,y,155,36),active?C(0xffecd4):over==op?C(0xf9eede):C(0xf6f1e8),12);
            Label(g,Rewards.Types[(int)k],R(x+8,y,34,36),12,active?accent:soft,true,-1);
            bool trial=n>0&&Rewards.Wearing(baseLook,k)!=n&&!book.Unlocked(k,n);
            Label(g,n==0?"无":Rewards.Label(k,n),R(x+49,y,trial?78:98,36),13,n==0?soft:ink,n>0,-1);
            if(trial){
                Fill(g,R(x+128,y+8,19,20),C(0xffdec3),5);
                Label(g,"试",R(x+128,y+8,19,20),11,C(0x91431d),true);
            }
            Zone(R(x,y,155,36),op);
        }
        KeepButton(g);
        Button(g,R(151,612,53,40),"撤销","undo",false,13);
        Button(g,R(209,612,75,40),"全部卸下","clear",false,13);
        if(session==null)Button(g,R(289,612,87,40),"恢复原伙伴","stock",false,13);
        if(onShelf){ShowShelf(g);return;}
        if(styling){ShowStyles(g);return;}
        Label(g,"搭配室",R(427,91,103,54),26,ink,true,-1);
        Button(g,R(526,101,119,38),"我的搭配","myLooks",false,15);
        var inspirations=R(655,101,134,38);
        Fill(g,inspirations,over=="looks"?C(0xffdfbc):C(0xffebd2),19);
        Spark(g,675,119,9,accent);
        Label(g,"搭配灵感   ›",R(683,101,98,38),15,C(0x9a421e),true);
        Zone(inspirations,"looks");
        if(session!=null)Label(g,"已收集",R(800,101,111,38),14,soft,true);
        else Button(g,R(800,101,111,38),onlyOwned?"已收集":"全部款式","owned",onlyOwned,14);
        Button(g,R(921,101,119,38),"卸下"+Rewards.Types[(int)Slot],"off",false,14);
        for(int j=0;j<6;j++){
            var box=R(427+j*104,162,94,40);
            Button(g,box,Rewards.Types[(int)Rewards.Slots[j]],"slot"+j,slot==j,15);
        }
        int current=Rewards.Wearing(draft,Slot);
        for(int i=0;i<8;i++){
            int j=i+slotPage*8;if(j>=choices.Count)break;
            var e=choices[j];float x=427+i%4*156,y=222+i/4*159;
            var tile=R(x,y,144,147);
            bool worn=e.Style==current,owned=book.Known.Contains(e.Plate);
            string op="wear"+e.Style;
            Fill(g,tile,milk,18);
            Frame(g,tile,worn?accent:over==op?rim[e.Edition]:line,worn?2.7f:1.2f,18);
            bool darkBox=e.Kind==RewardKind.Trail||e.Kind==RewardKind.Aura;
            if(darkBox)Fill(g,R(x+6,y+6,132,97),C(0x31354d),14);
            var state=g.Save();g.SetClip(R(x+5,y+6,134,98),CombineMode.Intersect);
            Artwork(g,e.Sample(),e.Kind==RewardKind.Trail?R(x+5,y-10,134,134):R(x+25,y+7,94,94),over==op);
            g.Restore(state);
            Fill(g,R(x+8,y+8,37,20),deep[e.Edition],10);
            Label(g,Rewards.Grades[e.Edition],R(x+8,y+8,37,20),11,milk,true);
            Label(g,e.Title,R(x+3,y+103,138,24),15,ink,true);
            Label(g,worn?(owned?"已穿戴":"试穿中"):owned?"已收集":"可试穿",R(x+2,y+126,140,18),12,worn?accent:soft,worn);
            Zone(tile,op);
        }
        if(choices.Count==0){
            bool possible=book.Extras.Exists(e=>e.Kind==Slot&&Rewards.Supports(e.Kind,e.Style,target.Id,draft));
            bool coat=Slot==RewardKind.Coat&&!possible;
            Label(g,coat?"这位伙伴有自己的花色，试试别的搭配吧。":possible?"还没有收集适合它的"+Rewards.Types[(int)Slot]:"这位伙伴暂时没有对应的"+Rewards.Types[(int)Slot],R(425,304,609,46),19,ink,true);
            if(session!=null&&possible)Button(g,R(620,376,220,47),"去卡包图鉴看看","tab2",true);
            else Button(g,R(620,376,220,47),coat?"去试试足迹":possible?"看看可试穿的款式":"换个伙伴看看",coat?"slot3":possible?"owned":"picker",true);
        }
        int pages=(choices.Count+7)/8;
        if(pages>1)Pagination(g,slotPage,pages,541,734);
        string detail=current==0?"选一张试试，点左边的伙伴可以重播。":Rewards.Detail(Slot,current);
        if(detail.Length>0)Label(g,detail,R(430,582,606,32),15,soft,false,-1);
        bool ready=Ready;
        var ask=OutfitWish();
        string message=Choice!=null?"去桌面见！":ready?"搭配可保存，原来的设置会保留。":ask!=null?
            "还没有「"+ask.Title+"」":target.Trial?"伙伴尚未收集，仅可试穿。":"当前含未收集卡片，点左侧「试」可许愿。";
        Label(g,message,R(430,622,ask!=null?228:367,48),15,ready?soft:deep[3],true,-1);
        if(ask!=null)Button(g,R(670,625,123,44),book.Wish==ask?"取消心愿":book.Wish==null?"设为心愿":"更换心愿","outfitWish",book.Wish==ask,14);
        Button(g,R(815,620,220,54),ready?session!=null?"带回预览":"带到桌面":"去拆卡包",ready?"apply":"gotoPack",true,18);
    }
    void PickPartner(Graphics g){
        Label(g,"给谁搭配？",R(46,91,175,54),25,ink,true,-1);
        for(int i=session==null?0:1;i<(session==null?4:3);i++)Button(g,R(207+94*(session==null?i:i-1),103,86,39),i==0?"可用伙伴":i==1?"已收集":i==2?"星标":"未收集","pickFilter"+i,pickFilter==i,14);
        Label(g,pickFilter==0?"基础伙伴可直接使用。收集到的特色花色和新伙伴也在这里。":pickFilter==1?"同款伙伴合并展示。起过名字或加了星标的会单独保留。":
            pickFilter==2?"在卡片详情加上星标，就能在这里快速找到它。":"未收集的伙伴也能试穿。集齐后可带到桌面。",R(46,146,660,32),14,soft,false,-1);
        if(focusReward!=0)Button(g,R(725,150,305,30),(matchOnly?"✓ ":"")+"只看适用「"+Rewards.Label(Slot,focusReward)+"」的伙伴","fits",matchOnly,13);
        SearchField(g);
        Button(g,R(874,103,156,42),"返回搭配室","cancelPick");
        for(int j=0;j<18;j++){
            int index=pickPage*18+j;if(index>=bodies.Count)break;
            var c=bodies[index];PetLook v;if(!c.Resolve(out v))continue;
            var r=R(45+(j%6)*167,189+(j/6)*151,151,139);string op="body"+j;
            bool match=focusReward==0||Rewards.Supports(Slot,focusReward,c.Id,v);
            Fill(g,r,milk,17);Frame(g,r,over==op?accent:line,1.25f,17);
            Portrait(g,-index-1000,c.Id,v,R(r.X+28,r.Y+6,95,95),-.36);
            if(c.Pinned)Spark(g,r.Right-16,r.Top+16,8,C(0xf2a516));
            if(c.Trial){
                Fill(g,R(r.Right-35,r.Y+7,27,21),C(0xffe5cb),10);
                Label(g,"试",R(r.Right-35,r.Y+7,27,21),12,C(0x934524),true);
            }
            if(!match){
                Fill(g,R(r.X+8,r.Y+6,53,20),C(0xf9e9d5),10);
                Label(g,"不适用",R(r.X+8,r.Y+6,53,20),11,soft,true);
            }
            Label(g,c.Name,R(r.X+7,r.Y+102,137,28),15,ink,true);
            Zone(r,op);
        }
        if(bodies.Count>0)Pagination(g,pickPage,(bodies.Count+17)/18,653,540);
        else{
            if(session!=null){
                Label(g,query!=""?"已收集的伙伴里没有匹配项。":pickFilter==2?"还没有符合条件的星标伙伴。":"暂时没有可选的已收集伙伴。",R(176,334,728,50),18,ink,true);
                Button(g,R(436,412,208,42),query!=""?"去图鉴搜索":pickFilter==2?"查看已收集":"去卡包图鉴看看",query!=""?"tab2":pickFilter==2?"pickFilter1":"tab2");
                return;
            }
            bool trial=matchOnly&&pickFilter!=3&&query.Length==0;
            Label(g,query!=""?"没有匹配的伙伴，可以换个词试试。":trial?"这里还没有适用的伙伴，可以去看看未收集的。":
                pickFilter==2?"还没有星标伙伴。收集后点「加星标」就能留在这里。":
                pickFilter==3?matchOnly?"未收集的伙伴里没有适用的了。":"小伙伴都集齐了！":"先去拆包，认识更多伙伴吧。",R(176,334,728,50),18,ink,true);
            Button(g,R(436,412,208,42),query!=""?"清空搜索":trial?"试穿未收集伙伴":"查看可用伙伴",query!=""?"emptySearch":trial?"pickFilter3":"pickFilter0");
        }
    }
}
#endif
