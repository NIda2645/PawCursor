using System;
using SkiaSharp;

internal static class CursorToys
{
    public const int Default = 0, Laser = 1, Fish = 2, Yarn = 3, Feather = 4, Mouse = 5, Custom = 6, Count = 7;

    // AppKit draws the accessory beside the system cursor. These small vector
    // assets share the palette and proportions of src/CursorToys.cs.
    public static void Export(int id, string file)
    {
        using var b = new SKBitmap(128,128,SKColorType.Bgra8888,SKAlphaType.Premul);
        using var c = new SKCanvas(b);
        c.Clear(SKColors.Transparent);
        c.Scale(4);
        using var paint = new SKPaint { IsAntialias=true, StrokeJoin=SKStrokeJoin.Round, StrokeCap=SKStrokeCap.Round };
        void Shape(SKPath shape, string fill, string edge=null, float stroke=1.7f)
        {
            if (fill!=null)
            {
                paint.Color=SKColor.Parse(fill);
                paint.Style=SKPaintStyle.Fill;
                c.DrawPath(shape,paint);
            }
            if (edge!=null)
            {
                paint.Color=SKColor.Parse(edge);
                paint.Style=SKPaintStyle.Stroke;
                paint.StrokeWidth=stroke;
                c.DrawPath(shape,paint);
            }
        }
        void Draw(string path, string fill, string edge=null, float stroke=1.7f)
        {
            using var p=SKPath.ParseSvgPathData(path);
            Shape(p,fill,edge,stroke);
        }
        void Dot(float x, float y, float r, string fill, string edge=null, float stroke=1.7f)
        {
            using var p=new SKPath();
            p.AddCircle(x,y,r);
            Shape(p,fill,edge,stroke);
        }
        if (id is Fish or Mouse or Feather) { c.Translate(16,16); c.RotateDegrees(45); }
        switch(id)
        {
            case Default:
                Draw("M6 3 L6 26 L12 20 L16 29 L21 27 L17 18 L26 18 Z","#211F27","#FFFFFF",2);
                break;
            case Laser:
                Dot(16,16,14,"#28FF242B"); Dot(16,16,10,"#46FF282E");
                Dot(16,16,6,"#FF242B","#AFEC2025",2); Dot(16,16,3,"#FFF1EE");
                break;
            case Fish:
                Draw("M6 0L14 -6L12 0L14 6Z M-2 -4Q4 -11 6 -3Z","#F6A24D","#482610");
                Draw("M-14 0 C-9 -7 3 -7 9 0 C3 7 -9 7 -14 0Z","#FFCC72","#482610");
                Draw("M-5 -3 Q-2 0 -5 3 M0 -3L2 0 M4 -2L5 0",null,"#C07131",1.3f);
                Dot(-9,0,1.4f,"#211812"); Dot(-9,-.4f,.45f,"#FFFFFF");
                break;
            case Yarn:
                Draw("M15 25 C24 32 25 22 30 28",null,"#DB487E",2);
                Dot(15,15,11,"#F580AB","#61213A");
                Draw("M6 12 Q16 13 19 24 M10 7 Q22 12 23 19 M5 17 Q13 18 14 25 M17 9L21 6 M20 12L24 9",null,"#FFDCEB",1.5f);
                Draw("M8 9 Q16 10 21 21 M7 15 Q14 16 16 24 M23 15L25 13",null,"#BD3B75",1.4f);
                break;
            case Feather:
                Draw("M-14 0 Q-7 -9 2 -6 L0 -3 L5 -5 Q10 -4 12 0 Q9 7 -1 6 L0 3 L-4 6 Q-10 5 -14 0Z","#6ACCD0","#2C3A42");
                Draw("M-10 0 Q1 1 14 0",null,"#364F5D",3);
                Draw("M-10 0 Q1 1 14 0",null,"#FFFCEE",1.6f);
                break;
            case Mouse:
                Draw("M9 0 C18 5 10 -6 15 -6",null,"#EF88A6",1.9f);
                Draw("M-13 0 C-9 -6 3 -8 8 -5 Q13 0 8 5 C3 8 -9 6 -13 0Z","#C8CBD8","#343844");
                Dot(-2,-5,3.9f,"#B6BCCA","#343844"); Dot(-2,-5,2.4f,"#F9A6BC");
                Dot(-8,0,1.35f,"#201E25"); Dot(-13,0,1.8f,"#F67692","#343844",1.3f);
                break;
            case Custom:
                Draw("M5 5H27V27H5Z","#FFFFFF","#7859CC",2);
                Draw("M6 22 L12 15 L17 20 L22 13 L26 18 L26 26 L6 26Z","#BCA3FF");
                Dot(12,11,3,"#FAAE3C");
                break;
            default: throw new ArgumentOutOfRangeException(nameof(id));
        }
        Catalog.Png(b,file);
    }
}
