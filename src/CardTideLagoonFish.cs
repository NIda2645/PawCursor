#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideSunfish(){
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head+face.Project(0,-5.14,2.81);
        tideBand=face.Turn(0,-1.53,0).Turn(-1.17,0,0);
        tideRadius=21.72;
        double motion=(.38+.62*tideSwim)*tideWake;
        double sweep=Math.Sin(tideWave);
        for(int s=-1;s<=1;s+=2){
            // The opposing dorsal and anal paddles scull on a common beat.
            V root=head+face.Project(0,s*14.74,-10.72);
            V reach=face.Project(14.85*sweep*motion,s*(28.64-3.06*Math.Abs(sweep)*motion),-9.56-1.32*Math.Cos(tideWave));
            TideBlade(root,reach,face.nose,6.37,3.57,TQuill,TMark);
            V fin=head+face.Project(12.32*s,-1.64,1.81);
            V tip=fin+face.Project(s*(10.38+2.91*sweep),3.86*Math.Cos(tideWave),-9.6);
            TideRibbon(fin,tip,face.up,5.36,2.29,TFoot);
        }
        // A short, scalloped clavus in place of a conventional fish tail.
        for(int j=-4;j<=4;j++){
            double f=j/4.0;
            V q=head+face.Project(1.72*sweep*motion,16.87*f,-23.48+7.89*f*f);
            TideOval(q,face,new V(4.91,5.18,6.17),j%2==0?TQuill:TFoot);
        }
        V lips=head+face.Project(0,-3.37,26.39);
        TideOval(lips,face,new V(4.73,4.11,2.32),TLight);
        TideOval(lips+face.nose*2.22,face,new V(2.23,2.11+1.34*p.mouth,.94),TMark);
    }
    void TideHammer(){
        double motion=(.39+.61*tideSwim)*tideWake;
        double stroke=motion*Math.Sin(tideWave-.89);
        V z=(head-hips).Unit(body.nose);
        V x=body.side.Reject(z).Unit(body.side);
        Axes frame=new Axes(x,x.Cross(z),z);
        TideRib(V.Mix(hips,chest,.52),frame,13.74,12.76,25.16);
        TideOval(head,face,tideCrown,TSkull);
        tideBand=frame.Turn(0,-1.48,0).Turn(-1.36,0,0);
        tideNeck=V.Mix(chest,head,.41);tideRadius=15.57;
        V dorsal=tideMass+frame.Project(0,8.61,-1.36);
        TideBlade(dorsal,frame.Project(0,22.77,-11.46),frame.nose,8.27,3.72,TQuill,TMark);
        for(int s=-1;s<=1;s+=2){
            V knob=head+face.Project(26.28*s,1.27,5.67);
            TideOval(head+face.Project(17.72*s,1.27,4.53),face,new V(16.13,6.78,9.47),TFur);
            TideOval(knob,face,new V(9.31,8.73,11.24),TFur);
            TideOval(knob-face.up*3.67,face,new V(8.73,5.62,10.61),TBib);
            TideOrb(knob+face.Project(s*2.41,1.21,7.67),face.Turn(s*.56,-.087,0),5.74,TMark);
            V joint=chest+frame.Project(s*8.53,-3.82,-2.13);
            V end=frame.Project(s*24.94,-7.41+stroke*3.12,-13.51);
            TideBlade(joint,end,frame.nose,6.41,2.87,TQuill,TMark);
            V root=hips+frame.Project(s*3.18,-3.84,-9.14);
            TideRibbon(root,root+frame.Project(s*9.38,-4.16,-10.43),frame.nose,4.22,2.13,TFoot);
        }
        V chin=head+face.Project(0,-4.36,12.63);
        TideOval(chin,face,new V(9.84,2.11+1.38*p.mouth,2.49),TMark);
        for(int i=-2;i<=2;i++){
            V q=chin+face.Project(i*2.86,1.23,2.01-.16*i*i);
            TideTube(q,q-face.up*.84,q-face.up*2.16,1.13,.39,TWhite,3);
        }
        V stem=hips-frame.nose*4.26;
        V endTail=stem+frame.Project(14.82*stroke,1.12,-24.71);
        V bend=V.Mix(stem,endTail,.43)+frame.side*(9.41*motion*Math.Sin(tideWave+.87));
        TideTube(stem,bend,endTail,10.32,3.71,TFur,15);
        var fluke=frame.Turn(-.73*stroke,0,-.16*stroke);
        TideBlade(endTail,fluke.Project(0,19.63,-14.27),fluke.nose,4.12,2.68,TQuill,TMark);
        TideBlade(endTail,fluke.Project(0,-12.31,-9.78),fluke.nose,3.84,2.53,TQuill,TMark);
    }
    void TideManatee(){
        double motion=(.54+.46*tideSwim)*tideWake;
        double sweep=Math.Cos(tideWave-1.26)*motion;
        V z=(head-hips).Unit(body.nose);
        V x=body.side.Reject(z).Unit(body.side);
        Axes frame=new Axes(x,x.Cross(z),z);
        TideRib(V.Mix(hips,chest,.32),frame,20.21,18.94,28.16);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=V.Mix(chest,head,.31);tideRadius=18.41;
        tideBand=frame.Turn(0,-1.32,0).Turn(-1.24,0,0);
        V root=hips-frame.nose*3.17;
        V tail=root+frame.Project(2.64*sweep,12.37*sweep,-23.44);
        V mid=V.Mix(root,tail,.51)+frame.up*(5.36*motion*Math.Cos(tideWave+.33));
        TideTube(root,mid,tail,15.71,7.53,TFur,12);
        Axes paddle=frame.Turn(0,-.64*Math.Sin(tideWave-1.34)*motion,.14*sweep);
        TideOval(tail-paddle.nose*10.43,paddle,new V(16.13,4.42,16.45),TQuill);
        TideOval(tail-paddle.nose*8.72,paddle,new V(14.64,4.78,16.07),TFoot);
        double rub=Ease.Window(Ease.Fraction(beat*.216),.25,.39,.57,.73)*tideWake*(1-tideSwim);
        V muzzle=head+face.Project(0,-6.12,14.28);
        TideOval(muzzle-face.up*4.73,face,new V(9.33,5.11,5.42),TBib);
        TideOval(muzzle-face.up*(3.54+.74*p.mouth),face,new V(8.31,2.59,6.8),TMark);
        for(int s=-1;s<=1;s+=2){
            V joint=chest+frame.Project(s*16.67,-4.28,.61);
            V idle=joint+frame.Project(s*8.26,-10.72+5.46*sweep,-12.21);
            V pat=head+face.Project(s*15.46,-5.83+2.26*Math.Sin(beat*13.72),10.14);
            V hand=V.Mix(idle,pat,rub);
            V hinge=(hand+joint)*.5+frame.side*(9.68*s*rub);
            TideTube(joint,hinge,hand,5.11,4.58,TFoot,9);
            TideRibbon(V.Mix(joint,hand,.36),hand+frame.nose*(-4.23+8.68*rub),frame.nose,7.93,4.69,TFoot);
            V pad=muzzle+face.side*(s*4.68);
            TideOval(pad,face,new V(8.24,6.73,7.41),TBill);
            V nostril=pad+face.Project(-1.29*s,3.86,5.83);
            TideOval(nostril,face,new V(1.92,1.57,1.48),TMark);
            for(int j=0;j<3;j++){
                V bump=pad+face.Project(s*(1.42+1.94*j),-1.62+.69*(j%2),7.49-.39*j);
                Round(bump,.69,TMark);
                Line3(bump,bump+face.Project(s*2.03,-1.46,1.18),.44,TBib);
            }
        }
    }
}
#endif
