#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    int SkinBody(V q){
        V rel=q-hips;
        double x=rel.Dot(bodyAcr),h=rel.Dot(brow),t=rel.Dot(bodyFwd)*invLen;
        if(!SoftCoat)return NaturalBody(x,h,t);
        int c=SoftCoatBody(x,h,t);
        if(coatHost==CoatHost.Hamster || coatHost==CoatHost.Rabbit){
            double b=Ease.Ramp(h-.14*x,-3,-10.4)*Ease.Ramp(t,-.31,.19);
            c=Blend(c,cardDye.Bib,.82*b);
        }else if(coatHost==CoatHost.Panda){
            c=Blend(c,Blend(cardDye.Detail,0x322633,.71),Ease.Ramp(h+.09*x,1,-7.88)*.89);
        }
        return PeltSheen(c,x,h,(t-.46)*30);
    }

    int SkinTail(V q,int j){
        var ink=cardDye;
        if(Ham!=null || animal!=null && animal.Tail==TailType.Bob)return RGB(ink.Tail);
        V section=tail[Math.Min(j+1,Segments)]-tail[Math.Max(j-1,0)];
        double d=(q-tail[j]).Dot(section)/Math.Max(section.Squared,1);
        double u=Ease.Limit((j+(j>0 && j<Segments?2:1)*d)/Segments);
        if(SoftCoat)return HostTail(SoftCoatTail(u),u);
        double v=Ease.Fraction(u*3.53+.12);
        return NaturalTail(u,Ease.Window(v,.12,.19,.53,.58)*Ease.Ramp(u,.08,.18));
    }

    int SkinLeg(V q,int index,bool paw){
        var ink=cardDye;
        double d=(q-paws[index]).Dot(skinAxis[index]);
        if(SoftCoat){
            int c=paw?look[4]:SoftCoatLeg(q,index,d);
            if(coatHost==CoatHost.Panda||coatHost==CoatHost.Raccoon)
                return Blend(c,Blend(ink.Detail,0x30232a,.62),.88*(paw?1:Ease.Ramp(d,21,7)));
            return c;
        }
        if(paw)return RGB(ink.Paws);
        int col=NaturalLimb(index,d);
        double root=Ease.Ramp((q-mounts[index]).Squared,631,276)*Ease.Ramp(d,5.22,13.97);
        return root>0?Blend(col,SkinBody(q),root):col;
    }

    double SkinLimbLight(V q,int index,double shade){
        V v=q-paws[index],axis=skinAxis[index];
        double d=v.Dot(axis);
        double light=FurLight(v-axis*(d+1.48));
        double blend=Ease.Ramp((q-mounts[index]).Squared,631,276)*Ease.Ramp(d,5,13);
        return Ease.Mix(shade,Ease.Mix(light,SkinTorsoLight(q,shade),blend),.81+.19*blend);
    }

    int SkinEar(V q,double shade){
        var ink=cardDye;
        V local=face.Inverse(q-head)*invHead;
        double x=Math.Abs(local.x)-12.41,y=local.y,z=local.z;
        double inner=0,tip=Ease.Ramp(y,15.4,30);
        if(Plume){
            int k=local.x>0?1:0;
            V e=earBasis[k].Inverse(q-earOrigin[k])*(invHead/(1-.62*p.tuck));
            if(coat==RedPanda){
                inner=Ease.Ramp(Ellipse(e.x,e.y-5.6,4.8,5.83),1.13,.78)*Ease.Ramp(e.z,1.5,2.2);
                return Velvet(Blend(ink.Bib,ink.Detail,inner),shade);
            }
            inner=Ease.Ramp(Math.Abs(e.x)-5.4+.265*e.y,.6,-.5)*Ease.Ramp(e.y,1,5)*Ease.Ramp(e.z,.8,1.85);
            tip=Ease.Ramp(e.y,4,23);
        }else if(y>15 && y<29.3 && z>1.39){
            inner=Ease.Ramp(Math.Abs(x)-(28.91-y)*.35,.66,-.31)*Ease.Ramp(x*x+(y-19.9)*(y-19.9)*.23,17,11);
        }
        int c=SoftCoat?SoftCoatEar(local,tip):NaturalEar(local,tip);
        if(y<16.7)c=Blend(SkinFace(local.x,local.y,local.z),c,Ease.Ramp(y,10.3,16.7));
        return Velvet(Blend(c,peach,inner*.91),SkinCupLight(q,local.x>0?1:0,shade));
    }
}
#endif
