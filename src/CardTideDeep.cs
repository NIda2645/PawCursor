#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideBlueDragon(){
        V z=(head-hips).Unit(body.nose);
        V x=body.side.Reject(z).Unit(body.side);
        Axes a=new Axes(x,x.Cross(z),z);
        V mass=V.Mix(hips,chest,.59);
        TideRib(mass,a,11.63,10.47,26.51);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head-face.Project(0,7.29,5.13);tideBand=face.Turn(0,.19,0);tideRadius=13.87;
        double swell=tideWake*(.57+.43*tideSwim);
        V end=hips+a.Project(9.31*swell*Math.Cos(tideWave-.67),2.14,-41.27);
        V bend=hips+a.Project(-11.52*swell*Math.Sin(tideWave),6.21,-17.31);
        TideTube(hips,bend,end,9.82,1.14,TQuill,23);
        for(int s=-1;s<=1;s+=2){
            // Each fan bends from the shared shoulder. The short rear
            // digits trail behind the leading fan in the same water stroke.
            for(int j=0;j<3;j++){
                double f=j*.5;
                double flap=Math.Cos(tideWave-j*.79)*swell;
                V joint=mass+a.Project(s*(8.27-f*3.86),.66,13.81-20.12*j);
                V basePt=joint+a.Project(s*(14.42-f*7.98),flap*4.37+7.82*f-4,-2.16*f);
                TideRibbon(joint-a.side*(3.62*s),basePt,a.nose,6.34-2.64*f,3.42,TQuill);
                TideRibbon(joint+a.up*2.31,basePt+a.up*2.18,a.nose,4.46-2.38*f,1.96,TFoam);
                int n=j==0?6:j==1?4:3;
                for(int k=0;k<n;k++){
                    double u=k/(double)(n-1);
                    double r=(u-.5)*(1.39+.57*tidePuff)+f*.41;
                    double reach=(21.86-10.14*f)*(.85+.25*Math.Sin(Math.PI*u));
                    V tip=basePt+a.Project(s*Math.Cos(r)*reach,flap*(8.41-3.67*f)+(17.24-5.16*f)*(u-.5),-Math.Sin(r)*reach);
                    V root=basePt+a.nose*(3.27-6.54*u);
                    V mid=V.Mix(root,tip,.46)+a.up*2.29;
                    TideRibbon(root,tip,a.nose,2.51-.48*f,2.28,TQuill);
                    TideRibbon(root+a.up*.67,tip+a.up*.61,a.nose,1.93-.37*f,2.19,k%2==0?TFur:TFoot);
                    TideRibbon(mid,tip+a.side*(.82*s),a.nose,1.73-.21*f,1.66,TMark);
                    Round(tip,1.28,k%3==0?TTip:TMark);
                }
            }
            V horn=head+face.Project(s*7.64,7.91,1.89);
            V peak=horn+face.Project(s*3.64,6.81+1.43*Math.Sin(beat*3.16),2.72);
            TideTube(horn,V.Mix(horn,peak,.62),peak,2.86,1.44,TMark,5);
            Round(peak,1.87,TIce);
        }
        TideSmile(14.17,-2.24,5.71,TMark);
    }
    void TideSquid(){
        V mantle=V.Mix(chest,hips,.43)+body.up*3.81;
        var frame=body.Turn(0,.49,0);
        TideRib(mantle,frame,20.71,19.83,20.72);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head-face.Project(0,8.67,3.54);tideRadius=18.76;tideBand=face.Turn(0,.22,0);
        double swim=tideWake*(.57+.43*tideSwim);
        for(int s=-1;s<=1;s+=2){
            double beatFin=Math.Sin(tideWave*2+.36*s)*swim;
            V root=mantle+body.Project(s*13.63,9.27,-6.91);
            V end=root+body.Project(s*(14.76-3.62*beatFin),10.88+11.71*beatFin,-4.13);
            TideRibbon(root-body.side*(6.32*s),end,body.nose,10.71,5.19,TQuill);
            TideRibbon(root+body.up*.47,end+body.up*.69,body.nose,7.31,5.04,TBill);
            for(int j=0;j<4;j++){
                double u=j/3.0;
                double wave=tideWave*1.84-.69*j+.42*s;
                V mount=head+face.Project(s*(5.68+8.11*Math.Sin(2.48*u)),-9.63,7.61-17.22*u);
                // Drag pulls the whole skirt aft. Both forward arms fold
                // under the head instead of reaching out as walking feet.
                double drag=tideSwim*(.88+.12*Math.Cos(tideWave-.6*j));
                double lag=tideTurn*(1+u);
                V curl=mount+face.Project(s*(6.32+7.31*u)-lag,-13.54+1.42*drag,(.54-u)*21.38-drag*16.43);
                V tip=mount+face.Project(s*(9.34+2.17*Math.Cos(wave))-3.68*lag,
                    -6.91+3.61*Math.Sin(wave)*swim+drag*2.17,
                    12.13-30.52*u-drag*(25.31-10.18*u));
                TideTube(mount,curl,tip,4.93,2.41,j%2==0?TFoot:TQuill,11);
                for(int k=1;k<4;k++){
                    V ring=V.Quad(mount,curl,tip,k*.24)-face.up*2.68;
                    Round(TideLift(ring,1.49),1.61,TBib);
                }
                Round(TideLift(tip,2.14),2.44,TBill);
            }
            V reach=head+face.Project(5.51*s,-9.39,6.16);
            V wrist=reach+face.Project(8.29*s,-13.77,9.26);
            V finger=reach+face.Project(s*(7.41+2.77*Math.Sin(tideWave)), -6.27+2.64*Math.Sin(tideWave), 12.69+16.82*tidePuff);
            if(p.stretch>0){
                finger=V.Mix(finger,head+face.Project(s*7.17,-14.44,23.82),p.stretch);
                if(s>0)TideTake(head+face.Project(0,-15.11,26.27),new V(),8.17);
            }
            TideTube(reach,wrist,finger,2.94,1.72,TFur,13);
            TideOval(finger,face,new V(3.33,2.81,5.61),TBill);
        }
        TideSmile(15.73,-3.11,6.38,TMark);
    }
    void TideAngler(){
        TideOval(head,face,tideCrown,TSkull);
        tideBand=face.Turn(0,.13,0);
        tideNeck=head-face.up*11.94;tideRadius=22.26;
        double flap=Math.Sin(tideWave);
        var tail=body.Turn(.53*flap,0,.14);
        V root=head-body.nose*21.18;
        TideFishFin(root,tail,21.36,15.76,2.1,TQuill,TFoot);
        for(int j=0;j<6;j++){
            V basePt=head+face.Project(0,16.41-1.51*j,-6.84-3.18*j);
            V tip=basePt+face.Project(0,8.41+1.46*Math.Cos(j*.73),-6.21);
            TideRibbon(basePt-face.up*5.91,tip,face.nose,4.44,2.37,j%2==0?TQuill:TFoot);
        }
        for(int s=-1;s<=1;s+=2){
            V fin=head+face.Project(s*20.41,-3.26,.64);
            V sweep=fin+face.Project(s*12.93,6.62*flap,-12.94);
            TideRibbon(fin,sweep,face.up,8.63,2.46,TFoot);
            TideRibbon(fin,sweep+face.up*.47,face.up,1.41,2.62,TBill);
            for(int j=0;j<3;j++){
                double a=.89+j*.23;
                V dot=head+face.Project(s*24.07*Math.Sin(a),-4.71+1.14*j,24.43*Math.Cos(a));
                Round(dot,1.33+.38*tidePuff,TBill);
            }
        }
        V chin=head+face.Project(0,-6.71,22.16);
        TideOval(chin,face,new V(14.71,4.67+2.31*p.mouth,4.13),TMark);
        for(int i=-3;i<=3;i++){
            bool low=i%2!=0;
            V q=chin+face.Project(3.51*i,low?-3.31:3.28,3.36-.061*i*i);
            V tip=q+face.Project(0,low?3.56:-4.14,.88);
            TideTube(q,V.Mix(q,tip,.44),tip,1.91,.44,TWhite,5);
        }
        bool hat=look.Hat!=HatType.None||look.CardHead!=0;
        V brow=head+face.Project(0,15.41,hat?16.06:11.43);
        V arch=brow+face.Project(3.61*Math.Sin(beat*2.84),35.86,12.36);
        V pearl=brow+face.Project(9.31*Math.Sin(beat*2.47),12.37+5.12*tidePuff,hat?21.21:27.67);
        V last=brow;
        for(int i=1;i<=17;i++){
            V line=V.Quad(brow,arch,pearl,i/17.0);
            Line3(last,line,1.81,i>13?TTeal:TFoot);
            last=line;
        }
        double glow=5.11+1.32*tidePuff;
        Round(pearl,glow,TBill);
        Round(pearl+face.nose*(.43*glow),.71*glow,TFoam);
        Round(pearl+face.Project(-1.81,1.8,4.63),1.44,TWhite);
    }
}
#endif
