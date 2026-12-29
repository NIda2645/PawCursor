using System;

// The same signed recipe can have several naturally different patterns.
// Face marks follow the skull, body marks follow the local spine frame.
internal sealed partial class Cat
{
    const int FScale=234,FPlate=235,FBill=236,FWeb=237,FWater=238,
        FClaw=239,FFleece=240,FHeel=241,FEar=242,FPouch=243,FWhite=244;
    V fieldShell;
    int FieldInk(V q,int id,double light)
    {
        int c;
        switch(id){
            case FScale:{
                V v=body.Inverse(q-fieldShell);
                double x=v.x+.57*v.z;
                double y=v.y-.29*v.z;
                c=ScaleTile(x,y);
                if(look.Print==PrintType.Saddle)c=Blend(c,overlayPaint,.69);
                break;
            }
            case FPlate:c=look.Variety==2?Blend(patternPaint,bellyPaint,.33):Blend(patternPaint,fur,.57);break;
            case FBill:c=Blend(patternPaint,footPaint,.25);break;
            case FWeb:case FHeel:c=footPaint;break;
            case FWater:c=RGB(0x6ecbec);break;
            case FClaw:c=Blend(bellyPaint,RGB(0xffedc7),.59);break;
            case FFleece:c=look.Variety==1?patternPaint:Blend(fur,RGB(0xfff1db),.19);break;
            case FEar:c=look[2]!=0?patternPaint:peach;break;
            case FPouch:c=Blend(bellyPaint,fur,.21);break;
            default:c=RGB(0xfff8e3);break;
        }
        return Velvet(c,light);
    }

    int ScaleTile(double x,double y)
    {
        // Alternating rows of overlapping, curved scale rims.
        double row=Math.Floor(y/6.3);
        double dx=Ease.Fraction(x/8.2+row*.5)-.5;
        double d=Ease.Fraction(y/6.3+.95*dx*dx);
        double edge=Ease.Ramp(d,.72,.985);
        int baseCoat=Blend(fur,patternPaint,.11+.22*Ease.Ramp(d,.17,.68));
        int rim=look.Variety==2?Blend(bellyPaint,RGB(0xffce6c),.48):patternPaint;
        return Blend(baseCoat,rim,edge);
    }

    int FieldFace(double x,double y,double z,int c)
    {
        int v=look.Variety;
        double fade=Ease.Ramp(z,0,4.62);
        switch(animal.Guest){
            case GroveKind.Pangolin:{
                double cap=Ease.Ramp(y+.031*x*x,6.8,10.85);
                c=Blend(c,ScaleTile(x,y),cap);
                return Blend(c,bellyPaint,Ease.Ramp(Ellipse(x,y+6,8.9,5.61),1.24,.76)*fade);
            }
            case GroveKind.Sloth:{
                double patch=Ellipse(x-2.46,y+1.3,15.87,14.7);
                int baseMask=v==2?Blend(fur,bellyPaint,.63):bellyPaint;
                c=Blend(fur,baseMask,Ease.Ramp(patch,1.16,.86)*fade);
                double band=Ellipse((x-11.85)*.92-(y+1.1)*.39,(x-11.85)*.39+(y+1.1)*.92,
                    v==1?10.74:12.68,v==2?6.75:5.84);
                return Blend(c,patternPaint,Ease.Ramp(band,1.14,.8)*fade*Ease.Ramp(x,3.61,7.4));
            }
            case GroveKind.Platypus:{
                double backEye=Ellipse(x-16.48,y-1.48-.24*(x-16),3.87,2.65);
                double spot=v==2?Ease.Ramp(backEye,1.18,.73):0;
                double throat=y-(v==2?.009:.016)*x*x;
                c=Blend(fur,bellyPaint,Ease.Ramp(throat,-4.56,-7.18)*fade);
                return Blend(c,Blend(bellyPaint,RGB(0xfff8e8),.67),spot*fade);
            }
            case GroveKind.Alpaca:{
                double muzzle=Ease.Ramp(Ellipse(x,y+6,11.11,7.83),1.23,.78);
                double mask=Ease.Ramp(Ellipse(x,y+2.19,15.9,17),1.1,.92);
                if(v==1)c=Blend(c,patternPaint,Ease.Ramp(Ellipse(x-12.6,y,7.1,8.04),1.22,.86)*fade);
                if(v==2)c=Blend(c,bellyPaint,mask*fade);
                return Blend(c,v==2?bellyPaint:Blend(bellyPaint,fur,.37),muzzle*fade);
            }
            case GroveKind.Kangaroo:{
                double side=y-.58*(x-6);
                double lip=Ease.Ramp(Ellipse(x,y+6.86,9.3,6.6),1.18,.77);
                c=Blend(fur,bellyPaint,Math.Max(lip,Ease.Ramp(y-.011*x*x,-4.8,-8.17))*fade);
                if(v==1)c=Blend(c,bellyPaint,.71*fade*Ease.Ramp(Ellipse(x-11.81,y+6.71,6.2,2.6),1.38,.75));
                if(v==2){
                    double ext=fade*Ease.Ramp(x,2.91,5.24)*Ease.Ramp(x,15.27,10.81);
                    c=Blend(c,bellyPaint,ext*Ease.Ramp(Math.Abs(side+6.21),3.34,1.65));
                    c=Blend(c,patternPaint,ext*Ease.Ramp(Math.Abs(side+3.76),1.83,.79));
                }
                return c;
            }
            default:return c;
        }
    }

    int FieldCoat(V q)
    {
        V d=q-hips;
        double h=d.Dot(brow),x=d.Dot(bodyAcr),s=d.Dot(bodyFwd);
        int v=look.Variety;
        double bib=Ease.Ramp(h,-6.73,-12.43);
        int c=Blend(fur,bellyPaint,bib);
        switch(animal.Guest){
            case GroveKind.Pangolin:{
                int belly=v==1?Blend(bellyPaint,patternPaint,.32):bellyPaint;
                return Blend(ScaleTile(x+.42*h,s),belly,Ease.Ramp(h,-2.15,-9.1));
            }
            case GroveKind.Sloth:{
                double collar=Ease.Ramp(s*invLen,.49,.95)*Ease.Ramp(h,1.9,-5.4);
                if(v==1)return Blend(c,bellyPaint,collar);
                if(v==2)return Blend(c,patternPaint,collar*.85);
                return Blend(fur,bellyPaint,bib*.61);
            }
            case GroveKind.Platypus:return Blend(fur,bellyPaint,Ease.Ramp(h,v==1?-.6:-6.1,v==1?-8.3:-12.9));
            case GroveKind.Alpaca:{
                if(v==1){
                    double d1=Math.Min(Ellipse(x-8,s-15,7.61,11.14),Ellipse(x+15,s-4.21,7.36,11.32));
                    d1=Math.Min(d1,Ellipse(x+6,s-34,10.5,8.4));
                    return Blend(c,patternPaint,Ease.Ramp(d1,1.19,.91));
                }
                return v==2?Blend(c,bellyPaint,Ease.Ramp(s,19,38)*.73):c;
            }
            case GroveKind.Kangaroo:
                return Blend(fur,bellyPaint,bib*Ease.Ramp(Math.Abs(x),v==1?17:14.1,8.39));
            default:return c;
        }
    }
}
