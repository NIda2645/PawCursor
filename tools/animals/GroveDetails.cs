using System;

internal sealed partial class Cat
{
    void Quills(double tuck)
    {
        V crown=head+face.Project(0,2.48,-5.6)*headSize;
        V roll=AboveFloor(V.Mix(hips,chest,.38)+body.Project(0,1.7,-7+12*tuck),20.9+4.8*tuck);
        double width=23.1+4.3*tuck;
        Oval(roll,body,width,22.6+4.6*tuck,23+4.6*tuck,GDetail);
        // A hood that moves with the skull, and a second fan on the back.
        // Each quill tapers toward the tip. Skip the face and bearing surface.
        Oval(crown,face,22.75,17.8,15.54,GDetail);
        for(int j=0;j<13;j++){
            double a=(j-6)*.179+.036*Math.Sin(j*4.32);
            V n=face.up*Math.Cos(a)+face.side*Math.Sin(a);
            V basePt=crown+face.Project(20.98*Math.Sin(a),15.7*Math.Cos(a),2);
            V end=basePt+n*(3.85+.91*Math.Sin(j*2.24))-face.nose*(4.8+1.12*Math.Sin(j*1.5));
            Chain(basePt,V.Mix(basePt,end,.65),end,3.44,.76,j%3==0?GShade:GDetail,4);
        }
        for(int ring=0;ring<3;ring++){
            double a=(.34+ring*.36);
            for(int j=0;j<=12;j++){
                double phase=(j-6+.46*(ring%2))*.31+.033*Math.Sin(j*1.97+ring);
                V v=body.Project(Math.Sin(phase)*Math.Sin(a),Math.Cos(phase)*Math.Sin(a),-Math.Cos(a));
                V start=roll+v*(width-2);
                // Lay the tips back along the spine so the near row still
                // reads as short quills when seen from the side.
                V end=AboveFloor(start+v*(5.64+1.55*Math.Sin(2.6*j+ring*2.17))-body.nose*4.21,.7);
                Chain(start,V.Mix(start,end,.65)+v*.84,end,3.26,.62,(j+ring)%3==1?GShade:GDetail,5);
            }
        }
        if(tuck>.25){
            double h=Ease.Ramp(tuck,.25,.98);
            V wrap=roll+body.Project(0,1,12.5)*h;
            // Bring the two flanks together under the tucked feet as well.
            V flank=AboveFloor(V.Mix(roll,wrap,.32)-body.up*(12.1*h),13.5*h);
            Oval(flank,body,30.65*h,13.5*h,30.8*h,GDetail);
            Oval(wrap,body,27.5*h,26.2*h,27.8*h,GDetail);
            // Roll the quills around the exposed belly in staggered rows.
            // The tangential lean gives them a point even straight on.
            for(int ring=0;ring<3;ring++){
                int count=15-ring*4;
                double z=.24+.31*ring,r=Math.Sqrt(1-z*z);
                for(int j=0;j<count;j++){
                    double a=(j+.51*ring)*Ease.Tau/count;
                    double x=Math.Cos(a),y=Math.Sin(a);
                    V v=body.Project(r*x,r*y,z),sweep=body.Project(-y,x,0);
                    V start=wrap+v*(25.1*h);
                    V tip=AboveFloor(wrap+(v*(30.97-.74*ring)+sweep*5.8)*h,.74*h);
                    Chain(start,V.Mix(start,tip,.54)+v*h,tip,3.06*h,.63*h,
                        (j+ring)%3==1?GDetail:GShade,5);
                }
            }
        }
        Oval(head+face.Project(0,-4.4,20.32)*headSize,face,3.31,2.54,2.91,GInk);
    }

