#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideNewt(){
        V axis=(chest-hips).Unit(body.nose);
        V cross=body.side.Reject(axis).Unit(body.side);
        var frame=new Axes(cross,cross.Cross(axis),axis);
        V q=V.Mix(chest,hips,.47);
        TideRib(TideLift(q,9.6),frame,13.2,9.6,.48*(chest-hips).Length+10.2);
        TideTube(chest,V.Mix(chest,head,.53),head,10.7,9.3,TFur,7);
        TideOval(head,face,tideCrown,TSkull);
        // The newt crouches with its chin forward of its shoulders.
        // Carry the clasp under the jaw instead of inside the skull.
        tideNeck=head-face.Project(0,8.57,1.48);
        tideBand=face.Turn(0,.10,0);tideRadius=15.72;
        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;
            bool front=i<2;
            V root=(front?chest:hips)+frame.side*(7.36*s);
            V toe=TideLift(paws[i],2.39);
            V elbow=V.Mix(root,toe,.54)+body.Project(s*6.12,2.67,front?-6.3:6.3);
            TideTube(root,root+body.side*(s*6.84),elbow,5.26,4.31,TFur,6);
            TideTube(elbow,V.Mix(elbow,toe,.5),toe,4.46,2.41,TFur,6);
            Round(elbow+body.up*2.22,3.35,TMark);
            for(int j=-1;j<=1;j++){
                V tip=TideLift(toe+body.Project(s*(2.86+j*2.3),-1.24,5.2-j*1.73),1.14);
                Line3(toe,tip,1.36,TFur);
                Round(tip,1.38,j==0?TMark:TFur);
            }
        }
        V rootTail=hips-body.nose*3.2;
        double phase=tideSwim>.12?tideWave:beat*2.58;
        double wag=(.38+.62*tideSwim)*tideWake;
        for(int j=0;j<=35;j++){
            double u=j/35.0;
            double width=7.47-6.13*u;
            V point=rootTail+body.Project((14.3*Math.Sin(phase-4.26*u)*wag+5.8)*u,-7.2*u,-39.3*u);
            Round(TideLift(point,width),width,TFur);
            if(j%8<4&&j<31){
                V spot=TideLift(point,width)+body.up*(width*.79)+body.side*(j%16<4?1.27:-1.32);
                Round(spot,width*.49,TMark);
            }
        }
        TideSmile(14.65,-2.41,9.67,TDark);
    }
    void TideCrab(){
        tideRadius=19;
        // Thick bands sit below the mouth on the lower rim of the shell.
        tideNeck=look.CardNeck>0?head-body.up*8.44-body.nose*.68:head-body.up*4.1;
        TideOval(head,face,tideCrown,TSkull);
        double wave=.5+.5*Math.Sin(beat*4.16);
        double show=Ease.Window(Ease.Fraction(beat*.219),.06,.22,.47,.77)*tideWake;
        for(int n=0;n<2;n++){
            int s=n==0?1:-1;
            for(int j=0;j<4;j++){
                double u=j/3.0;
                V root=head+body.Project(s*14.82,-4.4,4.33-12*u);
                double phase=tideWave-.76*j-.26*s*tideTurn;
                double drive=(.48+.52*tideSwim)*tideWake;
                V end=head+body.Project(s*(30.63+4.47*Math.Sin(Math.PI*u)+2.43*drive*Math.Sin(phase)),
                    -12.42+5.23*drive*Math.Cos(phase),5.12-26.34*u-5.63*drive*Math.Sin(phase));
                V joint=V.Mix(root,end,.66)+body.Project(s*4.12,5.21,-2.41);
                if(j==3)TideRibbon(V.Mix(joint,end,.41),end-body.nose*4.22,body.side,4.63,1.92,TFoot);
                Line3(root,joint,2.29,TFoot);
                Round(joint,2.67,TCoral);
                TideTube(joint,V.Mix(joint,end,.44)+body.side*s*2.41,end,2.15,1.05,TBill,8);
            }
            V stem=head+face.Project(10.88*s,10.14,4.27);
            V eye=stem+face.Project(1.27*s,8.13+1.21*wave,2.65);
            Line3(stem,eye,2.58,TFoot);
            Round(eye,5.61,TBib);
            double open=Ease.Limit(p.open*(1-.79*p.happy));
            if(open>.18){
                V iris=eye+face.Project(p.gazeX*.69,1.12+p.gazeY*.56,3.13);
                Oval(iris,face,4.11,4.47*open,3.96,TJet);
                Round(iris+face.Project(-1.32,1.7,3.46),1.38,TGlint);
            }else{
                V a=eye+face.Project(-3.2,1.29,5),b=eye+face.Project(3.2,1.29,5);
                TideTube(a,(a+b)*.5+face.up*2,b,.88,.88,TJet,8);
            }
            V arm=head+body.Project(18.42*s,-2.6,6.28);
            bool big=s>0;
            double tap=Ease.Limit(n==0?p.slapL:p.slapR);
            double lift=big?show*(.61+.39*wave):.18*wave;
            V center=arm+body.Project(s*(12.7+4.39*lift),.14+(big?20.47:10.36)*lift,14.4);
            center=V.Mix(center,paws[n]+body.up*(big?9.81:6.3),tap);
            V hinge=V.Mix(arm,center,.46)+body.Project(s*6.73,-6.75,-6.41);
            Line3(arm,hinge,3.39,TMark);
            Line3(hinge,center,3.27,TFoot);
            double size=big?1.13:.69;
            var f=body.Turn(-s*.43,-.19-.34*lift,-s*(.33+.86*lift));
            if(big&&p.stretch>.06)TideTake(center+f.Project(0,14.15*size,4.86*size),new V(),7.81);
            TideOval(center,f,new V(9.84*size,9.27*size,7.57*size),TCoral);
            for(int j=-1;j<=1;j+=2){
                V a=center+f.Project(4.86*j*size,4.32*size,0);
                double gape=Ease.Mix(3.54+3.38*wave-2.44*tap,6.72,big?p.stretch:0);
                V tip=center+f.Project(gape*j*size,(j<0?14.31:16.85)*size,4.88*size);
                V knot=(a+tip)*.5+f.side*(j*6.8*size);
                TideTube(a,knot,tip,5.02*size,1.63*size,j<0?TBill:TCoral,9);
                Round(tip,1.96*size,TBib);
            }
        }
        TideSmile(17.1,-.9,5.6,TDark);
    }
}
#endif
