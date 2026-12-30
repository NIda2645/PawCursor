#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    double ThunderLeap(double from,double to)
    {
        double u=Ease.Limit((Ease.Fraction(cubTime*.207)-from)/(to-from));
        return 4*u*(1-u)*Ease.Smooth(cubQuiet)*cubWake*
            (1-Ease.Limit(p.call+p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch+p.spinner+p.gesture));
    }
    double ThunderJump(){return ThunderLeap(.168,.302)+1.31*ThunderLeap(.344,.476);}
    double ThunderBeat(){
        double u=Ease.Fraction(cubTime*.207);
        return cubShow*(Ease.Pulse(u,.315,.039)+Ease.Pulse(u,.49,.044));
    }

    void ThunderKui()
    {
        double t=cubTime,u=Ease.Fraction(t*.207),wave=Math.Sin(t*4.38)*cubWake;
        double impact=ThunderBeat(),air=ThunderJump();
        double shock=Ease.Window(u,.298,.31,.347,.409)+Ease.Window(u,.473,.489,.52,.581);
        shock*=Ease.Smooth(cubQuiet)*cubWake;
        V belly=V.Mix(hips,chest,.42);
        Oval(belly,body,20.11,18.13,17.32,CubFur);
        // One broad cloven hoof under the midpoint of the shortened gait.
        V sole=AboveFloor((paws[2]+paws[3])*.5+body.Project(0,1.91,10.61),6.53);
        V hock=V.Mix(sole,belly,.43)-body.nose*(9.71+air*3.74);
        Tuft(belly,hock,sole,11.99,-.68,8.41,CubFur);
        Oval(sole+body.up*5.68,body,11.24,3.02,10.32,CubGold);
        Oval(sole,body,11.46,6.79,10.35,CubMark);
        for(int s=-1;s<=1;s+=2)
            Oval(sole+body.Project(s*5.41,-1.37,4.26),body.Turn(-.1*s,0,0),5.91,5.69,8.57,CubDark);
        V drum=belly+body.Project(0,-2.86,12.22);
        Axes faceDrum=body.Turn(0,-.14,0);
        Oval(drum,faceDrum,18.08,16.46,10.13,CubAccent);
        V rim=drum+faceDrum.nose*7.22;
        Oval(rim,faceDrum,16.28,15.06,4.13,CubGold);
        Oval(rim+faceDrum.nose*1.11,faceDrum,14.47,13.29,3.74,CubAccent);
        Oval(rim+faceDrum.nose*2.58,faceDrum,11.96,11.57,3.01,CubBib);
        for(int i=0;i<12;i++){
            double a=i*Ease.Tau/12;
            Round(rim+faceDrum.Project(13.46*Math.Sin(a),12.61*Math.Cos(a),3.28),1.39,CubGold);
        }
        V hub=rim+faceDrum.nose*5.69;
        V prev=hub;
        for(int i=0;i<=22;i++){
            double a=i*.38,r=i*.32;
            V point=hub+faceDrum.Project(Math.Cos(a)*r,Math.Sin(a)*r,-r*r*.013);
            if(i>0)Line3(prev,point,.91,CubGold);
            prev=point;
        }
        double drumbeat=Ease.Limit(.76+.14*cubShow-.86*(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch));
        for(int s=-1;s<=1;s+=2){
            V side=chest+body.Project(s*14.24,1.82,2.43);
            V tap=rim+faceDrum.Project(s*(15.19+4.3*air),2.13+6.21*air-3.46*impact,2.27+2.71*impact);
            V palm=V.Mix(paws[s>0?0:1],tap,drumbeat);
            V elbow=V.Mix(side,palm,.55)+body.Project(s*13.64,-4.36,-7.87);
            Tuft(side,elbow,palm,7.87,.96,5.11,CubFur);
            Round(V.Quad(side,elbow,palm,.77),6.61,CubGold);
            Oval(palm,body,6.46,6.12,6.68,CubMark);
        }
        Oval(head,face,23.24,19.83,19.22,CubFur);
        V muzzle=head+face.Project(0,-7.83,16.64);
        Oval(muzzle,face,15.17,9.96,9.15,CubBib);
        CubSmile(muzzle+face.Project(0,-3.62,8.16),face,4.44);
        for(int s=-1;s<=1;s+=2){
            Oval(muzzle+face.Project(5.28*s,1.93,8.23),face.Turn(.11*s,.04,.37*s),2.03,2.74,1.48,CubDark);
            V wool=head+face.Project(s*17.93,1.29,1.46);
            for(int i=0;i<4;i++){
                V start=wool+face.Project(0,-3.14*i,-2.74*i);
                V point=start+face.Project(s*(10.39-i),-6.69-1.02*i+2.11*wave,-3.66);
                Tuft(start,V.Mix(start,point,.61)+face.up*3.91,point,7.63,.81,1.1,i%2==0?CubTip:CubMark);
            }
            Axes ear=face.Turn(s*.24,0,s*(.24*wave-.48));
            V basePt=head+face.Project(s*16.86,7.12,2.19);
            V tip=basePt+ear.Project(s*17.31,3.39,2.23);
            Petal(basePt,tip,ear.nose,6.37,3.71,CubFur);
            Petal(basePt+ear.nose*3.29,tip+ear.nose*1.84,ear.nose,3.82,1.69,CubBib);
            V horn=head+face.Project(s*14.61,13.43,-1.88);
            V bend=horn+face.Project(s*15.43,1.58,-3.63);
            V end=horn+face.Project(s*13.83,15.14+air*.92,1.12);
            Tuft(horn,horn+face.Project(s*7.07,-1.88,0),bend,6.91,.21,5.82,CubGold);
            Tuft(bend,bend+face.Project(s*6.38,11.31,0),end,5.83,1.18,1.04,CubGold);
            Tuft(V.Mix(bend,end,.37)+face.Project(5.22*s,.36,1.24),
                bend+face.Project(5.38*s,10.66,1.24),end,3.56,.48,.81,CubMilk);
            if(s>0)cubFleckA=end;else cubFleckB=end;
            V eye=head+face.Project(11.14*s,1.57,16.32);
            Oval(eye,face.Turn(.41*s,0,-.16*s),7.11,7.68,2.74,CubBib);
            V brow=head+face.Project(6.11*s,8.52,16.81);
            Tuft(brow,brow+face.Project(6.12*s,2.14,-1.02),brow+face.Project(10.19*s,4.59,-6.67),2.47,.47,.91,CubMark);
            if(shock>.06){
                V spark=hub+body.Project(s*20.27,-3.82,1.14);
                V z=spark+body.Project(s*17.93,-2.1,1.22)*shock;
                V back=z+body.Project(s*(-5.47),8.77,1.13)*shock;
                V edge=back+body.Project(20.72*s,-2.37,1.01)*shock;
                Line3(spark,z,2.44*shock,CubGold);
                Line3(z,back,2.33*shock,CubGold);
                Line3(back,edge,1.92*shock,CubGold);
                CubStar(edge,body.Turn(0,0,s*wave),4.82*shock,CubMilk);
            }
        }
        CubEyes(head,face,11.61,1.49,18.49,.44,4.95);
        V ring=muzzle+face.Project(0,-.26,10.51);
        for(int i=0;i<23;i++){
            double a=i*Ease.Tau/23;
            Round(ring+face.Project(4.24*Math.Sin(a),4.6*Math.Cos(a)-2.61,1.11+wave*Math.Cos(a)),1.37,CubGold);
        }
        Oval(head+face.Project(0,15.27,10.51),face,10.36,5.97,6.42,CubTip);
        V rune=head+face.Project(0,10.36,16.74);
        Line3(rune+face.Project(2.41,4.43,-1.41),rune-face.side*2.32,1.72,CubGold);
        Line3(rune-face.side*2.32,rune+face.side*2.32,1.36,CubGold);
        Line3(rune+face.side*2.32,rune+face.Project(-1.64,-4.68,1.32),1.64,CubGold);
        CubCrown(head+face.Project(0,19.43,3.39),face,.91);
        CubNeck(V.Mix(head,chest,.71),body,18.36,.96);
    }
}
#endif
