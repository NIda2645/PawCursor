#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeNeighborPose(double phase,double quiet){
        double a=homeAct,t=homeClock;
        switch(home){
            case CardHome.Husky:
                // A long, rounded howl, followed by a little answering yip.
                double song=.83*a+.55*quiet*Ease.Pulse(phase,.404,.057);
                p.look.y-=.58*song;p.head.y+=4.32*song;p.chest.y+=1.38*song;
                p.happy+=.73*song;p.spreadL+=.24*song;p.spreadR+=.24*song;
                homePant+=.44*homeWake*(1-a);p.mouth+=.62*song;
                break;
            case CardHome.Spitz:
                double hop=a*(.5-.5*Math.Cos(t*9.6));
                p.fl.y+=4.82*hop;p.fr.y+=4.82*hop;p.chest.y+=4.26*hop;
                p.head+=new V(.79*Math.Sin(t*4.8)*a,3.46*hop,2.2*a);
                p.look.z+=.21*a;p.smile+=.63*homeWake;
                homePant+=.51*homeWake+.24*hop;
                break;
            case CardHome.Labrador:
                p.head+=new V(.91*Math.Sin(t*6.4),-12.36,9.14)*a;
                p.chest.y-=10.6*a;p.hips.y+=4.31*a;
                p.fl+=new V(3.9,0,9.12)*a;p.fr+=new V(-3.9,0,9.12)*a;
                p.look.y-=.18*a;p.gazeY-=.38*a;
                homePant+=.43*homeWake+.24*a;
                break;
            case CardHome.Bichon:
                p.look.z+=.35*a;p.gazeX+=.24*a;
                p.fr+=new V(-4.22+3.2*Math.Sin(10.67*t),13.2,6.14)*a;
                p.wristR+=.64*a;p.smile+=.58*a;homePant+=.39*homeWake;
                break;
            case CardHome.Persian:
                p.open*=1-.99*a*Ease.Pulse(phase,.237,.096);p.head.y-=6.23*a;
                p.look.y+=.31*a;p.look.z-=.09*a;
                p.earL+=.14*a;p.earR+=.23*a;
                break;
            case CardHome.Bengal:
                p.chest.y-=6.9*a;p.head+=new V(0,-9.56,6.4)*a;
                p.hips.y+=3.1*a;p.hipTilt+=.086*Math.Sin(t*10.84)*a;
                p.earR+=.19*a;p.spreadL+=.23*a;p.pupil+=.63*a;
                break;
            case CardHome.BatFox:
                p.look.z-=.21*a;p.look.x+=.31*a;p.look.y+=.36*a;
                p.earL+=.4*a;p.earR+=.43*quiet*Ease.Pulse(phase,.32,.13);
                p.spreadR+=.32*a;p.gazeY+=.48*a;
                break;
            case CardHome.Wombat:
                double dig=t*10.7;
                // The shoulder line sits wider than the base joints. Widen
                // the stance only while the controller is not aiming a paw.
                double brace=homeWake*(1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.gesture));
                p.hips.y+=3.68*brace;p.chest.y+=2.49*brace;
                p.bl.x+=3.45*brace;p.br.x-=3.45*brace;
                p.fl.x+=2.96*brace;p.fr.x-=2.96*brace;
                for(int k=0;k<2;k++){
                    double sign=k==0?1:-1;
                    p.Put(k,p.Foot(k)+new V(1.8*sign,5.21*(1+sign*Math.Sin(dig)),7.61*Math.Cos(dig)*sign+1.8)*a);
                }
                p.head.y-=5.6*a;p.head.x+=1.42*Math.Sin(dig)*a;p.look.y+=.39*a;
                break;
            case CardHome.Marmot:
                p.hips.y+=2.34*homeWake;
                p.bl.x+=3.21*homeWake;p.br.x-=3.21*homeWake;
                p.chest.y+=6.91*a;p.head.y+=6.86*a;p.look.y-=.17*a;
                p.look.x+=.51*Math.Sin(t*3.49)*a;
                p.mouth+=.59*a;p.gazeX+=.22*a;
                break;
            case CardHome.Badger:
                p.head+=new V(6.2*Math.Sin(t*4.41),-10.41,6.42)*a;
                p.chest.y-=4.42*a;p.look.x+=.29*Math.Sin(t*4.41)*a;
                p.look.y+=.32*a;p.earR+=.34*a;
                break;
            case CardHome.SnowLeopard:
                double s=HomeTailSide;
                p.look.x+=.61*s*a;p.look.z-=.36*s*a;p.gazeX+=.74*s*a;
                p.head+=new V(s*2.3,-2.41,1.63)*a;
                p.spreadL+=.37*a;p.spreadR+=.37*a;
                break;
            case CardHome.Wolf:
                p.earR+=.41*a;p.earL+=.29*quiet*Ease.Pulse(phase,.36,.09);
                p.look.y-=.25*a;p.look.x-=.68*a;p.gazeX-=.57*a;
                p.head.y+=3.17*a;p.chest.y+=1.52*a;
                homePant+=.16*homeWake;
                break;
        }
    }

    void HomeNeighborTorso(){
        if(home==CardHome.Spitz || home==CardHome.Persian){
            bool cat=home==CardHome.Persian;
            for(int i=0;i<15;i++){
                double phi=i*Ease.Tau/15;
                var ruff=new WearFrame(this,chest,body.Turn(phi,.08,.14*Math.Sin(phi)),1);
                double puff=1.3*Math.Cos(phi*4.16)+homeAct*.89;
                double len=(cat?13.46:9.21)+puff;
                int hue=cat?HmBib:i%3==0?HmPatch:HmBib;
                ruff.Move(0,.7,house.Chest-1.67).Turn(0,.08-.14*Math.Cos(phi),.49*Math.Sin(phi*3))
                    .Oval(0,0,0,5.44,len,4.01+puff*.35,hue);
                if(!cat)ruff.Oval(0,6.43,house.Chest-1.35,6.01,6.28+puff*.39,5.05,HmPatch);
            }
        }
        if(home==CardHome.Bichon || home==CardHome.Persian){
            bool cotton=home==CardHome.Bichon;
            for(int j=0;j<=4;j++){
                var row=new WearFrame(this,V.Mix(hips,chest,j*.25),new Axes(bodyAcr,brow,bodyFwd),1);
                for(int s=-1;s<=1;s+=2){
                    if(cotton){
                        row.Oval(12.19*s,3.24+.82*Math.Sin(j*2.1+s),0,5.48,6.78,8.82,HmCoat);
                        row.Oval(7.71*s,10.64+.46*Math.Cos(j*2.17),0,6.38,5.93,9.19,HmCoat);
                    }else row.Move(14.51*s,.81,0).Turn(0,.32,.21*s)
                        .Oval(0,0,0,4.72,11.38+1.5*(j%2),6.92,j==4?HmBib:HmCoat);
                }
                if(cotton)row.Oval(0,13.54,-.63,7.84,5.28+.37*(j%2),9.93,HmCoat);
            }
        }
        if(home==CardHome.Wolf || home==CardHome.Husky){
            bool wolf=home==CardHome.Wolf;
            for(int s=-1;s<=1;s+=2)for(int j=0;j<4;j++){
                double bristle=wolf?2.4*homeAct*Math.Sin(homeClock*8.6-j):0;
                var mane=new WearFrame(this,chest,body,1).Turn(s*(.23+j*.38),0,.05*s);
                mane.Move(0,2.71,house.Chest-1.68).Turn(0,.19,-s*(.45+.026*bristle))
                    .Oval(0,0,0,5.5,(wolf?12.14:8.43)+bristle,4.29,j<2?HmBib:wolf?HmShade:HmSoft);
            }
        }
    }
    void HomeNeighborPaw(WearFrame foot,int i){
        if(home==CardHome.Marmot&&i<2){
            for(int j=-1;j<=1;j++)foot.Oval(j*2.26,.38,4.8,1.85,2.43,2.91,HmPatch);
        }
        if(home==CardHome.Wombat || home==CardHome.Badger){
            bool dig=home==CardHome.Wombat;
            double len=dig?2.48:i<2?4.31:2.8;
            for(int j=-1;j<=1;j++){
                foot.Oval(j*2.69,.38,3.8,2.31,3.11,3.72,HmMark);
                foot.Move(j*2.69,-.11,6.02).Turn(.091*j,.21,0)
                    .Oval(0,0,0,1.08,1.11,len-.41*j*j,dig?HmPatch:HmBib);
            }
        }
        if(home==CardHome.Bichon){
            foot.Oval(0,3.18,-1.52,6.41,6.76,6.17,HmCoat);
            for(int j=-1;j<=1;j++)foot.Dot(j*3.43,4.28,3.37,3.37,HmBib);
        }
        if(home==CardHome.SnowLeopard || home==CardHome.Persian || home==CardHome.Labrador){
            int hue=home==CardHome.Persian?HmPatch:home==CardHome.Labrador?HmCoat:HmBib;
            if(look.CardCoat==28)hue=HmBib;
            foot.Oval(0,1.42,-1.42,6.89,5.32,7.23,hue);
            for(int j=-1;j<=1;j++)foot.Oval(j*3.41,0,4.4,2.82,3.26,3.44,hue);
        }
    }
}
#endif
