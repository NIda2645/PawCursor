#if PAW_CARD_LAB
using System;
using System.Drawing;

// The bright arcs and opposite dark rims are independent. A bubble stays
// translucent and legible over both a light window and a night desktop.
internal sealed partial class CardTrailInk
{
    void Lens(float x,float y,float r,int glass,int shadow,float tilt){
        if(r<.33f)return;
        Dot(glass,x,y,r,39);
        Ring(shadow,Math.Max(.62f,.134f*r),x,y+.34f,r,r,164);
        g.DrawArc(Line(glass,Math.Max(.89f,.29f*r),178),x-r,y-r,2*r,2*r,tilt+6,253);
        float d=r*.87f;
        g.DrawArc(Line(White,Math.Max(.7f,.23f*r),235),x-d,y-d,2*d,2*d,tilt,78);
        Dot(0xffffff,x-.29f*r,y-.42f*r,.19f*r,248);
        if(r<2.7f)return;
        float q=.72f*r;
        g.DrawArc(Line(0xe0fff6,.63f,219),x-q,y-q,2*q,2*q,tilt-182,49);
        Dot(glass,x+.28f*r,y+.52f*r,.17f*r,146);
    }
    void WhaleRing(){
        float a=alpha;
        float lift=Ramp(0,1,age),radius=4.12f+8.13f*Ramp(0,.83f,age);
        float cx=2.36f*Sin(phase+age*5)+drift*age*5;
        float cy=-1.73f-18.31f*lift+wind*age*2.84f;
        float h=radius*(.41f+.13f*Sin(phase+age*6.33)+.25f*lift);
        float top=cy-h,left=cx-radius;
        float burst=Ramp(.48f,.86f,age);
        MistOval(0x77d5fa,cx,cy,radius*1.36f,h*1.67f,81);
        alpha=a*(1-burst);
        Ring(0x195385,3.1f,cx,cy+.35f,radius,h,134);
        Ring(0x64ddf1,2.13f,cx,cy,radius,h,215);
        float angle0=phase*83+age*178;
        for(int k=0;k<3;k++){
            float theta=angle0+120*k;
            g.DrawArc(Line(0xdfffff,k==1?1.31f:.87f,247),left,top,2*radius,2*h,theta,76);
        }
        for(int k=0;k<7;k++){
            alpha=a*(.36f+.64f*burst);
            float u=phase+age*3.1f+.8976f*k;
            float spread=1+.24f*burst;
            float x=cx+radius*spread*Cos(u),y=cy+h*spread*Sin(u)-(2+k%3)*burst;
            Lens(x,y,(1.12f+.54f*(k%3))*(.67f+.62f*burst),0x85eaff,0x196ea9,214);
        }
        alpha=a;
        Lens(cx-6*hand,cy*.61f,1.52f+2.09f*open,0x70d6fa,0x175e98,205);
        Lens(cx+7*hand,cy*.32f,1.72f,0x73ebec,0x175e98,204);
    }
    void Plankton(){
        float a=alpha;
        MistOval(0x0e86f7,0,0,13+7*open,6+4*open,79);
        for(int j=0;j<13;j++){
            float u=Unit((age-.023f*(j%6))*1.17f);
            if(u<=0||u>=1)continue;
            float spin=phase+2.39996f*j+.53f*Sin(j+u*6);
            float reach=(2.71f+10.4f*Ramp(0,.88f,u))*(1+.15f*Sin(phase+j));
            float x=Cos(spin)*reach+3.68f*drift*u;
            float y=Sin(spin)*reach*.71f-Unit(.29f+.51f*Cos(j*1.6))*u*16.21f;
            float flare=.5f+.5f*Sin(phase*7.3+j*8.12+u*12);
            int rgb=j%4==0?0x43efc6:j%3==0?0x95b8ff:0x26cefa;
            float r=(.51f+.85f*flare)*(j%4==0?1.56f:1);
            alpha=a*(.51f+.49f*flare)*(1-Ramp(.68f,1,u));
            if(j%2==0)MistOval(rgb,x,y,r*3.41f,r*3.41f,209);
            Dot(0x075bb6,x,y,r+.43f,186);Dot(rgb,x,y,r,247);
            Dot(0xe4fffb,x-r*.17f,y-r*.24f,r*.46f);
            if(j%5==0&&flare>.73f)Spark(0xbeffff,x,y,1.1f+1.31f*flare);
        }
        alpha=a;
    }
    void ReefTwig(float x,float y,float dx,float dy,float growth,float radius,int shadow,int color){
        if(growth<=.01f)return;
        float u=x+growth*dx,v=y+growth*dy;
        // GDI+ cannot widen a Bezier which collapses below a device
        // subpixel while the very first branch is germinating.
        if(growth*growth*(dx*dx+dy*dy)<1.2f){
            Dot(color,x,y,radius*.45f,184);return;
        }
        Begin(x,y);Bend(x+.22f*growth*dx,y+.65f*growth*dy,u-.12f*growth*dx,v-.24f*growth*dy,u,v);
        Border(shadow,radius+.86f,184);Border(color,radius,237);
        if(growth>.76f){
            float r=.8f+1.16f*Ramp(.76f,1,growth);
            Dot(0xffb46a,u,v,r,220);Dot(0xffedb4,u-.19f,v-.38f,r*.58f,239);
        }
    }
    void CoralGarden(){
        float a=alpha;
        float sway=2.18f*Sin(phase+age*5)+drift*3*age;
        float grow=Ramp(.01f,.48f,age);
        float w=1-Ramp(.67f,.98f,age);
        MistOval(0x37ccca,0,0,15,5,104);
        alpha=a*w;
        for(int j=-1;j<=1;j++){
            float k=Ramp(j==0?0:.053f,.42f+.057f*j,age);
            int c=j==0?0xff706f:0xf7989f;
            int edge=j==0?0xa73761:0xb54b76;
            float y0=-k*(j==0?14.71f:8.25f+1.86f*hand*j);
            float x0=j*7.29f*k+sway*k*.66f;
            ReefTwig(j*2.3f,.3f,x0-j*2.3f,y0,k,2.85f,edge,c);
            float branch=Ramp(.19f,.57f+.042f*j,age);
            for(int s=-1;s<=1;s+=2){
                float reach=s*(j==0?4.67f:3.84f);
                ReefTwig(x0*.91f,y0*.81f,reach+sway*.17f,-6.46f+1.93f*j*s,branch,1.76f,edge,c);
            }
            ReefTwig(x0,y0,sway*.58f,-7.62f,branch,1.97f,edge,c);
        }
        Leaf(0x2ca8aa,-1,-2,1,-14*grow,-5*grow,.14f);
        Leaf(0x4ed7c8,-1,1,1,10*grow,-4*grow,.19f);
        alpha=a;
        for(int j=0;j<4;j++){
            float f=Ramp(.29f+j*.06f,1,age);
            if(f<.01f)continue;
            float x=11*Sin(phase+2.4*j)+3*f*wave;
            Lens(x,-9.68f-f*(12+2*j),1.2f+.41f*(j%3),0x91f2f0,0x1395af,208);
        }
    }
}
#endif
