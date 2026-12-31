#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// The daily clock is shared with the pack ledger, but rotation neither spends
// packs nor changes their cadence. Hourly rotation also works offline.
internal sealed class CompanionRotation
{
    internal const int Off=0,Daily=1;
    internal static readonly int[] Options={Off,Daily,2,4};
    internal static string Caption(int mode){
        return mode==Off?"关闭":mode==Daily?"每天一次":"每 "+mode+" 小时";
    }
    readonly string path;
    int mode,elapsed;
    bool stars,running,dirty,resting;
    long last=-1,saved,retry;
    DateTime today,seen;
    internal int Mode {get{return mode;}}
    internal bool Stars {get{return stars;}}
    internal bool Unread {get;private set;}
    internal string Label {get{return Unread?"暂时不可用":Caption(mode);}}
    int Period {get{return mode*60*CompanionPacks.Minute;}}
    internal bool Due {
        get{return !Unread&&running&&resting&&mode!=Off&&last>=retry&&
            (mode==Daily?seen!=DateTime.MinValue&&today>seen:elapsed>=Period);}
    }
    internal CompanionRotation(string dir){
        path=Path.Combine(dir,"rotation.v1");
        try{
            var p=File.ReadAllText(path).Trim().Split('|');
            int m,ms;DateTime d;
            if(p.Length!=5||p[0]!="PCR1"||!int.TryParse(p[1],out m)||Array.IndexOf(Options,m)<0||
               p[2]!="0"&&p[2]!="1"||!DateTime.TryParseExact(p[3],"yyyyMMdd",CultureInfo.InvariantCulture,
               DateTimeStyles.None,out d)||!int.TryParse(p[4],out ms)||ms<0||ms>(m<=Daily?0:m*60*CompanionPacks.Minute)){
                Unread=true;return;
            }
            mode=m;stars=p[2]=="1";seen=d;elapsed=ms;
        }catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
        catch(IOException){Unread=true;}catch(UnauthorizedAccessException){Unread=true;}
    }
    void Write(int m,bool pinned,DateTime d,int ms){
        Roster.AtomicWrite(path,string.Format(CultureInfo.InvariantCulture,"PCR1|{0}|{1}|{2:yyyyMMdd}|{3}",
            m,pinned?1:0,d,ms));
        saved=last;dirty=false;
    }
    // Explicit changes take effect only after the preference was saved.
    internal void Configure(int value,bool pinned){
        if(Unread)throw new IOException();
        if(Array.IndexOf(Options,value)<0)throw new ArgumentException();
        if(mode==value&&stars==pinned)return;
        DateTime d=value==Daily?today:DateTime.MinValue;
        Write(value,pinned,d,0);
        mode=value;stars=pinned;seen=d;elapsed=0;retry=0;running=false;
    }
    internal void Flush(){
        if(!dirty)return;
        try{Write(mode,stars,seen,elapsed);}
        catch(IOException){saved=last;}catch(UnauthorizedAccessException){saved=last;}
    }
    internal void Stop(){running=false;resting=false;Flush();last=-1;}
    internal void Manual(){
        if(mode==Off)return;
        if(mode==Daily)seen=today;
        elapsed=0;running=false;dirty=true;retry=0;Flush();
    }
    internal void Observe(DateTime? day,long tick,long idle,bool enabled){
        today=day.GetValueOrDefault().Date;
        if(mode==Off)return;
        bool was=running;
        long delta=last<0?0:tick-last;last=tick;
        running=enabled&&idle>=0&&idle<CompanionPacks.IdleLimit;
        resting=idle>=500;
        if(mode==Daily){
            // With no verified day at opt-in, establish a baseline before
            // ever switching. Reconnect, rollback and restart cannot reroll.
            if(running&&seen==DateTime.MinValue&&today!=DateTime.MinValue){
                seen=today;dirty=true;Flush();
            }
        }else if(was&&running&&delta>0&&delta<=CompanionPacks.MaxStep&&elapsed<Period){
            elapsed=Math.Min(Period,elapsed+(int)delta);dirty=true;
        }
        if(dirty&&(tick-saved>=5*CompanionPacks.Minute||!running&&was))Flush();
    }

    // Use the exact same ownership, visibility, pin migration and species
    // availability rules as the picker. Duplicate cards do not buy extra odds.
    internal static List<PetCard> Choices(StudioSession session,bool figures,bool pinned){
        var list=new List<PetCard>();
        if(session.Pair||session.Applied==null)return list;
        var index=new StudioIndex(session);
        index.Browse(StudioIndex.Friends,0,"",0,false,figures,pinned?StudioIndex.Stars:StudioIndex.All);
        var unique=new HashSet<string>();
        foreach(var tile in index.Items){
            var c=tile.Card;
            if(c.Plate==session.Applied.Who.Plate||unique.Contains(c.Plate))continue;
            var fit=session.Get(c);
            if(!session.CanUse(fit))continue;
            if(!c.IsFigure&&!session.Applied.Who.IsFigure&&c.Id==session.Applied.Who.Id&&fit.Look.Equals(session.Applied.Look))continue;
            unique.Add(c.Plate);list.Add(c);
        }
        return list;
    }
    internal bool TrySwitch(CompanionPacks pace,CardCloset closet,Partner current,bool figures,
                            Func<StudioSession,bool> apply){
        if(!Due||current.Duo||closet==null||pace.Error)return false;
        retry=last+CompanionPacks.Minute;
        try{
            var dice=new Random();
            // Recovery and format upgrades belong to an explicit Studio visit.
            if(closet.Damaged)return false;
            var book=new CardBook(Path.GetDirectoryName(path),dice,pace,false);
            var session=new StudioSession(book,closet,current);
            if(session.Prefs.Unread||session.Applied==null)return false;
            var pool=Choices(session,figures,stars);
            if(pool.Count>0)session.Change(session.Get(pool[dice.Next(pool.Count)]));
            // Claim one period before handing off to the host. If it is busy
            // or cannot save the selection, restore the pending period.
            DateTime before=seen;int ms=elapsed;
            DateTime next=mode==Daily?today:DateTime.MinValue;
            Write(mode,stars,next,0);
            seen=next;elapsed=0;
            bool ok=pool.Count==0;
            try{
                if(!ok)ok=apply(session);
            }finally{
                if(!ok){seen=before;elapsed=ms;dirty=true;Flush();}
                else retry=0;
            }
            return ok&&pool.Count!=0;
        }catch(IOException){}catch(UnauthorizedAccessException){}
        catch(InvalidDataException){}catch(FormatException){}
        return false;
    }
}
#endif
