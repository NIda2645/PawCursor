#if PAW_CARD_LAB
using System;
using System.Drawing;

internal sealed partial class CardTrailInk
{
    void Ripple(float r,int shadow,int crest,float strength){
        if(r<1||strength<.025f)return;
        float prior=alpha;alpha*=strength;
        float h=r*.31f;
        Oval(shadow,0,0,r,h,38);
        Ring(shadow,1.36f,0,.52f,r,h,175);
        g.DrawArc(Line(crest,1.49f,238),-r,-h,r*2,h*2,15,112);
        g.DrawArc(Line(crest,.86f,193),-r,-h,r*2,h*2,178,97);
        g.DrawArc(Line(shadow,.89f,178),-r*.88f,-h*.87f,r*1.76f,h*1.74f,96,76);
        alpha=prior;
    }
    void Splash(){
        float prior=alpha;
        Ripple(3+18*(1-(1-age)*(1-age)),0x1076b5,0xabffff,1-.46f*age);
        Ripple(15*Ramp(.1f,.86f,age),0x319ccc,White,.81f);
        Contact(0x1287c6,.7f*(1-Ramp(.12f,.51f,age)));
        for(int i=0;i<7;i++){
            float u=Unit((age-i*.012f)/(.44f+.16f*Sin(i*2+phase)));
            if(u<=0||u>=1)continue;
            float a=phase+i*2.39996f;
            float d=(5+12*u);
            float x=d*Cos(a)+drift*u*6,y=d*.34f*Sin(a)-4*u*(1-u)*(10+4*Sin(a*3))+wind*u*3;
            float r=.86f+.96f*(1-u);
            alpha=prior*(1-Ramp(.77f,1,u));
            Dash(0x32b1e8,1.12f,x,y,x-1.53f*Cos(a),y+3.91f*(1-2*u),159);
            Oval(0x299fda,x,y,r,r*1.28f,214);
            Dot(0xd2ffff,x-.26f*r,y-.43f*r,r*.57f);
        }
    }
    // The ember bed and the three lifting tips form one fluid silhouette.
    // Each inner stream travels out of phase with the red outer flame.
    void Blaze(float w,float h,float lean,float t,int rgb,int a){
        if(h<.55f)return;
        float left=(.55f+.17f*Sin(t))*h,right=(.59f+.16f*Cos(t*1.27f))*h;
        float tx=lean+w*.35f*Sin(t*.93f);
        float lx=lean*.6f-w*(.91f+.16f*Cos(t));
        float rx=lean*.47f+w*(.93f+.16f*Sin(t*.82f));
        float l=lean*.32f-w*.48f,r=lean*.3f+w*.46f;
        Begin(-w*.74f,1);
        Bend(-w*1.3f,-h*.24f,lx+w*.42f,-left*.77f,lx,-left);
        Bend(lx+w*.24f,-left*.75f,l-w*.23f,-h*.37f,l,-h*.28f);
        Bend(l-w*.48f,-h*.58f,tx+w*.61f,-h*.68f,tx,-h);
        Bend(tx+w*.54f,-h*.79f,r-w*.37f,-h*.58f,r,-h*.32f);
        Bend(r+w*.24f,-h*.38f,rx+w*.16f,-right*.78f,rx,-right);
        Bend(rx+w*.34f,-right*.72f,w*1.31f,-h*.18f,w*.72f,1);
        Bend(w*.42f,3.31f,-w*.37f,3.41f,-w*.74f,1);
        Shape(rgb,-1,0,a);
    }
    void Flame(){
        float prior=alpha;
        float burn=Ramp(.018f,.16f,age)*(1-Ramp(.46f,.89f,age));
        float h=burn*(21.5f+4.5f*Sin(phase+age*14)+2.42f*Sin(phase*.5f+age*26));
        float lean=drift*h*.36f;
        MistOval(0xff4c0e,lean*.31f,-h*.33f,16+burn*5,h*.71f+6,174);
        MistOval(0xff9a09,0,0,15,4.5f,215);
        Contact(0xe93e09,1-Ramp(.33f,.75f,age),1.08f);
        Contact(0xffda54,1-Ramp(.05f,.29f,age),.81f);
        float sway=phase+age*19;
        float w=burn*(8.29f+1.12f*Sin(phase+age*13));
        Blaze(w*1.07f,h,lean,sway,0xeb320c,200);
        Blaze(w*.89f,h*.83f,lean*.82f,sway+.96f,0xff6506,235);
        Blaze(w*.7f,h*.6f,lean*.55f,sway+1.96f,0xffb413,247);
        Blaze(w*.49f,h*.38f,lean*.29f,sway+2.8f,0xffed82,251);
        MistOval(0xffffbe,0,0,5*burn,3*burn,218);
        for(int i=0;i<7;i++){
            float u=Unit((age-.05f-i*.053f)/(.49f+.13f*Sin(phase+i)));
            if(u<=0||u>=1)continue;
            float a=phase+i*4.21f;
            float x=Cos(a)*(4+7*u)+drift*u*12+1.9f*Sin(a+u*7);
            float y=-u*(21+9*Sin(a))-.12f*h+wind*u*3;
            alpha=prior*Ramp(0,.12f,u)*(1-Ramp(.61f,1,u));
            Dot(0xfc5514,x,y,2.47f-u,54);
            Dash(0xf9540d,1.87f-u*.71f,x,y,x-drift*1.36f,y+1.42f,217);
            Dot(0xffdc54,x,y,1.08f-.53f*u,244);
        }
    }
    void Ice(){
        float prior=alpha;
        float melt=Ramp(.49f,.89f,age);
        MistOval(0x34d7ff,0,-2,17+6*melt,7+5*melt,177);
        Contact(0x318add,.83f*(1-melt));
        for(int i=0;i<5;i++){
            int k=i==4?0:i%2==0?1+i/2:-1-i/2;
            float grow=Ramp(.025f+i*.028f,.21f+i*.043f,age);
            float h=(22-5*Math.Abs(k)+2*Sin(i+phase))*grow*(1-melt);
            if(h<.46f)continue;
            float x=k*3.9f,y=Cos(i+phase)*2;
            float w=(3.78f-.46f*Math.Abs(k))*grow;
            float tip=x+k*h*.29f+drift*h*.125f;
            float mid=tip*.72f+x*.28f;
            alpha=prior*(1-melt);
            Begin(x-w*.68f,y);To(mid-w,y-h*.74f);To(tip,y-h);To(mid+w,y-h*.69f);To(x+w*.73f,y);
            Shape(0x36baf1,-1,0,127);
            Triangle(0x276bdf,x+w*.73f,y,mid+w,y-h*.69f,mid,y-h*.64f,181);
            Triangle(0xcbffff,x-w*.68f,y,mid-w,y-h*.74f,mid,y-h*.64f,217);
            Triangle(0x65eaff,mid-w,y-h*.74f,tip,y-h,mid+w,y-h*.69f,226);
            Dash(0x247dcf,.83f,tip,y-h,mid+w,y-h*.69f,155);
            Dash(White,.89f,mid,y-h*.64f,x+.34f,y,228);
            if(i==4)Spark(White,tip,y-h,2.7f+wave);
        }
        if(age<.43f)return;
        for(int i=0;i<8;i++){
            float f=Ramp(.43f+i*.018f,.91f+i*.01f,age);
            float a=i*2.4f+phase;
            float x=Cos(a)*(6+10*f)+drift*8*f,y=-4-6*Sin(a*.5f)-11*f+wind*5*f;
            alpha=prior*Ramp(0,.22f,f)*(1-Ramp(.65f,1,f));
            MistOval(0x76dfff,x,y,6+3*f,4+2*f,85);
            Triangle(0x37a9ea,x,y-2,x+2,y+.4f,x-1,y+2,215);
            Dot(White,x,y-1,.74f,226);
        }
    }
    void Lotus(){
        float prior=alpha;
        Ripple(4+17*Ramp(0,.85f,age),0x2ca99c,0xfeffbd,.72f);
        Contact(0x27aaa9,.84f*(1-Ramp(.09f,.37f,age)));
        MistOval(0xff80b0,0,-3,17,9,(int)(126*open));
        for(int j=0;j<3;j++){
            float f=Ramp(.015f+j*.087f,.34f+j*.085f,age)*(1-.52f*Ramp(.67f,.98f,age));
            if(f<.02f)continue;
            int petals=j==0?5:3;
            for(int i=0;i<petals;i++){
                float d=(i-(petals-1)*.5f)*2/(petals-1);
                float h=(17-4.21f*j)*(1-.71f*d*d*f)*f;
                float x=d*(3+(12-j*2)*f)*f+wave*.63f;
                float y=-h+j*1.68f;
                float w=(4.86f-j*.61f)*f;
                float baseX=d*(1.58f+j);
                Begin(baseX,1.07f+j*.93f);
                Bend(baseX-w,-1.43f,x-w,y+4.23f*f,x,y);
                Bend(x+w,y+4.23f*f,baseX+w,-1.43f,baseX,1.07f+j*.93f);
                Shape(j==0?0xf75788:j==1?0xff91b4:0xffcfcc,-1,0,181+j*24);
                Begin(baseX,1+j*.84f);Bend(baseX-w*.6f,-1.31f,x-w*.46f,y+2.41f*f,x,y);
                Border(j==0?0xffaccb:0xfff1dd,.76f,203);
            }
        }
        alpha=prior*Ramp(.25f,.58f,age);
        for(int k=-1;k<=1;k++)Dot(0xffb72b,k*2.6f,-3.52f+k*k,1.22f);
        Spark(0xfffbdc,0,-4.5f,2.44f+.55f*wave);
        for(int i=0;i<3;i++){
            float u=Unit((age-.32f-i*.074f)/.5f);
            if(u>0)Dot(0xf3ae3b,Sin(phase+i*2)*11+u*drift*5,-3-u*(7+i*4),.94f);
        }
    }
    void Planet(){
        float prior=alpha;
        Contact(0x7576db,(1-age)*.72f);
        float x=5*drift*age,y=-3-6*age;
        MistOval(0x7555ff,x,y,11.8f,8.1f,145);
        Spark(0xffb947,x,y,4.52f-2*age);
        Spark(White,x,y,2.98f-1.1f*age);
        for(int j=0;j<7;j++){
            float a=phase+j*2.4f+age*.83f;
            float u=3+age*(12+6*Sin(phase+j));
            float dx=x+u*Cos(a),dy=y+u*.53f*Sin(a);
            alpha=prior*(.72f+.28f*Sin(a+age*9));
            Dot(j%2==0?0xc993ff:0x4bb5ff,dx,dy,1.24f);
            Dot(White,dx,dy,.51f);
        }
    }
    void Aurora(){
        Contact(0x29d6ad,.65f*(1-age));
        for(int j=0;j<7;j++){
            float a=phase+j*2.39f;
            float x=Cos(a)*(5+7*age)+drift*age*9;
            float y=-age*(14+10*Sin(a))-3+wind*age*4;
            float f=.68f+.32f*Sin(a+13*age);
            Dot(0x198cca,x,y,1.6f*f,164);
            Dot(0xbafff3,x,y,.91f*f);
            if(j==3)Spark(White,x,y,2.58f*f);
        }
        MistOval(0x38e2c6,0,-3,13,8,144);
    }
    internal void Link(Graphics target,int value,float x,float y,float toX,float toY,float scale,
        int number,float opacity,double time,float start,float end,bool first,bool last,float lead,
        float a0,float a1,float turn0,float turn1){
        g=target;alpha=Unit(opacity);
        float dx=(toX-x)/scale,dy=(toY-y)/scale;
        g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
        if(value==24){WaveCrest(dx,dy,number,time);g=null;return;}
        if(value==26){RiverSpirit(dx,dy,number,time,lead,start,end,first,last);g=null;return;}
        if(value==28){CurrentSplit(dx,dy,time,number,a0,a1,turn0*.01745329f,turn1*.01745329f);g=null;return;}
        if(value==32){GlassRibbon(dx,dy,number,time,start,end);g=null;return;}
        bool aurora=value==16;
        float power=alpha;
        for(int j=0;j<3;j++){
            float rate=aurora?1.63f:1.25f;
            double theta=time*(3.1+j*.57)-number*rate+j*(aurora?1.08:1.77);
            float height=aurora?9.7f:6.23f;
            float baseY=aurora?-5-j*2.3f:-5;
            float y0=baseY+height*Sin(theta+rate);
            float y1=baseY+height*Sin(theta)+dy;
            float b0=y0+dy/3-height*(rate/3)*Cos(theta+rate);
            float b1=y1-dy/3+height*(rate/3)*Cos(theta);
            int c=aurora?(j==0?0x00bc92:j==1?0x00a4ec:0x8646ee):(j==0?0x6e45e5:j==1?0x26a0e4:0xf8a348);
            float w0=(aurora?12+6*Cos(theta+rate):5+2*Cos(theta+rate))*start;
            float w1=(aurora?12+6*Cos(theta):5+2*Cos(theta))*end;
            if(first)w0*=.04f;
            if(last)w1*=.06f;
            int levels=aurora?5:2;
            for(int k=0;k<levels;k++){
                float ratio=1-k*.86f/levels;
                Begin(0,y0);Bend(dx/3,b0,dx*2/3,b1,dx,y1);
                To(dx,y1-ratio*w1);
                Bend(dx*2/3,b1-ratio*w1,dx/3,b0-ratio*w0,0,y0-ratio*w0);
                Shape(c,-1,0,aurora?35+k*3:34);
            }
            Begin(0,y0);Bend(dx/3,b0,dx*2/3,b1,dx,y1);
            Border(c,aurora?3.4f:4.7f,63);Border(c,j==0?1.85f:1.02f,j==2?155:218);
            if(j==0)Border(aurora?0xbaffdb:White,.66f,225);
            for(int i=0;i<3;i++){
                double serial=time*(.66+j*.11)+.3333*i+.21*j;
                float t=(float)(serial-Math.Floor(serial)),v=1-t;
                float u=t*dx,y2=v*v*v*y0+3*v*v*t*b0+3*v*t*t*b1+t*t*t*y1;
                float amp=Sin(i*7.4+number+j*2.5+time);
                y2-=(.5f+amp*.44f)*(w0*v+w1*t);
                alpha=power*Ramp(0,.16f,t)*(1-Ramp(.8f,1,t));
                Dot(c,u,y2,1.5f,116);Dot(White,u,y2,.69f);
                if(i==1&&j==1){
                    MistOval(0x3edfff,u,y2,6,6,161);
                    Spark(0xfffced,u,y2,2.66f+.66f*amp);
                }
            }
            alpha=power;
        }
        g=null;
    }

