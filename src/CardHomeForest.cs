#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeForestPose(double phase,double quiet){
        double a=homeAct,t=homeClock;
        double brace=homeWake*(1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.gesture));
        switch(home){
            case CardHome.Papillon:
                double flutter=a*Math.Sin(t*11.75);
                p.look.z+=.34*a;p.look.x+=.26*a;p.earL+=.23*flutter;
                p.earR-=.17*flutter;p.spreadL+=.27*a;p.spreadR+=.31*a;
                p.head.y+=1.56*a;p.smile+=.63*homeWake;
                homePant+=homeWake*.34+.18*a;break;
            case CardHome.Lynx:
                p.earR+=.35*quiet*Ease.Pulse(phase,.14,.082);
                p.earL+=.41*quiet*Ease.Pulse(phase,.24,.071);
                p.chest.y-=3.06*a;p.head+=new V(-2.83,-2.47,3.38)*a;
                p.look.x-=.63*a;p.gazeX-=.69*a;p.look.z+=.093*a;
                p.pupil+=.84*a;p.fr+=new V(-2.2,6.21,4.24)*a;break;
            case CardHome.Pony:
                double tap=quiet*(Ease.Pulse(phase,.173,.080)+.78*Ease.Pulse(phase,.318,.072));
                p.fl+=new V(1.36,10.21,5.34)*tap;
                p.fl.z+=3.69*a;p.curlFL+=.39*tap;p.chestTilt-=.15*tap;
                p.head+=new V(2.42,3.46*tap-1.76*a,1.26)*a;
                p.look.y-=.22*tap;p.look.x+=.42*a;p.spreadR+=.38*a;
                break;
            case CardHome.Bear:
                p.bl.x+=3.37*brace;p.br.x-=3.37*brace;
                p.fl.x+=3.04*brace;p.fr.x-=3.04*brace;
                double yawn=a*Ease.Window(phase,.115,.188,.282,.398);
                p.head.y+=3.64*yawn;p.look.y-=.23*yawn;p.open*=1-.98*yawn;
                p.look.z+=.21*a;p.chest.y+=2.36*a;
                p.fl=V.Mix(p.fl,p.head+new V(9.29,-11.85,22.38),a);
                p.wristL+=.63*a;homePant+=.98*yawn;
                break;
            case CardHome.Mole:
                p.hips.y+=2.02*brace;p.fl.x+=3.12*brace;p.fr.x-=3.12*brace;
                // The hamster's idle nibble would raise both digging hands
                // through the snout. Keep the explicit nibble shortcut.
                if(CardSeconds<0&&(CardState=="sit"||CardState=="idle")&&p.cradle.y>0){
                    double lift=brace*p.cradle.y;
                    for(int k=0;k<2;k++){
                        V paw=p.Foot(k);
                        paw.y=Math.Max(0,paw.y-28.91*lift);
                        paw.z-=8.2*lift;paw.x+=(k==0?1.69:-1.69)*lift;
                        p.Put(k,paw);
                    }
                }
                double shovel=.5-.5*Math.Cos(t*8.3);
                for(int j=0;j<2;j++){
                    int side=j==0?1:-1;
                    p.Put(j,p.Foot(j)+new V(side*(shovel*7.53-1.21),4.21+3.93*Math.Sin(t*8.3),10.21-5.06*shovel)*a);
                }
                p.chest.y-=3.68*a;p.head+=new V(0,-6.31+1.69*shovel,2.27)*a;
                p.look.y+=.32*a;p.open*=1-.73*shovel*a;break;
            case CardHome.Porcupine:
                p.head+=new V(2.2,-5.72,4.34)*a;p.look.x+=.32*a;
                p.chest.y-=4.11*a;p.hips.y+=4.27*a;
                p.spreadR+=.22*a;p.earL+=.23*a;p.look.z-=.25*a;
                break;
        }
    }

    void HomeForestTorso(){
        if(home==CardHome.Porcupine){ForestSpines();return;}
        if(home==CardHome.Pony){
            // A loose lock on each side follows the head and joins the
            // withers. The two sides have slightly different lengths.
            for(int i=0;i<=7;i++){
                double u=i/8.0;
                V at=V.Mix(chest,head,u)+body.Project(0,4.33,-13.69);
                var mane=new WearFrame(this,at,body,1);
                double wave=Math.Sin(5.1*homeClock-3*u)*homeWake;
                mane.Move(0,2.37,-1.82).Turn(0,-.32,.12*wave)
                    .Oval(0,0,0,5.41,7.31,5.39,HmPatch);
                for(int s=-1;s<=1;s+=2){
                    double len=10.6+1.3*Math.Sin(7.8*u)+1.79*s;
                    mane.Move(7.24*s,.66,-1.92).Turn(.32*s,-.28,s*(.71+.066*wave))
                        .Oval(0,0,0,4.97,len,5.29,(i%3==1||s>0)?HmBib:HmPatch);
                }
            }
            return;
        }
        if(home==CardHome.Bear){
            var hump=new WearFrame(this,V.Mix(hips,chest,.76),new Axes(bodyAcr,brow,bodyFwd),1);
            hump.Oval(0,9.06,0,16.19,13.24,21.42,HmCoat);
            for(int s=-1;s<=1;s+=2){
                var shoulder=hump.Move(s*13.42,4.61,.34).Turn(-.13*s,.06,.33*s);
                shoulder.Oval(0,0,0,7.56,12.46,11.31,HmCoat);
            }
            return;
        }
        if(home==CardHome.Papillon||home==CardHome.Lynx){
            bool dog=home==CardHome.Papillon;
            for(int j=-3;j<=3;j++){
                var ruff=new WearFrame(this,chest,body,1).Turn(j*.34,.08,j*.09);
                ruff.Move(0,.9,house.Chest-1.29).Turn(0,.17,.14*j)
                    .Oval(0,0,0,4.4,(dog?10.31:8.51)-Math.Abs(j)*.64,4.63,Math.Abs(j)<3?HmBib:HmSoft);
            }
        }
    }
    void HomeForestPaw(WearFrame foot,int i){
        bool front=i<2;
        if(home==CardHome.Pony){
            foot.Oval(0,3.51,-.36,5.78,5.74,6.79,HmBib);
            foot.Oval(0,.39,.48,5.93,4.26,7.34,HmMark);
            foot.Oval(0,-.55,.65,5.93,2.84,7.26,HmInk);
            return;
        }
        if(home==CardHome.Mole&&front){
            var hand=foot.Turn((i==0?1:-1)*(.51+.21*homeAct),0,0);
            hand.Oval(0,.22,1.31,8.48,3.91,7.12,HmPad);
            for(int j=-2;j<=2;j++){
                var finger=hand.Move(j*3.11,.16,4.61-.54*j*j).Turn(.13*j,0,0);
                finger.Oval(0,.21,1.74,2.29,2.96,4.1,HmBlush);
                finger.Oval(0,.44,4.93,1.26,1.43,3.48-.19*j*j,HmSpark);
            }
            return;
        }
        if(home==CardHome.Bear||home==CardHome.Lynx){
            bool bear=home==CardHome.Bear;
            double f=bear?8.42:7.16;
            int hue=bear?HmPatch:HmBib;
            foot.Oval(0,1.63,-.42,f,5.07,8.48,hue);
            for(int j=0;j<4;j++){
                double shift=(j-1.5)*f*.43;
                double tip=5.81-.048*shift*shift;
                foot.Oval(shift,.43,tip,2.92,3.63,3.72,hue);
                if(bear)foot.Oval(shift,.83,tip+2.75,1.18,1.42,2.07,HmBib);
            }
            if(bear&&legSole[i]>.13){
                foot.Oval(0,-3.39,-.26,4.94,1.16,3.8,HmMark);
                for(int j=0;j<4;j++)foot.Oval((j-1.5)*3.46,-2.95,4.57,1.35,1.38,1.65,HmMark);
            }
        }
    }
}
#endif
