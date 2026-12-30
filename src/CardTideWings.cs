#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The wrist and trailing edge turn independently as the bird unfolds.
    // Short overlapping coverts hide the primary roots at every wing angle.
    void TideWing(int i){
        if(tide==CardTide.Hummer||tide==CardTide.Swallow){TideArrow(i);return;}
        int s=1-i*2;
        V side=body.side*s;
        bool eagle=tide==CardTide.Eagle,dove=tide==CardTide.Dove;
        bool shortWing=tide==CardTide.Puffin||tide==CardTide.Kingfisher;
        double reach=shortWing?.84:eagle?1:TideLong?1.02:1;
        V root=chest+side*(tideRibs.x*.72)+body.up*.7;
        V target=paws[i];
        double outwards=(target-chest).Dot(side);
        double wing=Ease.Limit(Math.Max(tideFlight,Ease.Ramp(outwards,23,42)));
        double hit=Ease.Ramp((target-chest).Dot(body.nose),5,21);
        double open=Math.Max(wing,hit);
        V closed=hips+side*(tideRibs.x*.96)+body.Project(0,-8.46,-14.5*reach);
        V wrist=V.Mix(closed,root+(target-root)*reach,open);
        double soar=open*(1-hit);
        double stroke=(target-root).Dot(body.up);
        wrist+=(side*((eagle||TideLong?2.41:7.42)+.08*Math.Abs(stroke))+body.up*(.21*stroke))*soar;
        wrist=TideLift(wrist,4.2);
        V flex=V.Mix(root,wrist,.51)+side*(6.34-3.94*open)+body.nose*(4.24+4.78*open);
        V chord=V.Mix(body.up,body.nose*(-.87)+body.up*.52,open);
        V ray=(wrist-flex).Unit(side);
        V fwd=V.Mix(chord.Reject(ray),chord,.84*open).Unit(body.nose*(-1));
        int cover=tide==CardTide.Flamingo?TRose:tide==CardTide.Kingfisher?TOcean:TFur;
        int second=tide==CardTide.Flamingo?TMark:tide==CardTide.Crane?TBib:TShade;
        double span=eagle?13.84:TideLong?12.53:shortWing?6.28:dove?9.73:10.83;
        double fan=eagle?24.7:TideLong?19.35:shortWing?13.58:18.42;
        int count=eagle?6:7;
        for(int j=0;j<count;j++){
            double u=j/(double)(count-1);
            double separation=(u-.48)*(12.9+fan*open);
            V a=V.Mix(root,flex,.63+.35*u)+fwd*(8.24*(u-.5));
            V b=V.Mix(wrist,flex,.28*u*u)+fwd*separation+
                ray*((2.1+span*open)*(1-.84*u*u));
            b+=side*(soar*(eagle||TideLong?1.16:4.86)*(1-u));
            if(eagle||TideLong){
                b+=body.up*(open*(2.3*Math.Cos(u*5.2)+.76));
                b+=side*(open*(Math.Sin(Math.PI*u)*5.63+1.34));
            }
            int dye=(j&1)==0?TQuill:TTip;
            if(dove||tide==CardTide.Cockatoo)dye=(j&1)==0?TBib:TQuill;
            if(tide==CardTide.Kingfisher&&j==0)dye=TTeal;
            double w=(eagle?4.22:3.62)+.43*(1-open);
            TideRibbon(a,TideLift(b,3.4),fwd,w,2.42-.46*u,dye);
            if((eagle||TideLong)&&open>.13){
                V tip=b+(side*(eagle?7.63:5.27)+ray*3.52)*open+
                        fwd*(u-.41)*((eagle?13.75:7.68)*open);
                TideRibbon(V.Mix(a,b,.75),tip,fwd,eagle?2.26:2.52,1.81,j%2==0?TTip:TQuill);
            }
        }
        if(open>.1){
            TideRibbon(V.Mix(root,flex,.11),V.Mix(flex,wrist,.72)+fwd*(4.52*open),fwd,9.27+7.63*open,3.87,second);
            TideRibbon(root,flex+fwd*(8.3*open),fwd,11.54,5.3,cover);
        }
        TideRibbon(root,flex,fwd,10.25,6.28,cover);
        for(int j=0;j<4;j++){
            double u=j/3.0;
            V a=V.Mix(root,flex,.26+.27*u)+fwd*((u-.5)*8.74);
            V b=V.Mix(flex,wrist,.61-.15*u)+fwd*((u-.46)*(11.34+7.6*open));
            TideRibbon(a,b,fwd,4.67,4.35,j%2==0?second:cover);
            if(tide==CardTide.Kingfisher){
                V spot=V.Mix(a,b,.72)+V.Mix(side,body.up,open)*4.17;
                Round(spot,1.79,TSky);
            }
        }
        TideRibbon(root,flex+side*1.68,fwd,8.96,6.51,cover);
    }
    void TideCrest(){
        if(tide==CardTide.Cockatoo){
            double excitement=Ease.Limit(.19+.37*Math.Sin(beat*2.9)+.86*p.mouth+.68*tideFlight+
                .54*Ease.Ramp(Math.Abs(p.look.z),.13,.43));
            double lift=tideWake*(.34+.66*excitement);
            bool covered=look.CardHead!=0||look.Hat!=HatType.None;
            for(int j=-2;j<=2;j++){
                double edge=Math.Abs(j);
                V root=head+face.Project(j*2.22,14.8,-3.6);
                V bend=root+face.Project(1.04*j,6.14+7.2*lift,-9-4.18*(1-lift));
                V tip=root+face.Project(3.62*j-3.22*lift,13.73+13.51*lift-4.12*edge+2.27*j,1.3-16.42*(1-lift)-4.12*edge);
                if(covered){bend-=face.nose*4;tip-=face.nose*13;tip-=face.up*7.2;}
                for(int n=0;n<9;n++){
                    double u=n/8.0;
                    double r=3.38-2.46*u*u;
                    V q=V.Quad(root,bend,tip,u);
                    TideOval(q,face,new V(r,2.94-1.4*u,2.19),j%2==0?TSun:TGold);
                }
            }
        }else if(tide==CardTide.Crane){
            TideOval(head+face.Project(0,10.77,.92),face,new V(8.26,2.24,8.88),TRed);
        }else if(tide==CardTide.Eagle){
            for(int k=-2;k<=2;k++){
                V root=head+face.Project(k*7.14,-4.7,-3.7);
                V tip=head+face.Project(k*7.46,-21.6+Math.Abs(k)*1.34,-4.72);
                TideRibbon(root,tip,face.side,5.91,6.21,k%2==0?TBib:TWhite);
            }
        }else if(tide==CardTide.Kingfisher){
            for(int k=-2;k<=2;k++){
                V root=head+face.Project(k*4.36,12.64,-2.5);
                V tip=head+face.Project(k*5.41,11.17+Math.Abs(k)*.69,-21.63+Math.Abs(k)*1.8);
                TideRibbon(root,tip,face.side,3.51,2.84,k%2==0?TOcean:TFur);
            }
        }
    }
    int TideBirdMask(V v){
        double x=Math.Abs(v.x)/tideCrown.x,y=v.y/tideCrown.y,z=v.z/tideCrown.z;
        double r=4.45,spread=.58,ey=1.62;
        int paint=TFur,rim=TWhite;
        switch(tide){
            case CardTide.Hummer:
                if(y<-.27&&z>.28)paint=TMark;
                if(y>-.18&&y<-.05&&x>.48)paint=TFoam;
                if(y>.41&&z>.03&&Ellipse(Ease.Fraction(v.x*.22)-.5,Ease.Fraction(v.z*.25)-.5,.29,.28)<1)paint=TMint;
                r=4.39;spread=.58;rim=TFoam;
                break;
            case CardTide.Swallow:
                if(z>.25&&y<-.29+.14*z-.26*x*x)paint=TMark;
                if(Ellipse(x,y-.37,.39,.23)<1&&z>.66)paint=TMark;
                if(y>-.17+.15*x&&y<.19+.07*x&&z<.54)paint=TQuill;
                r=4.52;ey=.88;rim=TIce;
                break;
            case CardTide.Pelican:
                if(z>.21&&Ellipse(x-.57,y-.11,.31,.39)<1)paint=TBib;
                r=4.56;ey=2.14;spread=.65;rim=TBill;
                break;
            case CardTide.Eagle:
                paint=TBib;r=5.08;ey=.52;spread=.56;rim=TCream;
                if(z>.21&&Math.Abs(y-.256-(x-.54)*.48)<.046&&x>.38&&x<.83)return TMark;
                break;
            case CardTide.Flamingo:
                r=3.46;ey=.74;spread=.63;
                if(z>.29&&y<.5-x*.59&&x<.82)paint=TBib;
                if(z>.28&&y<-.19&&x>.41)paint=TRose;
                break;
            case CardTide.Toucan:
                if(z>.15&&y<.48-.36*x&&x<.97)paint=TBib;
                if(z>.23&&Ellipse(x-.64,y-.15,.243,.337)<1)paint=TSky;
                r=4.32;ey=2.98;spread=.66;rim=TOcean;
                break;
            case CardTide.Dove:
                paint=TBib;rim=TRose;r=4.32;spread=.62;
                if(y<-.45&&z<.42)paint=y<-.57?TViolet:TTeal;
                break;
            case CardTide.Cockatoo:
                if(z>.14&&Ellipse(x-.76,y+.29,.24,.21)<1)paint=TCream;
                rim=TIce;r=4.84;ey=1.31;
                break;
            case CardTide.Crane:
                if(z>.49&&y<.31-.49*x||z<.2&&y<-.52)paint=TMark;
                if(y>.79&&z>-.44)paint=TRed;
                r=3.53;ey=.86;spread=.62;rim=TFur;
                break;
            case CardTide.Kingfisher:
                if(y<-.38&&z>-.2)paint=TBib;
                if(y<-.27&&y>-.66&&z>.47)paint=TBib;
                if(y<-.13&&z>.03&&x>.71)paint=TWhite;
                if(y<.15&&y>-.27&&z>.08)paint=TMark;
                if(y>.37&&Ellipse(Ease.Fraction(x*3.7+z*.62)-.47,Ease.Fraction(z*3.91)-.46,.22,.23)<1)paint=TSky;
                r=4.49;spread=.62;ey=.38;rim=TFoam;
                break;
            case CardTide.Puffin:
                if(z>.07&&Ellipse(x-.47,y+.09,.51,.76)<1||z>.58&&y<-.18)paint=TBib;
                if(z>.21&&x>.41&&x<.74&&y<.43&&y>-.23&&Math.Abs(x-.56)<.21-.29*Math.Abs(y-.01))paint=TDark;
                r=4.36;spread=.606;ey=1.69;rim=TDark;
                break;
        }
        return TideEyes(v,spread,ey,r,paint,rim);
    }
    int TideBirdBib(V v){
        double y=v.y/tideRibs.y,z=v.z/tideRibs.z;
        switch(tide){
            case CardTide.Hummer:return z>.16?y>.45?TMark:TBib:TFur;
            case CardTide.Swallow:return z>.19&&y<.44?TBib:TFur;
            case CardTide.Eagle:return y>.58?TBib:TFur;
            case CardTide.Kingfisher:return z>.17?TBib:TFur;
            case CardTide.Toucan:return z>.52&&y>.33?TBib:y<-.45&&z>.04?TMark:TFur;
            case CardTide.Puffin:return z>.21?TBib:TFur;
            case CardTide.Dove:
                if(y>.42&&y<.73&&z<.66&&v.x*v.x>56)return y>.573?TMark:TViolet;
                return TBib;
            case CardTide.Flamingo:return z>.59&&y<.23?TBib:TFur;
            default:return TFur;
        }
    }
}
#endif