    void Storm(){
        float prior=alpha;
        Contact(0x6f59d9,.91f*(1-age));
        MistOval(0x745cfa,0,-3,16,10,186);
        for(int i=0;i<3;i++){
            float t=Unit((age-.062f*i)/.66f);
            if(t<=0||t>=1)continue;
            float a=phase+i*1.7f+t*.29f;
            float d=Ramp(0,.25f,t);
            float x=hand*(i==2?6:14*Cos(a))+6*drift;
            float y=-11+8*Sin(a);
            float wobble=2.6f*Sin(11*t+a);
            x*=d;y*=d;
            alpha=prior*Ramp(0,.14f,t)*(1-Ramp(.43f,1,t));
            Begin(0,0);To(x*.34f+wobble,y*.32f-1.29f);To(x*.53f-wobble,y*.55f+1.48f);
            To(x*.78f+wobble,y*.8f-1.86f);To(x,y);
            Border(0x6b34ff,5.21f,42);Border(0x674de7,2.41f,134);Border(0xe9edff,1.05f);
            Begin(x*.53f-wobble,y*.55f+1.48f);
            To(x*.37f-wobble*2,y*.77f);To(x*.35f-wobble*3.31f,y*.87f);
            Border(0x4e9bea,1.48f,191);Border(0xc6ffff,.69f,235);
            Dot(0xd8ffff,x,y,1.38f);
            if(i==2)Spark(0xffdd6b,x,y,2.86f);
        }
    }
    void Cloud(){
        float prior=alpha;
        Contact(0x5fadae,.86f*(1-age));
        for(int i=0;i<6;i++){
            float a=phase+i*3.37f;
            float f=Unit((age-.035f*i)/.79f);
            if(f<=0||f>=1)continue;
            float x=Cos(a)*(4+11*f)+drift*6*f;
            float y=Sin(a)*2.87f-f*(5+9*Cos(a));
            float r=4+9*f;
            alpha=prior*Ramp(0,.21f,f)*(1-Ramp(.65f,1,f));
            MistOval(0x49899b,x,y+.54f,r,r*.61f,180);
            MistOval(0xf5fffc,x,y-2.12f,r*.87f,r*.53f,210);
        }
        float curl=age*240;
        alpha=prior*open;
        g.DrawArc(Line(0xd29945,1.16f,218),drift*5-5.4f,-5.6f-age*7,10.8f,6.1f,curl+55,178);
        Begin(11*hand,1);Bend(7*hand,-4+wave,0,-1,-12*hand,-5-age*5);
        Border(0x568b97,2.57f,85);Border(White,1.14f,214);
    }
    void Moon(){
        float k=wake==CardWake.Ground?1-Ramp(.29f,.85f,age):0;
        float a=angle*1.0f;
        g.ScaleTransform(1,.69f);g.RotateTransform(a);
        for(int i=-1;i<=1;i+=2){
            Oval(0xd18c3b,3*i,-3,2,5,(int)(k*205));
            Oval(0xffecaf,3*i,-3,1.42f,4,(int)(k*232));
            Dot(0xecad54,2.54f*i,5,1.74f,(int)(k*205));
        }
        g.RotateTransform(-a);g.ScaleTransform(1,1/.69f);
        MistOval(0xffc76b,0,-1,16,8,150);
        float r=5+11*open,tilt=angle*hand*.21f+age*194;
        g.ScaleTransform(1,.58f);
        g.DrawArc(Line(0xd38048,2.16f,142),-r,-r,2*r,2*r,tilt,127);
        g.DrawArc(Line(0xffeaa1,1.32f,247),-r,-r-.72f,2*r,2*r,tilt+12,102);
        g.ScaleTransform(1,1/.58f);
        for(int i=0;i<5;i++){
            float u=Unit((age-.071f*i)/.64f);
            if(u<=0||u>=1)continue;
            float x=Cos(phase+i*1.9f)*10+drift*u*5,y=-u*(12+i*3)+3*Sin(phase+i);
            if(i==0||i==3){
                MistOval(0xffb13f,x,y,5,5,183);Spark(0xffdf67,x,y,2.19f+1.12f*Sin(u*3.1));
            }else Dot(0xffb944,x,y,1.09f);
        }
    }
    void Bubble(){
        float prior=alpha;
        Contact(0x63c4ca,.91f*(1-age));
        for(int j=0;j<4;j++){
            float f=Unit((age-j*.064f)/(.65f+.13f*Sin(j+phase)));
            if(f<=0||f>=1)continue;
            float x=Sin(j*2.4f+phase)*(4+6*f)+drift*f*8+2.2f*Sin(phase+f*7);
            float y=-f*(15+8*Cos(j+phase))+.7f*wave;
            float r=(j==1?6.74f:3.1f+1.45f*Cos(j*4))*(.58f+.63f*Ramp(0,.46f,f));
            alpha=prior*Ramp(0,.11f,f)*(1-Ramp(.75f,.94f,f));
            Dot(0x85d8ff,x,y,r,31);
            Ring(0x8984db,1.27f,x,y,r,r,171);
            for(int i=0;i<4;i++){
                int color=i==0?0xff8dbf:i==1?0xfee487:i==2?0x67eece:0x9ca8ff;
                g.DrawArc(Line(color,1.03f,243),x-r,y-r,2*r,2*r,i*90+phase*63+f*81,77);
            }
            g.DrawArc(Line(White,1.19f),x-r*.71f,y-r*.71f,1.42f*r,1.42f*r,201,48);
            Dot(White,x+r*.41f,y+r*.34f,.69f);
            if(f>.72f){
                alpha=prior*Ramp(.72f,.83f,f)*(1-Ramp(.9f,1,f));
                for(int i=0;i<4;i++){
                    float a=i*1.57f+phase;
                    float d=r*(1+3.1f*(f-.72f));
                    Dot(i%2==0?0x7cdde9:0xee9cca,x+d*Cos(a),y+d*Sin(a),.88f);
                }
            }
        }
    }
}
#endif
