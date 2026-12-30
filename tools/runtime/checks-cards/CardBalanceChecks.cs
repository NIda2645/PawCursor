#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Pocket;

internal static class CardBalanceChecks {
    static void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);}
    [STAThread] static int Main(string[] args){
        try{
            var baseDir=AppDomain.CurrentDomain.BaseDirectory;
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(baseDir,"Companions")).Scan());
            if(args.Length>=2&&args[0]=="--pace"){
                var p=new Pace(new CardBook(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")),new Random(4)));
                p.Report(int.Parse(args[1]));return 0;
            }
            var folder=Path.Combine(args[0],"balance-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            Verify(folder);
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
    static CardBook Load(string dir){return new CardBook(dir,new Random(43029));}
    static void Add(CardBook b,CardSeries.Entry e){
        int i=b.Cards.Count;
        var c=e.Make(i+345,i+1,e.Series);
        c.First=b.Known.Add(e.Plate);b.Cards.Add(c);
    }
    static void Pad(CardBook b){
        for(int i=0;b.Cards.Count%5!=0;i++)Add(b,b.Entries.First(e=>e.Plate==b.Cards[i].Plate));
    }
    static void Verify(string folder){
        var book=Load(Path.Combine(folder,"first"));
        Check(CardVolumes.OriginalSize==560,"first print must stay fixed");
        Check(book.Entries.Select(e=>e.Plate).Distinct().Count()==book.Total,"duplicate identifiers");
        Check(book.Entries.Count(e=>CardVolumes.Original(e.Plate))==CardVolumes.OriginalSize,"missing founding card");
        var counts=new int[Rewards.Grades.Length];
        int promoted=0;
        foreach(var e in book.Entries){
            int archived=Rewards.StorageRank(e.Kind,e.Style);
            Check(e.Edition>=archived&&e.Edition==Rewards.Rank(e.Kind,e.Style),"rank mismatch "+e.Plate);
            if(CardVolumes.Original(e.Plate)){
                if(archived!=e.Edition)promoted++;
                if(e.Global)counts[e.Edition]++;
                Add(book,e);
            }
        }
        Check(promoted==61&&counts.SequenceEqual(new[]{29,62,61,60,59,52}),"first print rarity split");
        book.WelcomeDone=true;
        var promo=book.Cards.First(c=>c.Edition!=Rewards.StorageRank(c.Kind,c.Style));
        book.Edit(promo,true,"见面那一天");
        var copy=Load(book.Folder);
        Check(!copy.Recovered&&copy.Cards.Count==book.Cards.Count&&new CardVolumes(copy).FirstComplete,"recover original milestone");
        string[] raw=File.ReadAllLines(Path.Combine(book.Folder,"album.v2"));
        for(int i=0;i<book.Cards.Count;i++){
            var old=book.Cards[i];var c=copy.Cards[i];
            Check(c.Plate==old.Plate&&c.Outfit==old.Outfit&&c.Seed==old.Seed&&c.Name==old.Name&&c.Pinned==old.Pinned&&c.Edition==old.Edition,"upgrade "+i);
            Check(int.Parse(raw[i+1].Split('|')[2])==Rewards.StorageRank(c.Kind,c.Style),"PC02 grade");
        }
        Console.WriteLine("PASS all 560 original plates, 61 promotions, PC02 grades, signatures and favorite");
        VerifyGrowth(copy);
        VerifyResume(Path.Combine(folder,"resume"));
        Empirical(Path.Combine(folder,"draws"));
        DoubleReserve(Path.Combine(folder,"double"));
    }
    // Simulate a content-only release. No fake IDs ever reach a saved profile.
    static void VerifyGrowth(CardBook b){
        var baseInfo=new CardVolumes(b);
        foreach(var e in b.Entries)b.Known.Add(e.Plate);
        var full=new CardVolumes(b);Check(full.Complete&&!b.FreshSlot,"complete catalogue");
        int count=b.Total,prior=new CardPackOdds(b).Count(5);
        var themes=new List<CardSeries.Entry>();
        for(int k=0;k<b.Sets.Length;k++){
            var e=new CardSeries.Entry{Key="test.growth"+k,Id=0,Series=k,Title="新伙伴"};
            b.Sets[k].Pool.Add(e);b.Entries.Add(e);themes.Add(e);
        }
        var extra=new CardSeries.Entry{Kind=RewardKind.Head,Key="test.head",Style=1,Title="新头饰",Edition=5};
        b.Entries.Insert(0,extra);b.Extras.Add(extra);
        b.Entries.Reverse();
        var info=new CardVolumes(b);var odds=new CardPackOdds(b);
        Check(info.FirstComplete&&!info.Complete&&info.AddedSize==baseInfo.AddedSize+themes.Count+1&&info.Current==count,"no milestone reset");
        Check(info.Caption.Contains("初册已集齐")&&info.Caption.Contains("新增"),"show original plus expansion");
        Check(odds.Count(5)==prior+1&&odds.MissingShared==1&&Math.Abs(odds.AnyOfGrade(5)-odds.Chance(extra))<1e-12,"expanded denominators");
        foreach(var e in themes)Check(odds.Chance(e)==1,"only new theme member");
        b.Known.Add(themes[0].Plate);
        Check(b.SuggestTheme(0)!=0,"follow unfinished theme");
        for(int p=0;p<CardBook.FreshInterval+themes.Count&&(!new CardVolumes(b).Complete);p++){
            var cards=b.Regular(b.SuggestTheme(0));
            Check(cards.Count==5&&cards.Distinct().Count()==5,"unique draw after growth");
            foreach(var e in cards)Add(b,e);
        }
        Check(new CardVolumes(b).Complete&&!b.FreshSlot,"full again after update");
        Check(b.Regular(0).Distinct().Count()==5,"repeat visits to a complete catalogue");
        Console.WriteLine("PASS appended theme and shared content, reordered catalogue and retained milestone");
    }
    static void VerifyResume(string dir){
        var b=Load(dir);
        b.WelcomeDone=true;
        // Save two packs with new themed cards but no new shared cards.
        int repeat=CardBook.FreshInterval-1;
        var later=b.Sets[0].Pool.Take(repeat*2).ToList();
        var missing=b.Extras.Last(e=>e.Edition==5);
        foreach(var e in b.Entries)if(e!=missing&&!later.Contains(e))Add(b,e);
        Pad(b);
        for(int i=0;i<repeat;i++){
            Add(b,later[2*i]);Add(b,later[2*i+1]);
            foreach(var e in b.Extras.Where(e=>e!=missing).Take(3))Add(b,e);
        }
        b.Want(missing.Plate);b=Load(dir);var odds=new CardPackOdds(b);
        Check(!b.Recovered&&b.DrySharedPacks==repeat&&b.FreshSlot&&odds.Protected,"streak survives new theme and restart");
        Check(odds.Slot(5,0)==1&&odds.Chance(b.Wish)==1&&odds.AnyOfGrade(5)==1,"final design guaranteed");
        Check(b.Tear(2)&&b.Pending&&!b.FreshSlot&&b.SuggestTheme(1)==2,"retain chosen pack while pending");
        int[] seeds=Enumerable.Range(0,5).Select(j=>b.Current(j).Seed).ToArray();
        Check(b.Flip(2),"reveal one card");b=Load(dir);
        Check(!b.Recovered&&!b.FreshSlot&&b.DrySharedPacks==repeat&&b.Shown==1,"resume does not skip ahead");
        Check(Enumerable.Range(0,5).All(j=>b.Current(j).Seed==seeds[j])&&!b.Tear(3),"resume same fan");
        b.FileFan();b=Load(dir);
        Check(b.Wish==null&&b.Known.Contains(missing.Plate)&&b.DrySharedPacks==0&&!b.FreshSlot,"last new card resets streak");
        Check(new CardVolumes(b).Complete,"finish all");
        Console.WriteLine("PASS cross-theme protection, restart, partial reveal and final wish");
    }
    static void Empirical(string dir){
        var b=Load(dir);b.WelcomeDone=true;
        foreach(var set in b.Sets)foreach(var e in set.Pool.Skip(5))b.Known.Add(e.Plate);
        foreach(var group in b.Extras.GroupBy(e=>e.Edition))foreach(var e in group.Skip(group.Key+1))b.Known.Add(e.Plate);
        for(int state=0;state<4;state++){
            if(state==2)for(int p=0;p<CardBook.FreshInterval-1;p++)
                foreach(var e in b.Extras.Where(e=>b.Known.Contains(e.Plate)).Take(5))Add(b,e);
            var want=state==0?null:state==1?b.Extras.First(e=>e.Edition==5):state==2?b.Extras.First(e=>e.Edition==2):b.Sets[1].Pool[0];
            b.Want(want==null?null:want.Plate);
            var odds=new CardPackOdds(b);
            Check(odds.Protected==(state>=2),"test protection state");
            var entries=b.Sets[1].Pool.Concat(b.Extras).ToArray();
            var hits=entries.ToDictionary(e=>e,e=>0);
            var grades=new int[Rewards.Grades.Length];
            const int n=10000;
            for(int i=0;i<n;i++){
                var pack=b.Regular(1);
                Check(pack.Distinct().Count()==5&&pack.Count(e=>e.Global)==3&&pack.Any(e=>e.Global&&e.Edition>=1),"pack contract");
                Check(pack.Any(e=>!e.Global&&!b.Known.Contains(e.Plate)),"new theme");
                if(odds.Protected)Check(pack.Any(e=>e.Global&&!b.Known.Contains(e.Plate)),"protected");
                int mask=0;
                foreach(var e in pack){hits[e]++;if(e.Global)mask|=1<<e.Edition;}
                for(int j=0;j<grades.Length;j++)if((mask&(1<<j))!=0)grades[j]++;
            }
            foreach(var e in entries)Matches(n,hits[e],odds.Chance(e),e.Plate);
            for(int j=0;j<grades.Length;j++)Matches(n,grades[j],odds.AnyOfGrade(j),"grade "+j);
        }
        Console.WriteLine("PASS 40000 actual packs vs disclosed item and grade odds, wishes on and off, regular and protected");
    }
    static void DoubleReserve(string dir){
        var b=Load(dir);b.WelcomeDone=true;
        // Exactly 200 original shared designs and 150 packets left: both
        // regular slots must advance the original collection, before the rare.
        var owned=b.Extras.Take(b.Extras.Count-200).ToArray();
        foreach(var e in owned)b.Known.Add(e.Plate);
        for(int i=0;i<450;i++)Add(b,b.Sets[0].Pool[0]);
        var expansion=new CardSeries.Entry{Kind=RewardKind.Head,Key="extra.12",Style=1,Title="新帽",Edition=5};
        b.Entries.Add(expansion);b.Extras.Add(expansion);
        var friend=new CardSeries.Entry{Key="new.12",Id=0,Series=1,Title="新伙伴"};
        b.Sets[1].Pool.Add(friend);b.Entries.Add(friend);
        Check(!CardVolumes.Original(expansion.Plate)&&!CardVolumes.Original(friend.Plate),"new IDs stay outside first print");
        foreach(var e in b.Sets[0].Pool)b.Known.Add(e.Plate);
        Check(b.Pace.ThemeDue&&b.Pace.BaseSlots==2&&!b.Pace.Selectable(0),"deadline redirects only completed original themes");
        var entries=b.Sets[1].Pool.Concat(b.Extras).ToArray();
        foreach(var wish in new[]{null,b.Extras.Last(e=>e.Edition==5&&CardVolumes.Original(e.Plate)),expansion,friend}){
            // Store test wishes only in this disposable fixture.
            b.Want(wish==null?null:wish.Plate);
            var odds=new CardPackOdds(b);
            Check(odds.Reserved==2&&odds.ForInitial,"two guaranteed slots");
            Check(Math.Abs(b.Extras.Sum(e=>odds.Chance(e))-3)<1e-8&&
                Math.Abs(b.Sets[1].Pool.Sum(e=>odds.Chance(e))-2)<1e-8&&
                b.Sets[0].Pool.All(e=>odds.Chance(e)==0),"per-pack probability mass");
            var hits=entries.ToDictionary(e=>e,e=>0);var grades=new int[Rewards.Grades.Length];
            const int n=5000;
            for(int i=0;i<n;i++){
                var pack=b.Regular(1);
                Check(pack.Distinct().Count()==5&&pack.Count(e=>e.Global&&CardVolumes.Original(e.Plate)&&!b.Known.Contains(e.Plate))>=2,"forced two originals");
                Check(pack.Any(e=>!e.Global&&CardVolumes.Original(e.Plate))&&pack.Any(e=>e.Global&&e.Edition>0),"theme and rare preserved");
                int mask=0;
                foreach(var e in pack){hits[e]++;if(e.Global)mask|=1<<e.Edition;}
                for(int j=0;j<grades.Length;j++)if((mask&(1<<j))!=0)grades[j]++;
            }
            foreach(var e in entries)Matches(n,hits[e],odds.Chance(e),"two reserved "+e.Plate);
            for(int j=0;j<grades.Length;j++)Matches(n,grades[j],odds.AnyOfGrade(j),"dual grade "+j);
        }
        Console.WriteLine("PASS 20000 actual two-slot draws with expansion wishes and original priority");
    }
    static void Matches(int n,int actual,double p,string name){
        double tolerance=6.2*Math.Sqrt(n*p*(1-p))+(p<=0||p>=1?0:2);
        Check(Math.Abs(actual-n*p)<=tolerance,"odds mismatch "+name+" actual "+actual+" expected "+(n*p));
    }
    // --pace N measures the live catalogue, not a frozen list of IDs.
    // Count simulation: without wishes, all remaining designs in a group are
    // exchangeable. A batch arrives before the first draw on day 31, 61, ...
    // Half the additions are themed in the balanced case. Cycle through themes and shared grades.
    // We stop opening after completing the current catalogue until it grows.
    sealed class Pace {
        readonly int[] sets,grades,welcome,regular,rare;
        readonly int total;
        public Pace(CardBook b){
            sets=Array.ConvertAll(b.Sets,s=>s.Pool.Count);grades=new int[Rewards.Grades.Length];
            foreach(var e in b.Extras)grades[e.Edition]++;
            welcome=new int[grades.Length];
            foreach(var e in b.Welcome(0))if(e.Global)welcome[e.Edition]++;
            regular=Table(false);rare=Table(true);total=b.Total;
            Console.WriteLine("Themes "+string.Join(",",sets)+" | shared "+string.Join(",",grades)+" | first "+string.Join(",",welcome));
        }
        static int[] Table(bool high){
            var a=new int[100];int next=0;
            for(int g=0;g<Rewards.Grades.Length;g++)for(int j=0;j<CardBook.Weight(g,high);j++)a[next++]=g;
            Check(next==100,"probability sum");return a;
        }
        public void Run(int count,int perDay,int add,bool returning,int sharedAdd){
            int n=grades.Length;
            int[] active=new int[sets.Length],theme=new int[sets.Length],all=new int[n],missing=new int[n],used=new int[n];
            int[] initialT=new int[sets.Length],initialS=new int[n];
            int[] checkpoints={7,30,60,90,120,150,180,240,300,360};
            var totals=new long[checkpoints.Length];var finish=new int[count];
            int horizon=returning?90:add==0?900:720;
            var rng=new Random(974023+100*add+10*perDay+(returning?1:0));
            double sum=0,tail=0,catch180=0,catch360=0,peak=0;int done=0;
            for(int trial=0;trial<count;trial++){
                Array.Copy(sets,active,active.Length);Array.Copy(grades,all,n);
                for(int i=0;i<theme.Length;i++)theme[i]=returning?0:active[i]-(i==0?1:0);
                int shared=0;
                for(int i=0;i<n;i++){missing[i]=returning?0:all[i]-welcome[i];shared+=missing[i];}
                Array.Copy(theme,initialT,theme.Length);Array.Copy(missing,initialS,n);
                int sharedBase=shared,themesBase=returning?0:total-5-shared;
                int left=returning?0:total-5,stage=0,without=0,lastTen=0,start=returning?0:1;
                int finished=horizon+1,maxDry=0,rounds=0;
                for(int p=start+1;p<=horizon*perDay;p++){
                    if(add!=0&&(returning?p==1:p>1&&(p-1)%(30*perDay)==0)){
                        for(int i=0;i<add-sharedAdd;i++){
                            int k=(rounds*(add-sharedAdd)+i)%active.Length;active[k]++;theme[k]++;
                        }
                        for(int i=0;i<sharedAdd;i++){
                            int g=(rounds*sharedAdd+i)%n;all[g]++;missing[g]++;
                        }
                        left+=add;shared+=sharedAdd;rounds++;
                    }
                    if(left>0){
                        int budget=Math.Max(0,CompanionPacks.Goal-p+1);
                        bool due=themesBase>0&&themesBase>=budget;
                        int k=-1;
                        for(int j=0;j<theme.Length;j++)if((!due||initialT[j]>0)&&(k<0||theme[j]>theme[k]))k=j;
                        if(k>=0&&theme[k]>0){
                            if(due||rng.Next(theme[k])<initialT[k]){initialT[k]--;themesBase--;}
                            left--;theme[k]--;
                            if(theme[k]>0&&rng.Next(active[k]-1)<theme[k]){
                                if(rng.Next(theme[k])<initialT[k]){initialT[k]--;themesBase--;}
                                left--;theme[k]--;
                            }
                        }
                        if(shared>0){
                            int before=shared;
                            for(int j=0;j<n;j++)used[j]=0;
                            int reserve=CardPace.Reserved(sharedBase,budget);
                            for(int j=0;j<3&&shared>0;j++){
                                bool initial=j<reserve;
                                bool protect=initial||j==0&&without>=CardBook.FreshInterval-1;
                                int grade;
                                if(protect){
                                    int[] pool=initial?initialS:missing;
                                    int r=rng.Next(initial?sharedBase:shared);grade=0;
                                    while(r>=pool[grade])r-=pool[grade++];
                                }else grade=(j==2?rare:regular)[rng.Next(100)];
                                if(missing[grade]>0&&(protect||grade==CardBook.CollectorGrade||rng.Next(all[grade]-used[grade])<missing[grade])){
                                    if(initial||rng.Next(missing[grade])<initialS[grade]){initialS[grade]--;sharedBase--;}
                                    missing[grade]--;shared--;left--;
                                }
                                used[grade]++;
                            }
                            without=before==shared?without+1:0;
                            if(without>maxDry)maxDry=without;
                        }
                        if(p>=CompanionPacks.Goal)Check(themesBase+sharedBase==0,"missed first print despite protection");
                    }
                    if(lastTen==0&&left<=10)lastTen=p;
                    if(left==0&&finished>horizon){
                        finished=(p+perDay-1)/perDay;
                        tail+=(p-lastTen)/(double)perDay;
                    }
                    if(stage<checkpoints.Length&&p==checkpoints[stage]*perDay)totals[stage++]+=left;
                    if(left==0&&(returning||add==0))break;
                    if(p>=360*perDay&&finished<=horizon)break;
                }
                if(finished<=horizon){done++;sum+=finished;}
                if(finished<=180)catch180++;
                if(finished<=360)catch360++;
                peak+=maxDry;finish[trial]=finished;
            }
            Array.Sort(finish);string[] gaps=Array.ConvertAll(totals,v=>(v/(double)count).ToString("F2"));
            Console.WriteLine("{0} x{1} +{2}/{3} n={4} mean={5:F2} p10/50/90={6}/{7}/{8} <=180={9:F2}% <=360={10:F2}% last10={11:F2} maxDry={12:F2} gaps={13}",
                returning?"back":"new",perDay,add,sharedAdd,count,done==count?sum/count:double.NaN,finish[count/10],finish[count/2],finish[count*9/10],
                100*catch180/count,100*catch360/count,add==0?tail/count:double.NaN,peak/count,string.Join(" ",gaps));
        }
        public void Report(int count){
            foreach(int rate in new[]{4,3,2,1}){
                Run(rate==4?count*10:count,rate,0,false,0);
                foreach(int batch in new[]{12,24,36}){
                    Run(count,rate,batch,true,batch/2);
                    Run(count,rate,batch,false,batch/2);
                    if(batch>12){
                        Run(count,rate,batch,true,6);
                        Run(count,rate,batch,false,6);
                    }
                }
            }
        }
    }
}
#endif
