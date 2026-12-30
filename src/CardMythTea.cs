#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TeaKettle()
    {
        double t=cubTime;
        double lift=Ease.Ramp(cubShow,.09,.88);
        double wave=Math.Sin(t*3.14)*cubWake;
        // A continuous celadon pot with a foot ring, handle and S-shaped
        // spout. Its small clogs inherit the original waddle and toe lift.
        V pot=V.Mix(hips,head,.6);
        Axes basis=body.Turn(p.look.x*.63,p.look.y*.56,p.look.z*.61);
        for(int i=0;i<2;i++){
            int s=i==0?1:-1;
            V boot=AboveFloor(paws[i+2]+body.nose*3.8,5.53);
            V root=hips+body.Project(9.7*s,-2.38,1.41);
            Tuft(root,V.Mix(root,boot,.58)-body.nose*3.6,boot,6.71,0,5,CubTip);
            Oval(boot,body.Turn(s*.23,0,0),7.92,5.37,9.81,CubAccent);
            V hand=AboveFloor(paws[i]+body.Project(0,.48,6.52),5.08);
            V shoulder=pot+basis.Project(s*18.41,-1.16,7.83);
            Tuft(shoulder,V.Mix(shoulder,hand,.49)+body.Project(4.1*s,0,3.47),hand,5.29,.93,4.16,CubFur);
            Round(hand,5.52,CubAccent);
        }
        V skirt=pot-basis.up*18.42;
        Oval(skirt,basis,18.66,3.14,17.02,CubMark);
        Oval(skirt+basis.up*2.4,basis,20.14,3.18,18.16,CubGold);
        Oval(pot,basis,26.84,22.36,24.93,CubFur);
        CubEyes(pot,basis,11.82,1.16,22.67,.39,4.47);
        CubSmile(pot+basis.Project(0,-3.64,24.81),basis,4.53);
        for(int s=-1;s<=1;s+=2){
            V cheek=pot+basis.Project(16.06*s,-3.02,19.62);
            Oval(cheek,basis.Turn(s*.61,0,0),4.47,1.99,1.31,CubWarm);
        }
        // A little five-petal transfer on front, and a second on the reverse.
        for(int front=-1;front<=1;front+=2){
            Axes a=basis.Turn(front==1?0:Math.PI,-.47,0);
            V mark=pot+basis.Project(0,11.56,21*front);
            for(int k=0;k<5;k++){
                var tile=a.Turn(0,0,k*Ease.Tau/5);
                Oval(mark+tile.up*2.87+tile.nose*.64,tile,1.61,2.52,1.44,CubTip);
            }
            Round(mark+a.nose*1.8,1.84,CubGold);
        }
        V basePt=pot+basis.Project(-18,-5,-1.72);
        V bend=pot+basis.Project(-32.46,3.5,1.11);
        V lip=pot+basis.Project(-40.48,15.28,1.47);
        Tuft(basePt,pot+basis.Project(-31.41,-8.16,0),bend,8.72,-.51,5.31,CubFur);
        Tuft(bend,pot+basis.Project(-34.73,13.47,1.83),lip,5.45,-.54,5.27,CubFur);
        Axes rim=basis.Turn(0,0,.77);
        Oval(lip,rim,7.23,2.86,7.23,CubTip);
        Oval(lip+rim.up*2.11,rim,5.41,1.12,5.43,CubMark);
        for(int i=0;i<2;i++){
            double u=Ease.Fraction(t*.71+i*.5);
            double r=(3.62+.84*lift)*cubWake*Ease.Window(u,.02,.27,.62,1);
            if(r<.42)continue;
            V steam=lip+basis.Project(-5.24-4.52*u+2.71*Math.Sin(8.67*u),5.47+23.26*u,1.2);
            Round(steam,r,CubShine);
            Round(steam+basis.side*1.07*r,r*.82,CubFur);
        }
        V handle=pot+basis.Project(24.32,.45,0);
        for(int j=0;j<=20;j++){
            double u=j*.05,a=3.92*u-1.96;
            V q=handle+basis.Project(15.96*Math.Cos(a),14*Math.Sin(a),-.57);
            Round(q,4.22,j==0||j==20?CubGold:CubTip);
        }
        V opening=pot+basis.Project(0,18.39,0);
        Oval(opening,basis,19.87,3.69,18.07,CubTip);
        Oval(opening+basis.up*2.45,basis,17.73,1.64,16.76,CubGold);
        Oval(opening+basis.up*3.32,basis,14.47,1.1,14.61,CubMark);
        // The lid, finial and any headwear all tilt as one rigid piece.
        V lid=opening+basis.Project(4.41*lift,5.97+lift*(14.13+1.07*wave),-4.21*lift);
        Axes hinge=basis.Turn(0,-.27*lift,-.35*lift);
        Oval(lid,hinge,20.07,4.51,18.56,CubFur);
        Oval(lid+hinge.up*2.13,hinge,17.2,4.14,15.83,CubAccent);
        if(!CubHat){
            V knob=lid+hinge.up*7.07;
            Round(knob,4.71,CubGold);
            for(int s=-1;s<=1;s+=2)
                RainLeaf(knob,knob+hinge.Project(s*9.61,5.64+wave*s,0),hinge,3.56,CubAccent);
        }else CubCrown(lid+hinge.Project(0,5.96,3.1),hinge,.96);
        if(lift>.04){
            V tea=opening+basis.Project(-1.42+1.21*wave,-3.52+14.36*lift,3.47);
            Oval(tea,basis,9.31,8.49,8.93,CubBib);
            for(int s=-1;s<=1;s+=2){
                V eye=tea+basis.Project(3.51*s,.51,8.26);
                Oval(eye,basis,1.33,1.42,1.21,CubDark);
                Round(eye+basis.Project(-.54,.45,.92),.53,CubShine);
                Round(tea+basis.Project(5.81*s,-1.43,6.62),1.55,CubWarm);
                Round(tea+basis.Project(5.42*s,-5.67,5.28),2.28,CubBib);
            }
            CubSmile(tea+basis.Project(0,-1.76,8.79),basis,1.31);
        }
        CubNeck(pot+basis.Project(0,-13.72,1.43),basis,23.12,.96);
        cubFleckA=lip;cubFleckB=lid+hinge.side*14.51;
    }
}
#endif
