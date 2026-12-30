#if PAW_CARD_LAB
using System;
using System.Drawing;

internal sealed partial class CardTrailInk
{
    // Follow the swimmer's path in world space, including tight bends.
    // Each end uses its own tangent and age, shared by adjacent sections.
    void CurrentSplit(float dx,float dy,double time,int number,float a0,float a1,float t0,float t1){
        float a=alpha;
        for(int s=-1;s<=1;s+=2){
            double f=time*5.09+s*1.59;
            float l=s*(1.27f+16.83f*Ramp(0,.82f,a0)+1.27f*Sin(f-(number-1)*1.24));
            float r=s*(1.27f+16.83f*Ramp(0,.82f,a1)+1.27f*Sin(f-number*1.24));
            float x0=-l*Sin(t0),x1=dx-r*Sin(t1);
            float y0=.76f*l*Cos(t0),y1=dy+.76f*r*Cos(t1);
            float len=(float)Math.Sqrt(dx*dx+dy*dy);
            float u=x0+len*.33f*Cos(t0),v=y0+len*.33f*Sin(t0);
            float x=x1-len*.33f*Cos(t1),y=y1-len*.33f*Sin(t1);
            Begin(x0,y0);Bend(u,v,x,y,x1,y1);
            Border(0x1078ac,4.62f,58);Border(0x0b8dbd,2.51f,147);
            Border(0x8aefea,1.79f,216);Border(0xf1ffff,.89f,234);
            for(int j=0;j<3;j++){
                float k=(float)Ease.Fraction(time*.81+j*.3333+.31*s);
                float m=1-k;
                float cx=x0*m*m*m+3*u*m*m*k+3*x*m*k*k+x1*k*k*k;
                float cy=y0*m*m*m+3*v*m*m*k+3*y*m*k*k+y1*k*k*k;
                float bounce=Sin(k*Math.PI);
                alpha=a*bounce;
                Dot(White,cx,cy-1-j*.76f*bounce,.72f+.47f*bounce,222);
            }
            alpha=a;
        }
    }
    void TrailFoam(){
        float turn=angle-hand*9-90;
        g.RotateTransform(turn);
        float r=1.22f+12.17f*Ramp(0,.86f,age);
        for(int j=0;j<6;j++){
            float x=3.71f*Sin(phase+j*3.7)+drift*age*4;
            float y=(j%2==0?-1:1)*r*Sin(j+.9f)*.84f;
            float k=.54f+.42f*Sin(phase+age*15+j);
            Dash(0x126f9f,1.53f,x-2-k*4,y,x,y+.13f,93);
            Dash(0xa4fffe,.92f,x-2-k*4,y-.33f,x,y-.19f,188);
            Dot(0xeaffff,x,y,.47f+.87f*k,229);
        }
        g.RotateTransform(-turn);
    }
    void SilverFry(float size,float tail,bool flying){
        g.ScaleTransform(size,size);
        // Narrow caudal peduncle and a translucent forked tail.
        Begin(-3.84f,0);To(-9.72f,-3.36f+tail);To(-8.47f,tail);To(-9.72f,3.14f+tail);To(-3.84f,0);
        Shape(0x72c6f6,0x296896,.69f,214);
        Begin(-5.84f,0);
        Bend(-2.28f,-3.43f,3.63f,-4.56f,7.11f,-.19f);
        Bend(5.43f,2.17f,1.11f,4.87f,-5.84f,0);
        Shape(0x69cbdc,0x176a98,.9f,245);
        Begin(-5.04f,.07f);
        Bend(-.3f,.68f,3.33f,-1.13f,6.49f,-.17f);
        Bend(4.29f,2.69f,.3f,4.21f,-5.04f,.07f);Shape(0xe9fbff,-1,0,224);
        Begin(-3.3f,-1.64f);Bend(-.26f,-3.23f,1.83f,-3.07f,3.11f,-2.42f);
        Border(0x3e79c5,.84f,188);
        Dot(0x133a63,4.09f,-.45f,1.07f);Dot(White,4.32f,-.74f,.37f);
        if(flying){
            for(int s=-1;s<=1;s+=2){
                float h=s*(5.63f+tail*.61f);
                Begin(1.91f,-.21f);
                Bend(-2.48f,h*1.06f,-5.38f,h*1.28f,-9.8f,h);
                Bend(-7.61f,h*.47f,-5.6f,-.24f,1.91f,-.21f);
                Shape(0xbdeeff,0x3b81b8,.53f,211);
                Dash(White,.56f,.27f,-.11f,-8,h*.86f,213);
            }
        }else Dash(0xfac16c,.94f,1,.24f,-1.12f,1.32f,245);
        g.ScaleTransform(1/size,1/size);
    }
    void FishQueue(){
        float direction=angle-9*hand-90;
        float x=age*8-2;
        float y=hand*(4.76f+3.63f*Sin(phase+age*5));
        g.RotateTransform(direction);g.TranslateTransform(x,y);
        float tilt=12*Sin(phase+age*9);
        g.RotateTransform(tilt);
        MistOval(0x49ddf5,0,0,13,5,129);
        SilverFry(.79f+.37f*open+.11f*hand,1.74f*Sin(phase+age*19),false);
        g.RotateTransform(-tilt);
        Lens(-12,-1.5f-2*age,1.1f,0xbdf9ff,0x286996,225);
        Lens(-15,.89f,1.53f,0x81e6fd,0x286996,215);
        g.TranslateTransform(-x,-y);g.RotateTransform(-direction);
    }
    void GlassRibbon(float dx,float dy,int number,double t,float left,float right){
        double theta=t*4.17-number*1.36;
        float k0=Sin(theta+1.36),k1=Sin(theta);
        float y0=-11.92f+7.92f*k0,y1=dy-11.92f+7.92f*k1;
        float u=y0+dy/3-3.59f*Cos(theta+1.36),v=y1-dy/3+3.59f*Cos(theta);
        float power=alpha;
        for(int j=0;j<3;j++){
            float h=1-j*.34f;
            float a=Math.Max(0,-y0)*h,b=Math.Max(0,dy-y1)*h;
            Begin(0,y0);Bend(dx*.333f,u,dx*.667f,v,dx,y1);To(dx,y1+b);
            Bend(dx*.667f,v+b,dx*.333f,u+a,0,y0+a);
            Shape(j==0?0x047bc8:j==1?0x3acfe1:0x9669ea,-1,0,37);
        }
        Begin(0,y0);Bend(dx*.333f,u,dx*.667f,v,dx,y1);
        Border(0x175fc3,3.41f,112);Border(0x97e4ff,1.73f,242);Border(White,.76f,240);
        for(int i=0;i<4;i++){
            float f=(i+.17f)*.25f,m=1-f;
            float x=f*dx,y=m*m*m*y0+3*m*m*f*u+3*m*f*f*v+f*f*f*y1;
            float lift=.51f+.47f*Sin(number*2.39996+i*4.51-number*1.69+t*5.91);
            float baseY=y+(f*dy-y)*lift;
            alpha=power*(left*m+right*f);
            Dash(0x9effef,.72f,x,y,x,baseY,138);
            Lens(x,baseY,1.21f+1.06f*lift,i%2==0?0x90ffde:0xffc0f0,0x3c69bc,210);
        }
        alpha=power;
    }
    void PearlSpray(){
        float y=-1-6*open+2*wave;
        MistOval(0x65bbea,0,y,8,8,103);
        Lens(0,y,2.19f+1.73f*open,0xffd2f3,0x756cd8,214);
        float u=Ramp(.12f,.8f,age);
        if(u>.02f){
            float x=4.27f*hand+3*wave;
            Lens(x,y-19.4f*u,2.37f,0x8aefff,0x4775c3,209);
            if(u<.78f)Spark(0xfff4cb,x+2,y-20*u-.9f,1.78f);
        }
    }
}
#endif
