#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;
using Pocket;

// The numeric kinds and item numbers are persisted. Append new values only.
// A card's content decides the tier. Never roll a finish over an existing skin.
internal enum RewardKind { Pet, Coat, Head, Neck, Trail, Aura, Trick, Myth, Figure, Home, Tide }
internal static class Rewards
{
    internal static readonly string[] Grades={"普通","稀有","史诗","传说","神话","典藏"};
    internal static readonly string[] Types={"伙伴","花色","头饰","颈饰","足迹","特效","动作","神兽","经典伙伴","新伙伴","新伙伴"};
    internal static readonly RewardKind[] Slots={RewardKind.Head,RewardKind.Neck,RewardKind.Coat,RewardKind.Trail,RewardKind.Aura,RewardKind.Trick};
    internal static readonly string[] Categories={"全部","伙伴","花色","穿戴","足迹","特效","动作","神兽","新伙伴"};
    internal static int Category(RewardKind kind){
        switch(kind){
            case RewardKind.Coat:return 2;
            case RewardKind.Head:case RewardKind.Neck:return 3;
            case RewardKind.Trail:return 4;
            case RewardKind.Aura:return 5;
            case RewardKind.Trick:return 6;
            case RewardKind.Myth:return 7;
            case RewardKind.Home:case RewardKind.Tide:return 8;
            default:return 1;
        }
    }
    internal static bool NewFriend(RewardKind kind){return kind==RewardKind.Home||kind==RewardKind.Tide;}
    internal static bool Item(RewardKind kind){return kind>=RewardKind.Coat&&kind<=RewardKind.Trick;}
    internal static bool General(RewardKind kind){return kind!=RewardKind.Pet&&kind!=RewardKind.Figure;}
    internal static int BaseId(RewardKind kind,int v){
        if(kind==RewardKind.Home)return CardHome.BaseId(v);
        if(kind==RewardKind.Tide)return CardTide.BaseId(v);
        if(kind==RewardKind.Myth)return CardMyths.BaseId(v);
        return -1;
    }
    internal static string StockKey(int id){return PawCatalog.KeyFor(id)??("#"+id.ToString(CultureInfo.InvariantCulture));}
    internal static int ResolveKey(string key){
        int n;
        if(key.StartsWith("#",StringComparison.Ordinal))
            return int.TryParse(key.Substring(1),out n)&&n>=0&&n<PawCatalog.BuiltInCount?n:-1;
        return PawCatalog.IdFor(key);
    }
    internal static string Key(RewardKind kind){return "@"+kind.ToString().ToLowerInvariant();}
    internal static string Label(RewardKind kind,int v){
        switch(kind){
            case RewardKind.Figure:return Shelf.Names[v];
            case RewardKind.Myth:return CardMyths.Name(v);
            case RewardKind.Home:return CardHome.Name(v);
            case RewardKind.Tide:return CardTide.Name(v);
            case RewardKind.Coat:return v>=101?PartnerTitles.Print(v-100,0):CardSkins.Name(v);
            case RewardKind.Head:case RewardKind.Neck:
                if(v>=101&&v<=104)return kind==RewardKind.Head?new[]{"嫩叶","贝雷帽","针织帽","丝带结"}[v-101]:
                    new[]{"围巾","小铃铛","蝴蝶结","三角巾"}[v-101];
                return CardWear.Name(kind==RewardKind.Head,v);
            case RewardKind.Trail:return CardTracks.Name(v);
            case RewardKind.Aura:return CardFlairs.Name(v);
            case RewardKind.Trick:return CardGestures.Name(v);
            default:return "";
        }
    }
    internal static string Detail(RewardKind kind,int v){
        switch(kind){
            case RewardKind.Myth:return CardMyths.Description(v);
            case RewardKind.Home:return CardHome.Description(v);
            case RewardKind.Tide:return CardTide.Description(v);
            case RewardKind.Coat:return v>=101?"经典花纹，换下后恢复伙伴原本的花色。":CardSkins.Description(v);
            case RewardKind.Head:case RewardKind.Neck:
                if(v>=101)return "来自控制台的经典配饰，随时可以换下。";
                return CardWear.Description(kind==RewardKind.Head,v);
            case RewardKind.Trail:return CardTracks.Description(v);
            case RewardKind.Aura:return CardFlairs.Description(v);
            case RewardKind.Trick:return CardGestures.Description(v);
            default:return "";
        }
    }
    // Collection rarity is a property of a design, not of an individual
    // draw. Curated upgrades apply to existing copies and new ones alike.
    internal static int Rank(RewardKind kind,int v){
        switch(kind){
            case RewardKind.Coat:
                if(v==20||v==29)return 3;
                if(v==8||v==10||v==22)return 4;
                if(v==24||v==32)return 5;
                break;
            case RewardKind.Head:
                if(v==18||v==27||v==28)return 3;
                if(v==7||v==19||v==21||v==25)return 4;
                if(v==22||v==26)return 5;
                break;
            case RewardKind.Neck:
                if(v==21||v==26)return 3;
                if(v==22||v==23)return 4;
                if(v==19||v==31)return 5;
                break;
            case RewardKind.Trail:
                if(v==10||v==21)return 3;
                if(v==11||v==22||v==23||v==29)return 4;
                if(v==25)return 5;
                break;
            case RewardKind.Aura:
                if(v==15)return 3;
                if(v==9)return 4;
                if(v==10||v==11)return 5;
                break;
            case RewardKind.Trick:
                if(v==19)return 3;
                if(v==13)return 4;
                if(v==16)return 5;
                break;
            case RewardKind.Home:
                if(v==12||v==20||v==31)return 3;
                if(v==11||v==15||v==30)return 4;
                if(v==35)return 5;
                break;
            case RewardKind.Tide:
                if(v==2||v==9||v==16||v==17||v==25||v==37||v==39)return 3;
                if(v==6||v==12||v==29)return 4;
                if(v==10||v==22||v==40||v==42)return 5;
                break;
            case RewardKind.Myth:
                if(v==7||v==10||v==17)return 4;
                if(v==4)return 5;
                break;
        }
        return StorageRank(kind,v);
    }
    // Keep the original PC02 code on disk. This lets older builds read
    // both newly collected cards and renamed or pinned historical cards.
    internal static int StorageRank(RewardKind kind,int v){
        switch(kind){
            case RewardKind.Myth:return CardMyths.Tier(v);
            case RewardKind.Home:return CardHome.Tier(v);
            case RewardKind.Tide:return CardTide.Tier(v);
            case RewardKind.Coat:return v>=101?0:CardSkins.Tier(v);
            case RewardKind.Head:case RewardKind.Neck:return v>=101?0:CardWear.Tier(kind==RewardKind.Head,v);
            case RewardKind.Trail:return CardTracks.Tier(v);
            case RewardKind.Aura:return CardFlairs.Tier(v);
            case RewardKind.Trick:return CardGestures.Tier(v);
            default:return 0;
        }
    }
    internal static int Count(RewardKind kind){
        switch(kind){
            case RewardKind.Myth:return CardMyths.Count;
            case RewardKind.Home:return CardHome.Count;
            case RewardKind.Tide:return CardTide.Count;
            case RewardKind.Coat:return CardSkins.Count;
            case RewardKind.Head:return CardWear.HeadCount;
            case RewardKind.Neck:return CardWear.NeckCount;
            case RewardKind.Trail:return CardTracks.Count;
            case RewardKind.Aura:return CardFlairs.Count;
            case RewardKind.Trick:return CardGestures.Count;
            default:return 0;
        }
    }
    internal static bool Valid(RewardKind kind,int n){
        if(kind==RewardKind.Figure)return n>=0 && n<Shelf.Count && !Shelf.IsExpression(n);
        if(kind==RewardKind.Pet)return n>=0 && n<=3;
        if(kind==RewardKind.Coat&&n>=101)return n<100+CoatPattern.Limit;
        if(kind==RewardKind.Head||kind==RewardKind.Neck)if(n>=101&&n<=104)return true;
        return n>=1&&n<=Count(kind);
    }
    internal static bool ValidLook(int id,PetLook v){
        if(id<0||id>=Cat.CoatCount)return false;
        if(v.Buddy!=0){
            int number=v.Buddy>100?v.Buddy-100:v.Buddy;
            var k=v.Buddy>100?RewardKind.Tide:RewardKind.Home;
            if(v.Myth!=0||!Valid(k,number)||BaseId(k,number)!=id)return false;
        }
        return v.CardHead<=CardWear.HeadCount && v.CardNeck<=CardWear.NeckCount && v.CardTrail<=CardTracks.Count &&
            (v.CardAura==0||Supports(RewardKind.Aura,v.CardAura,id,v.Myth)) &&
            (v.CardCoat==0||Supports(RewardKind.Coat,v.CardCoat,id,v)) &&
            (v.CardTrick==0||Supports(RewardKind.Trick,v.CardTrick,id,v)) &&
            (v.Myth==0 || v.Myth<=CardMyths.Count && CardMyths.BaseId(v.Myth)==id);
    }
    internal static bool Supports(RewardKind kind,int n,int id,PetLook look){
        if(kind==RewardKind.Trick&&n!=0)return CardGestures.Fits(n,id,look);
        if(look.Buddy!=0&&kind==RewardKind.Coat&&n>0)
            return look.Myth==0&&n<101&&CardSkins.Supports(n,id,look.Buddy);
        return Supports(kind,n,id,look.Myth);
    }
    internal static bool Supports(RewardKind kind,int n,int id,int myth){
        if(n==0)return true;
        if(id<0||id>=Cat.CoatCount||!Valid(kind,n))return false;
        if(kind==RewardKind.Coat)return myth==0 && (n>=101?Outfits.PrintAllowed(id,(PrintType)(n-100)):CardSkins.Supports(n,id));
        if(kind==RewardKind.Trick)return myth>=0&&myth<=CardMyths.Count&&
            CardGestures.Fits(n,id,myth==0?new PetLook():CardMyths.Look(myth));
        if(kind==RewardKind.Aura)return CardFlairs.Supports(n,id);
        if(kind==RewardKind.Head||kind==RewardKind.Neck)return CardWear.Supports(kind==RewardKind.Head,n,id);
        return true;
    }
    // Display models only. Dressing the user's selected partner still calls
    // Supports first. Resolve by species so a changed pack order is harmless.
    static readonly string[] actor={
        "","hamster","shiba","raccoon","chick","penguin","rabbit",
        "panda","squirrel","fox","","","lop","raccoon","shiba",
        "squirrel","rabbit","panda","fox","","penguin","","shiba","raccoon","fox"};
    static readonly string[] scene={
        "","","deer","rabbit","fox","hamster","chick","sheep","shiba","rabbit","",
        "penguin","owl","squirrel","duck","seal","fox","rabbit","jellyfish",
        "hermit","axolotl","jellyfish","shark","octopus","turtle"};
    [ThreadStatic] static int modelGeneration;
    [ThreadStatic] static int[] modelCache;
    static int SuggestedModel(RewardKind kind,int n){
        if(n<=0||n>=actor.Length||n>=scene.Length)return -1;
        if(modelCache==null||modelGeneration!=PawCatalog.Generation){
            modelCache=new int[actor.Length+scene.Length];modelGeneration=PawCatalog.Generation;
        }
        int key=kind==RewardKind.Trick?n:actor.Length+n;
        if(modelCache[key]==0)modelCache[key]=FindModel(kind,n)+2;
        return modelCache[key]-2;
    }
    static int FindModel(RewardKind kind,int n){
        var models=kind==RewardKind.Trick?actor:scene;
        if(n<=0||n>=models.Length)return -1;
        string name=models[n];
        if(name==""){
            if(kind==RewardKind.Aura)return n==1?0:Cat.Cameo;
            return n==19?10:n==10?0:Cat.RedPanda;
        }
        for(int i=AnimalBook.First;i<Cat.CoatCount;i++){
            var a=AnimalBook.Get(i);
            if(a!=null&&(a.Kind==name||(name=="hamster"&&a.Ham!=null)||
                (a.Guest!=GroveKind.None&&string.Equals(a.Guest.ToString(),name,StringComparison.OrdinalIgnoreCase))))return i;
        }
        return -1;
    }
    internal static int Host(RewardKind kind,int n){
        int buddy=HostBuddy(kind,n);
        if(buddy>100)return CardTide.BaseId(buddy-100);
        if(buddy>0)return CardHome.BaseId(buddy);
        if(kind==RewardKind.Trick||kind==RewardKind.Aura){
            int model=SuggestedModel(kind,n);
            if(model>=0&&Supports(kind,n,model,0))return model;
        }
        for(int i=0;i<Cat.CoatCount;i++)if(Supports(kind,n,i,0))return i;
        return -1;
    }
    internal static int HostBuddy(RewardKind kind,int n){
        return kind==RewardKind.Coat&&n>0&&n<=CardSkins.Count?CardSkins.HostBuddy(n):0;
    }
    internal static PetLook Model(RewardKind kind,int n,int id){
        int buddy=HostBuddy(kind,n);
        return buddy>100?CardTide.Look(buddy-100):buddy>0?CardHome.Look(buddy):PetLook.Original(id);
    }
    internal static int Wearing(PetLook v,RewardKind kind){
        switch(kind){
            case RewardKind.Head:return v.CardHead!=0?v.CardHead:v.Hat==HatType.None?0:100+(int)v.Hat;
            case RewardKind.Neck:return v.CardNeck!=0?v.CardNeck:v.Collar==CollarType.None?0:100+(int)v.Collar;
            case RewardKind.Coat:return v.CardCoat;
            case RewardKind.Trail:return v.CardTrail;
            case RewardKind.Aura:return v.CardAura;
            case RewardKind.Trick:return v.CardTrick;
            default:return 0;
        }
    }
    internal static void Wear(ref PetLook v,RewardKind kind,int n){
        if(n!=0&&!Valid(kind,n))throw new ArgumentOutOfRangeException("n");
        switch(kind){
            case RewardKind.Head:case RewardKind.Neck:
                bool head=kind==RewardKind.Head;
                if(head)v.Hat=HatType.None;else v.Collar=CollarType.None;
                CardWear.Apply(ref v,head,n>=101?0:n);
                if(n>=101){if(head)v.Hat=(HatType)(n-100);else v.Collar=(CollarType)(n-100);}
                break;
            case RewardKind.Coat:v.CardCoat=(byte)n;break;
            case RewardKind.Trail:v.CardTrail=(byte)n;break;
            case RewardKind.Aura:v.CardAura=(byte)n;break;
            case RewardKind.Trick:v.CardTrick=(byte)n;break;
        }
    }
}

