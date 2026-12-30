#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideSpider(){
        V mass=TideLift(V.Mix(chest,hips,.67),12.66);
        TideOval(mass,body,new V(14.9,12.66,19.71),TFur);
        TideTube(chest,(chest+head)*.5,head,12.71,10.67,TFur,6);
        tideNeck=head-face.Project(0,6.67,5.83);tideRadius=17.17;tideBand=face.Turn(0,.2,0);
        double lift=tidePuff;
        double wave=Math.Sin(beat*6.29)*lift;
        V hinge=hips+body.Project(0,6.1,-5.72);
        var fan=body.Turn(.15*wave,-1.31+.98*lift,.19*wave);
        V disk=hinge+fan.up*20.42+body.Project(3.41*wave,7.63*lift,-6.71);
        TideTube(hips,(hips+hinge)*.5,hinge,8.11,6.61,TFoot,5);
        TideRib(disk,fan,19.15+5.63*lift,22.67,8.26);
        for(int j=-3;j<=3;j++){
            double a=j*.427;
            V eye=disk+fan.Project(15.21*Math.Sin(a),15.71*Math.Cos(a),5.82);
            TideOval(eye,fan,new V(2.23,2.41,1.72),j%2==0?TBill:TGold);
            Round(eye+fan.nose*1.61,1.16,TWhite);
        }
        for(int s=-1;s<=1;s+=2){
            int i=s>0?0:1;
            for(int leg=0;leg<4;leg++){
                double u=leg/3.0;
                V root=V.Mix(chest,hips,u)+body.side*(9.44*s);
                V step=V.Mix(paws[i],paws[i+2],u);
                V foot=TideLift(step+body.Project((10.7+4.31*Math.Sin(Math.PI*u))*s,-.85,6.87-13.21*u),1.74);
                V knee=V.Mix(root,foot,.58)+body.Project(s*7.51,10.66,4.21-7.47*u);
                if(leg==2){
                    double angle=beat*6.29+1.28*s;
                    double reach=Ease.Ramp(lift,.11,.73);
                    V bend=mass+body.Project(s*25.76,11.06,-1.97);
                    V tip=mass+body.Project(s*(31.72+5.48*Math.Sin(angle)),30.63+5.37*Math.Cos(angle),3.14);
                    knee=V.Mix(knee,bend,reach);foot=V.Mix(foot,tip,reach);
                }
                Line3(root,knee,2.67,TFoot);
                V mid=V.Mix(knee,foot,.54);
                Line3(knee,mid,2.42,leg%2==0?TMark:TFoot);
                Line3(mid,foot,2.18,TFoot);
                Round(mid,2.47,TBib);
                if(leg==2)Round(foot,3.48,TWhite);
                else Round(foot,2.27,TBill);
            }
        }
        TideOval(head,face,tideCrown,TSkull);
        for(int s=-1;s<=1;s+=2){
            TideOrb(head+face.Project(s*7.42,2.11,12.08),face.Turn(s*.14,-.11,0),7.31,TBill);
            TideOrb(head+face.Project(s*15.21,3.39,6.78),face.Turn(s*.56,-.14,0),3.37,TFoot);
            V palp=head+face.Project(s*7.61,-8.63,13.41);
            TideOval(palp,face,new V(4.12,4.23,3.66),TBib);
        }
        TideSmile(14.19,-5.18,3.72,TMark);
    }
    void TideStag(){
        V joint=V.Mix(hips,chest,.31);
        V z=(chest-hips).Unit(body.nose);
        V x=body.side.Reject(z).Unit(body.side);
        Axes a=new Axes(x,x.Cross(z),z);
        TideRib(TideLift(joint,13.74),a,17.73,13.74,23.66);
        TideOval(chest,a,new V(17.37,13.32,13.68),TFur);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head-face.Project(0,6.44,5.53);tideBand=face.Turn(0,.15,0);tideRadius=15.47;
        double open=tidePuff;
        for(int s=-1;s<=1;s+=2){
            TideBugFeet(s,joint,false);
            V root=chest+a.Project(6.79*s,8.61,-4.12);
            double flap=open*Math.Sin(beat*26.74);
            double unfold=Ease.Ramp(open,.13,.86);
            if(unfold>.018){
                V wing=root+a.Project(s*(7.34+35.2*open),18.42*flap+1.74,-20.64+6.47*open)*unfold;
                V chord=V.Mix(a.up,a.nose,open);
                TideRibbon(root,wing,chord,1.42+8.22*unfold,1.54,TFoam);
                TideRibbon(root+chord*1.76,wing+chord*2.61,chord,1.46,1.67,TBill);
            }
            var shell=a.Turn(-s*(.071+1.07*open),.12+.57*open,.056*s);
            V center=root-shell.nose*11.67;
            TideOval(center,shell,new V(9.24,7.13,19.21),TQuill);
            for(int n=-1;n<=1;n++){
                V q=center+shell.Project(n*4.13,6.87-1.21*Math.Abs(n),0);
                TideOval(q,shell,new V(1.49,.79,12.54),n==0?TBill:TFur);
            }
            V ant=head+face.Project(s*12.18,2.94,5.64);
            V end=ant+face.Project(s*8.36,5.27+1.71*Math.Sin(beat*4.27),9.63);
            Line3(ant,end,1.62,TMark);Round(end,2.37,TBill);
        }
        V horn=head+face.Project(0,4.28,11.76);
        V bridge=horn+face.Project(0,13.29,14.96);
        TideTube(horn,horn+face.Project(0,1.11,15.34),bridge,4.26,2.67,TFoot,10);
        for(int s=-1;s<=1;s+=2){
            V end=bridge+face.Project(s*7.38,8.24,1.17);
            TideTube(bridge,V.Mix(bridge,end,.6),end,2.96,1.53,TMark,5);
            Line3(end,end+face.Project(-2.12*s,3.39,-1.26),1.41,TMark);
            Line3(end,end+face.Project(2.61*s,2.92,.42),1.37,TMark);
        }
        TideSmile(13.37,-2.66,5.73,TBib);
    }
    void TideBugFeet(int s,V root,bool moth){
        int i=s>0?0:1;
        double air=tideFlight*(1-tideDraw);
        for(int j=0;j<3;j++){
            double u=j*.5;
            V mount=root+body.Project(s*(moth?5.43:10.26),-4.16,9.26-15.81*u);
            V ground=V.Mix(paws[i],paws[i+2],u)+body.Project(s*(moth?3.44:8.71),-.81,5.84-9.17*u);
            V lifted=mount+body.Project(s*(moth?3.83:6.17),-9.83,5.76-13.4*u);
            V toe=TideLift(V.Mix(ground,lifted,air),1.34);
            V bend=(mount+toe)*.5+body.Project(s*5.84,3.74,3.87-7.13*u);
            Line3(mount,bend,moth?1.32:2.33,TFoot);
            Line3(bend,toe,moth?1.16:1.83,TFoot);
            Round(bend,moth?1.51:2.31,moth?TBill:TMark);
        }
    }
}
#endif
