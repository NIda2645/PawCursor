using System;
using System.IO;
using System.Runtime.InteropServices;
using Pocket;

internal static unsafe class Program
{
    static Simulation scene;
    [DllImport("PawApp", EntryPoint="PawLaunch", CallingConvention=CallingConvention.Cdecl)]
    static extern int Launch(delegate* unmanaged<Tick*, DisplayFrame*, int> next, int tickSize,
                             int displaySize, int smoke);

    [UnmanagedCallersOnly]
    static int Next(Tick* request, DisplayFrame* result)
    {
        // Never let a managed exception cross the AppKit event dispatch boundary.
        try
        {
            if (request == null || result == null) return -2;
            scene.Advance(*request);
            *result = scene.Render(*request);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return -1;
        }
    }
    static int Main(string[] args)
    {
        try
        {
            if (args.Length == 2 && args[0] == "--export-resources")
            {
                Catalog.Write(args[1]);
                return 0;
            }
            if (args.Length == 1 && args[0] is "--self-test" or "--stress-test")
            {
                Locale.VerifyAll(Cat.CoatCount, 12);
                MotionChecks.Verify();
                FusionChecks.Verify();
                MacChecks.Verify(args[0] == "--stress-test");
                Console.WriteLine("All coats, gallery entries, 30/60/120 Hz action, sound and Duo checks passed.");
                return 0;
            }
            if (!OperatingSystem.IsMacOS()) return 2;
            scene = new Simulation();
            return Launch(&Next, sizeof(Tick), sizeof(DisplayFrame),
                Array.IndexOf(args, "--smoke-test") >= 0 ? 1 : 0);
        }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
        finally { scene?.Dispose(); Art.Release(); Shelf.Release(); }
    }
}
