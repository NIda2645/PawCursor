#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using Pocket;

// This is a view of the existing collection. No second wallet, card identifiers
// or inventory store. Keeping drafts separate makes Ctrl+Z safe after a reveal.
internal sealed class StudioSession
{
    internal readonly CardBook Album;
    internal readonly CardCloset Closet;
    internal readonly StudioPreferences Prefs;
    internal sealed class Fit
    {
        internal PetCard Who;
        internal PetLook Look;
        internal string Alias="",StoredAlias="";
        internal string Key {get{return Identity(Who);}}
        internal string Title {get{return Alias.Length!=0?Alias:DefaultName(Who);}}
        internal Fit Copy(){return (Fit)MemberwiseClone();}
        internal bool Same(Fit b){return b!=null&&Key==b.Key&&Look.Equals(b.Look)&&Alias==b.Alias;}
        internal PetCard Dressed(){
            PetCard result=Who.IsFigure?Figure(Who.Style):Who.Clothed(Look);
            if(Who.IsFigure){result.Number=Who.Number;result.Title=Who.Title;}
            result.Nick=Alias;return result;
        }
    }
    internal static string Identity(PetCard c){
        if(c.IsFigure)return "f"+c.Style;
        return c.Number.ToString(CultureInfo.InvariantCulture)+"/"+c.Plate;
    }
    internal static string DefaultName(PetCard c){
        return c.Kind==RewardKind.Pet&&c.Number<0&&c.Id==0?"小黑":c.Title;
    }
    internal static PetCard Figure(int id){
        return new PetCard{Number=-1,Kind=RewardKind.Figure,Key=Rewards.Key(RewardKind.Figure),
            Title=Rewards.Label(RewardKind.Figure,id),Style=id,Outfit="-"};
    }
    internal Fit Active,Applied;
    readonly Dictionary<string,Fit> tried=new Dictionary<string,Fit>();
    readonly List<Fit> history=new List<Fit>();
    internal bool Pair;
    internal bool ShowingPair {get{return Pair&&Active==Applied;}}
    internal bool Changed {get{return !Active.Same(Applied)||Pair&&!ShowingPair;}}
    internal bool CanUndo {get{return history.Count>0;}}
    internal StudioSession(CardBook book,CardCloset closet,Partner current){
        Album=book;Closet=closet;Prefs=closet.StudioPrefs??new StudioPreferences(book.Folder);
        Prefs.Retry();Reset(current);
    }
    internal void Reset(Partner role){
        history.Clear();tried.Clear();
        PetCard world=role.Figure?Figure(role.Id):Closet.Current(Album,role.Kind==Partner.Cat?role.Id:0);
        Applied=Active=Get(world);
        Pair=role.Duo;
    }
    internal Fit Get(PetCard c){
        if(c==null||c.IsItem||c.Id<0)return null;
        Fit f;if(tried.TryGetValue(Identity(c),out f))return f.Copy();
        PetLook value;
        if(!c.Resolve(out value))return null;
        if(!c.IsFigure)value=Closet.Outfit(c);
        string text=c.Nick;
        if(c.Number<0&&!c.IsFigure)text=Closet.NativeAlias(c);
        if(c.IsFigure&&c.Number<0&&Prefs.Alias(c.Style).Length!=0)text=Prefs.Alias(c.Style);
        return new Fit{Who=c,Look=value,Alias=text,StoredAlias=text};
    }
    internal string DraftName(PetCard c){
        if(c.IsItem)return null;
        Fit f;if(!tried.TryGetValue(Identity(c),out f))return null;
        if(f.Alias.Length>0)return f.Alias;
        return f.StoredAlias.Length==0?null:DefaultName(c);
    }
    static void SyncName(Fit f){
        if(f==null||f.Who.Number<=0)return;
        if(f.Alias==f.StoredAlias)f.Alias=f.Who.Nick;
        f.StoredAlias=f.Who.Nick;
    }
    internal void SyncNames(){
        SyncName(Applied);SyncName(Active);
        foreach(var f in tried.Values)SyncName(f);
        foreach(var f in history)SyncName(f);
    }
    internal void Change(Fit f){
        if(f==null||f.Same(Active)&&!ShowingPair)return;
        history.Add(Active);if(history.Count>64)history.RemoveAt(0);
        tried[Active.Key]=Active;
        Active=f.Copy();tried[Active.Key]=Active;
    }
    internal void Undo(){
        if(history.Count==0)return;
        Active=history[history.Count-1];history.RemoveAt(history.Count-1);
        tried[Active.Key]=Active;
    }
    internal void Rename(string name){
        var f=Active.Copy();name=name.Trim();
        if(name.Length>12||name.IndexOfAny(new[]{'\r','\n','\0'})>=0)return;
        if(name.Length>0&&char.IsHighSurrogate(name[name.Length-1]))name=name.Substring(0,name.Length-1);
        f.Alias=name==DefaultName(f.Who)||name==f.Who.Title?"":name;Change(f);
    }
    internal bool Supports(Fit f,PetCard piece){
        return f!=null&&piece!=null&&piece.IsItem&&!f.Who.IsFigure&&
            Rewards.Supports(piece.Kind,piece.Style,f.Who.Id,f.Look);
    }
    internal Fit Preview(PetCard item,bool toggle){
        if(item==null)return null;
        if(!item.IsItem)return Get(item);
        if(!Supports(Active,item))return null;
        var f=Active.Copy();
        var k=item.Kind;
        int style=toggle&&Rewards.Wearing(f.Look,k)==item.Style?0:item.Style;
        Rewards.Wear(ref f.Look,k,style);
        if(!Rewards.ValidLook(f.Who.Id,f.Look))return null;
        return f;
    }
    internal void Remove(RewardKind slot){
        if(Active.Who.IsFigure)return;
        var f=Active.Copy();Rewards.Wear(ref f.Look,slot,0);Change(f);
    }
    internal Fit HostFor(PetCard piece,bool collectedOnly=false){
        if(piece==null||!piece.IsItem)return null;
        // A different animal is proposed explicitly. Never swap it just because
        // the pointer rests on an incompatible coat.
        int id=piece.Id;
        int buddy=Rewards.HostBuddy(piece.Kind,piece.Style);
        CardSeries.Entry requested=buddy<=0?null:Album.Extra(buddy>100?RewardKind.Tide:RewardKind.Home,buddy%100);
        if(requested!=null){
            var own=Get(Album.Owned(requested.Plate));if(Supports(own,piece))return own;
        }
        if(id>=0&&!collectedOnly){
            var first=Get(PetCard.Native(id));if(Supports(first,piece))return first;
        }
        for(int i=Album.Cards.Count-1;i>=0;i--){
            var c=Album.Cards[i];if(!Album.Visible(i)||!c.IsMount)continue;
            var f=Get(c);if(Supports(f,piece))return f;
        }
        if(requested!=null&&!collectedOnly){
            var example=Get(requested.Sample());
            if(Supports(example,piece))return example;
        }
        return null;
    }
    internal bool Earned(PetCard card){
        return card!=null&&!card.Trial&&(card.Number<0||card.Number<=Album.Cards.Count&&
          Album.Visible(card.Number-1)&&Album.Cards[card.Number-1].Plate==card.Plate);
    }
    internal bool CanUse(Fit f){
        if(f==null||!Earned(f.Who))return false;
        PetLook start;
        if(!f.Who.Resolve(out start))return false;
        if(f.Who.IsFigure)return true;
        if(!Rewards.ValidLook(f.Who.Id,f.Look))return false;
        foreach(var k in Rewards.Slots){
            int val=Rewards.Wearing(f.Look,k);
            if(val!=Rewards.Wearing(start,k)&&!Album.Unlocked(k,val))return false;
        }
        return true;
    }
    internal CardSeries.Entry Missing(){
        if(Active.Who.Trial)return Album.Entries.Find(e=>e.Plate==Active.Who.Plate);
        PetLook start;if(!Active.Who.Resolve(out start))return null;
        foreach(var k in Rewards.Slots){
            int val=Rewards.Wearing(Active.Look,k);
            if(val!=Rewards.Wearing(start,k)&&!Album.Unlocked(k,val))return Album.Extra(k,val);
        }
        return null;
    }
    internal void Rebind(){
        // The *first* newly acquired individual owns its guide fitting.
        // Do not turn an old trial into another free, usable copy.
        if(Active.Who.Trial){
            var c=Album.Owned(Active.Who.Plate);
            if(c!=null){
                var f=Get(c);
                if(f!=null){
                    foreach(var k in Rewards.Slots){
                        int v=Rewards.Wearing(Active.Look,k);
                        if(v!=0&&Rewards.Supports(k,v,c.Id,f.Look))Rewards.Wear(ref f.Look,k,v);
                    }
                    Active=f;tried[f.Key]=f;
                }
            }
        }
    }
    internal bool Wearing(PetCard item){
        if(item==null)return false;
        if(item.IsItem)return !Active.Who.IsFigure&&Rewards.Wearing(Active.Look,item.Kind)==item.Style;
        return Identity(item)==Active.Key;
    }
}

