#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

// The ink styles stay selectable on every pet, however a water or flight
// phase must never emit alternating point contacts or reuse a land mark.
internal static class CardTrailWakeChecks
{
    static void Check(bool ok,string context){if(!ok)throw new InvalidOperationException(context);}
    static int Classify(){
        int original=0,water=0,hover=0,flight=0;
        for(int id=0;id<Cat.CoatCount;id++){
            var creature=AnimalBook.Get(id);
            if(creature==null)continue;
            var pose=Posture.Stand();
            AnimalMotion.Travel(creature,ref pose,.27,1,creature.Dash);
            var mode=CardTracks.Wake(id,0,0,pose);
            if(Grove.Swimmer(creature.Guest)){
                Check(mode==CardWake.Water,"native swimmer "+id);original++;
            }else if(AnimalMotion.Flying(creature,pose)){
                Check(mode==CardWake.Air,"native flyer "+id);flight++;
            }
        }
        for(int i=1;i<=CardMyths.Count;i++){
            var look=CardMyths.Look(i);
            var mode=CardTracks.Wake(CardMyths.BaseId(i),look.Buddy,look.Myth,null);
            if(CardMyths.Aquatic(i)){
                Check(mode==CardWake.Water,"myth swimmer "+i);water++;
            }else if(CardMyths.Floats(i)){
                Check(mode==CardWake.Air,"myth flyer "+i);hover++;
            }
        }
        int tide=0;
        for(int i=1;i<=CardTide.Count;i++){
            int id=CardTide.BaseId(i);
            var look=CardTide.Look(i);
            var pose=Posture.Stand();
            var a=AnimalBook.Get(id);
            if(a==null)continue;
            AnimalMotion.Travel(a,ref pose,.47,1,a.Dash);
            var mode=CardTracks.Wake(id,look.Buddy,look.Myth,pose);
            if(CardTide.Swims(i)){
                Check(mode==CardWake.Water,"real-time swimmer "+i);
                Check(CardTracks.Wake(id,look.Buddy,look.Myth,null)==mode,"swim sample "+i);
                tide++;
            }else if(i==CardTide.Hummer||i==CardTide.Dragonfly||i==CardTide.Luna||AnimalMotion.Flying(a,pose)){
                Check(mode==CardWake.Air,"real-time flyer "+i);flight++;
            }
        }
        Console.WriteLine("Swimmers: native {0}, myth {1}, tide {2}. Flyers: myth {3}, other {4}",original,water,tide,hover,flight);
        Check(tide>=18&&water>=6&&hover>=11,"expected card inventory");
        return original+water+tide;
    }
    static unsafe long Digest(Bitmap art){
        var bits=art.LockBits(new Rectangle(0,0,art.Width,art.Height),ImageLockMode.ReadOnly,art.PixelFormat);
        long digest=0;
        try{
            for(int y=0;y<art.Height;y++){
                uint* row=(uint*)((byte*)bits.Scan0+y*bits.Stride);
                for(int x=0;x<art.Width;x++){
                    if(row[x]>>24<32)continue;
                    Check(x>0&&x<art.Width-1&&y>0&&y<art.Height-1,"edge");
                    digest=unchecked(digest*37+row[x]+x*37+y);
                }
            }
        }finally{art.UnlockBits(bits);}
        return digest;
    }
    static void Runs(){
        int count=0;
        using(var image=new Bitmap(580,300,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(image))
        using(var ink=new CardTrailInk()){
            PenKit.Quality(g);
            var run=new CardTrailRun();
            var box=new Rectangle(0,0,image.Width,image.Height);
            for(int style=1;style<=CardTracks.Count;style++){
                long original=0;
                foreach(CardWake mode in Enum.GetValues(typeof(CardWake))){
                    for(int i=0;i<=60;i++){
                        float x=100+i*5,y=172+11*(float)Math.Sin(i*.075);
                        run.Advance(style,i/60.0,x,y,1.2f,1,"run",i==0,mode);
                        if(i==0)Check(run.Count==0,"replay retained contacts");
                        Check(run.Count<=CardTrailRun.Limit,"capacity");
                        if(i<45)continue;
                        Check(run.Count>=5,"missing trail");
                        for(int j=0;j<run.Count;j++){
                            var mark=run.At(j);
                            bool centered=mark.X==mark.MidX&&mark.Y==mark.MidY;
                            Check(centered==(mode!=CardWake.Ground||style>=27),"ground mark "+mode+" "+style);
                            if(mode==CardWake.Air||mode==CardWake.Water){
                                // Measure above the matching point of the
                                // projected tangent, also on a downward turn.
                                double theta=(mark.Angle-9*mark.Hand-90)*Math.PI/180;
                                double sample=mark.Time*60;
                                double travelX=100+sample*5-mark.MidX;
                                double projected=172+11*Math.Sin(sample*.075)-travelX*Math.Tan(theta);
                                Check(projected-mark.MidY>=24,"low wake "+style);
                            }
                        }
                        g.Clear(Color.Transparent);
                        run.Paint(g,ink,box,i/60.0,Point.Empty,1);
                        g.Flush();
                        long digest=Digest(image);
                        Check(digest!=0,"invisible "+style+" "+mode);
                        if(i==60){
                            if(mode==CardWake.Ground)original=digest;
                            else if(style<=3||style==13)Check(original!=digest,"stamped paw "+style);
                        }
                        count++;
                    }
                    run.Advance(style,1.016,403,169,1.2f,1,"run",false,mode==CardWake.Air?CardWake.Water:CardWake.Air);
                    Check(run.Count==0,"takeoff reused contacts");
                }
            }
        }
        Console.WriteLine("Checked {0} rendered frames with active marks",count);
    }
    static void Samples(string folder){
        int[] styles={1,2,3,13,8,28,29,32};
        string[] tags={"行走","游泳","飞行"};
        const int cell=367,step=93;
        using(var img=new Bitmap(154+cell*3,step*(styles.Length+1)))
        using(var g=Graphics.FromImage(img))
        using(var pen=new Pen(Color.FromArgb(42,146,218,233)))
        using(var type=new Font("Microsoft YaHei UI",19,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var dark=new SolidBrush(Color.FromArgb(27,49,72)))
        using(var pale=new SolidBrush(Color.FromArgb(231,244,239))){
            PenKit.Quality(g);g.Clear(Color.FromArgb(19,34,57));
            g.DrawString("同款足迹",type,pale,27,32);
            for(int col=0;col<3;col++)g.DrawString(tags[col],type,pale,308+cell*col,32);
            for(int row=0;row<styles.Length;row++){
                int style=styles[row],y=(row+1)*step;
                bool light=row%2==0;
                g.FillRectangle(light?pale:dark,0,y,img.Width,step);
                g.DrawString(CardTracks.Name(style),type,light?dark:pale,27,y+31);
                for(int col=0;col<3;col++){
                    int x=154+col*cell;
                    int id=col==0?1:CardTide.BaseId(col==1?CardTide.Humpback:CardTide.Hummer);
                    var look=col==0?Outfits.Saved[id]:CardTide.Look(col==1?CardTide.Humpback:CardTide.Hummer);
                    g.DrawLine(pen,x,y+8,x,y+step-8);
                    CardTracks.Preview(g,new RectangleF(x+13,y+7,cell-26,step-14),style,1.17,false,id,look);
                }
            }
            img.Save(Path.Combine(folder,"09-wakes.png"),ImageFormat.Png);
        }
    }
    [STAThread] static int Main(string[] args){
        try{
            string path=Path.GetFullPath(args[0]);Directory.CreateDirectory(path);
            MediaStore.VerifyAll();
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Companions")).Scan());
            Outfits.Load(Path.Combine(path,Guid.NewGuid().ToString("N")));
            Check(Classify()>0,"missing swimmers");Runs();Samples(path);return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
#endif
