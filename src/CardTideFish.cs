#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideFishFin(V a,Axes basis,double width,double height,double tilt,int rim,int paint){
        for(int j=0;j<9;j++){
            double u=j/8.0;
            V q=a+basis.Project(0,tilt*u*u,-u*width);
            double y=height*(.36+.64*u);
            TideOval(q,basis,new V(2.42,y,3.02),rim);
            if(j<7)TideOval(q,basis,new V(2.88,y*.81,2.47),paint);
        }
        for(int j=-1;j<=1;j++){
            V v=a+basis.Project(0,tilt*.64+j*height*.54,-width*.82);
            for(int s=-1;s<=1;s+=2){
                V offset=basis.side*(2.7*s);
                Line3(a+offset,v+offset,.39,TSand);
            }
        }
    }
    void TideBall(){
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head-face.up*(tideCrown.y*.43);
        tideBand=face;
        tideRadius=tideCrown.x*.94;
        for(int ring=-2;ring<=2;ring++){
            double angle=ring*.51+.17;
            double cs=Math.Cos(angle),sn=Math.Sin(angle);
            for(int i=0;i<14;i++){
                double a=(i+.5*(ring&1))*Math.PI/7;
                V normal=new V(Math.Sin(a)*cs,sn,Math.Cos(a)*cs);
                if(normal.z>.47&&sn<.71)continue;
                if(normal.y<-.4&&tidePuff<.16)continue;
                V q=head+face.Project(normal.x*tideCrown.x,normal.y*tideCrown.y,normal.z*tideCrown.z);
                double length=2.91+tidePuff*5.22;
                V spike=face.Transform(normal)*length;
                int dye=normal.y<-.3?TBib:normal.z<.35?THoney:TGold;
                TideTube(q-spike*.16,q+spike*.46,q+spike,2.32,.69,dye,4);
            }
        }
        for(int s=-1;s<=1;s+=2){
            V root=head+face.side*(s*tideCrown.x*.82);
            V tip=root+face.Project(13.41*s,6.6*Math.Sin(beat*11.87+s*.12),-3.4);
            TideRibbon(root,tip,face.nose,7.42,2.35,TFoot);
            TideRibbon(root,tip+face.nose*3.2,face.nose,2.32,2.14,TSun);
        }
        var tail=body.Turn(.44*Math.Sin(tideWave),0,0);
        TideFishFin(head-body.nose*(tideCrown.z-1.27),tail,13.74,9.7,.8,THoney,TGold);
        V lips=head+face.Project(0,-2.48,tideCrown.z);
        TideOval(lips,face,new V(4.91,3.37,2.53),TBill);
        TideOval(lips+face.nose*2.14,face,new V(2.94,1.48+1.07*p.mouth,.96),TPlum);
    }
    void TideClown(){
        double flap=Math.Sin(tideWave);
        double flick=Math.Cos(tideWave);
        TideRib(chest-body.nose*5,body,13.94,18.76,26);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=V.Mix(chest,head,.13);
        tideRadius=17.92;tideBand=body.Turn(0,-1.43,0);
        var tail=body.Turn(.61*flick,-.11*flap,.05);
        V root=tideMass+body.Project(-2.17*flap,1.68,-21.32);
        TideFishFin(root,tail,17.66,13.8,1.38,TMark,TQuill);
        for(int j=0;j<14;j++){
            double t=j/13.0;
            V q=tideMass+body.Project(0,14.32+3.68*Math.Sin(Math.PI*t),13.5-31.58*t);
            double y=3.22+3.16*Math.Sin(Math.PI*(t*.64+.17));
            TideOval(q,body,new V(2.27,y,3.87),TMark);
            TideOval(q-body.up*1.06,body,new V(2.61,y-.21,3.51),TFoot);
            if(j>5)TideOval(q-body.up*1.86,body,new V(2.78,y-1.96,3.38),TQuill);
        }
        for(int s=-1;s<=1;s+=2){
            V joint=chest+body.Project(s*10.77,-2.37,2.61);
            var fin=body.Turn(-s*(.74+.29*Math.Sin(tideWave*2)),.31,.06);
            TideFishFin(joint,fin,13.1,8.36,-3.4,TMark,TQuill);
            V bottom=tideMass+body.Project(s*2.81,-16.31,-4);
            TideRibbon(bottom,bottom+body.Project(s*4,-6.24,-10.76),body.up,3.84,1.85,TMark);
        }
        TideSmile(14.97,-3.84,5.83,TDark);
    }
    void TideSmile(double z,double y,double width,int dye){
        V start=head+face.Project(-width,y+1.84,z-.46);
        V end=head+face.Project(width,y+1.84,z-.46);
        TideTube(start,head+face.Project(0,y-1.84,z+1.78),end,.74,.78,dye,13);
        if(p.mouth>.07)TideOval(head+face.Project(0,y-1.36,z+.4),face,new V(width*.72,2.46*p.mouth,1.56),TPlum);
    }
    void TidePony(){
        double pulse=.5+.5*Math.Sin(beat*3.37);
        V middle=V.Mix(chest,hips,.31)+body.nose*1.46;
        TideRib(middle,body,11.23,17.64,13.87);
        TideTube(middle,middle-body.nose*12.42+body.up*12.31,head,9.25,7.05,TFur,13);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=V.Mix(chest,head,.37)-body.nose*4.38;
        tideRadius=9.93;
        V forward=face.Project(0,-.32,1);
        V muzzle=head+face.Project(0,-1.42,10.3);
        TideRibbon(muzzle,muzzle+forward*16.31,face.side,3.9,3.39,TFur);
        V mouth=muzzle+forward*15.78;
        TideOval(mouth,face,new V(4.97,4.57,2.84),TBill);
        TideOval(mouth+face.nose*2.17,face,new V(2.84,2.53,1.42),TPlum);
        for(int i=-1;i<=1;i++){
            V crown=head+face.Project(i*5.59,10.67,-1.07);
            V bud=crown+face.Project(i*3.16,8.7-Math.Abs(i)*3.22,-1.19);
            TideRibbon(crown,bud,face.side,3.08,3.26,TBill);
            Round(bud,2.72,TSun);
        }
        for(int i=0;i<7;i++){
            double t=i/6.0;
            V q=V.Mix(middle,head,t)+body.nose*(-11.84-4.52*Math.Sin(t*Math.PI));
            TideRibbon(q+body.nose*7.26,q+body.Project(0,4.72,-8.34+2.09*pulse),body.up,3.61,1.91,TBill);
        }
        for(int s=-1;s<=1;s+=2){
            V a=middle+body.side*(s*9.07);
            V b=a+body.Project(s*(7.71+2.44*Math.Sin(beat*11)),4.82,-9.14);
            TideRibbon(a,b,body.up,7.56,2.47,TSun);
        }
        V root=middle-body.up*9.78;
        Axes plane=body.Turn(.85,0,0);
        double span=6.12+.83*pulse;
        for(int i=0;i<=46;i++){
            double t=i/46.0;
            double angle=span*t;
            double r=17.1-9.41*t;
            V q=root+plane.Project((Math.Cos(angle)*r-17.1),-Math.Sin(angle)*r-8.1*t,0);
            double width=5.68-3.79*t;
            Round(TideLift(q,width),width,i%6==2?TBill:TFur);
        }
    }
}
#endif