// Only the display preferences and the unopened wrapper belong here.
// The PC02 file is still authoritative, including on interrupted migrations.
internal sealed class StudioPreferences
{
    readonly string path;
    internal int Held=-1,Zoom=100;
    internal bool Offered;
    internal bool Unread {get;private set;}
    readonly Dictionary<int,string> names=new Dictionary<int,string>();
    // Pins for unnumbered presets and trials. Numbered cards keep their
    // normal album stars. Browsing history is local to this app session.
    readonly HashSet<string> pins=new HashSet<string>(StringComparer.Ordinal);
    readonly List<string> triedKeys=new List<string>();
    internal void Remember(string key){
        triedKeys.Remove(key);triedKeys.Insert(0,key);
        if(triedKeys.Count>80)triedKeys.RemoveAt(triedKeys.Count-1);
    }
    internal int History(string key){return triedKeys.IndexOf(key);}
    internal bool Favorite(string key){return pins.Contains(key);}
    internal void Favorite(string key,bool on){
        EnsureRead();if(pins.Contains(key)==on)return;
        if(on)pins.Add(key);else pins.Remove(key);
        try{Save();}catch{if(on)pins.Remove(key);else pins.Add(key);throw;}
    }
    internal StudioPreferences(string folder){
        if(string.IsNullOrEmpty(folder))return;
        path=Path.Combine(folder,"studio.v1");
        Unread=true;Retry();
    }
    // A locked file is not an empty profile. Retry before the next change
    // so a temporary sharing violation cannot wipe aliases or a held pack.
    internal void Retry(){
        if(!Unread)return;
        try{
            Unread=false;
            if(!File.Exists(path))return;
            foreach(string line in File.ReadAllLines(path)){
                string[] p=line.Split('|');int a;
                if(p.Length<2||!int.TryParse(p[1],NumberStyles.Integer,CultureInfo.InvariantCulture,out a))continue;
                if(p[0]=="pin"&&p.Length==3&&p[2].Length<=720){
                    try{pins.Add(Encoding.UTF8.GetString(Convert.FromBase64String(p[2])));}catch(FormatException){}
                }
                if(p[0]=="hold"&&a>=0&&a<=3)Held=a;
                if(p[0]=="offered")Offered=a>0;
                if(p[0]=="zoom"&&a>=78&&a<=110)Zoom=a;
                if(p[0]=="name"&&p.Length==3&&p[2].Length<=12&&a>=0&&a<Shelf.Count)names[a]=p[2];
            }
        }catch(IOException){Unread=true;}catch(UnauthorizedAccessException){Unread=true;}
    }
    void EnsureRead(){
        Retry();if(Unread)throw new IOException("Studio 偏好正被占用");
    }
    internal string Alias(int id){string s;return names.TryGetValue(id,out s)?s:"";}
    internal void Rename(int id,string name){
        EnsureRead();
        string old=Alias(id);names[id]=name.Replace("|","｜");
        try{Save();}catch{names[id]=old;throw;}
    }
    internal void Hold(int k){
        EnsureRead();if(Held==k)return;
        int old=Held;Held=k;try{Save();}catch{Held=old;throw;}
    }
    internal void Filed(){
        EnsureRead();if(Offered&&Held<0)return;
        int old=Held;bool previous=Offered;
        Offered=true;Held=-1;
        try{Save();}catch{Held=old;Offered=previous;throw;}
    }
    internal void Resize(int v){
        EnsureRead();v=Math.Min(110,Math.Max(78,v));if(v==Zoom)return;
        int old=Zoom;Zoom=v;try{Save();}catch{Zoom=old;throw;}
    }
    void Save(){
        if(path==null)return;
        var sb=new StringBuilder("zoom|"+Zoom.ToString(CultureInfo.InvariantCulture)+"\n");
        if(Offered)sb.AppendLine("offered|1");
        if(Held>=0)sb.AppendLine("hold|"+Held);
        foreach(var item in names)if(item.Value.Length>0)sb.AppendLine("name|"+item.Key+"|"+item.Value);
        foreach(var key in pins)sb.AppendLine("pin|1|"+Convert.ToBase64String(Encoding.UTF8.GetBytes(key)));
        Directory.CreateDirectory(Path.GetDirectoryName(path));Roster.AtomicWrite(path,sb.ToString());
    }
}
#endif
