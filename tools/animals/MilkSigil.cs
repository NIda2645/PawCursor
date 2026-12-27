using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

internal sealed partial class Cat
{
    // One belly motif, based on the first (simplest) supplied reference.
    // The two mirrored paths live in the surface's local coordinates.
    // Coverage mipmaps keep the cutouts legible at desktop sizes.
    static class MilkSigil
    {
        const int W=960,H=480;
        static readonly byte[][] coverage=Build();
        static byte[][] Build(){
            byte[][] data=new byte[6][];
            using(var image=new Bitmap(W,H,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(image)){
                g.SmoothingMode=SmoothingMode.AntiAlias;
                for(int s=-1;s<=1;s+=2){
                    g.ResetTransform();
                    g.TranslateTransform(W/2,H/2);g.ScaleTransform(s*4.7f,4.7f);
                    using(var heart=new GraphicsPath()){
                        heart.AddBezier(0,-5,8,-18,20,-6,10,3);
                        heart.AddBezier(10,3,6,6,2,7,0,11);
                        heart.CloseFigure();
                        g.FillPath(Brushes.White,heart);
                    }
                    using(var curl=new GraphicsPath()){
                        curl.AddBezier(0,-18,9,-34,34,-28,33,-11);
                        curl.AddBezier(33,-11,34,4,8,14,0,28);
                        curl.AddBezier(0,28,2,13,27,2,26,-10);
                        curl.AddBezier(26,-10,26,-20,12,-27,0,-13);
                        curl.CloseFigure();
                        g.FillPath(Brushes.White,curl);
                    }
                    using(var horn=new GraphicsPath()){
                        horn.AddBezier(15,-5,36,-28,51,-23,59,-45);
                        horn.AddBezier(59,-45,74,-37,86,-39,99,-48);
                        horn.AddLine(99,-48,82,-28);
                        horn.AddLine(82,-28,75,-35);
                        horn.AddLine(75,-35,78,-27);
                        horn.AddBezier(78,-27,60,-35,43,-21,34,-17);
                        horn.AddBezier(34,-17,27,-13,21,-5,15,-5);
                        g.FillPath(Brushes.White,horn);
                    }
                    using(var outer=new GraphicsPath()){
                        outer.AddBezier(24,-21,52,-34,65,-6,37,9);
                        outer.AddBezier(37,9,60,-18,32,-24,24,-16);
                        outer.CloseFigure();
                        g.FillPath(Brushes.White,outer);
                    }
                    using(var sweep=new GraphicsPath()){
                        sweep.AddBezier(0,42,0,16,49,11,62,-5);
                        sweep.AddBezier(62,-5,60,4,47,11,34,15);
                        sweep.AddBezier(34,15,22,22,9,24,0,42);
                        g.FillPath(Brushes.White,sweep);
                    }
                }
                g.ResetTransform();g.FillEllipse(Brushes.White,W/2-9,H-36,18,21);
                var rect=new Rectangle(0,0,W,H);
                var pixels=image.LockBits(rect,ImageLockMode.ReadOnly,image.PixelFormat);
                int[] raw=new int[W*H];
                try{Marshal.Copy(pixels.Scan0,raw,0,raw.Length);}finally{image.UnlockBits(pixels);}
                data[0]=new byte[raw.Length];
                for(int i=0;i<raw.Length;i++)data[0][i]=(byte)(raw[i]>>24);
            }
            for(int i=1;i<data.Length;i++){
                int w=W>>i,h=H>>i;var prev=data[i-1];
                data[i]=new byte[w*h];
                for(int j=0;j<h;j++)for(int x=0;x<w;x++){
                    int k=4*j*w+x*2;
                    data[i][j*w+x]=(byte)((prev[k]+prev[k+1]+prev[k+w*2]+prev[k+w*2+1]+2)>>2);
                }
            }
            return data;
        }
        internal static int Paint(int baseColor,int dye,double t,double y,double visible,int scale){
            if(visible<=0||Math.Abs(t)>.79||Math.Abs(y)>.999)return baseColor;
            // Longitude, not screen x: foreshorten naturally at the edges.
            double x=Math.Asin(t)/.936;
            int mip=scale<=1?5:scale<=2?4:3;
            int w=W>>mip,h=H>>mip;
            double a=(x*.5+.5)*(w-1),b=(.5-.5*y)*(h-1);
            int left=(int)a,row=(int)b,i=row*w+left;
            if(left<0||row<0||left>=w-1||row>=h-1)return baseColor;
            var m=coverage[mip];
            double alpha=Ease.Mix(Ease.Mix(m[i],m[i+1],a-left),Ease.Mix(m[i+w],m[i+w+1],a-left),b-row)/255;
            int color=Blend(dye,RGB(0x250d20),Ease.Ramp(Math.Abs(x),.44,.92)*.973);
            return Blend(baseColor,color,Math.Min(1,alpha*(scale<=1?1.64:1.23))*visible);
        }
    }
}
