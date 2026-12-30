using System;

internal sealed partial class Cat
{
    // Constant work per pose. The hot loop reads material IDs from the
    // visibility buffer; a far-side patch cannot bleed through a limb.
    bool inkMustelid,inkPercher,inkDuck;
    void AnimalPalette()
    {
        inkMustelid=Mustelid;
        inkPercher=Percher;
        inkDuck=animal.Kind=="duck";
        fur=animal.Coat;stripe=animal.Detail;seam=animal.Edge;
        iris=animal.Iris;pupil=animal.Ink;lid=animal.Ink;border=animal.Edge;
        peach=animal.Inner;muzzle=animal.Cream;shadeLo=animal.Edge;shadeHi=RGB(0xfff8ea);
        if(look.Variety!=0){
            var style=GroveCoat.Get(animal,look.Variety);
            if(style!=null){
                fur=style[0];stripe=patternPaint;muzzle=bellyPaint;iris=style[3];peach=style.Inner;
                seam=border=shadeLo=style.Edge;
                if(animal.Guest==GroveKind.Panda && look.Variety==2)pupil=RGB(0x98434b);
                if(animal.Guest==GroveKind.Axolotl && look.Variety==2)pupil=RGB(0xa33438);
            }
        }
        NativeColours();
#if PAW_CARD_LAB
        if(myth!=0)CubPalette();
#endif
        velvetHiK=.21;velvetLoK=.24;
        eyeSize=animal.Eye+.21*p.spark;
#if PAW_CARD_LAB
        if(myth!=0)eyeSize+=.36;
#endif
        eyeRSq=eyeSize*eyeSize;invEyeR=1/eyeSize;
        eyeOpen=Ease.Limit(p.open*(1-1.15*p.happy));
        double pr=eyeSize-1.08+.52*Ease.Bound(p.pupil,-.6,1);
        pupilRSq=pr*pr;uNarrowSq=1;
        glintSq=(1.60+.34*Math.Max(0,p.pupil))*Ease.Ramp(eyeOpen,.18,.78);
        glint2Sq=.47*Ease.Ramp(eyeOpen,.31,.91);
        irisX=Ease.Bound(p.gazeX,-1,1)*.85;irisY=Ease.Bound(p.gazeY,-1,1)*.78;
        double turn=.056*irisX,eyeY=(Bird?.35:1.1)+irisY*.53;
        double h=Math.Sqrt(1-eyeY*eyeY/256);
        leftEye=new V(20.8*h*Math.Sin(.49+turn),eyeY,17.2*h*Math.Cos(.49+turn));
        rightEye=new V(20.8*h*Math.Sin(turn-.49),eyeY,17.2*h*Math.Cos(turn-.49));
        brow=body.Transform(back);bodyFwd=body.Transform(forward);bodyAcr=body.Transform(across);
        invLen=1/length;invHead=1/headSize;
        yarnCa=Math.Cos(beat*2.6);yarnSa=Math.Sin(beat*2.6);
        for(int j=0;j<=Segments;j++){
            double t=j/(double)Segments;
            int col=fur;
            if(animal.Tail==TailType.Bob)col=muzzle;
            else if(animal.Bands>0)col=(t>.89 || Ease.Fraction(t*animal.Bands+.32)<.41)?stripe:fur;
            else if(animal.Tail==TailType.Plume)col=Blend(fur,muzzle,Ease.Ramp(t,.685,.79));
            else if(animal.Tail==TailType.Curl)col=Blend(fur,muzzle,Ease.Ramp(t,.75,.96));
            if((look[5]!=0||look.Variety!=0)&&animal.Bands==0)col=Blend(col,tipPaint,animal.Tail==TailType.Bob?1:Ease.Ramp(t,.68,.77));
            tailBase[j]=col;
        }
    }
    int EarTint(V point,int part)
    {
        int k=part==EarLeft?1:0;
        V u=earBasis[k].Inverse(point-earOrigin[k])/earScale;
        double y=u.y/animal.Ear, x=u.x*(k==1?1:-1);
        int baseInk=fur;
        double inner=0;
        if(animal.Ears==EarsType.Point){
            double wave=6.6*(1-y);
            if(animal.Muzzle==MuzzleType.Point)baseInk=Blend(fur,stripe,Ease.Ramp(y,.55,.82));
            else baseInk=Blend(fur,stripe,.23*Ease.Ramp(y,.57,.9));
            inner=Ease.Ramp(Math.Abs(x+1.65*y)-wave,.3,-.48)*Ease.Window(y,.105,.24,.78,.87)*Ease.Ramp(u.z,0,.95);
        }else if(animal.Ears==EarsType.Round){
            baseInk=Ham==null?stripe:Blend(fur,stripe,.70);
            inner=Ease.Ramp(x*x/31+(y-.46)*(y-.46)/.25,1.1,.74)*Ease.Ramp(u.z,.2,1);
        }else{
            if(animal.Ears==EarsType.Lop)baseInk=stripe;
            double mid=x*x/(animal.Ears==EarsType.Lop?20:13.7)+(y-.55)*(y-.55)/.23;
            inner=Ease.Ramp(mid,1.12,.78)*Ease.Ramp(u.z,.2,1);
        }
#if PAW_CARD_LAB
        if(myth==CardMyths.Moon)baseInk=Blend(fur,stripe,Ease.Ramp(y,.57,.89));
        if(myth==CardMyths.Qilin)baseInk=Blend(fur,stripe,Ease.Ramp(y,.34,.76));
#endif
        if(look.Print==PrintType.Tips){
            bool lop=animal.Ears==EarsType.Lop;
            int end=echoPrint||lop?Blend(overlayPaint,RGB(0x342427),.59):overlayPaint;
            double dye=Ease.Ramp(y+.015*x,echoPrint?.29:.48,echoPrint?.59:.79);
            baseInk=Blend(baseInk,end,dye);
            inner*=1-.87*dye;
        }
        if(look.Print==PrintType.Splash && k==1)baseInk=overlayPaint;
        return Blend(baseInk,Ham==null?peach:tipPaint,.92*inner);
    }
    int FacePattern(double x,double y,double z)
    {
#if PAW_CARD_LAB
        if(myth!=0)return CubFace(x,y,z);
#endif
        if(animal.Guest!=GroveKind.None){
            int tint=GroveFace(Math.Abs(x),y,z);
            return look.Variety==0?tint:CoatMark(head+face.Project(x,y,z)*headSize,Skull,tint);
        }
        double ax=Math.Abs(x);
        if(inkMustelid)return MustelidMask(x,y,z);
        if(inkPercher)return PerchMask(x,y,z);
        if(Ham!=null)return HamsterMask(x,y,z);
        if(inkDuck)return DuckMask(x,y,z);
        if(z<.4)return fur;
        int f=fur;
        if(animal.Mask==MaskType.Cheeks){
            if(y<-6.3+.21*ax+.007*ax*ax || (ax<5.6&&y<-1.9-.1*ax))f=muzzle;
        }else if(animal.Mask==MaskType.Blaze){
            double threshold=-5.9+.108*ax+2.7*Ease.Pulse(ax,6.4,5.8);
            if(y<threshold || (y<10 && ax<(1.05+.009*(y-7)*(y-7))))f=muzzle;
            if(animal.Muzzle==MuzzleType.Button && y>threshold && y<threshold+1.8)f=Blend(fur,stripe,.61);
        }else if(animal.Mask==MaskType.Bib){
            double q=(ax-8.0)*(ax-8.0)/120+(y+.9)*(y+.9)/153;
            if(q<1||y<.5&&y>-16&&ax<17)f=muzzle;
        }else if(animal.Muzzle==MuzzleType.Split&&y<-2.6&&ax<9)f=muzzle;
        if(z>3){
            Patch[] marks=animal.Marks;
            for(int i=0;i<marks.Length;i++)if(marks[i].Includes(ax,y)){
                int ink=marks[i].pigment;
                f=ink==3||ink==4&&tintBlush?patternPaint:ink==0?fur:ink==1?muzzle:animal.Paint(ink);
            }
        }
        return f;
    }
    int AnimalSmile(double tx,double ty,double tz,double x,int f)
    {
        if(animal.Guest==GroveKind.Platypus||animal.Guest==GroveKind.Pangolin||animal.Guest==GroveKind.Alpaca)return f;
        if(Bird||animal.Guest==GroveKind.Capybara||animal.Guest==GroveKind.Pig||
           animal.Guest==GroveKind.Cow||animal.Guest==GroveKind.Elephant||animal.Guest==GroveKind.Giraffe)return f;
        bool small=animal.Muzzle==MuzzleType.Split;
        double dy=ty+(small?3.25:2.89),wd=small?1.65:2.74;
        if(Ham==null&&x<wd && dy<1.42 && dy>-1.86 && x*x/(wd*wd)+dy*dy/(small?1.45:2.76)-.19*dy<1){
            if(small)return Blend(peach,seam,.32);
            return dy>.51 && Math.Abs(tx+.81)<.69?Blend(pupil,muzzle,.32):pupil;
        }
        if(p.mouth>.09 && x<5.6 && ty<-3.35) {
            double y=(ty+7.06)/p.mouth;
            if(tx*tx*.055+y*y*.064<1)return y<-.22+.09*tx*tx?peach:RGB(0x7c3537);
        }
        if(x<3.95 && ty<-3.55 && ty>-7.8){
            double arc=ty+5.55+.62*p.smile-.286*(x-1.93)*(x-1.93);
            if(Math.Abs(arc)<.51||x<.46&&ty>-5.05)return Blend(pupil,seam,.36);
        }
        if(ty<-1.4&&x>8.4){
            double d=(x-13.6)*(x-13.6)*.061+(ty+4.15)*(ty+4.15)*.28;
            if(d<1)return Blend(f,RGB(0xf78f93),(.32+.46*p.blush)*(1-d));
        }
        return f;
    }
    int TorsoInk(V q)
    {
        if(animal.Guest==GroveKind.Panda)
            return Blend(fur,patternPaint,Ease.Ramp((q-hips).Dot(bodyFwd)*invLen,.91,1.06)*
                Ease.Ramp((q-hips).Dot(brow),-15,-5));
        if(animal.Guest==GroveKind.Hedgehog)
            return Blend(bellyPaint,patternPaint,Ease.Ramp((q-hips).Dot(brow),-8,1));
        if(animal.Guest==GroveKind.Deer)return FawnCoat(q);
        if(Grove.Field(animal.Guest))return FieldCoat(q);
        if(animal.Guest>=GroveKind.Lion)return MeadowCoat(q);
        if(inkMustelid)return MustelidBodyInk(q);
        if(inkDuck)return DuckTorsoInk(q);
        if(Ham!=null)return HamsterBodyInk(q);
        if(Bird){
            V v=body.Inverse(q-V.Mix(hips,chest,.42));
            double d=v.x*v.x/241+(v.y+.6)*(v.y+.6)/346;
            return Blend(fur,muzzle,Ease.Ramp(v.z,1,5)*Ease.Ramp(d,1.11,.89));
        }
        V rel=q-hips;
        double s=rel.Dot(bodyFwd)*invLen, high=rel.Dot(brow);
        if(animal.Gait==GaitType.Bound)return Blend(fur,muzzle,Ease.Ramp(high,-6,-10)*Ease.Ramp(s,.1,.36));
        double h=high+10-4*Ease.Ramp(s,.4,1);
        return Blend(fur,muzzle,Ease.Ramp(h,2.01,-2.7)*Ease.Ramp(s,-.17,.15)*Ease.Ramp(Math.Abs(rel.Dot(bodyAcr)),15,11.27));
    }
    int LimbInk(int id,V q)
    {
        if(animal.Guest==GroveKind.Panda)return look[4]!=0?footPaint:patternPaint;
        if(inkDuck)return DuckLimbInk(id,q);
        int i=(id-Leg)&3;
        if(Bird)return i<2?tipPaint:(look[4]!=0||look.Variety!=0?footPaint:animal.Sole);
        int skin=fur;
#if PAW_CARD_LAB
        if(cardDye!=null)skin=SkinLeg(q,i,id>=Tip);
        else
#endif
        if(Ham!=null){
            double w=Ease.Ramp((q-paws[i]).Squared,29,212);
            int hair=w>0?HamsterBodyInk(q):fur;
            int pad=look[4]!=0||look.Variety!=0?footPaint:animal.Sole;
            return Blend(pad,hair,w);
        }
#if PAW_CARD_LAB
        if(cardDye==null)
#endif
        {
        if(look[4]!=0 || look.Print==PrintType.Socks)skin=SockColour(q,i,skin);
        else if(animal.Socks>0){
            V d=q-paws[i];
            skin=Blend(look.Variety!=0?footPaint:animal.Sole,fur,Ease.Ramp(d.Squared,animal.Socks*animal.Socks,(animal.Socks+2)*(animal.Socks+2)));
        }
        }
        if(id>=Tip && legSole[i]>.12){
            V v=pawAxes[i].Inverse(q-pawCenters[i]);
            if(v.y<-.9){
                double ax=Math.Abs(v.x),z=v.z+.85;
                if(v.x*v.x/6.8+z*z/4.55<1 ||
                   ((ax-2.77)*(ax-2.77)/1.38+(v.z-2.84)*(v.z-2.84)/1.69<1)||
                   (v.x*v.x/1.48+(v.z-3.94)*(v.z-3.94)/1.57<1))
                    return Blend(peach,RGB(0xe67372),.34);
            }
        }
        return skin;
    }
    int AnimalInk(double x,double y,double z,int id,double light)
    {
        if(id==Yarn)return YarnPigment(x,y,z,light);
        if(id==Seed||id==SeedLine)return Velvet(id==Seed?RGB(0xa6642c):RGB(0xffdf94),light);
        V q=new V(x,y,z);
        if(inkPercher)return PerchInk(q,id,light);
        int c;
        if(id==EarLeft||id==EarRight)c=EarTint(q,id);
        else if(id==Beak)c=inkDuck?DuckBillInk(q):footPaint;
        else if(id==Tongue)c=RGB(0xb94538);
        else if(id==Trunk){
            c=TorsoInk(q);
            if(look.Variety!=0)c=CoatMark(q,id,c);
            if(!originalSkin)c=PrintedBody(q,c);
#if PAW_CARD_LAB
            if(myth!=0)c=CubChest(q,c);
#endif
        }
        else if(id>=Tail&&id<=Tail+Segments){
            if(Ham!=null)c=tipPaint;
            else{
                if(animal.Bands>0||look.Print==PrintType.Ring||look.Print==PrintType.Tips&&animal.Ears==EarsType.Point)return PrintedTail(q,id-Tail,light);
                c=tailBase[id-Tail];
            }
        }
        else c=LimbInk(id,q);
        if(look.Variety!=0 && id!=Trunk)c=CoatMark(q,id,c);
        return Velvet(c,light);
    }
}
