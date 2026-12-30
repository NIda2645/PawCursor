using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Diagnostics;

sealed partial class Effects
{
    internal string CurrentBank {get{return familyVoice;}}
    internal byte[] ReplyBytes {get{return players["@reply"];}}
    internal int AuditCardBank(){
        int count=0;
        foreach(var key in new[]{"reply","rise","left","right","double","step","land","wash","over","dizzy","rub","love","happy","nap"}){
            byte[] clip;
            if(!players.TryGetValue("@"+key,out clip))throw new InvalidDataException("Missing "+key);
            if(clip.Length<132||clip.Length>44+2*Hz*3||BitConverter.ToInt32(clip,24)!=Hz||
               BitConverter.ToInt16(clip,22)!=1||BitConverter.ToInt32(clip,40)!=clip.Length-44)throw new InvalidDataException("Bad "+key);
            int max=0;long power=0;
            for(int i=44;i<clip.Length;i+=2){
                int n=BitConverter.ToInt16(clip,i);power+=n*n;max=Math.Max(max,Math.Abs(n));
            }
            if(max<12||max>28201||power==0||BitConverter.ToInt16(clip,44)!=0||BitConverter.ToInt16(clip,clip.Length-2)!=0)
                throw new InvalidDataException(familyVoice+" clipped, blank or unfinished: "+key+" "+max);
            count++;
        }
        return count;
    }
}
internal static class CardVoiceChecks
{
    static void Assert(bool ok,string msg){if(!ok)throw new InvalidDataException(msg);}
    [STAThread] static int Main(string[] args){
        try{
            string root=AppDomain.CurrentDomain.BaseDirectory;
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            string dest=args.Length>0?Path.GetFullPath(args[0]):Path.Combine(root,"voice-check");
            Directory.CreateDirectory(dest);
            Outfits.Load(Path.Combine(dest,"isolated"));
            var ids=new HashSet<int>();var replies=new HashSet<string>();
            int total=0;
            double maxms=0;
            using(var sound=new Effects(true))
            using(var hash=SHA256.Create())
            using(var log=new StreamWriter(Path.Combine(dest,"levels.tsv"),false,System.Text.Encoding.UTF8)){
                log.WriteLine("id\tname\tcode\tseconds\tpeak dB\trms dB\tcold ms");
                sound.SetVolume(100);
                foreach(var e in CardSeries.Extras()){
                    if(e.Kind!=RewardKind.Myth&&!Rewards.NewFriend(e.Kind))continue;
                    var c=e.Sample();PetLook v;Assert(c.Resolve(out v),c.Name+" unresolved");
                    int persona=Effects.Persona(v);Assert(ids.Add(persona),"shared identity "+persona);
                    var sw=Stopwatch.StartNew();
                    sound.CardReply(c.Id,v);
                    sw.Stop();maxms=Math.Max(maxms,sw.Elapsed.TotalMilliseconds);
                    Assert(sound.CurrentBank=="card."+persona&&sound.AuditedClip=="@reply","wrong bank "+c.Name);
                    total+=sound.AuditCardBank();
                    var clip=sound.ReplyBytes;
                    string digest=Convert.ToBase64String(hash.ComputeHash(clip));
                    Assert(replies.Add(digest),"repeated clip "+c.Name);
                    int peak=0;long power=0;
                    for(int i=44;i<clip.Length;i+=2){int s=BitConverter.ToInt16(clip,i);peak=Math.Max(peak,Math.Abs(s));power+=s*s;}
                    double duration=(clip.Length-44)/48000.0;
                    double rms=10*Math.Log10(power/((clip.Length-44)/2.0)/(32768.0*32768.0));
                    log.WriteLine(string.Format(CultureInfo.InvariantCulture,"{0}\t{1}\t{2}\t{3:F3}\t{4:F2}\t{5:F2}\t{6:F3}",
                        c.Id,c.Title,persona,duration,20*Math.Log10(peak/32768.0),rms,sw.Elapsed.TotalMilliseconds));
                    if(Array.IndexOf(args,"--wav")>=0)File.WriteAllBytes(Path.Combine(dest,persona.ToString("000")+".wav"),clip);
                    sound.CardStep(c.Id,v,"walk",4,0,false,null);
                    sound.CardStep(c.Id,v,"walk",4.2,0,false,null);
                    Assert(sound.AuditedClip=="@step",c.Name+" movement");
                    sound.CardStep(c.Id,v,"meow",5,0,true,null);
                    Assert(sound.AuditedClip=="@reply"&&Object.ReferenceEquals(clip,sound.ReplyBytes),"active profile was rebuilt "+c.Name);
                    sound.CardStep(c.Id,v,"sit",6,1,false,null);
                    Assert(sound.AuditedClip=="@left",c.Name+" touch");
                    sound.CardStep(c.Id,PetLook.Original(c.Id),"meow",7,0,true,null);
                    Assert(!sound.CurrentBank.StartsWith("card."),"stale voice on base "+c.Name);
                }
                sound.SetVolume(0);sound.Tested.Clear();
                sound.CardReply(0,CardHome.Look(1));
                sound.CardStep(0,CardHome.Look(1),"meow",11,0,true,null);
                Assert(sound.Tested.Count==0,"muted voice");
                sound.SetVolume(15);sound.CardReply(CardHome.BaseId(1),CardHome.Look(1));sound.AuditCardBank();
            }
            Assert(ids.Count==CardMyths.Count+CardHome.Count+CardTide.Count,"missing companion");
            Console.WriteLine("Verified "+ids.Count+" unique voices / contact replies, "+total+" motion sounds, stock swaps, cache reuse and mute. Longest cold bank "+maxms.ToString("F2")+" ms");
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}
    }
}
