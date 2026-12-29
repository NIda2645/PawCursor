using System;

internal sealed partial class Cat
{
    const int MHead=225, MBody=226, MFin=227, MTip=228, MBell=229, MGlow=230;
    double marineWidth,marineHeight,marineDepth;
    void MarineBody()
    {
        yarnRadius=0;
        bool seal=animal.Guest==GroveKind.Seal,shark=animal.Guest==GroveKind.Shark;
        bool bell=animal.Guest==GroveKind.Jellyfish;
        double pulse=Ease.Limit(p.cradle.y);
        marineWidth=seal?21.7:shark?19.4:bell?24.5-3.6*pulse:21.3;
        marineHeight=seal?17.94:shark?15.4:bell?17.7+2.15*pulse:19.2;
        marineDepth=seal?17.65:shark?19.46:bell?18.6:18.8;
        headSize=marineHeight/16;
        Oval(head,face,marineWidth,marineHeight,marineDepth,bell?MBell:MHead);
        if(seal||shark)MarineSwimmer(seal);
        else MarineArms(bell,pulse);
        MarineFace(seal,shark,bell);
        Garment();
        if(p.stretch>.06){
            yarnRadius=9.45*Ease.Ramp(p.stretch,.06,.42);
            yarnPos=AboveFloor(Place(new V(0,yarnRadius+.2,44)),yarnRadius);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
    }

    // Put the neck piece on a real cross-section of each form. The shark's
    // collar is perpendicular to its spine, the jelly's follows the skirt.
    void MarineCollar(ref V pos,ref Axes collar,ref double r,ref double size,
        ref V front,ref V axis,ref V side)
    {
        bool fish=animal.Guest==GroveKind.Shark;
        bool bell=animal.Guest==GroveKind.Jellyfish;
        bool seal=animal.Guest==GroveKind.Seal;
        size=bell?.78:.74;
        axis=fish?body.nose:bell?face.up:body.up;
        side=fish?body.side:bell?face.side:body.side;
        front=axis.Cross(side).Unit(body.nose);
        collar=new Axes(side,axis,front);
        r=fish?17.96:seal?16.13:bell?marineWidth:19.84;
        pos=fish?V.Mix(head,chest,.59):head-axis*(bell?10.53:seal?15.79:12.19);
        if(!fish&&!seal&&!bell)pos+=body.nose*1.38;
    }

    void MarineSwimmer(bool seal)
    {
        V hub=V.Mix(chest,hips,.53);
        Oval(hub,body,seal?18.75:16.71,seal?15.9:14.5,23.46,MBody);
        Chain(hips,chest,head,seal?14:12.9,seal?16.3:15.6,MBody,8);
        V root=hips+body.Project(0,0,-6);
        if(!seal){
            // A vertical swept caudal fin and triangular dorsal fin.
            V end=root+body.Project(-10*p.cradle.x,1.25,-22.6);
            Chain(root,root+body.Project(-4*p.cradle.y,1,-10.3),end,12.16,4.79,MBody,12);
            for(int s=-1;s<=1;s+=2){
                V tip=end+body.Project(0,s>0?15.6:-10,-9.5);
                Chain(end,end+body.Project(0,s*8.4,-.7),tip,5.81,1.23,MTip,11);
            }
            V spine=hub+body.up*11.41;
            for(int j=0;j<=11;j++){
                double t=j/11.0;
                Oval(spine+body.Project(0,16*t,-11*t*t),body,4.14-3.19*t,2,12.3-11.52*t,MFin);
            }
        }
        for(int i=0;i<2;i++){
            int s=1-2*i;
            V start=chest+body.Project(11.6*s,-1.6,0);
            V end=paws[i];
            if(seal){
                V tailBase=V.Mix(paws[2+i],hips,.13);
                Chain(hips,root,tailBase,11.46,4.15,MBody,9);
                Oval(tailBase,body.Turn(-s*.54,-.15,0),6.73,3.87,10.22,MTip);
                V mid=V.Mix(start,end,.57)+body.Project(8*s,1.31,0);
                Chain(start,mid,end,6.88,3.83,MFin,13);
                Oval(end,body.Turn(s*.27,.36*p.gesture,.56*s*p.gesture),4.38,3.31+1.43*p.gesture,5.12,MTip);
            }else{
                for(int j=0;j<=12;j++){
                    double t=j/12.0;
                    V q=V.Mix(start,end,t);
                    Oval(q,body.Turn(s*.26,0,-s*.35),5.24-3.4*t,4.55-3.28*t,10.73-8.76*t,MFin);
                }
                for(int j=0;j<3;j++){
                    V a=head+face.Project(s*18.25,-1,4.1-3.4*j);
                    Oval(a,face.Turn(0,-.32,0),1.65,3.61-.24*j,.71,look.Variety==2?GEdge:GDetail);
                }
            }
        }
    }

    void MarineArms(bool bell,double pulse)
    {
        V skirt=head-face.up*(bell?6.83:13.1);
        double radius=marineWidth*(bell?.95:.71);
        double wiggle=beat*(2.1+p.cradle.z*1.5);
        if(bell){
            for(int j=0;j<12;j++){
                double a=j*Ease.Tau/12;
                V q=skirt+face.Project((radius-2.3)*Math.Sin(a),-1.5+.43*Math.Sin(wiggle+j),14.5*Math.Cos(a));
                Oval(q,face.Turn(a,0,0),6.23,5.41,4.42,MGlow);
            }
        }else Round(V.Mix(chest,head,.24),13.1,MBody);
        for(int j=0;j<8;j++){
            double a=(j+.5)*Ease.Tau/8;
            int s=j<4?1:-1;
            bool front=j==0||j==7;
            double x=Math.Sin(a),z=Math.Cos(a),wave=Math.Sin(wiggle+j*1.78);
            V start=skirt+face.Project(x*radius*.77,2,z*11.5);
            double extension=front?Ease.Limit(p.gesture):0;
            V end;
            if(front)end=paws[s>0?0:1];
            else if(bell)end=AboveFloor(skirt+body.Project(x*(15.6+2*wave)+3*wave,-26-6*wave+4*pulse,10*z-7*p.cradle.z),2);
            else end=AboveFloor(hips+body.Project(x*(26+wave*2),-7.4+wave*.7,25*z+5+2*wave),3.65);
            V last=start;
            int samples=bell?13:21;
            for(int k=1;k<=samples;k++){
                double t=k/(double)samples;
                double arc=t*(1-t)*4;
                V q=V.Mix(start,end,t);
                if(bell)q+=body.Project(arc*(4.38*Math.Sin(6.2*t+wiggle+j)+3*x),0,-arc*p.cradle.z*6);
                else q+=body.Project(arc*(x*4.66+extension*s*12),-arc*(7+extension*6),arc*(z*2.91+extension*5));
                double r=bell?2.92-1.64*t:6.04-3.24*t;
                q=AboveFloor(q,r);
                if(bell)Line3(last,q,r,t>.8?MTip:MFin);
                else Round(q,r,t>.8?MTip:MFin);
                if(!bell && k%5==4)Round(AboveFloor(q+body.Project(-x*.58,-.3,z*.92)*r,1.52),1.51,GSoft);
                last=q;
            }
            if(bell)Round(end,2.45,MGlow);
            else if(front && extension>.16){
                double f=Ease.Ramp(extension,.16,.84);
                V pt=end;
                for(int k=1;k<=10;k++){
                    double g=k*.313;
                    V q=end+body.Project(-s*5.28*(1-Math.Cos(g)),5.48*Math.Sin(g),k*.35)*f;
                    Line3(pt,q,2.8-.14*k,MTip);pt=q;
                }
            }
        }
    }

    void MarineFace(bool seal,bool shark,bool bell)
    {
        double w=marineWidth,h=marineHeight,d=marineDepth;
        double open=Ease.Limit(p.open*(1-p.happy));
        double x=w*.495,y=bell?.61:1.61,z=d*Math.Sqrt(1-.495*.495-y*y/(h*h));
        for(int s=-1;s<=1;s+=2){
            Axes a=face.Turn(s*.43,-.04,0);
            V eye=head+face.Project(s*x,y,z);
            double r=animal.Eye*(seal?.96:.9);
            if(open<.21){
                for(int i=-4;i<=4;i++){
                    double u=i*.25;
                    Round(eye+a.Project(3.12*u,.57-u*u,.28),.78,GInk);
                }
            }else{
                Oval(eye,a,r,r*open,1.41,WEye);
                V irisAt=eye+a.Project(p.gazeX*.72,p.gazeY*.51*open,1.13);
                Oval(irisAt,a,r*.74,r*.81*open,1.09,GInk);
                if(open>.48){
                    Round(irisAt+a.Project(-1.26,1.45*open,1.01),1.17,WLight);
                    Round(irisAt+a.Project(1.43,-1.19*open,1.01),.57,WLight);
                }
            }
            Oval(eye+a.Project(.64*s,-5.34,-.57),a,2.87,1.12,.69,GBlush);
        }
        V at=head+face.Project(0,-3.87,d-.21);
        if(seal){
            for(int s=-1;s<=1;s+=2){
                Oval(at+face.side*(3.01*s),face,4.74,3.49,2.58,GSoft);
                for(int j=-1;j<=1;j++){
                    V a=at+face.Project(5.67*s,-.74+1.48*j,2.2);
                    Line3(a,a+face.Project(9.77*s,j*1.67,-.74),.38,GEdge);
                }
                Line3(at+face.Project(0,-.64,2.86),at+face.Project(s*2.47,-1.91,2.63),.49,GInk);
            }
            Oval(at+face.Project(0,1.87,2.52),face,2.92,1.84,1.5,GInk);
        }else if(!bell&&!shark){
            Oval(at,face,4.07,3.76,3.64,MTip);
            Oval(at+face.nose*3.22,face,2.14,1.58+p.mouth*.72,.9,GInk);
        }else{
            double width=shark?7.14:3.5;
            for(int j=-10;j<=10;j++){
                double u=j/10.0;
                V q=at+face.Project(u*width,u*u*1.75,-u*u*(shark?1.16:.37));
                Round(q,.61,GInk);
            }
            if(shark && p.mouth+p.gesture>.045){
                double gape=Ease.Limit(.17+.85*p.mouth+.61*p.gesture);
                Oval(at-face.up*.71,face,6.46,1.04+gape*2.16,1.08,GInk);
                for(int i=-2;i<=2;i++){
                    V q=at+face.Project(i*2.31,1.18*gape+.24,1.08-.09*i*i);
                    Chain(q,q-face.up*gape,q-face.up*(2.2*gape),.95*Ease.Ramp(gape,.16,.45),.21,GIvory,4);
                }
            }
        }
    }
}
