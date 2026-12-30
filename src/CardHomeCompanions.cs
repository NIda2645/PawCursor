#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeDomesticFace(WearFrame f){
        switch(home){
            case CardHome.Spitz:case CardHome.Bichon:HomePuffFace(f);return;
            case CardHome.Persian:case CardHome.Bengal:HomeFelineFace(f);return;
            case CardHome.Labrador:
                for(int s=-1;s<=1;s+=2){
                    double flop=s>0?p.earL:p.earR;
                    var ear=f.Move(15.73*s,9.17,-1.86).Turn(.44*s,-.12-.47*flop,.19*s);
                    ear.Oval(1.18*s,-.64,0,7.82,6.74,7.54,HmMark);
                    ear.Oval(4.41*s,-5.81,.09,6.21,10.34,6.86,HmMark);
                    ear.Oval(6.67*s,-10.84,1.31,4.69,7.63,5.57,HmPatch);
                    ear.Oval(5.28*s,-6.83,5.69,2.81,6.78,1.93,HmCoat);
                    f.Move(10.34*s,7.39,12.52).Turn(.39*s,-.23,-.24*s)
                        .Oval(0,0,0,4.69,1.87,1.94,HmSoft);
                    f.Oval(s*14.84,-5.74,8.48,5.66,6.57,5.29,HmCoat);
                }
                HomeEyes(f,9.49,1.57,14.71,4.69,.44);
                f.Oval(0,-3.41,15.77,6.68,5.79,8.29,HmCoat);
                for(int s=-1;s<=1;s+=2){
                    var lip=f.Move(4.22*s,-6.07,17.77).Turn(.26*s,-.14,.08*s);
                    lip.Oval(0,0,0,5.62,6.24,6.66,HmPatch);
                    lip.Oval(1.16*s,-1.7,1.19,4.23,4.77,5.09,HmCoat);
                    for(int j=0;j<3;j++)lip.Dot((j-1.18)*s*1.64,j==1?.27:-.91,6.29,.54,HmMark);
                }
                HomeNose(f.Move(0,-2.19,24.31),1.47,false);
                HomeSmile(f.Move(0,-7.44,24.21),5.08,homePant);return;
            default:HomeArcticFace(f);return;
        }
    }

    void HomePuffFace(WearFrame f){
        bool pom=home==CardHome.Spitz;
        if(pom)for(int s=-1;s<=1;s+=2){
            HomePointEar(f,s,s>0?p.earL:p.earR,s>0?p.spreadL:p.spreadR,12.39,6.46);
            f.Move(s*8.34,6.72,13.63).Turn(.24*s,-.26,.17*s)
                .Oval(0,0,0,2.53,1.36,1.46,HmBib);
        }
        // A Bichon's ears blend into the round cap. The Spitz has a much
        // narrower bridge, with a fan of separate pointed locks on each side.
        for(int s=-1;s<=1;s+=2){
            double fold=s>0?p.earL:p.earR;
            if(pom){
                f.Oval(14.16*s,-4.13,4.91,8.78,10.16,8.63,HmPatch);
                f.Move(11.19*s,-9.21,8.17).Turn(.24*s,.06,s*.61)
                    .Oval(0,0,0,7.83,10.43,5.38,HmBib);
                for(int j=0;j<4;j++){
                    double y=-10.1+j*5.11;
                    var lockOfHair=f.Move((16.53-.028*y*y)*s,y,1.16).Turn(.21*s,-.07,s*(.92+.071*y));
                    lockOfHair.Oval(0,0,0,5.67,9.13,7.36,j>1?HmCoat:HmPatch);
                    lockOfHair.Oval(-2.16*s,-2.17,4.36,4.31,7.23,5.48,j>1?HmPatch:HmBib);
                }
            }else{
                var ear=f.Move(17.33*s,7.31,-.36).Turn(.27*s,-.31*fold,-.17*s);
                ear.Oval(0,-4.66,0,9.17,11.63,9.35,HmPatch);
                for(int i=0;i<=5;i++){
                    double phi=(i-2.5)*.48+.08*Math.Sin(i*1.78+s*.48);
                    double hi=Math.Sin(phi),across=Math.Cos(phi);
                    double squeeze=hi>0&&HomeCap?1-.33*hi:1;
                    double x=s*(17.62*across+1.15),y=16.21*hi*squeeze;
                    ear=f.Move(x,y,1.83).Turn(.11*s,-.1,s*(phi*.73-.14));
                    double r=8.42+.85*Math.Sin(i*2.66+.72*s);
                    ear.Oval(0,0,0,r,10.4,r+.36,HmCoat);
                    if(i!=3)ear.Oval(-1.67*s,.16,6.51,6.21,7.86+.91*Math.Cos(i*1.38),5.91,HmBib);
                }
                f.Dot(14.14*s,-8.78,8.24,6.83,HmCoat);
            }
        }
        if(!pom){
            f.Oval(0,HomeCap?8.28:13.46,2.8,18.81,HomeCap?8.16:10.64,12.71,HmCoat);
            for(int j=-1;j<=1;j++){
                double y=HomeCap?10.2:15.78-1.49*j*j+.7*j;
                f.Move(j*7.28,y-1.33,8.46).Turn(0,0,.13+.26*j).Oval(0,0,0,8.46,6.17,6.12,HmBib);
            }
        }
        HomeEyes(f,pom?9.14:9.43,pom?1.38:1.19,14.86,pom?5.03:4.84,.43);
        double nose=pom?21.07:19.86;
        for(int s=-1;s<=1;s+=2){
            f.Oval(s*3.55,-5.42,15.49,pom?4.34:5.86,4.82,nose-14.33,HmBib);
            if(!pom)f.Oval(s*12.72,-5.41,12.61,3.21,1.61,1.47,HmBlush);
        }
        HomeNose(f.Move(0,-2.84,nose+.89),pom?.97:1.24,false);
        HomeSmile(f.Move(0,-6.96,nose+.31),pom?4.36:3.84,homePant);
    }

    void HomeArcticFace(WearFrame f){
        bool wolf=home==CardHome.Wolf;
        for(int s=-1;s<=1;s+=2){
            double fold=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            double h=(wolf?17.06:14.16)*(1-.46*p.tuck);
            var ear=f.Move((HomeCap?14.71:12.68)*s,10.36,-1.36)
                .Turn(.34*s,-.16-.61*fold,-s*(.21+.51*spread));
            CupBasis(ear,s,h);
            for(int j=0;j<=9;j++){
                double u=j/9.0,w=(wolf?7.46:8.57)*(1-.84*u);
                ear.Oval(0,u*h,0,w,3.71-1.12*u,5.13-2.31*u,HmRim);
                if(j<8)ear.Oval(0,u*h,2.38,w*.81,3.03,3.35-1.68*u,wolf?HmWarm:HmCream);
                if(j>0&&j<7)ear.Oval(0,u*h,4.88-u,w*.59,2.31,1.53,HmRose);
            }
            for(int j=0;j<3;j++){
                var tuft=f.Move((14.78+j)*s,-8.76+3.69*j,1.93)
                    .Turn(.24*s,.19,s*(.72+j*.13));
                tuft.Oval(0,0,0,4.96,wolf?9.66-j*.66:6.64,6.61,j==0?HmBib:wolf?HmCoat:HmSoft);
            }
            var brow=f.Move(s*9.24,7.53+.31*homeAct,12.84).Turn(.39*s,-.27,wolf?s*.31:-s*.22);
            brow.Oval(0,0,0,wolf?5.07:3.45,1.53,1.62,wolf?HmPatch:HmBib);
        }
        HomeEyes(f,9.73,1.19,14.53,wolf?4.42:5.18,.45);
        double nose=wolf?25.85:22.44;
        f.Oval(0,-3.27,15.34,5.79,5.14,nose-14.04,wolf?HmPatch:HmBib);
        for(int s=-1;s<=1;s+=2){
            f.Oval(3.42*s,-5.96,15.64,4.92,4.33,nose-14.79,HmBib);
            f.Dot(4.33*s,-5.37,nose+.18,.49,HmPatch);
            f.Dot(5.62*s,-5.92,nose-.43,.36,HmMark);
        }
        HomeNose(f.Move(0,-2.73,nose+.88),1.13,false);
        if(!wolf&&homeAct>.3){
            var mouth=f.Move(0,-7.68,nose+.96);
            mouth.Oval(0,0,0,2.83,1.69+2.47*homeAct,1.44,HmLip);
            mouth.Oval(0,-.73,.98,1.37,1.82*homeAct,.69,HmInk);
        }else HomeSmile(f.Move(0,-7.24,nose+.82),4.07,homePant);
    }

    void HomeFelineFace(WearFrame f){
        bool flat=home==CardHome.Persian,snow=home==CardHome.SnowLeopard;
        for(int s=-1;s<=1;s+=2){
            double fold=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            var ear=f.Move((HomeCap?15.11:13.61)*s,10.31,-1.1)
                .Turn(.41*s,-.27-.72*fold,-s*(.32+.56*spread));
            if(snow){
                ear.Oval(0,3.96,0,6.77,8.03,4.41,HmMark);
                ear.Oval(0,3.68,1.23,6.41,7.15,4.38,HmCoat);
                ear.Oval(0,4.67,4.08,4.81,5.12,2.08,HmEar);
                ear.Dot(.21,5.41,-3.46,2.64,HmBib);
            }else{
                double reach=(flat?9.18:13.24)*(1-.56*p.tuck);
                CupBasis(ear,s,reach);
                for(int j=0;j<=8;j++){
                    double u=j/8.0,w=(flat?7.74:7.13)*(1-.63*u);
                    ear.Oval(0,reach*u,0,w,3.23,5.47-2.45*u,HmRim);
                    if(j<8)ear.Oval(0,reach*u,1.89,w*.93,2.98,4.29-2.19*u,flat?HmWarm:HmCup);
                    if(j>0&&j<7)ear.Oval(0,reach*u,5.22-u,w*.68,2.14,1.51,HmRose);
                }
                ear.Dot(0,reach*.52,-3.59,2.37,HmBib);
            }
            if(flat)for(int j=0;j<4;j++){
                var beard=f.Move(s*(13.92+j*1.57),-8.71+3.85*j,3.23).Turn(.24*s,.21,s*(.64+.12*j));
                beard.Oval(0,0,0,5.74,9.47,7.31,j<2?HmBib:HmCoat);
            }
            if(!flat)for(int j=0;j<2;j++){
                var slash=f.Move(s*14.8,-4.21-2.28*j,10.91).Turn(.53*s,.08,-s*.17);
                slash.Oval(0,0,0,4.43-j,.79,1.48,HmMark);
            }
        }
        double eyes=flat?6.19:snow?5.69:5.43;
        HomeEyes(f,9.47,flat?.34:1.21,14.81,eyes,.46);
        double nose=flat?17.47:snow?19.52:18.29;
        for(int s=-1;s<=1;s+=2){
            f.Oval(3.63*s,-5.26,15.21,flat?5.17:snow?5.58:4.22,flat?4.91:4.02,nose-13.84,
                   flat&&look.CardCoat!=28?HmPatch:HmBib);
            for(int j=0;j<3;j++){
                double a=-4.42-j*1.36;
                f.Dot((4.13+.94*(j%2))*s,a,nose+.86,.46,HmMark);
                f.Curve(new V(5.89*s,a,16.87),new V(13.73*s,a+.87,17.91),
                    new V((22.86-j)*s,a+1.69-1.84*j,11.41),.39,.23,HmWhisker,19);
            }
        }
        HomeNose(f.Move(0,flat?-2.31:-3.3,nose+1.23),flat?.82:snow?.93:.77,true);
        HomeSmile(f.Move(0,flat?-5.92:-6.78,nose+1.08),flat?2.38:3.1,homePant);
    }
}
#endif
