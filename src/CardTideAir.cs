#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideHover(){
        double lift=tideWake*(1-.88*tideDraw);
        double hover=lift*(1-tideFlight);
        p.offset.y+=hover*(12.45+2.38*Math.Sin(beat*4.72));
        p.ground*=1-lift;
        p.hips.y-=4.18;p.chest.y-=3.36;
        p.head.y-=7.36;
        p.head.z+=3.66*lift;
        p.head.x+=2.33*Math.Sin(beat*2.19)*hover;
        p.look.y+=.16*hover*Math.Cos(beat*2.17);
        p.look.x+=.16*hover*Math.Sin(beat*3.62);
        tideFlight=Ease.Limit(tideFlight+hover);
    }
    void TideFork(){
        bool swallow=tide==CardTide.Swallow;
        double split=swallow?.32+.19*tideFlight+.053*Math.Sin(beat*3.7):.21;
        double bend=.17*tideFlight+.07*Math.Cos(beat*4.62);
        for(int s=-1;s<=1;s+=2){
            V root=hips+body.side*(s*2.64)-body.nose*4.43;
            for(int i=0;i<3;i++){
                var frame=body.Turn(-s*(split-.079*i),bend-.11*i,0);
                double length=swallow?39.6-i*8.64:22.4-i*3.83;
                V tip=TideLift(root-frame.nose*length,2.14);
                TideRibbon(root,tip,body.side,i==0?2.82:3.52,1.86,i==0?TQuill:TShade);
                if(i==1)TideRibbon(V.Mix(root,tip,.66),V.Mix(root,tip,.81),body.side,2.3,2.12,TBib);
            }
        }
    }
    void TideArrow(int wing){
        int s=1-2*wing;
        bool hum=tide==CardTide.Hummer;
        V side=body.side*s;
        V arm=chest+side*(tideRibs.x*.71);
        V tip=paws[wing];
        double swoop=tideFlight;
        if(hum){
            double stroke=beat*33.67;
            double lift=.88*Math.Sin(stroke);
            double sweep=.85*Math.Cos(stroke);
            V aim=arm+body.Project(s*(29.37+7.11*Math.Cos(lift)),-1.47+26.53*lift,-12.58+19.8*sweep);
            tip=V.Mix(tip,aim,swoop*(1-tideDraw));
        }else{
            double drift=.64+.36*Math.Cos(beat*2.13);
            double reach=swoop*Ease.Ramp((tip-chest).Dot(side),21,31);
            tip+=side*16.17*reach;
            tip+=body.up*(drift*reach*(4.73-.79*(tip-arm).Dot(body.up)));
        }
        V fold=hips+side*(tideRibs.x+.84)-body.nose*(hum?8.45:23.26);
        V wrist=V.Mix(fold,tip,swoop);
        V flex=V.Mix(arm,wrist,.64)+side*(6.14-3.73*swoop)+body.nose*(1.49+8.24*swoop);
        V edge=V.Mix(body.up,body.nose*(-1),swoop).Unit(body.up);
        V axis=(wrist-flex).Unit(side);
        TideRibbon(arm,flex,edge,hum?6.92:8.7,4.79,TFur);
        for(int i=0;i<5;i++){
            double u=i*.25;
            V end=V.Mix(wrist,flex,u*u*.42)+axis*(11.4*swoop*(1-u))+
                edge*((u-.43)*(7.53+8.35*swoop));
            int dye=hum?(i<2?TQuill:i%2==0?TSky:TIce):i==1?TShade:TQuill;
            TideRibbon(V.Mix(arm,flex,.48+u*.31),TideLift(end,2.6),edge,3.24,1.96,dye);
        }
        TideRibbon(arm,V.Mix(flex,wrist,.31),edge,6.72,4.18,TShade);
    }
    void TideBill(){
        if(tide==CardTide.Pelican){
            double swallow=Ease.Pulse(Ease.Fraction(beat*.24),.39,.21)*tideWake;
            double gap=swallow*.38+Ease.Limit(p.mouth)*.62;
            double reach=31.83;
            for(int i=0;i<=22;i++){
                double u=i/22.0;
                double z=14.28+reach*u;
                double y=-3.25-u*(2.41+gap*3.12);
                double width=7.46-4.52*u;
                double depth=1.14+(5.27+5.74*swallow)*Math.Sin(Math.PI*u);
                TideOval(head+face.Project(0,y-depth*.65-1.54-gap*2.67*u,z),face,
                    new V(width,depth,2.53),i>18?TCoral:TOrange);
                TideOval(head+face.Project(0,y-1.12,z),face,new V(width+.53,.67,2.13),TPlum);
                TideOval(head+face.Project(0,y+.66,z),face,new V(width+.21,2.42-.98*u,2.19),TBill);
            }
            V tip=head+face.Project(0,-6.5-gap*3.12,46.69);
            Round(tip,2.45,TCoral);
            if(p.stretch>.06)TideUnderbill(tip);
            return;
        }
        bool hum=tide==CardTide.Hummer;
        double length=hum?26.54:8.44;
        V a=head+face.Project(0,-2.4,tideCrown.z-2.27);
        V b=a+face.Project(0,hum?-1.58:0,length);
        if(p.stretch>.06)TideUnderbill(b);
        TideTube(a,V.Mix(a,b,.53)+face.up*.63,b,hum?2.53:4.43,1.03,TBill,hum?18:7);
        if(p.mouth>.08)TideTube(a,V.Mix(a,b,.43)-face.up*2,b-face.up*(p.mouth*4),1.85,.79,TJet,15);
    }
    void TideDragonfly(){
        V joint=V.Mix(hips,chest,.67);
        TideRib(joint,body,10.45,9.91,17.8);
        TideOval(head,face,tideCrown,TSkull);
        // The compound eyes project beyond the small thorax. Slide the
        // clasp beneath the jaw and keep the loop around the shoulder.
        tideNeck=head-face.Project(0,7.67,5.31);
        tideBand=face.Turn(0,.13,0);tideRadius=13.84;
        double flight=.11+.89*Ease.Limit(p.cradle.z+.57*tideWake);
        V tail=joint-body.nose*11.4;
        for(int i=0;i<17;i++){
            double u=i/16.0;
            V q=tail+body.Project(4.72*u*u*Math.Sin(beat*2.12),
                6.32*u*Math.Sin(beat*2.73-u*2.1)+2.47,-41.84*u);
            TideOval(q,body,new V(4.34-2.21*u,4.34-1.81*u,3.23),i%2==0?TFur:TMark);
        }
        for(int s=-1;s<=1;s+=2){
            V eye=head+face.Project(s*8.42,2.3,5.89);
            TideOrb(eye,face.Turn(s*.18,-.1,0),8.64,TTeal);
            for(int j=0;j<3;j++){
                V root=joint+body.Project(6.38*s,-4.27,7-6.7*j);
                V toe=TideLift(V.Mix(paws[(s>0?0:1)+(j==2?2:0)],root+
                    body.Project(s*5.92,-8.81,1.62-j*4.12),flight*(1-tideDraw)),1.16);
                V knee=(root+toe)*.5+body.Project(5.23*s,1.84,0);
                Line3(root,knee,1.26,TFoot);Line3(knee,toe,1.11,TFoot);
            }
            for(int j=0;j<2;j++){
                double a=beat*24.6+2.34*j;
                double pitch=(.16+.49*Math.Sin(a))*flight;
                V start=joint+body.Project(5.4*s,6.38,4.91-10.14*j);
                V span=body.Project(s*46.12*Math.Cos(pitch),46.12*Math.Sin(pitch),j==0?12.79:-17.24);
                V tip=start+span;
                V chord=body.Project(0,Math.Sin(a+.64)*.46,1);
                TideRibbon(start,tip,chord,7.37,1.52,j==0?TFoam:TIce);
                TideRibbon(start+chord*1.67,tip+chord*1.32,chord,1.19,1.66,TQuill);
                for(int k=0;k<4;k++){
                    V vein=start+span*(.32+.141*k);
                    Line3(vein+chord*4.04,vein+span*.14-chord*4.17,.81,TSky);
                }
                V spot=start+span*.83+chord*2.33;
                TideRibbon(spot,spot+span*.086,chord,1.88,1.71,TMark);
            }
        }
        TideSmile(11.24,-3.11,4.26,TDark);
    }
}
#endif
