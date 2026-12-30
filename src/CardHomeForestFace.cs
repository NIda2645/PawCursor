#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeForestFace(WearFrame f){
        switch(home){
            case CardHome.Papillon:ForestWings(f);break;
            case CardHome.Lynx:ForestBrushes(f);break;
            case CardHome.Pony:ForestForelock(f);break;
            case CardHome.Bear:ForestCub(f);break;
            case CardHome.Mole:ForestSnout(f);break;
            case CardHome.Porcupine:ForestCrest(f);break;
        }
    }

    void ForestWings(WearFrame f){
        double awake=1-.49*p.tuck;
        for(int s=-1;s<=1;s+=2){
            double nod=s>0?p.earL:p.earR,fan=s>0?p.spreadL:p.spreadR;
            double flutter=homeWake*(.073+.21*homeAct)*Math.Sin(8.46*homeClock+.54*s);
            var ear=f.Move(14.16*s,8.63,-1.66).Turn(.24*s,-.13-.58*nod,s*(-.76-.23*fan+flutter));
            ear.Oval(0,7.83*awake,0,10.94,15.94*awake,4.91,HmMark);
            ear.Oval(-.24*s,6.66*awake,2.43,9.26,13.49*awake,3.37,HmPatch);
            ear.Oval(-.73*s,7.51*awake,4.37,6.44,10.68*awake,2.36,HmEar);
            ear.Oval(-.32*s,1.11,5.04,6.46,4.27,2.31,HmBib);
            // The long fringe hangs below the ear. It trails the ear flap
            // at the outside of the fan, leaving the eye sockets unobstructed.
            var fringe=ear.Move(6.79*s,8.44*awake,0).Turn(.08*s,.09,s*.81);
            for(int j=0;j<5;j++){
                double fall=(25.74-j*2.31)*awake;
                var tuft=fringe.Move(j*2.59*s,.91*j,0).Turn(.12*s,.2+.16*flutter,s*(.06*j+.43*flutter));
                tuft.Oval(0,-fall*.38,0,3.48,fall*.62,3.75,HmMark);
                tuft.Oval(.34*s,-fall*.43,2.2,2.11,fall*.42,2.41,j==2?HmPatch:HmMark);
                if(j%2==0)tuft.Oval(.44*s,-fall*.78,1.31,1.57,fall*.32,1.96,j==2?HmPatch:HmMark);
            }
            f.Oval(15.16*s,-4.08,3.37,6.14,7.14,6.81,HmBib);
            f.Move(8.92*s,8.37,12.02).Turn(.38*s,-.17,-.14*s)
                .Oval(0,0,0,3.72,1.78,1.31,HmPatch);
            f.Oval(3.29*s,-5.41,15.4,5.14,4.34,5.81,HmBib);
        }
        HomeEyes(f,9.14,1.06,14.97,5.34,.4);
        HomeNose(f.Move(0,-2.94,21.12),1,false);
        HomeSmile(f.Move(0,-7.2,20.91),4.21,homePant);
    }

    void ForestBrushes(WearFrame f){
        for(int s=-1;s<=1;s+=2){
            double fold=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            double h=14.65*(1-.51*p.tuck);
            var ear=f.Move(s*(HomeCap?14.48:12.89),9.64,-.34)
                .Turn(.22*s,-.12-.72*fold,-s*(.23+.4*spread+.25*p.tuck));
            CupBasis(ear,s,h);
            for(int j=0;j<=10;j++){
                double u=j*.1,w=8.11-6.16*u;
                ear.Oval(0,h*u,0,w,3.69-1.36*u,5.93-3.91*u,u>.77?HmRim:HmCup);
                if(j>1&&j<8)ear.Oval(0,h*u,4.31-3.03*u,w*.74,2.17,2.34,HmCream);
            }
            ear.Oval(0,h*.42,-4.36,3.38,3.03,1.59,HmBib);
            for(int j=-1;j<=1;j++){
                double pull=(2.4+.91*j+1.57*homeAct)*s;
                ear.Curve(new V(.82*j,h-.45,0),new V(1.91*j,h+4.8,-1.38),
                    new V(1.84*j+pull,h+(12.41-3.63*j*j)*(1-.61*p.tuck),-3),1.17,.29,HmMark,11);
            }
            for(int j=0;j<3;j++){
                var whisker=f.Move((14.96+1.58*j)*s,-9.62+3.83*j,4.19)
                    .Turn(.21*s,-.29,s*(.44+.14*j));
                whisker.Oval(0,0,0,5.06,8.73-j*.66,5.76,j==2?HmPatch:HmBib);
                whisker.Oval(.41*s,-5.36,.94,2.38,4,3.54,j==2?HmMark:HmSoft);
            }
            f.Move(s*10.11,6.83,12.94).Turn(.4*s,-.27,.24*s)
                .Oval(0,0,0,5.6,1.75,1.61,HmBib);
            f.Oval(3.61*s,-5.42,15.87,5.23,4.39,5.01,HmBib);
            for(int j=0;j<3;j++)f.Dot((4.84+1.33*j)*s,-5.73+(j==1?.74:0),20.32-.36*j,.48,HmMark);
        }
        HomeEyes(f,9.41,1.26,14.88,4.99,.43);
        HomeNose(f.Move(0,-3.17,20.88),.96,true);
        HomeSmile(f.Move(0,-7.7,20.53),3.61,homePant);
    }

    void ForestForelock(WearFrame f){
        for(int s=-1;s<=1;s+=2){
            double ear=s>0?p.earL:p.earR;
            var tip=f.Move(s*(HomeCap?14.47:11.89),11.43,-2.53).Turn(.35*s,-.17-.77*ear,-.35*s);
            double h=1-.52*p.tuck;
            tip.Oval(0,4.85*h,0,4.39,8.82*h,4.12,HmCoat);
            tip.Oval(0,5.44*h,2.21,2.72,6.41*h,2.41,HmPatch);
            for(int j=0;j<3;j++){
                var side=f.Move((13.03+2.37*j)*s,9.51-j*3.17,-7.42)
                    .Turn(.13*s,-.39+.12*homeAct,.31*s);
                side.Oval(0,0,0,5.31,12.61,6.21,j==1?HmPatch:HmBib);
            }
        }
        double swish=homeWake*Math.Sin(homeClock*5.97)*(.063+.16*homeAct);
        double fit=HomeCap?.42:1;
        for(int j=-2;j<=2;j++){
            var lockOfHair=f.Move(j*3.74+1.29,12.13+fit*(1.82-.39*j*j),8.89-1.31*j)
                .Turn(j*.11,.56+swish,-.46+.16*j+swish);
            lockOfHair.Oval(0,0,0,4.1,6.98+fit*2.78,4.27,j==0||j==2?HmPatch:HmBib);
        }
        HomeEyes(f,11.64,.85,13.76,4.92,.53);
        f.Oval(0,-4.61,14.64,8.92,8.39,10.13,HmCoat);
        f.Oval(0,-2.41,17.11,3.42,6.69,7.76,HmBib);
        var muzzleFrame=f.Move(0,-7.38,23.67).Turn(0,.034,0);
        muzzleFrame.Oval(0,0,0,10.14,6.79,6.41,HmShade);
        muzzleFrame.Oval(0,-1.33,.42,9.74,5.69,6.35,HmSoft);
        for(int s=-1;s<=1;s+=2)
            muzzleFrame.Move(5.99*s,1.43,5.11).Turn(.42*s,-.16,-.51*s)
                .Oval(0,0,0,1.07,1.91,.86,HmMark);
        HomeSmile(muzzleFrame.Move(0,-2.03,5.89),4.62,homePant*.63);
    }

    void ForestCub(WearFrame f){
        for(int s=-1;s<=1;s+=2){
            double nod=s>0?p.earL:p.earR;
            var ear=f.Move(s*(HomeCap?15.71:14.29),11.31,-1.62).Turn(s*.25,-.29-.42*nod,-.37*s);
            ear.Oval(0,2.31,0,7.29,7.14,4.99,HmCoat);
            ear.Oval(0,2.67,3.63,4.7,4.59,2.33,HmMark);
            ear.Oval(0,2.61,4.44,3.44,3.56,1.74,HmPatch);
            f.Oval(14.26*s,-4.27,4.23,7.81,8.87,8.61,HmCoat);
            f.Move(10.83*s,7.23+.84*homeAct,12.1).Turn(.44*s,-.28,.11*s)
                .Oval(0,0,0,3.36,1.66,1.36,HmBib);
        }
        HomeEyes(f,10.83,1.28,14.3,3.91,.44);
        var snout=f.Move(0,-5.03,16.87);
        snout.Oval(0,-.57,0,9.3,7.23,6.24,HmBib);
        HomeNose(snout.Move(0,2.68,5.3),1.44,false);
        double yawn=homePant;
        snout.Oval(0,-3.41-1.76*yawn,1.12,6.76,4.32,4.36,HmBib);
        snout.Rod(0,.82,6.17,0,-1.72,6.18,.54,HmInk);
        HomeSmile(snout.Move(0,-2.63,6.21),4.15,yawn);
    }

    void ForestSnout(WearFrame f){
        HomeEyes(f,9.96,.98,14.61,3.82,.47);
        double sniff=homeWake*(.32+.68*homeAct)*Math.Sin(14.13*homeClock);
        for(int s=-1;s<=1;s+=2){
            f.Oval(9.31*s,-3.91,12.27,7.14,4.31,3.21,HmSoft);
            for(int j=0;j<3;j++){
                var from=new V(4.34*s,-4.17-.96*j,19.91);
                f.Curve(from,new V(10.33*s,-2.71-j*1.96,23.13),
                    new V((21.16-1.03*j)*s,-1.61-j*3.12+.51*sniff,18.28),.52,.39,HmBib,14);
            }
        }
        var snout=f.Move(0,-3.67,15.71).Turn(.094*sniff,-.16*sniff,0);
        snout.Oval(0,-.82,1.14,7.13,5.71,7.39,HmSoft);
        snout.Oval(0,.67,6.31,5.31,3.16,4.62,HmBlush);
        snout.Oval(0,.93,9.66,4.53,2.91,2.61,HmPad);
        for(int s=-1;s<=1;s+=2)snout.Oval(1.95*s,1.08,11.84,.58,.92,.48,HmLip);
        HomeSmile(snout.Move(0,-2.76,7.39),2.53,.32*homePant);
    }

    void ForestCrest(WearFrame f){
        for(int s=-1;s<=1;s+=2){
            var ear=f.Move(15.71*s,8.6,-1.67).Turn(.44*s,-.29,-.44*s);
            ear.Oval(0,1.41,0,4.81,5.42,4.71,HmMark);
            ear.Oval(0,1.29,3.17,3.06,3.48,2.33,HmPatch);
            f.Oval(10.74*s,-5.49,9.42,6.62,5.31,5.47,HmPatch);
            f.Oval(3.08*s,-6.47,16.72,5.19,4.69,5.74,HmBib);
            for(int j=0;j<2;j++)f.Curve(new V(5.47*s,-6.71-j*1.63,21.42),
                new V(11.46*s,-3.63-j*2.45,21.91),new V(18.6*s,-6.21-j*3.11,15.76),.51,.32,HmWhisker,13);
        }
        double h=(HomeCap?.26:1)*(1-.59*p.tuck);
        for(int j=-3;j<=3;j++){
            double tall=12.61-.81*j*j+3.17*homeAct+.84*Math.Sin(j*1.89);
            var tuft=f.Move(j*3.39,13.12-.37*j*j,-8.29).Turn(0,-.62-.16*homeAct,-.17*j);
            tuft.Oval(0,3.41*h,0,3.48,tall*h,3.31,j%2==0?HmMark:HmCoat);
            if(!HomeCap&&j%2==0)tuft.Oval(0,(tall+2.73)*h,0,1.58,2.67,1.68,HmBib);
        }
        HomeEyes(f,9.83,.89,14.81,4.52,.46);
        HomeNose(f.Move(0,-3.17,22.37),1.17,false);
        HomeSmile(f.Move(0,-8.51,22.13),3.67,homePant);
        for(int s=-1;s<=1;s+=2)f.Oval(1.33*s,-9.87,22.45,1.21,2.24,1.11,HmSpark);
    }
}
#endif
