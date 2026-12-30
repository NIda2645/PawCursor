using System;

// Depth-tested materials. Every prop and marking is attached to the current
// head, spine or paws so turning away also hides the far side.
internal sealed partial class Cat
{
    const int GroveMaterial=200, GCoat=200, GDetail=201, GSoft=202, GInner=203, GInk=204,
        GTip=205, GLight=206, GOrange=207, GLeaf=208, GWood=209, GStem=210, GStone=211,
        GShade=212, GShell=213, GGlow=214, GEdge=215, GMuzzle=216, GWing=217, GGold=218,
        GIvory=219, GBlush=220, GTeal=221, GCrimson=222, GTailEye=223;
    V shellCenter;
    // Some species have a tuft, shell or broad paddle instead of a
    // segmented tail. Keep a single soft arc at the base on short-tailed
    // forms, and use the actual tail axis for paddles.
    const int GRing=224;
    V ringStart,ringAxis;
    int TailTint(int c,double amount){
        int line=look[8]!=0?overlayPaint:Blend(bellyPaint,RGB(0xffecd1),.41);
        int other=Blend(fur,RGB(0x543c32),.51);
        int gap=Math.Abs((fur&255)-(line&255))+Math.Abs(((fur>>8)&255)-((line>>8)&255))+Math.Abs(((fur>>16)&255)-((line>>16)&255));
        // Keep pale fur legible without a black band on light coats.
        if(gap<110&&look[8]==0)line=other;
        if(look[5]!=0)line=look[8]==0?tipPaint:Blend(line,tipPaint,.42);
        return Blend(c,line,amount);
    }
    int RumpInk(V rel,int c){
        double x=rel.Dot(bodyAcr),h=rel.Dot(brow),t=rel.Dot(bodyFwd);
        double edge=t+.024*x*x-.023*h*h+3.43+.62*Math.Sin(.28*x);
        double sweep=Ease.Pulse(edge,0,5.49)*Ease.Ramp(h,-10,4);
        return TailTint(c,.79*sweep);
    }
    int PaddleMaterial(V start,V end,int paint){
        if(look.Print!=PrintType.Ring)return paint;
        ringStart=start;
        V axis=end-start;ringAxis=axis*(1/Math.Max(1,axis.Squared));
        return GRing;
    }
    // Preserve the ordered line samples for the same continuous
    // material projection used by the native articulated tails.
    int RingNode(int original,V position,int i){
        if(look.Print!=PrintType.Ring)return original;
        tail[i]=position;return Tail+i;
    }


    int GroveInk(V q,int id,double light)
    {
        if(id>=245)return MicroInk(q,id,light);
        if(id>=234)return FieldInk(q,id,light);
        if(id>=225)return MarineInk(q,id,light);
        int c;
        switch(id){
            case GRing:{
                double along=(q-ringStart).Dot(ringAxis);
                double border=Ease.Pulse(along,.79,.17);
                return Velvet(TailTint(Blend(fur,patternPaint,.48),border*.95),light);
            }
            case GCoat:c=fur;break;
            case GDetail:c=patternPaint;break;
            case GSoft:c=bellyPaint;break;
            case GInner:c=peach;break;
            case GInk:c=pupil;break;
            case GEdge:c=seam;break;
            case GTip:c=look[5]!=0||look.Variety!=0?tipPaint:Blend(fur,bellyPaint,.58);break;
            case GLight:c=Blend(bellyPaint,fur,.32);break;
            case GOrange:c=RGB(0xff8a17);break;
            case GLeaf:c=RGB(0x6eaa45);break;
            case GWood:c=RGB(0x91502a);break;
            case GStem:c=RGB(0x496929);break;
            case GStone:c=RGB(0x7195a4);break;
            case GShade:c=Blend(patternPaint,fur,.38);break;
            case GShell:return ShellInk(q,light);
            case GGlow:{
                double wave=.5+.5*Math.Cos(beat*3.02);
                double brightness=Ease.Limit(.18+.57*wave+.81*p.gesture);
                return Blend(Blend(bellyPaint,RGB(0x668645),.51),RGB(0xffffa3),brightness);
            }
            case GMuzzle:c=Blend(fur,patternPaint,.79);break;
            case GWing:c=look[5]!=0||look.Variety!=0?tipPaint:animal.Accent;break;
            case GIvory:c=RGB(0xfff6dd);break;
            case GBlush:c=Blend(peach,RGB(0xff9094),.36);break;
            case GTeal:c=look[5]!=0?tipPaint:RGB(0x149689);break;
            case GCrimson:c=RGB(0xe53442);break;
            case GTailEye:c=look[2]!=0?patternPaint:RGB(0x152171);break;
            default:c=RGB(0xe4a148);break;
        }
        if(look.Variety!=0)c=CoatMark(q,id,c);
        if(animal.Guest==GroveKind.Hedgehog&&(id==GDetail||id==GShade)){
            V delta=q-hips;
            if(look.Print==PrintType.Ring)c=RumpInk(delta,c);
            if(look.Print==PrintType.Saddle){
                double h=delta.Dot(brow);
                c=Blend(c,Blend(fur,RGB(0x462d29),.73),.78*Ease.Ramp(h,6,15)*Ease.Ramp(delta.Dot(bodyFwd),24,4));
            }
        }
        if(look.Print==PrintType.Tips&&(animal.Guest==GroveKind.Bat||animal.Guest==GroveKind.Owl)){
            double h=(q-head).Dot(face.up)*invHead;
            c=Blend(c,Blend(overlayPaint,RGB(0xffe6cd),.46),Ease.Ramp(h,14.3,21.4));
        }
        return Velvet(c,light);
    }

