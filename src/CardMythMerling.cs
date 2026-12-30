#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void PearlClam(V hinge,double t,double open)
    {
        // Fan ribs share a single moving hinge and meet at their entire
        // scalloped edge when the clam closes.
        Axes a=body.Turn(0,.14,0);
        for(int side=-1;side<=1;side+=2){
            Axes f=a.Turn(0,side==1?-.75*open-.16:.14*open+.16,0);
            V center=hinge+f.nose*7.34;
            Oval(center,f,12.4,3.18,8.25,CubAccent);
            for(int j=-3;j<=3;j++){
                double spread=j*.306;
                V edge=hinge+f.Project(16.21*Math.Sin(spread),0,15.48*Math.Cos(spread));
                V peak=V.Mix(hinge,edge,.58)+f.up*(side*3.24);
                Tuft(hinge,peak,edge,1.84,.42,2.99,j%2==0?CubAccent:CubTip);
                Tuft(hinge+f.up*side*1.12,peak+f.up*side*3.83,edge+f.up*side*1.39,
                    1.11,.43,1.2,CubBib);
                Round(edge+f.nose*.93,1.71,CubMilk);
            }
        }
        double cycle=Ease.Fraction(t*.207);
        double fall=Ease.Ramp(cycle,.204,.352);
        double bloom=Ease.Ramp(cycle,.341,.423);
        double glint=Ease.Pulse(cycle,.437,.081);
        double fade=cubShow*Ease.Window(cycle,.169,.238,.492,.548);
        if(fade<.025)return;
        V source=head+face.Project(-11.84,-4.66,18.41);
        V pearl=hinge+a.Project(0,8.84+9.36*bloom+2.11*glint,18.18+4.67*bloom);
        V drop=V.Quad(source,source+body.Project(-2.27,-5,11.23),pearl,fall);
        double radius=(2.86+4.04*bloom+1.34*glint)*fade;
        Round(drop,radius,CubMint);
        Round(drop+a.Project(-.07,.17,.24)*radius,.85*radius,CubShine);
        Round(drop+a.Project(.39,-.49,.58)*radius,.29*radius,CubFur);
        Round(drop+a.Project(-.36,.58,.94)*radius,.16*radius,CubShine);
        for(int s=-1;s<=1;s+=2){
            V star=drop+a.Project((11.18+2.61*glint)*s,s*2.81+3.51*glint,1.93);
            if(glint>.041)CubStar(star,a.Turn(0,0,.47*s),4.41*glint*fade,CubGold);
        }
        cubFleckA=drop;
    }

    void LagoonTail(double t,double wave)
    {
        // A wave travels down the tail as the merling leaves the resting curl.
        double travel=Ease.Smooth(cubSwim);
        double sway=wave+travel*Math.Sin(t*9.68);
        V root=hips+body.Project(0,1.61,-3.08);
        V curl=hips+body.Project(28.69+4.51*sway,-17.18,-14.46);
        V fork=hips+body.Project(39.17+7.12*sway,5.64+6.23*wave+4.74*cubShow,-12.17+7.41*wave);
        V straight=hips+body.Project(13.23*sway,6.81+4.75*wave,-34.27);
        fork=V.Mix(fork,straight,travel);
        curl=V.Mix(curl,hips+body.Project(-8.42*sway,-11.67,-25),travel);
        for(int j=0;j<=22;j++){
            double u=j/22.0;
            double r=15.71-10.36*u;
            V q=AboveFloor(V.Quad(root,curl,fork,u),r);
            Round(q,r,j<11?CubCool:CubTip);
            if(j%4==1){
                for(int k=-1;k<=1;k++){
                    V bead=q+body.Project(Math.Sin(k*.72)*r*.89,.51*r,Math.Cos(k*.72)*r*.78);
                    Round(bead,2.67-.61*u,k==0?CubMint:CubFur);
                }
            }
        }
        fork=AboveFloor(fork,5.21);
        Axes fin=body.Turn(.26*wave,.22*sway,-.48-.46*wave);
        for(int k=-1;k<=1;k++){
            double high=k==0?13.23:21.31;
            V tip=fork+fin.Project(k*14.81,high+1.83*wave,-6.52);
            V bend=fork+fin.Project(k*12.38,8.63,2.77);
            Tuft(fork,bend,tip,4.33,4.11,1.08,k==0?CubAccent:CubFur);
            Tuft(fork+fin.nose*2.82,bend+fin.nose*7.39,tip,1.92,.74,.59,CubMint);
            if(k==1)cubFleckB=tip;
        }
    }

    void PearlKeeper()
    {
        double t=cubTime,wave=Math.Sin(t*2.87)*cubWake;
        double open=Ease.Ramp(cubShow,.13,.91);
        LagoonTail(t,wave);
        // A folded mantle and curled tail form a continuous little gown.
        Tuft(hips,V.Mix(hips,chest,.57)+body.nose*1.67,chest,
            15.13,1.44,13.12,CubCool);
        Tuft(chest,V.Mix(chest,head,.52),head,13.86,-1.07,12.47,CubFur);
        V waist=V.Mix(chest,hips,.29);
        for(int i=0;i<7;i++){
            Axes f=body.Turn(i*Ease.Tau/7+.16*wave,0,0);
            V root=waist+f.nose*8.74;
            V point=root+f.Project(1.37*wave,-12.74,8.42);
            Petal(root,point,f.nose,7.49,4.34,i%2==0?CubFur:CubMint);
            Oval(point+f.nose*2.18,f,2.13,2.39,1.89,CubGold);
        }
        V hinge=AboveFloor(waist+body.Project(.97*wave,-1.36+.54*open,19.89),6.11);
        double move=Ease.Limit(Math.Abs(p.groom)+p.slapL+p.slapR+p.stretch);
        V handle=V.Mix(hinge,paws[0]+body.Project(-9.74,0,-3.78),.21*move);
        for(int s=-1;s<=1;s+=2){
            V shoulder=chest+body.Project(s*12.52,.21,1.73);
            V hand=handle+body.Project(s*13.34,1.38,6.47);
            hand=V.Mix(hand,paws[s>0?0:1],move);
            V arm=V.Mix(shoulder,hand,.49)+body.Project(s*10.13,-4.85,4.31);
            Tuft(shoulder,arm,hand,6.53,.42,4.36,CubFur);
            Oval(AboveFloor(hand,4.62),body,4.81,4.72,5.83,CubBib);
            V pearl=V.Quad(shoulder,arm,hand,.73);
            Round(pearl,5.81,CubGold);
        }
        Oval(head,face,23.23,20.86,20.33,CubFur);
        Oval(head+face.Project(0,-2.44,4.06),face,21.11,17.94,16.53,CubBib);
        // Springy fan ears rotate on their sockets. Long tendrils trail
        // after the head and curl back toward the moving tail.
        for(int s=-1;s<=1;s+=2){
            V temple=head+face.Project(s*18.43,5.61,-1.2);
            Axes fan=face.Turn(s*.35,.19,s*(-.51+.14*wave+.19*open));
            for(int j=-1;j<=1;j++){
                V end=temple+fan.Project(s*(18.94-6.47*j+2.6*wave),j*14.17+10.11,-5.12);
                Petal(temple,end,fan.nose,6.23,3.47,j==1?CubTip:CubCool);
                Petal(temple+fan.nose*1.86,end+fan.nose*1.42,fan.nose,3.37,2.29,j==1?CubAccent:CubFur);
                Round(end,1.92,CubMint);
            }
            V strand=temple+face.Project(9.51*s,-29.27-2.35*wave,-11.32);
            V bend=temple+face.Project(s*(13.43+2.35*wave),-11.11,-3.59);
            Tuft(temple,bend,strand,6.79,.22,3.26,CubCool);
            V curl=strand+face.Project(s*(5.73+2.38*wave),-4.76+2.74*wave,7.81);
            Tuft(strand,strand+face.Project(1.49*s,-12.26,3.23),curl,3.89,1.92,1.51,CubTip);
            Round(AboveFloor(curl,2.77),2.67,CubGold);
            V cheek=head+face.Project(s*15.51,-5.82,15.31);
            Oval(cheek,face.Turn(s*.6,.13,0),3.89,1.88,1.33,CubAccent);
            for(int j=0;j<3;j++){
                V root=head+face.Project(s*(j*6+1.4),15.41,5.23-j*.89);
                V tip=head+face.Project(s*(j*5.2+4.4),8.42+j*.86,19.14-j*2.34);
                Tuft(root,root+face.Project(5.1*s,1.02,10.71-j*1.4),tip,5.41,1.27,1.52,j==0?CubCool:CubTip);
            }
        }
        CubEyes(head,face,10.17,.34,18.72,.46,5.47);
        CubSmile(head+face.Project(0,-5.67,20.43),face,3.64);
        V gem=head+face.Project(0,10.86,19.47);
        CubStar(gem,face,5.21,CubGold);
        Round(gem+face.nose*2.07,2.49,CubMint);
        cubFleckA=gem;
        PearlClam(handle,t,open);
        CubCrown(head+face.Project(0,19.7,2.77),face,1.08);
        CubNeck(V.Mix(chest,head,.21),body,15.48,.87);
    }
}
#endif
