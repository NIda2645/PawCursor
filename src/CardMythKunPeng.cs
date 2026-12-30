#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The fin rays remain attached to the same wrist as they fan out.
    // Gold primary feathers cover each ray from its base to its tip.
    void RocWing(int s,double fly,double wave)
    {
        V shoulder=V.Mix(chest,hips,.19)+body.Project(16.61*s,2.1,-1.32);
        double beat=Math.Sin(8.26*cubTime-.42)*cubWake;
        double working=Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch);
        V wrist=shoulder+body.Project(s*(13.16+9.46*fly),
            -.62+5.21*wave+fly*(13.12+11*beat),-5.16);
        wrist=V.Mix(wrist,paws[s>0?0:1],working);
        wrist=V.Mix(wrist,Place(new V(11.37*s,10.51,45.63)),p.stretch);
        Axes feather=body.Turn(-.18*s,.48-.23*fly,0);
        double stretch=1-.47*p.tuck-.29*working;
        for(int i=0;i<6;i++){
            double v=i*.2;
            double bloom=Ease.Ramp(fly,.12*v,.8+.17*v);
            double lag=Math.Sin(cubTime*8.26-.69*v)*cubWake;
            V root=V.Mix(wrist,shoulder,v*.71);
            V fin=body.Project(s*(16.9-13.8*v),7.91-23.36*v+3.61*wave,-14.87-8.6*v);
            V wing=body.Project(s*(35.81-17.46*v),
                20.61-47.43*v+10.82*lag,-2.81-v*21.71);
            V tip=AboveFloor(root+V.Mix(fin,wing,bloom)*stretch,3.21);
            // On the crest the outer primaries fan outward and trail
            // back. Ease the last part of the stroke, keeping the wrist
            // and all of the feather roots attached through the turn.
            double ceiling=113;
            if(CardSmartTip.z>0){
                double near=Ease.Ramp(Math.Abs(tip.x-CardSmartTip.x),62,22)*
                    Ease.Ramp(-CardSmartTip.y,87,106);
                ceiling-=near*Math.Max(0,141+CardSmartTip.y);
            }
            double lift=-tip.y-ceiling;
            if(lift>0){
                double flex=lift-13*Math.Tanh(lift/13);
                tip+=body.Project(.34*s*flex,-flex,-.31*flex);
            }
            double width=4.78+1.67*bloom;
            Petal(root,tip,feather.nose,width,2.86,i%2==0?CubMark:CubFur);
            V vein=tip+feather.nose*1.98;
            Petal(root+feather.nose*.84,vein,feather.nose,width*.8,2.17,i%2==0?CubAccent:CubFur);
            if(bloom>.041){
                V gold=V.Mix(root,tip,bloom)+feather.nose*2.21;
                Petal(root+feather.nose*1.82,gold,feather.nose,width*.92,2.91,i%2==0?CubGold:CubTip);
                Petal(root+feather.nose*4.33,V.Mix(root,gold,.81)+feather.nose*2.91,
                    feather.nose,width*.39,1.39,CubMilk);
            }
            if(i==0){if(s>0)cubFleckA=tip;else cubFleckB=tip;}
        }
        V knuckle=V.Mix(shoulder,wrist,.5)+body.Project(0,6.61,2.32);
        Tuft(shoulder,knuckle,wrist,8.31,.54,5.13,CubFur);
        for(int j=0;j<3;j++){
            V from=V.Quad(shoulder,knuckle,wrist,j*.38)+feather.nose*3.88;
            V to=from+body.Project(10.13*s,-9.26+3.7*fly,.32);
            Petal(from,to,feather.nose,4.71,3.16,CubAccent);
            Petal(from+feather.nose*2.48,V.Mix(from,to,.66)+feather.nose*2.31,feather.nose,2.15,1.41,CubMilk);
        }
    }

    void SeaRoc()
    {
        double t=cubTime,wave=Math.Sin(3.37*t)*cubWake;
        double fly=Math.Max(Ease.Smooth(cubShow),.36*Ease.Smooth(cubSwim));
        V middle=V.Mix(chest,hips,.36);
        V basePt=hips-body.nose*8.86;
        V fork=basePt+body.Project(-9.46+7.7*wave,7.13+10.61*wave-8.69*fly,-23.44+2.4*wave);
        Tuft(middle,basePt+body.Project(-6,-9.8,-1.8),fork,17.63,-1.69,5.91,CubFur);
        Axes tailFan=body.Turn(.43+.42*wave,-.37*wave,-.68-.41*wave);
        for(int s=-1;s<=1;s+=2){
            V tip=fork+tailFan.Project(s*(14.32+3.17*fly),13.21+2.23*wave,-13.48);
            Tuft(fork,fork+tailFan.Project(s*14.93,1.87,-6),tip,5.44,3.83,1.19,CubAccent);
            Tuft(fork+tailFan.nose*3.41,fork+tailFan.Project(s*12.8,3.6,-.22),tip,3.27,.55,.71,CubGold);
            if(fly>.041){
                V end=V.Mix(fork,tip,fly)+tailFan.Project(-s*6.8*fly,7.66*fly,0);
                Petal(fork,end,tailFan.nose,5.23*fly,3.54*fly,CubTip);
            }
            RocWing(s,fly,wave);
        }
        Oval(middle,body,22.37,18.83,24.91,CubFur);
        Tuft(chest,V.Mix(chest,head,.46)+body.up*3,head,19.87,.76,16.18,CubFur);
        V belly=V.Mix(chest,head,.29)+body.Project(0,-7.3,5.89);
        Oval(belly,body,18.28,16.63,16.26,CubBib);
        // Interlocking carmine and gold scales run down the back.
        for(int i=-2;i<=2;i++){
            double a=i*.53;
            Axes f=body.Turn(0,0,a);
            for(int j=0;j<3;j++){
                double z=(j-1)*8.91-2.2*(i%2);
                V plate=middle+f.Project(0,17.91-.013*z*z+.66*Math.Abs(i),z);
                Oval(plate,f,5.41,2.71,7.36,j%2==0?CubAccent:CubFur);
                Oval(plate+f.Project(0,1.03,-1.9),f,3.71,1.84,4.81,CubGold);
            }
        }
        Oval(head,face,24.78,19.61,20.73,CubFur);
        Oval(head+face.Project(0,-7.72,2.13),face,22.18,12.74,19.22,CubBib);
        CubEyes(head,face,11.87,1.21,18.23,.44,4.81);
        for(int s=-1;s<=1;s+=2){
            V cheek=head+face.Project(s*16.84,-3.42,14.97);
            Oval(cheek,face.Turn(s*.62,-.11,0),4.11,2.08,1.3,CubTip);
            V fin=head+face.Project(19.13*s,4.27,-4.56);
            V end=fin+face.Project(s*(12.38+4.3*fly),13.68+4.24*fly+2.21*wave,-12.08);
            Tuft(fin,fin+face.Project(11.21*s,1.5,-5),end,5.68,1.62,1.15,CubAccent);
            Tuft(fin+face.nose*4.62,fin+face.Project(9.94*s,4.1,0),end,2.57,.31,.7,CubGold);
            V brow=head+face.Project(7.89*s,8.66,17.44);
            V crown=head+face.Project(s*19.48,12.21+4.63*fly,7.34);
            Tuft(brow,brow+face.Project(s*8.83,.17,0),crown,1.67,.52+.76*fly,.61,CubGold);
            double whisk=1-.86*fly;
            V lip=head+face.Project(5.76*s,-4.42,20.14);
            V curl=lip+face.Project(s*(21.41+3.2*wave),-8.46+5.84*wave,4.62)*whisk;
            Tuft(lip,lip+face.Project(s*10,-13,7.71)*whisk,curl,1.47,.11,.89,CubGold);
            Round(curl,1.84,CubGold);
        }
        V center=head+face.Project(0,-4.08,21.39);
        CubSmile(center,face,4.72);
        if(fly>.031){
            V upper=center+face.Project(0,1.9,0);
            V tip=upper+face.Project(0,-7.64*fly,9.32*fly);
            Tuft(upper,upper+face.Project(0,1.36,9.76)*fly,tip,5.21*fly,.32,.83,CubGold);
            Tuft(center-face.up*2.14,center+face.Project(0,-4.27,5.16)*fly,tip,
                3.52*fly,0,.69,CubTip);
        }
        // Two crescents of spray fall away just as the wings carry him up.
        double age=Ease.Ramp(Ease.Fraction(t*.207),.149,.451);
        double spray=fly*Ease.Window(age,0,.13,.41,1);
        if(spray>.023){
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<5;j++){
                double u=Ease.Limit(age+.114*j);
                V drop=middle+body.Project(s*(12.07+34.28*u),-18.27+19.51*u-35.49*u*u,9.6+4.27*j);
                double r=(3.37-.42*j)*spray;
                Round(AboveFloor(drop,r),r,CubMint);
            }
        }
        CubCrown(head+face.Project(0,18.41,3.41),face,1.04);
        CubNeck(head+face.Project(0,-16.23,-1.47),face,20.83,1.02);
    }
}
#endif
