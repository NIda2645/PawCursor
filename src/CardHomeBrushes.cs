#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeNeighborTail(WearFrame f){
        if(home==CardHome.Wombat)return;
        double t=homeClock,sign=HomeTailSide;
        if(home==CardHome.Bengal){
            double jitter=homeAct*5.88*Math.Sin(t*12.79);
            for(int i=0;i<=Segments;i++){
                double u=(double)i/Segments,r=4.59-1.73*u;
                V q=tail[i]+body.side*(jitter*Ease.Ramp(u,.63,1));
                int hue=u>.89||Ease.Fraction(6.41*u)<.28?HmMark:HmCoat;
                Round(AboveFloor(q,r+.59),r,hue);
            }
            return;
        }
        if(home==CardHome.SnowLeopard){
            // The end of the tail curls around the haunch toward the head.
            // A seated cat follows its tip instead of tracking a free point.
            for(int i=0;i<=37;i++){
                double u=i/37.0;
                double arch=Math.Sin(2.49*u);
                double a=homeAct;
                double turn=.79+stand*.56+.69*a;
                double x=sign*(26.8*arch+4.4*u+4.11*u*homeWag);
                double y=-4.6*arch+u*u*(16.9+23.1*a+6.31*homeWag);
                double z=-29.42*Math.Sin((4.11-.74*turn)*u)+19.1*a*u*u;
                V low=new V(sign*23.81*Math.Sin(2.32*u),-6.27*u,-22.1*Math.Sin(3.96*u));
                V q=V.Mix(low,new V(x,y,z),homeWake);
                int ink=u>.92?HmBib:Ease.Fraction(5.36*u)<.34?HmMark:HmCoat;
                f.Dot(q.x,q.y,q.z,6.49+1.08*arch-.34*u,ink);
            }
            return;
        }
        bool pom=home==CardHome.Spitz,bichon=home==CardHome.Bichon;
        if(pom||bichon||home==CardHome.Husky){
            var plume=f.Turn(-sign*(.21+.31*homeWag),.23*(1-homeWake),0);
            double rise=pom?13.51:bichon?11.92:16.53,reach=pom?12.61:bichon?9.45:16.78;
            double turn=pom?4.34:bichon?3.87:3.43,width=sign*(pom?16.66:bichon?11.8:8.6);
            ArcBasis(plume,rise,reach,turn,width,bichon?HmBib:pom?HmPatch:HmCoat,HmBib);
            for(int i=0;i<=26;i++){
                double u=i/26.0,phi=u*turn;
                double arch=Math.Sin(Math.PI*u);
                double x=width*u,y=rise*(1-Math.Cos(phi)),z=-reach*Math.Sin(phi);
                double r=pom?6.8+4.32*arch-3.22*u:bichon?4.57+1.82*arch:5.74+2.17*arch-u;
                y+=homeAct*Math.Sin(t*9.6)*2.81*u*(pom?1:.24);
                plume.Dot(x,y,z,r,u>.86?HmLoopTip:HmLoop);
                if(pom&&i>1 && i%3==0){
                    var tuft=plume.Move(x,y,z).Turn(.18*sign,phi-.98,.26*sign);
                    tuft.Oval(3.67*sign,0,0,4.71,9.17,5.45,u>.51?HmBib:HmPatch);
                }
                if(!pom&&!bichon)plume.Dot(x,y-3.71*arch,z+3.9*arch,r*.72,HmBib);
                if(bichon&&i>12&&i%3==0)plume.Dot(x+sign*3.4,y+1.8,z,4.22,HmBib);
            }
            return;
        }
        bool shortTail=home==CardHome.Marmot||home==CardHome.Badger;
        bool lab=home==CardHome.Labrador,wolf=home==CardHome.Wolf;
        bool cat=home==CardHome.Persian;
        double sweep=lab?.46+.51*homeAct:cat?.26:.22;
        var shaft=f.Turn(-sign*(.16+.51*stand)-sweep*homeWag,0,0);
        double size=shortTail?18.79:lab?36.92:cat?43.43:wolf?47.78:34.41;
        for(int i=0;i<=26;i++){
            double u=i/26.0,arch=Math.Sin(Math.PI*u);
            double x=sign*(wolf?11.28:8.89)*u*u;
            double y=lab?u*(6.81+homeAct*7.97):cat?-4.29*arch+13.69*u*u:
                wolf?-14.63*arch+3.91*homeWag*u:-8.73*u+7.2*arch;
            double z=-size*u;
            double r=lab?6.66-u*4.28:shortTail?5.76+1.64*arch-2.87*u:
                cat?7.32+3.58*arch-u*2.49:6.39+3.19*arch-u*3.06;
            V fold=new V(sign*size*.62*Math.Sin(u*2.27),-6.87*u,-size*.46*Math.Sin(4.16*u));
            V point=V.Mix(fold,new V(x,y,z),homeWake);
            int dye=lab?HmCoat:home==CardHome.Badger?HmBib:cat?(u>.39?HmPatch:HmCoat):
                u>.73?HmMark:wolf?HmShade:HmCoat;
            if(look.CardCoat==27)dye=u<.31?HmPatch:HmMark;
            if(look.CardCoat==28)dye=u<.26?HmBib:u>.71?HmMark:HmPatch;
            shaft.Dot(point.x,point.y,point.z,r,dye);
            if(cat&&i>1&&i%3==0){
                var lockOfHair=shaft.Move(point.x,point.y,point.z).Turn(.16*sign,-.64,.31);
                lockOfHair.Oval(2.74*sign,2.36,0,r*.83,r*1.32,r*.77,dye);
            }
            if(wolf&&u<.79)shaft.Dot(point.x,point.y-3.57,point.z,r*.73,HmPatch);
        }
    }

    static double NeighborRosette(double x,double y,double thick){
        int row=(int)Math.Floor(y);
        double shift=x+.5*row;
        int col=(int)Math.Floor(shift);
        int n=(col*61+row*77+col*row*33)&31;
        x=shift-col-.434-.033*(n%5);y-=row+.44+.03*(n%4);
        double d=x*x+y*y*(.82+.16*(n%3))+.29*x*y;
        double r=.088+.014*(n%5);
        double ring=Ease.Window(d,r*.19,r*thick,r-.023,r+.019);
        double gap=Ease.Ramp(Math.Abs(y+(n%2==0?.64:-.58)*x),.085,.02);
        return ring*(1-.87*gap*Ease.Ramp(x,-.11,.17));
    }
    int HomeNeighborBack(double u,double h,double side){
        double a=Math.Abs(side);
        int c=fur;
        double bib=Ease.Ramp(h,-5.61,-12);
        switch(home){
            case CardHome.Husky:
                double saddle=h-.42*a+5.1*u;
                c=Blend(c,stripe,Ease.Ramp(saddle,5,16)*.78);
                bib=Math.Max(Ease.Ramp(saddle,1.6,-2.3),Ease.Ramp(u,.74,.98));
                break;
            case CardHome.Labrador:
                c=Blend(c,stripe,.41*Ease.Ramp(h,-5,14));
                bib*=.22;break;
            case CardHome.Persian:
                c=Blend(c,house.Patch,.46*Ease.Ramp(h,-7,14));
                bib=Math.Max(bib,Ease.Ramp(u,.48,.83));break;
            case CardHome.Bengal:case CardHome.SnowLeopard:
                bool ice=home==CardHome.SnowLeopard;
                double x=u*(ice?2.77:3.41)+h*.017+side*.019;
                double y=h*.088+.31*u;
                double ring=NeighborRosette(x,y,ice?.51:.43)*Ease.Ramp(a,5.41,10.28);
                if(h>6.3)ring=Math.Max(ring,NeighborRosette(3.86*u+.19,.091*side+.16,.51)*Ease.Ramp(h,6.3,10.87));
                if(u<-.05)ring=Math.Max(ring,NeighborRosette(.11*side,.088*h,.48)*Ease.Ramp(u,-.05,-.27));
                if(!ice){
                    double lines=Math.Abs(a-3.61-.42*u);
                    ring=Math.Max(ring,.82*Ease.Ramp(lines,2.34,.87)*Ease.Ramp(h,7.22,11.51));
                }
                c=Blend(c,stripe,ring);
                break;
            case CardHome.BatFox:
                c=Blend(c,house.Patch,.72*Ease.Ramp(h,2.1,11));
                bib=Math.Max(bib,Ease.Ramp(u,.61,1));break;
            case CardHome.Wombat:
                c=Blend(house.Patch,fur,Ease.Ramp(h,-8,4));
                bib*=.54;break;
            case CardHome.Marmot:
                c=Blend(c,house.Patch,Ease.Ramp(h,2.61,12)*.7);
                bib=Ease.Ramp(h,.29,-7.46);
                break;
            case CardHome.Badger:
                c=Blend(stripe,fur,Ease.Ramp(h,-3.78,6.52));
                bib=.57*Ease.Ramp(u,.63,.94)*Ease.Ramp(h,-1,10);break;
            case CardHome.Wolf:
                c=Blend(house.Patch,c,Ease.Ramp(h,-5.31,5));
                c=Blend(c,stripe,.71*Ease.Ramp(h-.41*a,3,14));
                bib=Ease.Ramp(h,-6.78,-12.81);break;
        }
        return Blend(c,muzzle,bib);
    }
    int HomeNeighborMask(double x,double y,double z){
        double a=Math.Abs(x),front=Ease.Ramp(z,-1.1,7);
        double cheeks=Ease.Ramp(y-.022*a*a,-3,-5.8);
        int c=fur;
        switch(home){
            case CardHome.Husky:
                double temples=Ease.Ramp(Ellipse(a-9.07,y-.38,8.41,8.56),1.13,.84);
                double blaze=Ease.Ramp(a,1.99,.87)*Ease.Ramp(y,10.91,6.46);
                c=Blend(c,stripe,Ease.Ramp(y,4,13)*.64);
                return Blend(c,muzzle,front*Math.Max(Math.Max(cheeks,temples),blaze));
            case CardHome.Spitz:
                return Blend(fur,muzzle,front*Ease.Ramp(y-.026*a*a,-2.86,-7.16));
            case CardHome.Labrador:
                return Blend(fur,stripe,.79*front*Ease.Ramp(Ellipse(a,y+6,10.67,9.32),1.36,.57));
            case CardHome.Bichon:return Blend(muzzle,house.Patch,.27*Ease.Ramp(a,9,19));
            case CardHome.Persian:
                double mask=Ease.Ramp(Ellipse(x,y+3.19,18.89,13.72),1.41,.43);
                c=Blend(c,house.Patch,front*mask);
                c=Blend(c,stripe,Ease.Ramp(Ellipse(a-9.62,y-.29,8.63,7.43),1.29,.49)*front);
                return Blend(c,muzzle,front*Ease.Ramp(y,-7.56,-12.41));
            case CardHome.Bengal:case CardHome.SnowLeopard:
                bool snow=home==CardHome.SnowLeopard;
                c=Blend(c,muzzle,front*Math.Max(cheeks,Ease.Ramp(Ellipse(a-10.16,y-.41,9.21,8.61),1.08,.72)));
                double bar=Math.Abs(y+.37*a-.34);
                double line=Ease.Ramp(bar,1.61,.59)*Ease.Ramp(a,10.1,14.43);
                if(snow){
                    double spots=HomeSpots(x*.149+z*.071,y*.18+z*.02);
                    line=Math.Max(line,.96*spots*Ease.Ramp(y+.016*a*a,4.55,8.43));
                }else{
                    double fork=Math.Min(a,Math.Abs(a-.33*y-2.21));
                    line=Math.Max(line,Ease.Ramp(fork,1.79,.83)*Ease.Ramp(y,5.46,9.43));
                }
                return Blend(c,stripe,line);
            case CardHome.BatFox:
                c=Blend(c,muzzle,front*Ease.Ramp(y-.036*a*a,4,-3));
                return Blend(c,stripe,front*Ease.Ramp(Ellipse(a-10.41,y-.59,10.39,7.19),1.17,.71));
            case CardHome.Wombat:
                return Blend(c,house.Patch,front*Ease.Ramp(Ellipse(x,y+4.67,13.16,9.71),1.24,.62));
            case CardHome.Marmot:
                c=Blend(c,house.Patch,front*Ease.Ramp(Ellipse(a-10.57,y,8.57,7.03),1.07,.84));
                return Blend(c,muzzle,cheeks*front);
            case CardHome.Badger:
                double center=9.04+.51*y-.009*y*y;
                c=Blend(fur,muzzle,front);
                return Blend(c,stripe,front*Ease.Ramp(Math.Abs(a-center),5.18,3.64));
            default:
                c=Blend(c,house.Patch,front*Ease.Ramp(y,8,-2));
                c=Blend(c,muzzle,front*Math.Max(cheeks,Ease.Ramp(y-.81*a,-6.1,-8.1)));
                return Blend(c,stripe,front*Ease.Ramp(a-.39*y,2.66,.16)*Ease.Ramp(y,1.72,10.61));
        }
    }
}
#endif
