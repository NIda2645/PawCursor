using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal sealed partial class Cat
{
    // A small nonverbal response just outside the face, clear of hats.
    void VoiceRipple(Graphics g,double alpha){
        double side=face.nose.x<-.13?-1:1;
        float x=(float)Ease.Bound(head.x+side*(IsWild?Pear?13.7:20.8:25.1),-78,78);
        float y=(float)Ease.Bound(head.y+(IsWild?3.6:5.4),-93,26);
        var st=g.Save();
        g.TranslateTransform(x,y);g.ScaleTransform((float)side,1);
        g.RotateTransform(-14);
        for(int i=0;i<2;i++){
            double q=Ease.Fraction(p.phase*1.55-i*.27);
            int opacity=(int)(Ease.Limit(alpha)*(.52+.48*Math.Sin(q*Math.PI))*239);
            float r=5.25f+i*5.3f+(float)q*2.1f;
            using(var white=new Pen(Color.FromArgb(opacity,255,251,229),4.65f))
            using(var ink=new Pen(Color.FromArgb(opacity,Color.FromArgb(seam)),1.98f)){
                white.StartCap=white.EndCap=ink.StartCap=ink.EndCap=LineCap.Round;
                g.DrawArc(white,-r,-r,2*r,2*r,-38,76);
                g.DrawArc(ink,-r,-r,2*r,2*r,-38,76);
            }
        }
        g.Restore(st);
    }
}
