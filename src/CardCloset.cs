#if PAW_CARD_LAB
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;

// The wardrobe is a reversible layer. Never write a rolled skin or a
// myth's rig into the user's original editor slots. A pet number keeps
// its own combination, even when two cards share the same skeleton.
internal sealed class CardCloset
{
    sealed class Set
    {
        internal string Owner,Key,Base,Body,Title;
        internal bool Used;
        internal PetLook Template,Costume;
    }
    readonly string file;
    readonly Dictionary<string,Set> looks=new Dictionary<string,Set>();
    readonly Set[] selected=new Set[Outfits.Figure];
    string previousOwner;
    internal static CardCloset Live;
    internal readonly StudioPreferences StudioPrefs;
    internal static int TryingStock=-1;
    bool blocked,invalid,repairPending;
    internal bool Damaged {get{return blocked||invalid;}}
    static string Print(string text){return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));}
    static string Decode(string text){return Encoding.UTF8.GetString(Convert.FromBase64String(text));}
    static string Owner(PetCard c){
        return c.Number>0?"c"+c.Number.ToString(CultureInfo.InvariantCulture):"n"+c.Key;
    }
    internal CardCloset(string folder){
        if(folder==null)return;
        StudioPrefs=new StudioPreferences(folder);
        file=Path.Combine(folder,"closet.v2");
        Read();
    }
    void Read(){
        blocked=invalid=false;
        try{
            var lines=File.ReadAllLines(file);
            if(lines.Length==0 || !lines[0].StartsWith("D2|",StringComparison.Ordinal))throw new FormatException();
            string active=Decode(lines[0].Substring(3));
            for(int i=1;i<lines.Length;i++){
                var f=lines[i].Split('|');
                if(f.Length!=5&&f.Length!=6)throw new FormatException();
                var set=new Set{Owner=Decode(f[0]),Key=Decode(f[1]),Base=Decode(f[2]),Body=Decode(f[3]),Title=Decode(f[4])};
                set.Used=f.Length==5?set.Owner==active:f[5]=="1";
                if(f.Length==6&&f[5]=="2")previousOwner=set.Owner;
                looks[set.Owner]=set;
            }
            Refresh();
        }catch(FileNotFoundException){}
        catch(DirectoryNotFoundException){}
        catch(Exception e){
            if(!(e is FormatException||e is IOException||e is UnauthorizedAccessException))throw;
            invalid=e is FormatException;blocked=!invalid;
            previousOwner=null;looks.Clear();
        }
    }
    // A scanner can have the file open during launch. Retry at an explicit
    // album action, never while the desktop is drawing a frame.
    void BeforeChange(){
        if(blocked)Read();
        if(blocked)throw new IOException("暂时读不到上次的搭配，请稍后再试。");
    }
    static bool SameBody(PetLook a,PetLook b){
        return a.Myth==b.Myth&&a.Buddy==b.Buddy&&a.Mark==b.Mark&&a.Frost==b.Frost&&a.Variety==b.Variety;
    }
    static bool HasPieces(CardBook book,PetLook original,PetLook outfit){
        foreach(var kind in Rewards.Slots){
            int value=Rewards.Wearing(outfit,kind);
            if(value!=Rewards.Wearing(original,kind)&&!book.Unlocked(kind,value))return false;
        }
        return true;
    }
    // A recovered album can predate the most recent reveal or rename.
    // Check the two ways a stored look can reach the desktop, not every
    // historical outfit. Leave the body on file for a later reveal.
    internal void Reconcile(CardBook book){
        if(blocked)Read();
        if(Damaged)return;
        foreach(var item in looks.Values){
            int id=Rewards.ResolveKey(item.Key);
            PetLook outfit,original;
            // A companion or one of its patterns may be temporarily absent.
            if(id<0||!PetLook.Read(id,item.Body,out outfit)||!PetLook.Read(id,item.Base,out original))continue;
            // Migrate both active and shelved outfits. An exact former stock
            // template can be rebased; never rebase a custom edited template.
            bool implicitGear=PetLook.ImplicitGear(id);
            if(implicitGear&&(original.Hat!=HatType.None||original.Collar!=CollarType.None)){
                var preset=PetLook.Preset(id);
                if(original.Equals(preset)&&Outfits.Saved[id].Equals(PetLook.Original(id))){
                    original=Outfits.Saved[id];item.Base=original.Pack();repairPending=true;
                }
            }
            if(implicitGear&&outfit.Myth==0&&outfit.Buddy==0&&(outfit.Hat!=HatType.None||outfit.Collar!=CollarType.None)){
                var preset=PetLook.Preset(id);bool changed=false;
                // Explicitly unlocked items and custom native outfits survive.
                if(original.Hat==HatType.None&&outfit.Hat!=HatType.None&&outfit.Hat==preset.Hat&&outfit.CardHead==0&&
                   !book.Unlocked(RewardKind.Head,Rewards.Wearing(outfit,RewardKind.Head))){
                    outfit.Hat=HatType.None;changed=true;
                }
                if(original.Collar==CollarType.None&&outfit.Collar!=CollarType.None&&outfit.Collar==preset.Collar&&outfit.CardNeck==0&&
                   !book.Unlocked(RewardKind.Neck,Rewards.Wearing(outfit,RewardKind.Neck))){
                    outfit.Collar=CollarType.None;changed=true;
                }
                if(changed){item.Body=outfit.Pack();repairPending=true;}
            }
            if(!item.Used&&item.Owner!=previousOwner)continue;
            bool available=true;
            if(item.Owner.StartsWith("c",StringComparison.Ordinal)){
                int number;
                available=int.TryParse(item.Owner.Substring(1),NumberStyles.None,CultureInfo.InvariantCulture,out number)&&
                    number>0&&number<=book.Cards.Count&&book.Visible(number-1);
                if(available){
                    var card=book.Cards[number-1];
                    available=card.IsMount&&card.Id==id&&card.Resolve(out original)&&SameBody(outfit,original);
                    if(available&&item.Title!=card.Name){item.Title=card.Name;repairPending=true;}
                }
            }
            if(available&&HasPieces(book,original,outfit))continue;
            item.Used=false;
            if(item.Owner==previousOwner)previousOwner=null;
            repairPending=true;
        }
        if(!repairPending)return;
        Refresh();
        // Keep this session consistent even if a lock prevents writing the
        // correction. The next visit or explicit change will retry it.
        try{Persist(null,previousOwner,false);}
        catch(IOException){}catch(UnauthorizedAccessException){}
    }
    // A last-used outfit per rig allows tray "previous" and a restart to
    // return to the exact same individual without changing the stock roster.
    internal void Refresh(){
        Array.Clear(selected,0,selected.Length);
        foreach(Set item in looks.Values){
            if(!item.Used)continue;
            int id=Rewards.ResolveKey(item.Key);
            if(id<0||id>=selected.Length||!PetLook.Read(id,item.Body,out item.Costume)||
               !Rewards.ValidLook(id,item.Costume)||!PetLook.Read(id,item.Base,out item.Template))continue;
            selected[id]=item;
        }
    }
    Set Match(int id,PetLook original){
        if(id<0||id>=selected.Length)return null;
        var set=selected[id];
        return set!=null&&set.Template.Equals(original)?set:null;
    }
    internal static PetLook Display(int id,PetLook original){
        if(Outfits.Fitting!=null&&TryingStock==id)return original;
        var item=Live!=null?Live.Match(id,original):null;
        return item==null?original:item.Costume;
    }
    internal static bool Overlay(int id,PetLook original){
        var item=Live==null?null:Live.Match(id,original);
        return item!=null&&(item.Owner.StartsWith("c",StringComparison.Ordinal)||!item.Costume.Equals(original));
    }
    internal string NativeAlias(PetCard c){
        if(c==null||c.IsFigure||c.Number>=0)return "";
        Set s;
        if(!looks.TryGetValue(Owner(c),out s)||s.Title==c.Title||s.Title.Length>12)return "";
        return s.Title;
    }
    internal static string Name(Partner role,string fallback){
        if(Live==null)return fallback;
        if(role.Figure&&Live.StudioPrefs!=null){
            string name=Live.StudioPrefs.Alias(role.Id);
            return string.IsNullOrEmpty(name)?fallback:name;
        }
        if(role.Kind!=Partner.Cat)return fallback;
        var item=Live.Match(role.Id,Outfits.Saved[role.Id]);
        if(item==null||item.Title.Length==0)return fallback;
        return item.Owner.StartsWith("c",StringComparison.Ordinal)||item.Title!=Locale.Get(0).Coats[role.Id]?item.Title:fallback;
    }
    internal PetCard Current(CardBook book,int id){
        if(blocked)Reconcile(book);
        if(id<0||id>=Cat.CoatCount)id=0;
        var entry=Match(id,Outfits.Saved[id]);int serial;
        if(entry!=null&&entry.Owner.StartsWith("c",StringComparison.Ordinal)&&
            int.TryParse(entry.Owner.Substring(1),out serial)&&serial>0&&serial<=book.Cards.Count&&book.Visible(serial-1)){
            var c=book.Cards[serial-1];
            if(c.IsMount&&c.Id==id)return c;
        }
        return PetCard.Native(id);
    }
    internal PetLook Outfit(PetCard c){
        PetLook v;
        if(!c.IsMount||!c.Resolve(out v))return new PetLook();
        Set item;PetLook saved;
        if(looks.TryGetValue(Owner(c),out item)&&item.Key==Rewards.StockKey(c.Id)&&
           (c.Number>0||item.Base==v.Pack())&&PetLook.Read(c.Id,item.Body,out saved)&&
           SameBody(saved,v)&&Rewards.ValidLook(c.Id,saved))return saved;
        return v;
    }
    // The stock roster compares rig numbers. A corgi and a beagle, for
    // example, still need a reversible switch when they share that rig.
    Set Earlier(Partner role){
        if(previousOwner==null||role.Kind!=Partner.Cat||role.Id<0||role.Id>=Cat.CoatCount)return null;
        PetLook original=Outfits.Saved[role.Id],saved;
        var current=Match(role.Id,original);Set prior;
        if(current==null||!looks.TryGetValue(previousOwner,out prior)||prior.Used||
            current.Key!=prior.Key||prior.Base!=original.Pack()||
            !PetLook.Read(role.Id,prior.Body,out saved)||!Rewards.ValidLook(role.Id,saved))return null;
        return prior;
    }
    internal static string PreviousName(Partner role){
        var item=Live==null?null:Live.Earlier(role);
        return item==null?null:item.Title;
    }
    internal bool Swap(Partner role){
        var item=Earlier(role);if(item==null)return false;
        string back=selected[role.Id].Owner;
        Save(item,back);Refresh();return true;
    }
    internal void ForgetSwap(){
        if(previousOwner==null)return;
        previousOwner=null;
        // Dropping a transient shortcut must not block a role change.
        try{Persist(null,null,false);}
        catch(IOException){}catch(UnauthorizedAccessException){}
    }
    internal void Retitle(PetCard card){
        if(!card.IsMount||card.Trial)return;
        BeforeChange();
        Set item;
        if(!looks.TryGetValue(Owner(card),out item)||item.Title==card.Name)return;
        string old=item.Title;
        item.Title=card.Name;
        try{Persist(null,previousOwner,false);}
        catch{item.Title=old;throw;}
    }
    internal void Wear(PetCard c,bool sameSlot=false){
        PetLook v;
        if(c.IsFigure)return;
        if(!c.IsMount||c.Trial||!c.Resolve(out v))throw new ArgumentException("伙伴不可用");
        BeforeChange();
        var item=new Set{Owner=Owner(c),Key=Rewards.StockKey(c.Id),Base=Outfits.Saved[c.Id].Pack(),Body=c.Outfit,Title=c.Name,Used=true};
        string prev=null;Set native=null;
        if(sameSlot){
            var active=Match(c.Id,Outfits.Saved[c.Id]);
            if(active==null&&c.Number>0){
                var stock=PetCard.Native(c.Id);
                native=new Set{Owner=Owner(stock),Key=item.Key,Title=stock.Name,Body=item.Base,Base=item.Base};
                prev=native.Owner;
            }else if(active!=null)prev=active.Owner==item.Owner?previousOwner:active.Owner;
        }
        Save(item,prev,native);Refresh();
    }
    internal void Clear(){
        Save(null);
        Refresh();
    }
    static void Append(StringBuilder b,Set s,bool used,string back){
        b.AppendLine(Print(s.Owner)+"|"+Print(s.Key)+"|"+Print(s.Base)+"|"+Print(s.Body)+"|"+Print(s.Title)+"|"+(used?"1":s.Owner==back?"2":"0"));
    }
    void Persist(Set add,string back,bool change,Set stock=null){
        if(file==null)return;
        BeforeChange();
        if(invalid&&File.Exists(file))File.Copy(file,file+".broken-"+DateTime.UtcNow.Ticks);
        var b=new StringBuilder("D2|"+Print(add==null?"":add.Owner)+"\n");
        foreach(var e in looks){
            if((add!=null&&e.Key==add.Owner)||(stock!=null&&e.Key==stock.Owner))continue;
            bool used=e.Value.Used&&(!change||add!=null&&add.Key!=e.Value.Key);
            Append(b,e.Value,used,back);
        }
        if(stock!=null)Append(b,stock,false,back);
        if(add!=null)Append(b,add,true,back);
        Roster.AtomicWrite(file,b.ToString());
        repairPending=false;
    }
    void Save(Set add,string back=null,Set stock=null){
        Persist(add,back,true,stock);
        foreach(var e in looks.Values)if(add==null||e.Key==add.Key)e.Used=false;
        if(stock!=null)looks[stock.Owner]=stock;
        if(add!=null){add.Used=true;looks[add.Owner]=add;}
        previousOwner=back;invalid=false;
    }
}
#endif
