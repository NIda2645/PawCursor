#if PAW_CARD_LAB
using System;
using System.Drawing;

// Water and air have no heel strikes. Preserve the ink and colour of a
// chosen print while letting it disperse behind the animal.
internal sealed partial class CardTrailInk
{
    void DriftingInk(int value){
        int rgb=value==1?0x1d293a:value==2?0x798b9b:0xf39b1e;
        int glow=value==3?0xffeca2:0xeaf5fc;
        float a=alpha;
        float r=4+9*Ramp(0,.8f,age);
        if(value==3){
            float theta=angle-hand*9-90;
            g.RotateTransform(theta);
            for(int k=-1;k<=1;k++){
                float y=k*(2.74f+6.62f*age);
                float tip=5.81f+3.47f*open-2.63f*Math.Abs(k);
                Begin(-r,y);Bend(-r*.44f,y-1.74f*wave,tip*.57f,y*.38f,tip,.4f*y);
                Border(glow,2.51f,171);Border(rgb,1.42f,221);
                Dot(0xffeba9,-r+1,y,1.11f,229);
            }
            g.RotateTransform(-theta);
        }else if(wake==CardWake.Water){
            float h=r*(.38f+.16f*Sin(phase));
            Oval(rgb,0,0,.94f*r,h,51);
            for(int i=0;i<2;i++){
                float f=i==0?1:.63f;
                float start=hand*174*age+phase*84+93*i;
                g.DrawArc(Line(glow,2.56f-i*.71f,151),-r*f,-h*f,2*r*f,2*h*f,start,208);
                g.DrawArc(Line(rgb,1.66f-i*.46f,215),-r*f,-h*f,2*r*f,2*h*f,start,202);
            }
        }else{
            float theta=angle-hand*9-90;
            g.RotateTransform(theta);
            Begin(-r,3);Bend(-.47f*r,-8,.6f*r,5,r,-3);
            Border(glow,3,158);Border(rgb,1.85f,224);
            g.RotateTransform(-theta);
        }
        for(int j=0;j<3;j++){
            float u=Unit(age*(1.3f-.15f*j));
            float x=11*Cos(phase+2.14*j)*u+drift*6*u;
            float y=-u*(7+4*j)+2*Sin(phase+j+u*4);
            float radius=(2.48f-.43f*j)*(.79f+.21f*Sin(7*age+j));
            alpha=a*(1-Ramp(.72f,1,u));
            Dot(glow,x,y,radius+.59f,174);
            Dot(rgb,x,y,radius,205);
            Dot(White,x-.29f*radius,y-.32f*radius,.41f*radius,214);
        }
        alpha=a;
    }
}
#endif
