#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Eyelids compress around the same fixed socket as the iris. The
    // specular flecks move with the iris instead of floating over a blink.
    void HomeEyes(WearFrame headFrame,double x,double y,double z,double r,double turn){
        double blink=Ease.Limit(p.open*(1-1.13*p.happy));
        double gazeX=Ease.Bound(p.gazeX,-1,1)*.87,gazeY=Ease.Bound(p.gazeY,-1,1)*.7;
        for(int s=-1;s<=1;s+=2){
            var eye=headFrame.Move(s*x,y,z).Turn(turn*s,-.055,0);
            if(blink<.17){
                double tilt=p.happy>0?2.49:-1.76;
                eye.Curve(new V(-r*.87,0,.07),new V(0,tilt,2.34),new V(r*.87,0,.07),.86,.82,HmInk,9);
                continue;
            }
            double tall=r*blink;
            eye.Oval(0,0,0,r*1.06,tall*1.09,2.16,HmInk);
            eye.Oval(0,0,.54,r,tall,2.11,home==CardHome.Husky&&s>0?HmGold:HmIris);
            double size=Ease.Bound(.74+.085*p.pupil,.66,.85);
            var pupil=eye.Move(gazeX,gazeY+.19,.97);
            double width=home==CardHome.Bengal?.68+.19*homeAct:1;
            pupil.Oval(0,.22,0,r*size*width,tall*.81,2.14,HmEye);
            if(blink>.38){
                double q=r*.294*Ease.Ramp(blink,.38,.78);
                pupil.Dot(-r*.294,tall*.326,1.99,q,HmSpark);
                pupil.Dot(r*.307,-tall*.23,1.99,q*.51,HmSpark);
            }
        }
    }
    static void HomeNose(WearFrame f,double size,bool pink){
        int dye=pink?HmPad:HmInk;
        f.Oval(0,.12,0,3.17*size,1.79*size,1.96*size,dye);
        f.Oval(0,-.58*size,.13*size,2.48*size,1.73*size,1.78*size,dye);
        f.Oval(-.87*size,.64*size,1.81*size,1.11*size,.48*size,.36*size,pink?HmBlush:HmGlint);
    }
    void HomeSmile(WearFrame mouth,double wide,double open){
        double lift=.48+1.3*Ease.Limit(p.smile+.48*open);
        if(open>.07){
            mouth.Oval(0,-.38*open,-.29,wide*.94,1.69+2.06*open,1.06,HmLip);
            var tongue=mouth.Move(.73*open,-2.61*open,1.19).Turn(0,.11,-.14);
            tongue.Oval(0,0,0,wide*.61,.29+3.33*open,1.07,HmTongue);
            if(open>.38)tongue.Oval(0,.37,.96,.25,1.91*open,.22,HmLip);
        }
        for(int s=-1;s<=1;s+=2){
            mouth.Curve(new V(0,.21,.62),new V(wide*.61*s,-1.47,.64),
                new V(wide*s,lift,-.12),.55,.52,HmInk,8);
        }
    }
    void HomeDog(WearFrame f){
        double t=homeClock;
        bool pug=home==CardHome.Pug,dach=home==CardHome.Dachshund;
        bool beard=home==CardHome.Schnauzer;
        bool snow=home==CardHome.Samoyed,gold=home==CardHome.Retriever;
        bool curly=home==CardHome.Poodle;
        for(int s=-1;s<=1;s+=2){
            double flop=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            if(home==CardHome.Corgi||snow)HomePointEar(f,s,flop,spread,snow?12.53:18.06,snow?7.4:8.9);
            else if(pug||beard)HomeFoldEar(f,s,flop,pug);
            else HomeFlopEar(f,s,flop,spread);
            if(snow || gold){
                for(int j=0;j<3;j++){
                    var tuft=f.Move(s*(15.2+1.25*j),-7.9+3.15*j,1.1).Turn(.27*s,.18,.55*s);
                    tuft.Oval(0,0,0,snow?6.29:5.08,snow?5.25:3.94,6.45,snow?HmBib:HmSoft);
                }
            }
            if(dach||beard||home==CardHome.Corgi){
                var brow=f.Move(s*9.7,7.94+(beard?1.03*homeAct:0),12.26).Turn(s*.38,-.33,-.25*s);
                brow.Oval(0,0,0,beard?6.29:3.09,beard?2.93:1.65,1.86,dach?HmPatch:HmBib);
                if(beard)brow.Oval(2.64*s,.41,-.31,4.99,2.43,1.26,HmBib);
            }
        }
        if(curly)PoodleTop(f);
        if(pug){
            for(int j=0;j<2;j++){
                double y=8.33+3.17*j,z=j==0?13.23:10.27;
                f.Curve(new V(-6.89+j,y-.31,z-1),new V(0,y+1.58,z+1.26),
                    new V(6.89-j,y-.31,z-1),.74,.72,HmPatch,13);
            }
        }
        HomeEyes(f,pug?9.7:dach?8.47:9.41,pug?1.46:1.28,pug?13.6:14.85,
            pug?6.36:beard?4.51:curly?5.15:4.81,pug?.37:.43);
        double nose=dach?25.67:pug?17.87:gold?22.66:home==CardHome.Beagle?22.46:20.48;
        int pad=pug?HmMark:dach?HmPatch:curly?HmPatch:HmBib;
        double y0=pug?-2.73:-3.24;
        if(!pug)f.Oval(0,-4.49,15.76,6.1,5.86,nose-14.33,pad);
        for(int s=-1;s<=1;s+=2){
            var padFrame=f.Move((pug?3.66:3.18)*s,-5.41,15.36).Turn(s*.09,-.12,.11*s);
            padFrame.Oval(0,0,0,beard?6.71:5.39,pug?5.02:4.59,pug?4.13:nose-14.66,pad);
            if(beard){
                for(int j=0;j<3;j++){
                    var moustache=f.Move(s*(2.5+3.39*j),-9.13+j*.54,16.82-j*1.32)
                        .Turn(.13*s,.19,(.19+.15*j)*s);
                    moustache.Oval(0,0,0,3.71,7.06-j*.36+homeAct*.58,3.79,j==0?HmBib:HmSoft);
                }
            }
            if(home==CardHome.Beagle||home==CardHome.Corgi || gold){
                for(int k=0;k<3;k++)
                    f.Dot(s*(4.63+1.17*k),-5.49+(k==1?.84:0),nose-(k==2?.57:.14),.49,HmPatch);
            }
        }
        double lift=home==CardHome.Pug?.46*homeAct:0;
        HomeNose(f.Move(0,y0+lift,nose+.21),pug?1.18:gold?1.22:1.05,false);
        var lips=f.Move(0,pug?-7.17:beard?-8.52:-7.09,nose+.18);
        HomeSmile(lips,snow?5.69:beard?3.07:4.16,homePant);
        if(pug)for(int s=-1;s<=1;s+=2)f.Dot(s*5.36,-9.45,17.82,.69,HmBib);
    }

    void HomePointEar(WearFrame f,int s,double fold,double spread,double height,double width){
        double room=HomeCap?2.03:0;
        height*=1-.6*p.tuck;
        var ear=f.Move((11.91+room)*s,9.81,-.7)
            .Turn(s*.25,-.13-.68*fold,-s*(.24+.42*spread+.16*p.tuck));
        double fan=home==CardHome.Sphynx?1.16:1;
        CupBasis(ear,s,height);
        for(int j=0;j<=11;j++){
            double u=j/11.0;
            double w=width*(1-.76*u*u);
            ear.Oval(0,u*height,0,w,4.02-1.47*u,6.63-4.63*u,HmCup);
            if(j>1 && j<11)ear.Oval(0,u*height,5.31-3.84*u,w*.72*fan,2.13,1.88,HmRose);
        }
        if(home==CardHome.Corgi){
            ear.Oval(-.6*s,2.73,6.01,5,3.23,2.03,HmBib);
            ear.Oval(1.59*s,3.93,6.4,2.13,3.71,1.22,HmBib);
        }
    }
    void HomeFoldEar(WearFrame f,int s,double fold,bool dark){
        double angle=.44+.39*fold;
        var ear=f.Move(14.14*s,9.72,-1.07).Turn(.31*s,-.14,-s*angle);
        ear.Oval(0,2.8,0,8.2,6.6,6.5,dark?HmMark:HmShade);
        var flap=ear.Move(5.38*s,.42,2.35).Turn(.37*s,.39,s*.44);
        flap.Oval(0,0,0,5.06,8.43,5.73,HmMark);
        flap.Oval(.06,-4.67,1,4.04,5.48,4.4,HmMark);
        flap.Oval(-2.81*s,.81,4,1.33,3.56,1.6,dark?HmPatch:HmShade);
    }
    void HomeFlopEar(WearFrame f,int s,double fold,double spread){
        bool curly=home==CardHome.Poodle,dach=home==CardHome.Dachshund;
        bool beagle=home==CardHome.Beagle;
        double flutter=homeWake*Math.Sin(homeClock*4.27+.52*s)*.061;
        double length=(beagle?23.13:dach?20.3:curly?16.91:18.14)*(1-.43*p.tuck);
        double width=curly?6.37:beagle?6.53:5.81;
        var ear=f.Move(15.74*s,10.02,-1.65)
            .Turn(s*.31,-.18-.39*fold-.22*homeHop,-.12*s);
        int shade=curly?HmCoat:dach?HmMark:HmPatch;
        ear.Oval(.91*s,0,0,7.87,5.42,7.08,shade);
        ear=ear.Move(4.31*s,0,0).Turn(.08*s,-.11-.46*fold+flutter,s*(.12+.32*spread+flutter));
        ear.Oval(1.42*s,-length*.37,.11,width*.94,length*.6,7.43,shade);
        ear.Oval(1.87*s,-length*.68,1.2,width,length*.53,8.51,shade);
        if(curly){
            for(int j=0;j<3;j++){
                double y=-length*(.14+.36*j);
                ear.Dot(3.78*s,y,7.19,4.16,HmCoat);
                ear.Dot(6.42*s,y,1.72,3.91,HmCoat);
                ear.Dot(2.81*s,y,-4.67,4.42,HmCoat);
            }
            ear.Dot(2.11*s,-length*.98,3.53,4.72,HmCoat);
        }
        if(!curly)ear.Oval(2.11*s,-length*.6,7.13,2.27,length*.37,1.62,dach?HmCoat:beagle?HmCoat:HmSoft);
    }
    void PoodleTop(WearFrame f){
        double pad=HomeCap?.28:1;
        for(int j=-3;j<=3;j++){
            double x=5.05*j,y=10.14+(4.83-.49*j*j)*pad;
            double u=.46*Math.Cos(j*1.73);
            f.Dot(x,y,3.94+u,5.37+u,HmPatch);
            f.Dot(x*.85,y+.99,-3.5+u,6.27,HmPatch);
            f.Dot(x*.87,y-.58,9.2+u,4.36,HmPatch);
        }
        if(!HomeCap){
            f.Dot(-4.71,18.64,-.68,5.55,HmPatch);
            f.Dot(3.88,18.83,1.44,5.93,HmPatch);
        }
    }
}
#endif
