#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Collections.Generic;

internal sealed partial class CardRoom
{
    readonly List<CardSeries.Entry> needed=new List<CardSeries.Entry>(7);
    void ShowNeeds(){
        needed.Clear();
        if(target.Trial){
            var e=book.Entries.Find(t=>t.Plate==target.Plate);
            if(e!=null)needed.Add(e);
        }
        foreach(var kind in Rewards.Slots){
            int n=Rewards.Wearing(draft,kind);
            if(n==0||n==Rewards.Wearing(baseLook,kind)||book.Unlocked(kind,n))continue;
            var e=book.Extra(kind,n);
            if(e!=null)needed.Add(e);
        }
        if(needed.Count>0){checkingLook=true;ClearImages();}
        else Notify("当前缺少相应的伙伴包，请恢复资源后再试。");
    }
    bool NeedsAction(string action){
        if(action=="shelfBack"){checkingLook=false;ClearImages();return true;}
        if(action=="dropWish"){
            book.Want(null);Sound(CardCue.Switch);
            return true;
        }
        if(action.StartsWith("wantNo")){
            int index;
            if(!int.TryParse(action.Substring(6),out index)||index<0||index>=needed.Count)return true;
            var e=needed[index];
            if(book.Wish==e)return true;
            book.Want(e.Plate);
            if(!e.Global&&!book.Pending)series=e.Series;
            Sound(CardCue.Star);return true;
        }
        if(action=="apply"||action=="prev"||action=="more")return true;
        return false;
    }
    void NeedsView(Graphics g){
        Label(g,"还差 "+needed.Count+" 张",R(427,91,189,54),25,ink,true,-1);
        Label(g,"点卡片许愿，每次保留一个",R(600,103,252,38),14,soft,false,-1);
        Button(g,R(875,101,160,38),"返回我的搭配","shelfBack",false,15);
        var wish=book.Wish;
        for(int i=0;i<needed.Count;i++){
            var e=needed[i];
            string op="wantNo"+i;
            bool selectedWish=wish==e;
            bool large=needed.Count<4;
            float sc=large?.745f:.56f,w=240*sc,h=336*sc;
            int row=i/4,num=Math.Min(4,needed.Count-4*row);
            float x=733-w/2+((i%4)-(num-1)/2f)*(w+19);
            float y=(large?225:160+212*row)-(over==op&&!reduce?4:0);
            var s=g.Save();
            g.TranslateTransform(x,y);g.ScaleTransform(sc,sc);
            Drop(g,R(1,1,238,334),18,2);
            Front(g,e.Sample(),false);g.Restore(s);
            if(selectedWish||over==op)Frame(g,R(x-4,y-4,w+8,h+8),accent,selectedWish?3:1.5f,15);
            if(selectedWish){
                var tag=R(x+w/2-35,y+h-15,70,25);
                Fill(g,tag,accent,13);
                Label(g,"我的心愿",tag,13,milk,true);
            }
            Zone(R(x-3,y-3,w+6,h+9),op);
        }
        bool ownWish=wish!=null&&needed.Contains(wish);
        string msg=wish==null?"选最想要的那张，下一次有机会时会优先给你。":
            ownWish?"已许愿「"+wish.Title+"」，点另一张可更换。":"当前心愿「"+wish.Title+"」，点上方卡片可更换。";
        string tip=!book.WelcomeDone?"第一包是体验包，常规开包时心愿生效。":
            book.Pending?"手上还有一包没收好，之后开新包时心愿生效。":wish==null?"心愿不会改变品质概率。":
            wish.Global?"下次抽到"+Rewards.Grades[wish.Edition]+"通用奖励时优先获得。":
            "下一包「"+book.Sets[wish.Series].Name+"」常规包里就有它。";
        Label(g,msg,R(426,587,396,33),15,ink,true,-1);
        Label(g,tip,R(426,624,394,32),14,soft,false,-1);
        if(wish!=null)Button(g,R(823,603,98,43),"取消心愿","dropWish",false,14);
        Button(g,R(wish==null?842:930,600,wish==null?193:105,48),book.Pending?"继续开包":"去拆卡包","gotoPack",true,16);
    }
}
#endif