internal sealed class PetCard
{
    internal int Number, Series, Seed, Edition, Style,Legacy;
    internal RewardKind Kind;
    internal string Key, Title, Outfit, Nick="";
    internal DateTime Found;
    internal bool Pinned, First;
    internal bool Trial {get{return Number==0;}}
    internal bool IsItem {get{return Rewards.Item(Kind);}}
    internal bool IsFigure {get{return Kind==RewardKind.Figure;}}
    internal bool Global {get{return Rewards.General(Kind);}}
    internal bool IsMount {get{return !IsFigure&&!IsItem;}}
    // Identity is assigned when the card is minted or loaded. Filtering
    // a large collection should not recreate a string for every copy.
    string plate;
    internal string Plate {get{return plate??(plate=Key+"/"+Style);}}
    internal int Id {
        get {
            if(Kind==RewardKind.Figure)return Style;
            if(Kind==RewardKind.Myth||Rewards.NewFriend(Kind))return Rewards.BaseId(Kind,Style);
            if(IsItem)return Rewards.Host(Kind,Style);
            return Rewards.ResolveKey(Key);
        }
    }
    internal int Family {get{return !IsFigure?Partner.Cat:Style>=25?Partner.Balls:Partner.Bubu;}}
    internal string Serial {get{return Trial?"图鉴预览":"PC "+Number.ToString("00000")+"  /  "+(Seed&65535).ToString("X4");}}
    internal string Name {get{return Nick.Length==0?Title:Nick;}}
    internal string Finish {get{return Rewards.Grades[Edition];}}
    internal string Category {get{return Rewards.Types[(int)Kind];}}
    internal string Story {get{return Rewards.Detail(Kind,Style);}}
    internal int Mood {get{return Seed%6;}}
    internal string Nature {get{return temper[Mood];}}
    static readonly string[] temper={"慢热","好奇","爱撒娇","小机灵","爱出神","胆子大"};
    internal bool Resolve(out PetLook look){
        look=new PetLook();int id=Id;
        if(IsItem){
            if(id<0||!Rewards.Valid(Kind,Style))return false;
            look=Rewards.Model(Kind,Style,id);
            if(!Rewards.Supports(Kind,Style,id,look))return false;
            Rewards.Wear(ref look,Kind,Style);
            return true;
        }
        if(IsFigure)return Rewards.Valid(Kind,Style);
        return id>=0 && PetLook.Read(id,Outfit,out look) && Rewards.ValidLook(id,look) &&
            (Kind==RewardKind.Myth?look.Myth==Style:look.Myth==0) &&
            look.Buddy==(Kind==RewardKind.Home?Style:Kind==RewardKind.Tide?100+Style:0);
    }
    internal PetCard Clothed(PetLook look){
        var copy=(PetCard)MemberwiseClone();copy.Outfit=look.Pack();return copy;
    }
    internal static PetCard Native(int id){
        return new PetCard{Number=-1,Kind=RewardKind.Pet,Outfit=Outfits.Saved[id].Pack(),Key=Rewards.StockKey(id),Title=Locale.Get(0).Coats[id]};
    }
}