    void NightFace()
    {
        bool bat=animal.Guest==GroveKind.Bat;
        for(int n=-1;n<=1;n+=2){
            double fold=n>0?p.earL:p.earR;
            Axes ax=face.Turn(0,-.12-.65*fold,-n*(bat?.41:.65));
            V start=head+face.Project(n*(bat?13:12.76),10,-2)*headSize;
            double r=(bat?animal.Ear:10.6)*headSize*(1-.39*p.tuck);
            for(int j=0;j<=8;j++){
                double t=j/8.0;
                V pos=start+ax.up*(r*t);
                double w=(bat?9:7)*(1-.91*t*t);
                Oval(pos,ax,w,2.7,w*.49+1.2,bat?GCoat:GDetail);
            }
            if(bat){
                // One continuous inner membrane follows the ear's taper.
                Oval(start+ax.Project(0,.411*r,4.18),ax.Turn(0,-.136,0),5.59,.37*r,2.09,GInner);
                V fang=head+face.Project(3.6*n,-6.42,16.32)*headSize;
                Oval(fang,face,.97,1.43,1.09,GSoft);
            }
        }
        V basePt=head+face.Project(0,-3.8,16.4)*headSize;
        if(bat){
            Oval(basePt,face,3.52,1.75,1.98,GInner);
            for(int s=-1;s<=1;s+=2)
                Round(basePt+face.Project(1.48*s,0,1.71),.67,GInk);
        }else{
            for(int j=0;j<7;j++){
                double t=j/6.0;
                V point=basePt+face.Project(0,1.8-6.1*t,3.77*t-.36*t*t);
                Oval(point,face,3.68-2.94*t,1.27,2.49-1.67*t,GGold);
            }
            Oval(basePt+face.Project(0,-3.58-p.mouth*2.42,.84),face,2.31,1.37,1.71,GWood);
        }
    }

    void BatWing(V root,V elbow,V tip,V chord,V side,double spread)
    {
        // The membrane spans the folded forelimb and three soft finger rays.
        double wrap=Ease.Limit(p.gesture);
        V wrist=elbow+chord*(4.9+spread*2)+side*(1.54*(1-spread));
        wrist=V.Mix(wrist,chest+side*16.13+body.nose*11.45-body.up*2.66,wrap);
        V back=hips+side*12.1+body.nose*(11.2*wrap);
        V span=tip-wrist;
        // A folded sparrow's wrist stops outside the breast. A bat can
        // bring its fingers together below its chin without crossing them.
        double reach=look.Collar==CollarType.None?0:4.75;
        V guide=V.Mix(tip-chord*16.2+side*9.18,chest+body.nose*(22.4+reach)+side*12.25-body.up*21,wrap);
        V end=V.Mix(tip+span*.17+chord*3,chest+body.nose*(21+reach)+side*3.2-body.up*8.27,wrap);
        V last=back;
        for(int j=0;j<=15;j++){
            double u=j/15.0;
            double scallop=1.0-.16*Math.Abs(Math.Sin(Math.PI*3*u));
            V fan=V.Quad(back,guide,end,u);
            V edge=AboveFloor(V.Mix(wrist,fan,scallop),2.16);
            Feather(wrist,edge,side+chord*.49,3.33,1.83,GWing);
            if(j%5==0){
                V ridge=body.nose*(1.42*wrap);
                Line3(wrist+ridge,edge+ridge,1.27,GDetail);
            }
            if(j>0)Line3(last,edge,1.17,GDetail);
            last=edge;
        }
        Feather(root,wrist,chord,6.16,4.11,GCoat);
        Line3(wrist,last,1.82,GDetail);
        Round(wrist+chord*2.3,1.73,GSoft);
    }

    void Gills(double flex)
    {
        for(int s=-1;s<=1;s+=2)for(int j=-1;j<=1;j++){
            double phase=beat*4.1+j*.78+s*.46;
            double angle=.77*j+(.078+.19*flex)*Math.Sin(phase);
            V n=face.side*(s*Math.Cos(angle))+face.up*Math.Sin(angle);
            V tangent=face.side*(-s*Math.Sin(angle))+face.up*Math.Cos(angle);
            V basePt=head+face.Project(s*11.76,2.6+j*3.16,-3);
            V end=basePt+n*(13.62+2*flex)-face.nose*3.31;
            Line3(basePt,end,1.92,GDetail);
            Round(end,1.65,GInner);
            for(int k=1;k<=4;k++)for(int b=-1;b<=1;b+=2){
                V start=V.Mix(basePt,end,.16+k*.164);
                V tip=start+tangent*((3.35-.39*k)*b)+n*2.5;
                Line3(start,tip,.93,GInner);
            }
        }
        // Cheeks stay in front of the gills as the head turns.
        for(int s=-1;s<=1;s+=2)
            Oval(head+face.Project(s*11.26,-3.27,10.64),face.Turn(.49*s,0,0),2.46,1.32,1.21,GInner);
    }
}
