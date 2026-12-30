#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideLuna(){
        V mass=V.Mix(hips,chest,.53);
        TideRib(mass,body,9.21,10.41,20.76);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head-face.Project(0,7.41,4.88);
        tideBand=face.Turn(0,.17,0);tideRadius=12.47;
        double phase=beat*10.81;
        double open=tideFlight;
        for(int s=-1;s<=1;s+=2){
            TideBugFeet(s,mass,true);
            V basePt=head+face.Project(s*5.16,9.41,3.21);
            V end=basePt+face.Project(9.43*s,11.47,5.61+2.27*Math.Sin(beat*3.17));
            V mid=basePt+face.Project(3.17*s,11.24,1.36);
            TideTube(basePt,mid,end,1.63,1.12,TFoot,9);
            for(int j=1;j<=5;j++){
                double u=j*.16;
                V stem=V.Quad(basePt,mid,end,u);
                V tip=stem+face.Project(s*3.21,-1.84-.66*u,.17);
                Line3(stem,tip,.87,TBill);
            }
            for(int lobe=0;lobe<2;lobe++){
                bool tail=lobe==1;
                double wing=Ease.Mix(.87,.19+.64*Math.Cos(phase-.37*lobe),open);
                double angle=(tail?.27:.43)*Math.Sin(phase-.22*lobe);
                Axes a=body.Turn((tail?.51:.13)*s,.47+angle*.31,wing*s);
                V side=a.side*s;
                V joint=mass+body.Project(5.81*s,3.42,tail?-12.31:.13);
                V center=joint+side*(tail?22.59:27.42);
                double length=tail?22.63:29.41,width=tail?14.13:14.77;
                TideOval(center,a,new V(length+1.44,2.61,width+1.64),tail?TQuill:TMark);
                TideOval(center-a.nose*.64,a,new V(length,2.92,width),TFur);
                for(int faceSide=-1;faceSide<=1;faceSide+=2){
                    V normal=a.up*faceSide;
                    V dot=center+side*(tail?4.31:6.47)+normal*2.69;
                    TideOval(dot,a,new V(5.24,.87,5.82),TMark);
                    TideOval(dot+normal*.37,a,new V(4.72,.96,4.63),TBill);
                    TideOval(dot+normal*.76+side*.91,a,new V(3.53,.96,3.97),TQuill);
                    TideOval(dot+normal*1.21,a,new V(1.84,1.06,2.16),TWhite);
                    for(int j=-1;j<=1;j++){
                        V stem=center-side*13.51+normal*2.59;
                        V tip=center+side*14.19+a.nose*(10.67*j)+normal*2.16;
                        Line3(stem,tip,.49,TLight);
                    }
                }
                if(tail){
                    V root=center+side*4.13-a.nose*9.81;
                    V curve=root+body.Project(s*10.37,-4.41,-17.46);
                    V tip=root+body.Project(s*(8.13+4.67*Math.Sin(beat*3.82)),6.79*Math.Sin(phase-.62),-35.48);
                    for(int j=0;j<=14;j++){
                        double u=j/14.0;
                        double w=4.27-3.16*u+1.24*Ease.Pulse(u,.91,.16);
                        V q=V.Quad(root,curve,tip,u);
                        TideOval(q,a,new V(w,1.82,4.03),j<13?TQuill:TBill);
                        if(j<12)TideOval(q+a.up*.16,a,new V(w*.72,1.91,3.57),TFur);
                    }
                }
            }
        }
        TideSmile(12.41,-3.44,4.26,TMark);
    }
}
#endif
