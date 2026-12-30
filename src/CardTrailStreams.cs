#if PAW_CARD_LAB
using System;
using System.Drawing;

internal sealed partial class CardTrailInk
{
    void WaveCrest(float dx,float dy,int number,double time){
        float d=(float)Math.Sqrt(dx*dx+dy*dy);
        if(d<.2f)return;
        float power=alpha;
        g.RotateTransform((float)(Math.Atan2(dy,dx)*180/Math.PI));
        if(dx<0)g.ScaleTransform(1,-1);
        for(int i=0;i<2;i++){
            double u=number*1.8-time*4.36+i*1.36;
            float start=-(5.24f+3.37f*Sin(u-1.8));
            float end=-(5.24f+3.37f*Sin(u));
            float high=9.36f+5.38f*Cos(u+.41);
            float crest=d*(.48f+.15f*Cos(u+.66));
            float top=-high-5.27f;
            if(i==1){start*=.56f;end*=.56f;top*=.56f;crest*=1.26f;}
            Begin(0,start);
            Bend(crest*.31f,start+2.13f,crest*.19f,top-3,crest,top);
            Bend(crest+5.36f,top+.52f,crest+4.39f,top+6.53f,crest+1.24f,top+6.34f);
            Bend(crest+3.22f,top+2.21f,crest-2.62f,top+4.31f,crest-.31f,top+6.72f);
            Bend(crest+4.47f,top+11.81f,d*.78f,end-1.67f,d,end);
            Border(0x177bb6,2.21f,161);Border(0xd7ffff,1.34f,230);
            To(d,1.26f+i*1.93f);
            Bend(d*.63f,3.2f,d*.36f,.27f,0,1.23f+i*1.93f);Shape(i==0?0x237fce:0x09d1d6,-1,0,148);
            Begin(0,start*.37f);Bend(.39f*d,1.62f,.43f*d,top*.32f,d,end*.37f);
            Border(0xe4ffff,1.05f,153);
            for(int j=0;j<3;j++){
                float f=(float)Ease.Fraction(time*1.78+number*.46+j*.32);
                alpha=power*(1-f);
                float x=crest+1.07f+f*(7+j),y=top-14.46f*f*(1-f)-j*.46f;
                Dot(0x55caff,x,y,1.47f);Dot(White,x-.16f,y-.41f,.92f);
            }
            alpha=power;
        }
    }
    void RiverSpirit(float dx,float dy,int number,double time,float lead,float start,float end,bool first,bool last){
        // The neck travels between the last pair of prints. All earlier
        // segments join at identical wave height, phase and tangent.
        float power=alpha;
        float span=last?Math.Max(.04f,Unit(lead)):1;
        double a=1.53*(number-1)-time*3.58;
        double b=a+1.53*span;
        float y0=-7.26f-6.54f*Sin(a),x0=3.14f*Cos(a);
        float y1=dy*span-7.26f-6.54f*Sin(b),x1=dx*span+3.14f*Cos(b);
        float ax=x0+span*(dx-4.8f*Sin(a))/3,ay=y0+span*(dy-10*Cos(a))/3;
        float bx=x1-span*(dx-4.8f*Sin(b))/3,by=y1-span*(dy-10*Cos(b))/3;
        float weight=.66f+.34f*end;
        float radius=(first?4.37f:6.38f)*weight;
        Begin(x0,y0);Bend(ax,ay,bx,by,x1,y1);
        Border(0x3fc3af,11.22f,49);Border(0x11787d,radius+1.72f,209);
        Border(0x19b892,radius,243);Border(0x7dffcb,radius*.42f,204);
        float turn=(float)(Math.Atan2(y1-by,x1-bx)*180/Math.PI);
        if(first){
            float heading=(float)Math.Atan2(ay-y0,ax-x0);
            Leaf(0xffbc45,0xc47c2a,x0,y0,x0-9.3f*Cos(heading+.37f),y0-9.3f*Sin(heading+.37f),.24f);
            Leaf(0x38d6be,-1,x0,y0,x0-10.51f*Cos(heading-.27f),y0-10.51f*Sin(heading-.27f),.28f);
        }
        for(int j=0;j<4;j++){
            float t=(j+.19f)*.25f,v=1-t;
            float x=v*v*v*x0+3*v*v*t*ax+3*v*t*t*bx+t*t*t*x1;
            float y=v*v*v*y0+3*v*v*t*ay+3*v*t*t*by+t*t*t*y1;
            float bend=Sin(a+t*1.53f*span);
            alpha=power*(start+(end-start)*t);
            if(span>.61f&&j%2==0)Leaf(0xffbc49,-1,x,y-1,x-2.21f,y-5.76f-1.18f*bend,.31f);
            Dot(j%2==0?White:0x78ffcc,x,y+1.18f,.83f,224);
        }
        if(!last)return;
        alpha=power;
        g.TranslateTransform(x1,y1);g.RotateTransform(turn);
        if(dx<0)g.ScaleTransform(1,-1);
        float whisker=1.63f*Sin(time*8.21);
        MistOval(0x4bfaaf,0,0,15,11,178);
        for(int s=-1;s<=1;s+=2){
            Begin(1,s*2.26f);To(-4.72f,s*6.43f);To(-10.46f,s*5.72f);
            Border(0xad7225,2.15f,184);Border(0xffdf6d,1.45f);
            Dash(0xffca49,1.68f,-6.14f,s*6,-8.61f,s*8.84f);
            Leaf(0x38deb0,0x137670,-2,s*2,-8.51f,s*4.11f,.28f);
            Begin(7.13f,s*2.31f);
            Bend(8.26f,s*9.28f,-3.48f,s*(6.22f+whisker),-5.66f,s*(11.43f+whisker));
            Border(0xe8a134,1.24f);
        }
        Oval(0x117375,.18f,0,6.22f,5.64f);
        Oval(0x48d6af,.31f,0,5.51f,5.04f);
        Oval(0xffecac,5.97f,0,4.13f,3.31f);
        for(int s=-1;s<=1;s+=2){
            Dot(White,1.94f,s*3.21f,1.63f);
            Dot(0x26405a,2.55f,s*3.16f,1);
            Dot(0x99703c,8.24f,s*1.21f,.64f);
        }
        Spark(0xffd36b,13.25f+whisker,0,2.64f,0xdc8c3c);
    }
}
#endif
