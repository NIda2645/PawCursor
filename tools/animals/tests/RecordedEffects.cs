using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;

internal sealed class RecordedEffects:IDisposable
{
    public readonly Effects Mixer=new Effects(true);
    int limit;
    public int count;
    const int Hz=24000;
    readonly short[] samples;
    readonly List<string> log=new List<string>();
    public RecordedEffects(int duration){
        Mixer.SetVolume(85);samples=new short[Hz*duration];
    }
    public void Harvest(double start){
        string key=Mixer.AuditedClip;
        byte[] pcm=Mixer.LastClip();if(pcm==null)return;
        int k=(int)Math.Round(start*Hz);
        if(k<0||k>=samples.Length)throw new Exception("Sound cue outside the shot");
        if(k<limit){
            for(int i=0;i<160&&k+i<samples.Length;i++)samples[k+i]=(short)(samples[k+i]*(1-i/160.0));
            Array.Clear(samples,Math.Min(k+160,samples.Length),Math.Max(0,limit-k-160));
        }
        int n=Math.Min(samples.Length-k,(pcm.Length-44)/2);
        for(int i=0;i<n;i++){
            int mix=BitConverter.ToInt16(pcm,44+2*i)+samples[k+i];
            samples[k+i]=(short)Math.Max(-32100,Math.Min(32100,mix));
        }
        limit=k+n;
        count++;log.Add(start.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+" "+Mixer.CurrentSource+" "+key+" "+n);
    }
    public void Finish(string dir,string name){
        string root=Path.Combine(dir,name);
        if(log.Count<3)throw new InvalidDataException("Recorded audio missing");
        File.WriteAllLines(root+"-events.txt",log);
        using(var file=new BinaryWriter(File.Create(root+".wav"))){
            int bytes=samples.Length*2;
            file.Write(0x46464952);file.Write(36+bytes);file.Write(0x45564157);file.Write(0x20746D66);file.Write(16);
            file.Write((short)1);file.Write((short)1);file.Write(Hz);file.Write(Hz*2);file.Write((short)2);file.Write((short)16);
            file.Write(0x61746164);file.Write(bytes);
            foreach(short sample in samples)file.Write(sample);
        }
        var info=new ProcessStartInfo(Environment.GetEnvironmentVariable("PAW_REVIEW_ENCODER"),
            "-hide_banner -v error -y -i \""+root+"-images.mp4\" -i \""+root+".wav\" -map 0:v -map 1:a -c:v copy -c:a aac -ar 48000 -b:a 160k -movflags +faststart \""+root+".mp4\"");
        info.CreateNoWindow=true;info.UseShellExecute=false;
        using(var p=Process.Start(info)){p.WaitForExit();if(p.ExitCode!=0)throw new Exception("A/V export error.");}
    }
    public void Dispose(){Mixer.Dispose();}
}
