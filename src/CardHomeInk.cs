#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The independent buddy build owns the old tail's part range, 16..42.
    // These codes never coexist with the stock tail or the snake body.
    const int HmCoat=16,HmBib=17,HmMark=18,HmPatch=19,HmEar=20,HmInk=21,HmIris=22,
        HmEye=23,HmSpark=24,HmTongue=25,HmLip=26,HmShade=27,HmGlint=28,HmBlush=29,
        HmGold=30,HmSoft=31,HmLeaf=32,HmVein=33,HmPad=34,HmWhisker=35;
    readonly int[] houseInk=new int[36];
    void HomePalette(){
        var a=house;var ink=houseInk;
        fur=ink[HmCoat]=RGB(a.Coat);muzzle=ink[HmBib]=RGB(a.Bib);
        stripe=ink[HmMark]=RGB(a.Mark);ink[HmPatch]=RGB(a.Patch);
        border=RGB(a.Rim);seam=Blend(border,0x2c1524,.27);
        ink[HmEar]=Blend(a.Bib,0xf48c8c,.78);
        ink[HmInk]=RGB(0x291b2b);ink[HmIris]=RGB(a.Eye);
        ink[HmEye]=RGB(0x1c1325);ink[HmSpark]=RGB(0xfffefa);
        ink[HmTongue]=RGB(0xfa808a);ink[HmLip]=RGB(0x742f42);
        ink[HmShade]=Blend(fur,border,.24);ink[HmGlint]=RGB(0x887689);
        ink[HmBlush]=Blend(a.Bib,0xf88987,.6);ink[HmGold]=RGB(0xffd373);
        ink[HmSoft]=Blend(fur,muzzle,.42);ink[HmLeaf]=RGB(0x60ad4c);
        ink[HmVein]=RGB(0xb6df5e);ink[HmPad]=RGB(0xe9848c);
        ink[HmWhisker]=Blend(a.Rim,0xd3babb,.48);
        if(cardDye!=null){
            fur=ink[HmCoat]=RGB(cardDye.Base);muzzle=ink[HmBib]=RGB(cardDye.Bib);
            stripe=ink[HmMark]=RGB(cardDye.Detail);ink[HmPatch]=RGB(cardDye.Accent);
            border=RGB(cardDye.Edge);seam=Blend(border,0x2c1524,.27);
            ink[HmIris]=RGB(cardDye.Iris);ink[HmSoft]=Blend(fur,muzzle,.42);
            ink[HmShade]=Blend(fur,border,.33);
            if(look.CardCoat==27)ink[HmShade]=stripe;
        }
        shadeLo=Blend(border,0x241a31,.57);shadeHi=RGB(0xfffbef);
        velvetHiK=.28;velvetLoK=.34;
    }

    int HomeInk(double x,double y,double z,int id,double light){
        if(id>=HmCoat && id<=HmWhisker){
            int c=houseInk[id];
            if(id==HmSpark || id==HmEye || id==HmInk || id==HmGlint)return c;
            if(id==HmEar)light*=.38;
            return Velvet(c,light);
        }
        if(id==Yarn)return YarnPigment(x,y,z,light);
        V q=new V(x,y,z);
        if(id>=HmCup&&id<=HmRose)return HomeCupInk(q,id,light);
        if(id==HmLoop||id==HmLoopTip)return HomeArcInk(q,id,light);
        if(id==Skull){
            V at=face.Inverse(q-head)*invHead;
            if(cardDye!=null)return Velvet(NaturalFace(at.x,at.y,at.z),light);
            return Velvet(HomeMask(at.x,at.y,at.z),light);
        }
        if(id==Trunk){
            V at=q-hips;
            double u=at.Dot(bodyFwd)*invLen,h=at.Dot(brow),s=at.Dot(bodyAcr);
            V normal=at-bodyFwd*Ease.Bound(u*length,0,length);
            return Velvet(cardDye!=null?NaturalBody(s,h,u):HomeBack(u,h,s),Ease.Mix(light,FurLight(normal),.68));
        }
        if(id>=Leg && id<Tip+4){
            int i=(id-Leg)&3;
            int c;
            if(cardDye!=null&&home!=CardHome.Cavy){
                double d=id>=Tip?0:Math.Sqrt((q-paws[i]).Squared);
                c=NaturalLimb(i,d);
                if(d>11.5){
                    V at=q-hips;
                    int root=NaturalBody(at.Dot(bodyAcr),at.Dot(brow),at.Dot(bodyFwd)*invLen);
                    c=Blend(c,root,Ease.Ramp(d,11.5,19.2));
                }
            }else c=HomeLegInk(i,id>=Tip,(q-paws[i]).Squared);
            if(id>=Tip && legSole[i]>.11&&home!=CardHome.Pony&&home!=CardHome.Bear){
                V toe=pawAxes[i].Inverse(q-pawCenters[i]);
                if(toe.y<-.68 && (Ellipse(toe.x,toe.z+.8,2.57,1.95)<1 ||
                    Ellipse(Math.Abs(toe.x)-2.35,toe.z-2.44,1.04,1.39)<1 ||
                    Ellipse(toe.x,toe.z-3.52,1.1,1.28)<1))c=houseInk[HmPad];
            }
            return Velvet(c,light);
        }
        return Velvet(fur,light);
    }
    int HomeLegInk(int i,bool foot,double d){
        int tone=fur;
        switch(home){
            case CardHome.Corgi:case CardHome.Beagle:return Blend(muzzle,fur,Ease.Ramp(d,72,148));
            case CardHome.Schnauzer:return Blend(muzzle,fur,Ease.Ramp(d,98,232));
            case CardHome.Dachshund:return Blend(house.Patch,fur,Ease.Ramp(d,41,153));
            case CardHome.Retriever:return Blend(muzzle,fur,.42+.58*Ease.Ramp(d,28,171));
            case CardHome.Pug:return Blend(house.Patch,fur,Ease.Ramp(d,0,66));
            case CardHome.Sphynx:return Blend(house.Patch,fur,Ease.Ramp(d,0,89));
            case CardHome.Fold:return Blend(muzzle,fur,Ease.Ramp(d,23,62));
            case CardHome.Tapir:return foot?stripe:fur;
            case CardHome.Collie:case CardHome.Sheepdog:return Blend(muzzle,fur,Ease.Ramp(d,126,246));
            case CardHome.Serval:return foot?muzzle:Blend(fur,stripe,.84*Ease.Window(d,31,44,63,77));
            case CardHome.Anteater:return i<2?Blend(stripe,muzzle,Ease.Ramp(d,51,83)):fur;
            case CardHome.Possum:return foot?houseInk[HmBlush]:stripe;
            case CardHome.Camel:case CardHome.Donkey:return foot?stripe:fur;
            case CardHome.Husky:case CardHome.Spitz:case CardHome.Wolf:
                return Blend(muzzle,fur,Ease.Ramp(d,64,196));
            case CardHome.Marmot:
                if(i<2)return foot?stripe:Blend(house.Patch,fur,Ease.Ramp(d,38,104));
                return Blend(stripe,fur,Ease.Ramp(d,37,221));
            case CardHome.BatFox:case CardHome.Wombat:
                return Blend(stripe,fur,Ease.Ramp(d,37,221));
            case CardHome.Badger:return stripe;
            case CardHome.Pony:return foot?stripe:Blend(muzzle,fur,Ease.Ramp(d,74,187));
            case CardHome.Bear:return Blend(house.Patch,fur,Ease.Ramp(d,66,177));
            case CardHome.Lynx:return Blend(muzzle,fur,Ease.Ramp(d,57,133));
            case CardHome.Mole:return foot?houseInk[HmBlush]:fur;
            case CardHome.Porcupine:return Blend(stripe,fur,Ease.Ramp(d,39,185));
            case CardHome.Persian:return Blend(house.Patch,fur,Ease.Ramp(d,58,182));
            case CardHome.SnowLeopard:case CardHome.Bengal:
                double band=Ease.Window(d,76,86,107,119)+Ease.Window(d,206,219,251,271);
                return foot?muzzle:Blend(fur,stripe,.76*band);
            case CardHome.Lemur:return Blend(stripe,fur,Ease.Ramp(d,45,119));
            case CardHome.Jerboa:case CardHome.Glider:case CardHome.Cavy:case CardHome.Chinchilla:
                return foot?houseInk[HmBlush]:Blend(muzzle,fur,Ease.Ramp(d,25,163));
        }
        return tone;
    }
    int HomeBack(double u,double h,double side){
        if(home>CardHome.Wolf)return ForestBack(u,h,side);
        if(home>CardHome.Donkey)return HomeNeighborBack(u,h,side);
        if(home>CardHome.Jerboa)return HomeZooBack(u,h,side);
        int c=fur;double ax=Math.Abs(side);
        double bib=Ease.Ramp(h,-4,-10)*Ease.Ramp(u,-.2,.45);
        switch(home){
            case CardHome.Corgi:
                double collar=Ease.Window(u+.005*h,.57,.65,.79,.91);
                double rump=Ease.Ramp(u,.09,-.31)*Ease.Ramp(h,4,-5);
                bib=Math.Max(bib,Math.Max(rump,collar));break;
            case CardHome.Beagle:
                double saddle=Ease.Ramp(h+4*u,-6,2)*Ease.Ramp(u,.84,.65);
                c=Blend(c,stripe,saddle);
                bib=Math.Max(bib,Ease.Window(u,.65,.74,.87,.94));break;
            case CardHome.Dachshund:
                c=Blend(c,house.Patch,bib*Ease.Ramp(u,.42,.88));bib=0;break;
            case CardHome.Schnauzer:c=Blend(stripe,fur,Ease.Ramp(h,13,-7));break;
            case CardHome.Pug:
                c=Blend(c,house.Patch,Ease.Ramp(h,3,14)*Ease.Ramp(ax,6,1)*.73);
                bib*=.42;break;
            case CardHome.Poodle:case CardHome.Retriever:bib*=.64;break;
            case CardHome.Chinchilla:
                c=Blend(c,house.Mark,Ease.Ramp(h,0,17)*.38);
                bib=Ease.Ramp(h,0,-8);break;
            case CardHome.Cavy:
                c=Blend(house.Patch,fur,Ease.Ramp(u+.017*h+.012*side,.12,.37));
                c=Blend(c,stripe,Ease.Ramp(Ellipse((u-.51)*30,side+7,9,17),1.09,.92));
                bib=Ease.Ramp(h,-7,-14);break;
            case CardHome.Glider:
                c=Blend(c,stripe,Ease.Ramp(ax,2.8,1.24)*Ease.Ramp(h,2,7));
                bib=Ease.Ramp(h,-1,-8);break;
            case CardHome.Sphynx:c=Blend(c,house.Patch,Ease.Ramp(h,2,11));break;
            case CardHome.Fold:
                double spots=Ease.Fraction(4*u+.002*side*side);
                c=Blend(c,stripe,Ease.Ramp(h,1,8)*Ease.Pulse(spots,.42,.16)*.61);break;
            case CardHome.Tapir:bib=Ease.Window(u+.011*h,-.36,-.29,.52,.59);break;
            case CardHome.Lemur:bib=Ease.Ramp(h,-1,-8);break;
            case CardHome.Jerboa:bib=Ease.Ramp(h,1,-6);break;
        }
        return Blend(c,muzzle,bib);
    }
    int HomeMask(double x,double y,double z){
        if(home>CardHome.Wolf)return ForestMask(x,y,z);
        if(home>CardHome.Donkey)return HomeNeighborMask(x,y,z);
        if(home>CardHome.Jerboa)return HomeZooMask(x,y,z);
        double a=Math.Abs(x),front=Ease.Ramp(z,0,6);
        int c=fur;
        switch(home){
            case CardHome.Corgi:case CardHome.Beagle:
                double blaze=home==CardHome.Corgi?2.5:1.74;
                double line=blaze+.024*(y-4)*(y-4)+.22*Ease.Pulse(y,10,4.5);
                double cheeks=Ease.Ramp(y-.032*a*a,-5,-6.8);
                c=Blend(c,muzzle,front*Math.Max(cheeks,Ease.Ramp(a,line+.81,line-.05)));
                if(home==CardHome.Beagle)c=Blend(c,house.Patch,Ease.Ramp(z,8,-6)*.62);
                break;
            case CardHome.Dachshund:
                c=Blend(c,house.Patch,front*Ease.Ramp(y-.009*a*a,-5.4,-8.4));break;
            case CardHome.Schnauzer:
                c=Blend(c,stripe,front*Ease.Ramp(Ellipse(a-9,y-.5,8.36,6.24),1.12,.67));
                c=Blend(c,muzzle,front*Ease.Ramp(y+.02*a*a,-3,-7));break;
            case CardHome.Pug:
                double mask=Ease.Ramp(Ellipse(a-9.2,y-1,8.1,7.72),1.17,.75);
                mask=Math.Max(mask,Ease.Ramp(Ellipse(a,y+5.7,12.2,9.57),1.12,.66));
                c=Blend(c,stripe,mask*front);break;
            case CardHome.Glider:
                c=Blend(c,muzzle,front*Ease.Ramp(y,4,-5));
                c=Blend(c,stripe,front*Math.Max(Ease.Ramp(a,2.57,1.23)*Ease.Ramp(y,-3,3),
                    Ease.Ramp(Ellipse(a-10-y*.24,y-1.5,7.8,11),1.07,.65)));
                break;
            case CardHome.Chinchilla:
                c=Blend(c,muzzle,front*Ease.Ramp(y-.018*a*a,-2,-7));break;
            case CardHome.Cavy:
                c=Blend(c,x<0?house.Patch:stripe,Ease.Ramp(a-2+.023*y*y,2.7,4));
                c=Blend(c,muzzle,front*Ease.Ramp(y,-6,-11));break;
            case CardHome.Sphynx:
                c=Blend(c,house.Patch,Ease.Ramp(y+.026*a*a,5,16));break;
            case CardHome.Fold:
                c=Blend(c,muzzle,front*Ease.Ramp(y-.026*a*a,-3,-6));
                if(y>6 && front>0)c=Blend(c,stripe,front*Ease.Ramp(y,6,10)*Ease.Pulse(a-.41*y,1.3,2.34));
                break;
            case CardHome.Lemur:
                c=Blend(c,muzzle,front);
                c=Blend(c,stripe,front*Ease.Ramp(Ellipse(a-9.36,y-.62,8.27,9.57),1.1,.82));break;
            case CardHome.Jerboa:c=Blend(c,muzzle,front*Ease.Ramp(y-.032*a*a,-1,-4));break;
            default:c=Blend(c,muzzle,.29*front*Ease.Ramp(y,-3,-11));break;
        }
        return c;
    }
}
#endif
