#if PAW_CARD_LAB
using System;

internal sealed partial class CardTrailInk
{
    void SpringRain(double t){
        for(int i=0;i<2;i++){
            int side=i==0?-1:1;
            float x=side*(43+3*C(t*1.84+i)),y=-75-8*i+3*S(t*1.42+i);
            alpha=.87f;
            MistOval(0x5599d5,x,y,22,12,161);
            for(int j=0;j<3;j++){
                float cx=x+(j-1)*8;
                float r=j==1?9:6.64f,cy=j==1?y-2.64f:y;
                Dot(0x719bd0,cx,cy+.93f,r);
                Dot(0xd0ebff,cx,cy,r-.36f);
                if(j==1)Oval(White,cx-2,cy-4.6f,4.1f,1.63f,204);
            }
            for(int j=0;j<5;j++){
                float u=(float)Ease.Fraction(t*(1.09+i*.18)+j*.2+i*.33);
                float a=Math.Min(1,u*1.24f);
                float cx=x+(j-2)*4.73f-3.2f*a;
                float cy=y+6+(-y-5)*a*a;
                alpha=(float)Ease.Window(u,0,.13,.88,1);
                if(u<.81f){
                    Dash(0x3185c4,1.66f,cx,cy,cx+1.17f,cy-4.32f);
                    Dot(0x59d1fa,cx,cy,1.64f);
                    Dot(White,cx-.27f,cy-.43f,.68f);
                }else{
                    float radius=1+8.44f*(u-.81f)*5.2f;
                    Ring(0x3489d4,1.09f,cx,cy,radius,.34f*radius);
                    Ring(0xaffafa,.71f,cx,cy-.65f,radius,.34f*radius);
                }
            }
            alpha=1;
            float root=x+side*2.42f;
            float lean=1.24f*S(t*3.14+i);
            Dash(0x3b8658,1.43f,root,4.35f,root+lean,-6);
            Leaf(0x9fce5e,0x40854b,root+lean,-4,root+lean+8.24f,-9.82f,.31f);
            Leaf(0x47c095,0x28805d,root+lean,-2,root+lean-7.11f,-7.36f,.36f);
        }
    }
    void Kite(Posture p,double t){
        V hip=Joint(p,p.hips);
        float x=(float)hip.x,y=(float)hip.y;
        float side=S(p.yaw)>=0?-1:1;
        float u=side*(49+6*C(t*1.97));
        float v=Math.Max(-97,Math.Min(-69,y-49))+4.61f*S(t*2.62);
        Begin(x,y+2);Bend(x+side*27,y+3,u-side*5,v+19,u,v);
        Border(0xa55539,1.76f,151);Border(0xffdea2,.91f,220);
        for(int j=0;j<2;j++){
            float sx=u-side*(8+j*6)+2*C(t*5.11+j);
            float sy=v+5.44f*S(t*3.91+j);
            Begin(sx,sy);Bend(sx-side*9,sy+2,sx-side*3,sy+10,sx-side*10,sy+11);
            Border(0x35b6c8,1.23f,182);
        }
        for(int j=0;j<2;j++){
            float k=j==0?-1:1;
            float sway=8.16f*S(t*5.4+j*.34);
            Begin(u,v+10);
            Bend(u+k*3.44f+sway,v+19,u+k*7.3f-sway*.44f,v+20,u+k*5.98f+sway,v+32);
            Border(j==0?0xd44a44:0xffab36,1.67f);
        }
        g.TranslateTransform(u,v);
        g.RotateTransform(side*(9+13*S(t*2.26)));
        Triangle(0xff654b,0,-14,0,0,-11,-3);
        Triangle(0xffb73e,0,-14,0,0,11,-3);
        Triangle(0xffce52,0,13,0,0,-11,-3);
        Triangle(0x35bcba,0,13,0,0,11,-3);
        Begin(0,-14);To(11,-3);To(0,13);To(-11,-3);To(0,-14);
        Border(0x8b423a,1.11f);
        Dash(0xfff7e5,1.19f,0,-13,0,12);
        Dash(0xfff7e5,1.07f,-10,-3,10,-3);
        Dot(0xfff7e5,0,-3,2.42f);Dot(0xb54847,0,-3,1.37f);
    }
    void DreamBoat(double t){
        float x=-33+7.6f*S(t*.88),y=-52+2.4f*C(t*2.81);
        for(int i=0;i<3;i++){
            float wave=2.83f*C(t*2.66+i*.57);
            float v=-49+i*4;
            Begin(-59,v);Bend(-41,v-7+wave,-33,v+8-wave,-12,v-1);
            Border(i==0?0x248dd2:i==1?0x17c7c2:0x7ba6eb,i==1?2.76f:1.59f,202);
            for(int j=0;j<2;j++){
                float u=(float)Ease.Fraction(t*.29+i*.8+j*.5);
                Dot(0xb7fff5,-58+43*u,v+wave*S(u*5),1.11f,173);
            }
        }
        for(int i=0;i<4;i++){
            float a=(float)Ease.Fraction(t*.25+i*.25);
            float u=-47+9*i+3.51f*C(t*1.55+i),v=-59-a*29;
            alpha=(float)Ease.Window(a,0,.17,.74,1);
            Glow(0xffc45d,u,v,8.47f);
            Spark(0xffeb83,u,v,2.73f+.54f*S(t*3+i),0xb6793f);
        }
        alpha=1;
        g.TranslateTransform(x,y);g.RotateTransform(8.24f*S(t*2.81));
        Dash(0x744557,1.81f,0,0,0,-21.43f);
        Begin(-1.48f,-20.34f);Bend(-6.68f,-17.47f,-11.86f,-11.94f,-11.91f,-5.36f);
        To(-1.48f,-5.68f);Shape(0xfff9d1,0xbc744c,.91f);
        Triangle(0xff9174,1.1f,-16.46f,10.86f,-5.43f,1.1f,-5.43f);
        Begin(-15,-3.67f);To(15,-3.67f);To(8,3.36f);To(-8,3.36f);Shape(0xdd6648,0x934354,1.24f);
        Dash(0xffce5c,1.67f,-12,-1.83f,12,-1.83f);
        Triangle(0xf55f64,.31f,-23.63f,9.62f,-21.5f+1.15f*S(t*4),.31f,-18.67f);
    }

