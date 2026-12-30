#if PAW_CARD_LAB
using System;
using System.Drawing;

// Small foreground details and soft glows stay outside the face. All six
// scenes run from the model clock, including the motion-reduced card sample.
internal sealed partial class CardTrailInk
{
    void PearlShell(double t){
        float cycle=(float)Ease.Fraction(t*.317);
        float lift=(float)Ease.Window(cycle,.025,.21,.69,.94);
        float openShell=.12f+.88f*lift;
        float jewel=Ramp(.13f,.32f,cycle)*(1-Ramp(.56f,.82f,cycle));
        float height=5.31f+19.31f*jewel+2.73f*S(t*4.62)*jewel;
        g.TranslateTransform(44,-2.72f+.74f*S(t*1.82));
        MistOval(0x4ed8d4,0,2,24,5,111);
        Oval(0x1f7d9a,0,2,16,3.17f,91);
        g.ScaleTransform(1,openShell);
        Begin(-13,-.6f);
        Bend(-17,-4,-16,-8,-13,-9);Bend(-12,-14,-7,-13,-6,-14);
        Bend(-4,-18,4,-18,6,-14);Bend(9,-14,13,-13,13,-9);
        Bend(16,-9,17,-4,13,-.6f);Bend(7,3,-7,3,-13,-.6f);
        Shape(0xf492aa,0x914b7e,1.19f);
        for(int i=-3;i<=3;i++){
            float x=i*3.89f,y=-14.4f+.58f*i*i;
            Begin(i*.81f,-1);Bend(i*1.83f,-7.1f,x*.83f,y*.93f,x,y);
            Border(0xffcfb8,2.73f,226);Border(0xfff4cd,.88f);
        }
        g.ScaleTransform(1,1/openShell);
        Oval(0xb85f8a,0,.12f,14.34f,3.87f);
        Oval(0xfcede0,0,.2f,12.52f,2.7f);
        float r=5.78f*openShell;
        if(lift>.01f){
            MistOval(0xffcea4,0,-height,14,15,162);
            Dot(0xa474a6,0,-height,r+.74f);
            Dot(0x9adce4,0,-height,r);
            Dot(0xfbf4da,-.11f*r,-height-.12f*r,r*.86f);
            Dot(White,-r*.36f,-height-r*.4f,1.57f*openShell);
            Spark(White,r*.83f,-height-r*.72f,(2.14f+1.61f*S(t*7.12))*lift,0xf3b95e);
        }
        Begin(-14.1f,-.54f);Bend(-10.21f,5.27f,10.21f,5.27f,14.1f,-.54f);
        Bend(11.84f,8.26f,5.22f,8.59f,0,8.82f);Bend(-5.22f,8.59f,-11.84f,8.26f,-14.1f,-.54f);
        Shape(0xf5828d,0x9c4f7d,.98f);
        for(int j=-2;j<=2;j++)Dash(0xffcca5,1.11f,4.24f*j,4-.34f*j*j,3.71f*j,7.57f-.64f*j*j);
        for(int j=0;j<5;j++){
            float u=(float)Ease.Fraction(.76*t+j*.217);
            float x=(j%2==0?-1:1)*(12+4.72f*C(t*2.66+j));
            alpha=lift*(float)Ease.Window(u,0,.16,.59,1);
            Lens(x,-10-24*u,1.4f+.53f*(j%3),0x82e8ee,0x2876a6,207);
        }
    }
    void SoundWaves(float x,float y,double t){
        float cx=Math.Max(-8,Math.Min(8,x));
        float cy=Math.Max(-75,Math.Min(-16,y))+3;
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<3;i++){
                float f=(float)Ease.Fraction(t*1.62+.333333*i);
                float r=21+37*f;
                float h=r*(.67f+.046f*S(t*9.37));
                float from=s>0?-57:123;
                alpha=(float)Ease.Window(f,0,.098,.58,1);
                float left=cx-r,top=cy-h;
                g.DrawArc(Line(0x0b5f9d,4.23f,94),left,top,2*r,2*h,from,114);
                g.DrawArc(Line(0x20cbe3,2.74f,187),left,top,2*r,2*h,from,114);
                g.DrawArc(Line(0xcfffff,1.22f,249),left-.53f*s,top-.41f,2*r,2*h,from+7,94);
                float k=1.27f*S(t*4.83+i*1.7f);
                Lens(cx+s*r*C(k),cy+h*S(k),2.68f+1.07f*f,0x91fbff,0x2179be,207);
                Dot(White,cx+s*r*.641f,cy-h*.76f,1.21f);
            }
        }
    }
    void SeaSparkle(double t){
        for(int i=0;i<22;i++){
            float f=(float)Ease.Fraction(t*(.27+.039*(i%4))+i*.618);
            int side=i%2==0?-1:1;
            float x=side*(28.7f+22.6f*f+9.92f*S(i*1.21+t*1.32));
            float y=5.16f-57.1f*f+6.39f*C(i*1.41+t*1.92);
            float glow=.5f+.5f*S(i*4.12+t*4.11);
            float r=.84f+glow*1.58f;
            int rgb=i%4==0?0xa5fc8c:i%3==0?0x8aacff:0x38e8d7;
            alpha=(float)Ease.Window(f,0,.16,.68,1)*(.51f+.49f*glow);
            float w=3.86f*side*C(t*5.13+i*8.24);
            Begin(x,y);Bend(x-w,y+1.91f,x+.43f*w,y+4.96f,x+w,y+6.72f);
            Border(0x147ca4,1.47f,141);Border(rgb,.81f,238);
            MistOval(rgb,x,y,r*4.94f,r*4.94f,162);
            Oval(0x1372b7,x,y,r+.53f,1.38f*r+.53f,191);
            Oval(rgb,x,y,r,r*1.38f);
            Dot(0xf8ffe9,x-.27f*r,y-.34f*r,.57f*r);
            if(glow>.87f&&i%3==0)Spark(White,x,y,r*1.51f);
        }
    }
    void SkimmingFish(Posture p,double t){
        int side=Math.Sin(p.yaw)<0?-1:1;
        g.ScaleTransform(side,1);
        for(int j=0;j<2;j++){
            float u=(float)Ease.Fraction(t*(j==0?.76:.63)+.54*j);
            float x=-61.7f+29.3f*u+4.22f*j;
            float y=-7-4*u*(1-u)*(j==0?64:34)+3*j;
            float tilt=-49+94*u;
            alpha=(float)Ease.Window(u,0,.096,.83,1)*(j==0?1:.77f);
            g.TranslateTransform(x,y);g.RotateTransform(tilt);
            MistOval(0x49bce3,0,0,14,7,115);
            SilverFry(j==0?1.34f:.93f,2.13f*S(t*19+j*3.71),true);
            g.RotateTransform(-tilt);g.TranslateTransform(-x,-y);
            for(int k=0;k<6;k++){
                float v=Unit(u-.04f*(k+2));
                float dx=-61.7f+29.3f*v+4.22f*j-1.43f*k;
                float dy=-7-4*v*(1-v)*(j==0?64:34)+3*j+6+k*.79f;
                Lens(dx,dy,.74f+(5-k)*.29f,0x93f1ff,0x2789ba,218);
            }
        }
        alpha=1;
        g.TranslateTransform(-52,1);
        Ripple(12.3f+3.7f*S(t*6.92),0x157fae,0xbbffff,.88f);
    }
    void OrbitLenses(float x,float y,double t){
        float cx=Math.Max(-18,Math.Min(18,x));
        float cy=Math.Max(-89,Math.Min(-58,y-31));
        for(int pass=0;pass<2;pass++){
            for(int i=0;i<9;i++){
                double theta=t*3.31+i*(Math.PI*2/9);
                float side=C(theta),front=S(theta);
                if((front>0?1:0)!=pass)continue;
                float bx=cx+29.6f*side;
                float by=cy+8.8f*front+6.61f*S(t*2.87)*side;
                float radius=(i%3==0?6.84f:i%3==1?3.71f:2.14f)*(1+.24f*front);
                alpha=.79f+.21f*front;
                int c=i%3==0?0x88edff:i%3==1?0xb6a8ff:0x7affdb;
                MistOval(c,bx,by,1.86f*radius,1.86f*radius,101);
                Lens(bx,by,radius,c,0x4279ab,(float)(206+34*S(theta)));
            }
        }
        for(int j=0;j<3;j++){
            float u=(float)Ease.Fraction(t*.93+j*.33);
            float bx=cx+27*C(t*.94+j*2.37);
            alpha=(float)Ease.Window(u,0,.12,.64,1);
            Lens(bx,cy-2-21*u,1.52f+1.11f*u,0x8aeaee,0x7d6acc,203);
        }
    }
    void SurfaceLight(float headY,double t){
        float source=Math.Max(-107,Math.Min(-88,headY-46.28f))+1.36f*C(t*1.42);
        float tilt=12*S(t*.76);
        for(int j=0;j<6;j++){
            float x=(j-2.5f)*11.94f+4.21f*C(t*1.76+j*1.82);
            float top=source+3.71f*S(t*1.63+j*1.46);
            float width=2.86f+1.93f*S(t*2.08+j);
            float dx=tilt+x*.53f;
            int rgb=j%3==0?0x35e9c4:0x28bafa;
            for(int k=0;k<5;k++){
                float f=(k+1)*.2f;
                float reach=(73+.24f*Math.Abs(x))*f;
                Begin(x-width,top);To(x+width,top);To(x+width*(1+f*1.73f)+dx*f,top+reach);
                To(x-width*(1+f*1.73f)+dx*f,top+reach);
                Shape(rgb,-1,0,7);
            }
            MistOval(rgb,x,top,width*4.38f,6.14f,95);
        }
        for(int k=0;k<3;k++){
            float offset=3.67f*k;
            for(int i=0;i<4;i++){
                float x=-41.4f+i*20.7f;
                float a=4.72f*S(t*1.92+i*1.56+k*.78);
                float b=4.72f*S(t*1.92+(i+1)*1.56+k*.78);
                float y=source+offset;
                Begin(x,y+a);Bend(x+6.9f,y+a+1.47f*b,x+13.8f,y+b+1.47f*a,x+20.7f,y+b);
                Border(k==0?0x2182ae:0x1e9cca,3.61f,94);
                Border(k==2?0xa2f5e8:0xc8ffff,1.12f,211);
            }
        }
        for(int j=0;j<26;j++){
            float u=(float)Ease.Fraction(j*.618+t*(.19+.056*(j%3)));
            float x=(j%2==0?-1:1)*(22.36f+26.81f*u+6.14f*S(t*1.78+j));
            float y=source+u*(76.6f+5.52f*C(j*6.63));
            alpha=(float)Ease.Window(u,0,.17,.79,1);
            if(j%4==0){
                MistOval(0x74eeee,x,y,6,6,112);Spark(0xcbffff,x,y,2.83f,0x318eac);
            }else Dot(j%2==0?0x2ecada:0xbffff5,x,y,1.67f+.73f*C(t*4.86+j),196);
        }
    }
}
#endif
