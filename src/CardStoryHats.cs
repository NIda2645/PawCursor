#if PAW_CARD_LAB
using System;

// Additional pieces use the same local head frame as the editor and the
// desktop, including the actual pose, depth buffer, crest clearance and LOD.
internal sealed partial class Cat
{
    static void DressStoryHat(WearFrame f,int value,double t){
        switch(value){
            case 11:StrawHat(f.Turn(.08,0,.10),t);break;
            case 12:RubberDuck(f.Turn(-.27,.02,.08*Math.Cos(t*2)),t);break;
            case 13:BakeryHat(f.Turn(.09,0,-.12));break;
            case 14:FruitDumplings(f,t);break;
            case 15:WindHat(f,t);break;
            case 16:FlightHat(f,t);break;
            case 17:BlueberryHat(f.Turn(-.11,0,-.055),t);break;
            case 18:PumpkinCap(f,t);break;
            case 19:ToyTrain(f.Turn(.15,0,.04*Math.Sin(3.2*t)),t);break;
            case 20:TwilightHat(f.Turn(.08,0,.11),t);break;
            case 21:GoldfishLamp(f.Turn(.08*Math.Cos(t),0,0),t);break;
            case 22:LionCap(f,t);break;
            case 23:SkyTower(f,t);break;
            case 24:PlanetCap(f,t);break;
            case 25:CuckooHouse(f,t);break;
            case 26:Submarine(f,t);break;
            default:HarbourHead(f,value,t);break;
        }
    }
    static void StrawHat(WearFrame f,double t){
        f.Oval(0,.14,0,16.95,1.52,14.53,HDeep);
        f.Oval(0,1.03,0,16.45,1.53,14.27,HLight);
        f.Oval(0,3.15,0,11.62,6.79,10.32,HBase);
        f.Oval(0,3.92,0,11.49,2.12,10.35,HAccent);
        f.Oval(0,2.88,0,11.84,1.13,10.61,HAccent);
        for(int n=0;n<12;n++){
            var knot=f.Turn(n*Ease.Tau/12,0,0);
            knot.Oval(0,1.32,13.11,1.58,.45,1.19,HBase);
        }
        var flower=f.Move(-6,5.68,8.58).Turn(-.5,-.08,.06*Math.Cos(t*2.2));
        flower.Turn(0,0,-.34).Oval(-4,0,0,4.52,1.69,1,HSpot);
        for(int i=0;i<7;i++)flower.Turn(0,0,i*Ease.Tau/7).Oval(0,2.69,.83,1.57,2.7,1.05,HGlow);
        flower.Dot(0,0,1.8,2.32,HGold);
    }
    static void RubberDuck(WearFrame f,double t){
        f.Oval(0,3.82,-.86,9.46,6.4,9.75,HBase);
        f.Oval(-.21,4.8,-9.1,5.81,3.51,4.25,HLight);
        for(int s=-1;s<=1;s+=2){
            var wing=f.Move(s*7.3,4.41,-1.92).Turn(.4*s,.46+.11*Math.Cos(t*2.4),0);
            wing.Oval(0,0,0,3.11,3.72,6.29,HLight);
        }
        var duck=f.Move(.64,11.33,3.49).Turn(-.34+.37*Math.Sin(1.86*t),.06,.10);
        duck.Dot(0,0,0,6.92,HBase);
        for(int s=-1;s<=1;s+=2){
            duck.Oval(3.98*s,.96,5.04,1.12,1.46,1.06,HDetail);
            duck.Dot(3.98*s-.22,1.55,5.86,.49,HGlow);
        }
        duck.Oval(0,-1.29,6.93,4.86,1.57,3.72,HAccent);
        duck.Oval(0,-2.48,6.64,3.61,.99,2.82,HDeep);
        f.Dot(-9,7.3,-5,2.3,HSpot);f.Dot(-9.2,8.44,-3.54,.74,HGlow);
        f.Dot(-9.24,11.15,-5.7,1.45,HSpot);
    }
    static void BakeryHat(WearFrame f){
        f.Oval(0,4.66,0,10.9,8.16,9.7,HBase);
        f.Oval(0,2.13,0,11.13,2.54,10.1,HAccent);
        for(int i=0;i<8;i++){
            var puff=f.Turn(i*Ease.Tau/8,0,0);
            puff.Oval(0,11.65,7.15,5.4,5.8+i%2*.86,5.65,HLight);
        }
        f.Oval(0,13.6,0,9.57,5.91,8.73,HBase);
        var bun=f.Move(-.8,4.01,10.03).Turn(0,0,.25);
        bun.Oval(0,0,0,6.46,2.86,2.63,HGold);
        for(int i=-1;i<=1;i++)bun.Turn(0,0,.48).Rod(i*2.73,-1.16,2.1,i*2.73-.3,1.43,2.26,.51,HSpot);
        for(int i=-1;i<=1;i+=2)f.Oval(i*7.44,1.99,7.06,1.12,2.06,1,HDetail);
    }
    static void FruitDumplings(WearFrame f,double t){
        var perch=f.Turn(.12,.04,.13+.052*Math.Cos(2.86*t));
        perch.Rod(-15.91,3.1,0,16.04,3.1,0,.95,HGold);
        for(int i=-1;i<=1;i++){
            var d=perch.Move(i*8.79,3.78,.54).Turn(.22*i,.04,.1*i);
            d.Oval(0,0,0,5.13,5.65,5.4,i<0?HBase:i==0?HAccent:HDetail);
            for(int s=-1;s<=1;s+=2)d.Dot(1.81*s,.16,4.85,.84,HSpot);
            d.Oval(0,-.81,5.27,.88,.55,.43,HDeep);
            d.Oval(-1.47,2.98,4.05,1.54,.84,.74,HGlow);
        }
        f.Turn(0,.2,-.69).Oval(.3,8.5,-2.9,2.22,6.36,2.88,HBase);
        f.Turn(0,0,.83).Oval(.9,7.43,-2.01,2.5,5.62,2.91,HLight);
    }
    static void WindHat(WearFrame f,double t){
        f.Oval(0,1.4,0,12,6.62,11.47,HBase);
        f.Oval(0,.01,7.17,12.96,1.42,7.7,HLight);
        f.Dot(0,7.6,0,1.83,HGold);
        f.Rod(0,6,1,0,13,3,.9,HDeep);
        var pivot=f.Move(0,13.8,4.16).Turn(-.18,-.08,-t*3.1);
        for(int i=0;i<4;i++){
            var foil=pivot.Turn(0,0,i*Math.PI*.5);
            int col=i==0?HAccent:i==1?HDetail:i==2?HGold:HSpot;
            foil.Turn(0,.27,.24).Oval(0,5.09,-.5,3.22,5.26,1.5,col);
            foil.Oval(1.75,5.64,.36,1.76,3.93,1.25,col);
        }
        pivot.Dot(0,0,1.08,2.45,HGlow);
        for(int s=-1;s<=1;s+=2)f.Oval(7.51*s,3.22,7.55,1.14,1.31,1.56,HGlow);
    }
    static void FlightHat(WearFrame f,double t){
        f.Oval(0,1,0,13.09,9.22,11.13,HBase);
        f.Oval(0,2.7,-.66,13.18,2.48,11.16,HDeep);
        f.Oval(0,6.62,0,1.96,3.82,9.12,HLight);
        for(int s=-1;s<=1;s+=2){
            var lens=f.Move(s*5.81,4.18,8.46).Turn(.26*s,-.07,0);
            lens.Oval(0,0,0,5.98,5.37,3.47,HGold);
            lens.Oval(0,0,1.54,4.9,4.2,2.96,HDetail);
            lens.Oval(-.06,.62,2.82,4.04,3.05,2.03,HAccent);
            lens.Turn(0,0,.58).Oval(.26+1.77*Math.Sin(t*1.28),.96,4.51,.77,2.09,.57,HGlow);
            f.Oval(s*12.67,-.53,.33,2.42,6.08,5.25,HBase);
            f.Oval(s*13.9,-1.82,.1,1.73,4.52,4.25,HLight);
        }
        f.Rod(-1.05,3.9,10.94,1.05,3.9,10.94,1.24,HGold);
    }
    static void BlueberryHat(WearFrame f,double t){
        f.Oval(0,.98,0,11.3,4.22,10.45,HDeep);
        f.Oval(0,5.05,0,14.03,6.97,13.01,HBase);
        for(int i=0;i<8;i++){
            var panel=f.Turn(i*Ease.Tau/8,0,0);
            panel.Turn(0,.45,0).Oval(0,8.39,6.96,5.91,3.83,9.0,i%2==0?HLight:HBase);
            panel.Dot(0,2.7,14.07,1.14,HGlow);
            if(i%3==0){
                double wave=Math.Sin(t*2.97+i);
                panel.Oval(0,.33+.31*wave,14.1,1.19,1.99+.28*wave,1.03,HAccent);
            }
        }
        f.Dot(0,12,0,2.99,HDeep);
        f.Turn(0,0,-.82).Oval(-5.23,12,1,4.82,2.46,2.33,HSpot);
        f.Dot(0,13.5,.7,2.39,HLight);
    }
    static void PumpkinCap(WearFrame f,double t){
        f.Oval(0,4.4,0,11.1,8.31,10.01,HDeep);
        for(int i=0;i<9;i++){
            var rib=f.Turn(i*Ease.Tau/9,0,0);
            rib.Oval(0,5.31,6.71,4.9,8.58,5.88,i%3==2?HLight:HBase);
        }
        f.Curve(new V(0,12,0),new V(-1.6,15,.61),new V(3.21,16.84,1.25),2.33,1.36,HSpot,8);
        var tip=f.Move(1.21,14.74,.16).Turn(-.18,-.22,.36+.1*Math.Cos(2.87*t));
        tip.Oval(-4.28,1.25,2.05,5.49,2.53,2.93,HDetail);
        for(int s=-1;s<=1;s+=2){
            var eye=f.Move(s*4.52,6.42,11.1).Turn(s*.48,-.08,.28*s);
            eye.Oval(0,0,0,2.39,2.85,1.39,HAccent);
            eye.Oval(0,.12,1.02,1.11,1.65,.7,HGlow);
        }
        f.Curve(new V(-3.37,3.09,11.29),new V(0,.08,12.94),new V(3.37,3.09,11.29),.72,.72,HAccent,12);
    }
    static void ToyTrain(WearFrame f,double t){
        // A boiler, cab and drive rods share one yaw. The two wheel sets
        // turn together while the plume fades out above the chimney.
        f.Oval(0,1.38,0,14.27,2.21,7.88,HDetail);
        f.Oval(-6.49,8.3,.2,5.37,7.37,5.41,HBase);
        f.Oval(-6.73,13.46,.3,7.08,1.73,6.46,HAccent);
        f.Oval(-6.68,9.31,4.8,3.06,2.83,1.18,HGlow);
        f.Oval(4.49,6.91,0,8.03,4.68,4.73,HAccent);
        f.Oval(10.02,6.91,0,2.55,4.72,4.78,HGold);
        f.Rod(6.35,8.15,0,6.35,14.03,0,2.27,HDeep);
        f.Oval(6.35,14.19,0,3.46,1.22,3.26,HBase);
        for(int i=0;i<2;i++){
            double u=Ease.Fraction(t*.77+.5*i);
            f.Dot(6.35-u*u*10,15.39+8.18*u,0,2.58*Math.Sin(Math.PI*u)+.23,HGlow);
        }
        for(int s=-1;s<=1;s+=2){
            for(int i=-1;i<=1;i++){
                var wheel=f.Move(i*8,1.85,5.35*s).Turn(0,0,-t*3.51);
                wheel.Oval(0,0,0,3.85,3.85,1.65,HDeep);
                wheel.Oval(0,0,s*1.24,2.6,2.6,1.11,HBase);
                wheel.Dot(1.14,0,s*2.51,.94,HGold);
            }
            f.Rod(-8+1.14*Math.Cos(t*3.51),1.85-1.14*Math.Sin(t*3.51),s*7.85,
                8+1.14*Math.Cos(t*3.51),1.85-1.14*Math.Sin(t*3.51),s*7.85,.51,HLight);
        }
    }
    static void TwilightHat(WearFrame f,double t){
        f.Oval(0,0,0,16.62,1.58,14.84,HDeep);
        f.Oval(0,.8,0,16.56,1.41,14.72,HBase);
        f.Curve(new V(0,2,0),new V(.47,14.95,-.11),new V(6.95,18.83,-1.1),10.57,3.06,HBase,15);
        f.Oval(0,4.24,0,10.65,2.16,10.39,HAccent);
        f.Oval(.54,8.92,.1,7.84,1.39,7.88,HLight);
        f.Curve(new V(5,17,-.8),new V(8.6,22.5,1),new V(13.4,17.86,2),3.7,.67,HBase,11);
        f.Move(0,4.2,10.22).Star(3.9,HGold);
        var drop=f.Move(13.27,17.81,2).Turn(0,.24,.27*Math.Sin(t*3.48));
        drop.Rod(0,0,0,0,-4,0,.55,HGold);
        drop.Move(0,-6,0).Star(2.97,HGlow);
        f.Move(1.72,13,5.18).Star(1.66,HGlow);
    }
    static void GoldfishLamp(WearFrame f,double t){
        var fish=f.Move(.7,6.2+1.02*Math.Sin(t*2.81),0).Turn(-.1,-.12,.094*Math.Sin(t*2));
        fish.Oval(-2.33,0,0,10.74,8.47,7.45,HBase);
        fish.Oval(-2.69,-2.68,.23,9.81,6.31,7.1,HAccent);
        fish.Oval(.29,6.13,0,5.61,4.07,1.25,HLight);
        for(int s=-1;s<=1;s+=2){
            double z=6.11*s;
            fish.Dot(-8.17,1.48,z,3.06,HAccent);fish.Dot(-8.77,1.46,z+1.29*s,2.08,HDetail);
            fish.Dot(-9.29,2.39,z+2.83*s,.77,HGlow);
            fish.Turn(0,0,-.36).Oval(-.8,-.85,z+1.22*s,4.98,2.17,1.1,HLight);
            var fin=fish.Move(7,0,0).Turn(.18*Math.Sin(t*3.16),.13*s,.54*s);
            fin.Oval(4.75,0,0,6.44,2.98,2.25,HSpot);
            fin.Oval(4.77,.23,1.36,5.56,1.44,1.24,HLight);
            fish.Dot(-2.38,4.77,z,.89,HGold);
        }
        fish.Oval(-12.52,-.41,0,1.08,1.66,1.19,HLight);
        f.Oval(0,.08,0,8.8,1.58,8.69,HGold);
    }
    static void LionCap(WearFrame f,double t){
        f.Oval(0,5.06,-1.22,13.98,8.77,11,HBase);
        double blink=Ease.Window(Ease.Fraction(t*.28),.57,.60,.62,.65);
        for(int s=-1;s<=1;s+=2){
            var eye=f.Move(s*6.17,9.63,7.52).Turn(.21*s,-.08,.19*s);
            eye.Oval(0,0,0,6.7,6.9,3.79,HGold);
            eye.Oval(0,0,.77,5.96,6.17,4.1,HAccent);
            eye.Oval(0,0,2.17,4.63,4.63*(1-.88*blink),3.39,HDetail);
            if(blink<.63)eye.Dot(-1.14,1.34,5.19,1.62,HGlow);
            for(int j=-1;j<=1;j++)eye.Oval(3.68*j,5.94-.83*Math.Abs(j),2.01,2.85,2.99,2.86,HAccent);
            var ear=f.Turn(0,0,-.86*s);
            ear.Oval(0,14,-3.74,5.09,5.41,2.63,HBase);
            ear.Dot(0,15,-2,2.45,HLight);
            for(int j=0;j<3;j++)f.Dot(s*(7.1+2.42*j),1.06+j*.15,9.81-1.62*j,2.37,HAccent);
            f.Dot(s*4.34,1.17,10.57,1.66,HSpot);
        }
        f.Oval(0,5.55,10.19,3.89,2.48,2.42,HSpot);
        f.Dot(0,14.11,4.82,3.72,HGold);f.Dot(0,14.38,7.52,2.34,HBase);
        f.Oval(0,1.05,9.96,4.66,1.17,1.92,HDetail);
    }
    static void SkyTower(WearFrame f,double t){
        var cloud=f.Move(0,5.41+Math.Sin(t*1.84),.62);
        cloud.Oval(0,.39,0,12.6,3.1,9.65,HBase);
        for(int i=0;i<8;i++){
            var puff=cloud.Turn(i*Ease.Tau/8,0,0);
            puff.Dot(0,-.16,9.03,3.69+i%2*.92,HGlow);
        }
        for(int i=-1;i<=1;i++){
            double h=i==0?10:6.61;
            var tower=cloud.Move(i*7.87,.8,i==0?1:-1.42);
            tower.Rod(0,1,0,0,h,0,3.88,HAccent);
            tower.Oval(0,h,0,4.84,.94,4.85,HGold);
            tower.Curve(new V(0,h+.4,0),new V(0,h+3.54,0),new V(0,h+7.35,0),4.56,.42,i==0?HDetail:HSpot,9);
            tower.Dot(0,h+7.58,0,1.16,HGold);
            tower.Oval(0,3.61,3.6,1.58,2.61,.84,HDeep);
            tower.Oval(0,4.59,4.28,.97,1.17,.63,HGold);
        }
        cloud.Move(-12,10,.44).Star(2.17,HGlow);
        cloud.Move(13.5,7,2.41).Star(1.91,HGold);
    }
    static void PlanetCap(WearFrame f,double t){
        var globe=f.Move(0,9.22+Math.Sin(1.78*t),0).Turn(0,-.2,.34);
        globe.Dot(0,0,0,9.73,HBase);
        globe.Oval(0,2.54,0,9.67,2.27,9.67,HLight);
        globe.Oval(0,-2.34,0,9.69,1.21,9.69,HSpot);
        for(int i=0;i<28;i++){
            var ring=globe.Turn(i*Ease.Tau/28,0,0);
            ring.Oval(0,0,14.38,3.42,.71,1.28,i%4==1?HGlow:HGold);
        }
        var moon=globe.Turn(t*1.68,0,0);
        moon.Dot(0,.82,15.42,3.4,HDetail);
        moon.Dot(-1.02,2.44,18,.85,HGlow);
        var comet=globe.Turn(-t*1.34+2.79,0,0);
        comet.Dot(0,2.4,17.26,2.27,HAccent);
        globe.Turn(t*.74,0,0).Move(2.2,13.97,0).Star(2.02,HGlow);
    }
    static void CuckooHouse(WearFrame f,double t){
        // Round roof tiles and two pitched eaves; the little cuckoo peeks
        // just past its opening, keeping the pendulum above the forehead.
        var g=f.Turn(.115,0,.02);
        g.Oval(0,6.26,0,10.77,8.96,8.34,HBase);
        g.Oval(0,2.28,0,12.34,2.83,9.04,HDeep);
        g.Oval(0,2.95,.49,12.38,2.53,9.17,HLight);
        for(int s=-1;s<=1;s+=2){
            var roof=g.Move(0,16.1,0).Turn(0,0,-s*.515);
            roof.Oval(s*7.17,0,0,8.36,2.71,10.07,HDeep);
            for(int i=0;i<5;i++)roof.Rod(s*.26,.71,-7+i*3.6,s*(13.44+.31*(i%2)),.74,-7+i*3.6,2.24,i%2==0?HAccent:HSpot);
            g.Dot(7.05*s,6.06,5.56,1.36,HGold);
        }
        g.Oval(0,9.15,6.67,5.18,6.94,3.1,HDeep);
        g.Dot(0,8.33,8.51,4.07,HDetail);
        var bird=g.Move(0,8.54,6.62+3.16*Ease.Pulse(Ease.Fraction(t*.32),.5,.32));
        bird.Dot(0,0,2.56,3.86,HGold);
        for(int s=-1;s<=1;s+=2)bird.Dot(1.56*s,.91,5.79,.66,HDeep);
        bird.Oval(0,-.27,6.35,1.27,.81,1.62,HSpot);
        var swing=g.Move(0,4.74,9.12).Turn(0,0,.55*Math.Sin(t*4.71));
        swing.Rod(0,0,0,0,-3.93,.75,.69,HDeep);
        swing.Dot(0,-4.05,1.01,1.92,HGold);
        swing.Dot(-.65,-3.47,2.45,.66,HGlow);
    }
    static void Submarine(WearFrame f,double t){
        var g=f.Move(0,7+.78*Math.Sin(t*2),0).Turn(.32,.08,.063*Math.Cos(t*1.8));
        g.Oval(-3,1.72,0,6.68,7.18,6.52,HBase);
        g.Oval(0,0,0,14.36,7.75,8.49,HBase);
        g.Oval(0,-2.66,.12,13.22,5.47,8.13,HDetail);
        g.Rod(-3.97,6.71,0,-3.97,11.42,0,1.72,HSpot);
        var eye=g.Move(-3.97,11.53,0).Turn(.38*Math.Sin(t*2.1),0,0);
        eye.Rod(0,0,0,-3.61,0,2.94,1.84,HAccent);
        eye.Dot(-3.6,0,3.45,1.44,HGlow);
        var screw=g.Move(14.26,.51,0).Turn(1.57,0,t*5.6);
        for(int i=0;i<3;i++)screw.Turn(0,0,i*Ease.Tau/3).Oval(0,3.21,0,1.81,3.77,1.08,HSpot);
        screw.Dot(0,0,0,1.99,HLight);
        for(int i=0;i<2;i++){
            var round=g.Move(-6.11+10.23*i,.32,6.89);
            round.Dot(0,0,0,4.83,HDeep);
            round.Dot(0,0,1.09,4.24,HGold);
            round.Dot(0,0,2.32,3.47,HAccent);
            round.Dot(-1.29,1.62,4.89,1.06,HGlow);
        }
        for(int j=0;j<3;j++){
            double phase=Ease.Fraction(t*.68+j/3.0);
            g.Dot(12.1+2.11*phase,5+phase*8,2.17+Math.Sin(phase*4),.37+1.32*Math.Sin(phase*Math.PI),j==0?HGlow:HLight);
        }
    }
}
#endif
