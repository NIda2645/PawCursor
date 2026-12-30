#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

partial class DesktopCat
{
    CardRoom cards=null;
    CardRoom CreateAlbum(CardBook book){
        CardCloset.Live.Reconcile(book);
        var room=new CardRoom(book,reducedMotion,levels[roster.Levels[roster.Active]],roster.Slots[Partner.Cat].Id,CardCloset.Live);
        room.SetHostSound(paused,roster.Muted);
        return room;
    }
    // The wardrobe is written before the handoff animation. Refuse a busy
    // desktop profile before changing the wardrobe or filing the open pack.
    static bool AvailableForChoice(string path){
        try{
            using(File.Open(path,FileMode.Open,FileAccess.Write,FileShare.None))return true;
        }catch(FileNotFoundException){return true;}
        catch(DirectoryNotFoundException){return true;}
        catch(IOException){return false;}
        catch(UnauthorizedAccessException){return false;}
    }
    bool PrepareAlbumOutfit(PetCard item,CardRoom room){
        if(!AvailableForChoice(PartnerFile)||!AvailableForChoice(config)){
            room.SelectionBlocked();return false;
        }
        return studio.WearCard(item,room);
    }
    void OpenCardBook(){
        if(shuttingDown||test)return;
        if(cards!=null){cards.Activate();return;}
        if(!studio.Visible)ToggleStudio();
        else if(studio.Lounge==null)PrepareHomePage();
        // The tray and the Studio shelf always address the same book. A
        // failed read must not open a second editor with a different view.
        if(studio.Lounge==null)return;
        studio.ResumeHome(true);studio.Activate();
    }
    void ChooseFromAlbum(PetCard item){
        var p=roster.Slots[item.Family];
        p.Id=item.Id;
        if(paused)TogglePause();
        SelectRole(p);
    }
}

internal sealed partial class CardRoom
{
    internal void SelectionBlocked(){
        Notify("桌面设置正被占用或只读。未更换伙伴，请稍后重试。");
    }
}

sealed partial class StudioWindow
{
    internal event Action RequestCards;
    internal event Action DressApplied;
    // A card can reuse the rig of a stock partner. Let the user compare
    // them without changing the saved choice until they press Apply.
    int viewStock=-1;
    bool CompareStock {get{return family==Partner.Cat&&looks!=null&&CardCloset.Overlay(Selection.Id,looks[Selection.Id]);}}
    bool ShowStock {get{return viewStock==Selection.Id&&CompareStock;}}
    internal PetLook PreviewOutfit(int id){
        PetLook value=(looks??Outfits.Saved)[id];
        return viewStock==id?value:CardCloset.Display(id,value);
    }
    string PreviewTitle(){
        return family==Partner.Cat&&(ShowStock||!CompareStock)?Loc.Coats[Selection.Id]:words.Name(Selection);
    }
    void CompareButton(Graphics g){
        Write(g,ShowStock?T("原版试穿","Original"):T("卡册搭配","Card outfit"),R(54,409,91,31),12.5f,muted);
        string label=ShowStock?T("预览卡册搭配","Preview card"):T("预览原版","Preview original");
        Btn(g,R(147,408,201,31),label+"  ·  "+(ShowStock?words.Name(Selection):Loc.Coats[Selection.Id]),"stockPreview",0,ShowStock,12);
    }
    bool ConfirmStock(){
        if(!ShowStock)return true;
        try{
            CardCloset.Live.Wear(PetCard.Native(Selection.Id),Book.Current.Kind==Partner.Cat&&Book.Current.Id==Selection.Id);
            viewStock=-1;
            if(DressApplied!=null)DressApplied();
            return true;
        }catch(Exception ex){
            if(!(ex is IOException||ex is UnauthorizedAccessException))throw;
            MessageBox.Show(this,T("未能保存搭配，原来的选择已保留。","Could not save this outfit."),T("伙伴卡册","Album"));
            return false;
        }
    }
    string ModelActionName(int key){
        if(family!=Partner.Cat||looks==null)return null;
        var v=PreviewOutfit(Selection.Id);
        if(v.Myth==0&&v.Buddy==0)return null;
        if(current.Lang<=1){
            string specific=v.Myth!=0?CardMyths.ActionName(v.Myth,key):v.Buddy>100?CardTide.ActionName(v.Buddy-100,key):CardHome.ActionName(v.Buddy,key);
            if(!string.IsNullOrEmpty(specific))return specific;
        }
        switch(key){
            case 0:return T("四处看看","Look around");
            case 1:return T("凑近瞧瞧","Peek closer");
            case 2:return T("向前一跃","Leap");
            case 3:return T("打声招呼","Greet");
            case 4:return T("向左轻拍","Tap left");
            case 5:return T("向右轻拍","Tap right");
            case 6:return T("连拍两下","Tap twice");
            case 7:return T("理理仪容","Groom");
            case 8:return T("拿手绝活","Play");
            case 9:return T("晕头转向","Dizzy");
            case 10:return T("打个盹","Nap");
            case 11:return T("睡醒舒展","Wake up");
            case 12:return T("连击三下","Triple tap");
            default:return null;
        }
    }
    internal bool WearCard(PetCard item,Form owner){
        PetLook outfit;
        if(item.Trial||item.IsItem||!item.Resolve(out outfit))return false;
        if(ChangedLooks()){
            MessageBox.Show(owner,"请先回控制台应用当前的搭配，再从卡册选择伙伴。未保存的搭配会保留。","先保存搭配");
            return false;
        }
        if(!item.IsFigure)CardCloset.Live.Wear(item,Book!=null&&Book.Current.Kind==Partner.Cat&&Book.Current.Id==item.Id);
        StartDress();
        return true;
    }
}

#endif
