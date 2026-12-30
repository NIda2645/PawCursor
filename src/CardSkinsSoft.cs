#if PAW_CARD_LAB
using System;
internal sealed partial class Cat{
    // Computed once per pose. Swatches, preview and desktop use the same dye.
    bool SoftCoat;
    int CoatStyle {get{return look.CardCoat;}}
    double SoftTab(double a,double y,double z) {
        double hd=.74*y-.68*z;
        double middle=Ease.Ramp(a,2.26,.46)*Ease.Ramp(hd,-4.3,1.56);
        double flanks=Ease.Ramp(Math.Abs(a-5.72-.132*hd),2.32,.24)*Ease.Ramp(hd,-2.1,2.48);
        return Math.Max(middle,flanks)*Ease.Ramp(z,-4,2);
    }
    bool Midnight {get{return CoatStyle==13||CoatStyle==1||CoatStyle==8;}}
    bool ShadedFamily {get{return CoatStyle==6 || CoatStyle==12 || CoatStyle==15 || CoatStyle==16 || CoatStyle==18;}}
    int SoftCoatFace(double x,double y,double z){
        var k=cardDye;
        int c=SoftCoatBaseFace(x,y,z);if(CoatStyle==18||coat==0)return c;
        double a=Math.Abs(x),f=Ease.Ramp(z,-4.6,6.3),w=y+.2*x+.18*z;
        bool blue=CoatStyle==6||CoatStyle==15;
        int dark=Blend(k.Detail,0x211f31,Midnight?.25:.48);
        if(coat==Siamese){
            double cover=Math.Min(Ellipse(x,y+3.6,13.53,14.35),Ellipse(a-9.2,y-1,7.84,10.25));
            if(CoatStyle==14||CoatStyle==19)return Blend(c,dark,.21*f*Ease.Ramp(cover,1.5,.34));
            c=Blend(c,k.Bib,(Midnight?.19:.48)*Ease.Ramp(w,19,-7));
            c=Blend(c,dark,f*Ease.Ramp(cover,1.41,.36));
        }else if(coat==Cow||coat==Ragdoll){
            double shift=coat==Cow?2.65:.1,arch=Math.Abs(x+shift)+.81*y;
            double back=Ease.Ramp(w+1.8*Math.Sin(.33*x),-2.31,2.3);
            int mask=coat==Cow?dark:Blend(k.Detail,0x60404b,.34);
            double faceEdge=Ease.Ramp(y-.022*a*a,-3.75,-5.35);
            c=Blend(c,mask,coat==Cow?.79*back:.48*Ease.Ramp(y+z,-4,6));
            c=Blend(c,k.Bib,f*Math.Max(Ease.Ramp(arch,6.7,4.24),faceEdge)*(Midnight?.76:.98));
        }else if(coat==WhiteCat){
            c=Blend(c,k.Bib,(Midnight?.66:.89)*Ease.Ramp(w,17,6));
        }else if((coat==4||coat==5)&&!ShadedFamily){
            c=Blend(c,dark,(coat==4?.39:.63)*SoftTab(a,y,z));
        }else if(coat==1&&CoatStyle!=21){
            c=Blend(c,0xd98646,.25*Ease.Ramp(y+.25*x,1,15));
        }else if(coat==3){
            double patch=Ease.Ramp(Ellipse(x+12.8,y-10+.27*z,11.2,15.7),1.27,.84);
            c=Blend(c,dark,.73*patch);
            if(CoatStyle!=12)c=Blend(c,Midnight?0xe8af65:blue?0xeab38d:k.Accent,.91*Ease.Ramp(Ellipse(x-12,y-12+.31*z,9.7,13.2),1.13,.81));
        }
        return c;
    }
    int SoftCoatBody(double x,double h,double t){
        var k=cardDye;int c=SoftCoatBaseBody(x,h,t);if(CoatStyle==18||coat==0)return c;
        double z=(t-.46)*30;
        if(coat==Siamese||coat==WhiteCat||coat==Ragdoll){
            double l=coat==WhiteCat?.88:coat==Siamese?.48:.66;
            return Blend(c,k.Bib,l*Ease.Ramp(h+.14*x-1.5*Math.Sin(z*.25),16,-1)*(Midnight?.62:1));
        }
        if(coat==Cow||coat==3){
            double patch=Ellipse(x+7.2,z+7.4,16,15.5)+(h-7)*(h-7)/353+.13*Math.Sin(.25*h+.28*z);
            c=Blend(c,Blend(k.Detail,0x201f35,.52),Ease.Ramp(patch,1.16,.86)*.77);
        }
        return c;
    }
    int SoftCoatBaseFace(double x,double y,double z){
        if(!ShadedFamily)return FamilyFace(x,y,z);
        var k=cardDye;double a=Math.Abs(x),front=Ease.Ramp(z,-4,8),fg=Ease.Ramp(z,3,11),n=y+.188*z;
        int c=Blend(k.Base,k.Accent,.52*Ease.Ramp(y,-2,18));
        double edge=-4.35+.144*a+2.55*Ease.Pulse(a,0,6.81);
        double chin=Ease.Ramp(y,edge+1.76,edge-2.2)*front;
        if(CoatStyle==18){
            c=Blend(c,k.Bib,.55*Ease.Ramp(y,5,-9));
            c=Blend(c,k.Detail,.235*Ease.Ramp(n,8,22));
            c=Blend(c,k.Detail,.52*SoftTab(a,y,z));
            if(a>12)c=Blend(c,k.Detail,.24*Ease.Ramp(a,12,16.5)*Ease.Pulse(y+.22*z,2.2,2.46));
            if(coat==Siamese){
                c=Blend(k.Bib,c,.19+.39*Ease.Ramp(y,-13,19));
                double mask=Math.Min(Ellipse(x,y+3,13.6,15.1),Ellipse(a-9.25,y-1,8.3,10.46));
                return Blend(c,0x593333,front*Ease.Ramp(mask,1.56,.38));
            }
            if(coat==Cow||coat==Ragdoll){
                c=Blend(c,coat==Cow?0x382737:0x724639,coat==Cow?Ease.Ramp(.23*x+y+.16*z+2*Math.Sin(.25*x),-2.4,1.64):.65*Ease.Ramp(y+z,-4,6));
                double split=Ease.Ramp(Math.Abs(x+(coat==Cow?2.6:0))+.88*y,7.19,5.12)*fg;
                return Blend(c,k.Bib,Math.Max(split,chin));
            }
            if(coat==WhiteCat)c=Blend(c,k.Bib,.9*Ease.Ramp(y+.23*x,15,6));
            if(coat==3)c=Blend(c,0x674438,Ease.Ramp(x-.55*y,-3.1,-5.7));
        }
        if(CoatStyle==16||CoatStyle==15){
            c=Blend(c,k.Detail,(CoatStyle==16?.68:.23)*Ease.Ramp(y-.65*x,-5,9));
            double taper=CoatStyle==16?Math.Abs(x-3.4)+.97*y+.16*x:Math.Abs(x)+.82*y;
            double bridge=Ease.Ramp(taper,6.53,4.86)*fg;
            chin=Math.Max(bridge,Ease.Ramp(y-.016*a*a+.23*x,-3.85,-5.85)*front);
            if(CoatStyle==16)c=Blend(c,k.Bib,Ease.Ramp(x-.43*y,3.5,6.85)*Ease.Ramp(z,-13,5));
        }
        if(CoatStyle==12){
            double l=Ellipse(x+12,y-12+.13*z,12.6,16.7);
            double r=Ellipse(x-13,y-11-.02*z,8.72,13.3);
            c=Blend(k.Bib,k.Detail,Ease.Ramp(l,1.18,.96));
            c=Blend(c,k.Accent,Ease.Ramp(r,1.36,1.02));
            c=Blend(c,k.Detail,Ease.Ramp(z,-9.2,-11.6)*Ease.Ramp(y-.26*x,-2,1.36));
        }
        if(CoatStyle==6){
            c=Blend(c,k.Detail,.78*SoftTab(a,y,z));
            double u=y+.18*z-.34*(17-a);
            c=Blend(c,k.Detail,.59*Ease.Ramp(a,11.4,15.1)*Math.Max(Ease.Pulse(u,1.35,2.74),Ease.Pulse(u,6.6,2.42)));
        }
        return Blend(c,k.Bib,chin);
    }
    int SoftCoatBaseBody(double x,double h,double t){
        if(!ShadedFamily)return FamilyBody(x,h,t);
        var k=cardDye;double z=(t-.46)*30,a=Math.Abs(x);
        double plane=h+.15*x+1.91*Math.Cos(.24*z);
        double chest=Ease.Ramp(plane,-3,-11)*Ease.Ramp(t,-.12,.34)*Ease.Ramp(a,16,9.8);
        int c=Blend(k.Base,k.Accent,.66*Ease.Ramp(h,-5,14));
        if(CoatStyle==18){
            c=Blend(c,k.Detail,.34*Ease.Ramp(h,7,17));
            if(coat==Siamese||coat==Ragdoll||coat==WhiteCat)c=Blend(c,k.Bib,(coat==WhiteCat?.96:.83)*Ease.Ramp(h,20,1));
            if(coat==Cow||coat==3)c=Blend(c,0x382737,Ease.Ramp(Ellipse(x+8,z+8.4,17.4,15.3)+(h-7)*(h-7)/356+.16*Math.Sin(.21*z+.37*h),1.22,.86));
        }
        if(CoatStyle==16||CoatStyle==15){
            double f=plane+1.4*Math.Sin(.23*x+.19*z);
            c=Blend(k.Bib,c,Ease.Ramp(f,CoatStyle==16?-1.5:-4,CoatStyle==16?1.4:-1));
            if(CoatStyle==16)c=Blend(c,k.Detail,.54*Ease.Ramp(plane-z*.68,.47,14));
        }
        if(CoatStyle==12){
            double p=Ellipse(x-7,z+6.4,13,15)+(h-5)*(h-5)/310;
            double b=Ellipse(x+8,z-10,14.7,12.3)+(h-8)*(h-8)/314;
            c=Blend(k.Bib,k.Detail,Ease.Ramp(p,1.24,.96));
            c=Blend(c,k.Accent,Ease.Ramp(b,1.22,.94));
        }
        if(CoatStyle==6){
            double v=z+.46*(h-7)+.29*x;
            double marks=Math.Max(Ease.Pulse(v,-9.5,4.3),Math.Max(Ease.Pulse(v,-.22,3.25),Ease.Pulse(v,9.7,4.22)));
            c=Blend(c,k.Detail,(CoatStyle==6?.76:.38)*marks*Ease.Ramp(plane,0,13));
        }
        return Blend(c,k.Bib,chest);
    }
    int SoftCoatTail(double u){
        var k=cardDye;
        int c=Blend(k.Base,k.Accent,Ease.Ramp(u,0,.57));
        switch(CoatStyle){
            case 2:case 3:case 8:case 20:c=Blend(k.Detail,k.Accent,.57*Ease.Ramp(u,0,.71));break;
            case 12:c=Blend(k.Accent,k.Detail,Ease.Ramp(u,.27,.34));break;
            case 16:case 15:c=Blend(k.Detail,k.Accent,Ease.Ramp(u,0,.71));break;
            case 7:case 26:case 22:c=TortieFur(39*u,6,false);break;
            case 4:case 6:case 10:case 14:case 17:case 18:case 21:case 23:case 24:{
                double rings=Ease.Fraction(u*(CoatStyle==17?5.44:3.81)+.07);
                double bands=Ease.Window(rings,.14,.29,.54,.78)*Ease.Ramp(u,.05,.22);
                c=Blend(c,k.Detail,(CoatStyle==18?.35:.74)*bands);break;
            }
        }
        if(coat==Cow||coat==Siamese)c=Blend(c,k.Detail,.7);
        if(CoatStyle==18&&(coat==Cow||coat==Siamese))c=Blend(k.Detail,coat==Cow?0x342032:0x613733,.88);
        return Blend(c,k.Tail,Ease.Ramp(u,.77,.95));
    }
    int SoftCoatLeg(V q,int i,double d){
        var k=cardDye;
        double lo=CoatStyle==18?3.6:CoatStyle==8||CoatStyle==2?6.41+i*1.47:6.57+(i%2)*2.15;
        bool point=CoatStyle==14||CoatStyle==19;
        double soft=point?13.66:CoatStyle==18?10.9:5.42;
        int c=Blend(look[4],k.Base,Ease.Ramp(d,lo,lo+soft));
        if(CoatStyle==12||CoatStyle==16||CoatStyle==22)c=RGB(k.Bib);
        double root=Ease.Ramp((q-mounts[i]).Squared,672,272)*Ease.Ramp(d,6,14);
        if(root>0)c=Blend(c,SkinBody(q),root);
        return c;
    }
    int SoftCoatEar(V pos,double u){
        var k=cardDye;
        if(coat==Cow||coat==Siamese||coat==Ragdoll)return Blend(k.Detail,0x241f2d,coat==Ragdoll?.19:.46);
        if(coat==3&&pos.x<0)return Blend(k.Detail,0x31272a,.52);
        if(CoatStyle==26)return RGB(pos.x<0?k.Glint:k.Detail);
        if(CoatStyle==12||CoatStyle==22||CoatStyle==7)return RGB(pos.x<0?k.Detail:k.Accent);
        if(CoatStyle==16)return RGB(pos.x<0?k.Detail:k.Bib);
        if(CoatStyle==20)return RGB(pos.x<0?k.Detail:k.Base);
        if(CoatStyle==3)return Blend(k.Accent,k.Detail,.66*u);
        if(CoatStyle==14||CoatStyle==19)return Blend(k.Accent,k.Detail,.47+.49*u);
        return Blend(k.Accent,k.Detail,.36+.53*u);
    }
}
#endif
