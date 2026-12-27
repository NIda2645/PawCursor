using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

// Run next to a private copy of PawCursor.exe. Use the published assembly's
// own Studio drawing code without invoking the desktop entry point.
internal static class StudioBaseline
{
    const BindingFlags Static=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
    const BindingFlags Instance=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
    static readonly string[] Languages={"zh-CN","zh-TW","en","ja","ko"};
    static readonly string[] Families={"fox","birds","hamster","mustelid"};

    static void Check(bool condition,string message)
    {
        if(!condition)throw new InvalidDataException(message);
    }
    static void Verify(Assembly binary,bool reference)
    {
        var cat=binary.GetType("Cat",true);
        if(reference)
        {
            Check(binary.GetName().Version==new Version(2,3,0,0) && binary.GetType("PawCatalog")==null,
                "Expected the v2.3.0 Windows release.");
            Check((int)cat.GetField("CoatCount",Static).GetRawConstantValue()==89,
                "Expected all 89 original animal presets.");
            return;
        }
        binary.GetType("PawCatalog",true);
        binary.GetType("MediaStore",true).GetMethod("VerifyAll",Static).Invoke(null,null);
        var rust=binary.GetType("Cat+RasterNative",true);
        Check(rust.GetField("Active",Static).GetValue(null)!=null,
            "Rust rasterizer is unavailable. The managed fallback is not a valid comparison.");
        Check((int)cat.GetProperty("CoatCount",Static).GetValue(null,null)==89,
            "This baseline requires a clean catalog.");
    }
    static int GroupIndex(Array groups,string code)
    {
        for(int i=0;i<groups.Length;i++)
        {
            object group=groups.GetValue(i);
            if((string)group.GetType().GetField("Code",Instance).GetValue(group)==code)return i;
        }
        throw new InvalidDataException("Missing Studio family "+code);
    }
    static void Save(object result,string prefix,string family,float scale)
    {
        using(var bitmap=(Bitmap)result)
        {
            Check(bitmap.Width==(int)Math.Ceiling(984*scale) && bitmap.Height==(int)Math.Ceiling(650*scale),
                "Wrong canvas dimensions for "+prefix+family);
            bitmap.Save(prefix+family+".png",ImageFormat.Png);
        }
    }
    static void Capture(Assembly binary,string folder,int suite)
    {
        Type window=binary.GetType("StudioWindow",true);
        Type state=binary.GetType("StudioWindow+State",true);
        Type roster=binary.GetType("Roster",true);
        var groups=(Array)binary.GetType("AnimalBook",true).GetProperty("Groups",Static).GetValue(null,null);
        MethodInfo snapshot=window.GetMethod("Snapshot",Instance);
        MethodInfo open=window.GetMethod("OpenSpecies",Instance);
        MethodInfo frame=window.GetMethod("Frame",Instance);
        MethodInfo back=window.GetMethod("ShowSpecies",Instance);
        Directory.CreateDirectory(folder);
        using(var app=(Form)Activator.CreateInstance(window,true))
        {
            for(int language=0;language<Languages.Length;language++)
            foreach(bool dark in new[]{false,true})
            {
                if(suite!=language*2+(dark?1:0))continue;
                float scale=dark?1.25f:1f;
                string prefix=Path.Combine(folder,Languages[language]+(dark?"-dark125-":"-light100-"));
                object settings=Activator.CreateInstance(state,true);
                state.GetField("Book",Instance).SetValue(settings,Activator.CreateInstance(roster,true));
                state.GetField("Size",Instance).SetValue(settings,1);
                state.GetField("Lang",Instance).SetValue(settings,language);
                state.GetField("Dpi",Instance).SetValue(settings,scale);
                state.GetField("ArtReady",Instance).SetValue(settings,true);
                Save(snapshot.Invoke(app,new object[]{settings,0,dark}),prefix,"friends",scale);
                foreach(string family in Families)
                {
                    open.Invoke(app,new object[]{GroupIndex(groups,family)});
                    Save(frame.Invoke(app,new object[]{scale,dark}),prefix,family,scale);
                    back.Invoke(app,null);
                }
            }
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        try
        {
            Check(args.Length==3 && (args[0]=="reference" || args[0]=="runtime"),
                "Expected a role, an output directory and a locale/scale index.");
            string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PawCursor.exe");
            var binary=Assembly.LoadFrom(file);
            Verify(binary,args[0]=="reference");
            Capture(binary,args[1],int.Parse(args[2]));
            return 0;
        }
        catch(Exception error)
        {
            Console.Error.WriteLine(error.GetBaseException());
            return 1;
        }
    }
}
