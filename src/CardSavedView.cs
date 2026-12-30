#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Collections.Generic;
using System.Drawing.Drawing2D;

internal sealed partial class CardRoom
{
    sealed class SavedTile
    {
        internal CardSavedLooks.Recipe Item;
        internal PetCard Partner;
        internal PetLook Look;
        internal int Missing,First;
        internal bool Valid;
    }
    readonly CardSavedLooks savedLooks;
    readonly SavedTile[] savedTiles=new SavedTile[6];
    int savedPage,savedIndex=-2,browsedLook=-1,removeLook=-1;
    bool onShelf,checkingLook;
    int savedPrize=-1;
    bool prizeComplete;
    // A recipe may have been saved in a previous session. Suggest it at
    // the end of a pack without swapping the active try-on or auto-applying.
    void SuggestRecipe(){
        savedPrize=-1;prizeComplete=false;
        if(!book.Complete)return;
        int fewest=int.MaxValue;
        for(int j=0;j<savedLooks.Items.Count;j++){
            var recipe=savedLooks.Items[j];bool relevant=false;
            for(int i=0;i<5&&!relevant;i++){
                var c=book.Current(i);
                if(!c.First)continue;
                if(c.IsMount&&recipe.Number==0&&recipe.Plate==c.Plate)relevant=true;
                if(c.IsItem){
                    int k=Array.IndexOf(Rewards.Slots,c.Kind);
                    if(k>=0&&recipe.Pieces[k]==c.Style)relevant=true;
                }
            }
            if(!relevant)continue;
            PetCard actor;PetLook outfit;int missing,first;
            if(!recipe.Fit(book,out actor,out outfit,out missing,out first)||missing>=fewest)continue;
            savedPrize=j;fewest=missing;
            if(missing==0){prizeComplete=true;break;}
        }
    }
    int SavedIndex {
        get{
            if(savedIndex< -1)savedIndex=savedLooks.Locate(book,target,draft);
            return savedIndex;
        }
    }
    // Legacy try-ons remain on disk, and automatically reappear when
    // collected. A visible row is not necessarily the same disk index.
    readonly List<int> shelfRows=new List<int>();
    void IndexShelf(){
        shelfRows.Clear();
        for(int i=0;i<savedLooks.Items.Count;i++){
            if(session!=null){
                PetCard actor;PetLook look;int missing,first;
                if(!savedLooks.Items[i].Fit(book,out actor,out look,out missing,out first)||missing>0)continue;
                if(actor.Number<0&&!book.Known.Contains(actor.Plate)&&StudioSession.Identity(actor)!=session.Active.Key)continue;
            }
            shelfRows.Add(i);
        }
    }
    void OpenShelf(int index){
        styling=false;onShelf=true;IndexShelf();browsedLook=shelfRows.IndexOf(index);
        RefreshShelf(browsedLook<0?0:browsedLook/6);
    }
    void RefreshShelf(int page){
        ClearImages();removeLook=-1;checkingLook=false;
        savedPage=Math.Max(0,Math.Min(page,(shelfRows.Count-1)/6));
        for(int i=0;i<savedTiles.Length;i++){
            int index=savedPage*6+i;
            if(index>=shelfRows.Count){savedTiles[i]=null;continue;}
            var tile=new SavedTile{Item=savedLooks.Items[shelfRows[index]]};
            tile.Valid=tile.Item.Fit(book,out tile.Partner,out tile.Look,out tile.Missing,out tile.First);
            savedTiles[i]=tile;
        }
    }
    void CloseShelf(){
        onShelf=checkingLook=false;browsedLook=removeLook=-1;
        Array.Clear(savedTiles,0,savedTiles.Length);
        ListSlots();ClearImages();
    }
    SavedTile Browsed(){
        int pos=browsedLook-savedPage*6;
        return pos>=0&&pos<6?savedTiles[pos]:null;
    }
    void SelectLook(int position){
        if(position<0||position>=savedTiles.Length||savedTiles[position]==null)return;
        var tile=savedTiles[position];
        browsedLook=savedPage*6+position;removeLook=-1;
        if(!tile.Valid)return;
        LoadTarget(tile.Partner);
        draft=tile.Look;
        slot=Math.Max(0,tile.First);
        onlyOwned=false;focusReward=Rewards.Wearing(draft,Slot);
        ListSlots();
        slotPage=Math.Max(0,choices.FindIndex(e=>e.Style==focusReward)/8);
        Sound(CardCue.Switch);
    }
    bool ShelfCommand(string action){
        if(picker)return false;
        if(action=="myLooks"){OpenShelf(SavedIndex);return true;}
        if(action=="keep"){
            if(savedLooks.Unavailable){OpenShelf(-1);return true;}
            if(SavedIndex>=0){OpenShelf(SavedIndex);return true;}
            savedLooks.Keep(book,target,draft);
            if(onShelf)OpenShelf(0);
            Sound(CardCue.Star);
            Notify(Ready?"存进「我的搭配」了，随时能换回来。":"试穿已存进「我的搭配」，收齐后就能带到桌面。");
            return true;
        }
        if(!onShelf)return false;
        if(action=="toWardrobe"){CloseShelf();return true;}
        if(action=="needList"&&Browsed()!=null&&Browsed().Valid&&!Ready){
            ShowNeeds();return true;
        }
        if(checkingLook&&NeedsAction(action))return true;
        if(action=="prev"||action=="more"){
            RefreshShelf(savedPage+(action=="prev"?-1:1));return true;
        }
        if(action.StartsWith("savedNo")){
            int position;
            if(int.TryParse(action.Substring(7),out position))SelectLook(position);
            return true;
        }
        if(action=="forget"||action=="confirmForget"||action=="cancelForget"){
            if(action=="cancelForget"){removeLook=-1;return true;}
            if(Browsed()==null)return true;
            if(action=="forget"){removeLook=browsedLook;return true;}
            if(removeLook==browsedLook){
                savedLooks.Remove(shelfRows[removeLook]);IndexShelf();
                browsedLook=shelfRows.IndexOf(savedLooks.Locate(book,target,draft));
                RefreshShelf(savedPage);
                Sound(CardCue.Switch);
            }
            return true;
        }
        // Choosing a recipe previews it. Applying, dismantling or switching
        // companions still follows the ordinary wardrobe permission checks.
        if(action=="walk"||action=="replay"||action=="angle")return false;
        if(action=="apply"&&(removeLook>=0||Browsed()==null||!Browsed().Valid||!Ready))return true;
        if(action=="gotoPack"&&!book.Pending&&book.Wish!=null&&!book.Wish.Global)series=book.Wish.Series;
        CloseShelf();
        return false;
    }
    void KeepButton(Graphics g){
        bool kept=SavedIndex>=0;
        var r=R(53,612,93,40);
        Fill(g,r,over=="keep"?C(0xffdbab):C(0xffedd9),20);
        if(kept){
            Stroke(g,accent,2.1f,P(67,632),P(71,636),P(78,628));
        }else Spark(g,69,632,7,accent);
        Label(g,kept?"已存好":"存下这套",R(kept?80:77,612,kept?55:62,40),13,C(0x9d401d),true);
        Zone(r,"keep");
    }
    void DrawSavedTile(Graphics g,SavedTile tile,int index){
        float x=427+index%3*208,y=152+index/3*196;
        int pos=savedPage*6+index;
        var r=R(x,y,192,184);
        string op="savedNo"+index;
        bool active=pos==browsedLook;
        Fill(g,r,milk,17);
        Frame(g,r,active?accent:over==op?C(0xfaaf76):line,active?2.6f:1.2f,17);
        var canvas=R(x+6,y+6,180,123);
        var state=g.Save();
        using(var path=Round(canvas,13))g.SetClip(path,CombineMode.Intersect);
        var v=tile.Look;
        if(tile.Valid){
            var c=tile.Partner;
            var medium=CardTracks.Wake(c.Id,v.Buddy,v.Myth,null);
            int tier=Math.Min(5,c.Edition);bool night=v.CardTrail!=0||v.CardAura!=0;
            if(medium==CardWake.Water)WaterScene(g,canvas,night,0,c.Seed);
            else{
                Shade(g,canvas,night?C(0x34365a):sky[tier],night?C(0x815f9d):C(0xffe5c0),70,12);
                for(int j=0;j<6;j++)Spark(g,x+21+(j*73+pos*31)%155,y+25+j*13,2+j%3,A(milk,178));
                Oval(g,A(milk,80),x+49,y+151,132,56);
                if(medium==CardWake.Ground)Oval(g,A(C(0x423548),43),x+96,y+110,43,5);
            }
            Portrait(g,6900+index,c.Id,v,R(x+39,y+7,113,113),v.Buddy>100?-.76:-.39);
            if(v.CardTrail>0)
                CardTracks.Preview(g,R(x+6,y+96,177,33),v.CardTrail,now-entered,reduce||over!=op,c.Id,v);
        }else{
            Fill(g,canvas,C(0xf2ece0),13);
            Paw(g,x+96,y+71,57,A(soft,112),-15);
        }
        g.Restore(state);
        string tag=!tile.Valid?"暂不可用":tile.Missing==0?"已集齐":"差 "+tile.Missing+" 张";
        float tagWidth=!tile.Valid?67:tile.Missing==0?54:58;
        Fill(g,R(x+11,y+11,tagWidth,21),A(ink,193),11);
        Label(g,tag,R(x+11,y+11,tagWidth,21),12,milk,true);
        if(active&&tile.Valid){
            Oval(g,accent,x+168,y+23,11,11);
            Stroke(g,milk,2,P(x+163,y+23),P(x+167,y+27),P(x+173,y+19));
        }
        Label(g,tile.Valid?tile.Partner.Name:tile.Item.Title,R(x+5,y+131,182,25),15,active?accent:ink,true);
        string caption="";
        if(tile.Valid){
            for(int i=0;i<Rewards.Slots.Length;i++){
                int n=tile.Item.Pieces[i];
                if(n==0)continue;
                var part=Rewards.Label(Rewards.Slots[i],n);
                if(caption.Length>0){caption+=" · "+part;break;}
                caption=part;
            }
            if(caption=="")caption="原本的样子";
        }else caption="待恢复";
        Label(g,caption,R(x+6,y+156,180,21),12,soft);
        Zone(r,op);
    }
    void ShowShelf(Graphics g){
        if(checkingLook){NeedsView(g);return;}
        int count=shelfRows.Count;
        Label(g,"我的搭配",R(427,91,153,54),26,ink,true,-1);
        Label(g,count+" 套",R(570,103,101,38),15,soft,false,-1);
        Button(g,R(889,101,147,38),"返回搭配室","toWardrobe",false,15);
        if(count==0){
            bool unavailable=savedLooks.Unavailable;
            Paw(g,733,296,84,A(accent,74),-14);
            Label(g,unavailable?"暂时读不到之前存下的搭配":"有喜欢的搭配就存下来",R(437,365,591,45),23,ink,true);
            Label(g,unavailable?"原文件已保留，卡册和桌面伙伴不受影响。":session!=null?"存下喜欢的搭配，下次打开可以接着穿。":"试穿也能存。下次打开，还可以接着搭。",R(440,414,586,36),16,soft);
            Button(g,R(626,475,215,47),unavailable?"返回搭配室":"存下左边这套",unavailable?"toWardrobe":"keep",true);
            return;
        }
        for(int i=0;i<savedTiles.Length;i++)if(savedTiles[i]!=null)DrawSavedTile(g,savedTiles[i],i);
        if(count>6)Pagination(g,savedPage,(count+5)/6,546,733);
        var viewed=Browsed();
        if(removeLook>=0&&viewed!=null){
            Label(g,"只从这里移除，卡片和桌面搭配会保留。",R(427,611,350,47),15,ink,true,-1);
            Button(g,R(788,611,101,46),"取消","cancelForget",false,15);
            Button(g,R(898,611,137,46),"确认移除","confirmForget",true,15);
            return;
        }
        if(viewed!=null)Button(g,R(427,614,79,42),"移除","forget",false,14);
        if(viewed!=null&&!viewed.Valid){
            Label(g,"找不到对应的伙伴或装扮，恢复原来的伙伴包后再试。",R(526,611,500,46),15,deep[3],true,-1);
            return;
        }
        bool ready=Ready;
        string note=viewed==null?"点一套在左侧试穿，桌面不会改变。":ready?"已经集齐，随时可以换上。":"还差 "+viewed.Missing+" 张，挑一张许愿吧。";
        Label(g,note,R(viewed==null?430:519,613,viewed==null?310:258,45),14,soft,true,-1);
        if(viewed!=null){
            if(ready)Button(g,R(777,611,113,46),"继续搭配","toWardrobe",false,14);
            Button(g,R(ready?899:799,609,ready?136:236,50),ready?session!=null?"带回预览":"带到桌面":"查看缺少的卡",ready?"apply":"needList",true,16);
        }
    }
}
#endif
