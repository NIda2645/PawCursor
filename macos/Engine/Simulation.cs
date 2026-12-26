using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Pocket;

// AppKit uses points. Both the model and the placement rectangle below use
// top-left origins in the current display's local coordinates. Only the final
// pixel buffer is scaled for Retina, so crossing displays cannot change speed.
[StructLayout(LayoutKind.Sequential)]
internal struct Tick
{
    public double Width, Height, Scale, X, Y, Delta, PinX, PinY;
    public int Kind, Id, Size, Spot, Flags, Buttons, Scroll, Action, Toy, Volume;
    public const int Stage = 1, Reset = 2, Inside = 4, Grab = 8, ToyPlay = 16;
    public readonly bool Has(int flag) => (Flags & flag) != 0;
}

[StructLayout(LayoutKind.Sequential)]
internal struct DisplayFrame
{
    public nint Pixels;
    public double Left, Top, Width, Height, Alpha;
    public int PixelWidth, PixelHeight, Stride, Sounds, Rest, Holding;
}

internal sealed class Simulation : IDisposable
{
    internal static readonly string[] Moves = {
        "wash", "knead", "pounce", "meow", "pawLeft", "pawRight", "pawBoth",
        "roll", "purr360", "spinFall", "sleep", "wake", "swats3"
    };
    readonly Effects audio = new(false);
    readonly Companions cast = new();
    Kitten kitten = new();
    Cat model;
    Bitmap frame;
    Graphics surface;
    Partner role;
    double time, sw, sh;
    int density;
    bool stage, started;
    Vec cursor;
    public string State => role.Kind == Partner.Cat ? kitten.state : cast.Actors.Actor(0).Playing.ToString();
    public bool Crossing => role.Duo && cast.Duet.Crossing;
    public Vec Foot => role.Kind == 0 ? new Vec(kitten.x, kitten.y) : cast.Actors.Actor(0).Foot;
    public Simulation() => cast.Sound += cue => audio.Doll(cue, time);

    public void Dispose()
    {
        surface?.Dispose(); frame?.Dispose(); model?.Dispose(); audio.Dispose();
    }
    void Prepare(int w, int h, int n)
    {
        if (w <= 0 || h <= 0 || w > 8192 || h > 8192 || (long)w*h > 10000000)
            throw new InvalidOperationException("Render bounds out of range");
        if (frame == null || frame.Width != w || frame.Height != h)
        {
            surface?.Dispose();
            frame?.Dispose();
            frame = new Bitmap(w, h);
            surface = Graphics.FromImage(frame);
            PenKit.Quality(surface);
        }
        if ((role.Kind == 0 || role.Duo) && (density != n || model == null))
        {
            model?.Dispose();
            model = new Cat(n);
            density = n;
        }
        surface.Clear(Color.Transparent);
    }

    static Partner Selection(in Tick q)
    {
        var p = Partner.New(q.Kind, q.Id);
        p.Spot = q.Spot; p.Size = q.Size;
        if (q.Spot == 4)
            p.Pin = new Point((int)Math.Round(q.PinX), (int)Math.Round(q.PinY));
        if (!p.Valid) throw new ArgumentOutOfRangeException(nameof(q.Id));
        return p;
    }
    double Zoom => stage ? role.Size switch { 0 => 1.16, 1 => 1.38, _ => 1.56 } : role.CatScale;
    public void Advance(in Tick input)
    {
        if (!double.IsFinite(input.Width + input.Height + input.X + input.Y + input.Delta + input.Scale) ||
            input.Width < 80 || input.Height < 80 || input.Width > 65536 || input.Height > 65536)
            throw new ArgumentOutOfRangeException(nameof(input.Width));
        double dt = Math.Clamp(input.Delta, .001, .06);
        time += dt;
        var pick = Selection(input);
        bool preview = input.Has(Tick.Stage), inside = input.Has(Tick.Inside);
        bool reset = !started || input.Has(Tick.Reset) || stage != preview || !role.Equals(pick) ||
            sw != input.Width || sh != input.Height;
        audio.SetVolume(input.Volume);
        sw = input.Width; sh = input.Height; role = pick; stage = preview;
        cursor = new Vec(Math.Clamp(input.X, 0, sw), Math.Clamp(input.Y, 0, sh));
        if (stage && !inside) cursor = new Vec(sw * .53, sh * .67);
        if (reset)
        {
            audio.Reset();
            if (role.Kind == Partner.Cat) kitten = new Kitten();
            else cast.Start(role, new RectangleF(0, 0, (float)sw, (float)sh), 1, cursor, stage);
            started = true;
        }
        int press = input.Buttons & 7;
        int action = input.Action - 1;
        if (role.Kind == 0)
        {
            double u = Zoom;
            double x = cursor.X, y = cursor.Y;
            if (stage)
            {
                x = inside ? Math.Clamp(x, sw*.22, sw*.78) : sw*.5-29.55*u;
                y = inside ? Math.Clamp(y, sh*.64, sh*.88) : sh*.791+11.07*u;
            }
            kitten.Step(new FrameInput {
                dt=dt, time=time, x=x, y=y, width=sw, height=sh, unit=u,
                press = press >= 3 ? 3 : press, scroll=input.Scroll,
                volume=0, busy=false, fastRest=false, toy=input.Toy,
                toyReaction=input.Has(Tick.ToyPlay), reset=reset, grab=input.Has(Tick.Grab),
                demo=(uint)action < Moves.Length ? Moves[action] : ""
            });
            audio.Step(kitten.state, time, role.Id==1, kitten.hit, kitten.voice, kitten.motionCue);
        }
        else
        {
            if (input.Buttons != 0 || input.Scroll != 0) cast.React(press, input.Scroll, cursor);
            if (action >= 0 && action <= 10) cast.Demo(action, cursor.X < sw*.5 ? -1 : 1);
            cast.Step(dt, cursor, !stage || inside);
        }
    }

