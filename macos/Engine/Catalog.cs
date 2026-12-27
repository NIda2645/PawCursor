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

    public static void Write(string target,bool hot=false)
    {
        Directory.CreateDirectory(target);
        using (var fileStream = File.Create(Path.Combine(target,"Catalog.json")))
        using (var json = new Utf8JsonWriter(fileStream))
        {
            json.WriteStartObject();
            List(json, "languages", Locale.NativeNames);
            List(json, "sounds", Effects.Names);
            var gallery = FusionChecks.Gallery();
#if PAW_PACKS
            json.WriteStartObject("packKeys");
            for(int id=PawCatalog.BuiltInCount;id<Cat.CoatCount;id++)
                json.WriteString(id.ToString(System.Globalization.CultureInfo.InvariantCulture),PawCatalog.KeyFor(id));
            json.WriteEndObject();
#endif
            json.WriteStartArray("groups");
            foreach(var group in AnimalBook.Groups)
            {
                json.WriteStartObject();
                json.WriteString("key",group.Code);
                json.WriteString("zh",group.Zh);
                json.WriteString("en",group.En);
                json.WriteStartArray("lines");
                foreach(var ids in AnimalBook.Lines(group))
                {
                    var item=AnimalBook.Get(ids[0]);
                    json.WriteStartObject();
                    json.WriteString("zh",group.Tabs?PartnerTitles.Breed(item,0):group.Zh);
                    json.WriteString("en",group.Tabs?PartnerTitles.Breed(item,2):group.En);
                    json.WriteStartArray("ids");
                    foreach(int id in ids)json.WriteNumberValue(id);
                    json.WriteEndArray();
                    json.WriteEndObject();
                }
                json.WriteEndArray();
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteStartObject("styles");
            foreach(var p in gallery)NativeLook.Export(json,p);
            json.WriteEndObject();
            json.WriteStartArray("locales");
            for (int language=0;language<Locale.Count;language++)
            {
                var w = new Words(language);
                var l = Locale.Get(language);
                json.WriteStartObject();
                string[] family=w.Families;
                family[0]=language switch { 0=>"小伙伴", 1=>"小夥伴", 3=>"仲間", 4=>"친구", _=>"Friends" };
                List(json, "family", family);
                List(json, "cat", l.Coats);
                json.WriteStartArray("petMoves");
                for(int id=0;id<Cat.CoatCount;id++)
                {
                    json.WriteStartArray();
                    for(int k=0;k<Simulation.Moves.Length;k++)
                        json.WriteStringValue(PartnerTitles.Action(id,k,language));
                    json.WriteEndArray();
                }
                json.WriteEndArray();
                json.WriteStartArray("prints");
                for(int k=0;k<=(int)PrintType.Wingmark;k++)
                    json.WriteStringValue(PartnerTitles.Print(k,language));
                json.WriteEndArray();
                List(json, "bubu", gallery.Where(p=>p.Kind==1).Select(w.Name).ToArray());
                List(json, "balls", gallery.Where(p=>p.Kind==2).Select(w.Name).ToArray());
                List(json, "duo", [w.PairTitle]);
                json.WriteString("chirp",w.Chirp);
                json.WriteString("tailHug",w.TailHug);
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
#if PAW_PACKS
        if(hot)
        {
            for(int i=PawCatalog.BuiltInCount;i<Cat.CoatCount;i++)
            {
                using var portrait=AnimalBook.Portrait(i,PetLook.Original(i),-.58);
                Png(portrait.Native,Path.Combine(target,$"partner-0-{i}.png"));
            }
            return;
        }
#endif
        var assembly=typeof(Catalog).Assembly;
        for (int i=0; i<Effects.Names.Length; i++)
        {
            string name = Effects.Names[i]+".wav";
            using Stream input = i>=11 ? new MemoryStream(Foley.Synthesize(i-11),false) :
#if PAW_SPLIT
                MediaStore.Open(name);
#else
                assembly.GetManifestResourceStream(name) ?? throw new InvalidDataException(name);
#endif
            using var output = File.Create(Path.Combine(target,name));
            input.CopyTo(output);
        }
        foreach(var p in FusionChecks.Gallery())
        {
            string file = Path.Combine(target, $"partner-{p.Kind}-{p.Id}.png");
            if (p.Kind==0)
            {
                using var portrait=AnimalBook.Portrait(p.Id);
                Png(portrait.Native,file);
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
        foreach(string name in new[]{"AppIcon.png","TrayTemplate.png"})
        {
            using var input=assembly.GetManifestResourceStream(name);
            using var output=File.Create(Path.Combine(target,name));
            input.CopyTo(output);
        }
    }

    static void List(Utf8JsonWriter w, string key, string[] labels)
    {
        w.WriteStartArray(key);
        foreach(var s in labels) w.WriteStringValue(s);
        w.WriteEndArray();
    }

}
