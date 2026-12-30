using System;

// The second set of Grove companions. Extra markings are evaluated in head
// or spine coordinates. Geometry is posed before the common visibility pass.
internal sealed partial class Cat
{
    int WildFace(double x,double y,double z,int c)
    {
        double f=Ease.Ramp(z,0,5);
        switch(animal.Guest){
            case GroveKind.Tiger:{
                double white=Math.Min(Ellipse(x-8.9,y-6.23,5.35,2.09),Ellipse(x,y+6.8,10.7,5.14));
                c=Blend(c,bellyPaint,Ease.Ramp(white,1.22,.72)*f);
                double stripe=Math.Min(Ellipse(x,y-14,2.41,7.6),Ellipse(x-.32*y-3.2,y-14,1.5,5.7));
                stripe=Math.Min(stripe,Math.Min(Ellipse(x-20+.72*y,y-5.6,5.3,1.72),Ellipse(x-19-.57*y,y+4.5,4.5,1.52)));
                return Blend(c,patternPaint,Ease.Ramp(stripe,1.16,.84));
            }
            case GroveKind.Lion:
                c=Blend(c,bellyPaint,Ease.Ramp(Ellipse(x,y+6.35,9,6.1),1.26,.72)*f);
                return Blend(c,patternPaint,Ease.Ramp(Ellipse(x-10.6,y-7.52-.24*(x-10.6),3.72,1.13),1.3,.74)*f);
            case GroveKind.Giraffe:
                return Blend(c,patternPaint,Ease.Ramp(Math.Min(Ellipse(x-16,y-7,4.3,3.61),
                    Ellipse(x-4.5,y-13,3.2,3.85)),1.15,.83));
            case GroveKind.Cow:
                return Blend(c,patternPaint,Ease.Ramp(Ellipse(x-12.7,y-1.6,8.05,9.05),1.14,.87));
            case GroveKind.Skunk:
                return Blend(c,bellyPaint,Ease.Ramp(x,2.5+.033*y*y,.77+.024*y*y)*Ease.Ramp(y,-3,1));
            case GroveKind.Monkey:
                return Blend(fur,bellyPaint,Ease.Ramp(Math.Min(Ellipse(x-8.95,y-.4,9.55,10.45),
                    Ellipse(x,y+7.37,14.6,8.51)),1.14,.89)*f);
            case GroveKind.Beaver:
                return Blend(c,bellyPaint,Ease.Ramp(Ellipse(x-5,y+5.3,7.87,4.44),1.3,.7)*f);
            case GroveKind.Woodpecker:
                c=Blend(c,bellyPaint,Ease.Ramp(y+.31*x,12,9.2)*f);
                c=Blend(c,patternPaint,Ease.Ramp(Math.Abs(y-.31*x+2.94),3.41,1.6)*Ease.Ramp(x,3,6));
                return Blend(c,RGB(0xe3343c),Ease.Ramp(y+.17*z,11.35,12.67));
            case GroveKind.Peacock:{
                double d=Math.Min(Ellipse(x-12,y-5.27-.27*(x-12),7.28,1.9),Ellipse(x-12,y+4.22,6.59,1.56));
                return Blend(fur,look[2]!=0?patternPaint:RGB(0xfff9de),Ease.Ramp(d,1.27,.65)*f);
            }
            default:return Blend(c,peach,.66*Ease.Ramp(Ellipse(x-14,y+4.55,3.26,1.79),1.3,.6)*f);
        }
    }

    int MeadowCoat(V q)
    {
        V v=q-hips;
        double x=v.Dot(bodyAcr),s=v.Dot(bodyFwd),h=v.Dot(brow);
        double pale=Ease.Ramp(h,-8,-13.7);
        int c=Blend(fur,bellyPaint,pale);
        switch(animal.Guest){
            case GroveKind.Tiger:{
                double band=Math.Abs(Ease.Fraction((s+Math.Abs(x)*.39+.012*h*h)/10.35)-.5);
                return Blend(c,patternPaint,Ease.Ramp(band,.18,.11)*Ease.Ramp(h,-10,3));
            }
            case GroveKind.Giraffe:{
                double row=Math.Floor(s/10.42);
                double dx=Ease.Fraction((x+.54*h)/12.55+.5*row)-.5;
                double dy=Ease.Fraction(s/10.42)-.5;
                return Blend(c,patternPaint,(1-pale*.64)*Ease.Ramp(dx*dx+dy*dy,.193,.128));
            }
            case GroveKind.Cow:{
                double d=Math.Min(Ellipse(x-5,s-2,9.75,10.4),Ellipse(x+14,s-17,6.7,11.72));
                d=Math.Min(d,Ellipse(x-13,s-26,6.27,8.36));
                return Blend(c,patternPaint,Ease.Ramp(d,1.23,.89));
            }
            case GroveKind.Skunk:
                return Blend(c,bellyPaint,Ease.Ramp(Math.Abs(Math.Abs(x)-7.45),4.31,2.85)*Ease.Ramp(h,-2,4));
            case GroveKind.Sheep:return bellyPaint;
            default:return c;
        }
    }

