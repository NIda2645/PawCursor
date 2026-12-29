using System;

internal sealed partial class Cat
{
    // Markings are anchored to the skull, trunk, wing or train. No stencil
    // is projected through a limb or carried across different depth layers.
    int PastureMark(V q,int id,int c)
    {
        bool first=look.Variety==1;
        var kind=animal.Guest;
        if(id==Skull){
            V h=face.Inverse(q-head)/headSize;
            double x=h.x,a=Math.Abs(x),y=h.y,z=h.z;
            double near=Ease.Ramp(z,-3,6);
            switch(kind){
                case GroveKind.Sheep:{
                    if(!first)return Blend(patternPaint,fur,.32*Ease.Ramp(y,6,-10));
                    double mask=Math.Min(Ellipse(x+12+.19*y,y-2.1,8.3,11.3),
                        Ellipse(x-10.6-.35*y,y+.44,6.1,7.89));
                    double nose=Ellipse(x-1.5,y+7.68,6.5,3.99);
                    return Blend(fur,patternPaint,Ease.Ramp(Math.Min(mask,nose),1.19,.84));
                }
                case GroveKind.Cow:{
                    if(first){
                        double mark=Math.Min(Ellipse(x+11.9-.26*y,y-.85,8.29,11.65),
                            Math.Min(Ellipse(x-15.6+.43*y,y-8.14,9.33,9.38),Ellipse(x-16,y+1.67,4.98,4.35)));
                        return Blend(fur,patternPaint,Ease.Ramp(mark,1.21,.84));
                    }
                    double blaze=2.56+.054*(y+1)*(y+1)+.95*Ease.Pulse(y,6,3.9);
                    double split=Ease.Ramp(Math.Abs(x+.14*y),blaze,blaze+1.39)*Ease.Ramp(y,-7.77,-3.45);
                    double spot=Ellipse(x-7.2,y+6.95,2.97,2.26);
                    return Blend(fur,patternPaint,Math.Max(split,Ease.Ramp(spot,1.21,.76)));
                }
                case GroveKind.Pig:{
                    if(first)return c;
                    double spot=Math.Min(Ellipse(x+8.43-.42*y,y-7.12,5.12,6.31),
                        Math.Min(Ellipse(x-15.95+.39*y,y+1.57,5.1,7.9),Ellipse(x-3.22,y-10.24,2.45,2.1)));
                    return Blend(c,patternPaint,Ease.Ramp(spot,1.24,.83));
                }
                case GroveKind.Monkey:{
                    if(first){
                        double hood=Ease.Ramp(y+.025*a*a,9.3,11.2);
                        return Blend(fur,bellyPaint,near*(1-hood)*Ease.Ramp(a,19.3,16.1));
                    }
                    double arch=Ellipse(a-9.82,y-.3,9.51,10.72);
                    double mask=Ease.Ramp(Math.Min(arch,Ellipse(x,y+6,15.41,7.1)),1.12,.88);
                    int faceInk=Blend(fur,bellyPaint,mask*near);
                    return Blend(faceInk,Blend(patternPaint,peach,.21),
                        Ease.Ramp(Ellipse(x,y+6.2,8.17,5.4),1.28,.83)*near);
                }
                case GroveKind.Beaver:{
                    double d=Ellipse(a-(first?4.9:8.8),y+(first?5.26:6.22),first?6.34:9.58,first?4.45:5.89);
                    int baseInk=first?Blend(fur,patternPaint,Ease.Ramp(y,4.6,13.7)):fur;
                    return Blend(baseInk,bellyPaint,Ease.Ramp(d,1.27,.77)*near);
                }
                case GroveKind.Skunk:{
                    if(first){
                        double blaze=Ease.Ramp(a,2.47,1.04)*Ease.Window(y,-1.2,4.3,5.5,8.76);
                        double crown=Ease.Ramp(Math.Abs(a-1.84-.39*y),3.74,2.22)*Ease.Ramp(y,2.86,7.28);
                        double chin=Ease.Ramp(y+.017*x*x,-3.91,-7.2)*near;
                        return Blend(fur,bellyPaint,Math.Max(chin,Math.Max(crown,blaze)));
                    }
                    double forehead=Ellipse(x,y-7.74,3.54,4.12);
                    double dash=Ellipse(a-14.56+.32*y,y+4.06,5.56,2.19);
                    double speck=Ellipse(a-13.56-.39*y,y-6.62,2.95,3.3);
                    return Blend(fur,bellyPaint,Ease.Ramp(Math.Min(Math.Min(forehead,dash),speck),1.16,.72)*near);
                }
                case GroveKind.Woodpecker:{
                    if(!first)return Blend(RGB(0xbb1933),RGB(0xf63c44),Ease.Ramp(y,-7,13));
                    double mask=Math.Abs(y-.16*a+1.42);
                    double cheek=Ease.Ramp(mask,2.06,3.92)*Ease.Ramp(y,11,7.35)*Ease.Ramp(z,-11,-2);
                    return Blend(Blend(fur,bellyPaint,cheek),look[2]!=0?patternPaint:RGB(0xeb3438),Ease.Ramp(-z+.45*y,9.71,12.23));
                }
                case GroveKind.Peacock:{
                    double sweep=y-.28*x;
                    int headInk=first?fur:Blend(fur,bellyPaint,Ease.Ramp(sweep,5.41,8.37));
                    double brow=Math.Min(Ellipse(a-12.5,y-5.2-.3*(a-12.5),6.56,1.96),Ellipse(a-12.1,y+4.61,6.6,1.8));
                    return Blend(headInk,first?patternPaint:bellyPaint,Ease.Ramp(brow,1.21,.7)*near);
                }
            }
        }
        if(kind==GroveKind.Peacock || kind==GroveKind.Woodpecker)
            return PasturePlumage(q,id,c,first,kind==GroveKind.Peacock);
        bool trunk=id==Trunk,leg=id>=Leg&&id<Tip;
        bool wool=kind==GroveKind.Sheep && id==GSoft;
        if(!trunk && !wool && !leg)return c;
        V delta=q-hips;
        double x1=delta.Dot(bodyAcr),h1=delta.Dot(this.brow),s=delta.Dot(bodyFwd);
        double ax=Math.Abs(x1);
        switch(kind){
            case GroveKind.Sheep:{
                if(!first)return leg?patternPaint:bellyPaint;
                double blotch=Math.Min(Ellipse(x1-.36*s-3.76,s-10.2,8.22,11.84),
                    Math.Min(Ellipse(x1+13.54,s-25.1,7.42,8.19),Ellipse(x1+4.5+.3*s,s+1,5.79,6.35)));
                return Blend(leg?fur:bellyPaint,patternPaint,Ease.Ramp(blotch,1.19,.86));
            }
            case GroveKind.Cow:{
                double width=x1+.2*h1;
                double d=first?
                    Math.Min(Ellipse(width-5.11+.21*s,s-1,13.81,10.57),
                        Math.Min(Ellipse(width-15.7,s-9.8,7.34,12.18),Ellipse(width+14.38-.17*s,s-23.2,10.7,13.71))):
                    Math.Min(Math.Min(Ellipse(width+9.44-.21*s,s-7.75,7.1,5.77),Ellipse(width-12.42,s-18.21,5.18,9.47)),
                        Math.Min(Ellipse(width-6.98,s+4.2,5.03,6.87),Ellipse(width+.38*s+17.18,s-23.2,6.57,6.09)));
                int baseInk=Blend(fur,bellyPaint,Ease.Ramp(h1,-4,-12));
                return Blend(baseInk,patternPaint,Ease.Ramp(d,1.18,.88));
            }
            case GroveKind.Pig:{
                if(first){
                    double band=Ease.Ramp(Math.Abs(s-length*.81+.13*h1),8.32,6.69);
                    if(leg)band=id<Leg+2?1:0;
                    return Blend(fur,bellyPaint,band);
                }
                double d=Math.Min(Math.Min(Ellipse(x1-11.85,s+.9,6.85,6.18),Ellipse(x1+12.05-.2*s,s-12.96,6.31,9.2)),
                    Math.Min(Ellipse(x1-6.44-.11*h1,s-19.13,5.38,5.3),Ellipse(x1+3.12,s+7.23,4.09,4.35)));
                return Blend(Blend(fur,bellyPaint,Ease.Ramp(h1,-7,-14)),patternPaint,Ease.Ramp(d,1.37,.83));
            }
            case GroveKind.Monkey:
                if(leg)return first?fur:Blend(fur,footPaint,.73);
                return Blend(fur,bellyPaint,Ease.Ramp(h1,-4,-11)*(first?Ease.Ramp(s,5,17):.78));
            case GroveKind.Beaver:
                return leg?c:Blend(Blend(fur,patternPaint,Ease.Ramp(h1,1,10)),bellyPaint,Ease.Ramp(h1,-8,-16));
            case GroveKind.Skunk:{
                if(leg)return c;
                double band=Math.Abs(ax-8.4-.13*s);
                double mark=first?Ease.Ramp(band,5.67,3.46):Ease.Ramp(Math.Min(
                    Ellipse(ax-12.2+.23*s,s-3.61,4.91,5.66),Ellipse(ax-13.27+.16*h1,s-20.37,5.63,7.28)),1.27,.75);
                double throat=first?.22*Ease.Ramp(s,24,31):Ease.Ramp(Math.Min(
                    Ellipse(x1-10.42+.2*(s-28),s-27.59,4.92,3.49),
                    Ellipse(x1+7.1-.4*(s-31),s-32.14,3.92,2.16)),1.27,.79);
                return Blend(fur,bellyPaint,Math.Max(mark*Ease.Ramp(h1,-7,2),throat*Ease.Ramp(h1,-3,-8)));
            }
        }
        return c;
    }

