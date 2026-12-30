#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Rare coats catch a broad, soft highlight. The hair pattern stays anchored
    // to the body. In reduced-motion mode both lighting inputs are constant.
    int PeltSheen(int c,double x,double h,double z) {
        int n=CoatStyle;
        if(n!=1 && n!=13 && n!=14 && n<21)return c;
        double plane=h+.24*x-.29*z;
        double sweep=Ease.Pulse(plane,6.2+4.7*skinDrift,10.8);
        double amount=n==1||n==13?.155:.108;
        return Blend(c,cardDye.Glint,amount*sweep*(.57+.43*skinPulse));
    }
    int CheekLight(int c,double x,double y,double z) {
        int n=CoatStyle;
        if(n!=1 && n!=13 && n!=14 && n<21)return c;
        double l=Ease.Pulse(y+.18*z-.27*x,11.4+3.25*skinDrift,10.3);
        return Blend(c,cardDye.Glint,(n==1||n==13?.11:.063)*l*(.64+.36*skinPulse));
    }
}
#endif
