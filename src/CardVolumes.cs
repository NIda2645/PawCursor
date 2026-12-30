#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Globalization;

// Frozen first print. Stable plate IDs let an old collection keep its
// achievement after a rename, reordered catalogue or new content drop.
// Do not extend this list for new cards. New IDs automatically go on the
// additional pages. No counter or migration is written to the save.
internal sealed class CardVolumes
{
    static readonly HashSet<string> original=FirstPrint();
    internal static int OriginalSize {get{return original.Count;}}
    internal static bool Original(string plate){return original.Contains(plate);}
    internal readonly int Initial,Added,AddedSize,Current;
    internal bool FirstComplete {get{return Initial==OriginalSize;}}
    internal bool Complete {get{return FirstComplete&&Added==AddedSize;}}
    internal string Caption {
        get{
            string first=FirstComplete?"初册已集齐":"初册  "+Initial+" / "+OriginalSize;
            if(AddedSize>0)return first+"    ·    新增  "+Added+" / "+AddedSize;
            return FirstComplete?"初册已集齐  ·  "+OriginalSize+" 款":"已收集  "+Initial+" / "+OriginalSize;
        }
    }
    internal CardVolumes(CardBook b){
        foreach(var plate in b.Known)if(Original(plate))Initial++;
        foreach(var entry in b.Entries){
            bool collected=b.Known.Contains(entry.Plate);
            if(collected)Current++;
            if(Original(entry.Plate))continue;
            AddedSize++;
            if(collected)Added++;
        }
    }
    static void Range(HashSet<string> keys,string name,int first,int last){
        for(int n=first;n<=last;n++)keys.Add(name+"/"+n.ToString(CultureInfo.InvariantCulture));
    }
    static HashSet<string> FirstPrint(){
        var set=new HashSet<string>(StringComparer.Ordinal);
        for(int i=0;i<=88;i++)set.Add("#"+i.ToString(CultureInfo.InvariantCulture)+"/0");
        set.Add("#13/3");
        foreach(var key in new[]{
            "squirrel-hazel","hedgehog-chestnut","owl-laurel","panda-bamboo",
            "koala-eucalyptus","deer-rowan","pig-peach","cow-sesame",
            "sheep-cloud","beaver-willow","skunk-foam","woodpecker-tock",
            "lion-malt","tiger-mangosteen","elephant-drizzle","giraffe-pudding",
            "monkey-cocoa","peacock-jade","pangolin-cone","sloth-moss",
            "alpaca-fudge","kangaroo-bean","chameleon-lime","mantis-bamboo",
            "capybara-yuzu","otter-brook","axolotl-peach","turtle-jade",
            "bat-twilight","firefly-glimmer","seal-snow","shark-surf",
            "octopus-mochi","jellyfish-moon","hermit-spiral","platypus-chestnut"
        })Range(set,"grove."+key,0,2);
        Range(set,"@figure",0,1);Range(set,"@figure",4,40);
        Range(set,"@coat",1,32);Range(set,"@coat",101,117);
        Range(set,"@head",1,34);Range(set,"@head",101,104);
        Range(set,"@neck",1,32);Range(set,"@neck",101,104);
        Range(set,"@trail",1,32);Range(set,"@aura",1,24);Range(set,"@trick",1,24);
        Range(set,"@home",1,42);Range(set,"@tide",1,42);Range(set,"@myth",1,36);
        return set;
    }
}
#endif