    int PasturePlumage(V q,int id,int c,bool first,bool peacock)
    {
        if(id==Trunk){
            V v=body.Inverse(q-perchBreastOrigin);
            if(!peacock){
                double dorsum=first?Ease.Ramp(Math.Abs(v.x),8,5):0;
                return Blend(Blend(fur,patternPaint,Ease.Ramp(v.y,11,19)),bellyPaint,
                    Math.Max(dorsum,Ease.Ramp(v.z,-5,6)));
            }
            return first?bellyPaint:Blend(fur,bellyPaint,Ease.Ramp(v.y+.38*v.x,4,-4));
        }
        if(id>=PerchCover&&id<PerchTail){
            int wing=id<PerchQuill?id-PerchCover:(id-PerchQuill)/6;
            double t=(q-perchShoulder[wing]).Dot(perchSpan[wing]);
            int wingBase=look[5]==0?fur:tipPaint;
            if(peacock)return first?Blend(wingBase,patternPaint,.14):Blend(wingBase,bellyPaint,Ease.Ramp(t,.39,.67));
            if(!first)return Blend(wingBase,bellyPaint,Ease.Window(t,.19,.38,.78,.93));
            double bar=Math.Max(Ease.Pulse(t,.31,.091),Math.Max(Ease.Pulse(t,.54,.084),Ease.Pulse(t,.75,.075)));
            return Blend(wingBase,bellyPaint,bar);
        }
        if(!peacock){
            if(id!=GCrimson)return c;
            if(!first)return RGB(0xf63c44);
            V nape=face.Inverse(q-head)/headSize;
            return Blend(fur,look[2]!=0?patternPaint:RGB(0xeb3438),Ease.Ramp(-nape.z+.47*nape.y,12.31,15.44));
        }
        if(id==GTeal||id==GWing||id==GGold||id==GTailEye){
            if(first){
                if(id==GTailEye)return patternPaint;
                if(id==GGold)return Blend(bellyPaint,patternPaint,.5);
                return id==GTeal?bellyPaint:look[5]!=0?tipPaint:fur;
            }
            if(id==GTailEye)return patternPaint;
            if(id==GGold)return Blend(bellyPaint,footPaint,.44);
            return PiedTrain(q,id);
        }
        return c;
    }

