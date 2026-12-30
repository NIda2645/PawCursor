#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideColours(){
        border=seam=Blend(look[0],0x231e35,.66);
        shadeHi=RGB(0xfffbee);shadeLo=Blend(look[0],0x241b38,.76);
        velvetHiK=.29;velvetLoK=.32;
        var c=tidePaint;
        c[TFur-TBody]=look[0];c[TBib-TBody]=look[1];c[TMark-TBody]=look[2];
        c[TEye-TBody]=look[3];c[TFoot-TBody]=look[4];c[TQuill-TBody]=look[5];
        c[TBill-TBody]=look[8];c[TDark-TBody]=RGB(0x271f32);c[TWhite-TBody]=RGB(0xfffdf3);
        c[TGlint-TBody]=RGB(0xffffff);c[TShade-TBody]=Blend(look[0],look[5],.56);
        c[TWarm-TBody]=Blend(look[0],0xffdbad,.23);c[TSun-TBody]=RGB(0xffdb38);
        c[TIce-TBody]=RGB(0xb9def7);c[TRose-TBody]=RGB(0xfd8998);c[TRed-TBody]=RGB(0xe93541);
        c[TTeal-TBody]=RGB(0x0eb9bc);c[TOcean-TBody]=RGB(0x326db2);
        c[TTip-TBody]=Blend(look[5],0x151735,.26);c[TJet-TBody]=RGB(0x191c2a);
        c[TLight-TBody]=Blend(look[0],0xfff9e8,.29);c[TCoral-TBody]=RGB(0xff5942);
        c[TCream-TBody]=RGB(0xffecba);c[TSand-TBody]=RGB(0xf7ac5c);
        c[TSky-TBody]=RGB(0x6dcbe9);c[TSteel-TBody]=RGB(0x5a6d89);
        c[TViolet-TBody]=RGB(0x886ca8);c[TPlum-TBody]=RGB(0xa13b4c);
        c[TOrange-TBody]=RGB(0xff8f23);c[TFoam-TBody]=RGB(0xe4fbff);
        c[TGold-TBody]=RGB(0xffb91d);c[TMint-TBody]=RGB(0x70e2c7);c[THoney-TBody]=RGB(0xd0772d);
        if(cardDye!=null)SeaPalette(c);
    }
    int TideInk(V q,int part,double shade){
        int dye=part;
        if(part==TSkull){
            V h=face.Inverse(q-head);
            dye=TideFossil?TideFossilMask(h):TideFlight?TideBirdMask(h):TideWaterMask(h);
            if(cardDye!=null)return SeaFace(h,q,dye,shade);
            if(tide==CardTide.Swallow&&(dye==TMark||dye==TFur)){
                double x=h.x/tideCrown.x,y=h.y/tideCrown.y,z=h.z/tideCrown.z;
                double throat=Ease.Ramp(y+.32*x*x,-.13,-.33)*Ease.Ramp(z,.18,.72);
                double forehead=Ease.Ramp(Ellipse(x,y-.38,.47,.24),1.34,.36)*Ease.Ramp(z,.52,.86);
                int rust=Blend(look[2],0x763624,.26);
                return Velvet(Blend(look[0],rust,Math.Max(throat,forehead)),shade);
            }
        }else if(part==TBody){
            V b=tideRibFrame.Inverse(q-tideMass);
            if(cardDye!=null)return Velvet(tide==CardTide.Manta?RayWater(q):BlackIce(b,false),shade);
            dye=TideFossil?TideFossilBib(b):TideFlight?TideBirdBib(b):TideWaterBib(b);
        }else if(cardDye!=null&&tide==CardTide.Manta&&part==TFur)return Velvet(RayWater(q),shade);
        int colour=tidePaint[dye-TBody];
        if(dye==TJet||dye==TGlint)return colour;
        return Velvet(colour,shade);
    }

    // Surface-space irises follow the underlying ellipsoid, including the
    // hidden side of the skull. Keep the catchlights aligned with the gaze.
    int TideEyes(V h,double spread,double elevation,double r,int under,int rim){
        V a=tideCrown;
        if(h.z<=0)return under;
        double side=h.x>0?1:-1;
        double right=Math.Sqrt(1-spread*spread);
        double x=(h.x*right-side*h.z*spread*a.x/a.z);
        double y=h.y-elevation;
        double opening=Ease.Limit(p.open*(1-.92*p.happy));
        if(opening<.19){
            double bend=y-.64+1.74*x*x/(r*r);
            if(Math.Abs(x)<r*.91&&Math.Abs(bend)<.85)return TDark;
            return under;
        }
        r*=1+Ease.Bound(p.spark*.057,-.06,.1);
        double ry=y/(.23+.77*opening);
        double d=x*x+ry*ry;
        if(d>(r+1)*(r+1))return under;
        if(d>r*r)return rim;
        if(d>(r-.58)*(r-.58))return TDark;
        x-=.66*Ease.Bound(p.gazeX,-1,1);ry-=.54*Ease.Bound(p.gazeY,-1,1);
        double pupil=r*(.73+.06*p.pupil);
        if((x+.31*r)*(x+.31*r)+(ry-.33*r)*(ry-.33*r)<r*r*.079||
            (x-.29*r)*(x-.29*r)+(ry+.33*r)*(ry+.33*r)<r*r*.019)return TGlint;
        if(p.dizzy>.1){
            double rho=Math.Sqrt(d)/r;
            if(Math.Cos(12*rho+Math.Atan2(ry,x))>.1)return TJet;
            return TWhite;
        }
        return x*x+ry*ry<pupil*pupil?TJet:TEye;
    }
}
#endif
