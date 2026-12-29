using System;
using System.Collections.Generic;
using Pocket;

// Only the gallery is reordered. Persisted ids, pack keys, breed order and
// the desktop selection all continue to refer to the original catalogue.
internal sealed class GalleryMap
{
    internal enum Theme { Home, Woods, Dusk, Farm, Savanna, Tide, Wilds, Extras }
    internal const int Columns=3, Capacity=Columns*3;
    internal sealed class Section
    {
        internal readonly Theme Key;
        internal readonly string Zh,En;
        internal readonly List<int> Slots=new List<int>();
        internal int First;
        internal int Pages{get{return (Slots.Count+Capacity-1)/Capacity;}}
        internal Section(Theme key,string zh,string en){Key=key;Zh=zh;En=en;}
    }

    internal readonly AnimalFamily[] Source;
    internal readonly bool Figures;
    internal readonly List<Section> Sections=new List<Section>();
    internal readonly List<Section> Pages=new List<Section>();
    readonly Dictionary<int,int> location=new Dictionary<int,int>();
    internal readonly int HomePets;
    internal readonly int Count;
    internal int PageOf(int slot){
        int page;
        return location.TryGetValue(slot,out page)?page:0;
    }
    internal int First(Theme key){
        foreach(var section in Sections)if(section.Key==key)return section.First;
        return -1;
    }
    internal GalleryMap(AnimalFamily[] source,bool figures){
        Source=source;Figures=figures;
        var remaining=new Dictionary<string,int>(StringComparer.Ordinal);
        for(int i=0;i<source.Length;i++)remaining.Add(source[i].Code,i);

        var home=Collect(remaining,Theme.Home,"家庭宠物","Pets",
            "cat","shiba","hamster","rabbit","mustelid","birds");
        HomePets=home.Slots.Count;
        Place(home,remaining,"milkfrog");
        if(figures){home.Slots.Add(-Partner.Bubu);home.Slots.Add(-Partner.Balls);}
        Collect(remaining,Theme.Woods,"林间偶遇","Woodlands",
            "grove.squirrel","grove.hedgehog","grove.owl","grove.panda","grove.koala","grove.deer",
            "panda","fox","raccoon");
        Collect(remaining,Theme.Dusk,"水边与夜色","At dusk",
            "grove.capybara","grove.otter","grove.axolotl","grove.turtle","grove.bat","grove.firefly",
            "frog","gecko");
        Collect(remaining,Theme.Farm,"牧场和河岸","Riverside farm",
            "grove.pig","grove.cow","grove.sheep","grove.beaver","grove.skunk","grove.woodpecker");
        Collect(remaining,Theme.Savanna,"草原与雨林","Tropics",
            "grove.lion","grove.tiger","grove.elephant","grove.giraffe","grove.monkey","grove.peacock");
        Collect(remaining,Theme.Tide,"潮汐和浅海","Shallows",
            "grove.seal","grove.shark","grove.octopus","grove.jellyfish","grove.hermit","grove.platypus");
        Collect(remaining,Theme.Wilds,"枝叶与旷野","Wildlands",
            "grove.pangolin","grove.sloth","grove.alpaca","grove.kangaroo","grove.chameleon","grove.mantis",
            "snake","insects");
        var extra=Collect(remaining,Theme.Extras,"更多伙伴","More friends");
        // Unrecognised packs stay visible, in stable catalogue order.
        for(int i=0;i<source.Length;i++)if(remaining.ContainsKey(source[i].Code))extra.Slots.Add(i);
        Sections.RemoveAll(delegate(Section s){return s.Slots.Count==0;});
        foreach(var s in Sections){
            s.First=Pages.Count;
            for(int j=0;j<s.Pages;j++)Pages.Add(s);
            for(int j=0;j<s.Slots.Count;j++)location.Add(s.Slots[j],s.First+j/Capacity);
        }
        Count=location.Count;
    }
    static void Place(Section section,Dictionary<string,int> remaining,string id){
        string key=id.StartsWith("grove.",StringComparison.Ordinal)?"pack."+id:id;
        int slot;
        if(remaining.TryGetValue(key,out slot)){
            section.Slots.Add(slot);
            remaining.Remove(key);
        }
    }
    Section Collect(Dictionary<string,int> remaining,Theme key,string zh,string en,params string[] codes){
        var section=new Section(key,zh,en);
        foreach(var id in codes)Place(section,remaining,id);
        Sections.Add(section);
        return section;
    }
}