internal sealed class CardSeries
{
    internal readonly string Name, Code, Line;
    internal readonly List<Entry> Pool=new List<Entry>();
    internal sealed class Entry
    {
        internal int Id,Style,Edition,Series;
        internal RewardKind Kind;
        internal string Key,Title;
        string plate;
        internal string Plate {get{return plate??(plate=Key+"/"+Style);}}
        internal bool Global {get{return Rewards.General(Kind);}}
        internal PetCard Make(int seed,int number,int source){
            PetLook v=new PetLook();
            if(Kind==RewardKind.Pet)v=Style==3?CardBook.Snow(seed):PetLook.Original(Id);
            if(Kind==RewardKind.Pet && (Style==1||Style==2))v=GroveCoat.Select(v,Style);
            if(Kind==RewardKind.Myth)v=CardMyths.Look(Style);
            if(Kind==RewardKind.Home)v=CardHome.Look(Style);
            if(Kind==RewardKind.Tide)v=CardTide.Look(Style);
            bool body=Kind==RewardKind.Pet||Rewards.NewFriend(Kind)||Kind==RewardKind.Myth;
            // Only the individual signature changes. A catalogue entry always
            // gives exactly the named native coat, not an arbitrary sticker.
            if(body)v.Mark=(byte)(1+seed%252);
            return new PetCard{Key=Key,Number=number,Series=source,Kind=Kind,Title=Title,Seed=seed,
                Edition=Edition,Style=Style,Found=DateTime.Today,Outfit=body?v.Pack():"-"};
        }
        internal PetCard Sample(){return Make(308+Style,0,Series);}
    }
    internal CardSeries(string name,string code,string line){Name=name;Code=code;Line=line;}
    internal Entry Find(int id,int style){return Pool.Find(e=>e.Id==id && e.Style==style);}
    internal Entry Cover(int k){
        var cover=Pool.Find(delegate(Entry e){
            if(k==3)return e.Kind==RewardKind.Figure&&e.Style==0;
            if(e.Kind!=RewardKind.Pet||e.Style!=0)return false;
            if(k==2){
                var animal=AnimalBook.Get(e.Id);
                return animal!=null&&animal.Guest==GroveKind.Seal;
            }
            return e.Id==(k==0?0:Cat.RedPanda);
        });
        return cover??(Pool.Count==0?null:Pool[0]);
    }
    void Add(int id,int style,string title){
        Pool.Add(new Entry{Id=id,Style=style,Title=title,Key=Rewards.StockKey(id)});
    }
    static Entry Reward(RewardKind kind,int value){
        return new Entry{Kind=kind,Style=value,Id=kind==RewardKind.Figure?value:Rewards.BaseId(kind,value),
            Key=Rewards.Key(kind),Edition=Rewards.Rank(kind,value),Title=Rewards.Label(kind,value)};
    }
    internal static List<Entry> Extras(){
        var list=new List<Entry>();
        var prints=new SortedSet<int>();
        for(int id=0;id<Cat.CoatCount;id++)foreach(var print in AnimalBook.Patterns(id))
            if(print!=PrintType.Natural)prints.Add((int)print);
        foreach(int code in prints)list.Add(Reward(RewardKind.Coat,100+code));
        foreach(var kind in Rewards.Slots){
            if(kind==RewardKind.Head||kind==RewardKind.Neck)
                for(int i=101;i<=104;i++)list.Add(Reward(kind,i));
            for(int i=1;i<=Rewards.Count(kind);i++)list.Add(Reward(kind,i));
        }
        foreach(var kind in new[]{RewardKind.Home,RewardKind.Tide,RewardKind.Myth})
            for(int i=1;i<=Rewards.Count(kind);i++)
                if(Rewards.BaseId(kind,i)>=0)list.Add(Reward(kind,i));
        return list;
    }
    internal static CardSeries[] Catalog(){
        var all=new[]{
            new CardSeries("屋檐下","AT HOME","猫咪、柴犬、兔子和小小室友"),
            new CardSeries("林间来信","WILD WOODS","林间、草原与牧场的伙伴"),
            new CardSeries("潮汐漫游","BLUE HOUR","从夜色里的池塘到浅海"),
            new CardSeries("口袋派对","POCKET PARTY","经典卜卜、五球与奶蛙")
        };
        var map=new GalleryMap(AnimalBook.Groups,false);
        foreach(var section in map.Sections)foreach(int slot in section.Slots){
            var family=map.Source[slot];
            foreach(int id in family.Presets){
                var spec=AnimalBook.Get(id);
                bool shore=section.Key==GalleryMap.Theme.Dusk||section.Key==GalleryMap.Theme.Tide||
                    spec!=null && (spec.Kind=="penguin"||spec.Kind=="duck");
                int k=family.Code=="milkfrog"?3:shore?2:section.Key==GalleryMap.Theme.Home?0:1;
                var pack=all[k];
                pack.Add(id,0,Locale.Get(0).Coats[id]);
                for(int v=1;v<=2;v++){
                    var alt=GroveCoat.Get(spec,v);
                    if(alt!=null)pack.Add(id,v,CardTags.AltTitle(spec,alt.Zh));
                }
                if(id==Cat.Cameo)pack.Add(id,3,"异瞳雪缅因");
            }
        }
        for(int n=0;n<Shelf.Count;n++)if(!Shelf.IsExpression(n))all[3].Pool.Add(Reward(RewardKind.Figure,n));
        for(int k=0;k<all.Length;k++)foreach(var e in all[k].Pool)e.Series=k;
        return all;
    }
}
#endif
