#if PAW_CARD_LAB
using System;
using System.Drawing;

// Every contact has its own age and wind vector. These short stories share
// the desktop ring buffer, the palette brush and the soft glow texture.
internal sealed partial class CardTrailInk
{
    void Shore(){
        float strength=alpha;
        Contact(0x966335,1-Ramp(.08f,.54f,age));
        float r=7+13*open;
        Oval(0xeaaa4d,0,0,r,.26f*r,65);
        for(int i=0;i<11;i++){
            float theta=phase+2.4f*i;
            float s=4+open*(7+5*Cos(i*4));
            float x=s*Cos(theta)+drift*age*3;
            float y=s*.32f*Sin(theta)-6*open*(1-open);
            Dot(i%3==0?0xaf6a39:0xf2b355,x,y,.67f+.31f*Cos(i),205);
        }
        alpha=strength*Ramp(.02f,.23f,age)*(1-Ramp(.54f,.93f,age));
        float lift=4.23f*Ramp(0,.45f,age);
        for(int j=-2;j<=2;j++){
            float u=j*.57f+.18f*hand;
            float x=7.14f*Sin(u),y=1-lift-5.27f*Cos(u);
            Begin(0,2);Bend(x-5,y-1,x+1.3f*j,y-4.1f,x+1.74f,y);
            To(0,2);Shape(j%2==0?0xff9f78:0xffc2a5,0xc05c46,.63f);
            Dash(0xffeed9,.79f,.6f*j,.36f,x,y-.33f);
        }
        alpha=strength;
        float front=-8+13*Ramp(.11f,.86f,age);
        alpha*=Ramp(.08f,.34f,age);
        Begin(-r,front+1);Bend(-8,front-6,4,front+6,r,front-2);
        Bend(4,front+11,-9,front-1,-r,front+1);Shape(0x31cdc2,-1,0,123);
        Begin(-r,front+1);Bend(-8,front-6,4,front+6,r,front-2);
        Border(0x1792b5,2.1f,158);Border(0xf5ffff,1.24f);
        for(int i=0;i<5;i++)Dot(i%2==0?0x259cbe:White,(i-2)*6.2f,front+2.38f*Cos(i+age*3),.86f);
    }
    void Bamboo(){
        float strength=alpha;
        Contact(0x213f3a,.86f*(1-Ramp(.2f,.69f,age)));
        float grow=Ramp(0,.41f,age),sx=hand*5.1f+drift*8;
        float top=-23*grow;
        float end=sx*grow+2.46f*Sin(phase+age*6);
        Begin(.43f,2);Bend(-2,-6,end*.32f,top*.77f,end,top);
        Border(0x194f48,1.73f,218);
        for(int k=0;k<3;k++){
            float u=.32f+.27f*k;
            float x=end*u*u-.87f,y=top*u;
            Dash(0x2a5d3f,1.17f,x-1.64f,y,x+1.42f,y-.58f);
            for(int j=0;j<2;j++){
                float s=j==0?hand:-hand;
                float a=phase+k*2.48f+j*3.9f;
                float f=Ramp(.04f*k,.32f+.06f*k,age);
                float vx=x+f*s*(7.4f+2.41f*Cos(a));
                float vy=y+f*(-4.7f+6.33f*Sin(a+age*3.4f));
                if(f>.02f)Leaf(j==0?0x448751:0x80bb57,-1,x,y,vx,vy,.23f);
                if(k==1&&j==0)Dot(0x95e9de,vx,vy+age*8,1.27f);
            }
        }
        alpha=strength*Ramp(.29f,.56f,age);
        float t=Ramp(.24f,1,age);
        float u0=end+drift*t*12+3.3f*Sin(t*7);
        float v0=top+18*t;
        Leaf(0x4b9e79,-1,u0,v0,u0+6.38f*Cos(t*6),v0+4.64f*Sin(t*6),.26f);
    }
    void Mushroom(){
        float strength=alpha;
        Contact(0x7758ad,.82f*(1-Ramp(.19f,.59f,age)));
        MistOval(0x7887ff,0,-1,18.4f,6.7f,168);
        for(int j=0;j<2;j++){
            float k=Ramp(j*.112f,.31f+.12f*j,age);
            if(k<.01f)continue;
            float f=k*(j==0?1:.63f)*(1+.13f*Sin(13*age-j*1.8));
            float x=(j==0?-3:6.84f)*hand,y=-10.36f*f+.68f*j;
            float sway=f*(1.16f*Sin(phase+age*6.7)+drift*2.16f);
            float cx=x+sway,r=7.22f*f;
            Begin(x,1.22f);Bend(x-2,y*.37f,cx+1.03f,y*.66f,cx,y);
            Border(0x7854b3,4.2f*f);Border(0xffedd4,2.56f*f);
            MistOval(j==0?0xaa53ff:0x1edfc7,cx,y,r*1.74f,9*f,198);
            Begin(cx-r,y);Bend(cx-r,y-8.62f*f,cx+r*.67f,y-11.51f*f,cx+r,y);
            Bend(cx+r*.56f,y+3*f,cx-r*.73f,y+3.41f*f,cx-r,y);
            Shape(j==0?0x9359df:0x28b3b3,j==0?0x5b3889:0x187c81,.79f);
            Oval(j==0?0xffbae8:0x95fff8,cx,y+.31f*f,r*.88f,1.76f*f);
            Dot(White,cx-r*.34f,y-3.32f*f,1.47f*f);
            Dot(White,cx+r*.27f,y-4.16f*f,.91f*f);
            Dot(White,cx+r*.6f,y-1.96f*f,.62f*f);
        }
        alpha=strength*Ramp(.16f,.42f,age);
        for(int k=0;k<5;k++){
            float u=Unit((age-.054f*k)/.82f);
            float x=10.4f*Cos(k*3.61f+phase)+drift*8*u;
            float y=-5-20*u+2.4f*Sin(phase+k);
            if(k%2==0)Spark(0xffe072,x,y,2.63f,0xa56c39);
            else Dot(0x3bdbb4,x,y,1.16f);
        }
    }
    void WishSeeds(){
        Contact(0x768345,.77f*(1-Ramp(.19f,.58f,age)));
        float strength=alpha;
        float x0=3.57f*hand*open,y0=-12.48f*open;
        Begin(0,1);Bend(-1,-4,x0-3.4f,y0+4.73f,x0,y0);
        Border(0x4d936d,1.51f);
        if(open>.13f)Leaf(0x77ba49,-1,.46f,.78f,-hand*7*open,-5.6f*open,.28f);
        Dot(0xcb8b3b,x0,y0,3.22f*open);
        Dot(0xffdf55,x0,y0,2.46f*open);
        for(int i=0;i<9;i++){
            float t=Unit((age-.023f*i)/.81f);
            float a=i*2.39996f+phase;
            float fall=Ramp(.19f,.78f,t);
            float x=x0+Cos(a)*5.71f*open+fall*(drift*10.4f+6.46f*Sin(a+t*2.53));
            float y=y0+Sin(a)*5.43f*open-fall*(7.43f+6.84f*Cos(i*2.6f));
            float v=Cos(a)*.82f*(1-fall)+fall*.53f*Sin(t*8+a);
            alpha=strength*Ramp(0,.21f,age)*(1-Ramp(.87f,1,t));
            Dash(0x9d7b4d,.82f,x,y,x-v*3.55f,y+2.8f,214);
            for(int j=-1;j<=1;j++){
                float u=x+(v+j*.92f)*2.37f,w=y-2.15f+j*j*.34f;
                Dash(0x488d91,1.71f,x,y,u,w,184);
                Dash(0xfffcde,.9f,x,y,u,w);
            }
        }
    }

