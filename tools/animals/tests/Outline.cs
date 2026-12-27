using System;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using Pocket;

internal sealed partial class Cat
{
    internal unsafe int[] Raster(int id,Posture pose,bool direct){
        // Compare the actual backing samples, including the dirty area left
        // by the previous render. Surface coverage includes the costume.
        int[] dst=new int[320*320];
        using(var b=new Bitmap(320,320,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b)){
            fixed(int* pDst=dst){
                if(direct)DrawDirect((IntPtr)pDst,320,g,160,202,1,id,pose,.72);
                else {g.TranslateTransform(160,202);Draw(g,id,pose,.72);}
            }
        }
        return (int[])pixels.Clone();
    }
    internal void CheckRing(int id,Posture pose,bool direct){
        BodyOutline=true;var a=Raster(id,pose,direct);
        BodyOutline=false;var b=Raster(id,pose,direct);
        int edges=0,inset=0;
        for(int i=0;i<parts.Length;i++){
            if(parts[i]!=0){
                if(a[i]!=b[i]||b[i]==0)throw new InvalidDataException("Paint loss "+id);
                inset++;
            }else if(a[i]!=b[i]){
                if(b[i]!=0||a[i]!=border)throw new InvalidDataException("Stale outline "+id);
                edges++;
            }
        }
        if(inset<600||edges<105)throw new InvalidDataException("Missing outline "+id);
        BodyOutline=true;
        var c=Raster(id,pose,direct);
        for(int i=0;i<c.Length;i++)if(c[i]!=a[i])throw new InvalidDataException("Re-enable "+id);
    }
}
internal static partial class AnimalAudit
{
    static void CheckOutline(){
        var values=new int[18];values[14]=2;
        Require(Cat.ReadOutline(new int[0])&&Cat.ReadOutline(new int[17])&&!Cat.ReadOutline(values),"Outline migration");
        values[17]=1;Require(Cat.ReadOutline(values),"Preference lost");
        using(var cat=new Cat(2))for(int id=0;id<Cat.CoatCount;id++){
            var v=PetLook.Original(id);v.Hat=HatType.Knit;v.Collar=CollarType.Scarf;
            cat.Preview=v;
            Posture p=Pose(id,"sit",.61);
            p.yaw=-.36;
            foreach(bool direct in new[]{false,true})cat.CheckRing(id,p,direct);
        }
        Console.WriteLine("Outline: {0} pets, 2 render paths, toggles restore every covered sample",Cat.CoatCount);
    }
}
