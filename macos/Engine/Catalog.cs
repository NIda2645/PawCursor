using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using Pocket;
using SkiaSharp;

internal static class Catalog
{
    public static void Png(SKBitmap bitmap, string file)
    {
        using var data = bitmap.Encode(SKEncodedImageFormat.Png, 95);
        using var output = File.Create(file);
        data.SaveTo(output);
    }

    public static void Write(string target)
    {
        Directory.CreateDirectory(target);
        using (var fileStream = File.Create(Path.Combine(target,"Catalog.json")))
        using (var json = new Utf8JsonWriter(fileStream))
        {
            json.WriteStartObject();
            List(json, "languages", Locale.NativeNames);
            List(json, "sounds", Effects.Names);
            json.WriteStartArray("locales");
            var gallery = FusionChecks.Gallery();
            for (int language=0;language<Locale.Count;language++)
            {
                var w = new Words(language);
                var l = Locale.Get(language);
                json.WriteStartObject();
                List(json, "family", w.Families);
                List(json, "cat", l.Coats);
                List(json, "bubu", gallery.Where(p=>p.Kind==1).Select(w.Name).ToArray());
                List(json, "balls", gallery.Where(p=>p.Kind==2).Select(w.Name).ToArray());
                List(json, "duo", [w.PairTitle]);
                json.WriteString("chirp",w.Chirp);
                List(json, "catMove", [..l.StudioActions,l.QuickChips[2]]);
                List(json, "figMove", [..w.Moves, w.Normal]);
                List(json, "toy", l.Cursors);
                List(json, "places", w.Modes);
                List(json, "distances", w.Distances);
                json.WriteString("distance",w.FollowSpace);
                json.WriteString("nearby",w.FindSpace);
                json.WriteString("shapeOnly",w.ShapeOnly);
                json.WriteString("sampleHint",w.SampleHint);
                json.WriteString("localHint",w.LocalHint);
                json.WriteString("sampleIdle",w.SampleIdle);
                json.WriteString("sampleFailed",w.SampleFailed);
                json.WriteString("sampleReady",w.SampleReady);
                json.WriteString("cooling",w.SampleCool);
                json.WriteString("samples",w.SampleCount);
                json.WriteString("chase",w.ChaseHint);
                json.WriteString("mode",w.Mode); json.WriteString("park",w.Park);
                json.WriteString("smartTip",w.SmartTip); json.WriteString("playTip",w.PlayTip);
                json.WriteString("parkTip",w.ParkTip); json.WriteString("reduce",w.Reduce);
                json.WriteString("testSound",w.TrySound); json.WriteString("mutedAll",w.MutedAll);
                json.WriteString("silentGroup",w.SilentGroup); json.WriteString("pauseKey",w.PauseKey);
                json.WriteString("instant",w.AutoApply); json.WriteString("fullscreen",w.Fullscreen);
                json.WriteString("trySize",w.TrySize); json.WriteString("backToStudio",w.GoBack);
                List(json, "sizes", l.Sizes);
                List(json, "keys", w.Keys);
                List(json, "tabs", [w.Partners,w.Actions,w.Pointer,w.Settings]);
                json.WriteString("preview",w.Preview); json.WriteString("live",w.Live);
                json.WriteString("select",w.Select); json.WriteString("show",w.Show);
                json.WriteString("pause",w.Pause); json.WriteString("resume",w.Resume);
                json.WriteString("back",w.Switch); json.WriteString("paused",w.Paused);
                json.WriteString("quit",l.Quit); json.WriteString("mute",w.MuteAll);
                json.WriteString("audio",w.Audio); json.WriteString("volumeTip",w.SoundTip);
                json.WriteString("size",w.Label); json.WriteString("place",w.Place);
                json.WriteString("choose",w.Title); json.WriteString("groupTip",w.GroupTip);
                json.WriteString("duoTip",w.PairTip); json.WriteString("language",l.LanguageSection);
                json.WriteString("yarn",l.YarnLabel); json.WriteString("trail",l.LaserTrailLabel);
                json.WriteString("reaction",l.ToyReactionLabel); json.WriteString("random",l.RandomCoat);
                json.WriteString("catTip",w.CatHint); json.WriteString("openFile",l.CursorImport);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteEndObject();
        }
        var assembly=typeof(Catalog).Assembly;
        for (int i=0; i<Effects.Names.Length; i++)
        {
            string name = Effects.Names[i]+".wav";
            using Stream input = i>=11 ? new MemoryStream(Foley.Synthesize(i-11),false) :
                assembly.GetManifestResourceStream(name) ?? throw new InvalidDataException(name);
            using var output = File.Create(Path.Combine(target,name));
            input.CopyTo(output);
        }
        foreach(var p in FusionChecks.Gallery())
        {
            string file = Path.Combine(target, $"partner-{p.Kind}-{p.Id}.png");
            if (p.Kind==0)
            {
                using var input = assembly.GetManifestResourceStream($"cat{p.Id}.png");
                using var output = File.Create(file);
                input.CopyTo(output);
            }
            else
            {
                using var b = new Bitmap(288,288);
                using var g=Graphics.FromImage(b);
                PenKit.Quality(g);
                Shelf.Paint(g,p.Id,144,144,p.Group?72:288);
                Png(b.Native,file);
            }
        }
        for (int i=0; i<CursorToys.Count; ++i)
            CursorToys.Export(i,Path.Combine(target,$"toy-{i}.png"));
        Icon(Path.Combine(target,"AppIcon.png"));
    }

    static void List(Utf8JsonWriter w, string key, string[] labels)
    {
        w.WriteStartArray(key);
        foreach(var s in labels) w.WriteStringValue(s);
        w.WriteEndArray();
    }

    static void Icon(string path)
    {
        using var b = new Bitmap(1024,1024);
        using var g = Graphics.FromImage(b);
        PenKit.Quality(g);
        var c=g.Canvas;
        using var paint = new SKPaint { IsAntialias=true };
        var rect=SKRect.Create(92,92,840,840);
        using (var blur=SKMaskFilter.CreateBlur(SKBlurStyle.Normal,19))
        {
            paint.Color=new SKColor(68,32,19,65);
            paint.MaskFilter=blur;
            c.DrawRoundRect(SKRect.Create(92,108,840,840),189,189,paint);
            paint.MaskFilter=null;
        }
        using (var gradient=SKShader.CreateLinearGradient(new SKPoint(268,92),new SKPoint(685,932),
            [new SKColor(255,195,98),new SKColor(255,133,58),new SKColor(232,73,23)],
            [0f,.5f,1f],SKShaderTileMode.Clamp))
        {
            paint.Color=SKColors.White;
            paint.Shader=gradient;
            c.DrawRoundRect(rect,189,189,paint);
            paint.Shader=null;
        }
        paint.Color=new SKColor(255,255,255,108);
        paint.Style=SKPaintStyle.Stroke; paint.StrokeWidth=6;
        c.DrawRoundRect(SKRect.Create(96,96,832,832),185,185,paint);
        using (var cat=new Cat(8))
        {
            int state = g.Save();
            g.TranslateTransform(439,784);
            g.ScaleTransform(6.82f,6.82f);
            cat.Draw(g,0,Moves.Sit(.8,false),.8);
            g.Restore(state);
        }
        using var arrow=new SKPath();
        arrow.MoveTo(640,521); arrow.LineTo(849,682); arrow.LineTo(757,693);
        arrow.LineTo(810,804); arrow.LineTo(745,836); arrow.LineTo(693,724);
        arrow.LineTo(630,786); arrow.Close();
        paint.StrokeJoin=SKStrokeJoin.Round;
        paint.Color=new SKColor(48,28,32,234); paint.StrokeWidth=38;
        c.DrawPath(arrow,paint);
        paint.Color=SKColors.White; paint.StrokeWidth=9; c.DrawPath(arrow,paint);
        paint.Style=SKPaintStyle.Fill; c.DrawPath(arrow,paint);
        Png(b.Native, path);
    }
}
