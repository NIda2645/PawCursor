#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Only the moving ray fins need their own centreline. Capture their
    // heights once per pose, then interpolate across the visible surface.
    double[] rayHeights;
    void SeaPalette(int[] c){
        var ink=cardDye;
        border=seam=RGB(ink.Edge);
        shadeLo=Blend(ink.Edge,0x0a1236,.61);
        c[TFur-TBody]=RGB(ink.Base);
        c[TMark-TBody]=RGB(ink.Detail);
        c[TBib-TBody]=RGB(ink.Bib);
        c[TFoot-TBody]=RGB(ink.Paws);
        c[TQuill-TBody]=RGB(ink.Tail);
        if(look.CardCoat==31){
            c[TSand-TBody]=RGB(0xffb345);
            return;
        }
        c[TLight-TBody]=RGB(0x69d5c8);
        c[TShade-TBody]=RGB(0x204762);
        if(tide==CardTide.Puffer){
            c[THoney-TBody]=RGB(0x1b4e76);
            c[TGold-TBody]=RGB(0x45c9c3);
            c[TSun-TBody]=RGB(0x79ead9);
            c[TSand-TBody]=RGB(0x89edda);
            c[TBill-TBody]=RGB(0xfaad7a);
        }
        if(tide!=CardTide.Manta)return;
        if(rayHeights==null)rayHeights=new double[48];
        double wave=.53+.47*tideSwim;
        for(int i=0;i<48;i++){
            double u=(i%24)/23.0;
            double flap=Math.Sin(tideWave-2.67*u+(i<24?-.06:.06))*wave;
            rayHeights[i]=19.83*flap*u*u+3.11*u;
        }
    }

    int BlackIce(V q,bool facePart){
        var ink=cardDye;
        double x=q.x,y=q.y,z=q.z;
        double bend=1.41*Math.Sin(.42*y+.034*x)+.63*Math.Sin(.8*y-.17*x);
        double band;
        int c=Blend(ink.Detail,ink.Base,Ease.Ramp(y,-16,5));
        if(facePart){
            // An orange patch stays clear of the eyes and the smile.
            double front=z-.013*Math.Max(y,0)*Math.Max(y,0)-.44*bend;
            c=Blend(c,ink.Accent,Ease.Ramp(front,8.69,10.07));
            band=Math.Abs(front-3.53)-3.81-1.16*Ease.Pulse(y,-1.23,5.67);
            band=Math.Min(band,(Ellipse(x-1.12,y-10.76,5.87,4.01)-1)*2.27+Math.Max(0,5-z));
        }else{
            double first=Math.Abs(z+1.38-.26*y+bend)-5.63;
            double last=Math.Abs(z+19.63+.081*y+.62*bend)-2.66;
            double island=Ellipse(z+10.47,y-4.27,6.14,4.81);
            band=Math.Min(Math.Min(first,last),2.74*(island-1));
            c=Blend(c,ink.Tail,.88*Ease.Ramp(z,-20.67,-24.88));
        }
        return Blend(c,ink.Bib,Ease.Ramp(band,.58,-.47));
    }

    int TideSpots(double u,double v,double level){
        var ink=cardDye;
        double foam=Ease.Ramp(level,-.31,-.074);
        int c=Blend(ink.Accent,ink.Base,Ease.Ramp(level,-.09,.27));
        c=Blend(c,ink.Detail,Ease.Ramp(level,.21,.92));
        c=Blend(ink.Bib,c,foam);
        if(level<-.1)return c;
        // Staggered rows with alternating large and small round spots.
        // The glimmer changes brightness only; every spot stays attached.
        double v1=v*.141+.046*Math.Sin(.33*u);
        double row=Math.Floor(v1);
        double u1=u*.126+.5*row+.093*Math.Sin(.54*v);
        double x=Ease.Fraction(u1)-.51,y=Ease.Fraction(v1)-.51;
        double k=Ease.Fraction(.37*Math.Floor(u1)-.27*row+.5);
        double d=x*x+.79*y*y;
        double r=.016+.036*k;
        double glow=Ease.Pulse(.046*v+.014*u,.63*skinDrift,.33);
        c=Blend(c,ink.Accent,.21*glow);
        double spot=Ease.Ramp(d,r+.026,r-.014);
        double light=.72+.24*glow+.04*skinPulse;
        return Blend(c,ink.Glint,spot*light*Ease.Ramp(level,-.117,.14));
    }

    int RayWater(V q){
        V local=body.Inverse(q-head);
        double y=local.y;
        double x=Math.Abs(local.x);
        double chord=8.41;
        if(x>14.5){
            double pos=Ease.Bound((x-14.5)*(23/48.72),0,23);
            int i=Math.Min(22,(int)pos),index=local.x<0?i:i+24;
            y-=Ease.Mix(rayHeights[index],rayHeights[index+1],pos-i);
            chord=7.22-(5.67/23)*pos;
        }
        int c=TideSpots(local.x,local.z,y/chord);
        double shoulder=Ease.Ramp(Ellipse(x-12.87-.27*local.z,local.z-3.31,3.44,8.12),1.32,.77);
        return Blend(c,cardDye.Bib,.89*shoulder*Ease.Ramp(y,1.62,4.37));
    }

    int SeaFace(V h,V q,int dye,double shade){
        // Preserve the whole eye mask, eyelid, cheek blush and eye rim.
        if(dye==TJet||dye==TGlint)return tidePaint[dye-TBody];
        if(dye==TEye||dye==TDark||dye==TWhite||dye==TRose||
           tide==CardTide.Puffer&&dye==TBib&&h.y>=-3.6+.009*h.x*h.x||
           tide==CardTide.Sunfish&&(dye==TMark||dye==TFoam))
            return Velvet(tidePaint[dye-TBody],shade);
        int c;
        if(tide==CardTide.Clownfish)c=BlackIce(h,true);
        else if(tide==CardTide.Manta)c=RayWater(q);
        else if(tide==CardTide.Puffer){
            // The spots ride the inflated body, including during a puff.
            double x=h.x/tideCrown.x,y=h.y/tideCrown.y,z=h.z/tideCrown.z;
            c=TideSpots(x*23,(.67*y-.75*z)*23,y+.063*x*x);
        }else{
            c=TideSpots(h.z+.21*h.x,h.y-.14*h.z,(h.y+.24*h.z)/tideCrown.y);
        }
        return Velvet(c,shade);
    }
}
#endif
