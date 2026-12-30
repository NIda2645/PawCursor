#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    double DragonSneeze()
    {
        return cubShow*Ease.Pulse(Ease.Fraction(cubTime*.207),.338,.069);
    }
    void DrakeFlame(V from,Axes a,double size)
    {
        if(size<.12)return;
        V to=from+a.Project(1.24,12.84,3.21)*size;
        V bend=from+a.Project(-3.37,8.34,.93)*size;
        Tuft(from,bend,to,5.27*size,1.13*size,.61*size,CubAccent);
        Tuft(from+a.nose*size*2.3,bend+a.nose*size*3.41,to,
            3.87*size,.43*size,.58*size,CubGold);
        Oval(from+a.nose*(4.01*size),a,2.51*size,3.32*size,1.86*size,CubMilk);
    }
    void EmberDrake()
    {
        double t=cubTime,u=Ease.Fraction(t*.207);
        double wind=Math.Sin(t*3.38)*cubWake;
        double flare=cubShow*Ease.Window(u,.173,.287,.396,.563);
        V trunk=V.Mix(hips,chest,.49);
        V basePt=hips-body.nose*9.41;
        V tail=basePt+body.Project(24.31+5.06*wind,10.81+7.66*wind,-28.93);
        V bend=basePt+body.Project(3.77,-13.42,-23.47);
        Tuft(basePt,bend,tail,10.57,.24,3.86,CubFur);
        for(int j=0;j<5;j++){
            V p0=V.Quad(basePt,bend,tail,.14+j*.166);
            V r=p0+body.up*(8.76-j);
            Tuft(r,r+body.Project(2,6,-3),r+body.Project(4.7,7.87-j*.56,-4.17),3.84,.27,.68,CubTip);
        }
        DrakeFlame(tail,body.Turn(0,.14,-.61+.23*wind),.98+.13*wind);
        cubFleckB=tail+body.up*8.11;
        Oval(trunk,body,20.88,18.93,20.17,CubFur);
        V throat=V.Mix(chest,head,.19);
        Tuft(hips,chest,throat,17.47,1.76,13.74,CubFur);
        for(int j=0;j<4;j++){
            double fraction=.16+j*.217;
            V scale=V.Mix(trunk,throat,fraction)+body.Project(0,-8.63+j*3,8.34);
            Oval(scale,body,14.86-j*.81,7.97,10.97,CubBib);
        }
        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;
            V joint=(i<2?chest:hips)+body.side*(s*10.32);
            V foot=AboveFloor(paws[i],4.71);
            V knee=V.Mix(joint,foot,.48)+body.Project(s*6.13,3.74,i<2?-6.16:4.14);
            Tuft(joint,knee,foot,i<2?6.81:9.54,1.47,5.92,CubFur);
            Axes toe=pawAxes[i];
            Oval(foot,toe,7.46,5.19,8.61,CubFur);
            for(int j=-1;j<=1;j++){
                V nail=AboveFloor(foot+toe.Project(j*3.81,-1.86,7.24-1.22*Math.Abs(j)),2.09);
                Oval(nail,toe,1.79,2.01,3.33,CubBib);
            }
        }
        for(int s=-1;s<=1;s+=2){
            // The membrane spans a flexible wrist and three jointed rays.
            // Folding narrows the span and brings the tips behind the body.
            double stroke=Math.Sin(t*7.51)*cubSwim;
            double spread=Ease.Limit(.31+.69*flare+.09*wind+.57*cubSwim);
            V shoulder=trunk+body.Project(s*12.52,6.73,-3.41);
            V joint=shoulder+body.Project(s*(4.62+15.36*spread),13.73+2.04*wind,-10.87);
            V wrist=joint+body.Project(s*(5.21+9.42*spread),14.87+5.27*flare+12.88*stroke,-4.56);
            V thumb=wrist+body.Project(s*3.41,6.16,-1.38);
            Tuft(wrist,wrist+body.up*5.71,thumb,2.78,.36,.64,CubBib);
            V previous=trunk+body.Project(s*13.71,2.34,-14.24);
            for(int j=0;j<3;j++){
                V tip=wrist+body.Project(s*(-10.73+6.34*j+spread*(8.2+8.16*j)),
                    -26.62+6.49*j+5.38*wind+9.41*stroke,-11.67-2.42*j+7.47*spread);
                V hollow=V.Mix(V.Mix(previous,tip,.5),wrist,.22);
                FoldFacet(wrist,previous,hollow,CubTip,1.26);
                FoldFacet(wrist,hollow,tip,CubTip,1.26);
                Line3(wrist,tip,1.63,CubFur);
                Round(tip,1.91,CubAccent);
                previous=tip;
            }
            Line3(shoulder,joint,3.61,CubFur);
            Line3(joint,wrist,3.04,CubFur);
            Round(wrist,3.73,CubFur);
        }
        Oval(head,face,24.11,20.16,21.13,CubFur);
        V nose=head+face.Project(0,-7.54,16.63);
        V jaw=nose-face.up*(6.53+4.43*p.mouth);
        Oval(jaw,face,13.27,5.11,10.81,CubBib);
        Oval(V.Mix(nose,jaw,.53),face,13.41,3.92+2.31*p.mouth,11.46,CubMark);
        Oval(nose,face,15.39,8.44,11.83,CubBib);
        for(int s=-1;s<=1;s+=2){
            V ear=head+face.Project(15.81*s,3.42,-1.74);
            V earTip=ear+face.Project(15.91*s,10.74+1.92*wind,-6.31);
            Tuft(ear,ear+face.Project(s*14.01,1.74,-4.12),earTip,8.27,1.33,1.27,CubFur);
            Tuft(ear+face.nose*6.27,ear+face.Project(s*13.54,1.02,3.52),earTip,
                4.86,.46,.87,CubTip);
            V horn=head+face.Project(13.54*s,11.69,-3.12);
            V end=horn+face.Project(3.32*s,18.91,-13.81);
            V curl=horn+face.Project(10.73*s,14.71,-1.34);
            Tuft(horn,curl,end,7.22,.59,1.04,CubMark);
            Round(V.Quad(horn,curl,end,.39),5.34,CubGold);
            V eye=head+face.Project(11.56*s,2.44,18.53);
            Oval(eye,face.Turn(.47*s,-.11,.26*s),7.57,7.48,2.61,CubGold);
            V nostril=nose+face.Project(6.28*s,1.64,10.41);
            Oval(nostril,face.Turn(.16*s,-.17,-.31*s),1.78,2.21,1.52,CubMark);
            V fang=nose+face.Project(10.31*s,-3.98,7.75);
            Tuft(fang,fang-face.up*2.56,fang+face.Project(s*.74,-5.49,1.84),
                1.96,.23,.52,CubShine);
            for(int j=0;j<3;j++){
                V mark=head+face.Project((18.21+2.24*j)*s,-5.14+2.61*j,13.86-1.76*j);
                Round(mark,2.37-j*.44,CubAccent);
            }
        }
        CubEyes(head,face,11.93,2.41,20.74,.42,5.93);
        if(!CubHat){
            for(int j=0;j<3;j++){
                V crest=head+face.Project(0,15.82,10.31-j*9.16);
                Tuft(crest,crest+face.Project(0,9,-1.87),crest+face.Project(0,10.68,-7.63),
                    5.24,.17,1.14,CubAccent);
            }
        }else CubCrown(head+face.Project(0,19.24,2.41),face,.94);
        CubNeck(V.Mix(head,chest,.74),body,17.14,.93);
        cubFleckA=nose+face.nose*11.42;
        for(int j=0;j<4;j++){
            double f=(u-.311-.023*j)/.168;
            if(f<=0||f>=1)continue;
            double scale=(1.14-.15*j)*Math.Sin(f*Math.PI)*cubShow;
            if(scale<.08)continue;
            V spark=nose+face.Project((j%2==0?1:-1)*(4.76+4.61*f),.48+11.97*f*f,10.59+29.31*f);
            DrakeFlame(AboveFloor(spark,5.38*scale),face.Turn(0,.71-.89*f,.31*wind),scale);
            if(j==0)cubFleckA=spark;
        }
    }
}
#endif
