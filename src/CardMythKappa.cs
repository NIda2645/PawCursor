#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    double KappaSnack()
    {
        double u=Ease.Fraction(cubTime*.207);
        return cubShow*(Ease.Pulse(u,.271,.064)+Ease.Pulse(u,.432,.067));
    }

    void LilyKappa()
    {
        double t=cubTime,u=Ease.Fraction(t*.207),bite=KappaSnack();
        double wave=Math.Sin(t*4.51)*cubWake;
        V belly=V.Mix(hips,chest,.44);
        Axes back=body.Turn(0,.17,0);
        V shell=belly+body.Project(0,2.41,-9.84);
        Oval(shell,back,24.28,24.36,12.61,CubBib);
        Oval(shell-back.nose*4.42,back,22.56,22.68,11.57,CubMark);
        Oval(shell-back.nose*12.32,back,12.86,12.89,5.09,CubTip);
        for(int k=0;k<7;k++){
            Axes a=back.Turn(0,0,k*Ease.Tau/7);
            Oval(shell+a.Project(0,15.81,-9.57),a.Turn(0,-.48,0),7.38,6.13,3.12,CubTip);
        }
        Oval(belly,body,19.15,20.78,16.02,CubFur);
        Oval(belly+body.Project(0,-1.53,9.21),body,16.53,17.78,8.62,CubBib);

        Oval(head,face,24.96,20.22,19.64,CubFur);
        Oval(head+face.Project(0,-5.81,5.96),face,23.43,14.04,14.23,CubBib);
        CubEyes(head,face,11.37,2.26,17.94,.39,4.92);
        V bill=head+face.Project(0,-5.38,20.23);
        double gape=Ease.Limit(.24*p.mouth+.87*cubShow-bite);
        Oval(bill-face.up*(1.01+2.56*gape),face,10.31,2.36+2.83*gape,5.23,CubMark);
        Oval(bill-face.up*(2.61+5.29*gape),face.Turn(0,.36*gape,0),11.31,2.97,6.52,CubGold);
        Oval(bill+face.up*.97,face,12.66,3.59,7.98,CubGold);
        for(int s=-1;s<=1;s+=2){
            Round(bill+face.Project(2.5*s,3.59,4.97),.88,CubMark);
            Oval(head+face.Project(17.26*s,-3.34,15.16),face.Turn(.76*s,0,.11*s),3.97,1.89,1.1,CubAccent);
            var toe=body.Turn(.38*s,0,0);
            V foot=AboveFloor(paws[s==1?2:3],5.16);
            V knee=hips+body.Project(s*12.13,-1.31,3.25);
            Tuft(knee,knee+body.Project(s*7.31,-4.67,0),foot,8.62,1.48,5.63,CubFur);
            Oval(foot,toe,8.04,5.22,9.25,CubFur);
            for(int j=-1;j<=1;j++){
                V pad=AboveFloor(foot+toe.Project(j*5.35,-2.19,8.11-1.61*Math.Abs(j)),2.75);
                Oval(pad,toe.Turn(j*.36,0,0),3.63,2.79,5.26,CubGold);
            }
        }

        // The leaf fringe, dish and flower all follow the skull. A little
        // counter-rotation keeps the surface of the water almost level.
        V plate=head+face.Project(0,16.72,-.82);
        Oval(plate,face,22.77,6.13,19.09,CubMark);
        for(int j=0;j<10;j++){
            var a=face.Turn((j+.5)*Ease.Tau/10,0,0);
            double d=j==0||j==9?4.41:10.22;
            V root=plate+a.Project(0,1.71,11.81);
            V end=plate+a.Project(0,-d+1.31*wave,22.11);
            Tuft(root,root+a.Project(0,-1.62,10.35),end,5.09,1.58,1.15,CubTip);
        }
        V surface=plate+face.up*5.34;
        Oval(surface,face,16.62,2.71,14.13,CubFur);
        Axes water=face.Turn(0,-.1*bite,.05*wave);
        Oval(surface+face.up*.93,water,15.21,2.34,12.78,CubCool);
        V lotus=surface+face.Project(15.86,.98,6.39);
        for(int k=0;k<6;k++){
            Axes a=face.Turn(k*Ease.Tau/6,0,0);
            V tip=lotus+a.Project(0,6.32+wave*.72,5.63);
            Petal(lotus,tip,a.side,2.94,2.24,CubAccent);
        }
        Round(lotus+face.up*3.71,2.91,CubGold);
        cubFleckA=lotus;cubFleckB=surface-face.side*12.17;
        if(!CubHat){
            for(int j=0;j<6;j++){
                double f=(u-(j<3?.26:.421)-.012*(j%3))/.122;
                if(f<=0||f>=1)continue;
                double r=2.47*Math.Sin(Math.PI*f)*cubShow;
                if(r<.14)continue;
                double side=j%3==1?-1:1;
                V drop=surface+face.Project(side*(5.1+f*(18.97+4.71*(j%3))),f*(1-f)*(47.1+10.91*(j%3)),.51);
                Oval(drop,face.Turn(0,0,.61*side*(2*f-1)),r,r*1.41,r,CubCool);
                Round(drop+face.Project(-.41,.51,.78)*r,.42*r,CubShine);
            }
        }else CubCrown(surface+face.Project(0,1.99,3.41),face,.97);
        CubNeck(head+face.Project(0,-17.31,.81),face,17.13,.87);

        double hold=cubWake*(1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch))*(1-Ease.Smooth(cubSwim));
        double lift=cubShow*(1-.43*Ease.Pulse(u,.348,.074));
        V snack=V.Mix(belly+body.Project(0,-1.72,21.83),bill+face.Project(0,-4.33,8.87),lift);
        Axes grip=body.Turn(0,-.14,.21*wave-.38*bite);
        if(hold>.04){
            V left=snack-grip.side*(14.41*hold);
            V right=snack+grip.side*((15.44-4.1*Ease.Window(u,.272,.288,.657,.756)*lift)*hold);
            Tuft(left,snack-grip.up*1.39,right,4.71*hold,.81*hold,5.24*hold,CubTip);
            Oval(right,grip.Turn(-.38,0,0),1.24*hold,4.14*hold,4.24*hold,CubBib);
            for(int k=0;k<7;k++){
                var seed=V.Mix(left,right,.11+.124*k)+grip.Project(0,1.9*(k%2==0?1:-1)-.62,4.77)*hold;
                Round(seed,1.19*hold,CubFur);
            }
        }
        for(int s=-1;s<=1;s+=2){
            V shoulder=belly+body.Project(s*13.6,8.57,.84);
            V hand=V.Mix(paws[s==1?0:1],snack+grip.Project(10.27*s,-3.78,1.61),hold);
            V elbow=V.Mix(shoulder,hand,.54)+body.Project(s*13.71,-8.15,1.26);
            Tuft(shoulder,elbow,hand,6.12,1.18,4.91,CubFur);
            Oval(hand,body,5.71,5.48,5.91,CubFur);
            for(int k=-1;k<=1;k++)Round(hand+grip.Project(k*2.91,3.82,3.74-.83*Math.Abs(k)),1.72,CubFur);
        }
    }
}
#endif
