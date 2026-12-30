#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Each ribbon of the fountain leaves the blowhole, opens into a bow
    // and breaks into drops. A hat moves the jet back along the spine.
    void RainbowJet(V source,int s,double swell)
    {
        double t=cubTime,phase=Ease.Fraction(t*1.47+.24*s);
        double high=10.75+swell*(21.5+3.17*Math.Sin(t*6.4));
        double reach=6.7+22*swell;
        for(int n=0;n<4;n++){
            V start=source+face.Project(s*(.7+n*.56),0,0);
            V bend=source+face.Project(s*(7.86+n*.64),high*(1.43+n*.14),-.9);
            V end=source+face.Project(s*(reach+2.73*n),high*(.29+.039*n),-3);
            int ink=n==0?CubCool:n==1?CubMint:n==2?CubGold:CubTip;
            if(swell>.045){
                double r=.69+1.08*swell;
                V previous=start;
                for(int i=1;i<=24;i++){
                    V point=V.Quad(start,bend,end,i/24.0);
                    Line3(previous,point,r*(.93+i*.004),ink);
                    previous=point;
                }
                if(n%2==1){
                    double u=Ease.Fraction(phase+n*.21);
                    V drop=end+((end-bend)*(.42*u)-face.up*(u*u*3.6))*swell;
                    Round(drop,(1.1+1.35*(1-u))*swell,ink);
                }
            }
            if(n==3){
                if(s>0)cubFleckA=end;else cubFleckB=end;
            }
        }
    }

    void SkyWhale()
    {
        double t=cubTime,wave=cubWake*Math.Sin(t*2.71);
        double swell=cubShow*Ease.Ramp(cubWake,.11,.72);
        double air=Ease.Ramp(p.offset.y,0,12);
        // The billowy cloud follows the underside. Lower puffs peek around
        // the front flippers, leaving room for the moving tips to reach out.
        V belly=V.Mix(chest,head,.47);
        V cloud=V.Mix(chest,hips,.32)+body.Project(0,-19,2);
        Oval(AboveFloor(cloud,6.7),body,30.2,6.73,27.51,CubAccent);
        for(int i=0;i<9;i++){
            double a=Ease.Tau*i/9;
            double radius=8.62+2.18*Math.Sin(a*3.83+.56*wave);
            V q=cloud+body.Project(24*Math.Sin(a),1.52*Math.Cos(a*3+wave),23.92*Math.Cos(a));
            Round(AboveFloor(q,radius),radius,i%4==1?CubAccent:CubBib);
        }
        V tailRoot=V.Mix(hips,chest,.3)-body.nose*8;
        V fluke=tailRoot+body.Project(-16-6*wave,16+9*wave+7*swell,-28+6*wave);
        Tuft(tailRoot,tailRoot+body.Project(-9,-4,-28),fluke,13.27,.67,5.24,CubFur);
        Axes fork=body.Turn(.17*wave,-.24-.38*air,-.33+.27*wave);
        for(int s=-1;s<=1;s+=2){
            V end=fluke+fork.Project(17.72*s,10.22+2.34*s*wave,-9);
            Tuft(fluke,fluke+fork.Project(s*10.87,-1,-11),end,4.53,3.15,1.84,CubFur);
            Round(end-fork.up*2.76,2.64,CubAccent);
        }
        Oval(V.Mix(chest,hips,.54),body,23.7,18.75,30.47,CubFur);
        Oval(belly,body,25.37,20.68,23.44,CubFur);
        Oval(head,face,27.21,22.36,24.2,CubFur);
        V chin=head+face.Project(0,-8.79,2.37);
        Oval(chin,face,25.07,14.46,22.23,CubBib);
        CubEyes(head,face,13.61,1.28,20.84,.46,4.79);
        CubSmile(head+face.Project(0,-4.61,24.57),face,4.93);
        for(int side=-1;side<=1;side+=2){
            V blush=head+face.Project(side*18.47,-3.26,17.5);
            Oval(blush,face.Turn(.63*side,-.12,0),4.46,2.42,1.36,CubTip);
            V root=V.Mix(chest,head,.27)+body.Project(20.48*side,-.47,1.61);
            V tip=paws[side==1?0:1]+body.Project(side*(10.3+3.78*swell),4+6*swell+3*wave,-2.4);
            tip=V.Mix(tip,Place(new V(side*10.23,10.64,51.11)),p.stretch);
            V mid=V.Mix(root,tip,.54)+body.Project(5.81*side,3.48,3.85);
            Tuft(root,mid,tip,7.19,1.33,3.05,CubFur);
            for(int j=0;j<3;j++){
                double x=(12.44+j*4.84)*side;
                double y=10.6+j*.58;
                double z=Math.Sqrt(Math.Max(.03,1-x*x/(27.21*27.21)-y*y/(22.36*22.36)))*24.23;
                Round(head+face.Project(x,y,z),1.87-.12*j,CubAccent);
            }
        }
        CubStar(head+face.Project(0,10.7,21.47),face.Turn(0,-.46,.21),4.21,CubMilk);
        V hole=head+face.Project(0,CubHat?20.1:22.06,CubHat?-11.32:-2.71);
        Oval(hole,face,4.53,1.61,3.06,CubAccent);
        for(int sign=-1;sign<=1;sign+=2)RainbowJet(hole,sign,swell);
        // The whale has a broad skull. A floating crown already leaves
        // a gap above it, so keep that one a little closer at full swell.
        headSize=look.CardHead==8?1.17:1.36;
        CubClothes(head+face.Project(0,-17.5,1.4),face.Turn(0,.095,0),23.94,1.07);
    }

    void WindGriffin()
    {
        double t=cubTime;
        double flare=Math.Max(.64*Ease.Ramp(p.offset.y,3,13),cubShow);
        double flap=flare*(.76+.24*Math.Sin(t*6.18));
        if(CardState=="pounce")flap*=1-.81*Ease.Ramp(p.offset.y,17,35);
        // The hinged upper bill hooks over the shorter jaw.
        for(int i=0;i<=12;i++){
            double u=i/12.0;
            V q=CubHead(0,-2.62-5.11*u*u*u,15.87+9.58*Math.Sin(1.66*u));
            Oval(q,face.Turn(0,1.37*u*u,0),6.33-5.01*u,4.31-2.96*u,2.48,CubGold);
        }
        Oval(CubHead(0,-6.15-2.5*p.mouth,17.2),face.Turn(0,.21+.29*p.mouth,0),
            4.42,2.71,5.78,CubWarm);
        for(int s=-1;s<=1;s+=2){
            Round(CubHead(s*3.44,-1.44,20.07),.92,CubMark);
            for(int i=0;i<4;i++){
                V r=CubHead(s*14,5.6-3.87*i,-.86);
                V end=r+face.Project(s*(15-i*1.82),-5.27-2.92*i,-9+3.51*i);
                Tuft(r,r+face.Project(s*7.51,-4.35,5.31),end,5.82,1.23,1.36,i%2==1?CubBib:CubFur);
            }
            // Shorter copper coverts lift away to reveal the large
            // fan of dark flight feathers with turquoise outer vanes.
            V root=V.Mix(chest,hips,.34)+body.Project(11*s,7,-3.2);
            V shoulder=root+body.Project(s*(8+6*flap),6+13*flap,-8.53);
            V joint=shoulder+body.Project(s*(3.21+12.82*flap),6.83+6.61*flap,-10.53);
            Tuft(root,shoulder,joint,6.84,.74,5.06,CubTip);
            for(int j=0;j<6;j++){
                double u=j*.2;
                V a=V.Mix(joint,root,.61*u);
                V end=joint+body.Project(s*((10+21*flap)*(1-.45*u)-6.18*u),
                    -28*u+12.11+flap*(21.32-24*u),-19.32+5.9*u+5.81*flap);
                V ctrl=V.Mix(a,end,.5)+body.Project(s*(1+3*flap),-5.67,-1.72);
                Tuft(a,ctrl,end,5.61,1.14,1.37,j%2==0?CubAccent:CubMark);
                V spot=V.Mix(end,ctrl,.26);
                Round(spot+body.nose*2.13,1.55,CubGold);
                Tuft(a+body.nose*2.34,ctrl+body.nose*3.79,V.Mix(ctrl,end,.34)+body.nose*3,
                    5.68,.13,1.61,j%2==0?CubTip:CubGold);
                if(j==0){if(s>0)cubFleckA=end;else cubFleckB=end;}
            }
            for(int k=0;k<3;k++){
                V end=V.Mix(shoulder,joint,.34*k)+body.Project(s*3,-4.74,4.47);
                Tuft(root+body.nose*2,shoulder+body.nose*3.04,end,5.28,1.17,2.14,CubFur);
            }
            // The golden forefeet have three dark, separately anchored claws.
            int leg=s==1?0:1;
            var paw=pawAxes[leg];
            V at=pawCenters[leg];
            Oval(AboveFloor(at,4.95),paw,5.91,4.94,7.54,CubGold);
            for(int k=-1;k<=1;k++){
                V claw=AboveFloor(at+paw.Project(k*3.19,-1.81,6.83-1.08*Math.Abs(k)),1.68);
                Oval(claw,paw,1.42,1.36,2.64,CubMark);
            }
        }
        double wag=Math.Sin(t*3.26)*cubWake;
        V baseTail=hips-body.nose*10.36;
        V tip=baseTail+body.Project(39+5.31*wag,3.51+5*wag+(3.1+6.71*flap)*cubWake,-8.3-9.1*wag);
        Tuft(baseTail,baseTail+body.Project(32,-16,-21),tip,3.97,-.34,2.58,CubTip);
        for(int j=-1;j<=1;j++){
            V plume=tip+body.Project(6.31*j+3.24*wag,15.62-3.2*Math.Abs(j),-2+6.32*wag);
            Tuft(tip,V.Mix(tip,plume,.54)+body.side*3.42,plume,3.61,2.4,1.51,j==0?CubAccent:CubMark);
        }
    }
}
#endif
