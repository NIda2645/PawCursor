#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    double EclipseBite(){
        return cubShow*Ease.Pulse(Ease.Fraction(cubTime*.207),.332,.073);
    }

    void MoonChaser()
    {
        double t=cubTime,u=Ease.Fraction(t*.207),wave=Math.Sin(t*3.82)*cubWake;
        double bite=EclipseBite();
        Spine();
        for(int i=0;i<4;i++){
            DrawLeg(i);
            Axes a=pawAxes[i];
            V boot=AboveFloor(pawCenters[i]+a.nose*1.51,4.87);
            Oval(boot,a,6.32,4.87,7.72,CubBib);
            Oval(AboveFloor(paws[i]+body.up*4.42,3.1),a,6.95,3.21,6.77,CubGold);
        }
        // The long celestial tail bends into a plume. A shorter undercoat
        // passes beneath its three trailing streaks as the wearer turns.
        V basePt=hips-body.nose*11.61;
        V bend=basePt+body.Project(14.76,-4.18,-20.37);
        V plume=basePt+body.Project(24.95+5.34*wave,17.55+5.14*wave,-18.31);
        Tuft(basePt,bend,plume,8.71,4.21,8.37,CubFur);
        for(int i=0;i<3;i++){
            double sway=Math.Sin(t*3.82-.87*i)*cubWake;
            V end=plume+body.Project(3.44+11.13*i+3.72*sway,23.01-i*9.84+4.91*sway,-7.91-i*2.04);
            V mid=plume+body.Project(14+i*5,6.11-i*6,-4);
            Tuft(plume,mid,end,8.81,2.12,.97,i==1?CubFur:CubTip);
            V streak=body.nose*5.52;
            Tuft(plume+streak,mid+streak*1.62,end,3.67,.53,.77,i==1?CubGold:CubCool);
            if(i==1)Tuft(V.Mix(mid,end,.48),end-body.up*2,end,2.83,.61,.81,CubMilk);
            if(i==0)cubFleckB=end;
        }
        Oval(head,face,23.43,19.66,20.61,CubFur);
        V snout=head+face.Project(0,-7.44,15.74);
        Oval(snout,face,13.83,8.37,9.92,CubBib);
        V chin=snout+face.Project(0,-4.57-3.14*(cubShow-bite)-2.42*p.mouth,.17);
        Oval(chin,face,9.72,4.43,8.16,CubBib);
        V lips=snout+face.Project(0,-4.28,8.51);
        CubSmile(lips,face,5.12);
        V nose=snout+face.Project(0,3.54,8.17);
        Oval(nose,face,4.93,3.18,2.78,CubDark);
        Round(nose+face.Project(-1.63,1.36,2.12),1.16,CubShine);
        for(int s=-1;s<=1;s+=2){
            V ear=head+face.Project(s*14.42,10.7,-4.66);
            double flick=(s==1?p.earL:p.earR)+.16*wave;
            Axes f=face.Turn(.11*s,.11+flick,-s*(.39+.19*flick));
            V top=ear+f.Project(1.62*s,19.83,-2.63);
            Tuft(ear,ear+f.Project(1.2*s,12,.77),top,9.03,.97,1.35,CubFur);
            Tuft(ear+f.nose*5.67,ear+f.Project(2.81*s,11.53,7.55),V.Mix(ear,top,.83)+f.nose*2.71,
                4.57,.16,.92,s==1?CubMilk:CubTip);
            V cheek=head+face.Project(s*15.47,-4.81,12.03);
            V tuft=cheek+face.Project(s*11.61,2.3,-4.65);
            Tuft(cheek,cheek+face.Project(s*6.2,-3.11,0),tuft,6.34,.14,.88,CubBib);
            V eye=head+face.Project(s*10.61,1.51,18.4);
            Oval(eye,face.Turn(.43*s,0,0),6.53,6.61,2.34,CubGold);
            V brow=head+face.Project(s*9.53,9.46,16.07);
            Oval(brow,face.Turn(s*.36,-.43,-s*.19),3.91,1.87,1.51,CubBib);
            V fang=snout+face.Project(s*6.82,-3.24,6.63);
            Tuft(fang,fang-face.up*1.92,fang-face.up*4.83,1.62,.12,.41,CubShine);
        }
        CubEyes(head,face,10.79,1.53,20.29,.49,5.36);
        double approach=cubShow*Ease.Window(u,.142,.281,.396,.54);
        double eclipse=Ease.Window(u,.311,.37,.493,.637)*cubWake*Ease.Smooth(cubQuiet);
        V orbit=head+face.Project(38.86+2.89*wave,4.78+5.31*wave,8.23);
        V catchPoint=lips+face.Project(0,-3.31,6.29);
        V curve=head+face.Project(39.87,-18.61,24.42);
        V moon=V.Quad(orbit,curve,catchPoint,approach);
        double r=9.37-1.73*approach;
        moon=AboveFloor(moon,r);
        Axes disk=face.Turn(.09,-.17,.23*wave);
        Oval(moon,disk,r,r,r*.45,CubGold);
        Oval(moon+disk.nose*(r*.22),disk,r*.91,r*.91,r*.33,CubMilk);
        if(eclipse>.032){
            V dark=moon+disk.Project(-r*.34,r*.35,r*.55)*eclipse;
            Oval(dark,disk,r*.84*eclipse,r*.84*eclipse,r*.24*eclipse,CubFur);
        }
        CubStar(moon+disk.Project(6.5,6.7,2.13),disk.Turn(0,0,-.43*wave),2.58,CubGold);
        cubFleckA=moon;
        CubCrown(head+face.Project(0,18.86,3.81),face,.99);
        CubNeck(V.Mix(head,chest,.76),body,16.79,1);
    }
}
#endif
