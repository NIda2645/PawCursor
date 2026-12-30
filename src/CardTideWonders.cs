#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideWonderPose(){
        bool show=CardState=="knead"||CardState=="purr360";
        double sway=Math.Sin(beat*2.36)*tideWake;
        tideFlight=tideSwim;
        if(tide<=CardTide.Luna)p.open*=tideWake;
        if(tide==CardTide.Maratus){
            tideCrown=new V(18.83,14.56,15.62);
            double idle=Ease.Window(Ease.Fraction(beat*.238),.01,.18,.52,.83);
            tidePuff=tideWake*(show?1:.31+.69*idle);
            p.head.y-=4.11*tideWake;p.head.z+=4.16;
            p.hips.y-=1.38;p.chest.y-=1.26;
            p.look.y-=.078;
            return;
        }
        if(tide==CardTide.Beetle){
            tideCrown=new V(16.28,12.56,14.27);
            double flex=Ease.Pulse(Ease.Fraction(beat*.54),.49,.26)*tideWake;
            p.head.z-=3.2;p.head.y+=1.64;
            p.look.y+=.106*flex-.063;
            tidePuff=Ease.Limit(Math.Max(tideFlight,show?.73*flex:.084*flex));
            return;
        }
        if(tide==CardTide.Luna){
            tideCrown=new V(13.61,12.02,12.94);
            p.head.y+=1.38;p.head.z+=2.74;p.look.y-=.12;
            double rise=tideWake*(1-tideFlight);
            p.offset.y+=rise*(11.15+1.26*Math.Cos(beat*3.61));
            p.ground*=1-rise;
            tideFlight=Ease.Limit(tideFlight+rise);
            return;
        }
        double pulse=Math.Sin(tideWave);
        double surge=Ease.Ramp(p.head.z,19,34);
        double depth=31.28+.24*(p.head.y-27)+(1.41*pulse+1.68*sway)*(.46+.54*tideWake);
        double bend=.47*p.head.x;
        double blink=Ease.Pulse(Ease.Fraction(.26*beat+tide*.43),.57,.052);
        p.open*=tideWake*(1-blink);
        p.ground=0;p.look*=.72;p.look.y-=.084;
        p.roll+=.092*pulse*tideWake;
        p.hips=new V(-bend*.61,depth-1.78,-14.81);
        p.chest=new V(bend*.27,depth,2.73);
        p.head=new V(bend,depth+2.41,16.47+surge*2.11);
        if(tide==CardTide.Glaucus){
            tideCrown=new V(13.97,11.74,14.77);
            tidePuff=show?1:.54+.46*sway;
            p.head.y+=.54;p.head.z+=3.11;p.hips.y+=4.16;
        }else if(tide==CardTide.Bobtail){
            tideCrown=new V(20.12,16.32,16.61);
            tidePuff=show?1:.61+.39*sway;
            p.hips=new V(-.3*bend,depth+13.62,-9.42);
            p.chest=new V(.43*bend,depth+8.41,1.74);
            p.head=new V(.81*bend,depth+1.78,8.74+4.1*surge);
            p.look.z+=.086*sway;
        }else{
            tideCrown=new V(24.28,21.43,24.72);
            tidePuff=(show?1:.54+.46*Math.Sin(beat*4.36))*tideWake;
            p.head.z-=10.26;p.head.x+=1.18*pulse;
            p.look.y-=.093;
        }
        for(int i=0;i<4;i++)p.Put(i,i<2?p.head+new V(i==0?7:-7,-5,12):p.hips);
    }
    void TideWonder(){
        switch(tide){
            case CardTide.Maratus:TideSpider();break;
            case CardTide.Beetle:TideStag();break;
            case CardTide.Luna:TideLuna();break;
            case CardTide.Glaucus:TideBlueDragon();break;
            case CardTide.Bobtail:TideSquid();break;
            case CardTide.Angler:TideAngler();break;
        }
    }
    int TideWonderMask(V v){
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        int paint=TFur;
        switch(tide){
            case CardTide.Maratus:
                if(y<-3.3)paint=TBib;
                if(y>6.3&&x>4)paint=TQuill;
                if(y>8.46&&z>2&&x<10.63&&Math.Abs(y-10+.11*x)<1.21)paint=TBill;
                return paint;
            case CardTide.Beetle:
                if(y<-5.26)paint=TFoot;
                if(x<3.13&&y>4)paint=TMark;
                return TideEyes(v,.669,1.29,4.49,paint,TBib);
            case CardTide.Luna:
                if(y<3.76)paint=TBib;
                else if(y>6.58)paint=TLight;
                return TideEyes(v,.61,1.47,4.82,paint,TBib);
            case CardTide.Glaucus:
                if(y<-2.67)paint=TBib;
                if(y>5.29&&x<3.24+.18*z)paint=TMark;
                if(x>9.37&&Math.Abs(y+1.72)<1.24)paint=TQuill;
                return TideEyes(v,.616,1.17,4.24,paint,TFoam);
            case CardTide.Bobtail:
                if(y<-4.15+.013*x*x)paint=TBib;
                else if(y>3.94&&z<10.41&&TideMottle(v))paint=TBill;
                else if(Ellipse(x-13.16,y+3.43,3.34,1.76)<1)paint=TRose;
                return TideEyes(v,.55,2.12,5.13,paint,TBib);
            default:
                if(y<-11+.011*x*x)paint=TBib;
                if(y>11.4&&TideMottle(v*.81))paint=TLight;
                if(y<.67&&y>-4.13&&x>14.34&&Ease.Fraction(z*.23)>.54)return tidePuff>.58?TBill:TSky;
                return TideEyes(v,.596,4.11,5.57,paint,TBill);
        }
    }
    int TideWonderBib(V v){
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        switch(tide){
            case CardTide.Maratus:
                double radius=Math.Sqrt(v.x*v.x+y*y);
                if(radius>21.26)return TFoot;
                if(radius>18.39)return TBill;
                if(Math.Abs(x-6.74-.25*y)<2.12||Math.Abs(x-15.47-.091*y)<1.81)return TMark;
                if(radius<7.82)return TQuill;
                if(y<-5.82)return TFoot;
                return TFur;
            case CardTide.Beetle:return y<-1.21?TFoot:TMark;
            case CardTide.Luna:return y>1.46&&Math.Abs(Ease.Fraction(z*.156)-.5)<.1?TQuill:TBib;
            case CardTide.Glaucus:
                if(y<-.38)return TBib;
                if(x<3.46||x>7.94&&x<10.44)return TMark;
                return TFur;
            case CardTide.Bobtail:
                if(y<-4.14&&z>9.37)return TBib;
                if(TideMottle(v*.88))return TBill;
                return TFur;
            default:return TFur;
        }
    }
}
#endif
