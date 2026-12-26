using System;
using System.Collections.Generic;
using System.IO;

// Exercise the actual BGRA transfer path in addition to the shared model
// checks. No system windows, audio devices or saved preferences are touched.
internal static unsafe class MacChecks
{
    static void Check(bool valid, string message)
    {
        if (!valid) throw new InvalidDataException("Frame: " + message);
    }

    static int VerifyFrame(in Tick q, in ImagePlane f, bool inspectAll)
    {
        Check(f.Pixels!=0 && f.PixelWidth>0 && f.PixelHeight>0 &&
              f.Stride>=f.PixelWidth*4 && f.Stride%4==0, "buffer layout");
        Check(double.IsFinite(f.Left+f.Top), "invalid origin or opacity");
        Check(Math.Abs(f.PixelWidth-q.Scale*f.Width)<.01 && Math.Abs(f.PixelHeight-q.Scale*f.Height)<.01,
            "point to pixel mapping");
        if (q.Has(Tick.Stage))
            Check(f.Width==q.Width && f.Height==q.Height && f.Left==0 && f.Top==0, "stage bounds");
        else
            Check(f.Width<1152 && f.Height<880, $"excessive overlay size {q.Kind}/{q.Id} {f.Width}x{f.Height} at {f.Left},{f.Top}");
        int n=inspectAll ? 1 : 3;
        int clear=0, solid=0, allowed=50, l=f.PixelWidth, r=-1, t=f.PixelHeight, b=-1;
        for (int y=0;y<f.PixelHeight;y+=n)
        {
            byte* row=(byte*)f.Pixels+y*f.Stride;
            for (int x=0;x<f.PixelWidth;x+=n)
            {
                byte* p=row+4*x;
                int a=p[3];
                if (p[0]>a || p[1]>a || p[2]>a) throw new InvalidDataException("Non-premultiplied BGRA");
                if (a==0) clear++;
                if (a>180) solid++;
                if (a>allowed) { l=Math.Min(x,l); r=Math.Max(x,r); t=Math.Min(y,t); b=Math.Max(y,b); }
            }
        }
        Check(clear>30 && solid>16, $"empty or opaque {q.Kind}/{q.Id}");
        return Math.Min(Math.Min(l,f.PixelWidth-1-r),Math.Min(t,f.PixelHeight-1-b));
    }

    static Tick Query(Partner p, bool stage, int size, int scale) => new Tick {
        Kind=p.Kind, Id=p.Id, Size=size, Spot=-1, Volume=35, Delta=1.0/60,
        Width=stage ? 356 : 1920, Height=stage ? 287 : 1080, Scale=scale,
        X=stage ? 182 : 960, Y=stage ? 175 : 540, Flags=Tick.Reset | (stage ? Tick.Stage : 0)
    };

    public static void Verify(bool thorough=false)
    {
        Check(sizeof(Tick)==120 && sizeof(ImagePlane)==56 && sizeof(DisplayFrame)==144, "interop sizes");
        CompanionChecks.Verify();
        var list=FusionChecks.Gallery();
        list.Add(Partner.New(Partner.Pair,0));
        using var sim=new Simulation();
        int count=0, audio=0;
        var clipped = new HashSet<string>();
        void Frame(Tick q)
        {
            sim.Advance(q);
            var frame=sim.Render(q);
            audio |= frame.Sounds;
            Check(frame.Alpha==1,"opacity");
            int margin=VerifyFrame(q,frame.Front,thorough);
            bool split=q.Kind==Partner.Pair && !q.Has(Tick.Stage);
            Check((frame.Back.Pixels!=0)==split, "wrong number of layers");
            if (split) margin=Math.Min(margin,VerifyFrame(q,frame.Back,thorough));
            if (margin==0) clipped.Add($"{q.Kind}/{q.Id}, size={q.Size}, stage={q.Has(Tick.Stage)}, pose={sim.State}");
            count++;
        }
        foreach (var p in list)
        {
            foreach (bool stage in new[]{true,false})
            {
                for (int size=thorough ? 0 : 1; size<=(thorough ? 2 : 1); size++)
                {
                    var q=Query(p,stage,size,(p.Id%2==0 || p.Group) ? 2 : 1);
                    Frame(q);
                    q.Flags &= ~Tick.Reset;
                    q.Buttons=p.Kind==0 ? 3 : 4;
                    sim.Advance(q);
                    q.Buttons=0;
                    for (int k=0;k<14;k++) sim.Advance(q);
                    Frame(q);
                    if (!stage && p.Figure && (p.Id==0 || p.Group))
                    {
                        for (int place=0;place<5;place++)
                        {
                            q.Spot=place; q.PinX=231; q.PinY=156;
                            Frame(q);
                            var pos=sim.Foot;
                            q.X=1710; q.Y=900;
                            for (int i=0;i<16;i++) sim.Advance(q);
                            Check((sim.Foot-pos).Length<1, "pinned actor moved");
                        }
                    }
                }
            }
        }
        Check((audio & (1<<4))!=0 && (audio & (1<<15))!=0,"missing click and wave audio");
        // Sweep opposite edges of a large screen. This catches accidental
        // allocations spanning both the cursor and a still-moving actor.
        foreach (var p in new[]{list[0],list[^2],list[^1]})
        {
            var q=Query(p,false,2,2);
            q.Width=6016; q.Height=3384;
            Frame(q);
            q.Flags=0;
            for (int i=0;i<180;i++)
            {
                q.X=(i/57)%2==0 ? 10:6006;
                q.Y=(i/34)%2==0 ? 15:3360;
                if (i%17==0) Frame(q); else sim.Advance(q);
            }
        }
        if (thorough)
        {
            foreach (var p in new[]{list[0],list[Cat.RedPanda],list[Cat.Cameo],list[Cat.CoatCount],list[^2],list[^1]})
            {
                for (int action=1;action<=(p.Kind==0 ? Simulation.Moves.Length : 11);action++)
                {
                    foreach (bool stage in new[]{true,false})
                    {
                        var q=Query(p,stage,2,1);
                        Frame(q);
                        q.Flags &= ~Tick.Reset;
                        audio=0;
                        for (int i=0;i<170;i++)
                        {
                            q.Action=i==4 ? action : 0;
                            if (i%9==0) Frame(q); else sim.Advance(q);
                        }
                        if (p.Kind==Partner.Cat && Simulation.Moves[action-1]=="meow")
                        {
                            int expected=p.Id==Cat.RedPanda ? 2 : 1;
                            Check((audio & 3)==expected, $"wrong call cue for {p.Id}, stage={stage}");
                        }
                    }
                }
            }
        }
        Check(clipped.Count==0, "cropped edges: "+string.Join(" | ",clipped));
        Console.WriteLine($"Renderer: {count} BGRA frames, {list.Count} selections, Retina scaling, pins and pointer jumps OK.");
    }
}
