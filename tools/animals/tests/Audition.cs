using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Pocket;

sealed partial class Effects
{
    internal byte[] LastClip(){
        string cue=AuditedClip;
        AuditedClip=null;
        if(cue==null)return null;
        byte[] wav;
        if(!players.TryGetValue(cue,out wav))throw new InvalidDataException("No bank member "+cue+"/"+soundProfile);
        return wav;
    }
    internal string CurrentSource{get{return familyVoice;}}
}
internal static partial class AnimalAudit
{
    static int ValidateSound(byte[] clip,string tag){
        Require(clip!=null&&clip.Length>480&&BitConverter.ToInt32(clip,24)==24000&&
            BitConverter.ToInt32(clip,40)==clip.Length-44,"No PCM "+tag);
        int top=0;
        for(int i=44;i<clip.Length;i+=2)top=Math.Max(top,Math.Abs((int)BitConverter.ToInt16(clip,i)));
        Require(top>54&&top<=28800,"Peak "+tag+" "+top);
        Require(BitConverter.ToInt16(clip,44)==0&&BitConverter.ToInt16(clip,clip.Length-2)==0,"Pop "+tag);
        return top;
    }
    // Validate biological groups independently of the recipe compiler.
    static string Expected(int id){
        if(id<16)return id==12||id>=14?"panda":"cat";
        if(id<34)return new[]{"fox","fox","dog","dog","rabbit","rabbit","rabbit","penguin","penguin","raccoon","raccoon","chick","fox","dog","raccoon","penguin","chick","chick"}[id-16];
        if(id<59)return new[]{"mouse","winter","campbell","robo","chinese"}[(id-34)/5];
        if(id<75)return new[]{"milk","milk","milk","milk","snake","corn","king","gecko","gecko","wall","frog","dart","pond","bee","butterfly","ladybird"}[id-59];
        if(id<89)return new[]{"ferret","ferret","ferret","weasel","weasel","duck","duck","parrot","parrot","parrot","sparrow","sparrow","crow","crow"}[id-75];
        return Effects.Recording(id);
    }
    static void Unique(Dictionary<string,string> tracks,string owner,byte[] pcm){
        string hash;
        using(var digest=System.Security.Cryptography.SHA256.Create())hash=Convert.ToBase64String(digest.ComputeHash(pcm));
        string old;
        if(tracks.TryGetValue(hash,out old)&&old!=owner)throw new InvalidDataException("Identical audio between "+old+" and "+owner);
        tracks[hash]=owner;
    }
    static void AudioChecks(){
        string folder=Path.Combine(dir,"sound");
        Directory.CreateDirectory(folder);
        int n=0,count=0,figures=0;
        var types=new HashSet<string>();
        var tracks=new Dictionary<string,string>();
        var sources=new Dictionary<string,string>();
        foreach(string key in typeof(Effects).Assembly.GetManifestResourceNames()){
            if(!key.StartsWith("pal-")||!key.EndsWith(".wav"))continue;
            using(var stream=typeof(Effects).Assembly.GetManifestResourceStream(key))
            using(var read=new BinaryReader(stream))Unique(sources,key,read.ReadBytes((int)stream.Length));
        }
        var watch=Stopwatch.StartNew();
        double now=1;
        var specs=new[]{"reply","left","right","double","land","wash","rub","happy","love","over","dizzy","nap","rise","step"};
        using(var mixer=new Effects(true)){
            mixer.SetVolume(35);
            var replies=new HashSet<string>();
            for(int id=0;id<Cat.CoatCount;id++){
                foreach(string key in specs){
                    string state="idle",cue=null;
                    bool voice=false;
                    int hit=0;
                    switch(key){
                        case "reply":voice=true;state="meow";break;
                        case "left":hit=1;break;
                        case "right":hit=2;break;
                        case "double":hit=3;break;
                        case "land":state="pounce";cue="drop";break;
                        case "wash":state="wash";cue="rub";break;
                        case "rub":state="knead";break;
                        case "happy":state="purr360";break;
                        case "love":state="pet";break;
                        case "over":state="roll";break;
                        case "dizzy":state="spinFall";break;
                        case "nap":state="sleep";break;
                        case "rise":state="wake";cue="chirp";break;
                        case "step":state="run";break;
                    }
                    mixer.PartnerStep(id,state,now,hit,voice,cue);
                    if(key=="step"){
                        Require(mixer.AuditedClip==null,"Short nudge triggered a footstep");
                        mixer.PartnerStep(id,state,now+.17,0,false,null);
                    }
                    string actual=mixer.AuditedClip;
                    var clip=mixer.LastClip();
                    Require(actual=="@"+key,"Wrong cue "+id+"/"+key+"/"+actual);
                    ValidateSound(clip,key);
                    string source=Effects.Recording(id);
                    Require(source==Expected(id),"Recording mismatch "+id+"/"+source);
                    Unique(tracks,source,clip);
                    if(key=="reply"){
                        replies.Add(Convert.ToBase64String(clip));
                        types.Add(source);
                    }
                    var a=AnimalBook.Get(id);
                    if(a!=null&&a.Gait==GaitType.Pear)Require(mixer.CurrentSource=="milk","Milk voice leaking");
                    if(a!=null&&a.Gait==GaitType.Leap)Require(mixer.CurrentSource=="frog","Pond voice leaking");
                    if(mixer.CurrentSource=="cat")Require(AnimalBook.Rig(id)!=Cat.RedPanda&&a==null,"Cat voice on a different animal");
                    File.WriteAllBytes(Path.Combine(folder,id+"-"+key+".wav"),clip);
                    now+=2;n++;
                }
            }
            count=replies.Count;
            Require(count>Cat.CoatCount-17,"Unintended sharing of calls");
            for(int k=0;k<=41;k++){
                if(k==2||k==3)continue;
                bool pair=k==41;
                var role=Partner.New(pair?Partner.Pair:k<25?Partner.Bubu:Partner.Balls,pair?0:k);
                Require(role.Valid,"Invalid figure "+k);
                foreach(Cue cue in Enum.GetValues(typeof(Cue))){
                    if((cue==Cue.Chase||cue==Cue.Settle)&&!pair)continue;
                    if((cue==Cue.Wow||cue==Cue.Grin)&&role.ArtId!=0)continue;
                    mixer.FigureCue(role,cue,now++);
                    string actual=mixer.AuditedClip;
                    var clip=mixer.LastClip();
                    ValidateSound(clip,"Doll"+k+"/"+cue);
                    Unique(tracks,"ensemble"+role.Kind,clip);
                    File.WriteAllBytes(Path.Combine(folder,"d"+k+"-"+actual.Substring(1)+".wav"),clip);
                    figures++;
                }
            }
            for(int n1=0;n1<Cat.CoatCount;n1++){
                int id=n1*37%Cat.CoatCount;
                mixer.PartnerStep(id,"knead",now,0,false,null);
                Require(mixer.AuditedClip=="@rub","Missing cross switch knead "+id);
                var before=mixer.LastClip();
                var expected=File.ReadAllBytes(Path.Combine(folder,id+"-rub.wav"));
                Require(Convert.ToBase64String(before)==Convert.ToBase64String(expected),"Stale effect "+id);
                now+=.021;
            }
            int old=0;
            foreach(int vol in new[]{0,15,35,65,100}){
                mixer.SetVolume(vol);
                mixer.PartnerStep(AnimalBook.StartId,"meow",now++,0,true,null);
                if(vol==0){
                    mixer.FigureCue(Partner.New(Partner.Balls,40),Cue.Wave,now++);
                    Require(mixer.LastClip()==null,"Muted");
                }else{
                    int top=ValidateSound(mixer.LastClip(),"volume");
                    Require(top>old,"Volume curve");
                    old=top;
                }
            }
        }
        Console.WriteLine("{0} original recordings, {1} distinct action clips. Cross-species duplicate checks passed.",sources.Count,tracks.Count);
        Console.WriteLine("PCM: {0} animal and {1} figure cues, {2} voice families, {3} distinct calls. 5 volume levels. {4:N1} ms.",n,figures,types.Count,count,watch.Elapsed.TotalMilliseconds);
    }
}
