#if PAW_CARD_LAB
using System;

// The harbour and fairground sets. All moving parts live in the same local
// frame as the hat or pendant, so a turn, a crouch or a nap carries them too.
internal sealed partial class Cat
{
    static void HarbourHead(WearFrame f,int value,double t){
        switch(value){
            case 27:ReefGarden(f,t);break;
            case 28:FountainWhale(f,t);break;
            case 29:SnowCup(f,t);break;
            case 30:HarbourBeacon(f,t);break;
            case 31:StudioHeadphones(f,t);break;
            case 32:SilkBalloon(f,t);break;
            case 33:LotusBowl(f,t);break;
            case 34:Roundabout(f,t);break;
        }
    }
    static void ReefGarden(WearFrame f,double t){
        f.Oval(0,.11,0,13,2.29,10,HDeep);
        f.Oval(0,1.41,0,13.17,2.21,10.46,HBase);
        f.Oval(1,2.85,-.66,9.9,1.51,8.35,HLight);
        var stem=f.Move(-4,3.3,-2).Turn(-.2,0,.085*Math.Sin(t*1.73));
        stem.Curve(V.Z,new V(-1.54,7.2,-.35),new V(1.47,15.42,-1),2.06,1.68,HAccent,10);
        for(int i=0;i<4;i++){
            int s=i%2==0?-1:1;
            var twig=stem.Move(.23*s,2.35+2.66*i,.56*i).Turn(.42*s,0,.09*s);
            double x=s*(i<2?7.21:5.26);
            twig.Curve(V.Z,new V(x,0,1),new V(x,5.18,1),1.83,1.37,HAccent,8);
            twig.Dot(x,5.3,1,1.58,HSpot);
        }
        for(int i=0;i<3;i++){
            var frond=f.Move(5+i*1.37,3+i,0).Turn(-.42*i,0,(i-1)*.49+.11*Math.Sin(2.17*t+i));
            frond.Oval(0,4.3,0,1.71,6.4,2.32,HDetail);
        }
        var star=f.Move(.4,4,7.68).Turn(-.19,-.36,.28+.094*Math.Cos(t*2.1));
        star.Star(5.39,HGold);star.Dot(0,0,1.19,1.26,HGlow);
        for(int i=0;i<3;i++){
            double u=Ease.Fraction(t*.453+i*.33);
            f.Dot(7+1.38*Math.Sin(Ease.Tau*u),8.3+u*9.41,2+1.13*i,1.47*Math.Sin(Math.PI*u)+.14,HGlow);
        }
    }
    static void FountainWhale(WearFrame f,double t){
        var w=f.Move(1.62,.9,0).Turn(.16,.04,.075*Math.Sin(2.46*t));
        w.Oval(-.5,6.58,1,10.16,7.79,9.8,HBase);
        w.Oval(-.42,3.45,1.9,9.28,4.51,9.17,HLight);
        w.Curve(new V(-4,5,-2),new V(-11,3,-4.93),new V(-13.46,9.14,-4.5),6,1.77,HBase,10);
        var tail=w.Move(-13.46,9.14,-4.5).Turn(.25,0,.37+.19*Math.Sin(t*2.4));
        for(int s=-1;s<=1;s+=2){
            tail.Turn(0,0,-s*.86).Oval(0,2.34,0,2.17,4.89,1.41,HBase);
            w.Dot(5.24*s,7.31,9.03,1.42,HDeep);
            w.Dot(5.24*s-.39,7.91,10.14,.48,HGlow);
            w.Turn(0,0,s*.22).Oval(10.28*s,3.73,1.93,4.94,1.87,3.53,HAccent);
            w.Oval(6.25*s,5.04,8.45,1.59,.96,.62,HSpot);
        }
        double h=5.83+2.24*Math.Sin(t*2.71);
        w.Rod(0,13.16,0,0,13+h,0,1.18,HDetail);
        for(int s=-1;s<=1;s+=2){
            w.Curve(new V(0,12+h,0),new V(2.8*s,18+h,.26),new V(5.3*s,13.4+h,.7),1.32,1.11,HDetail,7);
            w.Dot(s*6.49,11.8+h,1.15,1.52,HGlow);
        }
        w.Curve(new V(-1.82,6.32,10.75),new V(0,5.04,11.49),new V(1.81,6.26,10.78),.49,.48,HDeep,7);
    }
    static void SnowCup(WearFrame f,double t){
        for(int i=0;i<5;i++)f.Oval(0,i*1.12,0,6.81+1.23*i,1.71,6.07+1.24*i,i==2?HLight:HAccent);
        f.Oval(0,6.01,0,13.14,1.58,12.26,HBase);
        f.Oval(0,7,0,12.67,1.12,11.51,HGlow);
        for(int i=0;i<10;i++){
            var f1=f.Turn(Ease.Tau*i/10,0,0);
            f1.Dot(0,8.51+.65*(i%3),8.36,3.05,i%3==0?HGlow:HLight);
        }
        var chick=f.Move(0,12.76,1.73).Turn(.15*Math.Sin(1.53*t),0,.111*Math.Sin(2.61*t));
        chick.Oval(0,0,0,7.14,7.06,6.64,HDeep);
        chick.Oval(0,-2.5,3.7,5.94,4.92,3.28,HGlow);
        for(int s=-1;s<=1;s+=2){
            chick.Oval(s*2.12,1.09,4.92,3.27,3.47,1.91,HGlow);
            chick.Oval(s*2.7,1.52,6.82,.88,1.35,.52,HDetail);
            chick.Turn(.06*s,.32,-.8*s).Oval(s*6.58,1.92,1.19,1.67,4.38,2.27,HDeep);
        }
        chick.Oval(0,-.48,7.18,1.92,1.04,1.66,HGold);
        f.Dot(-8.45,12.29,3.41,3.32,HSpot);
        f.Curve(new V(-8.45,14.2,3.44),new V(-10.79,18.1,2.4),new V(-8.76,20.86,1.42),.65,.42,HDetail,7);
        f.Rod(8.55,9.2,1,12.8,19.9,-.48,1.14,HGold);
        f.Oval(12.78,20.38,-.48,2.47,3.23,1.14,HAccent);
    }
    static void HarbourBeacon(WearFrame f,double t){
        f.Oval(0,.12,0,13.1,2.24,10.2,HBase);
        for(int i=0;i<9;i++)f.Turn(Ease.Tau*i/9,0,0).Dot(0,1.59+.6*Math.Sin(t*2.2+i),8.12,2.26,i%2==0?HLight:HSpot);
        var tower=f.Turn(0,0,-.093);
        for(int k=0;k<10;k++){
            double r=7.17-k*.256;
            tower.Oval(0,k*1.45+1.73,0,r,1.96,r,(k/2)%2==0?HGlow:HAccent);
        }
        tower.Oval(0,15.88,0,7.89,1.22,7.89,HDeep);
        tower.Oval(0,18.68,0,4.97,3.64,4.97,HGold);
        for(int i=0;i<6;i++)tower.Turn(i*Ease.Tau/6,0,0).Rod(0,16.1,5,0,21.16,5,.57,HDetail);
        var lamp=tower.Turn(t*.96,0,0);
        lamp.Oval(0,18.54,5,1.74,2.13,1.28,HGlow);
        tower.Oval(0,21.56,0,7.78,1.11,7.78,HDeep);
        tower.Oval(0,22.76,0,6.38,2.78,6.38,HAccent);
        tower.Dot(0,25.97,0,1.71,HGold);
        tower.Oval(0,4.32,6.31,2.32,3.31,.92,HDeep);
        tower.Dot(0,10.44,5.91,1.65,HDeep);tower.Dot(0,10.47,6.64,1.16,HLight);
    }
    static void StudioHeadphones(WearFrame f,double t){
        for(int i=0;i<=32;i++){
            double a=Math.PI*i/32;
            var point=f.Move(12.6*Math.Cos(a),1.85+11.43*Math.Sin(a),1.58);
            point.Oval(0,0,0,1.54,1.91,2.94,HDeep);
            point.Oval(0,.7,1.83,1.31,1.66,1.78,HBase);
        }
        for(int s=-1;s<=1;s+=2){
            var cup=f.Move(10.73*s,3.06,1.5).Turn(s*.93,0,-s*.12);
            cup.Oval(0,0,-.43,5.55,6.43,2.86,HDetail);
            cup.Oval(0,0,1.42,5.43,6.21,2.47,HBase);
            cup.Oval(0,0,3.26,4.68,5.02,1.15,HAccent);
            for(int i=-1;i<=1;i++)cup.Rod(i*1.6,-1.45,4.17,i*1.6,1.12+1.28*Math.Sin(3.41*t+1.4*i),4.17,.61,HGlow);
        }
        // Leave the space under the padded arch open between the two cups.
        f.Oval(0,13.51,1.6,5.04,1.93,3.1,HDetail);
        for(int i=-1;i<=1;i++)f.Dot(i*1.81,13.63,4.66,.59,HGold);
    }
    static void SilkBalloon(WearFrame f,double t){
        f=f.Turn(0,0,.11*Math.Sin(t*1.31));
        f.Oval(0,1.67,0,6.11,3.35,5.45,HDetail);
        f.Oval(0,3.42,0,6.77,1.48,5.93,HGold);
        double y=16.75+1.03*Math.Sin(t*2.07);
        for(int i=0;i<4;i++){
            var u=f.Turn(Ease.Tau*(i+.5)/4,0,0);
            u.Rod(0,3.25,4.74,0,y-3.42,6.06,.52,HDeep);
        }
        var bag=f.Move(0,y,0).Turn(.26*Math.Sin(t*.75),0,0);
        bag.Oval(0,-1.14,0,9.02,10.27,9.02,HBase);
        for(int i=0;i<8;i++){
            var strip=bag.Turn(i*Ease.Tau/8,0,0);
            strip.Oval(0,0,5.77,4.25,9.57,4.63,i%2==0?HAccent:HLight);
            strip.Dot(0,-4.21,9.32,1.02,HGold);
        }
        bag.Dot(0,9.12,0,2.06,HGold);
        for(int s=-1;s<=1;s+=2){
            var cloud=f.Move(7.26*s,3+.8*s*Math.Sin(t*2.3),1.6);
            cloud.Oval(0,0,0,6.58,2.17,3.98,HLight);
            cloud.Dot(s*1.52,1.22,.07,3.41,HGlow);
        }
    }
    static void LotusBowl(WearFrame f,double t){
        f.Oval(0,.38,0,14.5,2.11,12.17,HDetail);
        for(int i=0;i<9;i++){
            double a=Ease.Tau*i/9;
            var u=f.Turn(a,0,0);
            u.Move(0,2.09,6.28).Turn(0,-.38-.051*Math.Sin(t*1.81+i),0).Oval(0,0,.48,4.7,2.65,8.3,HAccent);
            var petal=f.Turn(a+.29,0,0).Move(0,5.68,4.61).Turn(0,-.85-.06*Math.Sin(t*1.81),0);
            petal.Oval(0,0,1.39,3.72,1.93,6.94,i%2==0?HSpot:HLight);
            u.Move(0,7.16,1.77).Turn(0,-1.19,0).Oval(0,0,.74,2.03,1.79,4.74,HGold);
        }
        var dew=f.Turn(.37*Math.Sin(t*1.4),0,0);
        dew.Dot(0,6.08,11.27,1.97,HBase);dew.Dot(-.63,6.57,12.94,.64,HGlow);
    }
    static void Roundabout(WearFrame f,double t){
        f.Oval(0,.65,0,13.35,1.81,12.04,HDetail);
        f.Oval(0,1.96,0,13.13,1.24,12.91,HGold);
        f.Rod(0,3,0,0,15.15,0,1.37,HDeep);
        var ride=f.Turn(t*.85,0,0);
        for(int i=0;i<3;i++){
            var car=ride.Turn(i*Ease.Tau/3,0,0);
            car.Rod(0,2.88,8.51,0,16.4,8.51,.78,HGold);
            var pony=car.Move(0,8.18+.73*Math.Sin(2*t+i*2.1),8.76);
            pony.Oval(0,0,0,3.28,1.91,1.79,HGlow);
            pony.Oval(2.52,1.67,0,1.55,2.52,1.49,HGlow);
            pony.Dot(3.64,2.69,0,1.45,HGlow);
            pony.Oval(.08,1.29,1.51,1.93,1.22,.81,i==0?HBase:i==1?HSpot:HDeep);
            pony.Dot(3.09,2.93,1.34,.38,HDeep);
            pony.Rod(-2.53,.57,0,-4.91,-1.16,0,.95,HAccent);
            for(int s=-1;s<=1;s+=2)pony.Rod(1.88*s,-.58,0,2.92*s,-3.28,.06,.82,HGlow);
        }
        ride.Oval(0,15.8,0,13.24,1.82,13.24,HDeep);
        for(int j=0;j<10;j++){
            var roof=ride.Turn(j*Ease.Tau/10,0,0).Move(0,18.98,6.86).Turn(0,.46,0);
            roof.Oval(0,0,0,4.12,2.06,7.35,j%2==0?HSpot:HLight);
        }
        ride.Oval(0,19.2,0,9.55,3.97,9.55,HAccent);
        ride.Dot(0,23.52,0,2.37,HGold);
        for(int i=0;i<12;i++)ride.Turn(i*Ease.Tau/12,0,0).Dot(0,15.78,13,1.24,HGlow);
    }
    static void HarbourNeck(WearFrame f,int value,double t){
        switch(value){
            case 25:Helm(f,t);break;
            case 26:JellyCharm(f,t);break;
            case 27:Taiyaki(f,t);break;
            case 28:NorthStar(f,t);break;
            case 29:Tape(f,t);break;
            case 30:Binoculars(f,t);break;
            case 31:KoiPond(f,t);break;
            case 32:ObservationWheel(f,t);break;
        }
    }
    static void Medallion(WearFrame f,double r,double z,double thickness,int dye){
        for(int j=0;j<18;j++){
            var v=f.Turn(0,0,j*Ease.Tau/18);
            v.Oval(0,r,z,.236*r+thickness*.36,thickness,thickness,dye);
        }
    }
    static void Helm(WearFrame f,double t){
        var wheel=f.Turn(0,0,.57*Math.Sin(t*1.17));
        for(int j=0;j<8;j++){
            var spoke=wheel.Turn(0,0,j*Ease.Tau/8);
            spoke.Rod(0,0,0,0,8.67,0,1.02,NAccent);
            spoke.Dot(0,9.47,0,1.52,NGold);
        }
        Medallion(wheel,6.47,.09,1.61,NDetail);
        Medallion(wheel,6.45,.71,1.28,NLight);
        f.Dot(0,0,.41,3.73,NGold);f.Dot(0,0,2.17,2.42,NSpot);f.Dot(-.39,.91,4.19,.64,NGlow);
    }
    static void JellyCharm(WearFrame f,double t){
        double u=Math.Cos(3.51*t),s=Math.Sin(3.51*t);
        f=f.Turn(0,0,.105*Math.Cos(t*1.66));
        for(int j=-2;j<=2;j++){
            double delta=Math.Sin(t*2.76+j*1.24);
            f.Curve(new V(2.59*j,1,1),new V(2.36*j+2.7*delta,-5.21,2.78),
                new V(2.19*j-1.73*delta,-8.65-1.1*s+Math.Abs(j)*.92,1.22),1.18,.74,j%2==0?NLight:NAccent,8);
        }
        var bell=f.Move(0,2.19+.64*s,.3);
        bell.Oval(0,0,0,7.27-.72*u,5.59+.69*u,5.28,NSpot);
        bell.Oval(0,-1.63,.09,7.41-.7*u,2.7,5.61,NLight);
        for(int sgn=-1;sgn<=1;sgn+=2)bell.Oval(sgn*2.94,.41,5.01,.82,1.28,.73,NDeep);
        bell.Oval(-1.81,3.46,3.8,1.68,.85,.78,NGlow);
    }
    static void Taiyaki(WearFrame f,double t){
        f=f.Turn(-.03,0,.14+.11*Math.Cos(t*2.19));
        for(int s=-1;s<=1;s+=2){
            f.Move(-8.54,2.09*s,0).Turn(0,0,.75*s).Oval(0,0,0,2.34,3.86,1.68,NAccent);
            f.Oval(1.15,4.09*s,0,3.8,2.27,1.56,NDetail);
        }
        f.Oval(.93,0,0,8.24,5.66,3.34,NAccent);
        f.Oval(1.28,0,1.34,7.66,4.88,2.52,NGold);
        f.Dot(4.49,1.35,3.21,1.22,NDetail);f.Dot(4.11,1.78,4,.43,NGlow);
        f.Curve(new V(2.69,-3.28,3.14),new V(.53,0,4.09),new V(2.51,3.31,3.11),.56,.51,NBase,8);
        for(int x=0;x<2;x++)for(int y=-1;y<=1;y++){
            double a=-1.3-x*2.56,b=y*2.4,z=3.72-.39*x-.42*y*y;
            f.Curve(new V(a,b+1.14,z),new V(a-1.53,b,z+.11),new V(a,b-1.14,z),.46,.44,NDetail,5);
        }
        f.Oval(7.43,-1.39,1.39,1.39,.42,.71,NDetail);
    }
    static void NorthStar(WearFrame f,double t){
        f.Oval(0,0,0,9.75,9.75,2.49,NDeep);Medallion(f,8.26,1.62,1.31,NGold);
        f.Oval(0,0,1.98,7.57,7.57,.94,NLight);
        for(int j=0;j<8;j++)f.Turn(0,0,j*Ease.Tau/8).Rod(0,5.19,2.81,0,6.64,2.75,j%2==0?.64:.42,NDeep);
        var dial=f.Turn(0,0,.51+.58*Math.Sin(t*1.28));
        for(int s=-1;s<=1;s+=2)dial.Curve(new V(0,0,3.09),new V(0,s*2.39,3.22),new V(0,s*6.14,3.11),
            1.98,.38,s>0?NAccent:NBase,9);
        dial.Dot(0,0,4.17,1.62,NGold);
    }
    static void Tape(WearFrame f,double t){
        f=f.Turn(0,0,-.14+.065*Math.Sin(t*1.46));
        for(int i=-2;i<=2;i++)f.Rod(-7.2,i*1.98,0,7.2,i*1.98,0,2.53,NAccent);
        f.Rod(-6,.65,1.32,6,.65,1.32,2.63,NGlow);
        f.Rod(-4.71,-4.17,2,4.71,-4.17,2,.88,NDetail);
        for(int s=-1;s<=1;s+=2){
            var hub=f.Move(4.28*s,.73,3.68).Turn(0,0,-2.76*t);
            hub.Dot(0,0,0,2.31,NDeep);hub.Dot(0,0,1.36,1.44,NLight);
            hub.Rod(0,-1,2.55,0,1,2.55,.45,NDetail);
            f.Dot(7.25*s,4.29,2.27,.69,NGold);
        }
    }
    static void Binoculars(WearFrame f,double t){
        var glasses=f.Turn(.15*Math.Sin(t*2),-.08,0);
        glasses.Rod(-6.17,.98,0,6.17,.98,0,2.26,NGold);
        glasses.Dot(0,.98,1.48,1.43,NAccent);
        for(int s=-1;s<=1;s+=2){
            var lens=glasses.Move(5.39*s,0,0).Turn(-.12*s,.28,-.17*s);
            lens.Oval(0,.98,0,4.68,4.98,4.86,NDetail);
            lens.Oval(0,-1.27,2.94,5.23,5.42,2.68,NGold);
            lens.Oval(0,-1.27,4.17,4.43,4.53,1.92,NDeep);
            lens.Oval(0,-1.27,5.39,3.23,3.38,1.21,NSpot);
            lens.Dot(-.88,.13,6.45,1.1,NGlow);
            lens.Dot(.73,-2.73,6.31,.49,NLight);
        }
    }
    static void KoiPond(WearFrame f,double t){
        f.Oval(0,0,0,9.74,9.74,2.42,NDeep);Medallion(f,8.94,1,1.28,NGold);
        f.Oval(0,0,1.81,8.66,8.68,1.16,NLight);
        for(int j=0;j<2;j++){
            var koi=f.Turn(0,0,.87*t+Math.PI*j);
            int tone=j==0?NAccent:NGlow;
            koi.Oval(.76,4.67,2.89,3.86,2.27,1.27,tone);
            koi.Dot(2.67,4.34,3.59,1.32,j==0?NGlow:NSpot);
            koi.Dot(3.1,4.61,4.72,.52,NDeep);
            var tail=koi.Move(-2.65,4.79,2.91).Turn(0,0,.39+.21*Math.Sin(t*3.64));
            tail.Turn(0,0,-.49).Oval(-2.16,0,0,2.49,.93,.85,tone);
            tail.Turn(0,0,.49).Oval(-2.16,0,0,2.49,.93,.85,tone);
            koi.Dot(5.44,.96,2.77,.77,NGlow);
        }
        f.Dot(0,0,3,.91,NGold);
    }
    static void ObservationWheel(WearFrame f,double t){
        var wheel=f.Move(0,1.26,0).Turn(0,0,.71*t);
        for(int j=0;j<6;j++){
            double a=j*Ease.Tau/6;
            var spoke=wheel.Turn(0,0,a);
            spoke.Rod(0,0,0,0,8.29,0,.61,NLight);
        }
        Medallion(wheel,7.96,.49,.86,NGold);
        for(int j=0;j<6;j++){
            double a=j*Ease.Tau/6+.71*t;
            var cabin=f.Move(-7.95*Math.Sin(a),1.26+7.95*Math.Cos(a),1.48);
            cabin.Oval(0,-1.01,0,2.29,2.34,1.69,j%3==0?NSpot:j%3==1?NAccent:NLight);
            cabin.Oval(0,-.63,1.41,1.32,1.02,.69,NGlow);
            cabin.Oval(0,1.08,0,2.48,.69,1.69,NDetail);
        }
        for(int s=-1;s<=1;s+=2)f.Rod(0,1.27,2.85,s*4.17,-8.52,2.85,.84,NDeep);
        f.Rod(-5,-8.76,2.94,5,-8.76,2.94,1.03,NGold);
        wheel.Move(0,0,3.55).Star(3.55,NGold);
    }
}
#endif
