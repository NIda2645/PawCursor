#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    int FamilyBody(double x,double h,double t){
        int n=CoatStyle;
        var k=cardDye;
        double z=(t-.46)*30,a=Math.Abs(x);
        double slope=h+.14*x+1.37*Math.Sin(.23*z);
        double bib=Ease.Ramp(slope,-3.3,-10.68)*Ease.Ramp(t,-.21,.36);
        int c=Blend(k.Base,k.Accent,.46*Ease.Ramp(h,-3,15));
        switch(n){
            case 1:{
                c=Blend(k.Base,k.Detail,Ease.Ramp(h,-6,13));
                bib=0;
                break;
            }
            case 13:{
                double nap=Ease.Ramp(h-.32*z,-7.2,14.5);
                c=Blend(k.Base,k.Detail,nap);
                c=Blend(c,k.Accent,.85*Ease.Pulse(h-.19*x+.18*z,4.19,10.2));
                // Silvery guard hair separates along the shoulder, tapering
                // part-way down the ribs. Keep the rest of the flank quiet.
                double shoulder=Ease.Pulse(z+.25*h+1.14*CoatEdge(x,h),7.63,4.85)*Ease.Window(h,-4,4,9,15);
                c=Blend(c,k.Bib,.92*shoulder);
                bib*=.42;break;
            }
            case 2:case 3:case 20:{
                double edge=1.41*CoatEdge(z+.36*x,h+.28*x);
                double first=Ellipse(x+7.72,z-7.64+edge,11.62,10.19)+(h-7.13)*(h-7.13)/217;
                double last=Ellipse(x-8.42,z+8.61+edge,14.72,11.41)+(h-6.31)*(h-6.31)/251;
                double m=n==3?Ellipse(x-6.1,z+11.23+edge,8.46,6.72)+(h-9.67)*(h-9.67)/128:
                    n==20?Math.Min(last,first*1.91):Math.Min(last,first);
                int patch=Blend(k.Detail,k.Accent,.55*Ease.Ramp(z+.27*h,-9,8));
                c=Blend(k.Base,patch,Ease.Ramp(m+.046*edge,1.18,.87));
                break;
            }
            case 4:case 17:case 21:{
                double mark=TabbyStroke(z,h,x,n==17);
                c=Blend(c,k.Detail,mark*(n==21?.62:.89));
                if(n==21)bib=Ease.Ramp(slope-2.72*Math.Sin(.15*z),2.06,-1.62);
                break;
            }
            case 10:case 24:
                c=Blend(c,k.Detail,.87*MarbleStroke(x,h,z));break;
            case 23:{
                double v=.77*h-.66*a;
                double spots=SnowSpots(z+.26*x,v);
                c=Blend(c,k.Detail,spots*Ease.Ramp(h,-4,5));
                c=Blend(c,k.Accent,.61*Ease.Ramp(h,10,14));
                break;
            }
            case 5:case 9:case 11:case 25:{
                double nap=Ease.Ramp(slope,-.6,16);
                c=Blend(k.Base,k.Detail,nap*(n==25?.92:n==11?.67:.53));
                double spine=Ease.Ramp(a,7,1.02)*Ease.Ramp(h,6.1,12.2);
                c=Blend(c,k.Detail,spine*.48);
                c=Blend(c,k.Bib,(1-nap)*.28);
                break;
            }
            case 7:case 22:case 26:{
                double flank=h*.61-a*.59+5;
                c=TortieFur(z+.53*x,flank+.22*x,false);
                if(n==22)bib=Ease.Ramp(slope-1.45*CoatEdge(x,z),-.58,-4.4);
                else bib*=n==7?.21:.48;
                break;
            }
            case 8:{
                c=Blend(k.Base,k.Detail,Ease.Ramp(h,-1,13.35));
                double curve=slope-.37*z+1.3*CoatEdge(x,z);
                bib=Ease.Ramp(curve,-2.36,-5.87);
                break;
            }
            case 14:case 19:{
                c=Blend(k.Base,k.Accent,.46*Ease.Ramp(slope,-5,13)+.25*Ease.Ramp(z,3,-12));
                if(n==14)c=Blend(c,k.Detail,.27*TabbyStroke(z,h,x,false));
                break;
            }
        }
        return Blend(c,k.Bib,bib);
    }
}
#endif