    // Track the actors, not the pointer. A fast cursor move between opposite
    // corners should never create a full desktop-sized RGBA allocation.
    RectangleF Box(double scale)
    {
        if (stage) return new RectangleF(0,0,(float)sw,(float)sh);
        double l,r,t,b;
        if (role.Kind == 0)
        {
            double u = Zoom;
            l=kitten.x-119*u; r=kitten.x+119*u;
            t=kitten.y-171*u; b=kitten.y+71*u;
        }
        else
        {
            var scene=cast.Actors;
            double u=cast.Unit;
            var foot=scene.Actor(0).Foot;
            l=r=foot.X; t=b=foot.Y;
            for (int i=1; i<scene.Count; i++)
            {
                foot=scene.Actor(i).Foot;
                l=Math.Min(l,foot.X); r=Math.Max(r,foot.X);
                t=Math.Min(t,foot.Y); b=Math.Max(b,foot.Y);
            }
            l-=102*u; r+=102*u; t-=(role.Duo?300:216)*u; b+=43*u;
            if (role.Duo)
            {
                Vec cat=cast.Duet.CatFoot;
                l=Math.Min(l,cat.X-116*u); r=Math.Max(r,cat.X+116*u);
                t=Math.Min(t,cat.Y-165*u); b=Math.Max(b,cat.Y+68*u);
            }
        }
        // Quantize span, never origin. Reuse buffers during walks and jumps.
        int width = 32*(int)Math.Ceiling((r-l+8)/32);
        int height = 32*(int)Math.Ceiling((b-t+8)/32);
        return new RectangleF((float)(Math.Floor((l-4)*scale)/scale),
            (float)(Math.Floor((t-4)*scale)/scale), width, height);
    }
    public DisplayFrame Render(in Tick q)
    {
        double scale = Math.Clamp(q.Scale, 1, 2);
        var rect = Box(scale);
        int pw = (int)Math.Ceiling(rect.Width*scale), ph = (int)Math.Ceiling(rect.Height*scale);
        int sample = (stage || scale*Zoom>1.74) ? 3 : 2;
        Prepare(pw, ph, sample);
        int state=surface.Save();
        double alpha=1;
        try
        {
            surface.ScaleTransform((float)scale,(float)scale);
            surface.TranslateTransform(-rect.X,-rect.Y);
            if (role.Kind==0)
            {
                float u=(float)Zoom;
                double x=kitten.x, y=kitten.y;
                if (stage)
                {
                    x=sw*.5+64*Math.Tanh((x-sw*.5)/64);
                    y=sh*.791+8*Math.Tanh((y-sh*.791)/8);
                }
                surface.TranslateTransform((float)x,(float)y);
                surface.ScaleTransform(u,u);
                model.Draw(surface, role.Id, kitten.pose, time);
            }
            else
            {
                cast.Draw(surface, model);
                if (!stage) alpha=cast.OpacityAt(cursor,Math.Clamp(q.Delta,.001,.06))/255.0;
            }
        }
        finally { surface.Restore(state); }
        bool cat = role.Kind==0;
        bool sleep = cat ? kitten.state=="sleep" : cast.Actors.Sleeping && !role.Duo;
        bool calm = cat ? kitten.state is "sit" or "idle" or "lieDown" : cast.Calm;
        return new DisplayFrame {
            Pixels=frame.Pixels, Left=rect.Left, Top=rect.Top,
            Width=pw/scale, Height=ph/scale, Alpha=alpha, PixelWidth=pw, PixelHeight=ph,
            Stride=frame.Native.RowBytes, Sounds=audio.Take(),
            Rest=sleep?2:calm?1:0, Holding=cat && kitten.ball?1:0
        };
    }
    public Bitmap Picture => frame;
}
