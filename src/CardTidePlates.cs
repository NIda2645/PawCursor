#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideFossilTail(){
        bool club=tide==CardTide.Ankylo,stepping=tide==CardTide.Stego;
        bool rex=tide==CardTide.Rex;
        V a=hips-body.nose*3.57;
        double len=club?38.17:stepping?45.92:41.39;
        double heading=Ease.Bound(p.tailSide,-1.31,1.31);
        double sweep=beat*(club?2.31:3.11);
        double sway=.41*heading+tideWake*(.45*Math.Sin(sweep-(club?1.13:.49))+.093*Math.Sin(p.wave));
        double lean=.27*heading+tideWake*.28*Math.Sin(sweep);
        V b=a+body.Project(lean*len*.49,rex?-1.72:-5.21,-.57*len);
        V c=a+body.Project(Math.Sin(sway)*len,(rex?4.63:club?-8.36:-4.21)+3.47*tideWake*Math.Cos(sweep*.81),-Math.Cos(sway)*len);
        c=TideLift(c,club?7.72:3.8);
        for(int j=0;j<=22;j++){
            double f=j/22.0;
            double r=Ease.Mix(rex?12.26:10.29,club?3.86:1.73,f);
            V q=TideLift(V.Quad(a,b,c,f),r);
            Round(q,r,TFur);
            if(rex&&j%4==0&&j>3)Round(q+body.up*(r*.77),r*.34,TMark);
            if(stepping&&(j==15||j==19))for(int s=-1;s<=1;s+=2){
                V spike=q+body.Project(s*(j==15?8.73:6.92),j==15?10.24:8.11,-4.28);
                TideTube(q,V.Mix(q,spike,.46),spike,2.46,.6,TCream,7);
            }
            if(stepping&&j<13&&j%4==0){
                TideBlade(q+body.up*(r*.64),body.up*(13.84-15.38*f)-body.nose*2.86,
                    body.nose,4.57-2.86*f,2.38,TQuill,TBill);
            }
        }
        if(club){
            Axes end=body.Turn(-sway,0,0);
            TideOval(c,end,new V(10.56,6.44,7.92),TMark);
            for(int s=-1;s<=1;s+=2){
                V knob=c+end.side*(5.38*s);
                TideOval(knob,end,new V(6.36,6.17,8.15),TBill);
                V horn=knob+end.Project(9.29*s,2.76,-3.16);
                TideTube(knob,V.Mix(knob,horn,.54),horn,4.27,.69,TCream,6);
            }
        }
    }
    // Cross-sections grow slightly around the base, then taper along the
    // leading edge. The same structure gives a load-bearing fin its profile.
    void TideBlade(V root,V reach,V edge,double width,double thick,int dye,int tip){
        V y=reach.Unit(body.up),z=edge.Reject(y).Unit(body.nose);
        Axes frame=new Axes(z.Cross(y),y,z);
        for(int j=0;j<=8;j++){
            double f=j/8.0;
            double w=Ease.Mix(.81,1,Ease.Ramp(f,0,.29))*(1-.91*Ease.Ramp(f,.28,1));
            double depth=thick*(1-.73*f);
            V q=root+reach*f+z*(width*.21*Math.Sin(f*Math.PI));
            TideOval(q,frame,new V(depth,.68+reach.Length*.123,.74+w*width),j<6?dye:tip);
        }
    }
    void TideSpines(){
        Axes a=tideRibFrame;
        for(int j=0;j<9;j++){
            int side=j%2==0?-1:1;
            double t=j/8.0;
            double f=1.0-Math.Abs(t-.55)*1.7;
            double z=Ease.Mix(.91,-.91,t);
            double y=.91*tideRibs.y*Math.Sqrt(1.0-z*z);
            V root=tideMass+a.Project(3.23*side,y,tideRibs.z*z);
            V reach=a.Project(2.39*side,6.92+15.32*f,-3.96);
            TideBlade(root,reach,a.nose,3.46+2.78*f,2.47,TQuill,TBill);
        }
    }
    void TideShell(){
        Axes a=tideRibFrame;
        double ry=tideRibs.y,rx=tideRibs.x,rz=tideRibs.z;
        TideOval(tideMass+a.up*4.13,a,new V(rx+1.62,ry,rz),TMark);
        for(int j=-2;j<=2;j++){
            double angle=j*.632;
            V normal=a.up*Math.Cos(angle)+a.side*Math.Sin(angle);
            Axes frame=a.Turn(0,0,-angle);
            for(int i=-2;i<=2;i++){
                double z=i*.363+(j%2==0?0:.084);
                double arc=Math.Sqrt(1-z*z);
                V q=tideMass+a.Project((rx+1.76)*Math.Sin(angle)*arc,4.1+ry*Math.Cos(angle)*arc,rz*z);
                int dye=(i+j)%2==0?TBill:TWarm;
                TideOval(q,frame,new V(6.64*arc,2.92,5.19),dye);
                if(Math.Abs(j)==2||i%2==0){
                    V tip=q+normal*(Math.Abs(j)==2?8.86:5.61)-a.nose*3.51;
                    TideTube(q,V.Mix(q,tip,.51),tip,3.46,.83,TCream,6);
                }
            }
        }
    }
    void TideFrill(){
        bool hat=look.CardHead!=0||look.Hat!=HatType.None;
        V root=head+face.Project(0,6.78,hat?-13.56:-10.2);
        Axes a=face.Turn(0,hat?-.54:-.37,0);
        TideOval(root,a,new V(25.88,21.74,4.86),TMark);
        for(int j=-4;j<=4;j++){
            double t=j*.48;
            V n=a.Project(Math.Sin(t),Math.Cos(t),0);
            V q=root+a.Project(23.39*Math.Sin(t),20.27*Math.Cos(t),0);
            TideOval(q,a,new V(6.61,6.22,3.81),TFur);
            if(j%2==0)TideOval(q+a.nose*3.41,a,new V(3.36,3.16,1.27),TBill);
            V tip=q+n*9.1-a.nose*2.86;
            TideTube(q+n*3.6,V.Mix(q,tip,.87),tip,3.63,.71,TCream,5);
        }
        for(int s=-1;s<=1;s+=2){
            V p0=head+face.Project(10.48*s,9.53,9.35);
            V tip=p0+face.Project(3.11*s,13.16,18.52);
            TideTube(p0,p0+face.Project(1.24*s,9.67,7.18),tip,4.36,.57,TCream,12);
        }
        V nose=head+face.Project(0,.41,19.92);
        TideTube(nose,nose+face.Project(0,5.81,1.14),nose+face.Project(0,9.82,4.23),3.67,.73,TCream,7);
    }
    void TideJaw(){
        bool rex=tide==CardTide.Rex,trike=tide==CardTide.Trike;
        bool high=tide==CardTide.Longneck;
        double w=rex?13.89:trike?9.21:9.36;
        double h=rex?6.92:4.43;
        double z=rex?12.75:trike?9.82:8.23;
        double gap=(rex?1.24:.51)+(rex?6.34:3.61)*p.mouth;
        V muzzle=head+face.Project(0,rex?-2.89:-3.29,tideCrown.z*(rex?.87:.84));
        int skin=trike?TQuill:high?TBib:TWarm;
        TideOval(muzzle,face,new V(w,h,z),skin);
        V jaw=muzzle-face.up*(h*.81+gap);
        TideOval(jaw-face.nose*.87,face,new V(.96*w,h*.54,.98*z),TBib);
        V seam=V.Mix(muzzle,jaw,.73);
        TideOval(seam,face,new V(w*.967,gap*.49+1.37,z*.988),TDark);
        if(p.mouth>.24)TideOval(seam+face.Project(0,-gap*.26,z*.58),face,new V(.52*w,1.12,z*.45),TRose);
        if(rex)for(int i=-1;i<=1;i++){
            double t=i*.78+.11;
            V top=muzzle+face.Project(w*.89*Math.Sin(t),-h*.31,z*.91*Math.Cos(t));
            V tip=top-face.up*(i==0?3.29:i<0?4.52:4.16);
            TideTube(top,V.Mix(top,tip,.42),tip,1.57,.42,TWhite,4);
        }
        for(int s=-1;s<=1;s+=2){
            V nose=muzzle+face.Project(s*w*.41,h*.46,z*.79);
            TideOval(nose,face,new V(1.22,.86,1.41),TDark);
            if(tide==CardTide.Ankylo){
                V side=head+face.Project(13.17*s,4.64,-2.1);
                V tip=side+face.Project(s*10.48,4.89,-4.68);
                TideTube(side,V.Mix(side,tip,.56),tip,4.48,.69,TCream,6);
            }
        }
    }
    void TidePterosaur(){
        V f=(chest-hips).Unit(body.up);
        V x=body.side.Reject(f).Unit(body.side);
        TideRib(V.Mix(chest,hips,.49),new Axes(x,x.Cross(f),f),13.78,12.83,13.54+.5*(chest-hips).Length);
        TideTube(chest,V.Mix(chest,head,.47)+body.nose*3.81,head,10.86,8.7,TFur,10);
        tideNeck=V.Mix(chest,head,.39);tideRadius=11.26;
        TideOval(head,face,tideCrown,TSkull);
        V crest=head+face.Project(0,7.82,-7.63);
        bool hat=look.CardHead!=0||look.Hat!=HatType.None;
        TideBlade(crest,face.Project(0,hat?9.17:13.72,-29.63),face.up,6.74,4.11,TMark,TQuill);
        V bill=head+face.Project(0,-1.26,9.73);
        TideBlade(bill,face.Project(0,-4.61,27.83),face.side,6.87,4.92,TBill,TOrange);
        V chin=bill-face.up*5.44;
        if(p.stretch>.06)TideUnderbill(chin+face.Project(0,-2.38-5.11*p.mouth,25.62));
        TideBlade(chin,face.Project(0,-2.38-5.11*p.mouth,25.62),face.side,5.63,2.24,TSand,THoney);
        for(int i=0;i<2;i++){
            int s=i==0?1:-1;
            V side=body.side*s;
            V target=paws[i];
            V joint=chest+side*10.31+body.up*1.71;
            double pull=Ease.Ramp((target-chest).Dot(body.nose),4.18,23.21);
            double air=Ease.Limit(Math.Max(tideFlight,Ease.Ramp((target-chest).Dot(side),23,42)));
            double open=Math.Max(air,pull);
            V folded=hips+side*18.45+body.Project(0,-1.84,-18.13);
            V wrist=V.Mix(folded,V.Mix(target,joint,.24)+side*6.34,open);
            wrist=TideLift(wrist,7.46);
            V front=V.Mix(joint,wrist,.62)+body.nose*(10.26+4.16*air)+side*5.41;
            V tip=wrist+(wrist-front).Unit(side)*(13.74+11.63*air)+side*(4.93*open);
            tip=TideLift(tip,2.84);
            V back=V.Mix(hips+side*8.62,folded,.37*(1-open))-body.nose*7.82;
            V bow=V.Mix(wrist,back,.54)-body.nose*(14.16*open)-body.up*(5.11*(1-open));
            V previous=joint;
            V edge=V.Mix(body.up,body.nose*(-1),open);
            // The leading digit bends with the wrist, while the trailing
            // membrane remains attached to the hip through each downstroke.
            for(int k=0;k<=18;k++){
                double t=k/18.0;
                V a=V.Quad(joint,front,tip,t);
                V b=V.Quad(back,bow,tip,t);
                V axis=(b-a).Unit(edge);
                V spanAxis=(tip-joint).Reject(axis).Unit(side);
                Axes strip=new Axes(spanAxis,spanAxis.Cross(axis),axis);
                TideOval(V.Mix(a,b,.5),strip,new V(3.69,1.68,(b-a).Length*.5+1.66),TQuill);
                Line3(previous,a,3.14-2.01*t,TFur);
                previous=a;
                if(k==5||k==11)Line3(a,b,1.78,TMark);
            }
            V hook=V.Quad(joint,front,tip,.49);
            Line3(hook,hook+body.Project(0,3.64,3.42),1.66,TCream);
            TideLeg(i);
        }
    }
}
#endif
