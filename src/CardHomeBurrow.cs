#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeWildFace(WearFrame f){
        if(home==CardHome.Wolf){HomeArcticFace(f);return;}
        if(home==CardHome.SnowLeopard){HomeFelineFace(f);return;}
        if(home==CardHome.BatFox){HomeWideEars(f);return;}
        bool badger=home==CardHome.Badger,round=home==CardHome.Wombat;
        for(int s=-1;s<=1;s+=2){
            double flop=s>0?p.earL:p.earR;
            var ear=f.Move(s*(HomeCap?15.78:14.71),9.71,-1.28).Turn(.36*s,-.23-.74*flop,-s*.53);
            double h=round?6.27:badger?5.33:4.31;
            ear.Oval(0,3,0,h+.76,h+.77,4.05,badger?HmBib:HmCoat);
            ear.Oval(0,3,1.17,h,h,3.92,round?HmPatch:HmMark);
            ear.Oval(0,3.16,4.06,h*.71,h*.76,1.48,round?HmEar:badger?HmMark:HmPatch);
            if(round){
                f.Oval(s*13.69,-4.19,4.14,8.23,9.18,9.19,HmCoat);
                f.Oval(s*10.69,6.79,12.34,4.02,1.91,1.31,HmSoft);
            }
            if(!round&&!badger)f.Oval(s*11.41,-5.71,9.47,7.33,6.14,5.47,HmSoft);
        }
        HomeEyes(f,round?11.39:10.34,round?1.78:1.32,round?13.98:14.47,
            round?3.79:badger?4.17:4.14,.46);
        if(badger){
            var bridge=f.Move(0,-3.33,13.54).Turn(0,.14,0);
            bridge.Curve(new V(),new V(0,1.11,8.75),new V(0,-.5,13.87),8.31,4.71,HmBib,10);
            for(int s=-1;s<=1;s+=2){
                bridge.Curve(new V(s*6.42,1.03,1.4),new V(s*4.19,.16,10.38),
                    new V(s*1.67,-.11,15.36),2.51,1.06,HmMark,12);
            }
            HomeNose(bridge.Move(0,.21,17.88),1.23,false);
            HomeSmile(bridge.Move(0,-3.11,16.97),2.87,homePant);
            return;
        }
        if(round){
            var snout=f.Move(0,-3.86,16.27).Turn(0,.061,0);
            snout.Oval(0,-1.18,0,10.41,7.17,5.41,HmSoft);
            snout.Oval(0,1.27,3.9,6.84,4.96,3.54,HmMark);
            snout.Oval(0,1.31,4.93,6.36,3.88,3.18,HmInk);
            snout.Oval(-1.32,3.27,7.31,3.11,.84,.64,HmGlint);
            HomeSmile(snout.Move(0,-4.36,5.08),3.46,.04);
            return;
        }
        for(int s=-1;s<=1;s+=2){
            f.Oval(4.11*s,-5.21,15.37,6.18,5.08,5.71,HmBib);
            f.Dot(6.38*s,-4.24,20.01,.61,HmPatch);
            f.Dot(5.61*s,-6.01,20.53,.52,HmPatch);
        }
        HomeNose(f.Move(0,-2.74,20.94),1.03,false);
        HomeSmile(f.Move(0,-7.12,20.44),4.74,p.mouth);
        for(int s=-1;s<=1;s+=2)f.Oval(s*1.38,-8.58,21.44,1.27,2.21,1.12,HmSpark);
    }

    void HomeWideEars(WearFrame f){
        for(int s=-1;s<=1;s+=2){
            double tilt=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            double turn=(.34+.38*homeAct*(s>0?1:-1))*s;
            var ear=f.Move(s*(HomeCap?14.98:12.96),9.64,-1.25).Turn(turn,-.11-.69*tilt,-s*(.47+.43*spread));
            double h=24.92*(1-.53*p.tuck);
            CupBasis(ear,s,h);
            for(int j=0;j<=13;j++){
                double u=j/13.0;
                double w=7.51+4.36*Math.Sin(u*Math.PI)-4.46*u*u;
                ear.Oval(0,h*u,0,w,4.47-1.36*u,4.88-2.23*u,HmRim);
                if(j<13)ear.Oval(0,h*u,1.47,w*.83,3.88-1.48*u,4.37-2.16*u,HmCream);
                if(j>1&&j<12)ear.Oval(.19*s,h*u,4.17-1.47*u,w*.65,3.18-1.09*u,2.42-.87*u,HmRose);
            }
            ear.Oval(-.31*s,4.37,5.74,5.71,4.74,3.19,HmBib);
            ear.Oval(2.23*s,7.14,6.31,2.69,4.71,1.51,HmBib);
            f.Move(s*15.67,-4.87,5.66).Turn(.24*s,.27,.66*s)
                .Oval(0,0,0,4.29,7.74,6.93,HmBib);
        }
        HomeEyes(f,9.86,1.31,14.68,5.52,.47);
        var nose=f.Move(0,-3.81,15.17);
        nose.Oval(0,-1.12,1.63,6.68,5.21,6.71,HmBib);
        nose.Oval(0,.81,2.94,3.33,2.68,6.03,HmMark);
        HomeNose(nose.Move(0,.29,8.93),1.04,false);
        HomeSmile(nose.Move(0,-3.14,8.22),2.96,homePant);
    }
}
#endif