    void Chrysalis(){
        float power=alpha;
        Contact(0xe06b41,.88f*(1-Ramp(.12f,.43f,age)));
        float u=Ramp(.05f,.37f,age);
        if(u<.01f)return;
        float x=hand*Sin(phase+age*7.4f)*5.64f+drift*age*12.3f;
        float y=-7.3f*u-14.7f*age+2.54f*Cos(phase+age*12.6f);
        for(int i=0;i<6;i++){
            float q=1-i*.16f;
            Dot(i%2==0?0xea863e:0xe0ab29,x*q+3*Sin(phase+i*.8f),y*q,1.23f-.12f*i,167);
        }
        MistOval(0xffb72c,x,y,13*u,8.42f*u,139);
        g.TranslateTransform(x,y);g.RotateTransform(26*Sin(phase+age*7));
        float spread=u*(.58f+.42f*Cos(phase+age*31));
        alpha=power*u;
        for(int s=-1;s<=1;s+=2){
            float r=s*(1.32f+7.44f*spread);
            Begin(0,0);Bend(r*.28f,-5.56f,r*1.35f,-8.71f,r,-4.12f);
            Bend(r*.94f,-.38f,r*.4f,.72f,0,0);Shape(0xff923c,0x7f423c,.89f);
            Leaf(0xffc543,0x7f423c,0,.32f,r*.68f,4.64f,.43f);
            Dash(0x95422a,.72f,0,-.4f,r*.77f,-4.27f);
            Dot(White,.8f*r,-3.17f,.87f);
            Dot(0x9d4c35,r*.48f,2.89f,.74f);
            Dash(0x66313c,.72f,0,-1.8f,2.21f*s,-4.37f);
        }
        Oval(0x553243,0,.22f,1.17f,3.59f);
    }
    void Salute(){
        float power=alpha;
        Contact(0xa44969,.81f*(1-Ramp(.08f,.37f,age)));
        float f=Ramp(0,.33f,age);
        float rise=-13.34f-2.93f*Cos(phase);
        float ox=f*(3*wave+5*drift),oy=f*rise;
        for(int i=0;i<5;i++){
            float v=i*.2f;
            float part=Ramp(v*.28f,.33f+v*.24f,age);
            alpha=power*(1-Ramp(.22f,.53f,age))*(1-.58f*v);
            Dot(i%2==0?0xff593d:0xffab2e,part*ox+wave*v,rise*part,1.88f-.23f*i);
        }
        float u=Ramp(.17f,.91f,age);
        alpha=power*(1-Ramp(.27f,.79f,age));
        MistOval(0xff8035,ox,oy,5+9*u,5+9*u,232);
        Spark(0xffda67,ox,oy,3.16f+3.22f*u,0xdf5529);
        if(u<.01f)return;
        for(int i=0;i<12;i++){
            float a=i*.523599f+phase*.43f;
            float d=12.64f+3.91f*Sin(phase+i*3.18f);
            float r=.14f+.86f*u;
            float x=ox+r*d*Cos(a)+drift*u*3.1f,y=oy+r*d*Sin(a)+u*u*10;
            float tail=Math.Max(0,r-.34f*(1-u));
            int c=i%3==0?0xff4f67:i%3==1?0xfa912b:0xffbd36;
            alpha=power*(1-Ramp(.47f,1,u));
            Dash(c,1.11f,x,y,ox+tail*d*Cos(a),oy+tail*d*Sin(a)+tail*tail*9,205);
            Dot(c,x,y,1.82f-.41f*u);
            Dot(0xfffbe1,x,y,.72f);
        }
    }
    void KoiJump(){
        float prior=alpha;
        Ripple(4.1f+13*Ramp(0,.69f,age),0x1789ad,0xb9f6ec,.94f);
        float t=Unit((age-.03f)/.71f);
        float run=Math.Abs(drift)>.21f?-Math.Sign(drift):hand;
        float jump=4*t*(1-t),distance=(t-.5f)*17;
        for(int i=0;i<5;i++){
            float v=Unit((age-.036f*i-.41f*(i%2))/.44f);
            if(v<=0||v>=1)continue;
            float x=run*(i%2==0?-6.3f:7.74f)+Cos(i*3.21f+phase)*8.37f*v;
            float y=-4*v*(1-v)*(9.2f+3*Sin(i));
            Dot(0x2194c0,x,y,1.44f,214);Dot(0xcefffa,x-.28f,y-.37f,.8f);
        }
        if(jump<.01f)return;
        alpha=prior*Ramp(0,.24f,jump);
        g.TranslateTransform(run*distance,-jump*14.4f+2);
        g.ScaleTransform(run,1);
        g.RotateTransform(69*(2*t-1));
        float wag=3.27f*Sin(phase+t*14.82f);
        Leaf(0xff995a,0xba4d32,-4.27f,0,-9.52f,-3.81f+wag,.27f);
        Leaf(0xffb06e,0xd25c36,-4.21f,.46f,-10.26f,3.36f+wag,.27f);
        Begin(-6,.41f);Bend(-2.74f,-4.32f,6.97f,-5.22f,7.54f,-.17f);
        Bend(6.88f,4.7f,-1.83f,4.71f,-6,.41f);Shape(0xfff8df,0xc6703d,.85f);
        Oval(0xfa5630,-1.32f,-.79f,2.24f,2.61f);
        Oval(0xf77a38,3.86f,-2.37f,2.32f,1.18f);
        Leaf(0xffb463,-1,1,.21f,-2.46f,4.63f,.28f);
        Dot(0x39283a,5.07f,-.4f,1.22f);
        Dot(White,4.86f,-.73f,.49f);
    }
    void SurfMist(){
        Contact(0x0ea5bd,.71f*(1-Ramp(.16f,.46f,age)));
        for(int j=0;j<5;j++){
            float f=Unit((age-j*.039f)/.62f);
            if(f<=0||f>=1)continue;
            float a=phase+j*2.4f;
            float x=12*f*Cos(a)+drift*8.83f*f;
            float y=-4*f*(1-f)*(14+6.13f*Sin(a))+wind*f*6;
            Dot(0x1b88b9,x,y,1.43f);
            Dot(White,x,y-.58f,.98f);
        }
        Ripple(4+12*age,0x15a8b5,0x82ffff,.75f*open);
    }
    void Portal(){
        Contact(0x8457d9,.8f*(1-Ramp(.08f,.41f,age)));
        float f=Ramp(.01f,.34f,age)*(1-Ramp(.54f,.98f,age));
        if(f<.04f)return;
        float r=(7.18f+4.89f*f)*f;
        float height=-4-5.43f*f;
        MistOval(0x854eff,0,height,18.4f*f,15.12f*f,194);
        g.TranslateTransform(0,height);
        g.RotateTransform(hand*32+wave*11);
        Oval(0x462682,0,0,r,r*.62f,170);
        Ring(0x4e267d,2.52f,0,0,r,r*.62f,187);
        Ring(0xb7a7ff,1.11f,0,0,r,r*.62f,218);
        for(int j=0;j<3;j++){
            float v=(phase*30+age*486+120*j);
            int c=j==0?0xffdd65:j==1?0x4df0e1:0xb668ff;
            float a=v*(float)Math.PI/180;
            float x=r*Cos(a),y=r*.62f*Sin(a);
            g.DrawArc(Line(c,2.06f),-r,-r*.62f,2*r,1.24f*r,v-68,64);
            Dot(c,x,y,1.88f);
            Dot(White,x-.33f,y-.28f,.91f);
        }
        g.RotateTransform(-age*457*hand);
        float d=5.43f*f;
        for(int k=0;k<2;k++){
            int s=k==0?1:-1;
            Begin(0,0);Bend(-s*d*.74f,0,s*d,-d,s*d,0);
            Bend(s*d,d,0,d,-s*d,d*.4f);
            Border(k==0?0xe987ff:0x9ef3fb,1.31f);
        }
        Dot(0xffedb5,0,0,1.72f*f);
    }
}
#endif