    void PrismEcho(float x,float y,double t){
        float origin=Math.Min(13,Math.Max(-13,x));
        float baseY=Math.Min(-14,Math.Max(-81,y))+4.7f;
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<5;i++){
                float a=(float)Ease.Fraction(t*1.34+i*.2);
                float u=origin+s*(24+31*a),wide=5+4*a,h=6+13*a;
                float cy=baseY+1.16f*S(7*t+i*.43);
                int c=i==0?0xff5a50:i==1?0xe4982d:i==2?0x33c47e:i==3?0x26ace6:0x9759eb;
                alpha=(float)Ease.Window(a,0,.18,.56,1);
                Begin(u-s*wide*.61f,cy-h);
                Bend(u+s*wide,cy-h*.43f,u+s*wide,cy+h*.43f,u-s*wide*.61f,cy+h);
                Border(c,5.14f,42);Border(c,2.87f);
                Border(0xfffae3,.83f,224);
                if(i%2==0)Spark(c,u,cy-h-3.4f,3.67f,0xd58745);
                else Dot(c,u,cy+h+3.76f,2.26f);
            }
        }
    }
    void StarGate(Posture p,double t){
        float jump=Ramp(0,24,(float)p.offset.y);
        float r=19+17.43f*jump;
        float y=5;
        MistOval(0x8c31f5,0,y,r*1.32f,12.47f,174);
        Oval(0x473985,0,y,r,r*.21f,107);
        for(int j=0;j<2;j++){
            float w=r+j*6.33f,h=w*.25f;
            Ring(j==0?0xa34dee:0x486bec,1.61f,0,y,w,h,173);
            for(int k=0;k<3;k++){
                float a=(float)(120*k+(j==1?-1:1)*t*248);
                g.DrawArc(Line(j==0?0xffcf4c:0x6deaf5,2.27f),-w,y-h,w*2,h*2,a,73);
                g.DrawArc(Line(White,.76f),-w,y-h,w*2,h*2,a,62);
            }
        }
        for(int i=0;i<12;i++){
            float f=(float)Ease.Fraction(t*1.61+i*.1679);
            int s=i%2==0?-1:1;
            float x=s*((r-5)+13.14f*S(i*.47+t*.87)+15.3f*f);
            float u=y-f*(24+28*jump+9.71f*C(i*1.14));
            int c=i%3==0?0x3489f0:i%3==1?0xa555ff:0xfab538;
            alpha=(float)Ease.Window(f,0,.08,.65,1);
            Dash(c,1.13f,x,u,x-s*3.63f,u+7.69f,177);
            if(i%3==0)Spark(White,x,u,3.24f,c);
            else{
                Begin(x,u-3.58f);To(x+2.13f,u+.6f);To(x-.97f,u+3.7f);To(x-2.11f,u);
                Shape(c,-1);
                Dash(White,.78f,x,u-2.43f,x-.67f,u+1.27f);
            }
        }
    }
    void MoonJellies(double t){
        for(int s=-1;s<=1;s+=2){
            double cycle=t*(2.46+.16*s)+1.64*s;
            float x=s*(46.83f+4.31f*C(cycle*.68));
            float y=-53.73f+15.2f*S(cycle*.51)+3.21f*S(cycle*1.3);
            float pulse=.5f+.5f*Cos(cycle*1.74);
            float w=10.14f+3.43f*pulse,h=13.26f-2.17f*pulse;
            int c=s<0?0x927bff:0x21bbd0,glow=s<0?0xef96ff:0x69f4c9;
            int shade=s<0?0x654699:0x22699c;
            MistOval(glow,x,y-2,w*2.03f,w*1.92f,172);
            for(int j=-2;j<=2;j++){
                float a=x+j*3.91f;
                float f=4.32f*S(cycle*1.2+j*.65);
                float end=y+21.02f+6.41f*Cos(j*.95)+4.39f*Cos(cycle+j*.41);
                Begin(a,y-1.36f);Bend(a+f,y+7.4f,a-2.14f*f,end-5.6f,a+f,end);
                Border(shade,2.41f,112);Border(j%2==0?glow:c,1.39f,234);
                Dot(c,a+f,end,1.31f,210);
            }
            Begin(x-w,y);
            Bend(x-w,y-1.37f*h,x+w,y-1.37f*h,x+w,y);
            Bend(x+w*.69f,y+3.77f,x-w*.69f,y+3.77f,x-w,y);
            Shape(c,shade,.96f,201);
            Oval(glow,x,y,w,.29f*w,223);
            for(int i=-2;i<=2;i++){
                Dot(White,x+i*w*.36f,y+.37f,1.84f,194);
            }
            Begin(x-w*.73f,y-h*.44f);Bend(x-w*.63f,y-h*.72f,x-w*.31f,y-h*.89f,x-.42f,y-h*.79f);
            Border(White,1.71f,203);
            for(int i=0;i<5;i++){
                float f=(float)Ease.Fraction(t*.19+i*.21+s*.14);
                float cx=x+16.1f*Cos(i*1.7+t*.82),cy=y+16.61f-f*48.17f;
                alpha=(float)Ease.Window(f,0,.17,.81,1);
                if(i==0||i==3)Spark(0xe6fff4,cx,cy,3.33f,c);
                else{Dot(c,cx,cy,1.87f,207);Dot(White,cx-.34f,cy-.38f,.94f);}
            }
            alpha=1;
        }
    }
}
#endif
