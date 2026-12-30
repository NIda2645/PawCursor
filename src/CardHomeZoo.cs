#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeZooPose(double phase,double quiet){
        double act=homeAct,t=homeClock;
        switch(home){
            case CardHome.Collie:
                p.chest.y-=act*6.9;
                p.head+=new V(1.73*Math.Sin(3.86*t),-11.78,7.79)*act;
                p.look.y+=.17*act;p.gazeY-=.59*act;
                p.earL+=.26*act;homePant+=.29*(homeWake-act);
                break;
            case CardHome.Dalmatian:
                p.fl+=new V(-1.9,9.28,3.8)*act;p.look.z-=.37*act;
                p.earR+=.21*act;
                homePant+=.47*homeWake;
                break;
            case CardHome.Sheepdog:
                double shake=act*Math.Sin(t*12.68);
                p.look.x+=shake*.36;p.look.z+=shake*.17;
                p.earL+=.19*shake;p.earR-=.19*shake;p.open*=1-.63*act;
                homePant+=.44*homeWake;
                break;
            case CardHome.Serval:
                p.earL+=.45*act;p.earR+=.42*Ease.Pulse(phase,.36,.067)*quiet;
                p.spreadL+=.36*act;p.look.x-=.54*act;
                p.gazeX-=.43*act;
                break;
            case CardHome.Anteater:
                p.head+=new V(0,-4.3,3.6)*homeWake+new V(0,-6.23,4.22)*act;
                p.look.y+=.25*act;p.look.x+=.23*Math.Sin(5.14*t)*act;
                break;
            case CardHome.Possum:
                p.head.x+=.89*Math.Sin(10.22*t)*act;
                p.look.y-=.26*act;p.earR+=.18*act;
                break;
            case CardHome.Camel:
                p.head+=new V(0,13.34+1.17*Math.Sin(t*4.46)*act,3.77)*homeWake;
                p.look.y-=.19*act;
                p.mouth+=act*(.38+.22*Math.Sin(8.57*t));
                break;
            case CardHome.Donkey:
                p.head+=new V(0,3.48,2.26)*homeWake;
                p.look.y+=.09*act;p.look.x-=.27*act;
                p.earL+=.61*act;p.earR+=.53*quiet*Ease.Pulse(phase,.43,.13);
                p.spreadR+=.48*act;
                break;
        }
    }

    void HomeZooTorso(){
        if(home==CardHome.Camel){
            // Keep the humps normal to the long axis, including during
            // a transition into a resting or folded pose.
            var along=new Axes(bodyAcr,brow,bodyFwd);
            for(int i=0;i<2;i++){
                double rise=(i==0?18.31:14.28)*(1-.64*p.tuck);
                var basePoint=V.Mix(hips,chest,i==0?.058:.738);
                var peak=new WearFrame(this,basePoint,along,1);
                peak.Oval(0,11.14,0,11.32,rise*.71,11.08,HmCoat);
                peak.Turn(0,i==0?-.28:.16,0).Oval(0,rise+.14,0,8.25,9.57,7.13,HmCoat);
                peak.Oval(0,rise+6.58,-1.3,6.07,3.49,5.52,HmPatch);
            }
        }
        if(home==CardHome.Donkey||home==CardHome.Camel){
            for(int i=0;i<10;i++){
                double u=.17+.067*i;
                var mane=new WearFrame(this,V.Mix(chest,head,u),body,1);
                double r=home==CardHome.Camel?8.42:11.91;
                mane.Oval(0,0,-r,4.16,5.27,4.78,home==CardHome.Camel?HmPatch:HmMark);
            }
        }
        if(home==CardHome.Sheepdog || home==CardHome.Collie){
            bool mop=home==CardHome.Sheepdog;
            for(int j=0;j<14;j++){
                double a=j*Ease.Tau/14;
                var lockOfHair=new WearFrame(this,chest,body.Turn(a,.27,0),1);
                double len=(mop?11.91:9.4)+2.27*Math.Sin(4*a+.4);
                lockOfHair.Oval(0,1.46,house.Chest-.83,5.78,len,4.92,HmBib);
            }
            if(mop)for(int s=-1;s<=1;s+=2)for(int i=0;i<5;i++){
                var f=new WearFrame(this,V.Mix(hips,chest,.21*i),body,1);
                f.Oval(s*14.5,2.71,0,5.11,10.69,6.93,i<3?HmCoat:HmPatch);
            }
        }
    }
    void HomeZooTail(WearFrame f){
        double time=homeClock,sign=HomeTailSide;
        if(home==CardHome.Serval){
            for(int j=0;j<=Segments;j++){
                double u=(double)j/Segments,r=4.73-1.86*u;
                Round(AboveFloor(tail[j],r+.47),r,j%6<3&&j<23?HmCoat:HmMark);
            }
            return;
        }
        if(home==CardHome.Sheepdog){
            f.Move(3.4*homeWag,4.76,-5.9).Dot(0,0,0,7.32,HmBib);return;
        }
        bool equine=home==CardHome.Donkey || home==CardHome.Camel;
        bool anteater=home==CardHome.Anteater, possum=home==CardHome.Possum;
        bool sheep=home==CardHome.Collie;
        f=f.Turn(-(.53*stand+.38*homeWag+.12)*sign,0,0);
        int count=possum?47:26;
        for(int i=0;i<=count;i++){
            double u=i/(double)count;
            double arch=Math.Sin(Math.PI*u);
            double x=0,y=0,z=0,r;
            int ink=HmCoat;
            if(equine){
                x=homeWag*8.85*u;
                y=(-20.34+9.51*homeLift)*u;
                z=-6.41*arch-(12.91+6.72*homeLift)*u;
                r=u<.69?1.94:2.89+2.36*Ease.Pulse(u,.84,.17);
                ink=u>.65?HmMark:HmPatch;
            }else if(anteater){
                y=3.11*arch+2.74*Math.Sin(time*3.38-1.27*u)*u+homeLift*(5.5*u*u-2.2*arch);
                z=-42.86*u; x=8.61*u*u;
                r=5.15+5.39*arch;
                ink=u>.42?HmMark:HmPatch;
            }else if(possum){
                double turn=Ease.Ramp(u,.48,1)*4.71;
                x=5.8*u+7.1*Math.Sin(turn);
                z=-30.41*Ease.Ramp(u,0,.69)-12.4*Math.Sin(turn);
                y=3.19*arch+12.38*(1-Math.Cos(turn))+u*(1.67+1.89*homeWag);
                r=1.86+3.69*Ease.Ramp(u,.28,.05);
                ink=u<.17?HmCoat:HmBlush;
            }else{
                x=8.45*u;y=homeWag*u*4.43+(sheep?11.29:24.86)*u*u;
                z=-(sheep?45:35)*u;
                r=sheep?5.26+2.63*arch-2.23*u:3.42-1.52*u;
                ink=sheep?(u>.68?HmBib:HmCoat):(u>.48&&u<.69?HmMark:HmCoat);
            }
            V fold=new V(sign*23.82*Math.Sin(u*2.21),-5.88*u,-16.39*Math.Sin(u*4.39));
            V end=V.Mix(fold,new V(x,y,z),homeWake);
            if(anteater){
                var tuft=f.Move(end.x,end.y,end.z).Turn(0,.24,0);
                tuft.Oval(0,0,0,r*.78,r+6.29*arch,r*.94,ink);
                if(i%3==0&&u>.28)tuft.Oval(0,5.7,-4.09,r*.6,r*.84,6.94,HmMark);
            }else f.Dot(end.x,end.y,end.z,r,ink);
        }
    }

    // Three interleaved rows are projected only onto surfaces facing
    // each stencil. There is no polar seam at the tail or shoulders.
    static double HomeSpots(double x,double y){
        int row=(int)Math.Floor(y);
        double column=x+.36*row;
        int col=(int)Math.Floor(column);
        int seed=(row*31+col*17+row*col*41)&63;
        double a=column-col-.38-.04*(seed%7),b=y-row-.38-.057*(seed%5);
        double size=.032+.015*(seed%6);
        return Ease.Ramp(a*a+b*b,size+.017,size-.017);
    }
    int HomeZooBack(double u,double h,double side){
        switch(home){
            case CardHome.Collie:
                return Blend(fur,muzzle,Math.Max(Ease.Window(u+.013*h,.53,.65,.99,1.07),Ease.Ramp(h,-4,-11)));
            case CardHome.Dalmatian:case CardHome.Serval:
                double a=Math.Abs(side),k=home==CardHome.Serval?3.84:3.23;
                double spots=HomeSpots(k*u+.024*h+.018*side,.128*h+.15*u)*Ease.Ramp(a,5.27,9.73);
                if(h>7.8)spots=Math.Max(spots,HomeSpots(u*k+.16,.11*side+.07*u)*Ease.Ramp(h,7.8,10.74));
                if(u<-.06)spots=Math.Max(spots,HomeSpots(.087*side,.12*h)*Ease.Ramp(u,-.06,-.29));
                if(home==CardHome.Serval){
                    double belly=Ease.Ramp(h,-5,-11);
                    return Blend(Blend(fur,stripe,spots),muzzle,belly);
                }
                return Blend(fur,stripe,spots);
            case CardHome.Sheepdog:return Blend(fur,muzzle,Ease.Ramp(u,.46,.59));
            case CardHome.Anteater:
                double sash=u+.014*h;
                return Blend(Blend(fur,muzzle,Ease.Window(sash,.22,.33,.8,.93)),stripe,Ease.Window(sash,.32,.41,.68,.78));
            case CardHome.Possum:return Blend(fur,muzzle,Ease.Ramp(h,0,-10));
            default:return Blend(fur,muzzle,Ease.Ramp(h,-6,-14)*.69);
        }
    }
    int HomeZooMask(double x,double y,double z){
        double a=Math.Abs(x),front=Ease.Ramp(z,0,8);
        switch(home){
            case CardHome.Collie:
                double blaze=Ease.Ramp(Math.Abs(x+.16*y),3.68,1.98);
                return Blend(fur,muzzle,front*Math.Max(blaze,Ease.Ramp(y-.012*a*a,-3,-6)));
            case CardHome.Dalmatian:
                double patch=Ease.Ramp(Ellipse(x+10.14,y-2.78,7.15,8.47),1.13,.71);
                double spots=HomeSpots(.11*x+.05*z,.1*y+.09*z);
                return Blend(fur,stripe,Math.Max(patch*front,spots*Ease.Ramp(y+.03*a*a,5,12)));
            case CardHome.Sheepdog:return Blend(muzzle,house.Patch,Ease.Ramp(y+.021*a*a,8,16));
            case CardHome.Serval:
                double tears=Ease.Ramp(Math.Abs(a-.81*y-6.83),1.62,.66)*Ease.Window(y,-7,-4,3,5);
                double bars=Ease.Pulse(a-.31*y,1.37,1.8)*Ease.Ramp(y,5.86,9);
                return Blend(Blend(fur,muzzle,front*Ease.Ramp(y-.027*a*a,-3,-6)),stripe,front*Math.Max(tears,bars));
            case CardHome.Anteater:
                return Blend(fur,stripe,front*Ease.Ramp(Math.Abs(y-.08*a-1.17),3.24,1.26));
            case CardHome.Possum:
                return Blend(muzzle,house.Patch,Ease.Ramp(y+.031*a*a,6,16));
            default:return Blend(fur,house.Patch,front*Ease.Ramp(y,-2,-11));
        }
    }
}
#endif
