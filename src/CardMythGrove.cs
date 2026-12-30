#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Two layers make each canopy leaf readable even when it nearly faces
    // the camera edge-on. The blade and its midrib share one attachment.
    void RainLeaf(V from,V to,Axes axis,double width,int dye)
    {
        Petal(from,to,axis.nose,width,width*.51,dye);
        V q=axis.nose*width*.48;
        Line3(V.Mix(from,to,.19)+q,V.Mix(from,to,.71)+q,.78,CubMilk);
    }

    void RainTree()
    {
        double t=cubTime;
        double wave=Math.Sin(t*2.67)*cubWake;
        double bloom=Ease.Ramp(cubShow,.32,.97);
        // The base follows two alternating root-feet. Bark furrows end
        // before the face, with a small patch of pale heartwood at the front.
        V trunk=V.Mix(hips,chest,.37);
        Oval(trunk,body,19.53,23.78,17.88,CubFur);
        Oval(trunk+body.Project(0,-3.24,11.24),body,12.79,15.69,8.13,CubBib);
        for(int i=0;i<8;i++){
            var axis=body.Turn(i*Ease.Tau/8.0+.34,0,0);
            V foot=trunk+axis.Project(0,-15.82,12.74);
            V tip=trunk+axis.Project(0,12.41,11.92);
            V middle=trunk+axis.Project(2.73*wave,1.64,21.12);
            Tuft(foot,middle,tip,3.69,-.59,2.72,i%3==0?CubMark:CubFur);
        }
        V seed=(paws[0]+paws[1])*.5+body.Project(0,1.71,8.84);
        for(int s=-1;s<=1;s+=2){
            V foot=AboveFloor(paws[s==1?2:3],6.42);
            V root=hips+body.Project(s*9,-6.91,0);
            Tuft(root,V.Mix(root,foot,.58)-body.nose*4,foot,8.77,1.46,6.72,CubFur);
            Oval(foot,body.Turn(s*.36,0,0),9.67,6.99,11.31,CubFur);
            for(int k=-1;k<=1;k++)Round(AboveFloor(foot+body.Project(s*(1.76+4.36*k),-1.72,7.61),3.42),3.46,CubMark);
            V hand=paws[s==1?0:1];
            V start=V.Mix(hips,chest,.62)+body.side*(s*12.16);
            Tuft(start,start+body.Project(s*16.4,-13.23,6.41),hand,6.87,.73,5.44,CubFur);
            Oval(hand,body,6.14,5.76,6.99,CubBib);
            V branch=head+face.Project(s*17.31,4.06,-3.42);
            V fork=branch+face.Project(s*13.6,8.62+1.1*wave,-2.27);
            Tuft(branch,branch+face.Project(s*8.95,-2.42,0),fork,5.28,-.64,2.68,CubFur);
            Tuft(fork,fork+face.Project(s*2.16,4.31,0),fork+face.Project(s*.54,8.21,0),2.87,-.07,1.48,CubMark);
            RainLeaf(fork,fork+face.Project(s*12.43,4.39-1.26*wave,0),face,5.11,CubAccent);
            V fruit=AboveFloor(fork-face.up*6.57+face.side*(1.85*wave),4.32);
            Line3(fork,fruit,1.21,CubMark);Round(fruit,4.29,CubWarm);
            Round(fruit+face.Project(-1.02,1.39,3.85),1.06,CubMilk);
            if(s>0)cubFleckA=fork;else cubFleckB=fork;
        }
        Oval(head,face,22.1,18.67,18.89,CubFur);
        Oval(head+face.Project(0,-1.42,5.86),face,20.63,15.79,14.5,CubBib);
        CubEyes(head,face,9.63,-.21,18.63,.4,4.55);
        CubSmile(head+face.Project(0,-5.4,19.94),face,3.74);
        for(int s=-1;s<=1;s+=2){
            V skin=head+face.Project(s*14.62,-4.44,15.44);
            var side=face.Turn(s*.62,0,0);
            Oval(skin,side,3.79,1.88,1.06,CubWarm);
            Round(skin+side.Project(.92,1,.91),.66,CubMilk);
        }
        V crown=head+face.Project(0,14.22,-1.88);
        Oval(crown,face,24.91,9.12,20.11,CubAccent);
        for(int j=0;j<9;j++){
            double angle=Ease.Tau*j/9;
            var side=face.Turn(angle,0,0);
            V at=crown+side.Project(0,5.28,6.84);
            V tip=crown+side.Project(0,-7.43+wave*1.39+(j%2)*2.31,24.71);
            RainLeaf(at,tip,side.Turn(0,-.57,0),6.98,j%3==0?CubTip:CubAccent);
        }
        if(!CubHat){
            V twig=crown+face.Project(2.91*wave,17.18,0);
            Tuft(crown,crown+face.Project(-2,13.5,0),twig,2.61,0,1.74,CubFur);
            for(int s=-1;s<=1;s+=2)RainLeaf(twig,twig+face.Project(13.42*s,5.53+s*wave*3.72,0),face,5.45,CubTip);
        }else CubCrown(crown+face.Project(0,8.54,4.17),face,1.11);
        CubNeck(head+face.Project(0,-16.32,3.42),face,18.52,.87);
        // The seed stays between the palms, growing and opening only while
        // both hands are free. Let it shrink away during a reach.
        double hold=Ease.Ramp((paws[0]-paws[1]).Length,40,23)*cubWake;
        if(hold<.08)return;
        Round(seed,5.91*hold,CubTip);
        if(cubShow<.08)return;
        V flower=seed+body.Project(14.48,13.8,8.86)*cubShow;
        Tuft(seed,V.Mix(seed,flower,.52)-body.up*5.74,flower,1.88,0,1.12,CubAccent);
        double scale=bloom*hold;
        if(scale<.12)return;
        for(int j=0;j<5;j++){
            double angle=j*Ease.Tau/5+.19*wave;
            V end=flower+body.Project(Math.Sin(angle)*9,Math.Cos(angle)*9,0)*scale;
            Petal(flower,end,body.nose,3.38*scale,2.71*scale,CubWarm);
        }
        Round(flower+body.nose*2.71*scale,3.59*scale,CubGold);
    }
}
#endif