    // White starts at different heights on adjacent feathers. Sequence runs
    // from the left edge of the fan to the right. 1.2 leaves a plume blue.
    static readonly double[] piedBreak={
        1.2,1.2,.79,.53,-.1,.27,.2,.68,1.2,1.2,1.2,.61,.24,.74,1.2
    };
    int PiedTrain(V q,int id)
    {
        V v=body.Inverse(q-hips);
        if(v.z>0)return tipPaint; // crest
        // Undo the lift and spread of TrainFan before locating the shaft.
        double u=Ease.Limit(p.gesture),high=Ease.Ramp(u,0,.75),wide=Ease.Ramp(u,.18,1);
        double depth=1.02-.78*high;
        double along=((v.y-4)*high-(v.z+10)*depth)/(high*high+depth*depth);
        double radius=Math.Sqrt(v.x*v.x+along*along);
        double t=radius/(32+34*high);
        if(t>.91 && id==GTeal && (v.y-4)*depth+(v.z+10)*high>1.46)
            return Blend(tipPaint,fur,.23); // raised eye ring, front only
        double stride=(.176+1.09*wide)/7;
        double j=Math.Atan2(v.x,along)/stride;
        j-=.015*u*Math.Sin(beat*12.74+j*.55)/stride;
        // The two alternating materials disambiguate overlapping edges.
        int n=(int)Ease.Bound(Math.Floor(j+.5),-7,7);
        if((n%2==0)!=(id==GTeal))n+=n==7?-1:n==-7?1:j>n?1:-1;
        double d=Math.Abs(j-n)*radius*stride;
        double shaft=Ease.Ramp(d,1.29,.15)*Ease.Ramp(wide,.16,.82);
        double start=piedBreak[n+7]+.027*d;
        double white=Ease.Ramp(t,start-.082,start+.044);
        int blue=Blend(fur,tipPaint,.14+.57*Ease.Ramp(t,.24,.96));
        int vane=Blend(blue,bellyPaint,white);
        return Blend(vane,Blend(bellyPaint,patternPaint,.43*white),shaft*.33);
    }
}
