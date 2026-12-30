#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void LionEye(int s,double twitch)
    {
        // A round paper eye rolls inside its painted ring. The furry lid
        // compresses the iris and closes to a smiling arc on the downbeat.
        Axes f=face.Turn(.31*s,-.08,.11*s);
        double wink=Ease.Pulse(Ease.Fraction(cubTime*.207),.331+s*.019,.037)*cubShow;
        double open=Ease.Limit(p.open*(1-p.happy)*(1-wink));
        V eye=head+face.Project(12.67*s,4.91,16.37);
        Oval(eye,f,12.17,12.37,5.91,CubMark);
        Oval(eye+f.nose*1.27,f,11.29,11.28,5.98,CubGold);
        Oval(eye+f.nose*2.94,f,10.43,10.51,5.32,CubBib);
        V lid=eye+f.nose*7.71;
        if(open>.13){
            V pupil=lid+f.Project(1.23*irisX-.71*s+1.77*twitch,1.25*irisY,.17);
            Oval(pupil,f,8.02,8.46*open,3.15,CubDark);
            Oval(pupil+f.nose*1.28,f,6.87,7.22*open,2.78,CubAccent);
            Oval(pupil+f.nose*2.34,f,5.66,5.94*open,2.62,CubDark);
            if(open>.49){
                Round(pupil+f.Project(-1.9,2.39*open,4.31),2.06,CubShine);
                Round(pupil+f.Project(2.62,-2.14*open,4.29),1.22,CubShine);
            }
        }else{
            Tuft(lid-f.side*6.63,lid+f.up*6.81+f.nose*1.58,lid+f.side*6.63,1.54,.14,1.53,CubDark);
        }
        double lift=2.48*open+2.77*cubShow;
        V brow=eye+f.Project(s*2.21,9.23+lift,2.49);
        for(int i=0;i<=12;i++){
            double u=i/12.0;
            V curl=brow+f.Project(s*(13.13*u-9.21),4.56*Math.Sin(3*u)+2.73*twitch*s,-5.3*u);
            Round(curl,3.32+1.25*u,CubBib);
        }
        V tuft=brow+f.Project(s*6.43,1.17+2.73*twitch*s,-4.14);
        Round(tuft,5.81,CubBib);
        Round(tuft+f.nose*4.36,2.97,CubTip);
        Round(tuft+f.nose*6.65,1.51,CubBib);
    }

    void LionChomp(double t)
    {
        double cycle=Ease.Fraction(t*.207);
        double munch=Ease.Pulse(cycle,.25,.084)+.83*Ease.Pulse(cycle,.421,.079);
        double gap=Ease.Limit(.17*cubWake+.69*p.mouth+.87*cubShow*munch);
        V pivot=head+face.Project(0,-11.51,11.23);
        Axes jaw=face.Turn(0,.57*gap,0);
        V chin=pivot+jaw.Project(0,-3.73,9.28);
        Oval(pivot+face.Project(0,-1.2-2.53*gap,6.47),face,14.82,4.27+4.41*gap,8.88,CubDark);
        Oval(chin,jaw,16.61,4.83,10.12,CubFur);
        Oval(chin+jaw.up*2.28,jaw,14.24,3.23,8.57,CubMark);
        Oval(chin+jaw.Project(0,3.32,4.35),jaw,8.64,2.11,5.01,CubTip);
        for(int j=-2;j<=2;j++){
            V root=chin+jaw.Project(5.84*j,-2.18,5.85-.71*j*j);
            V tip=root+jaw.Project(1.08*Math.Sin(t*4.82)*cubWake,-8.64+j*j,-2.37);
            Tuft(root,root-jaw.up*6.27+jaw.nose*2.21,tip,3.61,.42,1.63,CubBib);
        }
        for(int s=-1;s<=1;s+=2){
            V lip=head+face.Project(7.81*s,-7.09,21.25);
            Oval(lip,face,9.04,4.11,6.71,CubBib);
            Oval(lip+face.Project(s*2.06,-3.06,1.51),face,2.23,3.46,2.22,CubShine);
            Oval(lip+face.Project(s*3.51,1.83,4.14),face,2.46,1.32,1.93,CubGold);
        }
        V nose=head+face.Project(0,-3.81,23.29);
        Oval(nose,face,7.71,4.31,5.08,CubTip);
        for(int s=-1;s<=1;s+=2){
            V nostril=nose+face.Project(s*3.14,-.17,3.94);
            Oval(nostril,face,2.31,1.73,1.48,CubMark);
        }
        Round(nose+face.Project(-.63,1.79,4.37),.99,CubShine);
        // Draw in a bunch of greens, snap shut, then toss a tiny sycee.
        double bite=Ease.Ramp(cycle,.224,.331);
        double size=Ease.Ramp(cubShow,.04,.69)*(1-bite*.8)*Ease.Ramp(cycle,.361,.288);
        if(size>.04){
            V basePt=chin+face.Project(0,5.28,8.16+4.81*size);
            for(int j=-2;j<=2;j++){
                V edge=basePt+face.Project(7.56*j,2.17-1.67*j*j,15.69)*size;
                Petal(basePt,edge,face.up,6.21*size,3.42*size,j%2==0?CubCool:CubMint);
                Line3(basePt,V.Mix(basePt,edge,.82)+face.up*size*2.97,1.02*size,CubMilk);
            }
        }
        double flight=Ease.Ramp(cycle,.363,.563);
        double gift=cubShow*Ease.Window(cycle,.357,.411,.489,.567);
        if(gift>.027){
            V sycee=head+face.Project(-33.42*flight,-12.91+4*flight*(1-flight)*6.42-18*flight*flight,31.34+25.93*flight);
            Axes tilt=face.Turn(-.4*flight,.18,flight*.39);
            Oval(sycee,tilt,10.67*gift,5.1*gift,6.16*gift,CubGold);
            Oval(sycee+tilt.up*3.32*gift,tilt,6.87*gift,4.69*gift,5.65*gift,CubMilk);
            for(int sign=-1;sign<=1;sign+=2){
                V high=sycee+tilt.Project(sign*11.35,6.53,.15)*gift;
                Tuft(sycee,sycee+tilt.side*(sign*10.12*gift),high,3.62*gift,0,2.11*gift,CubGold);
            }
            Round(sycee+tilt.Project(-2.21,4.27,5.33)*gift,1.52*gift,CubShine);
            cubFleckA=sycee;
        }
    }

    void FestivalLion()
    {
        double t=cubTime;
        double twitch=Math.Sin(t*9.47)*cubShow;
        double bob=Math.Sin(t*3.6)*cubWake;
        Spine();
        for(int i=0;i<4;i++){
            DrawLeg(i);
            V ankle=AboveFloor(paws[i]+body.up*3.46,5.25);
            Oval(ankle,pawAxes[i],7.41,4.22,8.46,CubBib);
            Oval(ankle+pawAxes[i].up*2.98,pawAxes[i],7.11,2.73,7.52,CubGold);
            V shoe=AboveFloor(pawCenters[i]+pawAxes[i].nose*1.51,4.67);
            Oval(shoe,pawAxes[i],6.71,4.77,8.43,CubFur);
            Oval(shoe+pawAxes[i].nose*5,pawAxes[i],5.13,3.33,4.62,CubTip);
        }
        V tailRoot=hips+body.Project(0,1.37,-13.4);
        V pom=tailRoot+body.Project(12.56+6.27*bob+8.01*twitch,15.84+2.4*bob+3.71*cubShow,-11.32);
        Tuft(tailRoot,tailRoot+body.Project(11.35,1.54,-12.8),pom,6.84,0,4.53,CubTip);
        Round(pom,9.42,CubBib);
        for(int k=0;k<5;k++){
            double a=k*Ease.Tau/5;
            Round(pom+body.Project(6.89*Math.Sin(a),6.89*Math.Cos(a),-4.27),4.17,CubFur);
        }
        Round(pom-body.nose*8.92,4.11,CubGold);
        cubFleckA=pom;
        // Scalloped costume follows the arched spine. Each layer hangs
        // from its own moving point and remains visible from the back.
        for(int j=0;j<3;j++){
            V core=V.Mix(chest,hips,.14+j*.36);
            for(int i=0;i<=8;i++){
                double a=(i-4)*.41;
                V dir=body.side*Math.Sin(a)+body.Transform(back)*Math.Cos(a);
                V scallop=core+dir*(14.79+stand*2.63);
                Round(scallop,5.27,j==1?CubGold:CubBib);
                Round(scallop+body.Transform(forward)*2.71+dir*.95,4.67,j==1?CubAccent:CubFur);
            }
        }
        Oval(head,face,26.69,21.48,20.49,CubFur);
        for(int s=-1;s<=1;s+=2){
            Axes ear=face.Turn(s*.39,.12,s*(-.73+.19*bob+.27*twitch*s));
            V baseEar=head+face.Project(21.18*s,12.74,-7.51);
            V tip=baseEar+ear.up*6.1;
            Oval(tip,ear,10.76,11.42,6.57,CubFur);
            Oval(tip+ear.nose*3.99,ear,8.36,9.14,4.27,CubGold);
            Oval(tip+ear.nose*6.78,ear,5.92,6.77,2.57,CubAccent);
            for(int j=-2;j<=2;j++){
                double a=j*.58;
                V cap=tip+ear.Project(Math.Sin(a)*9.34,Math.Cos(a)*9.86,.17);
                Round(cap,3.84,CubBib);
            }
            for(int j=0;j<3;j++){
                V cheek=head+face.Project(s*(24.31-1.72*j),4.85-8.84*j,5.16+.91*j);
                Round(cheek,8.23,CubBib);
                Round(cheek+face.Project(s*5.79,0,3.19),4.16,j==1?CubAccent:CubTip);
                Round(cheek+face.Project(s*7.56,0,5.59),1.76,CubMilk);
            }
            LionEye(s,twitch);
            V tassel=head+face.Project(s*23.39,-10.88,5.72);
            V knot=tassel+face.Project(s*(1.74+2.1*bob)+4.26*twitch,-6.77,0);
            Line3(tassel,knot,1.69,CubMark);Round(knot,3.69,CubGold);
            V end=AboveFloor(knot+face.Project(3.87*twitch,-8.22,0),3.37);
            Tuft(knot,knot-face.up*4.91,end,1.82,.9,3.58,CubFur);
        }
        V mirror=head+face.Project(0,15.21,16.86);
        Axes gem=face.Turn(0,-.55,0);
        Oval(mirror,gem,7.71,7.96,3.66,CubGold);
        Oval(mirror+gem.nose*2.3,gem,5.91,6.13,2.88,CubAccent);
        Round(mirror+gem.nose*4.72,2.77,CubMint);
        cubFleckB=mirror;
        if(!CubHat){
            V top=head+face.Project(1.73*bob,26.23+1.81*twitch,-1.97);
            Round(top,8.41,CubFur);
            Round(top+face.up*5.93,4.08,CubGold);
            CubStar(top+face.nose*7.93,face,4.48,CubMilk);
            cubFleckB=top;
        }
        LionChomp(t);
        // Tie the classic bow above the moving scrollwork on the brows.
        if(look.Hat==HatType.Ribbon&&look.CardHead==0)
            BowTie(head+face.Project(.85,25.52,5.43),face.Turn(.1,.08,-.17),1.04,true);
        else CubCrown(head+face.Project(0,21.69,1.51),face,1.11);
        CubNeck(V.Mix(head,chest,.81)-body.up*2.14+body.nose*1.56,body,20.63,1.08);
    }
}
#endif