    int ShellInk(V q,double light)
    {
        V v=body.Inverse(q-shellCenter);
        double x=Math.Abs(v.x),z=Math.Abs(v.z);
        double mid=Math.Max(x*.94,z*.82+.49*x);
        double border=Math.Min(Math.Abs(mid-9.22),mid>9.22?
            Math.Min(x,Math.Abs(z-.68*x))+.54:8);
        double edge=Ellipse(x,z,19.34,22.8);
        int dark=look.Print==PrintType.Saddle?overlayPaint:patternPaint;
        int fill=Blend(dark,fur,.18+.27*Ease.Ramp(v.y,3,18));
        if(look.Print==PrintType.Dapple && Ellipse(x-11,z-8,3.5,4)<1)fill=overlayPaint;
        int tile=Blend(fill,Blend(dark,bellyPaint,.54),Ease.Ramp(border,1.35,.32));
        int rim=look[5]==0?bellyPaint:tipPaint;
        if(look.Print==PrintType.Ring)
            tile=Blend(tile,overlayPaint,Ease.Pulse(edge,.64,.14));
        int color=Blend(tile,rim,Ease.Ramp(edge,.85,1.02));
        return Velvet(look.Variety==0?color:CoatMark(q,GShell,color),light);
    }

    int GroveFace(double x,double y,double z)
    {
        if(z<=0 && animal.Guest!=GroveKind.Pangolin)return fur;
        double lip=Ease.Ramp(y,-3.6+.018*x*x,-6.6+.018*x*x);
        double fade=Ease.Ramp(z,0,5);
        int c=Blend(fur,bellyPaint,lip*fade);
        if(Grove.Field(animal.Guest))return FieldFace(x,y,z,c);
        if(animal.Guest>=GroveKind.Lion)return WildFace(x,y,z,c);
        switch(animal.Guest){
            case GroveKind.Owl:{
                double disc=Ellipse(x-9.2,y+.27,10.52,12.5);
                double brow=y-.41*x;
                c=Blend(fur,patternPaint,Ease.Ramp(disc,1.3,.95)*fade);
                c=Blend(c,bellyPaint,Ease.Ramp(disc,1.02,.87)*fade);
                return Blend(c,fur,Ease.Ramp(brow,5.74,8.75));
            }
            case GroveKind.Bat:
                return Blend(fur,patternPaint,Ease.Ramp(Ellipse(x-10,y,8.36,7.56),1.24,.76)*fade*.77);
            case GroveKind.Panda:{
                double dx=x-10.98,dy=y+.13;
                double patch=Ellipse(.87*dx+.5*dy,.87*dy-.5*dx,7.5,10.76);
                return Blend(c,patternPaint,Ease.Ramp(patch,1.12,.88)*fade);
            }
            case GroveKind.Hedgehog:
                return Blend(c,patternPaint,Ease.Ramp(y+.025*x*x,11,13)*fade);
            case GroveKind.Capybara:
                return Blend(fur,patternPaint,.74*Ease.Ramp(Ellipse(x,y+6,11.85,7),1.22,.82)*fade);
            case GroveKind.Otter:
                return Blend(fur,bellyPaint,Ease.Ramp(y+.009*x*x,-1.65,-4.1)*fade);
            default:
                foreach(var spot in animal.Marks)if(spot.Includes(x,y))
                    return Blend(c,spot.pigment==1?bellyPaint:spot.pigment==4?peach:patternPaint,fade);
                return c;
        }
    }

    int FawnCoat(V q)
    {
        V d=q-hips;
        double s=d.Dot(bodyFwd),high=d.Dot(brow),x=Math.Abs(d.Dot(bodyAcr));
        if(high<-7 && s>.16*length)return bellyPaint;
        double zag=Ease.Fraction((s+2.2)/10.8)-.5;
        double dot=Ellipse(zag*10.8,high-5.15,2.21,2.55);
        double dot2=Ellipse((Ease.Fraction((s+7)/10.8)-.5)*10.8,high-11.28,2.17,2.27);
        return Blend(fur,bellyPaint,Ease.Ramp(Math.Min(dot,dot2),1.18,.66)*Ease.Ramp(x,1.9,6.1));
    }

