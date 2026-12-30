#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    double tideSwim,tidePuff;
    void TideWaterPose(){
        tidePuff=0;
        if(CardTide.Swims(tide)){
            TideCurrent();
            if(TideShallows)return;
        }else{
            tideSwim=Ease.Limit(p.cradle.z);
            double rest=beat*(.71+1.06*tideWake)+tide*.67;
            tideWave=Math.Atan2(Ease.Mix(Math.Sin(rest),p.cradle.x,tideSwim),
                Ease.Mix(Math.Cos(rest),p.cradle.y,tideSwim));
        }
        bool lids=tide==CardTide.Dolphin||tide==CardTide.Humpback||tide==CardTide.Narwhal;
        if(lids){
            double wink=Ease.Pulse(Ease.Fraction(beat*.244+tide*.16),.53,.036);
            p.open*=tideWake*(1-wink);
        }
        if(tide>=CardTide.Croc){TideLagoonPose();return;}
        if(tide>=CardTide.Dragonfly&&tide<=CardTide.HornedFrog&&tide!=CardTide.Narwhal){TideShorePose();return;}
        if(tide==CardTide.Salamander){
            tideCrown=new V(18.45,11.64,15.57);
            p.head.y+=1.57;
            return;
        }
        double pulse=Math.Sin(tideWave);
        double d=.39+.61*tideWake;
        double surge=Ease.Ramp(p.head.z,19,35);
        double bob=d*(1.87*Math.Sin(beat*3.12)+1.6*pulse);
        double depth=26.9+.18*(p.head.y-29)+bob+2.8*surge;
        double bend=p.head.x*.43;
        double nod=.028*(p.head.y-26)*(1-tideSwim);
        double hit=tideDraw*3.6;
        double breathe=tideWake*(.5+.5*Math.Sin(beat*2.18));
        p.hips=new V(-bend*.34,depth-1.66,-11.8);
        p.chest=new V(.31*bend,depth,2.82);
        p.head=new V(.76*bend,depth+2.38+nod*4.83-hit,15.54+hit);
        p.ground=0;
        p.look.x*=.66;p.look.y=.76*p.look.y-.073-.052*nod;p.look.z*=.69;
        p.roll+=.083*pulse*d+.18*p.snooze;
        switch(tide){
            case CardTide.Narwhal:
                tideCrown=new V(18.63,16.43,17.43);p.head.z+=.4;break;
            case CardTide.Dolphin:
                tideCrown=new V(17.13,15.36,17.45);
                p.head.y+=1.24;p.head.z+=1.96;break;
            case CardTide.Humpback:
                tideCrown=new V(20.86,17.8,22.3);
                p.head.y+=.48;p.head.z+=1.14;break;
            case CardTide.Puffer:
                tidePuff=Ease.Limit(.93*Ease.Window(Ease.Fraction(beat/4.83),.16,.32,.56,.78)*tideWake+
                    1.04*p.mouth+.86*tideDraw);
                tideCrown=new V(21.73+5.27*tidePuff,20.74+6.79*tidePuff,23.6+3.7*tidePuff);
                p.head.y+=2.84*tidePuff;p.head.z=4.3+hit;
                p.chest=p.head+new V(0,-1.21,-7);p.hips=p.head+new V(0,-1.82,-13.7);break;
            case CardTide.Manta:
                tideCrown=new V(23,8.54,20.48);
                p.head.z=6.74+hit;p.head.y+=1.84;
                p.look*=.41;break;
            case CardTide.Clownfish:
                tideCrown=new V(13.74,17.16,16.28);
                p.head.y-=.52;p.head.z=13.38+hit;
                p.look.x*=.4;p.look.y*=.58;break;
            default:
                tideCrown=new V(13.78,13.64,13.28);
                p.hips=new V(-1.03,18.73+bob*.48,-3.61);
                p.chest=new V(.37*bend,38.53+bob,1.05);
                p.head=new V(.94*bend,59.46+1.27*bob+nod*3.21-hit,6.13+surge*3.62);
                p.look.x+=.16*Math.Sin(beat*1.67)*d;
                p.look.y+=.078*breathe;break;
        }
        for(int i=0;i<4;i++)p.Put(i,i<2?p.head+new V(i==0?5:-5,-5,12):p.hips);
    }
    void TideWater(){
        if(tide>=CardTide.Croc){TideLagoon();return;}
        switch(tide){
            case CardTide.Dolphin:case CardTide.Humpback:case CardTide.Narwhal:TideWhale();break;
            case CardTide.Dragonfly:TideDragonfly();break;
            case CardTide.Walrus:TideWalrus();break;
            case CardTide.Mudskipper:TideSkipper();break;
            case CardTide.HornedFrog:TideHorned();break;
            case CardTide.Manta:TideRay();break;
            case CardTide.Puffer:TideBall();break;
            case CardTide.Clownfish:TideClown();break;
            case CardTide.Salamander:TideNewt();break;
            case CardTide.Fiddler:TideCrab();break;
            case CardTide.Seahorse:TidePony();break;
        }
    }
    void TideRib(V origin,Axes a,double rx,double ry,double rz){
        tideRibFrame=a;tideMass=origin;tideRibs=new V(rx,ry,rz);
        TideOval(origin,a,tideRibs,TBody);
    }
    int TideWaterMask(V v){
        if(tide>=CardTide.Croc)return TideLagoonMask(v);
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        int paint=TFur;
        switch(tide){
            case CardTide.Narwhal:
                if(y<-2.43)paint=TBib;
                if(y>3&&TideMottle(v))paint=TMark;
                return TideEyes(v,.63,.38,4.46,paint,TFoam);
            case CardTide.Walrus:
                if(y<-3.46)paint=TBib;
                else if(y<4&&Ellipse(x-9.2,y-2.69,6.27,5.44)<1)paint=TLight;
                return TideEyes(v,.56,3.46,3.97,paint,TLight);
            case CardTide.Dragonfly:return y<-.43?TBib:TFur;
            case CardTide.Mudskipper:
                if(y<-.87)paint=TBib;
                else if(y>1.8&&TideMottle(v))paint=TBill;
                return paint;
            case CardTide.HornedFrog:
                if(y<-1.79+.011*x*x)paint=TBib;
                else if(y>1&&TideMottle(v*.56))paint=TMark;
                return paint;
            case CardTide.Dolphin:
                if(y<-.29*x-2.36)paint=TBib;
                else if(Math.Abs(y+1.37)<1.84&&z<9)paint=TShade;
                return TideEyes(v,.68,.64,4.12,paint,TBib);
            case CardTide.Humpback:
                if(y<-4.11+.024*x*x-.018*z*z)paint=TBib;
                if(y>6.21&&Ellipse(x-8.94,z-8.36,4.63,2.32)<1)paint=TShade;
                return TideEyes(v,.75,1.21,4.24,paint,TFoam);
            case CardTide.Puffer:
                if(y<-3.6+.009*x*x)paint=TBib;
                else if(Ellipse(x-15.37,y+2.96,3.1,2)<1&&z>8.5)paint=TRose;
                else if(y>7.83){
                    double u=Ease.Fraction(.106*v.x+.064*z)-.5;
                    double w=Ease.Fraction(.134*y+.073*z)-.5;
                    if(u*u+w*w<.046)paint=TMark;
                }
                return TideEyes(v,.536,2.87,4.91+1.1*tidePuff,paint,TBib);
            case CardTide.Manta:
                if(y<-.73)paint=TBib;
                else if(y>4.64&&Ellipse(x-13.32,z-3.14,3.84,7.28)<1)paint=TFoam;
                return paint;
            case CardTide.Clownfish:
                double d=z+.012*(y-2.7)*(y-2.7);
                if(d<1.11)paint=TMark;
                else if(d<5.68)paint=TBib;
                else if(d<6.93)paint=TMark;
                return TideEyes(v,.61,2.46,4.58,paint,TWhite);
            case CardTide.Salamander:
                if(y<-3.18+.04*x)paint=TBib;
                if(y>1.82&&(Ellipse(x-12.2,z+3.14,4.68,9.17)<1||Ellipse(x-4.86,z-6.65,3.98,3.31)<1))paint=TMark;
                return TideEyes(v,.599,2.14,4.43,paint,TMark);
            case CardTide.Fiddler:
                if(y<-3.51)paint=TBib;
                else if(y>-1.1&&z<8&&Ellipse(x-13.73,z+2.13,4.76,6.38)<1)paint=TCoral;
                return paint;
            default:
                if(y<-1.24&&Ellipse(x-9.41,y+3,2.46,1.68)<1)paint=TCoral;
                if(y>7.4&&z<5.3)paint=TBill;
                return TideEyes(v,.617,1.31,4.27,paint,TCream);
        }
    }
    int TideWaterBib(V v){
        if(tide>=CardTide.Croc)return TideLagoonBib(v);
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        switch(tide){
            case CardTide.Narwhal:return y<-4?TBib:TideMottle(v)?TMark:TFur;
            case CardTide.Walrus:return y<-2?TLight:TFur;
            case CardTide.Dragonfly:return Math.Abs(z)<4?TMark:TFur;
            case CardTide.Mudskipper:return y<-2?TBib:TideMottle(v)?TBill:TFur;
            case CardTide.HornedFrog:return y<-3?TBib:TideMottle(v*.6)?TMark:TFur;
            case CardTide.Dolphin:case CardTide.Humpback:
                if(y<-4.56+.009*x*x)return TBib;
                if(y<1.08+.21*z)return TLight;
                return TFur;
            case CardTide.Clownfish:
                double belt=Math.Abs(z+2.64-.003*y*y-.16*y);
                double rear=Math.Abs(z+19.7+.041*y);
                if(belt<4.28||rear<2.74)return TBib;
                if(belt<6.33||rear<4.16)return TMark;
                return TFur;
            case CardTide.Salamander:
                if(y<-.37)return TBib;
                double side=v.x<0?1:-1;
                double a=Ease.Fraction((z+3.09*side)/14.19)-.5;
                if(Ellipse(x-5.86-1.36*side,a,4.28,.39)<1)return TMark;
                if(Ellipse(x-12.84,y-2.9,2.71,3.44)<1&&z>-.11)return TMark;
                return TFur;
            case CardTide.Manta:return y<-.24?TBib:TFur;
            case CardTide.Seahorse:
                if(z>2.4)return TBib;
                if(Math.Abs(Ease.Fraction(y/5.83)-.5)<.125)return TBill;
                return TFur;
            default:return TFur;
        }
    }
}
#endif
