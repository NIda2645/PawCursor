#if PAW_CARD_LAB
using System;
using System.Globalization;

// Conditional probability of getting one design at least once in the
// chosen pack. Reserved slots sample missing IDs without replacement.
// The guide never rolls the dice and never looks inside an unfinished fan.
internal sealed class CardPackOdds
{
    sealed class Pool
    {
        internal int All,Missing,Eligible;
        internal bool HasWish,EligibleWish;
        internal void Add(CardSeries.Entry e,CardBook b,CardSeries.Entry wish,bool eligible){
            All++;
            if(!b.Known.Contains(e.Plate)){
                Missing++;
                if(eligible)Eligible++;
            }
            if(e==wish){HasWish=true;EligibleWish=eligible;}
        }
        internal double Inclusion(int reserved,int random,bool owned,bool selected,bool eligible,bool collector){
            int held=EligibleWish&&reserved>0?1:0;
            double first=0;
            if(reserved>0&&!owned&&eligible){
                first=selected?1:(reserved-held)/(double)(Eligible-held);
            }
            if(first==1||random==0)return first;
            if(selected)return 1;
            int total=All-reserved,missing=Missing-reserved;
            int wish=HasWish&&held==0?1:0;
            double rest;
            if(collector){
                if(owned)rest=random<=missing?0:(random-missing)/(double)(total-missing);
                else rest=Math.Min(1,(random-wish)/(double)(missing-wish));
            }else rest=(random-wish)/(double)(total-wish);
            return first+(1-first)*rest;
        }
    }
    readonly Pool[] theme,tiers;
    readonly CardBook book;
    readonly CardSeries.Entry wish;
    readonly CardPace pace;
    readonly int eligibleCount;
    internal readonly bool Available;
    internal bool Protected {get{return Reserved>0;}}
    internal int Reserved {get{return pace.GeneralSlots;}}
    internal bool ForInitial {get{return pace.BaseSlots>0;}}
    internal readonly int MissingShared;
    internal CardPackOdds(CardBook current){
        book=current;wish=book.Wish;pace=current.Pace;
        theme=new Pool[book.Sets.Length];tiers=new Pool[Rewards.Grades.Length];
        for(int i=0;i<theme.Length;i++)theme[i]=new Pool();
        for(int j=0;j<tiers.Length;j++)tiers[j]=new Pool();
        foreach(var e in book.Entries)(e.Global?tiers[e.Edition]:theme[e.Series]).Add(e,book,wish,Eligible(e));
        foreach(var tier in tiers){MissingShared+=tier.Missing;eligibleCount+=tier.Eligible;}
        Available=Array.TrueForAll(tiers,p=>p.All>=3);
    }
    bool Eligible(CardSeries.Entry e){
        return !(e.Global?ForInitial:pace.NeedsTheme(e.Series))||CardVolumes.Original(e.Plate);
    }
    internal int Remaining(CardSeries.Entry e){return (e.Global?tiers[e.Edition]:theme[e.Series]).Missing;}
    internal int Count(int grade){return tiers[grade].All;}
    internal double Slot(int grade,int index){
        if(!Available)return double.NaN;
        if(index<Reserved)return tiers[grade].Eligible/(double)eligibleCount;
        return CardBook.Weight(grade,index==2)/100.0;
    }
    double NoReservedOf(int grade){
        int other=eligibleCount-tiers[grade].Eligible;
        if(Reserved==0)return 1;
        if(other<Reserved)return 0;
        double p=other/(double)eligibleCount;
        return Reserved==1?p:p*(other-1)/(eligibleCount-1);
    }
    internal double AnyOfGrade(int grade){
        double none=NoReservedOf(grade);
        for(int i=Reserved;i<3;i++)none*=1-Slot(grade,i);
        return 1-none;
    }
    internal double Chance(CardSeries.Entry e){
        var pool=e.Global?tiers[e.Edition]:theme[e.Series];
        bool known=book.Known.Contains(e.Plate),wished=e==wish,eligible=Eligible(e);
        if(!e.Global){
            if(pool.All<2)return double.NaN;
            if(!pace.Selectable(e.Series))return 0;
            int forced=pool.Missing==0?0:1;
            return pool.Inclusion(forced,2-forced,known,wished,eligible,false);
        }
        if(!Available)return double.NaN;
        int grade=e.Edition;
        if(wished&&(Reserved==0||eligible))return AnyOfGrade(grade);
        if(Protected&&!known&&eligible&&eligibleCount==Reserved)return 1;
        bool collector=grade==CardBook.CollectorGrade;
        double p0=NoReservedOf(grade);
        double p2=Reserved==2&&pool.Eligible>1?pool.Eligible/(double)eligibleCount*(pool.Eligible-1)/(eligibleCount-1):0;
        double result=0;
        // At most two reserved and three rolled slots. Enumerate only
        // possible combinations to avoid empty conditional denominators.
        for(int r=0;r<=Reserved;r++){
            double mass=r==0?p0:r==2?p2:1-p0-p2;
            if(mass<=0||r>pool.Eligible)continue;
            int normal=3-Reserved;
            for(int bits=0;bits<(1<<normal);bits++){
                int hits=0;double prob=mass;
                for(int i=0;i<normal;i++){
                    double p=Slot(grade,Reserved+i);
                    if((bits&(1<<i))!=0){prob*=p;hits++;}
                    else prob*=1-p;
                }
                if(prob>0)result+=prob*pool.Inclusion(r,hits,known,wished,eligible,collector);
            }
        }
        return Math.Max(0,Math.Min(1,result));
    }
    internal static string Percent(double v){
        if(double.IsNaN(v))return "—";
        if(v<=0)return "0%";
        if(v<.0001)return "<0.01%";
        if(v>.99995&&v<.9999999999)return ">99.99%";
        return (v*100).ToString("0.##",CultureInfo.InvariantCulture)+"%";
    }
}
#endif
