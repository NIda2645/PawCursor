#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeZooFace(WearFrame f){
        bool shepherd=home==CardHome.Collie, mop=home==CardHome.Sheepdog;
        bool feline=home==CardHome.Serval,possum=home==CardHome.Possum;
        bool anteater=home==CardHome.Anteater,equine=home==CardHome.Donkey||home==CardHome.Camel;
        for(int s=-1;s<=1;s+=2){
            double fold=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            if(shepherd){
                if(s>0)HomePointEar(f,s,fold,spread,14.52,7.81);
                else HomeFoldEar(f,s,fold+.68,false);
            }else if(mop){
                var ear=f.Move(16*s,7.45,.03).Turn(.24*s,.25+fold,.12*s);
                ear.Oval(3*s,-2,0,7.68,11.68,7.27,HmCoat);
                for(int i=0;i<4;i++)ear.Oval((i+3.1)*s,-5.11-i,3.26-i,4.41,8.91-i,3.86,HmCoat);
            }else if(home==CardHome.Dalmatian){
                var ear=f.Move(15.14*s,10.4,2.91).Turn(s*.41,-.22-fold,.16*s);
                ear.Oval(1.77*s,-4.76,-2.4,6.47,10.05,7.81,HmMark);
                ear.Oval(3.94*s,-10.96,-1.61,4.94,9.65,6.71,HmMark);
                ear.Dot(2.21*s,-11.4,4.78,1.67,HmBib);
                ear.Dot(4.7*s,-7.91,4.96,1.06,HmBib);
            }else if(feline){
                var ear=f.Move((HomeCap?14.29:12.56)*s,11.38,-1.91).Turn(.37*s,-.18-fold,-s*(.34+.47*spread));
                ear.Oval(0,8.11,0,8.23,12.79,4.67,HmMark);
                ear.Oval(0,7.81,1.19,7.53,11.36,4.27,HmCoat);
                ear.Oval(0,8.44,3.85,5.98,8.76,2.12,HmEar);
                ear.Oval(0,9.46,-3.71,6.29,2.57,1.49,HmBib);
                ear.Oval(0,2.66,3.17,4.43,3.14,2.56,HmBib);
                f.Oval(13.41*s,-4,11.46,3.61,1.74,1.36,HmPatch);
                f.Oval(13.7*s,-6.64,10.99,3.37,.91,1.56,HmMark);
            }else if(equine){
                bool donkey=home==CardHome.Donkey;
                var ear=f.Move(11.71*s,9.54,-1.73).Turn(.28*s,-.23-.76*fold,-s*(.33+.55*spread));
                double height=(donkey?12.39:6.09)*(1-.38*p.tuck);
                ear.Oval(0,height*.81,0,5.57,height*1.08,4.03,donkey?HmMark:HmPatch);
                ear.Oval(0,height*.74,.46,5.54,height*.98,4.03,HmCoat);
                ear.Oval(0,height*.81,3.45,3.28,height*.86,1.61,HmEar);
                f.Oval(10*s,6.73,12.47,3.83,1.09,1.38,HmPatch);
            }else{
                var ear=f.Move(13.88*s,9.41,-1.45).Turn(.35*s,-.38-fold,-s*.54);
                double r=possum?7.46:5.21;
                ear.Oval(0,r*.66,0,r,r*1.08,3.49,HmMark);
                ear.Oval(0,r*.66,2.71,r*.71,r*.72,1.65,possum?HmEar:HmPatch);
            }
        }
        if(mop){
            for(int j=-4;j<=4;j++){
                double x=4.2*j;
                double lift=HomeCap?3.71:1.19;
                var tuft=f.Move(x,12.29+.77*Math.Cos(j*2.15)-lift,4.98)
                    .Turn(j*.12,-.27,j*.06+.18*homeAct*Math.Sin(homeClock*11));
                tuft.Oval(0,0,0,5.57,7.45,8.48,HmBib);
                tuft.Oval(0,-1.83,6.42,4.36,4.49,6.16,HmBib);
            }
        }
        if(equine){
            int ink=home==CardHome.Camel?HmPatch:HmMark;
            if(!HomeCap)for(int j=-2;j<=2;j++){
                var tuft=f.Move(j*2.71,15.17,1.68).Turn(.09,-.26,.16*j);
                tuft.Oval(0,1.69,1.3,3.68,5.72-Math.Abs(j),4.68,ink);
                tuft.Oval(0,-1.78,5.93,2.75,4.14,4.67,ink);
            }
        }
        HomeEyes(f,anteater?10.6:9.47,1.54,anteater?14.15:14.62,
            anteater?3.75:feline?5.61:possum?5.33:mop?4.63:4.89,.47);
        if(anteater){
            var nose=f.Move(0,-3.14,13.16).Turn(0,.29+.14*homeAct,0);
            nose.Curve(new V(),new V(0,.82,13.78),new V(0,-1.24,22.11),8.03,3.05,HmCoat,16);
            nose.Oval(0,-1.26,22.81,3.31,3.26,3.09,HmMark);
            nose.Oval(-.87,-.33,25.1,.91,.69,.63,HmGlint);
            if(homeAct>.08)nose.Curve(new V(0,-3.42,23.41),new V(0,-4.4,28.8),
                new V(homeAct*Math.Sin(homeClock*7.33)*3.92,-3.18-5.24*homeAct,24.6+8.77*homeAct),1.08,.84,HmTongue,13);
            return;
        }
        if(equine){
            bool camel=home==CardHome.Camel;
            double chew=camel?.81*homeAct*Math.Sin(homeClock*8.57):0;
            f.Oval(0,-4.86,camel?16.58:15.12,camel?7.82:8.84,6.64,camel?10.88:9.64,HmCoat);
            var muzzle=f.Move(0,(camel?-7.33:-6.72)+chew,camel?24.25:21.17).Turn(0,.13,0);
            muzzle.Oval(0,0,0,camel?8.74:10.26,6.3,6.55,HmBib);
            for(int s=-1;s<=1;s+=2)
                muzzle.Turn(0,0,s*.24).Oval(3.94*s,.63,5.95,1.35,1.91,.78,HmMark);
            HomeSmile(muzzle.Move(0,-2.56,5.88),3.63,camel?p.mouth:homePant);
            if(camel){
                var beard=muzzle.Move(0,-5.72,-1.84);
                beard.Oval(0,-.63,0,3.57,4.51,3.28,HmPatch);
                beard.Oval(-1.74,-1.78,.03,1.65,4.92,2.34,HmPatch);
            }
            return;
        }
        double end=possum?23.31:feline?18.46:mop?20.32:21.67;
        int pad=HmBib;
        for(int s=-1;s<=1;s+=2){
            f.Oval((possum?2.44:3.32)*s,-5.26,15.49,mop?7.35:4.34,mop?6.73:4.38,end-14.31,pad);
            if(mop)f.Oval(7.64*s,-7.16,14.44,5.61,5.71,4.43,HmBib);
            if(possum||feline){
                for(int j=0;j<2;j++)
                    f.Curve(new V(s*5.97,-5-j*1.43,16.31),new V(s*10,-5.37-j,17.78),
                        new V(s*(19.67-j),-4.57-j*3.11,12.77),.42,.25,HmWhisker,17);
            }
        }
        HomeNose(f.Move(0,-3.57+(possum?.51*homeAct*Math.Sin(12.1*homeClock):0),end+.18),
            possum?.93:feline?.73:mop?1.49:1.1,possum||feline);
        HomeSmile(f.Move(0,-6.94,end+.29),possum||feline?2.83:4.4,homePant);
    }
}
#endif
