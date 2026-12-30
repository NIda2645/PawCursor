#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Material slots in the two spare gaps between the ordinary tail, the
    // wardrobe and the imported animals. Only mythical companions use these.
    const int CubFur=43,CubBib=44,CubMark=45,CubTip=46,CubAccent=47,
        CubGold=193,CubMilk=194,CubWarm=195,CubCool=196,CubMint=197,CubShine=198,CubDark=199;

    int CubColor(int id)
    {
        switch(id){
            case CubFur:return fur;
            case CubBib:return muzzle;
            case CubMark:return stripe;
            case CubTip:return tipPaint;
            case CubAccent:return overlayPaint;
            case CubGold:return RGB(myth==CardMyths.LionDance?0xffbd40:0xedb559);
            case CubMilk:return RGB(0xffeb9e);
            case CubWarm:return RGB(0xe98e66);
            case CubCool:return RGB(myth==CardMyths.LionDance?0x83cc39:myth==CardMyths.Kappa?0x43bfe2:0x8771d8);
            case CubMint:return RGB(myth==CardMyths.Blossom?0x93bc88:myth==CardMyths.Baku?0xeee3ef:0xabe2d3);
            case CubShine:return RGB(0xfffdf0);
            default:return footPaint;
        }
    }

    void CubPalette()
    {
        tintBlush=false; // each has its own cheeks, including the chick and rabbit
        peach=RGB(myth==CardMyths.Moon?0xfdb5ce:myth==CardMyths.Dragon?0x8bf7de:0xefaca1);
        border=seam=Blend(stripe,RGB(0x35203d),myth==CardMyths.Fox?.34:.42);
        shadeLo=Blend(stripe,RGB(0x3f2741),.44);
        shadeHi=RGB(0xfffaeb);
        pupil=lid=RGB(myth==CardMyths.Dragon?0x122548:0x321935);
    }

    // Keep the eyes legible at desktop scale. Give each creature one main
    // identifying feature, with transitions painted on the curved skull.
    int CubFace(double x,double y,double z)
    {
        if(z<.1)return fur;
        double a=Math.Abs(x),cheek=Ellipse(a-13.8,y+4.4,4.1,2.45);
        double front=Ease.Ramp(z,.1,5.3);
        double chin=Math.Max(Ease.Ramp(y-.18*a,-4.3,-7.1),Ease.Ramp(Ellipse(a,y+5.6,7.8,5.6),1.36,.73));
        int c=Blend(fur,muzzle,chin*front);
        if(cheek<1.61)c=Blend(c,RGB(0xe69787),.49*Ease.Ramp(cheek,1.61,.04)*front);
        if(z<1)return c;
        switch(myth){
            case CardMyths.Moon:
                if(Ellipse(x,y-9.7,4.15,3.5)<1&&Ellipse(x-1.6,y-10.65,3.52,3.03)>1)return overlayPaint;
                break;
            case CardMyths.Qilin:{
                double w=1.27+.033*(y-2)*(y-2);
                c=Blend(c,muzzle,Ease.Ramp(a,w+1.8,w-.44)*Ease.Ramp(y,8,4));
                if(Ellipse(a-9.22,y-8.2-.12*(a-9),3.57,1.06)<1)return stripe;
                break;
            }
            case CardMyths.Pixiu:{
                double eyes=Ellipse(a-10.24,y-1.14,7.65,6.7);
                c=Blend(c,muzzle,Ease.Ramp(eyes,1.28,.81));
                double curl=Ellipse(a-10.61,y-7.16+.19*(a-10),5.26,1.72);
                return Blend(c,stripe,Ease.Ramp(curl,1.51,.73));
            }
            case CardMyths.Phoenix:
                c=Blend(c,muzzle,Ease.Ramp(Ellipse(a,y+2.72,19.74,9.44),1.36,.79));
                return Blend(c,tipPaint,Ease.Ramp(Ellipse(a-14.46,y-5.98-.32*(a-14.46),5.57,1.72),1.34,.73));
            case CardMyths.Fox:{
                double whisk=Ease.Pulse(y-.37*(a-13.7)+2.83,0,1.86)*Ease.Window(a,11.8,14.5,18.57,21);
                c=Blend(c,tipPaint,whisk);
                double brow=Ease.Ramp(Ellipse(a-10.04,y-7.42-.19*(a-10),3.42,1.39),1.31,.74);
                return Blend(c,stripe,brow*.8);
            }
            case CardMyths.Dragon:{
                c=Blend(c,muzzle,Ease.Ramp(y-.13*a,.17,-2.71));
                double brow=Ellipse(a-11.3,y-8.28-.14*(a-11.3),6.1,1.53);
                return Blend(c,stripe,Ease.Ramp(brow,1.32,.58));
            }
            case CardMyths.Tiger:{
                double ridge=Ease.Ramp(Math.Abs(a-.27*(y-5)),2.16,.63)*Ease.Window(y,4.36,6.48,13.73,16.81);
                double brow=Ease.Ramp(Math.Abs(y-7.9-.056*(a-5)*(a-5)),1.91,.74)*Ease.Window(a,2.2,5.13,11.4,13.61);
                double cheekline=Ease.Ramp(a,12.3,18.4)*Math.Max(Ease.Pulse(y-.41*(a-12.4),-2,1.88),
                    Ease.Pulse(y-.26*(a-13.88),-6.27,1.74));
                return Blend(c,stripe,front*Math.Max(Math.Max(ridge,brow),cheekline));
            }
            case CardMyths.Pegasus:
                return Blend(c,RGB(0xfffefd),Ease.Ramp(a+.105*y,3.1,1.5)*Ease.Ramp(y,10,6.9));
            case CardMyths.Baku:
                c=Blend(c,muzzle,Ease.Ramp(y+.17*a,7.52,2.3));
                c=Blend(c,Blend(stripe,fur,.58),Ease.Ramp(Ellipse(a-12,y-1,7.41,6.71),1.37,.67));
                break;
            case CardMyths.SunCrow:
                c=Blend(fur,tipPaint,Ease.Ramp(y,-4.3,-9.45));
                c=Blend(c,RGB(0xffe5a0),Ease.Ramp(Ellipse(a-11.6,y-1.04,7.51,6.93),1.24,.72));
                if(Ellipse(a-10.38,y-7.26-.27*(a-10.38),5.83,1.33)<1)return overlayPaint;
                break;
            case CardMyths.Baize:
                c=Blend(c,RGB(0xc4d5d7),Ease.Ramp(y+.03*a*a,-7.5,-13.2));
                if(Ellipse(a-10.57,y-7.6-.11*(a-10.57),3.46,1.32)<1)return stripe;
                break;
            case CardMyths.Griffin:
                c=Blend(muzzle,tipPaint,Ease.Ramp(y+.032*a*a,7.45,12.6));
                return Blend(c,stripe,Ease.Ramp(Ellipse(a-12.6,y-7.19-.35*(a-12.6),6.94,1.73),1.42,.72));
            case CardMyths.ClockMouse:
                return Blend(c,muzzle,Ease.Ramp(Ellipse(a-10.7,y-.24,7.66,6.61),1.49,.73));
            case CardMyths.FrostDeer:
                c=Blend(c,muzzle,Ease.Ramp(y-.44*a,-5.7,-9.39));
                return Blend(c,muzzle,Ease.Ramp(a+.11*y,2.57,.82)*Ease.Ramp(y,11.3,5.71));
            case CardMyths.Magma:
                c=Blend(c,muzzle,Ease.Ramp(Ellipse(a-7.1,y+2.71,11.77,10.42),1.31,.84));
                return Blend(c,tipPaint,.54*Ease.Ramp(Ellipse(a-13.32,y+4.66,3.22,2.12),1.45,.43));
        }
        return c;
    }

    int CubChest(V q,int color)
    {
        V v=body.Inverse(q-chest);
        double x=Math.Abs(v.x),y=v.y;
        if(myth==CardMyths.Baku){
            V rel=q-hips;
            double s=rel.Dot(bodyFwd)*invLen;
            return Blend(color,muzzle,Ease.Window(s,-.24,.04,.54,.88)*Ease.Ramp(rel.Dot(brow),-9,3));
        }
        if(myth==CardMyths.Tiger){
            V d=q-hips;
            double h=d.Dot(brow),u=d.Dot(bodyFwd)*invLen;
            double along=u+.008*h-.00041*h*h;
            double marks=Math.Max(Ease.Pulse(along,.19,.095),Ease.Pulse(along,.5,.083));
            return Blend(color,stripe,marks*Ease.Ramp(h,-4.3,8.64)*.94);
        }
        if(v.z<4||x>16)return color;
        if(myth==CardMyths.Pixiu){
            double edge=Ellipse(x-.17*(y+4),y+4,7.63,9.74);
            return Blend(color,overlayPaint,.34*Ease.Ramp(edge,1.43,.49));
        }
        if(myth==CardMyths.Dragon){
            double band=Ease.Pulse(Ease.Fraction((y+.029*x*x)/7),.53,.17);
            return Blend(color,RGB(0x7fc3be),.45*Ease.Ramp(y,1,-6)*band*Ease.Ramp(x,15,8));
        }
        return color;
    }
}
#endif
