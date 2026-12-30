#if PAW_CARD_LAB
using System;

// The first print stays finishable in 60 full days, including when the
// catalogue grows. Reserve a slot only when another duplicate would make
// this pace impossible. Extra designs never enlarge the first-print budget.
internal sealed class CardPace
{
    readonly int[] missing;
    internal readonly int PacksLeft,Themed,Shared,GeneralSlots,BaseSlots;
    internal readonly bool ThemeDue;
    internal bool NeedsTheme(int k){return ThemeDue&&missing[k]>0;}
    internal bool Selectable(int k){return !ThemeDue||missing[k]>0;}
    internal int Resolve(int k){
        if(Selectable(k))return k;
        int next=0;
        for(int j=1;j<missing.Length;j++)if(missing[j]>missing[next])next=j;
        return next;
    }
    internal int Cycle(int k,int step){
        for(int n=1;n<=missing.Length;n++){
            int i=(k+n*step+missing.Length)%missing.Length;
            if(Selectable(i))return i;
        }
        return k;
    }
    // Every remaining pack can cover one initial shared card and, before
    // the last 100 packs, a second. This bound drops by at most two per pack.
    internal static int Allowance(int remaining){return remaining+Math.Max(0,remaining-100);}
    internal static int Reserved(int missingCards,int left){
        return Math.Max(0,Math.Min(2,missingCards-Allowance(Math.Max(0,left-1))));
    }
    internal CardPace(CardBook b){
        missing=new int[b.Sets.Length];
        PacksLeft=Math.Max(0,CompanionPacks.Goal-b.CompletedPacks);
        bool incomplete=b.Pending&&!b.Complete;
        foreach(var e in b.Entries){
            if(!CardVolumes.Original(e.Plate)||b.Known.Contains(e.Plate))continue;
            if(e.Global)Shared++;
            else{Themed++;missing[e.Series]++;}
        }
        if(!b.WelcomeDone||incomplete)return;
        ThemeDue=Themed>0&&Themed>=PacksLeft;
        BaseSlots=Reserved(Shared,PacksLeft);
        GeneralSlots=BaseSlots>0?BaseSlots:b.DrySharedPacks==CardBook.FreshInterval-1&&b.RemainingShared>0?1:0;
    }
}
#endif
