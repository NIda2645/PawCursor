using System;

// Regional markings for the second and third coats. Work on the physical
// surface before lighting. Feature geometry and higher painting layers
// (pupils, whiskers, mouth, accessories) keep their own materials.
internal sealed partial class Cat
{
    // Offset rows of uneven flecks. The orientation is fixed to the local
    // plane of the animal, including when the back is turned to the viewer.
    static double ShoreFleck(double u,double v,double pitch,double radius)
    {
        double row=Math.Floor(v/pitch);
        double s=(u+.36*v)/pitch+row*.434;
        double k=Math.Floor(s);
        double x=Ease.Fraction(s)-.5+.15*(Ease.Fraction(.157*k-.372*row)-.5);
        double y=Ease.Fraction(v/pitch)-.5+.16*(Ease.Fraction(.433*k+.621*row)-.5);
        double r=radius*(.58+.61*Ease.Fraction(.537*k+.719*row));
        return Ease.Ramp(x*x+.79*y*y,r*r*1.44,r*r*.62);
    }

    int CoastMark(V q,int id,int c)
    {
        var kind=animal.Guest;
        bool first=look.Variety==1;
        bool skull=id==Skull;
        V d=skull||id>=GroveMaterial ? face.Inverse(q-head)/headSize : body.Inverse(q-hips);
        double x=d.x,y=d.y,z=d.z,ax=Math.Abs(x);
        if(kind==GroveKind.Bat){
            if(id==Trunk){
                V v=body.Inverse(q-perchBreastOrigin);
                if(first){
                    // Paired white shoulder saddles and a single rump spot.
                    double s=Ellipse(Math.Abs(v.x)-10.34,v.y-6.8,6.1,6.66);
                    double r=Ellipse(v.x,v.y+10.47,7.3,5.84);
                    double mark=Math.Max(Ease.Ramp(s,1.17,.73),Ease.Ramp(r,1.14,.68)*Ease.Ramp(v.z,1,-4));
                    return Blend(c,bellyPaint,mark);
                }
                double frost=ShoreFleck(v.x+v.z*.31,v.y*.62,2.66,.23);
                double mantle=Ease.Ramp(v.y,-13,10);
                return Blend(c,bellyPaint,.28*frost+mantle*(.21+.19*frost));
            }
            if(id==GCoat||id==GDetail){
                double pale=first?Ease.Ramp(Ellipse(ax-14.84,y-12.7,4.63,3.57),1.2,.84)
                                 :.6*Ease.Ramp(y,12,23);
                return Blend(c,bellyPaint,pale);
            }
            if(skull&&!first&&y>4)
                return Blend(c,bellyPaint,(.23+.28*ShoreFleck(x,.64*y+.25*z,2.92,.26))*Ease.Ramp(y,4,14));
            return c;
        }
        if(kind==GroveKind.Axolotl){
            if(id==GDetail || id==GInner){
                double tip=Ease.Ramp(ax+.35*Math.Abs(y),15,33);
                return Blend(c,first?patternPaint:bellyPaint,tip*(first?.57:.72));
            }
            if(id==Trunk||skull||id>=Tail && id<=Tail+Segments){
                double dots=ShoreFleck(x-.28*z,y+.8*z,first?6.32:8.48,first?.29:.253);
                double fade=skull?Ease.Ramp(y,-2.7,4):Ease.Ramp(y,-4,1);
                double spark=ShoreFleck(x+2.38,y-.37*z,4.63,.181);
                c=Blend(c,first?patternPaint:bellyPaint,dots*fade);
                return Blend(c,first?bellyPaint:patternPaint,spark*fade*.76);
            }
            return c;
        }
        if(kind==GroveKind.Turtle){
            if(skull){
                // Wrap the postocular stripe onto the side of the head only.
                double level=y-.16*z;
                double patch=Ellipse(z-3,level-.2,7.88,2.28);
                double trim=Math.Min(Math.Abs(level+4.3),Math.Abs(level-4.68));
                double side=Ease.Ramp(ax,10,14)*Ease.Ramp(z,16,11.6);
                c=Blend(c,bellyPaint,side*Ease.Ramp(trim,1.28,.54));
                c=Blend(c,first?RGB(0xde4930):RGB(0xf7c136),Ease.Ramp(patch,1.19,.69)*side);
                if(!first){
                    double mark=Ellipse(ax-5.74,y-5.81-.18*z,2.67,1.34);
                    c=Blend(c,bellyPaint,Ease.Ramp(mark,1.22,.7));
                }
                return c;
            }
            if(id==GShell){
                V v=body.Inverse(q-shellCenter);
                double edge=Ellipse(v.x,v.z,19.34,22.8);
                if(first){
                    double band=Math.Abs(Ease.Fraction((v.z+.21*v.x)/10.2)-.5);
                    return Blend(c,bellyPaint,Ease.Ramp(band,.113,.043)*Ease.Ramp(edge,.94,.63)*.51);
                }
                double theta=Math.Atan2(v.x,v.z);
                double trim=Ease.Ramp(edge,.61,.81)*Ease.Ramp(edge,1.04,.92);
                double tick=Math.Abs(Ease.Fraction(theta*8/Math.PI)-.5);
                return Blend(c,RGB(0xf75c33),trim*Ease.Ramp(tick,.4,.26));
            }
            if(!first && (id==Trunk || id==WFoot))
                return Blend(c,RGB(0xec5b31),Ease.Ramp(Math.Abs(y+4),1.69,.84));
            return c;
        }
        if(kind==GroveKind.Firefly){
            if(id>=WWing && id<WWing+4){
                int wing=id-WWing;
                V v=wings[wing].Inverse(q-hinges[wing]);
                double uv=Ellipse(v.x,v.z,wingSize[wing].x,wingSize[wing].z);
                int inside=Blend(fur,c,first?.16:.18);
                return Blend(inside,patternPaint,Ease.Ramp(uv,.59,.83));
            }
            if(id==Trunk || id==WStripe){
                if(first)return Blend(fur,patternPaint,Ease.Ramp(ax,6.5,9.38)*Ease.Ramp(z,3.21,9.18));
                return Blend(fur,patternPaint,Ease.Ramp(z,4.7,9.22));
            }
            if(skull){
                double band=Ease.Ramp(z,4,-1)*Ease.Ramp(y,-4,4);
                return Blend(c,patternPaint,band);
            }
            return c;
        }
        if(kind==GroveKind.Lion){
            if(id==GDetail||id==GShade){
                double edge=Ellipse(x,y,28,26);
                double tufts=Ease.Ramp(Math.Abs(Ease.Fraction((x+.25*y)*.122)-.5),.32,.15);
                int basePigment=first?Blend(patternPaint,pupil,.32):Blend(patternPaint,bellyPaint,.45);
                double grad=first?Ease.Ramp(edge,.54,1.36):Ease.Ramp(edge,1.36,.49);
                return Blend(basePigment,first?fur:bellyPaint,grad*(.29+.19*tufts));
            }
            if(skull){
                double mark=Ellipse(ax-11.1,y+4.7,3.91,2.55);
                return Blend(c,first?patternPaint:bellyPaint,(first?.46:.83)*Ease.Ramp(mark,1.15,.71));
            }
            if(id==Trunk && !first)return Blend(c,bellyPaint,.64*Ease.Ramp(y,1,24));
            return c;
        }
        if(kind==GroveKind.Tiger){
            if(skull){
                double arc=Math.Abs(y+.22*ax+4.22);
                double along=Ease.Ramp(ax,9,15);
                c=Blend(c,patternPaint,along*Ease.Ramp(arc,first?1.58:2.63,.39)*(first?.95:.51));
                if(!first)c=Blend(c,bellyPaint,.56*Ease.Ramp(y,-1,-6));
                return c;
            }
            if(id==Trunk){
                V v=q-hips;
                double h=v.Dot(brow),u=Math.Abs(v.Dot(bodyAcr));
                double s=v.Dot(bodyFwd)+.26*u+.018*h*h;
                double streak=Math.Abs(Ease.Fraction(s/(first?7.34:13.28))-.5);
                double width=Ease.Ramp(h,-10,7)*(first?.213:.302);
                double ink=Ease.Ramp(streak,width+.042,width*(first?.66:.34));
                int under=Blend(fur,bellyPaint,Ease.Ramp(h,-4,-13));
                return Blend(under,patternPaint,ink*Ease.Ramp(h,-11,-4)*(first?.97:.72));
            }
            return c;
        }
        if(kind==GroveKind.Elephant){
            if(id!=GCoat&&id!=GInner&&id!=Trunk)return c;
            if(id==Trunk && !first)return c;
            if(id==GCoat && z < -15)return c;
            bool nose=id==GCoat && z>12;
            double trunk=nose?Ease.Ramp(z,13,19):0;
            double ear=id==GInner||id==GCoat?Ease.Ramp(ax,15,22):0;
            double bend=nose?Math.Sqrt((y+2.72)*(y+2.72)+x*x+(z-15.72)*(z-15.72)):0;
            if(first){
                double a=nose?bend:y+.013*x*x-.15*z+1.17*Math.Sin(.21*z+.18*x+.09*y);
                double wrinkle=Math.Abs(Ease.Fraction(a/(nose?4.12:5.43))-.5);
                double fade=id==Trunk?.26*Ease.Ramp(ax,5,14):Math.Max(ear*.39,trunk);
                return Blend(c,patternPaint,fade*Ease.Ramp(wrinkle,.21,.03)*.58);
            }
            double along=nose?bend-.44*y*Ease.Ramp(bend,13,5):y+.42*z;
            double freckle=ShoreFleck(x-.27*z+.46*Math.Sin(.32*y),along,4.91,.252);
            double edge=Ease.Ramp(ax+.24*Math.Abs(y),22.8,32.3);
            double area=nose?trunk*Ease.Ramp(bend,7,19):ear*edge;
            return Blend(c,patternPaint,area*freckle*.92);
        }
        if(kind==GroveKind.Giraffe){
            if(id==Trunk){
                V v=q-hips;
                double s=v.Dot(bodyFwd),h=v.Dot(brow),l=v.Dot(bodyAcr);
                double u=Math.Atan2(l,h)*(6/Ease.Tau);
                double row=s/11.38;
                double dx=Math.Abs(Ease.Fraction(u+.5*Math.Floor(row))-.5);
                double dy=Math.Abs(Ease.Fraction(row)-.5);
                double edge=Math.Max(dx*1.11,dy+.51*dx);
                if(!first){
                    double ripple=Math.Cos(l*1.01+.32*s)*Math.Cos(s*1.31+h*.36);
                    edge+=.12*ripple+.083*Math.Sin(1.06*(h-l));
                }
                double pigment=Ease.Ramp(edge,first?.524:.467,first?.413:.38);
                return Blend(Blend(fur,bellyPaint,.24),patternPaint,pigment);
            }
            if(skull && (y>6||z<0)){
                double f=Ellipse(ax-8.71,y-9.53,first?2.72:3.9,first?3.23:2.19);
                return Blend(c,patternPaint,Ease.Ramp(f,1.14,.66));
            }
        }
        return c;
    }
}
