#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideLagoonPose(){
        if(tide>=CardTide.Maratus){TideWonderPose();return;}
        double pulse=Math.Sin(tideWave);
        double awake=tideWake;
        double sway=awake*Math.Sin(beat*2.32);
        switch(tide){
            case CardTide.Cobra:
                tideCrown=new V(15.68,12.26,15.22);
                p.head.y+=awake*(14.87+1.24*sway+8.24*tideSwim);
                p.head.z-=3.21*awake;
                p.head.x+=3.41*sway*(1-tideSwim);
                p.chest.y+=8.73*awake;
                p.look.y+=.056*sway;
                TideUncoil();
                return;
        }
        double blink=Ease.Pulse(Ease.Fraction(beat*.31+tide*.24),.53,.041);
        p.open*=awake*(1-blink);
        double surge=Ease.Ramp(p.head.z,19,34);
        double lean=p.head.x*.46;
        double bob=(.36+.64*awake)*(1.87*Math.Cos(beat*2.37)+1.93*pulse);
        double height=(tide==CardTide.Sunfish?51.19:29.74)+bob+.18*(p.head.y-27);
        double reach=surge*2.69;
        p.ground=0;
        p.hips=new V(-lean*.47,height-1.61,-13.22);
        p.chest=new V(lean*.37,height,3.38);
        p.head=new V(lean,height+2.3,15.33+reach);
        p.look.x*=.63;p.look.y=.67*p.look.y-.046;p.look.z*=.56;
        p.roll+=.057*pulse*awake;
        if(tide==CardTide.Sunfish){
            tideCrown=new V(14.24,25.52,26.87);
            p.head=new V(lean*.41,height,1.29+reach);
            p.look*=.56;p.roll+=.12*sway;
        }else if(tide==CardTide.Hammerhead){
            tideCrown=new V(17.54,10.15,15.03);
            p.head.z+=2.86;
            p.head.x+=1.74*pulse;
            p.look.x+=.131*pulse;
        }else{
            tideCrown=new V(18.27,16.43,17.57);
            p.head.y+=2.27+sway*1.48;
            p.look.z+=.084*sway;
        }
        for(int i=0;i<4;i++)p.Put(i,i<2?p.head+new V(i==0?7:-7,-5,12):p.hips);
    }
    void TideLagoon(){
        if(tide>=CardTide.Maratus){TideWonder();return;}
        switch(tide){
            case CardTide.Croc:TideCroc();break;
            case CardTide.Cobra:TideCobra();break;
            case CardTide.Lobster:TideLobster();break;
            case CardTide.Sunfish:TideSunfish();break;
            case CardTide.Hammerhead:TideHammer();break;
            case CardTide.Manatee:TideManatee();break;
        }
    }
    int TideLagoonMask(V v){
        if(tide>=CardTide.Maratus)return TideWonderMask(v);
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        int paint=TFur;
        switch(tide){
            case CardTide.Croc:
                if(y<-3.68)paint=TBib;
                else if(y>2.1&&TideMottle(v*.85))paint=TMark;
                return paint;
            case CardTide.Cobra:
                if(y<-2.54+.009*x*x)paint=TBib;
                if(y>5.2&&x<4.14-.14*z)paint=TBill;
                if(y>1.78&&x>9.4&&z<7.36)paint=TMark;
                return TideEyes(v,.606,1.06,4.27,paint,TBill);
            case CardTide.Lobster:
                if(y<-.31)paint=TBib;
                else if(z<4&&TideMottle(v))paint=TBill;
                return paint;
            case CardTide.Sunfish:
                if(y<-10.56-.18*z)paint=TBib;
                else if(y<1.61-.31*z)paint=TLight;
                else if(y>12.71-.29*z)paint=TShade;
                if(z<15&&TideMottle(new V(y,.28*x,z)))paint=TFoam;
                if(z>1&&z<3.31&&y>-1.82&&y<7.74)paint=TMark;
                // Match the apparent radius on a tall, laterally compressed skull.
                return TideEyes(new V(1.51*v.x,y,1.51*z),.759,3.51,4.94,paint,TFoam);
            case CardTide.Hammerhead:
                return y<-1.16+.018*x*x?TBib:TFur;
            default:
                if(y<-3.53)paint=TBib;
                if(z>6&&Ellipse(x-10.71,y-3.11,5.86,4.82)<1)paint=TLight;
                return TideEyes(v,.61,3.1,3.68,paint,TLight);
        }
    }
    int TideLagoonBib(V v){
        if(tide>=CardTide.Maratus)return TideWonderBib(v);
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        switch(tide){
            case CardTide.Croc:
                if(y<-2.16+.011*x*x)return TBib;
                if(y>3.21&&TideMottle(v))return TBill;
                return TFur;
            case CardTide.Lobster:
                if(y<-1.28)return TBib;
                return TideMottle(v*.84)?TBill:TFur;
            case CardTide.Hammerhead:
                if(y<-2.42)return TBib;
                if(z>3.64&&z<12.61&&Math.Abs(y)<4.26&&Ease.Fraction((z+.163*y)/3.16)<.35)return TMark;
                return TFur;
            default:return y<-3.83?TBib:TFur;
        }
    }
}
#endif
