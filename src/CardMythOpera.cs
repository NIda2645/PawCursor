#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The raised sleeves meet on the three breaks in the music of the
    // dance. Hidden under both cuffs, the eye and cheek patterns change.
    double OperaSweep()
    {
        double u=Ease.Fraction(cubTime*.207);
        double veil=Ease.Window(u,.18,.219,.241,.278)
            +Ease.Window(u,.318,.354,.375,.409)+Ease.Window(u,.45,.484,.505,.55);
        return veil*Ease.Ramp(cubShow,.08,.71);
    }

    void MaskDancer()
    {
        double u=Ease.Fraction(cubTime*.207),veil=OperaSweep();
        double bob=cubWake*Math.Sin(cubTime*3.44),spin=Math.Sin(cubTime*6.17)*cubShow;
        int stage=cubShow<.14||u<.233||u>.49?0:u<.365?1:2;
        int mask=stage==1?CubTip:stage==2?CubGold:CubFur;
        int brow=stage==0?CubMark:stage==1?CubAccent:CubFur;
        V trunk=V.Mix(hips,chest,.44);
        Oval(trunk,body,18.48,18.52,15.68,CubTip);
        Oval(trunk+body.Project(0,.41,5.81),body,16.91,16.87,13.44,CubFur);
        Oval(trunk+body.Project(0,1.68,9.81),body,12.28,14.85,10.27,CubBib);
        V root=hips+body.Project(0,0,-7.63);
        V loop=root+body.Project(-30.77-4.42*bob,-2.81,-9.88);
        V tip=loop+body.Project(3.13+6.04*bob,22.77+5.21*bob,-1.38);
        Tuft(root,root+body.Project(-7,-3,-23),loop,5.18,.74,5.01,CubMark);
        Tuft(loop,loop+body.Project(-12.31,21.8,-3.31),tip,5.12,.79,4.61,CubMark);
        Round(tip,5.41,CubBib);
        for(int s=-1;s<=1;s+=2){
            V foot=AboveFloor(paws[s>0?2:3],5.64);
            Axes a=body.Turn(.31*s,0,0);
            Line3(hips+body.side*(s*9.33),foot,6.37,CubTip);
            Oval(foot,a,7.81,5.51,10.27,CubMark);
            Oval(foot+a.up*2.37,a,7.62,4.66,10.16,CubFur);
        }

        Oval(head,face,23.55,20.77,20.22,CubMark);
        Oval(head+face.Project(0,-.63,4.54),face,22.29,19.14,18.27,mask);
        Oval(head+face.Project(0,-7.92,13.59),face,14.52,8.44,8.49,CubBib);
        for(int s=-1;s<=1;s+=2){
            V ear=head+face.Project(16.84*s,11.72,-2.62);
            V point=ear+face.Project(s*(9.61+1.24*bob),15.49+2.86*spin*s,-1.83);
            V mid=V.Mix(ear,point,.54)+face.up*1.06;
            Tuft(ear,mid,point,10.67,.64,1.17,CubMark);
            Tuft(ear+face.nose*6.33,mid+face.nose*6.64,point+face.nose*.41,6.32,.31,.68,CubFur);
            V eye=head+face.Project(10.39*s,1.67,19.72);
            Axes a=face.Turn(s*.41,-.07,s*(stage==1?-.27:.22));
            V corner=head+face.Project(19.45*s,9.35,12.39);
            Oval(eye,a,8.81,7.93,2.54,CubBib);
            Tuft(eye+a.Project(4.52*s,2.74,-.48),eye+a.Project(8.16*s,2.11,1.46),corner,3.26,.31,.77,CubBib);
            V frown=head+face.Project(4.46*s,7.64,21.55);
            V sweep=head+face.Project(17.01*s,14.11,11.16);
            V center=head+face.Project(s*10.81,stage==1?6.37:14.43,18.67);
            Tuft(frown,center,sweep,1.91,1.13,.73,brow);
            for(int j=0;j<2;j++){
                V whisker=head+face.Project(8.34*s,-7.11-2.46*j,20.67);
                V side=head+face.Project(s*(25.67-1.64*j),-6.52-6.12*j,14.42);
                Tuft(whisker,V.Mix(whisker,side,.42)+face.nose*1.94,side,.84,.09,.36,CubMark);
            }
        }
        CubEyes(head,face,10.18,1.46,22.44,.41,5.12);
        Oval(head+face.Project(0,-4.6,22.29),face,3.18,2.03,1.74,CubMark);
        CubSmile(head+face.Project(0,-8.08,22.06),face,3.61);

        // The long pheasant feathers trail the roll of the head.
        V crown=head+face.Project(0,18.67,3.44);
        if(CubHat)CubCrown(crown,face,.97);
        for(int s=-1;s<=1;s+=2){
            V basePt=crown+face.Project((CubHat?-13.6:-5.44)+s*3.91,-.84,-7.8);
            V arch=basePt+face.Project(5.73+s*3.47,29.35+4.73*s+2.06*bob,-13.72);
            V end=basePt+face.Project(31.32+s*4.23+3.05*spin,10.45+5.86*s+2.42*spin+2.48*bob,-31.14+4.94*s);
            Tuft(basePt,arch,end,1.61,.29,.77,CubMark);
            Tuft(V.Quad(basePt,arch,end,.29),V.Mix(arch,end,.29),end,1.51,1.39,.61,s>0?CubAccent:CubTip);
            if(s==1)cubFleckA=end;else cubFleckB=end;
        }
        CubNeck(head+face.Project(0,-18.47,1.58),face,17.22,.81);
        for(int s=-1;s<=1;s+=2){
            V shoulder=trunk+body.Project(13.01*s,7.64,4.32);
            V rest=trunk+body.Project(s*(17.41-3.77*spin*s),-4.14+4.71*spin*s,14.61);
            double raised=Ease.Smooth(cubQuiet)*cubWake*(1-Ease.Limit(p.slapL+p.slapR+p.stretch+Math.Abs(p.groom)));
            V reach=V.Mix(paws[s>0?0:1],rest,raised);
            V up=head+face.Project(s*8.31,5.26+spin*s*4.16,29.67);
            V hand=V.Quad(reach,head+face.Project(s*38.62,-8.11,27.33),up,veil);
            V bend=V.Mix(shoulder,hand,.55)+body.Project(10.57*s,-3.74,2.11);
            Tuft(shoulder,bend,hand,6.54,.42,6.26,CubTip);
            Axes cloth=face.Turn(.11*s,0,-s*(.30-.18*veil));
            V paw=hand+cloth.nose*3.46;
            Oval(paw,cloth,6.47+4.46*veil,6.05+8.62*veil,5.73,CubBib);
            if(veil>.04){
                V from=paw-cloth.up*2.42;
                V to=from+cloth.Project(4.44*s,-3.11-14.67*veil,1.32);
                Tuft(from,V.Mix(from,to,.54)+cloth.nose*1.72,to,6.36*veil,.7*veil,4.25*veil,CubShine);
            }
        }
    }
}
#endif
