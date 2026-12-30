#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    static void DressStoryNeck(WearFrame f,double r,WearFrame piece,int value,double t){
        piece=piece.Turn(0,.03,.042*Math.Sin(t*2.1));
        WearBand(f,r-1.01,value==19?3.37:2.86,2.45,NBase);
        if(value==9||value==12||value==15||value==20)
            WearBand(f.Move(0,1.88,0),r-.49,.82,2.29,NLight);
        switch(value){
            case 9:CarrotTie(piece,t);break;
            case 10:SunnyEgg(piece);break;
            case 11:MailSatchel(piece);break;
            case 12:RainJewel(piece,t);break;
            case 13:HoneyJar(piece,t);break;
            case 14:LensPin(piece,t);break;
            case 15:BatBow(piece,t);break;
            case 16:PocketWatch(piece,t);break;
            case 17:KnotOrnament(piece,t);break;
            case 18:PearlShell(piece,t);break;
            case 19:DragonWings(f,r,piece,t);break;
            case 20:Sandglass(piece,t);break;
            case 21:CandyMachine(piece,t);break;
            case 22:Lantern(piece,t);break;
            case 23:PaperBoat(piece,t);break;
            case 24:GardenBell(piece,t);break;
            default:HarbourNeck(piece,value,t);break;
        }
    }
    static void CarrotTie(WearFrame f,double t){
        f=f.Turn(0,.05,.43+.15*Math.Sin(2*t));
        f.Curve(new V(0,2,0),new V(-.03,-4.11,.74),new V(0,-11,1.76),5.44,.42,NAccent,16);
        for(int i=-1;i<=1;i++)f.Move(0,5.23,-.36).Turn(0,-.09,.64*i).Oval(0,3.08,0,1.76,4.56,1.59,i==0?NBase:NSpot);
        for(int j=0;j<3;j++){
            double k=j%2==0?1:-1,z=4.56-.62*j;
            f.Rod(k*(3-j*.71),.79-2.88*j,z-.69,k*.47,.53-2.76*j,z+.47,.51,NDetail);
        }
        f.Dot(-2.08,3.22,4.73,.96,NGold);
    }
    static void SunnyEgg(WearFrame f){
        f=f.Turn(0,.03,-.32);
        for(int j=0;j<9;j++){
            double n=Ease.Tau*j/9;
            f.Oval(5.69*Math.Cos(n),3.82*Math.Sin(n),0,4.86+.84*Math.Cos(3*n),4.25,2.35,NLight);
        }
        f.Oval(0,.1,0,7.94,6.32,2.23,NLight);
        f.Oval(-.46,.06,1.61,5.74,5.12,2.63,NAccent);
        f.Oval(-.46,.78,2.24,5.23,4.55,2.5,NGold);
        f.Oval(-2.39,2.41,4.45,1.64,.92,.63,NGlow);
        f.Dot(.3,3.11,4.31,.46,NGlow);
    }
    static void MailSatchel(WearFrame f){
        f=f.Turn(0,.04,-.15);
        for(int i=-3;i<=3;i++){
            f.Rod(-7.71,i*1.55,0,7.71,i*1.55,0,2.23,NDeep);
            f.Rod(-7.71,i*1.55,.8,7.71,i*1.55,.8,1.98,NDetail);
        }
        f.Rod(-6.66,5.91,1.95,6.66,5.91,1.95,2.16,NAccent);
        f.Rod(-7.72,3.39,2.45,7.72,3.39,2.45,2.41,NLight);
        for(int s=-1;s<=1;s+=2){
            f.Rod(8*s,3.74,3.51,0,-.48,3.62,1.29,NLight);
            f.Dot(7.77*s,-3.81,2.57,.77,NGold);
        }
        f.Oval(0,-1.04,3.84,3.11,3.16,1.04,NSpot);
        f.Dot(0,-1.31,4.76,1.07,NGold);
        for(int i=-1;i<=1;i++)f.Dot(i*1.18,.21-.42*Math.Abs(i),4.91,.49,NGold);
    }
    static void RainJewel(WearFrame f,double t){
        f.Oval(0,2,0,10.84,3.81,2.76,NLight);
        f.Dot(-.87,5.46,-.23,5.51,NAccent);
        f.Dot(5.41,3.21,0,4.77,NAccent);f.Dot(-6.37,2.76,.23,4.32,NAccent);
        f.Oval(-.36,2.86,.08,9.44,4.52,4.52,NAccent);
        for(int i=-1;i<=1;i++){
            double y=(i==0?-8.9:-5.55)+.86*Math.Cos(t*2.5+i*1.59);
            var drop=f.Move(i*6.08,-.28,1.38).Turn(.12*i,.03,.21*Math.Sin(2.44*t+i));
            drop.Rod(0,-.53,0,0,y+.71,0,.52,NBase);
            drop.Oval(0,y,0,1.97,2.85,1.73,i==0?NDetail:NBase);
            drop.Dot(-.58,y+.41,1.44,.71,NGlow);
        }
    }
    static void HoneyJar(WearFrame f,double t){
        f.Oval(0,-1.64,0,7.37,7.36,5.17,NDetail);
        f.Oval(0,-1.61,1.09,7,7.07,4.98,NAccent);
        f.Oval(0,4.03,.78,7.65,2.13,5.61,NDeep);
        f.Oval(0,3.61,2.89,6.99,1.72,4.12,NGold);
        f.Oval(-3.21,2.38,5.97,1.14,3.42,.92,NGold);
        f.Oval(2.97,1.51,5.73,1.39,4.03,1.06,NGold);
        f.Oval(0,-3.12,4.99,4.17,2.81,1.96,NLight);
        var bee=f.Move(4.47,7.7+.43*Math.Sin(t*3.1),5.01).Turn(.24,-.02,.38);
        for(int i=-1;i<=1;i+=2)bee.Turn(.18*i,0,.69*i).Oval(0,2.93,0,1.48,2.58,1.22,NSpot);
        bee.Oval(0,0,0,3.76,2.57,1.99,NDeep);
        for(int i=-1;i<=1;i+=2)bee.Oval(i*1.54,0,.23,.97,2.48,1.91,NGold);
    }
    static void LensPin(WearFrame f,double t){
        f=f.Turn(0,0,.055);
        for(int i=-1;i<=1;i++)f.Rod(-7.5,2.97*i,0,7.5,2.97*i,0,3.34,i>0?NAccent:NBase);
        f.Rod(-2.91,5.67,0,1.28,5.67,0,1.87,NDeep);
        f.Dot(6.53,5.52,.39,1.94,NGold);
        f.Oval(0,-.82,3.06,5.91,5.83,2.47,NDeep);
        f.Oval(0,-.82,4.74,4.84,4.82,2.07,NLight);
        f.Oval(0,-.81,5.65,4.09,4.13,1.58,NDetail);
        f.Oval(-.25,.13,6.34,3.23,2.85,1.14,NSpot);
        f.Dot(.93*Math.Cos(t*1.95)-.83,.7+.54*Math.Sin(t*1.95),7.36,.98,NGlow);
        f.Dot(7.64,3,3.14,.97,NSpot);
    }
    static void BatBow(WearFrame f,double t){
        for(int s=-1;s<=1;s+=2){
            var wing=f.Turn(-s*(.11+.23*Math.Sin(t*2.94)),.04,-.08*s);
            wing.Curve(new V(2*s,.48,0),new V(9*s,9.71,0),new V(17*s,6.5,0),1.91,.81,NDeep,14);
            for(int i=0;i<3;i++){
                double x=s*(6.38+i*3.69);
                wing.Oval(x,.25+i*1.73,0,3.57,5.04-i,1.38,NDetail);
                wing.Rod(x-1.62*s,2.33+i*1.27,1.31,x,-4.71+i*2.21,1.1,.71,NLight);
            }
            f.Oval(3.6*s,4.19,0,2.07,3.54,1.76,NDeep);
        }
        f.Oval(0,-1.08,1,6.33,5.06,3.58,NDeep);
        for(int s=-1;s<=1;s+=2){
            f.Dot(s*2.72,-.33,4.21,1.08,NGold);
            f.Oval(s*1.39,-4.41,3.87,.81,1.55,.64,NGlow);
        }
    }
    static void PocketWatch(WearFrame f,double t){
        f=f.Move(0,-1,0);
        f.Oval(0,0,0,9.43,9.43,3.25,NGold);
        f.Oval(0,0,1.55,8.17,8.17,2.36,NDeep);
        f.Oval(0,0,2.48,7.28,7.28,2.23,NAccent);
        for(int i=0;i<12;i++)f.Turn(0,0,i*Ease.Tau/12).Dot(0,6.13,3.88,i%3==0?.86:.45,NDeep);
        f.Rod(-1,9,0,1,9,0,1.36,NLight);
        var hour=f.Turn(0,0,-.58-.03*t);
        var minute=f.Turn(0,0,1.12-.17*t);
        var second=f.Turn(0,0,-2.35-1.05*t);
        hour.Rod(0,0,4.66,0,3.91,4.24,.91,NDeep);
        minute.Rod(0,0,4.75,0,5.43,4.51,.73,NDeep);
        second.Rod(0,-1.15,5.42,0,5.44,5.07,.43,NSpot);
        f.Dot(0,0,5.52,.91,NSpot);
    }

    static void KnotOrnament(WearFrame f,double t){
        f=f.Turn(0,0,.064*Math.Sin(t*2));
        for(int i=0;i<4;i++){
            var petal=f.Turn(0,0,i*Ease.Tau/4);
            petal.Oval(0,4.34,.28,3.46,3.69,1.76,NDeep);
            petal.Oval(0,4.61,1.16,2.96,3.26,1.44,NLight);
            petal.Oval(0,4.62,2.02,1.37,1.94,.86,NBase);
            petal.Rod(-4.68,-.3,2.16,-.33,4.61,2.04,1.19,NBase);
            petal.Rod(-4.46,.22,2.84,-.42,4.39,2.84,.52,NGold);
        }
        f.Dot(0,0,3.08,3.61,NGold);
        f.Dot(0,0,4.34,2.82,NDetail);
        f.Dot(-.65,.83,6.79,.66,NGlow);
        for(int s=-1;s<=1;s+=2){
            var tassel=f.Move(s*2.36,-4.05,.21).Turn(0,0,s*(.37+.12*Math.Sin(t*2.54+s*.43)));
            tassel.Dot(0,-.85,0,1.58,NGold);
            tassel.Rod(0,-1.97,0,0,-4.14,0,.78,NBase);
            tassel.Dot(0,-4.08,0,1.19,NGold);
            tassel.Curve(new V(0,-4.48,0),new V(0,-6,0),new V(.61,-7.06-s*.81,0),.92,1.46,NBase,6);
        }
    }
    static void PearlShell(WearFrame f,double t){
        f=f.Move(0,-2.91,0);
        for(int i=-3;i<=3;i++){
            var rib=f.Turn(0,0,.383*i);
            rib.Oval(0,5.12,-.69,2.52,5.49,1.58,NDeep);
            rib.Oval(0,5.08,.19,2.33,5.33,1.94,i%2==0?NAccent:NSpot);
            rib.Oval(0,6.27,1.83,.65,3.44,.76,NGlow);
            rib.Dot(0,9,2.13,.72,NGold);
        }
        f.Oval(0,-1.39,.83,6.28,2.92,2.92,NDetail);
        f.Dot(0,1.76,3.04,4.73,NSpot);
        f.Dot(-.41,2.29,3.38,4.39,NGlow);
        f.Move(3.53,4.45,6.13).Turn(0,0,t).Star(1.34+.61*Math.Sin(t*3.1),NGold);
        f.Dot(-3.44,-.32,4.93,1.19,NLight);
        f.Dot(3.4,-1.11,4.32,.98,NAccent);
    }
    static void DragonWings(WearFrame f,double r,WearFrame piece,double t){
        for(int s=-1;s<=1;s+=2){
            var wing=f.Move(s*(r-2.44),-2.33,3.98).Turn(s*(.41+.11*Math.Sin(3*t)),0,s*(.28+.13*Math.Sin(3*t-.52)));
            for(int i=0;i<3;i++){
                var web=wing.Move(7*s,1.84,.61).Turn(0,0,s*(.36-.62*i));
                web.Oval(6.03*s,0,0,7.97-i*.83,4.76,1.53,NDeep);
                web.Oval(6.22*s,.12,.78,7.14-i*.74,4.17,1.39,i==0?NLight:NBase);
                web.Rod(.97*s,2,2.13,s*(12.14-i*.94),2.22,1.86,1.03,NDetail);
                web.Dot(s*(12.18-i*.92),2.22,1.86,.87,NGold);
            }
            wing.Rod(0,0,0,8.19*s,5.36,1.27,2.62,NDetail);
            wing.Curve(new V(7.5*s,5.36,1.27),new V(16.3*s,9.5,1.26),new V(22.56*s,5.64,.45),1.91,.42,NDeep,15);
            wing.Curve(new V(8.4*s,5.11,1.47),new V(6.3*s,8,1.59),new V(9.23*s,10.71,.35),1.76,.45,NGold,9);
            wing.Dot(7.98*s,4.95,2.56,1.91,NGold);
        }
        piece.Dot(0,-1,0,6.19,NDeep);
        piece.Dot(0,-.14,1.44,5.82,NLight);
        piece.Curve(new V(.53,.5,2),new V(-3,4.58,2),new V(1.66+1.31*Math.Sin(5*t),8,1.52),4.58,.36,NLight,12);
        piece.Oval(0,-1.51,4.72,3.93,4.78,3.49,NGold);
        piece.Oval(.48,-2.76,6.41,2.52,2.91,2.56,NGlow);
    }
    static void Sandglass(WearFrame f,double t){
        double cycle=Ease.Fraction(t*.22);
        var glass=f.Turn(0,0,Math.PI*Ease.Ramp(cycle,.84,1));
        double fill=Ease.Limit(cycle/.83);
        for(int s=-1;s<=1;s+=2){
            glass.Oval(0,7.19*s,0,7.41,1.49,5.62,NDeep);
            glass.Oval(0,7.93*s,.12,7.49,1.14,5.66,NGold);
            glass.Curve(new V(0,5.48*s,.11),new V(0,3.16*s,0),new V(0,.49*s,0),4.36,1.15,NBase,11);
            glass.Rod(6.07*s,6.72,0,6.07*s,-6.72,0,1,NDetail);
            glass.Dot(6.07*s,0,0,1.29,NGold);
            double sand=s>0?1-fill:fill;
            if(sand>.015){
                glass.Oval(0,(5.48-1.54*sand)*s,2.36,4.18*Math.Sqrt(sand),.14+2.07*sand,2.27,s>0?NAccent:NSpot);
                glass.Dot(0,(5.52-2.97*sand)*s,4.36,.72,NGlow);
            }
        }
        for(int i=0;i<3;i++){
            double y=4.13-8.26*Ease.Fraction(t*1.94+i/3.0);
            glass.Dot(.44*Math.Sin(2*t+i),y,4.18,.47+i*.085,NGlow);
        }
        glass.Move(5.86,4.22,1.95).Turn(0,0,t).Star(1.57,NGlow);
    }
    static void CandyMachine(WearFrame f,double t){
        f=f.Turn(.16,0,.062*Math.Sin(t*2.1));
        f.Oval(0,2.11,0,6.69,6.93,4.86,NDeep);
        f.Oval(0,2.31,1.04,6.19,6.52,4.18,NLight);

        for(int i=0;i<7;i++){
            double a=i*Ease.Tau/7;
            f.Dot(Math.Sin(a)*3.76,1.48+Math.Cos(a)*3.22+.19*Math.Sin(3*t+i),4,1.74,i==0||i==4?NAccent:i==1||i==6?NGold:i==2?NDetail:i==5?NSpot:NBase);
        }
        f.Dot(.09,1.39,4.63,1.96,NSpot);
        f.Oval(0,8,0,4.57,1.59,3.81,NBase);
        f.Dot(0,9.34,0,1.17,NGold);
        f.Oval(0,-4.73,.35,5.28,4.02,4.81,NBase);
        f.Oval(0,-7.76,0,6,1.31,4.96,NDeep);
        f.Dot(0,-4.94,4.23,2.37,NGold);
        f.Move(0,-4.94,6.23).Turn(0,0,-Ease.Tau*Ease.Ramp(Ease.Fraction(t*.36),.25,.72)).Rod(-1.68,0,0,1.68,0,0,.69,NGlow);
        f.Dot(-3.6,5.42,5.03,1.17,NGlow);
    }
    static void Lantern(WearFrame f,double t){
        f=f.Turn(0,0,.11*Math.Sin(t*2.42));
        double pulse=.54+.46*Math.Cos(t*3.13);
        f.Oval(0,-.63,.4,5.74,6.25,5.74,NDeep);
        f.Oval(0,-.63,1.3,5.4,6.12,5.4,NGold);
        f.Oval(0,-.73,3.67,3.61+1.14*pulse,4.3+.9*pulse,3.78,NGlow);
        for(int s=-1;s<=1;s+=2){
            f.Oval(0,s*6-.5,0,6.1,1.85,6.1,NDetail);
            f.Oval(0,s*6.35-.2,0,5.04,1.3,5.02,NBase);
            f.Rod(4.6*s,4.47,3.17,4.6*s,-5.35,3.17,.85,NDetail);
            var bug=f.Turn(2.13*t+s*1.57,0,0).Move(0,3+5*Math.Sin(t*2.12+s),8.91);
            bug.Dot(0,0,0,1.38,NAccent);bug.Dot(.19,.1,1,.88,NGlow);
        }
        var leaf=f.Move(1.6,7.8,1.37).Turn(.2,0,.64);
        leaf.Oval(0,0,0,4.57,1.8,2.13,NSpot);
        f.Dot(0,-8,0,1.62,NGold);
    }
    static void PaperBoat(WearFrame f,double t){
        var boat=f.Move(0,.15+.68*Math.Sin(2.61*t),1.65).Turn(.06,0,.126*Math.Cos(2.61*t));
        for(int s=-1;s<=1;s+=2){
            boat.Curve(new V(0,-3.77,0),new V(6.4*s,-3.47,.1),new V(11.16*s,2.32,.91),3.19,.35,s==1?NDeep:NBase,14);
            boat.Curve(new V(0,-2.21,1.16),new V(6*s,-2.22,1.37),new V(10.71*s,2.51,1.74),2.93,.27,s>0?NLight:NGlow,14);
            boat.Rod(0,-3,4,8.37*s,.66,2.89,.53,NBase);
        }
        boat.Rod(-1,-1.62,-1.13,-1,8.57,-.47,.73,NDeep);
        boat.Curve(new V(2.58,1,.04),new V(1.2,3.34,.07),new V(-.5,7.67,.19),3.33,.33,NGlow,9);
        boat.Rod(-1,8.44,-.6,-4.22,7.82,-.42,1.12,NSpot);
        f.Oval(0,-6.13,0,9.72,2.82,3.11,NBase);
        for(int i=0;i<4;i++){
            var wave=f.Move(-6.12+4.2*i,-5.28+1.21*Math.Sin(3*t+i),3.2);
            wave.Oval(0,0,0,2.66,1.28,1.38,NAccent);wave.Dot(.51,.48,.84,.88,NLight);
        }
    }
    static void GardenBell(WearFrame f,double t){
        f.Oval(0,-1.3,0,7.54,8.1,5.85,NDeep);
        f.Oval(0,-1.39,1.43,7.31,7.94,5.05,NLight);
        f.Oval(0,-6.81,1.82,8.1,2.57,4.92,NDetail);
        f.Oval(0,-6.11,2.56,8.07,.73,5.19,NGold);
        for(int s=-1;s<=1;s+=2){
            var branch=f.Move(.16,-4.12,5.94).Turn(0,0,s*(.83+.11*Math.Sin(t*2)));
            branch.Oval(0,3.16,0,1.58,3.65,1.26,s>0?NAccent:NBase);
            f.Curve(new V(6.38*s,-5.29,3.5),new V(9.11*s,2.31,3.71),new V(0,7.14,2.19),.63,.78,NGold,15);
        }
        f.Rod(0,-4.8,6.03,0,1.04,6.12,.72,NBase);
        var flower=f.Move(.1,1.83+.19*Math.Sin(t*2),6.51).Turn(0,0,.22*Math.Sin(t*1.4));
        for(int j=0;j<5;j++)flower.Turn(0,0,j*Ease.Tau/5).Oval(0,2.13,0,1.49,1.85,.88,NSpot);
        flower.Dot(0,0,.94,1.69,NGold);
        f.Dot(0,7.56,1.42,2.32,NGold);
        f.Move(4.98,3.7,5.67).Star(1.63+.52*Math.Sin(2.97*t),NGlow);
    }
}
#endif