    bool GroveTail()
    {
        if(Grove.Field(animal.Guest)){FieldTail();return true;}
        if(animal.Guest>=GroveKind.Lion){MeadowTail();return true;}
        if(animal.Guest==GroveKind.Otter)return false;
        if(animal.Guest==GroveKind.Squirrel){
            // Two smooth arcs anchored behind the pelvis and swaying at the tip.
            double rise=Ease.Ramp(p.head.y,19,47)*(1-.77*p.tuck);
            double flex=Math.Sin(beat*3.81)*3.4+4*p.tiltTip;
            V root=hips+body.Project(0,3,-10);
            V lower=root+body.Project(23+flex,1,-25);
            V bend=root+body.Project(31+flex,24*rise,-22);
            V high=root+body.Project(38+flex,47*rise,-19);
            V curl=root+body.Project(21+flex,56*rise,-9);
            V end=root+body.Project(18+flex,43*rise,-2);
            for(int j=0;j<=Segments;j++){
                double t=j/(double)Segments;
                V arc=t<.46?V.Quad(root,lower,bend,t/.46):V.Quad(bend,high,
                    V.Mix(curl,end,Ease.Ramp(t,.75,1)),(t-.46)/.54);
                double r=animal.Fluff*(.38+.72*Ease.Window(t,0,.47,.76,1.06)-.29*Ease.Ramp(t,.79,1));
                tail[j]=AboveFloor(arc,r);
                Round(tail[j],r,Tail+j);
            }
        }else if(animal.Guest==GroveKind.Panda || animal.Guest==GroveKind.Deer){
            V pos=hips+body.Project(0,3,-15);
            Oval(AboveFloor(pos,5),body.Turn(0,-.37+.27*p.tiltTip,0),4.8,4.21,animal.Length*.63,GSoft);
        }
        return true;
    }

    bool GroveEar(int side,V root,Axes a,double scale)
    {
        var kind=animal.Guest;
        if(Grove.Field(kind)){FieldEar(side,root,a,scale);return true;}
        if(kind>=GroveKind.Lion){MeadowEar(side,root,a,scale);return true;}
        if(kind==GroveKind.Otter)return false;
        double r=animal.Ear*scale;
        double w=r*(kind==GroveKind.Koala?.88:kind==GroveKind.Deer?.56:.81);
        V pos=root+a.up*(r*.55);
        if(kind==GroveKind.Koala)pos+=face.side*(side*3.2)-face.up*1.4;
        if(kind==GroveKind.Hedgehog)pos+=face.nose*8.4-face.up*1.6;
        if(kind==GroveKind.Capybara)pos+=face.side*(-side*1.1);
        if(kind==GroveKind.Deer)pos+=a.up*1.5;
        int rim=kind==GroveKind.Panda||kind==GroveKind.Capybara?GDetail:GCoat;
        if(look[5]!=0 && kind!=GroveKind.Squirrel)rim=GTip;
        Oval(pos,a,w,r*.88,3.83*scale,rim);
        if(kind==GroveKind.Koala)for(int i=0;i<8;i++){
            double t=i*.49-.87;
            Round(pos+a.Project(side*w*.83*Math.Cos(t),r*.79*Math.Sin(t),-.8),.25*r,rim);
        }
        if(kind!=GroveKind.Panda)
            Oval(pos+a.nose*(2.09*scale),a,w*.67,r*.61,2.28*scale,look[2]!=0?GDetail:GInner);
        return true;
    }

    void GroveDetails()
    {
        double u=Ease.Limit(p.gesture);
        if(Grove.Field(animal.Guest)){FieldDetails(u);return;}
        if(animal.Guest>=GroveKind.Lion){MeadowDetails(u);return;}
        switch(animal.Guest){
            case GroveKind.Squirrel:
            case GroveKind.Panda:
            case GroveKind.Koala:
            case GroveKind.Otter:
                if(u>.14)PawProp(Ease.Ramp(u,.14,.87));
                if(animal.Guest==GroveKind.Otter)OtterFace();
                if(animal.Guest==GroveKind.Koala){
                    V nose=head+face.Project(0,-1.62,16.4)*headSize;
                    Oval(nose,face,4.39,6.03,3.21,GInk);
                    Oval(nose+face.Project(-1,2.75,2.6),face,1.2,.6,.56,GShade);
                }
                break;
            case GroveKind.Deer:Antlers();break;
            case GroveKind.Capybara:Orange(u);break;
            case GroveKind.Hedgehog:Quills(u);break;
            case GroveKind.Owl:case GroveKind.Bat:NightFace();break;
            case GroveKind.Axolotl:Gills(u);break;
            case GroveKind.Turtle:
                shellCenter=AboveFloor(V.Mix(hips,chest,.427)+body.up*3.2,10);
                Oval(shellCenter,body,19.88,17.65,23.34,GShell);
                Oval(shellCenter-body.up*4.37,body,20.61,4.9,24.09,GSoft);
                break;
            case GroveKind.Firefly:
                V bulb=AboveFloor(hips+body.Project(0,1.94+2.8*u,-9.6),11.17);
                Oval(bulb,body.Turn(0,-.26,0),12.42,11.32,12.21,GGlow);
                break;
        }
    }

