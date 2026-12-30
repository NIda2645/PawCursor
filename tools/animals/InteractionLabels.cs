// Shortcuts and action cards share one label so the panel describes the
// same motion the desktop will actually perform.
sealed partial class StudioWindow
{
    int PartnerShortcut(int slot){
        if(family!=0)return slot==2?(Selection.Group?4:3):slot;
        var a=AnimalBook.Get(Selection.Id);
        if(a!=null&&a.Gait==GaitType.Pear)return slot==0?1:slot==1?3:8;
        if(slot<2)return slot;
        return Effects.Voice(Selection.Id)=="cat"?12:3;
    }
    string PartnerAction(int key){
#if PAW_CARD_LAB
        string custom=ModelActionName(key);if(custom!=null)return custom;
#endif
        return PartnerTitles.Action(Selection.Id,key,current.Lang);
    }
}
