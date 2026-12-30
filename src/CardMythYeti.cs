#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void FurryYeti()
    {
        double t=cubTime,u=Ease.Fraction(t*.207),wave=cubWake*Math.Sin(t*3.24);
        double rub=Ease.Window(u,.144,.198,.316,.368)*cubShow;
        double greet=Ease.Window(u,.307,.39,.513,.564)*cubShow;
        V trunk=V.Mix(hips,chest,.45);
        Oval(trunk,body,23.41,24.77,19.83,CubFur);
        Oval(trunk+body.Project(0,-2.67,10.43),body,16.24,18.63,11.46,CubBib);
        for(int i=0;i<10;i++){
            Axes a=body.Turn(i*Ease.Tau/10,0,0);
            V r=trunk+a.Project(0,10.34,16.88);
            V v=trunk+a.Project(2.08,-10.21+(i%2)*3.43,20.28);
            Tuft(r,V.Mix(r,v,.61)+a.nose*5.24,v,7.91,1.61,1.42,CubFur);
        }
        // The fringe is separated from the blue skin by a rounded rim.
        Oval(head,face,24.38,21.42,21.28,CubFur);
        Oval(head+face.Project(0,-2.72,11.38),face,20.61,15.95,12.77,CubBib);
        for(int s=-1;s<=1;s+=2){
            Axes a=face.Turn(.13*s,0,(.17+.11*wave)*s);
            V ear=head+face.Project(s*21.24,.31,-3.52);
            Round(ear,7.41,CubFur);
            Oval(ear+a.nose*4.78,a,4.94,5.29,3.27,CubTip);
            V horn=head+face.Project(s*17.83,13.72,-1.21);
            V tip=horn+a.Project(s*5.91,15.01,2.42);
            V bend=horn+a.Project(s*13.83,8.74,-1.57);
            Tuft(horn,bend,tip,7.31,.58,1.74,CubTip);
            for(int j=0;j<3;j++){
                V cut=V.Quad(horn,bend,tip,.31+j*.21);
                Round(cut,6.13-j*1.1,CubBib);
            }
            for(int j=0;j<3;j++){
                V r=head+face.Project(s*(16.73+1.34*j),4.41-5.03*j,9.57-j*2.67);
                V v=r+a.Project(s*(11.48-j*1.5),-7.03+wave*1.31,-3.71);
                Tuft(r,r+a.Project(s*10.38,2.53,0),v,6.61,1.31,1.57,CubFur);
            }
            V eye=head+face.Project(9.38*s,-1.95,22.28);
            Oval(eye,face.Turn(.28*s,0,0),6.19,6.73,1.88,CubShine);
            V cheek=head+face.Project(s*14.18,-6.91,19.79);
            Oval(cheek,face.Turn(.57*s,0,.24*s),3.41,1.78,1.31,CubAccent);
            V tooth=head+face.Project(5.14*s,-12.72,21.57);
            Tuft(tooth,tooth+face.up*2.47,tooth+face.Project(s*.84,5.01,2.41),1.77,.21,.63,CubShine);
        }
        for(int j=-2;j<=2;j++){
            V root=head+face.Project(j*6.17,13.74,6.61);
            V end=head+face.Project(j*6.53+1.8*wave,6.4+(j%2)*1.92,20.74-Math.Abs(j)*1.41);
            Tuft(root,V.Mix(root,end,.56)+face.up*5.06,end,6.11,1.69,1.09,CubFur);
        }
        if(!CubHat){
            V root=head+face.Project(-2.31,17.53,-1.42);
            V tip=root+face.Project(9.34+wave*2.28,10.64,1.69);
            Tuft(root,root+face.Project(-4.44,15.3,1.26),tip,6.78,1.51,1.37,CubFur);
        }
        CubEyes(head,face,9.38,-1.95,23.87,.27,4.84);
        V nose=head+face.Project(0,-5.27,24.13);
        Oval(nose,face,4.19,2.58,2.28,CubMark);
        Round(nose+face.Project(-1.43,.92,1.82),.95,CubShine);
        CubSmile(head+face.Project(0,-9.06,22.58),face,5.59);
        CubCrown(head+face.Project(0,20.56,2.83),face,1);
        // Lay the band over the chest ruff. It slides down under the
        // chin as the yeti nods, instead of turning into the fur.
        double nod=Ease.Bound(face.nose.Dot(body.up),-.27,.1);
        CubNeck(trunk+body.Project(0,4.59+20*nod,5.24),body.Turn(-.17,0,0),23.49,.96);

        V ball=trunk+body.Project(24.73*greet,-7.26+.97*greet,27.94);
        double radius=10.64*cubShow*Ease.Ramp(u,.141,.326);
        for(int s=-1;s<=1;s+=2){
            V foot=AboveFloor(paws[s>0?2:3],5.82);
            V hip=hips+body.side*(s*10.52);
            Tuft(hip,V.Mix(hip,foot,.54)-body.nose*4,foot,10.41,1.68,8.14,CubFur);
            Oval(foot,body,10.71,6.12,12.67,CubFur);
            for(int k=-1;k<=1;k++){
                V pad=AboveFloor(foot+body.Project(5.41*k,-1.84,8.61-Math.Abs(k)),3.47);
                Round(pad,3.78,CubTip);
            }
            V arm=trunk+body.Project(s*17.39,12.32,2.31);
            V mitt=paws[s>0?0:1];
            double free=1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch);
            V rest=trunk+body.Project(21.81*s,-8.71+s*1.92*wave,12.49);
            mitt=V.Mix(mitt,rest,.84*free*cubWake*(1-cubSwim));
            V carry=ball+body.Project(s*(8.31+radius*.65)-greet*5.52,
                -3.02+6.15*rub*s*Math.Sin(19.6*t),rub*5.31*s*Math.Cos(19.6*t));
            V hand=AboveFloor(V.Mix(mitt,carry,cubShow),7.62);
            V elbow=V.Mix(arm,hand,.48)+body.Project(s*17.77,-10.36,1.42);
            Tuft(arm,elbow,hand,10.84,2.71,7.71,CubFur);
            Oval(hand,body,8.04,8.38,7.57,CubTip);
            for(int k=-1;k<=1;k++){
                V pad=AboveFloor(hand+body.Project(s*(-1.41-Math.Abs(k)),4.03*k,4.57),3.28);
                Round(pad,3.53,CubBib);
            }
            Round(hand+body.Project(-4.78*s,5.54,1),3.82,CubBib);
            if(s==1)cubFleckA=hand;else cubFleckB=hand;
        }
        if(radius<.24)return;
        Round(ball,radius,CubShine);
        if(greet<.09)return;
        Axes f=body.Turn(-.16,.02,.13*Math.Sin(t*8.68));
        V snow=ball+f.up*(13.68*greet);
        Round(snow,7.53*greet,CubShine);
        V scarf=ball+f.up*(7.96*greet);
        Oval(scarf,f,8.27*greet,2.51*greet,8.23*greet,CubAccent);
        Petal(scarf+f.nose*(5.74*greet),scarf+f.Project(10.62,-8.22,8.83)*greet,
            f.nose,2.67*greet,1.73*greet,CubAccent);
        for(int s=-1;s<=1;s+=2)
            Round(snow+f.Project(3.19*s,1.1,6.47)*greet,1.24*greet,CubDark);
        V carrot=snow+f.nose*(6.81*greet);
        Tuft(carrot,carrot+f.nose*(3.81*greet),carrot+f.Project(1.22,.25,7.31)*greet,
            1.92*greet,.05,.42*greet,CubWarm);
        cubFleckA=snow;
    }
}
#endif
