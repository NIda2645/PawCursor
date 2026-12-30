#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // All samples are in pet space. The same masks work on the new home
    // breeds, whose eyes, mouth, paws and whiskers are separate surfaces.
    int NaturalFace(double x,double y,double z){
        var ink=cardDye;
        double a=Math.Abs(x),front=Ease.Ramp(z,-1.4,7.5);
        int c=ink.Base;
        if(look.CardCoat==27){
            double bridge=Ellipse(x,y+2.6,10.1,12.3);
            double eyes=Ellipse(a-8.12,y-.17,7.42,8.94);
            double mask=Math.Min(bridge,eyes);
            double ears=Ease.Ramp(Ellipse(a-13.42,y-13.3,7.52,7.74)+z*z/141,1.6,.14);
            c=Blend(c,ink.Accent,.36*Ease.Ramp(y,1,16));
            c=Blend(c,ink.Accent,front*Ease.Ramp(mask,2.3,.77));
            c=Blend(c,ink.Detail,Math.Max(front*Ease.Ramp(mask,1.42,.32),ears));
            double chin=Ease.Ramp(y+.011*a*a,-8,-16);
            return Blend(c,ink.Bib,.82*chin);
        }
        if(look.CardCoat==28){
            // A deep patch over one ear, a ginger island on the other
            // cheek and an off-centre white blaze running into the bib.
            double side=x+.27*y+.11*z;
            double notches=1.17*Math.Sin(.53*y+.14*z)+1.48*Math.Sin(.31*z+.39*x);
            double cap=y-.087*z+notches;
            double soot=Math.Max(Ease.Ramp(side+notches,1.41,.08),Ease.Ramp(z+y*.19,-8,-10));
            double ginger=Ease.Ramp(Ellipse(x+12,y-3,7.9,6.2)+.0062*(z+8)*(z+8),1.24,.83);
            int amber=Blend(ink.Accent,ink.Glint,.68*Ease.Pulse(cap+1.7*x,27.1,3.3));
            c=Blend(amber,ink.Detail,soot*(1-ginger));
            double blaze=Ease.Ramp(Math.Abs(x+.19*y+.015*y*y+1.18+.19*notches),4.22-.18*y,2.71-.18*y);
            double jaw=Ease.Ramp(cap-.014*a*a,-3.9,-5.13);
            c=Blend(c,ink.Bib,Math.Max(front*blaze,jaw));
            if(x>5&&z>0)c=Blend(c,ink.Detail,Ease.Ramp(Ellipse(x-15.4,y+4.41,2.8,3.08),1.27,.77));
            return c;
        }
        if(look.CardCoat==29){
            c=MerlePigment(x+.51*z,y-.44*z);
            double brow=Ease.Ramp(Ellipse(a-9.63,y-7.71+.18*(a-9),3.13,1.97),1.24,.74);
            double cheek=Ease.Ramp(y-.015*a*a,-3.36,-5.33);
            c=Blend(c,ink.Accent,Math.Max(brow,cheek)*front);
            if(home==CardHome.Dachshund)return c;
            double blaze=Ease.Ramp(Math.Abs(x+.06*y),2.79+.021*(y-4)*(y-4),1.62+.021*(y-4)*(y-4));
            double white=Ease.Ramp(y-.012*a*a,-6.3,-8);
            return Blend(c,ink.Bib,front*Math.Max(blaze,white));
        }
        // Split black lines from the crown into the nape. The muzzle and
        // the bridge under the eyes stay light against the gold forehead.
        c=Blend(c,ink.Accent,.71*Ease.Ramp(y,2,14));
        double band=Math.Min(Math.Abs(a-2.72-.07*y-.06*z),Math.Abs(a-7.86-.21*y+.12*z));
        c=Blend(c,ink.Detail,Ease.Ramp(band,1.68,.72)*Ease.Ramp(y+.21*z,6.67,10.33)*Ease.Ramp(z,-7,5));
        if(z<0)c=Blend(c,ink.Detail,.36*Ease.Ramp(Math.Abs(a+.19*y-5.42),4.67,.86)*Ease.Ramp(z,0,-6)*Ease.Ramp(y,9,-11));
        if(a>10){
            double bar=Ease.Ramp(Math.Abs(Math.Abs(y+.35*(a-12)+.29*z+2.44)-2.33),1.36,.61);
            c=Blend(c,ink.Detail,bar*Ease.Ramp(a,10.4,14));
        }
        c=Blend(c,ink.Bib,front*Ease.Ramp(y-.011*a*a,-4.21,-7));
        return c;
    }

    // A warped, staggered pair of spot sizes breaks up the dark patches
    // without noise textures, per-frame jitter or per-pixel allocations.
    int MerlePigment(double x,double y){
        var ink=cardDye;
        double u=x*.059+.072*Math.Sin(.63*y)+.091*Math.Sin(.28*x+.52*y);
        double v=y*.067+.146*Math.Sin(.32*x+.16*y)+.04*Math.Sin(.87*x);
        double cell=Ease.Fraction(.32*Math.Floor(u)+.47*Math.Floor(v)+.63);
        double a=Ease.Fraction(u)-.51,b=Ease.Fraction(v)-.47;
        double stone=a*a+.89*b*b;
        double k=.022+.13*cell;
        double x1=Ease.Fraction(.16*x+.047*y)-.5,y1=Ease.Fraction(.154*y-.041*x)-.5;
        double speck=x1*x1+y1*y1;
        double spots=Ease.Fraction(.38*Math.Floor(.16*x+.047*y)+.24*Math.Floor(.154*y-.041*x));
        int c=Blend(ink.Base,ink.Glint,Ease.Ramp(stone,k+.061,k-.007)*.82);
        c=Blend(c,ink.Detail,Ease.Ramp(stone,k+.013,k-.021));
        c=Blend(c,spots>.44?ink.Detail:ink.Glint,Ease.Ramp(speck,.088,.018)*(.51+.47*spots));
        return c;
    }

    int CloudPatch(double u,double v){
        var ink=cardDye;
        // Offsetting successive rows produces interlocking saddle patches.
        double drift=.082*Math.Sin(.53*v+.32*u);
        double row=(v+.16*u+1.07*Math.Sin(.51*u))/12.82;
        double x=Ease.Fraction(u/15.39+drift+.49*Math.Floor(row))-.5;
        double y=Ease.Fraction(row)-.5;
        double metric=Math.Sqrt(.89*x*x+y*y)+.027*Math.Sin(.54*u-.23*v);
        double rim=Ease.Ramp(metric,.492,.354)*Ease.Ramp(y,-.49,-.22);
        double core=Ease.Ramp(metric-.12*y-.053*x,.337,.199);
        int c=Blend(ink.Base,ink.Detail,rim);
        c=Blend(c,ink.Accent,core);
        return Blend(c,ink.Glint,.63*Ease.Ramp(metric,.24,.04));
    }

    int NaturalBody(double x,double h,double t){
        var ink=cardDye;
        double z=(t-.46)*30,a=Math.Abs(x);
        int c=ink.Base;
        if(look.CardCoat==27){
            double saddle=.36*Ease.Ramp(h,-7,12)+.46*Ease.Ramp(t,.31,-.57);
            c=Blend(c,ink.Accent,saddle);
            c=Blend(c,ink.Detail,.44*Ease.Ramp(t,-.18,-.55));
        }else if(look.CardCoat==28){
            double edge=1.22*Math.Sin(.44*z+.38*h)+1.66*Math.Sin(.34*x-.57*h);
            double u=z+.34*x+edge,v=h+.56*a;
            double patch=Math.Min(Ellipse(x+9,z+10+edge,17,10)+(h-6)*(h-6)/272,
                Ellipse(x-8.8,z-6,13,11)+(h-4+edge)*(h-4+edge)/228);
            double honey=Math.Min(Ellipse(u-8,x+11,10,14),Ellipse(u+9,x-11,13,16));
            c=Blend(ink.Bib,ink.Accent,Ease.Ramp(honey,1.25,.95)*Ease.Ramp(v,1,5));
            c=Blend(c,ink.Detail,Ease.Ramp(patch,1.14,.91));
            if(a>7)c=Blend(c,ink.Accent,Ease.Ramp(Ellipse(u+2,v-13.6,3.46,3.96),1.28,.84));
        }else if(look.CardCoat==29){
            c=MerlePigment(z+.29*x,.65*h-.71*a);
            c=Blend(c,ink.Accent,.43*Ease.Ramp(h,-3,-8)*Ease.Ramp(t,.42,.07));
            if(home!=CardHome.Dachshund){
                double chest=Ease.Ramp(t+.007*h+.003*x,.57,.85)*Ease.Ramp(h,-1.24,-7.41);
                c=Blend(c,ink.Bib,Math.Max(chest,Ease.Ramp(h-.22*z,-3.9,-6.78)));
            }
        }else{
            double flank=.78*h-.63*a;
            c=CloudPatch(z+.21*x+2.74,flank+5.7);
            double line=Ease.Ramp(Math.Abs(a-3.43-.68*Math.Sin(.3*z)),2.62,1.32);
            c=Blend(c,ink.Base,.81*Ease.Ramp(a,7,2)*Ease.Ramp(h,4,8));
            c=Blend(c,ink.Detail,line*Ease.Ramp(h,4,9));
        }
        double bib=Ease.Ramp(h,-3.2,-10.6)*(look.CardCoat==28?1:Ease.Ramp(t,-.14,.29));
        return Blend(c,ink.Bib,bib);
    }

    int NaturalTail(double u,double ring){
        var ink=cardDye;
        switch(look.CardCoat){
            case 27:return Blend(ink.Accent,ink.Tail,Ease.Ramp(u,.01,.65));
            case 28:return Blend(ink.Accent,ink.Detail,Math.Max(Ease.Ramp(u,.55,.66),Ease.Window(u,.1,.18,.34,.41)));
            case 29:return Blend(ink.Detail,ink.Base,ring);
            default:return Blend(ink.Accent,ink.Detail,ring);
        }
    }

    int NaturalLimb(int index,double d){
        var ink=cardDye;
        int c=ink.Base;
        if(look.CardCoat==27){
            c=Blend(ink.Paws,ink.Accent,Ease.Ramp(d,3,11));
            return Blend(c,ink.Base,Ease.Ramp(d,7,20));
        }
        if(look.CardCoat==28)return RGB(ink.Paws);
        if(look.CardCoat==29){
            if(home==CardHome.Dachshund)return Blend(ink.Accent,ink.Base,Ease.Ramp(d,11,17));
            return Blend(ink.Paws,ink.Base,Ease.Ramp(d,6.7+.65*index,15.13+index));
        }
        if(look.CardCoat==30)c=Blend(c,ink.Accent,.32*Ease.Pulse(d,10+index*1.66,3.94));
        return Blend(ink.Paws,c,Ease.Ramp(d,4.54+index,6.51+index));
    }

    int NaturalEar(V local,double tip){
        var ink=cardDye;
        switch(look.CardCoat){
            case 27:return Blend(ink.Accent,ink.Detail,.77+.23*tip);
            case 28:return RGB(local.x<0?ink.Detail:ink.Accent);
            case 29:return Blend(ink.Base,ink.Detail,tip);
            default:
                double spot=Ellipse(Math.Abs(local.x)-12.7,local.y-20.64,4.11,2.31);
                return Blend(ink.Detail,ink.Bib,Ease.Ramp(spot,1.24,.78)*Ease.Ramp(local.z,0,-2));
        }
    }
}
#endif
