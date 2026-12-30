#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void WindHorse()
    {
        double t=cubTime;
        double air=Ease.Ramp(p.offset.y,0,18),lift=Math.Max(air,cubShow);
        double flap=(.52+.48*Math.Sin(t*6.46))*lift;
        double wave=Math.Sin(t*2.37)*cubWake;
        // A narrow bridge runs into the soft end of the muzzle. The mouth
        // and nostrils move with the same axis even during a head roll.
        V nose=CubHead(0,-8.61,20.33);
        Axes jaw=face.Turn(0,.31,0);
        Tuft(CubHead(0,1.7,13.73),CubHead(0,-3.21,20.25),nose,5.83,.22,6.32,CubFur);
        Oval(nose,jaw,7.61,5.48,6.21,CubBib);
        Oval(nose-face.up*(3.66+1.41*p.mouth),jaw,5.84,2.45,4.46,CubBib);
        for(int s=-1;s<=1;s+=2){
            V spot=nose+jaw.Project(s*4.62,1.22,4.82);
            Oval(spot,jaw.Turn(0,.17,-s*.55),.87,1.14,.67,CubDark);
            V root=V.Mix(chest,hips,.352)+body.Project(11*s,4,-2);
            V elbow=root+body.Project(s*(11+6*lift),10+flap*9,-12+8*flap);
            // The leading edge and long primaries fold behind the shoulder.
            // Shorter feathers overlap their roots, making a second tier.
            Tuft(root,root+body.Project(s*2,12,-3),elbow,5.88,.28,4.39,CubShine);
            for(int j=0;j<5;j++){
                double u=j*.25;
                double reach=(22-u*14)*(1-.45*p.tuck);
                V tip=elbow+body.Project(s*(reach+lift*5),13+15*flap-u*31-13*(lift-flap),
                    -18+u*8-5*lift);
                V start=V.Mix(elbow,root,u*.77);
                V bend=V.Mix(start,tip,.5)+body.Project(s*1.46,-3,-2.3);
                Tuft(start,bend,tip,4.49,1.62,1.21,j%2==0?CubShine:CubBib);
                if(j<3)Tuft(V.Mix(start,tip,.72),V.Mix(bend,tip,.71),tip,
                    2.53,.17,1.21,j==0?CubAccent:CubTip);
                if(j==0){if(s>0)cubFleckA=tip;else cubFleckB=tip;}
            }
            for(int j=0;j<3;j++){
                V end=elbow+body.Project(s*(8-1.83*j),-4*j,1.38);
                Tuft(root+body.nose*2.48,V.Mix(root,elbow,.45)+body.nose*3.02,end,
                    4.27,1.72,1.67,j==1?CubTip:CubFur);
            }
        }
        for(int i=0;i<4;i++){
            V hoof=pawCenters[i]+body.Project(0,-.45,1.91);
            Oval(AboveFloor(hoof,3.85),body,5.61,3.85,6.25,CubDark);
        }
        // A woven forelock continues into a loose mane on the far side.
        for(int j=0;j<5;j++){
            int paint=j%3==0?CubAccent:j%3==1?CubTip:CubMark;
            V start=CubHead(0,15,-3-j*1.39);
            V end=CubHead(12+j*1.5+wave,7.5-3.51*j,-1.24-3.24*j);
            V bend=CubHead(13+j*2.12+wave,20-j*2.58,-7-j*.92);
            Tuft(start,bend,end,5.81,2.12,.92,paint);
        }
        if(!CubHat){
            Tuft(CubHead(0,13,4),CubHead(-8,18,17),CubHead(-11,8,13),4.73,1.86,1.29,CubTip);
            Tuft(CubHead(5,15,4),CubHead(-2,20,13),CubHead(-3.41,9.41,16),5.44,.88,1.27,CubAccent);
        }
        V rootTail=hips+body.Project(0,4,-12);
        for(int j=0;j<3;j++){
            double swing=Math.Sin(t*2.24-.44*j)*cubWake;
            double fall=(1-lift)*(1-.55*p.tuck);
            V bend=rootTail+body.Project(20+j*4+2*swing,24+5*swing-j*3,-33);
            V tip=AboveFloor(rootTail+body.Project(30+6*swing-j*5,
                3+9*lift-12*fall-3.77*j+4*swing,-36+j*6),2.81);
            int dye=j==1?CubTip:j==2?CubMark:CubAccent;
            Tuft(rootTail,bend,tip,4.96,1.28,1.78,dye);
            V lockEnd=AboveFloor(tip+body.Project(3.12+4.63*swing,-7.74+2*lift,-1.23),1.66);
            Tuft(V.Quad(rootTail,bend,tip,.8),V.Mix(tip,lockEnd,.35),lockEnd,3.53,.17,.73,dye);
        }
    }

    void DreamTapir()
    {
        double t=cubTime,breath=(.5+.5*Math.Sin(t*3.12))*cubWake;
        double curl=cubShow*(.67+.33*Math.Sin(t*5.22));
        // The trunk turns up to draw a tiny wandering dream toward its tip.
        V bridge=CubHead(0,-3.13,17.88);
        V elbow=CubHead(.86*breath+1.23*curl,-6.61-1.35*curl,21.28);
        V end=CubHead(1.41*breath+7.86*curl,-8.13+5.41*curl,23.46+4.12*curl);
        Tuft(bridge,CubHead(-1,-4.27,22.84),elbow,5.28,.2,3.88,CubFur);
        Tuft(elbow,CubHead(1.1+4.31*curl,-8.32-3.84*curl,23.1+2.26*curl),end,4.14,.4,3.56,CubFur);
        Axes tip=face.Turn(.32,-.42-.48*curl,-.12);
        Oval(end,tip,4.27,3.05,2.6,CubTip);
        for(int s=-1;s<=1;s+=2){
            Round(end+tip.Project(1.86*s,.37,2.59),.91,CubMark);
            V headWing=CubHead(18*s,.35,-1.58);
            for(int i=0;i<3;i++){
                V plume=headWing+face.Project(s*(9-i),6-5*i+1.64*breath,-4+i);
                Tuft(headWing,V.Mix(headWing,plume,.5)-face.up*3,plume,4.51,.85,1.27,i==1?CubTip:CubMark);
            }
        }
        // Each fleecy puff spirals in, shrinks, then disappears. The next
        // one starts at a different height, keeping the face unobstructed.
        for(int j=0;j<3;j++){
            double u=Ease.Fraction(t*.57+j/3.0);
            double k=Ease.Window(u,0,.19,.63,.987)*cubShow;
            if(k<.16)continue;
            V q=end+face.Project(38,-5.51+4.13*Math.Sin(u*8+j),8.16)*(1-u);
            Round(q,4.89*k,CubShine);Round(q+face.Project(-4.11,1.17,0)*k,3.23*k,CubMint);
            Round(q+face.Project(4.36,-.48,-.65)*k,3.63*k,CubShine);
        }
        V tailRoot=hips+body.Project(0,4,-11);
        V tuft=tailRoot+body.Project(-26-6*breath,13+3*breath,-12);
        Tuft(tailRoot,tailRoot+body.Project(-18,-7,-15),tuft,3.46,.45,2.12,CubMark);
        // A small crescent at the tail.
        for(int i=0;i<=20;i++){
            double u=i*.05,a=u*4.66-2.33;
            V q=tuft+body.Project(2.8-7.84*Math.Cos(a),5.27+8*Math.Sin(a),0);
            double r=.84+3.44*Math.Sin(Math.PI*u);
            Round(AboveFloor(q,r),r,CubAccent);
        }
        cubFleckA=tuft+body.up*13;cubFleckB=end+face.side*15;
    }
}
#endif
