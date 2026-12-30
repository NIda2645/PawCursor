#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Loft paired mandibles along the bill. The same hinge drives pecking
    // and answering, while the upper hook retains its shape.
    void TideBeak(){
        if(tide>=CardTide.Hummer){TideBill();return;}
        double length,root,depth,drop,bend=0,baseY=-3.32;
        switch(tide){
            case CardTide.Eagle:length=16.5;root=6.9;depth=6.4;drop=1.5;bend=9.1;break;
            case CardTide.Flamingo:length=19.3;root=5.21;depth=4.83;drop=.71;bend=9.35;break;
            case CardTide.Toucan:length=32.71;root=7.35;depth=10.51;drop=1.86;bend=4.5;break;
            case CardTide.Dove:length=9.36;root=4.04;depth=3.24;drop=1.37;break;
            case CardTide.Cockatoo:length=12.61;root=6.43;depth=7.09;drop=1.91;bend=5.29;break;
            case CardTide.Crane:length=23.34;root=3.74;depth=3.35;drop=.72;baseY=-2.41;break;
            case CardTide.Kingfisher:length=24.42;root=4.98;depth=4.24;drop=.56;break;
            default:length=15.56;root=7.34;depth=9.1;drop=1.16;bend=1.19;baseY=-3.57;break;
        }
        double mouth=Ease.Limit(p.mouth+.26*p.call);
        double hinge=tideCrown.z-2.31;
        int count=(int)(length*.66)+6;
        if(p.stretch>.06)TideUnderbill(head+face.Project(0,baseY-drop-bend,hinge+length));
        bool big=tide==CardTide.Toucan||tide==CardTide.Puffin;
        bool hooked=tide==CardTide.Eagle||tide==CardTide.Cockatoo;
        for(int j=0;j<=count;j++){
            double u=j/(double)count;
            double tip=tide==CardTide.Flamingo?Ease.Ramp(u,.34,1):hooked?u*u*u*u*u:u*u*u;
            double z=hinge+u*length;
            double line=baseY-drop*u-bend*tip;
            double taper=big||hooked?Math.Sqrt(Math.Max(.01,1-u*u)):(1-u);
            if(tide==CardTide.Flamingo)taper=1-.44*u-.56*Ease.Ramp(u,.85,1);
            double r=.73+(root-.73)*taper;
            double top=1.02+(depth-1.02)*taper;
            int upper=TBill,lower=TBill;
            if(tide==CardTide.Toucan){
                upper=u>.78?TJet:u>.39?TOrange:u>.11?TGold:TTeal;
                lower=u>.76?TJet:TCoral;
            }
            if(tide==CardTide.Flamingo)upper=lower=u>.46?TJet:u>.2?TRose:TBib;
            if(tide==CardTide.Crane){upper=u>.75?TJet:TBill;lower=TJet;}
            if(tide==CardTide.Kingfisher){upper=TJet;lower=TCoral;}
            if(tide==CardTide.Puffin){
                upper=lower=u<.29?TSteel:u<.43||u>.60&&u<.69?TSun:TBill;
            }
            if(tide==CardTide.Dove&&u<.39)upper=TWhite;
            if(tide==CardTide.Eagle)lower=TOrange;
            double gap=mouth*Ease.Ramp(u,.05,.8)*(big?4.2:3.54);
            double dy=line-.35*gap;
            if(hooked&&u>.76)dy+=1.82*Ease.Ramp(u,.76,1);
            TideOval(head+face.Project(0,line+top*.48+.37*gap,z),face,new V(r,top*.66,1.77),upper);
            if(hooked&&u>.82)continue;
            TideOval(head+face.Project(0,dy-top*.27-.76*gap,z),face,new V(r*.91,top*.34,1.64),lower);
            TideOval(head+face.Project(0,line+.27*gap,z),face,new V(r*1.021,.57,1.53),TDark);
        }
        if(tide==CardTide.Puffin||tide==CardTide.Toucan){
            for(int s=-1;s<=1;s+=2){
                V corner=head+face.Project(s*(root+.41),baseY-1.68,hinge+.7);
                Round(corner,tide==CardTide.Puffin?2.83:1.73,tide==CardTide.Puffin?TSun:TMark);
            }
        }
        if(hooked||tide==CardTide.Toucan){
            for(int s=-1;s<=1;s+=2){
                V dot=head+face.Project(s*root*.87,baseY+depth*.65,hinge+length*.24);
                Oval(dot,face,1.02,.92,1.49,hooked?TDark:TPlum);
            }
        }
    }
}
#endif
