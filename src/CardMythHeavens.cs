#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void SolarCrow()
    {
        double t=cubTime;
        double flash=.5+.5*Math.Sin(t*7.3);
        double open=cubShow*(.7+.3*flash);
        // The centre foot takes a half-step between the two outer toes.
        // The ankle folds back in flight.
        V basePt=(pawCenters[2]+pawCenters[3])*.5;
        double fold=Ease.Limit(1-p.ground);
        basePt=AboveFloor(basePt+body.Project(0,1+2.3*open,8-6*fold),2);
        V ankle=V.Mix(hips,basePt,.6)-body.nose*2.41;
        Line3(hips,ankle,3.71,CubFur);Line3(ankle,basePt,1.78,CubAccent);
        for(int j=-1;j<=1;j++){
            V end=AboveFloor(basePt+body.Project(j*3.44,-.54,7.84-2*Math.Abs(j)),1.38);
            Line3(basePt,end,1.49,CubAccent);
            Round(end+body.nose*.73,1.07,CubWarm);
        }
        // The sun wheel sits behind the shoulders in a fixed 3D plane.
        // The longer sun rays sit outside the eye line in the resting pose.
        double wake=.3+.7*cubWake;
        double r=(29.86+4.86*open)*wake;
        V sun=V.Mix(chest,head,.52)-body.nose*24.73+body.up*4.8;
        Axes rim=body.Turn(.08*Math.Sin(t*1.8),-.14,0);
        for(int i=0;i<48;i++){
            double a=i*Ease.Tau/48+.26*t;
            V u=rim.Project(Math.Sin(a),Math.Cos(a),0);
            V q=sun+u*r;
            V next=sun+rim.Project(Math.Sin(a+Ease.Tau/48),Math.Cos(a+Ease.Tau/48),0)*r;
            Line3(AboveFloor(q,2),AboveFloor(next,2),1.92,CubAccent);
            if(i%6!=0)continue;
            V peak=q+u*((i%12==0?8.26:4.28)+open*7.53)*wake;
            Tuft(q,q+u*5+rim.side*1.27,peak,2.75,.31,1.06,CubWarm);
            if(i==6)cubFleckA=peak;
            if(i==30)cubFleckB=peak;
        }
        for(int s=-1;s<=1;s+=2){
            V tail=hips+body.Project(8*s,3,-12);
            double wave=Math.Sin(t*2.7+s*.66)*cubWake;
            V bend=tail+body.Project(9*s,-7,-22);
            V plume=tail+body.Project((22+wave*3.63)*s,9+8*wave+open*8,-31+wave*3.45);
            Tuft(tail,bend,plume,4.21,1.08,1.53,CubTip);
            Petal(V.Mix(plume,bend,.62),plume+body.up*7,body.nose,4.67,3.84,CubAccent);
            Round(plume+body.nose*3.2,2.58,CubMilk);
        }
        if(!CubHat){
            V start=CubHead(0,13,-1);
            for(int j=-1;j<=1;j++){
                V curl=CubHead(8.4*j,20.6-2*Math.Abs(j)+3.2*open,-9-3*j);
                Tuft(start,CubHead(4*j,20+j,3),curl,3.65,.61,1.03,j==0?CubAccent:CubTip);
            }
        }
    }

    void PeaceBaize()
    {
        double t=cubTime;
        double flow=Math.Sin(t*2.63)*cubWake;
        double sc=headSize*(1-.39*p.tuck);
        for(int s=-1;s<=1;s+=2){
            // Ridged ram horns curl out, then in towards the cheeks.
            V hub=CubHead(20.4*s,11.89,1.39);
            for(int i=0;i<=30;i++){
                double u=i/30.0,a=2.96-6.14*u;
                double r=(11-6.97*u)*sc;
                V q=hub+face.Project(s*r*Math.Cos(a),r*Math.Sin(a),5.7*u*sc);
                double size=(5.26-3.53*u)*sc;
                Round(AboveFloor(q,size),size,i>24?CubMilk:CubTip);
            }
            // The soft beard is attached to the jaw, while the ends
            // roll inwards to form loops when the forehead eye opens.
            V cheek=CubHead(12.8*s,-6.3,11.67);
            V center=cheek+face.Project(s*(19+1.79*flow),-2.18+3*flow+3*cubShow,-.24)*sc;
            V low=center-face.up*5.3*sc;
            Tuft(cheek,cheek+face.Project(8*s,-12,4)*sc,low,2.38,-.14,1.92,CubBib);
            for(int i=0;i<=16;i++){
                double u=i/16.0,r=(5.31-1.94*u)*sc;
                double angle=u*(3.75+2.89*cubShow);
                V w=center+face.Project(s*Math.Sin(angle)*r,-Math.Cos(angle)*r,u*sc);
                Round(AboveFloor(w,1.83),1.92-.79*u,CubBib);
                if(i==16){
                    Round(AboveFloor(w,1.9),1.93,CubGold);
                    if(s>0)cubFleckA=w;else cubFleckB=w;
                }
            }
            for(int j=0;j<4;j++){
                V ruff=CubHead(s*(16-j*3.14),-8.3-.91*j,1.98+j*2.05);
                V tip=ruff+face.Project(s*(7-1.57*j),-11.73-1.24*j+flow,-3.2);
                Tuft(ruff,ruff+face.Project(s*6.72,-5.2,5.4),tip,6.36,1.46,1.67,j==0?CubFur:CubBib);
            }
        }
        // Jade eyelids part around a tiny ruby with a vertical pupil.
        double eye=Ease.Smooth(cubShow)*cubWake;
        V jewel=CubHead(0,9.18,14.03);
        Axes tilt=face.Turn(0,-.47,0);
        if(eye>.045){
            Oval(jewel+tilt.nose*1.27,tilt,4.27,.43+3.19*eye,1.54,CubTip);
            Oval(jewel+tilt.nose*2.42,tilt,1.87+1.58*eye,.33+2.74*eye,.94,CubAccent);
        }else Tuft(jewel+tilt.Project(-3.43,.47,2.1),jewel+tilt.Project(0,-1.48,2.87),
            jewel+tilt.Project(3.43,.47,2.1),.42,.11,.42,CubMark);
        if(eye>.15){
            Oval(jewel+tilt.nose*3.24,tilt,1.52*eye,2.57*eye,.76,CubMark);
            Round(jewel+tilt.Project(-.75,1.13,3.98),.92*eye,CubShine);
        }
        V root=hips+body.Project(0,2,-12);
        V cloud=root+body.Project(-26+5*flow,9+10*cubWake,-14+4*flow);
        Tuft(root,root+body.Project(-17,-9,-16),cloud,4.64,.27,4.65,CubTip);
        for(int i=-1;i<=1;i++){
            V end=cloud+body.Project(i*8+2.23*flow,14-4*i*i,2.51*i);
            Tuft(cloud,V.Mix(cloud,end,.62)+body.side*5,end,5.06,1.84,3.16,i==0?CubFur:CubBib);
        }
    }
}
#endif