    void MeadowEar(int s,V root,Axes basis,double scale)
    {
        var k=animal.Guest;
        double r=animal.Ear*scale;
        bool flap=k==GroveKind.Elephant;
        bool lop=k==GroveKind.Giraffe || k==GroveKind.Sheep || k==GroveKind.Cow;
        double w=r*(flap?.86:lop?.59:.83);
        double height=flap?1.03*r:.88*r;
        V pos=root+basis.up*(r*.55);
        if(flap){
            pos=head+face.Project(s*20.6,.18,-5.43)*headSize;
            basis=face.Turn(s*(.23+.25*p.gesture*Math.Sin(beat*9)),0,s*.29);
        }
        if(lop)pos+=face.side*(2.7*s)-face.up*1.07;
        if(k==GroveKind.Monkey)pos=head+face.Project(20.82*s,2.13,-1.46)*headSize;
        if(k==GroveKind.Lion)pos+=face.Project(s*2.36,2.2,1.3);
        int coatId=k==GroveKind.Cow||k==GroveKind.Tiger?GDetail:GCoat;
        Oval(pos,basis,w,height,4.16*scale,coatId);
        Oval(pos+basis.nose*(2.66*scale),basis,w*.72,height*.68,2.33*scale,
            look[2]!=0?GDetail:GInner);
        if(k==GroveKind.Pig){
            V top=pos+basis.up*(.5*r);
            Chain(top,top+basis.Project(s*5,1.66,4.2),pos+basis.Project(s*7.45,-3.72,4.2),
                5.38,1.5,GBlush,7);
        }
    }

    void MeadowTail()
    {
        var k=animal.Guest;
        double fold=1-.71*p.tuck;
        double wag=animal.Wag*Math.Sin(beat*4.76)+p.tiltTip;
        V basePt=hips+body.Project(0,4,-10);
        int tip=look[5]==0?GDetail:GTip;
        if(k==GroveKind.Sheep){
            Round(AboveFloor(basePt-body.nose*5.91,6.82),6.9,look[5]==0?GSoft:GTip);
            return;
        }
        if(k==GroveKind.Pig){
            V last=basePt;
            for(int j=1;j<=22;j++){
                double a=j*.405;
                V at=AboveFloor(basePt+body.Project(4.1*Math.Sin(a),4.1-4.1*Math.Cos(a)+j*.19,-.72*j),1.97);
                Line3(last,at,1.97,look[5]==0?GInner:GTip);last=at;
            }
            return;
        }
        if(k==GroveKind.Beaver){
            V end=AboveFloor(basePt+body.Project(23+2*wag,34*p.gesture-13,-22+9*p.gesture),4.77);
#if PAW_CARD_LAB
            if(p.shoreSwim>0)end=ShorePaddle(basePt,end,true);
#endif
            V axis=(end-basePt).Unit(body.nose*-1);
            V side=body.up.Cross(axis).Unit(body.side);
            Axes paddle=new Axes(side,axis.Cross(side),axis);
            V mid=V.Mix(basePt,end,.63);
            Oval(mid,paddle,9.38,4.24,(end-basePt).Length*.58,PaddleMaterial(basePt,end,tip));
            for(int i=-1;i<=1;i++){
                V at=mid+paddle.nose*(i*6.64)+paddle.up*3.1;
                for(int s=-1;s<=1;s+=2)Line3(at-paddle.Project(6,0,s*3.28),at+paddle.Project(6,0,s*3.28),1.25,GShade);
            }
            return;
        }
        bool bold=k==GroveKind.Skunk,loop=k==GroveKind.Monkey,catTail=k==GroveKind.Tiger||k==GroveKind.Lion;
        double l=animal.Length/52;
        V start=basePt,streakFront=basePt,streakBack=basePt;
        if(look.Print==PrintType.Ring)tail[0]=basePt;
        for(int j=1;j<=Segments;j++){
            double t=j/(double)Segments;
            V offset;
            if(loop){
                double a=t*5.32-2.24;
                offset=body.Project(22+15.37*Math.Cos(a)+2*wag*t,fold*(17.6+13.42*Math.Sin(a)),-14*t);
                offset=offset*Ease.Ramp(t,0,.28);
            }else if(bold){
                offset=V.Quad(new V(),new V(51+wag*5,14*fold,-42),
                    new V(22+3*wag,(47+7*p.gesture)*fold,-7),t);
                offset=body.Transform(offset);
            }else{
                offset=body.Project((36+5*wag)*l*t,(catTail?26*l*t*t*t+4*wag*t*t:-4*t)*fold-11*Math.Sin(t*3),
                    -l*(26*t+12*Math.Sin(3*t)));
            }
            double radius=animal.Fluff*(bold?.46+.68*Math.Sin(2.65*t):.92-.21*t);
            V at=AboveFloor(basePt+offset,radius);
            int id=k==GroveKind.Tiger && ((int)(t*9)%2==0)?GDetail:GCoat;
            if(t>.78 && look[5]!=0)id=GTip;
            Line3(start,at,radius,RingNode(id,at,j));start=at;
            if(bold){
                double r=radius*.47;
                V a=AboveFloor(at+body.nose*radius*.69,r);
                V b=AboveFloor(at-body.nose*radius*.69,r);
                Line3(streakFront,a,r,look[5]==0?GSoft:GTip);
                Line3(streakBack,b,r,look[5]==0?GSoft:GTip);
                streakFront=a;streakBack=b;
            }
        }
        if(!loop && !bold && k!=GroveKind.Tiger)
            Oval(AboveFloor(start,4.91),body.Turn(0,0,-.52),4.3,6.06,4.17,tip);
    }
}
