#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    int SkinFace(double x,double y,double z){
        if(!SoftCoat)return NaturalFace(x,y,z);
        int c=SoftCoatFace(x,y,z);
        return CheekLight(coatHost==CoatHost.Cat?c:HostFace(c,x,y,z),x,y,z);
    }
    // Shape families are independent of palette. Keep value changes on the
    // cheeks, nose and crown, away from the eyes and mouth.
    int FamilyFace(double x,double y,double z){
        int n=CoatStyle;
        var k=cardDye;
        double a=Math.Abs(x),front=Ease.Ramp(z,-4,9),hi=y+.14*z;
        double rim=CoatEdge(x+.44*z,y);
        double lower=y-.018*a*a+.71*rim;
        double jaw=Ease.Ramp(lower,-3.9,-7.04)*front;
        int c=Blend(k.Base,k.Accent,.41*Ease.Ramp(hi,-5,15));
        switch(n){
            case 1:case 13:{
                c=Blend(k.Base,k.Detail,Ease.Ramp(y+.24*z,-1.6,17.2));
                c=Blend(c,k.Accent,.71*Ease.Ramp(a,9,18)*Ease.Ramp(y,10,-5));
                if(n==1){
                    // A small, tapered pale chin joins the throat locket.
                    double tuft=Ease.Ramp(y+.096*x*x+.58*rim,-8.7,-12.1)*Ease.Ramp(z,-3,4);
                    return Blend(c,k.Bib,Math.Max(.086*jaw,.74*tuft));
                }
                double silver=Ease.Ramp(a,10.7,16.6)*Ease.Pulse(y+.32*z+.43*rim,2.7,3.8);
                return Blend(c,k.Bib,Math.Max(.31*jaw,.68*silver));
            }
            case 2:case 3:case 20:{
                bool van=n==3,slate=n==20;
                double ear=Ellipse(x+(slate?-12.42:12.1),y-11.1+.11*z,van?8.7:12.5,van?6.93:16.87);
                double wing=Ellipse(x-(slate?-13.55:13.72),y-(slate?2.88:12.1),van?6.21:10.23,van?8.72:12.47);
                double rear=Ellipse(z+12,y-9.57-.18*x,8.75,9.83);
                double mark=Ease.Ramp(Math.Min(ear,wing)+.131*rim,1.22,.83);
                if(!van)mark=Math.Max(mark,Ease.Ramp(rear+.083*rim,1.26,.72));
                c=Blend(k.Base,Blend(k.Detail,k.Accent,.24+.43*Ease.Ramp(y,6,-7)),mark);
                return Blend(c,k.Bib,jaw);
            }
            case 4:case 10:case 17:case 21:case 23:case 24:{
                double f=n==23?.67:n==4?.72:.9;
                double brow=SoftTab(a,y,z)*(n==23?.43:1);
                double line=y+.28*z+.33*(a-15)+.39*rim;
                double cheek=Ease.Ramp(a,11.4,15.4)*Math.Max(Ease.Pulse(line,3.27,2.12),.76*Ease.Pulse(line,-1.43,1.92));
                double temple=Ease.Ramp(z,-3,4)*Ease.Ramp(y,3,9)*Ease.Pulse(a+.19*y,13.55,2.71);
                c=Blend(c,k.Detail,f*Math.Max(temple,Math.Max(cheek,brow)));
                if(n==21){
                    double blaze=Ease.Ramp(Math.Abs(x+.19*y-1)+.42*y+.37*rim,4.85,2.16);
                    jaw=Math.Max(front*blaze,front*Ease.Ramp(lower,-1.05,-3.31));
                }
                return Blend(c,k.Bib,jaw);
            }
            case 5:case 9:case 11:case 25:{
                bool dark=n==25,russet=n==11;
                double grad=Ease.Ramp(hi+rim,-2.65,17.26);
                c=Blend(k.Base,k.Detail,grad*(dark?.83:russet?.53:.42));
                c=Blend(c,k.Bib,Ease.Ramp(lower,6,-8)*(dark?.73:.69)*front);
                c=Blend(c,k.Detail,(dark?.58:russet?.49:n==9?.48:.3)*SoftTab(a,y,z));
                if(a>10)c=Blend(c,k.Detail,(russet?.7:n==9?.65:.35)*Ease.Ramp(a,10,16)*Ease.Pulse(y+.31*z,2.3,2.38));
                if(n==9){
                    double brow=Ease.Pulse(y-.23*(a-9)+.24*rim,6.93,2.3)*Ease.Window(a,3.2,6.93,12.14,16.3);
                    c=Blend(c,k.Bib,.96*front*brow);
                }
                return Blend(c,k.Bib,jaw*.69);
            }
            case 7:case 22:case 26:{
                c=TortieFur(x+.32*z,y-.31*z,true);
                if(n==22){
                    double blaze=Ease.Ramp(Math.Abs(x+.17*y+.61*rim)+.74*y,4.77,2.55);
                    jaw=Math.Max(front*blaze,front*Ease.Ramp(lower,-1.79,-4.2));
                }else{
                    double offset=n==26?x+.64*y+1.78:x-.25*y-1.22;
                    double split=Ease.Ramp(Math.Abs(offset-.71*rim),n==26?4.45:3.26,1.32);
                    c=Blend(c,k.Glint,.71*front*split*Ease.Ramp(y,-8,2));
                    jaw*=.41;
                }
                return Blend(c,k.Bib,jaw);
            }
            case 8:{
                c=Blend(k.Base,k.Detail,Ease.Ramp(y,-3,16));
                double s=Ease.Ramp(Math.Abs(x+.26*y+.41*rim+2.36)+.56*y,4.16,2.1);
                return Blend(c,k.Bib,front*Math.Max(s,Ease.Ramp(lower+.11*x,-1.75,-4.31)));
            }
            case 14:case 19:{
                double cheek=Ellipse(a-9.01,y-1.23,8.41,9.42);
                double mask=Math.Min(cheek,Ellipse(x,y+1.9,12.45,13.88));
                c=Blend(k.Base,k.Accent,.33*Ease.Ramp(y,1,15));
                c=Blend(c,k.Accent,front*Ease.Ramp(mask,2.42,.62));
                c=Blend(c,k.Detail,front*Ease.Ramp(mask,1.21,.18)*(n==14?.64:.84));
                if(n==14){
                    double cheekLine=Ease.Ramp(a,11,15)*Ease.Pulse(y+.36*z,1,2.77);
                    c=Blend(c,k.Detail,.84*Math.Max(SoftTab(a,y,z),cheekLine));
                }
                return Blend(c,k.Bib,.37*jaw);
            }
        }
        return c;
    }
}
#endif
