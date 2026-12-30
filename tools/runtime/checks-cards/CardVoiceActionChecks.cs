#if PAW_CARD_LAB
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;

sealed partial class Effects
{
    internal string ObserveAction(int id,PetLook look,string state,double now,int hit,bool reply,string cue,bool quiet){
        if(!silent||worker!=null)throw new InvalidOperationException("Offline audio check required");
        AuditedClip=null;
        CardStep(id,look,state,now,hit,reply,cue,quiet);
        return AuditedClip;
    }
    internal byte[] ActionAudio(string key){return players["@"+key];}
    internal string ActiveVoice{get{return familyVoice;}}
}

internal static class CardVoiceActionChecks
{
    static void Need(bool ok,string why){if(!ok)throw new InvalidDataException(why);}
    static int WindowPeak(byte[] w,double from,double to){
        int start=44+(int)(from*24000)*2,end=Math.Min(w.Length,44+(int)(to*24000)*2),peak=0;
        for(int i=start;i<end;i+=2)peak=Math.Max(peak,Math.Abs((int)BitConverter.ToInt16(w,i)));
        return peak;
    }
    static void Timing(GroveKind kind,byte[] data){
        double lead=0;double[] hits;
        switch(kind){
            case GroveKind.Seal:lead=.36;hits=new[]{.36,.90,1.46,2.01};break;
            case GroveKind.Shark:lead=.31;hits=new[]{.31};break;
            case GroveKind.Octopus:lead=.56;hits=new[]{.56,1.21,1.78};break;
            case GroveKind.Jellyfish:lead=.39;hits=new[]{.39,1.27};break;
            case GroveKind.Axolotl:lead=.16;hits=new[]{.16,.51,1.74};break;
            case GroveKind.Turtle:lead=.14;hits=new[]{.14,1.08,1.83};break;
            default:return;
        }
        Need(WindowPeak(data,0,lead-.002)==0,"early "+kind);
        foreach(double hit in hits)Need(WindowPeak(data,hit,hit+.21)>64,"missing "+kind+" beat "+hit);
    }
    static readonly string[] slots={"left","right","double","step","wash","land","over","dizzy","rub","nap"};
    static int voiceCount,actionCount;
    static readonly Dictionary<string,string> used=new Dictionary<string,string>();
    static void Probe(Effects sound,SHA256 digest,TextWriter table,int id,PetLook look,string label){
        int p=Effects.Persona(look);string code=p==0?"base."+id:"card."+p;
        // Switch while the previous character was stretching; an unreset bank
        // would emit that character's landing before the first idle frame.
        Need(sound.ObserveAction(id,look,"idle",100,0,false,null,false)==null,"leaked release "+code);
        string bank=sound.ActiveVoice;
        Need(p==0?!bank.StartsWith("card."):bank==code,"wrong owner "+code);
        Need(sound.ObserveAction(id,look,"meow",100.01,0,true,null,false)=="@reply","reply "+code);
        Need(sound.ObserveAction(id,look,"meow",100.14,0,true,null,false)==null,"repeated voice "+code);
        Need(sound.ObserveAction(id,look,"walk",101,0,false,null,false)==null,"early movement "+code);
        Need(sound.ObserveAction(id,look,"walk",101.18,0,false,null,false)=="@step","movement "+code);
        Need(sound.ObserveAction(id,look,"run",101.28,0,false,null,false)==null,"repeated on run "+code);
        sound.ObserveAction(id,look,"idle",101.35,0,false,null,false);
        sound.ObserveAction(id,look,"walk",101.47,0,false,null,false);
        Need(sound.ObserveAction(id,look,"walk",101.72,0,false,null,false)==null,"contact cooldown "+code);
        for(int hit=1;hit<=3;hit++)Need(sound.ObserveAction(id,look,"idle",102+.22*hit,hit,false,null,false)
            =="@"+slots[hit-1],"contact "+code);
        Need(sound.ObserveAction(id,look,"knead",103,0,false,null,false)=="@rub","gesture "+code);
        var a=AnimalBook.Get(id);
        if(p==0&&a!=null){
            Timing(a.Guest,sound.ActionAudio("rub"));
            if(Grove.Swimmer(a.Guest)){
                var movement=sound.ActionAudio("step");
                Need(WindowPeak(movement,0,.7)<3900&&WindowPeak(movement,.7,5)==0,"long or loud water cue "+code);
            }
        }
        if(p==0&&a!=null&&a.Group=="birds"){
            sound.ObserveAction(id,look,"run",104,0,false,null,true);
            Need(sound.ObserveAction(id,look,"run",104.18,0,false,null,true)=="@wings","flying "+code);
        }
        foreach(string slot in slots){
            byte[] wav=sound.ActionAudio(slot);
            int peak=WindowPeak(wav,0,20);
            Need(peak>8&&peak<=28201&&BitConverter.ToInt16(wav,44)==0&&BitConverter.ToInt16(wav,wav.Length-2)==0,
                "bad endpoint or range "+code+" "+slot);
            string key=slot+":"+Convert.ToBase64String(digest.ComputeHash(wav));
            string prior;
            if(used.TryGetValue(key,out prior))throw new InvalidDataException(slot+" collision: "+code+" "+prior);
            used.Add(key,code);
            table.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}",code,label,bank,slot,(wav.Length-44)/48,peak);
            actionCount++;
        }
        Need(sound.ObserveAction(id,look,"stretch",105,0,false,null,false)=="@wash","stretch "+code);
        voiceCount++;
    }

    [STAThread] static int Main(string[] args){
        try{
            string root=AppDomain.CurrentDomain.BaseDirectory;
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dest=Path.GetFullPath(args[0]);Directory.CreateDirectory(dest);
            Outfits.Load(Path.Combine(dest,Guid.NewGuid().ToString("N")));
            using(var sound=new Effects(true))
            using(var digest=SHA256.Create())
            using(var log=new StreamWriter(Path.Combine(dest,"action-audio.tsv"),false,new UTF8Encoding(true))){
                log.WriteLine("code\tname\tbank\taction\tmilliseconds\tpeak");
                sound.SetVolume(100);
                for(int id=0;id<Cat.CoatCount;id++){
                    var animal=AnimalBook.Get(id);
                    Probe(sound,digest,log,id,PetLook.Original(id),animal==null?"native":animal.Label);
                }
                foreach(var extra in CardSeries.Extras()){
                    if(extra.Kind!=RewardKind.Myth&&!Rewards.NewFriend(extra.Kind))continue;
                    var card=extra.Sample();PetLook v;
                    Need(card.Resolve(out v),"unresolved "+card.Name);Probe(sound,digest,log,card.Id,v,card.Title);
                }
                Need(voiceCount==Cat.CoatCount+CardTide.Count+CardHome.Count+CardMyths.Count,"missing voice");
                sound.SetVolume(0);
                Need(sound.ObserveAction(0,PetLook.Original(0),"meow",108,1,true,null,false)==null,"muted");
            }
            Console.WriteLine("Action sound banks "+voiceCount+", distinct motion clips "+actionCount+", aquatic timing and swaps OK");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
#endif
