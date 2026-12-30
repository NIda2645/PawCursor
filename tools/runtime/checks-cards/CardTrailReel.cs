#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using Pocket;

// Drive the real desktop movement model with a deterministic pointer path.
// One shared rendered pet keeps each lane on exactly the same contact timing.
internal static class CardTrailReel
{
    static readonly int[] Core={8,9,7,11,14,16};
    const int W=624,H=206;
    [STAThread] static int Main(string[] args){
        string folder=Path.GetFullPath(args[0]);Directory.CreateDirectory(folder);
        MediaStore.VerifyAll();
        PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
        Outfits.Load(Path.Combine(folder,Guid.NewGuid().ToString("N")));
        int[] values=Core;
        if(args.Length>1){
            string[] ids=args[1].Split(',');
            values=new int[ids.Length];
            for(int i=0;i<ids.Length;i++)values[i]=int.Parse(ids[i]);
        }
        var runs=new CardTrailRun[values.Length];
        for(int i=0;i<runs.Length;i++)runs[i]=new CardTrailRun();
        var kitten=new Kitten();
        using(var sheet=new Bitmap(W*2,H*((values.Length+1)/2)))
        using(var g=Graphics.FromImage(sheet))
        using(var animal=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var trail=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
        using(var scene=Graphics.FromImage(animal))
        using(var paint=Graphics.FromImage(trail))
        using(var model=new Cat(2))
        using(var ink=new CardTrailInk())
        using(var opaque=new ImageAttributes())
        using(var title=new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var light=new SolidBrush(Color.FromArgb(249,247,242)))
        using(var night=new SolidBrush(Color.FromArgb(35,42,59))){
            PenKit.Quality(g);PenKit.Quality(scene);PenKit.Quality(paint);
            var matrix=new ColorMatrix();matrix.Matrix33=198f/255;
            opaque.SetColorMatrix(matrix);
            var rect=new Rectangle(0,0,W,H);
            int id=1;
            const float unit=1.16f;
            for(int f=0;f<210;f++){
                double t=f/30.0;
                double span=Ease.Limit((t-.35)/2.15)-Ease.Limit((t-3.72)/2.18);
                int mx=(int)Math.Round(100+437*span);
                int my=(int)Math.Round(143+10*Math.Sin(span*5.8));
                var input=new FrameInput{time=t,dt=1.0/30,x=mx,y=my,width=W,height=H,unit=unit,
                    animal=id,reset=f==0,guided=true,tether=true,reach=38,gazeX=mx,gazeY=my,demo="",suppressIdle=true};
                kitten.Step(input);
                scene.ResetTransform();scene.Clear(Color.Transparent);
                scene.TranslateTransform((float)kitten.x,(float)kitten.y);scene.ScaleTransform(unit,unit);
                model.Draw(scene,id,kitten.pose,t);
                scene.Flush();
                if(f%24==0)Console.WriteLine("{0:F1}s {1} {2:F0} {3:F0}",t,kitten.state,kitten.x,kitten.y);
                for(int i=0;i<values.Length;i++){
                    int value=values[i],x=i%2*W,y=i/2*H;
                    bool dark=i%2==0;
                    var run=runs[i];
                    run.Advance(value,t,(float)kitten.x,(float)kitten.y,unit,1,kitten.state,f==0);
                    paint.Clear(Color.Transparent);
                    run.Paint(paint,ink,rect,t,new Point(mx,my),1);
                    paint.Flush();
                    g.FillRectangle(dark?night:light,x,y,W,H);
                    g.DrawString(CardTracks.Name(value),title,dark?light:night,x+20,y+12);
                    g.DrawImage(trail,new Rectangle(x,y,W,H),0,0,W,H,GraphicsUnit.Pixel,opaque);
                    g.DrawImageUnscaled(animal,x,y);
                }
                sheet.Save(Path.Combine(folder,f.ToString("000")+".png"),ImageFormat.Png);
            }
        }
        return 0;
    }
}
#endif
