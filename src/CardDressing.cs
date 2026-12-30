#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

internal sealed partial class CardRoom
{
    readonly int originId;
    PetCard target,modelCard;
    PetLook baseLook,draft,modelLook;
    int slot,slotPage,pickPage,focusReward;
    bool picker,onlyOwned,substitute,matchOnly;
    bool walking;
    int pickFilter;
    readonly List<PetCard> bodies=new List<PetCard>();
    readonly Dictionary<string,PetLook> drafts=new Dictionary<string,PetLook>();
    readonly List<CardSeries.Entry> choices=new List<CardSeries.Entry>();
    RewardKind Slot {get{return Rewards.Slots[slot];}}
    CardSeries.Entry OutfitWish(){
        int worn=Rewards.Wearing(draft,Slot);
        if(worn>0&&!book.Unlocked(Slot,worn)&&Rewards.Wearing(baseLook,Slot)!=worn)
            return book.Extras.Find(e=>e.Kind==Slot&&e.Style==worn);
        return target.Trial?book.Entries.Find(e=>e.Plate==target.Plate):null;
    }
    bool Ready {get{return target!=null&&target.Id>=0&&!target.Trial&&!target.IsFigure&&CanSave(target,draft);}}
    bool CanSave(PetCard partner,PetLook next){
        if(partner==null||partner.Trial||!partner.IsMount||partner.Id<0||!Rewards.ValidLook(partner.Id,next))return false;
        PetLook start;if(!partner.Resolve(out start))return false;
        foreach(var kind in Rewards.Slots){
            int value=Rewards.Wearing(next,kind);
            // A native accessory already worn by this pet needs no card.
            if(value!=Rewards.Wearing(start,kind)&&!book.Unlocked(kind,value))return false;
        }
        return true;
    }
    static string DraftId(PetCard p){return p.Number+"/"+p.Plate;}
    // A preview has no serial. Make its try-on follow the first copy
    // actually turned face up, even if the player switched pets in between.
    // Leave later copies and all stored originals independent.
    void AdoptTrialDraft(PetCard earned){
        if(!earned.First||!earned.IsMount)return;
        string oldKey="0/"+earned.Plate;
        bool active=target.Trial&&target.Plate==earned.Plate;
        PetLook trial,original;
        if(active)trial=draft;
        else if(!drafts.TryGetValue(oldKey,out trial))return;
        if(!earned.Resolve(out original))return;
        var fitted=original;
        foreach(var k in Rewards.Slots){
            int n=Rewards.Wearing(trial,k);
            if(n==0||Rewards.Supports(k,n,earned.Id,fitted))Rewards.Wear(ref fitted,k,n);
        }
        if(!Rewards.ValidLook(earned.Id,fitted))return;
        drafts.Remove(oldKey);drafts[DraftId(earned)]=fitted;
        if(active){target=earned;baseLook=original;draft=fitted;ResetFrame();}
    }
    bool CurrentFit(){
        if(!book.Complete)return false;
        for(int i=0;i<5;i++){
            var c=book.Current(i);
            if(c.First&&(c==target||c.IsItem&&c.Style==Rewards.Wearing(draft,c.Kind)))return true;
        }
        return false;
    }
    bool FreshFit(){return book.Complete&&(savedPrize>=0||CurrentFit());}
    string FreshFitTitle(){
        if(CurrentFit())return Ready?"看看新搭配":"继续刚才的搭配";
        return prizeComplete?"看看集齐的搭配":"看看存下的搭配";
    }
    void LoadTarget(PetCard partner,bool restoreDraft=true){
        if(target!=null)drafts[DraftId(target)]=draft;
        if(partner==null||!partner.IsMount||!partner.Resolve(out baseLook)){
            partner=PetCard.Native(0);partner.Resolve(out baseLook);
        }
        target=partner;
        if(!restoreDraft||!drafts.TryGetValue(DraftId(target),out draft))draft=closet.Outfit(partner);
        ResetFrame();angleChoice=0;slotPage=0;entered=now;focusReward=0;styleIndex=-1;walking=false;
    }
    void SetDetail(PetCard item){
        substitute=false;modelCard=item;modelLook=new PetLook();
        if(!item.IsItem){
            if(item.IsMount)modelLook=closet.Outfit(item);
            return;
        }
        // A one-click use in the collection always targets the actual
        // companion, never a different, unconfirmed model in a draft.
        if(session!=null&&session.Active.Who.IsMount&&!session.ShowingPair){
            modelCard=session.Active.Who;modelLook=session.Active.Look;
        }else{modelCard=closet.Current(book,originId);modelLook=closet.Outfit(modelCard);}
        if(!Rewards.Supports(item.Kind,item.Style,modelCard.Id,modelLook)){
            if(item.Id<0){modelCard=null;return;}
            substitute=true;
            if(session!=null){
                var other=session.HostFor(item,true);
                modelCard=other==null?null:other.Who;
                if(other==null)return;
                modelLook=other.Look;
            }else{
                int buddy=Rewards.HostBuddy(item.Kind,item.Style);
                modelCard=buddy==0?PetCard.Native(item.Id):ModelForCoat(item,buddy);
                if(modelCard==null)return;
                modelLook=closet.Outfit(modelCard);
            }
        }
        Rewards.Wear(ref modelLook,item.Kind,item.Style);
    }
    PetCard ModelForCoat(PetCard item,int buddy){
        // Prefer any compatible collected pet to a locked display model.
        var e=book.Extra(buddy>100?RewardKind.Tide:RewardKind.Home,buddy%100);
        if(e!=null){
            var own=book.Owned(e.Plate);if(own!=null)return own;
        }
        for(int i=book.Cards.Count-1;i>=0;i--){
            var c=book.Cards[i];PetLook v;
            if(book.Visible(i)&&Rewards.NewFriend(c.Kind)&&c.Resolve(out v)&&
                Rewards.Supports(item.Kind,item.Style,c.Id,v))return c;
        }
        return e==null?null:e.Sample();
    }
    void TryDetail(){
        if(selected==null||selected.IsFigure||modelCard==null||modelCard.Id<0)return;
        int at=Array.IndexOf(Rewards.Slots,selected.Kind);
        var next=modelCard;var outfit=modelLook;
        // The original catalogue remains available outside the album.
        // A player's own stock pet can wear earned items without drawing
        // a numbered duplicate of it first.
        if(selected.Trial&&selected.Kind==RewardKind.Pet&&selected.Style==0)
            next=PetCard.Native(selected.Id);
        if(selected.IsItem&&Rewards.Supports(selected.Kind,selected.Style,target.Id,draft)){
            next=target;outfit=draft;Rewards.Wear(ref outfit,selected.Kind,selected.Style);
        }
        StartPage(Dress);LoadTarget(next);
        if(at>=0)draft=outfit;
        slot=Math.Max(0,at);onlyOwned=false;focusReward=Rewards.Wearing(draft,Slot);
        ListSlots();slotPage=Math.Max(0,choices.FindIndex(e=>e.Style==focusReward)/8);
    }
    void ChooseDetail(){
        if(selected==null||selected.Trial)return;
        if(selected.IsFigure){Adopt(selected);return;}
        if(modelCard==null||modelCard.Id<0){Notify("请先恢复伙伴包，卡片会一直保留。");return;}
        if(!CanSave(modelCard,modelLook)){TryDetail();Notify("当前搭配含未收集的卡片，可继续试穿或换下。");return;}
        Adopt(modelCard.Clothed(modelLook));
    }
    void Adopt(PetCard c){
        if(c.Trial||c.IsItem||c.Id<0)return;
        if(session!=null){AdoptInStudio(c);return;}
        if(PrepareChoice!=null&&!PrepareChoice(c))return;
        // Wearing an item is already committed. If filing this pack fails,
        // all five cards remain revealed and it can be filed on next open.
        if(book.Complete){
            try{book.Collect();}
            catch(IOException){}catch(UnauthorizedAccessException){}
        }
        Choice=c;chosen=now;back=false;automatic=false;
        Sound(CardCue.Take);
    }
    void ListSlots(){
        choices.Clear();
        foreach(var e in book.Extras){
            if(e.Kind!=Slot||(session!=null||onlyOwned)&&!book.Known.Contains(e.Plate))continue;
            if(Rewards.Supports(Slot,e.Style,target.Id,draft))choices.Add(e);
        }
        choices.Sort(delegate(CardSeries.Entry a,CardSeries.Entry b){
            bool x=book.Known.Contains(a.Plate),y=book.Known.Contains(b.Plate);
            if(x!=y)return x?-1:1;
            if(a.Edition!=b.Edition)return b.Edition-a.Edition;
            return a.Style-b.Style;
        });
        slotPage=Math.Min(slotPage,Math.Max(0,(choices.Count-1)/8));
    }
    bool FitsPicked(PetCard c){
        PetLook v;
        return focusReward==0||c.Resolve(out v)&&Rewards.Supports(Slot,focusReward,c.Id,v);
    }
    void Picker(bool fromSearch=false){
        if(!fromSearch){query="";pickFilter=0;matchOnly=false;}
        if(session!=null&&pickFilter!=2)pickFilter=1;
        bodies.Clear();
        var used=new HashSet<int>();
        if(pickFilter==0&&originId>=0&&originId<Cat.CoatCount){
            bodies.Add(PetCard.Native(originId));used.Add(originId);
        }
        if(pickFilter==0&&used.Add(0))bodies.Add(PetCard.Native(0));
        // Pinned and named individuals are never merged with other
        // copies of the same species. Keep the compact default listing.
        var seen=new HashSet<string>();
        for(int i=book.Cards.Count-1;pickFilter!=3&&i>=0;i--){
            if(!book.Visible(i))continue;
            var c=book.Cards[i];
            if(!c.IsMount||c.Id<0||pickFilter==2&&!c.Pinned)continue;
            if(c.Pinned||c.Nick.Length>0){bodies.Add(c);continue;}
            if(pickFilter==0&&c.Kind==RewardKind.Pet&&c.Style==0)continue;
            if(seen.Add(c.Plate))bodies.Add(c);
        }
        if(pickFilter==0)foreach(var set in book.Sets)foreach(var e in set.Pool)
            if(e.Kind==RewardKind.Pet&&used.Add(e.Id))bodies.Add(PetCard.Native(e.Id));
        // Unowned companions are only offered in the trial tab. Their
        // wardrobe and wish survive preview, but adoption remains locked.
        if(pickFilter==3)foreach(var e in book.Entries){
            if(book.Known.Contains(e.Plate)||e.Kind==RewardKind.Pet&&e.Style==0||
                e.Kind==RewardKind.Figure||Rewards.Item(e.Kind))continue;
            bodies.Add(e.Sample());
        }
        bodies.RemoveAll(c=>!Named(c.Plate,c.Title,c.Nick)||matchOnly&&!FitsPicked(c));
        pickPage=0;picker=true;ClearImages();
    }
    void DressCommand(string op){
        if(ShelfCommand(op))return;
        if(picker){
            if(op=="fits"&&focusReward!=0){matchOnly=!matchOnly;Picker(true);return;}
            if(op.StartsWith("pickFilter")){
                pickFilter=op[10]-'0';Picker(true);return;
            }
            if(op=="prev"||op=="more"){
                pickPage=Math.Min((bodies.Count-1)/18,Math.Max(0,pickPage+(op=="prev"?-1:1)));ClearImages();
            }
            if(op=="cancelPick"){picker=false;query="";ClearImages();}
            if(op.StartsWith("body")){
                int index=pickPage*18+int.Parse(op.Substring(4));
                if(index>=bodies.Count)return;
                var next=bodies[index];int candidate=focusReward;
                int style=styling?styleIndex:-1;bool subset=partialStyle;
                LoadTarget(next);
                if(styling)IndexStyles();
                if(style>=0)PutStyle(style,subset);
                else if(candidate>0&&(session==null||book.Unlocked(Slot,candidate))&&Rewards.Supports(Slot,candidate,target.Id,draft)){
                    Rewards.Wear(ref draft,Slot,candidate);focusReward=candidate;
                }else if(candidate>0)Notify("新伙伴穿不了刚才那一件，已保留它自己的搭配。");
                picker=false;query="";ListSlots();ClearImages();if(style<0)Sound(CardCue.Switch);
            }
            return;
        }
        if(StyleCommand(op))return;
        if(op=="picker"){Picker();return;}
        if(op=="outfitWish"){
            var e=OutfitWish();if(e==null)return;
            bool remove=book.Wish==e;
            book.Want(remove?null:e.Plate);Sound(remove?CardCue.Switch:CardCue.Star);
            if(!remove&&!e.Global&&!book.Pending)series=e.Series;
            Notify(remove?"已取消心愿":"已许愿「"+e.Title+"」。"+(e.Global?
                "下次抽到"+Rewards.Grades[e.Edition]+"通用奖励时优先获得。":"下一包「"+book.Sets[e.Series].Name+"」常规包就有它。"));
            return;
        }
        if(op=="walk"&&slot<3&&!reduce){walking=!walking;ResetFrame();entered=now;Sound(CardCue.Switch);return;}
        if(op=="angle"){angleChoice=(angleChoice+1)%4;ResetFrame();Sound(CardCue.Switch);return;}
        if(op=="apply"){
            if(Ready)Adopt(target.Clothed(draft));
            else Notify("未收集的卡片只能试穿。可以换下它，或去拆包。");
            return;
        }
        if(op=="undo"){
            LoadTarget(target,false);Sound(CardCue.Switch);
        }
        if(op=="clear"){
            styleIndex=-1;
            draft=baseLook;
            foreach(var kind in Rewards.Slots)Rewards.Wear(ref draft,kind,0);
            focusReward=0;Sound(CardCue.Switch);
        }
        if(op=="stock"&&session==null){
            LoadTarget(PetCard.Native(target.Id),false);draft=baseLook;Sound(CardCue.Switch);
        }
        if(op=="owned"){onlyOwned=!onlyOwned;slotPage=0;}
        if(op=="prev"||op=="more")slotPage=Math.Max(0,slotPage+(op=="prev"?-1:1));
        if(op.StartsWith("slot")){
            slot=op[4]-'0';slotPage=0;focusReward=Rewards.Wearing(draft,Slot);
            if(slot>=3)walking=false;
        }
        if(op=="off"){
            styleIndex=-1;
            Rewards.Wear(ref draft,Slot,0);focusReward=0;Sound(CardCue.Switch);
        }
        if(op.StartsWith("wear")){
            int n=int.Parse(op.Substring(4));
            if(session!=null&&!book.Unlocked(Slot,n))return;
            if(!Rewards.Supports(Slot,n,target.Id,draft))return;
            styleIndex=-1;
            focusReward=Rewards.Wearing(draft,Slot)==n?0:n;
            Rewards.Wear(ref draft,Slot,focusReward);Sound(CardCue.Switch);
        }
        if(op=="gotoPack"){StartPage(Pack);return;}
        if(op=="replay"||op=="clear"||op=="stock"||op=="undo"||op=="off"||op.StartsWith("wear")||op.StartsWith("slot")){
            ResetFrame();entered=now;
        }
        ListSlots();
        if(op.StartsWith("slot")&&focusReward>0)slotPage=Math.Max(0,choices.FindIndex(e=>e.Style==focusReward)/8);
        ClearImages();
    }
}
#endif
