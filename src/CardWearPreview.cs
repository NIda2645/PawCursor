#if PAW_CARD_LAB
using System;
using System.Drawing;

internal static partial class CardWear
{
    // One small, reusable z-buffer per UI thread. Never alter the live cat's
    // posture, outline setting or cached outfit to display an inventory item.
    [ThreadStatic] static Cat mannequin;
    internal static void Preview(Graphics g,RectangleF r,bool head,int value,double time,bool still,bool studio=false){
        if(value<=0 || !Supports(head,value,0) || r.Width<=0 || r.Height<=0)return;
        if(mannequin==null)mannequin=new Cat(2);
        mannequin.OnPlinth=studio;
        try{mannequin.WearPreview(g,r,head,value,time,still);}finally{mannequin.OnPlinth=false;}
    }
    internal static void ReleasePreview(){
        if(mannequin==null)return;
        mannequin.Dispose();
        mannequin=null;
    }
}

internal sealed partial class Cat
{
    // Use the stock geometry and the same default dyes as the host black
    // cat. Move the attachment point to the centre of the empty preview.
    void ClassicWear(V root,bool top,int code,out double span,out double high){
        look=PetLook.Original(0);
        look.Hat=top?(HatType)code:HatType.None;
        look.Collar=top?CollarType.None:(CollarType)code;
        hatPaint=look.Colour(0,6);
        neckPaint=look.Colour(0,7);
        // The little two-leaf sprout and ribbon only occupy a few world
        // units on a pet. Enlarge the actual geometry before rasterising.
        headSize=!top?2.15:code==1?4.71:code==4?4.28:3.24;
        if(top){
            face=body.Turn(.09*Math.Sin(beat*1.15),0,0);
            if(look.Hat==HatType.Leaf){
                face=face.Turn(.34,-.26,.39);
                head=root-face.up*(16.25*headSize)-face.nose*6.4;
                span=20;high=2.35;
            }else if(look.Hat==HatType.Ribbon){
                head=root-face.Project(10.6,13.88,9.3)*headSize;
                span=22;high=0;
            }else{
                bool beret=look.Hat==HatType.Beret;
                head=root-face.Project(beret?-3.5:0,15.9,4.4)*headSize;
                span=32;high=beret?3.71:6.68;
            }
            Headwear();
        }else{
            // The outside is the same scarf, bow, bell or bandana. Open
            // the cloth behind it where the animal's neck usually sits.
            var ring=body.Turn(.1*Math.Sin(beat*.94),0,0);
            ClassicNeck(root,ring,19.1*headSize,headSize,look.Collar==CollarType.Bell,true);
            span=47;high=code==2?-1:code==3?-2.3:-5.5;
        }
    }

    internal void WearPreview(Graphics g,RectangleF area,bool top,int value,double time,bool still){
        Clear();
        // The postcard lens may have just drawn a bird or a hermit crab.
        // Their special brim sizes and ribbon offsets belong to the pet.
        animal=null;
        p=Posture.Stand();beat=still?.42:time;CardReduced=still;
        border=RGB(0x473860);seam=RGB(0x473860);
        body=Axes.Camera.Turn(top?-.22:-.18,top?-.12:-.06,.035);
        V root=new V(0,-56,0);
        // Use the standalone prop centre for each shelf thumbnail.
        double span,high,scale=2.15;
        if(value>=101){
            ClassicWear(root,top,value-100,out span,out high);
            scale=headSize;
        }else if(top){
            DressHead(new WearFrame(this,root,body,scale),value);
            span=value==6?44:value==1?28:value==2?34:39;
            high=value==7?6:value==8?3.38:value==5?3.4:value==3?5.9:value==1?9.1:8;
            if(value>10){span=value==24||value==26?46:41;high=value==11?6:value==23?12:9.5;}
            if(value>=27){
                span=value==28?46:value==31?43:value==32?40:39;
                high=value==31||value==33?6:value==27?7.6:value==32?12.6:value==29?10:11.3;
            }
        }else{
            DressNeck(new WearFrame(this,root,body,scale),19.1,value);
            span=(value==8||value==19)?78:53;
            high=-6;
        }
        float zoom=(float)(Math.Min(area.Width,area.Height)/(span*scale));
        var saved=g.Save();
        try{
            g.TranslateTransform(area.X+area.Width*.5f,area.Y+area.Height*.5f);
            g.ScaleTransform(zoom,zoom);
            g.TranslateTransform(0,(float)(56+high*scale));
            Paint(g);
        }finally{g.Restore(saved);}
    }
}
#endif
