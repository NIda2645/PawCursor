using System;
using System.Collections.Generic;
using Pocket;

// The Mac host owns playback. The simulation emits events at the same
// contacts as the Windows edition, including both passes of the face wash.
internal sealed class Effects : IDisposable
{
    internal static readonly string[] Names = {
        "meow","chirp","pat","tap","both","rub","drop","roll","fall","purr","sleep",
        "pop","love","tumble","land","cheer"
    };
    internal static readonly string[] Extras = Names[11..];
    public readonly HashSet<string> Tested = new();
    readonly bool testing;
    string previous = "", playing = "";
    double lastPat = -1, lastVoice = -1, lastSleep = -10, sleepStart, lastFoley = -2;
    int volume = 35, pending;
    public Effects(bool testing) => this.testing = testing;
    public void SetVolume(int gain) => volume = gain;
    void Play(string name)
    {
        if (volume <= 0) return;
        int id = Array.IndexOf(Names, name);
        if (id < 0) throw new InvalidOperationException(name);
        if (testing) Tested.Add(name);
        pending |= 1 << id;
        playing = name;
    }
    public void Stop()
    {
        if (playing.Length > 0) pending |= 1 << 16;
        previous = playing = "";
    }
    public void Reset()
    {
        Stop();
        lastPat = lastVoice = lastFoley = lastSleep = -10;
    }
    public int Take() { int x = pending; pending = 0; return x; }
    public void Doll(Cue cue, double now)
    {
        if (cue == Cue.Dizzy) { lastFoley=now; Play("fall"); return; }
        if (cue == Cue.Nap || now - lastFoley < (cue == Cue.None ? .245 : .105)) return;
        lastFoley = now;
        Play(cue switch
        {
            Cue.Love => "love", Cue.Tumble => "tumble", Cue.None => "land",
            Cue.Cheer or Cue.Wave => "cheer", _ => "pop"
        });
    }
    public void Step(string state, double now, bool chirp, int hit, bool voice, string motionCue)
    {
        if (state != previous)
        {
            if (playing == "sleep" || playing == "purr" || playing == "roll")
                Stop();
            if (previous == "stretch" && state != "spinFall")
                Play("drop");
            switch (state)
            {
                case "stretch":
                    Play("rub");
                    break;
                case "spinFall":
                    Play("fall");
                    break;
                case "roll":
                    Play("roll");
                    break;
                case "knead":
                case "purr360":
                case "pet":
                    Play("purr");
                    break;
                case "sleep":
                    sleepStart = now;
                    lastSleep = now - 4;
                    break;
                case "meow":
                    voice = true;
                    break;
            }
            previous = state;
        }
        if (motionCue != null && !voice && hit == 0)
            Play(motionCue);
        if (state == "sleep" && now - lastSleep > 3.5 && now - sleepStart < 14)
        {
            lastSleep = now;
            Play("sleep");
        }
        if (hit > 0 && now - lastPat > .105)
        {
            lastPat = now;
            Play(hit == 3 ? "both" : hit == 2 ? "tap" : "pat");
        }
        if (voice && now - lastVoice > .52)
        {
            lastVoice = now;
            Play(chirp ? "chirp" : "meow");
        }
    }
    public void Dispose() => Stop();
}