    void PawProp(double amount)
    {
        if(amount<.055)return;
        V at=Grip+body.nose*3.75;
        Axes basis=body.Turn(.18,.26,.1+.16*Math.Sin(beat*6));
        if(animal.Guest==GroveKind.Otter){
            Oval(at,basis,7.8*amount,5.81*amount,4.3*amount,GStone);
            Oval(at+basis.Project(-2,2,3.61)*amount,basis,1.8*amount,.92*amount,.61*amount,GSoft);
        }else if(animal.Guest==GroveKind.Squirrel){
            Oval(at,basis,6.45*amount,8.6*amount,6.45*amount,GWood);
            for(int j=0;j<3;j++)for(int k=0;k<4;k++){
                double a=(k-1.5)*.78+.37*(j%2);
                V spot=at+basis.Project(4.86*Math.Sin(a),(j-1)*4,4.86*Math.Cos(a))*amount;
                Oval(spot,basis.Turn(a,.41,0),2.31*amount,2.94*amount,1.97*amount,GGold);
            }
        }else{
            bool branch=animal.Guest==GroveKind.Koala;
            var axis=body.Turn(.1,.08,branch?.15:-1.18);
            V top=at+axis.up*(amount*(branch?23:15));
            V bottom=AboveFloor(at-axis.up*(amount*(branch?30:17)),3.2*amount);
            Line3(bottom,top,(branch?4.4:2.64)*amount,branch?GWood:GLeaf);
            if(!branch)for(int i=-1;i<=1;i++)
                Oval(at+axis.up*(amount*i*10),axis,2.98*amount,.85*amount,2.98*amount,GStem);
            for(int i=-1;i<=1;i+=2){
                var leaf=axis.Turn(0,.15,i*.87);
                Oval(top+leaf.up*(5*amount),leaf,2.87*amount,7.2*amount,1.6*amount,GLeaf);
            }
        }
    }

    void Orange(double u)
    {
        V snout=head+face.Project(0,-5.7,15.81)*headSize;
        Oval(snout,face,10.4,6.46,5.4,GMuzzle);
        for(int i=-1;i<=1;i+=2)
            Oval(snout+face.Project(2.48*i,2.8,4.65),face.Turn(0,0,.35*i),.76,1.19,.7,GInk);
        Line3(snout+face.Project(-2,-1.7,5.24),snout+face.Project(2,-1.7,5.24),.47,GInk);
        // The orange only appears during the balancing trick.
        if(look.Hat!=HatType.None||u<=.07)return;
#if PAW_CARD_LAB
        if(look.CardHead!=0)return;
#endif
        double pop=Ease.Ramp(u,.07,.47);
        double balance=.78+.22*pop;
        V top=head+face.Project(-5.8*p.look.z,21.28*balance,-.28)*headSize;
        Oval(top,face,7.6*pop,6.51*pop,7.31*pop,GOrange);
        Axes leaf=face.Turn(0,.25,-1.13);
        if(pop>.12)Oval(top+(face.up*6.46+leaf.up*3)*pop,leaf,2.31*pop,4.6*pop,1.59*pop,GLeaf);
    }

    void Antlers()
    {
        for(int i=-1;i<=1;i+=2){
            double size=headSize*(1-.41*p.tuck);
            V start=head+face.Project(i*9.83,11.83,-3.12)*size;
            V bend=start+face.Project(i*2,8,0)*size;
            V tip=bend+face.Project(-i*2.4,6.2,-.65)*size;
            Line3(start,bend,2.14*size,GWood);Line3(bend,tip,1.73*size,GWood);
            Line3(bend,bend+face.Project(i*4.1,3.34,0)*size,1.52*size,GWood);
            Round(tip,1.86*size,GLight);
        }
    }

    void OtterFace()
    {
        for(int s=-1;s<=1;s+=2)for(int i=0;i<2;i++){
            V a=head+face.Project(6*s,-5-i*2,15.88)*headSize;
            Line3(a,a+face.Project(13*s,2.24-4*i,-.87)*headSize,.49,GSoft);
        }
    }
}
