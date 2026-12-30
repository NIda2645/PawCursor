using System;

internal sealed partial class Cat
{
    const int MHead=225, MBody=226, MFin=227, MTip=228, MBell=229, MGlow=230, MBubble=231, MBubbleShine=232, MArc=233;
    double marineWidth,marineHeight,marineDepth;
    V bubbleCenter;
    double bubbleSize;
    void MarineBody()
    {
        yarnRadius=0;
        bool seal=animal.Guest==GroveKind.Seal,shark=animal.Guest==GroveKind.Shark;
        bool bell=animal.Guest==GroveKind.Jellyfish;
        double pulse=Ease.Limit(p.cradle.y);
        marineWidth=seal?21.7:shark?19.4:bell?24.5-3.6*pulse:21.3;
        marineHeight=seal?17.94:shark?15.4:bell?17.7+2.15*pulse:19.2;
        marineDepth=seal?17.65:shark?19.46:bell?19.94-3.04*pulse:18.8;
        headSize=marineHeight/16;
        Oval(head,face,marineWidth,marineHeight,marineDepth,bell?MBell:MHead);
        MarineBubble();
        if(seal||shark)MarineSwimmer(seal);
        else MarineArms(bell,pulse);
        MarineFace(seal,shark,bell);
        Garment();
    }
    void MarineBubble()
    {
        if(p.stretch<=0)return;
        double hold=Ease.Limit(p.stretch),reach=Ease.Ramp(hold,.06,.94);
        if(animal.Guest==GroveKind.Axolotl||animal.Guest==GroveKind.Turtle){
            // Short, webbed arms start at the shoulder. Anchoring the
            // bubble halfway between them would grow it inside the jaw.
            FloatingToy(head+body.Project(0,-15.7-3.15*reach,19.1-4.3*reach),7.45*reach);
            return;
        }
        if(animal.Guest==GroveKind.Shark){
            double bounce=1+Math.Sin(beat*3.17);
            FloatingToy(head+body.Project(.65*p.cradle.x,-12.7+.78*bounce,25.7+1.27*bounce),7.97*reach);
            return;
        }
        bool seal=animal.Guest==GroveKind.Seal,bell=animal.Guest==GroveKind.Jellyfish;
        double depth=seal?22.14:bell?21.3:24.5;
        double drop=seal?21.48:bell?32.3:24.6;
        V toy=head+body.Project(0,-drop+2*(1-reach),depth+2.8*(1-reach));
        // The seal sweeps its flippers out around its cheeks first.
        if(seal)for(int i=0;i<2;i++){
            int side=1-2*i;
            V grip=toy+body.Project(side*10.05,-1.8,-7.9);
            paws[i]=V.Mix(paws[i],grip,hold)+body.Project(side*4.3,-5,0)*(4*hold*(1-hold));
        }
        FloatingToy(toy,8.81*reach);
    }
    void FloatingToy(V bubble,double r)
    {
        if(r<=0)return;
        yarnRadius=0;
        bubbleCenter=bubble;bubbleSize=r;
        Ball(bubble,(float)r,MBubble);
        if(r>1.5)Ball(bubble+Axes.Camera.Project(-.34*r,.51*r,.73*r),(float)(r*.24),MBubbleShine);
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
        // Never multiply absolute time by a changing velocity. On a desktop
        // that has been open for hours that jumps through thousands of waves.
        double wiggle=beat*(bell?1.93:1.61)+.41*p.cradle.x;
        double drive=Ease.Limit(p.cradle.z);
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
            double x=Math.Sin(a),z=Math.Cos(a);
            double phase=wiggle-j*.74;
            double wave=Math.Sin(phase),sweep=Math.Cos(phase);
            V start=skirt+face.Project(x*radius*.77,2,z*11.5);
            double extension=front&&!bell?Ease.Limit(p.gesture):0;
            // Every strand, including the two most visible ones, hangs off
            // the bell and drifts backwards. Only an explicit interaction
            // can reach for a contact point. No alternating walking phase.
            double span=(bell?17.9:25.6)*(1-(bell?.25:.39)*drive-.067*pulse);
            double d=(bell?11.96:21.1)*(1-.24*drive);
            double stagger=j%2==0?1:-1;
            double fall=bell?-3.41+3.82*sweep+1.28*pulse+3*stagger:-1.1+2.41*sweep+2.75*stagger;
            double drift=wave*(bell?4.17:3.55)-drive*(bell?3:6);
            V end=hips+body.Project(x*span+2.4*wave,fall,d*z+drift);
            if(front){
                double active=Math.Max(extension,s>0?p.wristL:p.wristR);
                end=V.Mix(end,paws[s>0?0:1],Ease.Limit(active));
                // Blend from the current stroke, including a tap already in
                // progress. Do not replace the free-swimming anchor itself.
                if(bubbleSize>0)
                    end=V.Mix(end,bubbleCenter+body.Project(s*9.28,-1.3,-5.7),Ease.Limit((p.stretch-.06)/.94));
            }
            V last=start;
            int samples=bell?13:21;
            for(int k=1;k<=samples;k++){
                double t=k/(double)samples;
                double arc=t*(1-t)*4;
                V q=V.Mix(start,end,t);
                if(bell)q+=body.Project(arc*(3.8*Math.Sin(phase-5.4*t)+2.18*x),-1.35*arc,arc*(3.55*Math.Cos(phase-5.9*t)-.75*drive));
                else q+=body.Project(arc*(x*4.2+extension*s*12+1.38*wave),-arc*(3.1+1.85*wave+extension*6),arc*(z*2.91+extension*5+1.88*sweep));
                double r=bell?2.92-1.64*t:6.04-3.24*t;
                q=AboveFloor(q,r);
                int dye=t>.8?MTip:MFin;
                if(look.Print==PrintType.Ring&&t>.56&&t<.76)dye=MArc;
                if(bell)Line3(last,q,r,dye);
                else Round(q,r,dye);
                if(!bell && k%5==4)Round(AboveFloor(q+body.Project(-x*.58,-.3,z*.92)*r,1.52),1.51,GSoft);
                last=q;
            }
            if(bell)Round(AboveFloor(end,2.26),2.26,MGlow);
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
            Oval(at,face,4.07,3.76,3.64,look.Variety==1?GSoft:MTip);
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
