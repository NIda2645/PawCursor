#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideLobster(){
        V z=(chest-hips).Unit(body.nose);
        V x=body.side.Reject(z).Unit(body.side);
        var frame=new Axes(x,x.Cross(z),z);
        TideRib(V.Mix(hips,chest,.61),frame,13.63,11.63,20.46);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=V.Mix(chest,head,.25);tideRadius=14.71;
        tideBand=frame.Turn(0,-1.46,0).Turn(-1.24,0,0);
        double curl=Ease.Mix(Ease.Window(Ease.Fraction(beat*.277),.31,.51,.62,.83),
            .31+.37*Math.Cos(tideWave),tideSwim)*tideWake;
        V q=hips;
        Axes tail=frame;
        for(int j=0;j<6;j++){
            double f=j/5.0;
            double angle=.13*Math.Sin(tideWave-f*2.1)*f;
            tail=frame.Turn(angle,.124+f*curl*.93,.02);
            q-=tail.nose*4.08;
            TideOval(q,tail,new V(11.93-5.62*f,9.8-4.27*f,4.41),TMark);
            TideOval(q+tail.nose*.99,tail,new V(12.01-5.62*f,10.21-4.27*f,4.03),j%2==0?TBill:TFur);
        }
        for(int j=-2;j<=2;j++){
            var fan=tail.Turn(j*.42,.21,.16*j);
            V tip=q-fan.nose*(17.21-Math.Abs(j)*1.28);
            TideRibbon(q+tail.nose,tip,tail.side,4.82,2.36,j%2==0?TFur:TFoot);
        }
        for(int s=-1;s<=1;s+=2){
            int i=s>0?0:1;
            for(int j=0;j<4;j++){
                double f=j/3.0;
                V basePt=V.Mix(chest,hips,f)+frame.side*(9.16*s);
                double phase=tideWave-j*.92-.18*s*tideTurn;
                double stroke=(.34+.66*tideSwim)*tideWake;
                V toe=basePt+frame.Project(s*(12.93+2.11*Math.Sin(phase)*stroke),
                    -10.51+3.86*stroke*Math.Sin(phase),-4.24-6.72*f-4.73*stroke*Math.Cos(phase));
                V elbow=V.Mix(basePt,toe,.67)+frame.Project(s*4.92,3.58,-2.31);
                Line3(basePt,elbow,2.32,TQuill);
                Line3(elbow,toe,1.57,TFoot);
                Round(elbow,2.57,TBill);
            }
            V eye=head+face.Project(s*7.94,8.14,8.62);
            TideOrb(eye,face.Turn(.24*s,-.17,0),5.83,TMark);
            // Fan the antennae to either side of a fitted hat.
            bool dressed=look.CardHead!=0||look.Hat!=HatType.None;
            V whisker=head+face.Project(s*(dressed?8.8:4.7),dressed?7.96:9.17,1.88);
            double sway=tideWake*Math.Sin(beat*3.21+s*.32);
            V bend=whisker+face.Project(((dressed?13.7:9.41)+1.72*sway)*s,26.38,6.67);
            V tip=whisker+face.Project((26.21+3.71*sway)*s,31.47+4.53*sway,21.16);
            V prev=whisker;
            for(int k=1;k<=9;k++){
                V w=V.Quad(whisker,bend,tip,k/9.0);
                Line3(prev,w,2.29-.064*k,TBill);
                prev=w;
            }
            Round(tip,1.89,TBib);
            TideLobsterClaw(s,i);
        }
        TideSmile(15.36,-2.16,5.42,TMark);
    }
    void TideLobsterClaw(int s,int i){
        double wave=beat*3.42+s*1.56;
        double open=tideWake*(.5+.5*Math.Sin(wave))+.24*p.mouth;
        double press=i==0?p.slapL:p.slapR;
        if(i==0)open=Ease.Mix(open,.69,p.stretch);
        double lift=4.24*tideWake*Math.Cos(wave)+3.94*tideSwim*Math.Cos(tideWave+s*1.77);
        V root=chest+body.Project(s*10.71,-.78,1.83);
        V elbow=chest+body.Project(s*22.38,-4.21,6.29);
        V wrist=TideLift(chest+body.Project(s*28.51,-1.18+lift,20.77),8.9);
        wrist=V.Mix(wrist,paws[i]+body.up*6.23,press);
        TideTube(root,V.Mix(root,elbow,.47),elbow,4.81,3.16,TFoot,6);
        TideTube(elbow,V.Mix(elbow,wrist,.51),wrist,3.23,4.37,TMark,7);
        Axes hand=body.Turn(-s*(.071+.081*open),-.21-.034*lift,.46*s);
        V palm=wrist+hand.nose*4.43;
        if(i==0&&p.stretch>.06)TideTake(palm+hand.nose*14.36,new V(),7.91);
        TideOval(palm,hand,new V(8.32,6.75,9.87),TFur);
        for(int j=-1;j<=1;j+=2){
            bool outer=j==1;
            V basePt=palm+hand.Project(s*j*4.1,.64*j,4.76);
            V arc=palm+hand.Project(s*j*(8.51+6.31*open),.36*j,12.53);
            V tip=palm+hand.Project(s*j*(1.56+9.87*open),1.83*j,outer?21.74:17.83);
            TideTube(basePt,arc,tip,outer?4.62:3.91,1.46,outer?TFur:TBill,10);
            TideTube(V.Quad(basePt,arc,tip,.86),V.Mix(arc,tip,.89),tip,2.13,1.43,TMark,3);
        }
        paws[i]=palm;
    }
}
#endif
