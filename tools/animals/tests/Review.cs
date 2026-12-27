using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Pocket;

internal static partial class AnimalAudit
{
    static void ContactSheet(){
        var names=new[]{"wash","knead","pounce","roll","spinFall","purr360","wake"};
        var times=new[]{82,109,30,35,235,147,170};
        for(int index=0;index<AnimalBook.Groups.Length;index+=4){
            using(var c=new Cat(2))
            using(var bmp=new Bitmap(7*166,4*175))
            using(var g=Graphics.FromImage(bmp))
            using(var font=new Font("Segoe UI",11,FontStyle.Regular,GraphicsUnit.Pixel)){
                g.Clear(Color.FromArgb(248,245,239));PenKit.Quality(g);
                for(int j=0;j<4&&index+j<AnimalBook.Groups.Length;j++){
                    var f=AnimalBook.Groups[index+j];int id=f.Presets[0];
                    PetLook v=PetLook.Original(id);v.Hat=HatType.Knit;v.Collar=CollarType.Scarf;c.Preview=v;
                    for(int i=0;i<names.Length;i++){
                        var p=Capture(id,names[i],times[i]);
                        Draw(c,g,id,p,80+i*166,j*175+135,1.01f,times[i]*.01);
                        g.DrawString(f.En+" / "+names[i],font,Brushes.DimGray,18+i*166,j*175+153);
                    }
                }
                bmp.Save(Path.Combine(dir,"moves-"+index+".png"),ImageFormat.Png);
            }
        }
    }
}
