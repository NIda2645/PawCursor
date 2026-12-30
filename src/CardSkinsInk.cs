#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    CardSkins.Dye cardDye;
    double skinPulse,skinDrift;
    readonly V[] skinAxis=new V[4];
    readonly V[] skinCup=new V[2],skinRise=new V[2];
    void SetSkinInk(){
        cardDye=CardSkins.Palette(look.CardCoat);
        SoftCoat=cardDye!=null && look.Buddy==0 && look.Myth==0 && CardSkins.Refined(look.CardCoat);
        if(cardDye==null)return;
        var ink=cardDye;
        skinPulse=CardReduced?.5:.5+.5*Math.Sin(beat*1.16);
        skinDrift=CardReduced?0:Math.Sin(beat*.64);
        if(look.Buddy!=0)return;
        SetCoatHost();
        for(int i=0;i<4;i++)skinAxis[i]=(mounts[i]-paws[i]).Unit(body.up);
        if(animal==null && !Plume){
            for(int k=0;k<2;k++){
                double sign=k==0?-1:1,fold=k==0?p.earR:p.earL,spread=k==0?p.spreadR:p.spreadL;
                skinCup[k]=head+face.Project(11.38*sign,12.8,-1.5)*(.965*headSize);
                skinRise[k]=face.Turn(0,-fold,-sign*spread).up;
            }
        }
        fur=RGB(ink.Base);stripe=RGB(ink.Detail);iris=RGB(ink.Iris);
        border=RGB(ink.Edge);seam=Blend(border,0x1e1632,.36);
        muzzle=RGB(ink.Bib);peach=Blend(ink.Bib,0xff7c9a,.55);
        if(Ham!=null)tipPaint=peach;
        pupil=RGB(0x20182b);lid=RGB(0x452c3d);
        if(look.CardCoat==1||look.CardCoat==8||look.CardCoat==13)lid=Blend(ink.Glint,ink.Detail,.48);
        shadeLo=Blend(ink.Edge,0x1e1632,.62);shadeHi=RGB(0xfffcf0);
        velvetHiK=.23;velvetLoK=.29;
        if(SoftCoat){
            iris=look[3];peach=Blend(ink.Bib,0xf38285,.73);
            velvetLoK=.232;shadeLo=Blend(ink.Edge,0x50374a,.58);
        }
    }

    static double FurLight(V n){
        double r=n.Squared;
        return r<.001?0:(-.24*n.x-.62*n.y+.74*n.z)/Math.Sqrt(r)-.58;
    }

    // Tall ears and the torso are stacks of overlapping ellipsoids. Use
    // their continuous axes to smooth normals without blurring pigments.
    double SkinTorsoLight(V q,double shade){
        V rel=q-hips;
        V n=rel-bodyFwd*Ease.Bound(rel.Dot(bodyFwd),0,length);
        // A seated pet's belly and upper arms meet along a shallow step.
        // Use one continuous normal there instead of the depth derivative.
        double chest=Ease.Ramp(rel.Dot(brow),-8,-18);
        return Ease.Mix(shade,FurLight(n),.78+.22*chest);
    }
    double SkinCupLight(V q,int ear,double shade){
        V dir,offset;
        if(animal==null && !Plume){
            dir=skinRise[ear];offset=q-skinCup[ear];
        }else{
            dir=earBasis[ear].up;offset=q-earOrigin[ear];
        }
        double h=offset.Dot(dir);
        V normal=offset-dir*h+dir*Ease.Bound(2.64-.11*h,.81,4.2);
        return Ease.Mix(shade,FurLight(normal),.93);
    }
}
#endif
