#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

// Independent box integration for the moving packet print. Includes
// fractional offsets, strokes at the extreme edges and transparent padding.
internal static class CardJacketChecks
{
    static int[] Read(Bitmap b){
        int[] pixels=new int[b.Width*b.Height];
        var data=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        try{
            for(int y=0;y<b.Height;y++)
                Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),pixels,y*b.Width,b.Width);
        }finally{b.UnlockBits(data);}
        return pixels;
    }

    static void Integrate(int[] input,int w,int h,double x,double y,double width,double[] result){
        Array.Clear(result,0,4);
        double left=x-width/2,top=y-width/2,right=left+width,bottom=top+width;
        for(int i=Math.Max(0,(int)Math.Floor(top));i<h&&i<bottom;i++){
            double wy=Math.Min(bottom,i+1)-Math.Max(top,i);
            for(int j=Math.Max(0,(int)Math.Floor(left));j<w&&j<right;j++){
                double weight=wy*(Math.Min(right,j+1)-Math.Max(left,j))/(width*width);
                int p=input[i*w+j];
                for(int k=0;k<4;k++)result[k]+=weight*((p>>(k*8))&255);
            }
        }
    }

    static int samples,frames,worst;
    static double total;
    static void Verify(int w,int h,int outW,int outH){
        var random=new Random(478);
        using(var src=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
        using(var dest=new Bitmap(outW,outH,PixelFormat.Format32bppPArgb)){
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int a=x==0||y==0||x==w-1||y==h-1?255:random.Next(256);
                src.SetPixel(x,y,Color.FromArgb(a,random.Next(256),random.Next(256),random.Next(256)));
            }
            var input=Read(src);
            using(var m=new Matrix()){
                m.Scale(.42f,.42f);
                if(Cat.PrintInMotion(src,dest,m))throw new InvalidDataException("expected minification fallback");
                m.Scale(0,0);
                if(Cat.PrintInMotion(src,dest,m))throw new InvalidDataException("singular matrix");
            }
            foreach(float scale in new[]{.67f,.76f,.89f,1f,1.1125f,1.335f,1.78f,2.3f})
            foreach(float angle in new[]{0f,-8f,1.05f,2.7f,7.1f}){
                using(var m=new Matrix()){
                    m.Translate(1.25f+(angle<0?0:outH*.081f),3.14159f+scale);
                    m.Rotate(angle);m.Scale(scale,scale);
                    if(!Cat.PrintInMotion(src,dest,m))throw new InvalidDataException("missing motion sample");
                    int[] got=Read(dest);
                    m.Invert();
                    var expected=new double[4];
                    float[] f=m.Elements;
                    for(int y=0;y<outH;y++)for(int x=0;x<outW;x++){
                        if(w>200&&x%13!=0&&y%17!=0&&x>=6&&y>=6)continue;
                        double cx=2*((double)f[0]*x+(double)f[2]*y+f[4]);
                        double cy=2*((double)f[1]*x+(double)f[3]*y+f[5]);
                        Integrate(input,w,h,cx,cy,Math.Max(1,2.0/scale),expected);
                        int p=got[y*outW+x];
                        for(int k=0;k<4;k++){
                            int channel=(p>>(k*8))&255;
                            if(channel>((p>>24)&255))throw new InvalidDataException("not premultiplied");
                            int error=Math.Abs((int)Math.Round(expected[k])-channel);
                            worst=Math.Max(worst,error);
                            total+=error;samples++;
                        }
                    }
                    frames++;
                }
            }
        }
    }

    [STAThread] static int Main(string[] args){
        try{
            Verify(1,1,8,8);
            Verify(3,2,11,9);
            Verify(39,51,65,69);
            Verify(540,772,510,698);
            Console.WriteLine("Packet filter: {0} frames, {1} channel samples, max {2}/255, mean {3:F4}/255",frames,samples,worst,total/samples);
            if(worst>6||total/samples>.55)throw new InvalidDataException("sampling mismatch");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
#endif
