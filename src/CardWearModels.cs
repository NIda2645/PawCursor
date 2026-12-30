#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void CardNeckwear(V center,Axes collar,double r,double shrink,bool flank=false){
        double scale=Math.Min(shrink,r/17.6);
        bool side=flank||animal!=null&&animal.Guest==GroveKind.Shark;
        DressNeck(new WearFrame(this,center,collar,scale),r/scale,look.CardNeck,side);
    }

    void DressNeck(WearFrame f,double r,int style,bool flank=false){
        double t=WearTime;
        WearPalette(false,style,t);
        // The pendant hangs lower than the band, with its back on the
        // sternum. Keep the one attachment point intact as the pet lies down.
        V clasp=f.Point(0,-3.61,r+2.58);
        double nod=Math.Atan2(f.axes.up.Dot(body.nose),f.axes.up.Dot(body.up));
        Axes facing=f.axes.Turn(0,-.74*nod-.15,0);
        if(flank){
            // On a vertical band, pin the badge beside the fin and keep
            // the face upright in the swimmer's local frame.
            // Clip higher above the lobster claw, lower under the
            // hammerhead's broad eye lobe. Neither clip tracks the camera.
            double turn=tide==CardTide.Lobster?2.11:tide==CardTide.Hammerhead?.53:1.04;
            clasp=f.Turn(turn,0,0).Point(0,tide==CardTide.Hammerhead?-.31:2.47,r+1.97);
            facing=body.Turn(1.01,-.06,.04);
        }
        double clearance=(clasp.Dot(Axes.Camera.up)-p.offset.y)/f.scale;
        double size=f.scale*(.61+.39*Ease.Ramp(clearance,-.7,14));
        var jewel=new WearFrame(this,AboveFloor(clasp,10.3*size),facing,size);
        switch(style){
            case 1:WearSailor(f,r,jewel,t);break;
            case 2:WearSunflower(f,r,jewel);break;
            case 3:WearBuoy(f,r,jewel);break;
            case 4:WearPompoms(f,r,jewel,t);break;
            case 5:WearButterfly(f,r,jewel,t);break;
            case 6:WearCharm(f,r,jewel,t);break;
            case 7:WearGarland(f,r,jewel);break;
            case 8:WearWings(f,r,jewel,t);break;
            default:DressStoryNeck(f,r,jewel,style,t);break;
        }
    }

    // A hollow band also works in the wardrobe's isolated 3D view. Adjacent
    // oval segments overlap along the tangent, leaving the centre open.
    static void WearBand(WearFrame f,double r,double height,double tube,int dye){
        for(int i=0;i<24;i++){
            var link=f.Turn(i*Ease.Tau/24,0,0);
            link.Oval(0,0,r,r*.29,height,tube,dye);
        }
    }

    static void WearSailor(WearFrame f,double r,WearFrame knot,double t){
        WearBand(f,r-1.32,4.37,3.25,NBase);
        WearBand(f.Move(0,-1.84,0),r-.96,.95,3.17,NLight);
        for(int s=-1;s<=1;s+=2){
            var lapel=knot.Move(s*5.99,1.23,-2.12).Turn(s*.43,-.13,.48*s);
            lapel.Oval(0,0,0,9.28,4.4,2.46,NBase);
            lapel.Oval(0,-2.2,1.75,8.36,.89,.64,NLight);
            var silk=knot.Turn(0,.07,s*.45+.08*Math.Sin(t*3.72));
            silk.Oval(0,-6.27,.48,2.72,s==1?7.54:6.12,1.72,NAccent);
            silk.Oval(0,-4.63,1.62,.58,3.83,.69,NSpot);
        }
        knot.Oval(0,-.74,1,4.28,3.9,3.21,NDetail);
        knot.Oval(0,.36,1.6,3.81,3.26,3.06,NAccent);
        knot.Dot(-.89,1.4,4.26,1.07,NSpot);
    }

    static void WearSunflower(WearFrame f,double r,WearFrame flower){
        WearBand(f,r-1.1,2.96,2.31,NBase);
        for(int s=-1;s<=1;s+=2){
            var leaf=flower.Move(s*8.75,.76,-2.18).Turn(.5*s,0,.38*s);
            leaf.Oval(0,0,0,7.76,3.85,2.57,NBase);
            leaf.Oval(.48*s,.82,1.03,6.8,2.34,1.89,NLight);
            leaf.Oval(-.13*s,.04,2.93,4.8,.4,.44,NBase);
        }
        flower=flower.Move(0,-1.14,.5);
        for(int i=0;i<10;i++){
            var petal=flower.Turn(0,0,i*Ease.Tau/10);
            petal.Oval(0,6.29,0,2.71,4.38,2.06,i%2==0?NAccent:NGold);
        }
        flower.Oval(0,0,1,5.93,5.87,2.58,NSpot);
        flower.Oval(0,0,2.02,5,5,2.74,NDetail);
        for(int i=0;i<5;i++){
            var seed=flower.Turn(0,0,i*Ease.Tau/5);
            seed.Dot(0,2.95,4.1,.66,NSpot);
        }
        flower.Dot(-.89,1.21,4.65,.89,NGlow);
    }

    static void WearBuoy(WearFrame f,double r,WearFrame buckle){
        for(int i=0;i<32;i++){
            var block=f.Turn(i*Ease.Tau/32,0,0);
            int stripe=((i+2)/4)%2;
            block.Oval(0,0,r-.11,r*.28,5.27,5.95,stripe==0?NBase:NLight);
            if(i%8==4)block.Oval(0,0,r+.07,1.63,5.62,6.22,NDetail);
        }
        buckle=buckle.Move(0,2.88,3.47);
        buckle.Oval(0,0,.04,4.73,4.66,2.11,NDetail);
        buckle.Oval(0,0,.84,3.56,3.67,1.97,NAccent);
        buckle.Dot(-.93,1.11,2.59,1.2,NGlow);
        for(int s=-1;s<=1;s+=2){
            var line=buckle.Turn(.39*s,0,0);
            line.Curve(new V(3*s,.25,.44),new V(10*s,-6.8,.68),new V(16*s,-.27,-.14),1.12,1.12,NAccent,12);
        }
    }

    static void WearPompoms(WearFrame f,double r,WearFrame knot,double t){
        WearBand(f,r-1.54,5.59,4.62,NBase);
        for(int i=0;i<18;i++){
            var tuft=f.Turn(i*Ease.Tau/18,0,0);
            tuft.Oval(0,1.51,r-.03,5.41,5.09,4.21,NLight);
            tuft.Oval(0,2.01,r+1.02,3.57,4.52,3.9,NGlow);
        }
        for(int s=-1;s<=1;s+=2){
            var tie=knot.Move(0,1.23,2.08).Turn(0,0,s*(.43+.15*Math.Sin(3.4*t)));
            double d=s<0?7.88:11.68;
            tie.Rod(0,-.52,0,0,-d,1,1.37,NAccent);
            tie.Dot(0,-d,1.26,4.62,NLight);
            tie.Dot(0,-d,2.04,4.41,NGlow);
            tie.Dot(.74,-d+3.93,1.32,2.06,NSpot);
        }
        knot.Dot(0,1.51,2.72,4.18,NAccent);
        knot.Dot(-1.02,2.45,6.18,1.26,NSpot);
    }

    static void WearButterfly(WearFrame f,double r,WearFrame jewel,double t){
        WearBand(f,r-.73,2.93,2.28,NDeep);
        WearBand(f,r-.18,1.64,2.22,NBase);
        for(int s=-1;s<=1;s+=2){
            double wing=.14+.46*Math.Sin(t*3.3);
            var frame=jewel.Turn(-s*wing,0,0);
            var high=frame.Turn(0,0,s*.51);
            high.Oval(s*7.32,0,0,8.33,5.21,2.27,NDeep);
            high.Oval(s*7.15,.21,.73,7.19,4.35,1.94,NBase);
            high.Oval(s*7.48,-.09,1.33,5.19,2.93,1.68,NAccent);
            high.Rod(s*2.4,-.36,2.77,s*11,.98,2.56,.48,NGold);
            high.Dot(11.65*s,1.51,2.18,1.13,NGlow);
            var low=frame.Turn(0,0,-s*.69);
            low.Oval(6.44*s,0,0,6.42,4.88,2.46,NDeep);
            low.Oval(6.17*s,-.16,1,5.17,4.08,1.94,NLight);
            low.Oval(5.63*s,.42,1.94,3.42,2.29,1.38,NSpot);
            low.Dot(8.5*s,-.91,2.82,1.12,NGlow);
            jewel.Rod(0,3.24,1.91,2.75*s,6.08,2.6,.6,NDeep);
            jewel.Dot(2.88*s,6.31,2.6,1.07,NGold);
        }
        jewel.Oval(0,-.92,2.37,2.23,5.1,1.84,NGold);
        jewel.Dot(0,2.91,2.93,2.41,NDeep);
        jewel.Dot(-.58,3.42,4.78,.84,NGlow);
    }

    static void WearCharm(WearFrame f,double r,WearFrame clasp,double t){
        WearBand(f,r-.88,3.12,2.4,NBase);
        WearBand(f.Move(0,-1.21,0),r-.29,.87,2.27,NGold);
        clasp.Oval(0,2.15,0,3.14,4.06,2.62,NGold);
        var star=clasp.Turn(0,-.13,.21*Math.Sin(t*2.86)).Move(0,-5.48,1.49);
        for(int i=0;i<5;i++){
            var ray=star.Turn(0,0,Ease.Tau*i/5);
            ray.Curve(new V(0,2,0),new V(0,7.8,0),new V(0,10.57,0),4.91,1.13,NSpot,8);
            ray.Curve(new V(0,2.08,.86),new V(0,7.45,.91),new V(0,9.98,1.11),4.51,.96,NGold,8);
        }
        star.Oval(0,0,3.79,4.53,4.65,2.44,NDetail);
        star.Oval(0,0,4.54,3.5,3.54,2.23,NAccent);
        star.Dot(-1.04,1.34,6.27,.92+.39*Math.Sin(5.19*t),NGlow);
    }

    static void WearGarland(WearFrame f,double r,WearFrame clasp){
        WearBand(f,r-1.31,1.55,2.33,NDeep);
        for(int i=0;i<18;i++){
            var bead=f.Turn(i*Ease.Tau/18,0,0);
            int j=i%6;
            int paint=j==0?NBase:j==1?NLight:j==2?NGold:j==3?NAccent:j==4?NSpot:NDetail;
            double y=Math.Sin(i*Ease.Tau/3)*1.16;
            bead.Dot(0,y,r,4.23,paint);
            bead.Dot(-1.25,y+1.37,r+3.37,1.11,NGlow);
            if(i%6==3){
                var bud=bead.Move(0,-1,r+2.4);
                bud.Star(5.18,NGlow);
                bud.Dot(0,0,1.68,2.13,NGold);
            }
        }
        var flower=clasp.Move(0,.89,1.74);
        for(int i=0;i<6;i++){
            var petal=flower.Turn(0,0,i*Ease.Tau/6);
            petal.Oval(0,4.72,0,2.94,3.89,2.23,NGlow);
        }
        flower.Dot(0,0,1.61,3.92,NBase);
        flower.Dot(-.89,1,4.71,1.13,NGlow);
    }

    static void WearWings(WearFrame f,double r,WearFrame jewel,double t){
        WearBand(f,r-.98,4.25,3.45,NBase);
        WearBand(f.Move(0,-1.36,0),r-.37,1.04,3.49,NGold);
        for(int s=-1;s<=1;s+=2){
            // Hinge on the shoulder so the flight feathers remain visible
            // behind the cheek in profile and wrap the back on a turn.
            var wing=f.Move(s*(r-3.08),-.63,4.48).Turn(s*.52,0,s*(.21+.16*Math.Sin(t*2.76)));
            for(int i=0;i<4;i++){
                var vane=wing.Turn(0,0,s*(.54-.34*i));
                double length=10.29-i*.77;
                int ink=i==0?NGlow:i==1?NAccent:i==2?NSpot:NLight;
                vane.Oval(s*length,-i*1.27,0,length+1.42,3.56,2.5,NDetail);
                vane.Oval(s*length,-i*1.27,.69,length+1.29,3.04,2.56,ink);
                vane.Oval(s*(length+1.5),-i*1.27+.51,2.62,length*.82,.84,.89,NGlow);
            }
            wing.Dot(3.48*s,-.41,2.24,4.45,NLight);
            wing.Dot(4.32*s,.53,5.74,1.45,NGold);
            var sash=jewel.Turn(s*.45,0,s*.29);
            sash.Oval(8.67*s,0,-1.33,9.13,3.29,2.32,NDetail);
            sash.Oval(8.67*s,-.73,.13,9.07,1.69,1.54,NAccent);
        }
        var stone=jewel.Turn(0,0,.079*Math.Sin(t*2.7));
        stone.Oval(0,-.08,1.41,6.74,7.79,3.32,NGold);
        stone.Oval(0,-.08,2.32,5.36,6.57,3.08,NDeep);
        stone.Oval(0,.14,3.47,4.59,5.84,2.79,NAccent);
        stone.Oval(.5,-1.13,4.46,3.44,4.02,2.29,NDetail);
        stone.Dot(-1.38,1.96,5.93,1.53+.38*Math.Sin(4.39*t),NGlow);
        stone.Dot(.18,-7.85,1.63,2.51,NSpot);
    }
}
#endif
