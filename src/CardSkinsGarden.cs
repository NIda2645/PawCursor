#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Preserve the face which identifies a companion. Separating the markings
    // from the dye avoids painting the same cat face on a ferret or a red panda.
    enum CoatHost { Cat, Panda, Raccoon, Hamster, Dog, Fox, Ferret, Rabbit }
    CoatHost coatHost;
    void SetCoatHost(){
        coatHost=CoatHost.Cat;
        if(coat==RedPanda){coatHost=CoatHost.Panda;return;}
        if(animal==null)return;
        if(Ham!=null)coatHost=CoatHost.Hamster;
        else switch(animal.Kind){
            case "shiba":coatHost=CoatHost.Dog;break;
            case "fox":coatHost=CoatHost.Fox;break;
            case "raccoon":coatHost=CoatHost.Raccoon;break;
            case "ferret":case "weasel":coatHost=CoatHost.Ferret;break;
            case "rabbit":case "lop":coatHost=CoatHost.Rabbit;break;
        }
    }
    int HostFace(int c,double x,double y,double z){
        var ink=cardDye;
        double a=Math.Abs(x),front=Ease.Ramp(z,-.88,6.67);
        if(front<=0)return c;
        if(coatHost==CoatHost.Hamster){
            double jowl=Ease.Ramp(y-.024*a*a,-.69,-5.92);
            return Blend(c,ink.Bib,jowl*front*.87);
        }
        if(coatHost==CoatHost.Rabbit)
            return Blend(c,ink.Bib,.83*front*Ease.Ramp(Ellipse(x,y+6,8.02,5.7),1.46,.48));
        int dark=Blend(ink.Detail,0x261f26,.48);
        int cream=Blend(ink.Bib,0xfff2db,.60);
        if(coatHost==CoatHost.Panda){
            double eye=Ellipse(a-10.1,y-.4,6.24,6.49);
            double drop=Ease.Ramp(Math.Abs(a-10.35+.31*y),3.1,1.36)*Ease.Window(y,-12,-8,-1,2);
            double cheek=Ease.Ramp(y-.015*a*a+.55*Math.Sin(.35*a),-.2,-3.93);
            c=Blend(c,cream,front*cheek);
            c=Blend(c,dark,front*Math.Max(Ease.Ramp(eye,1.23,.6),drop));
            double brow=Ellipse(a-10.41,y-9.31+.17*(a-10.4),4.49,2.36);
            return Blend(c,cream,front*Ease.Ramp(brow,1.32,.65));
        }
        if(coatHost==CoatHost.Ferret||coatHost==CoatHost.Raccoon){
            bool raccoon=coatHost==CoatHost.Raccoon;
            double eye=Ellipse(a-9.41,y-.41+.14*(a-9),raccoon?8.94:7.93,raccoon?5.86:4.43);
            double cheek=Ease.Ramp(y-.012*a*a,-.29,-4.96);
            c=Blend(c,cream,front*Math.Max(cheek,.84*Ease.Ramp(eye,2.37,1.25)));
            c=Blend(c,dark,front*Ease.Ramp(eye,1.14,.57));
            return Blend(c,ink.Base,.82*front*Ease.Ramp(a+.36*y,4.14,1.31)*Ease.Ramp(y,-4,5));
        }
        double muzzleEdge=y-.017*a*a+1.1*Math.Cos(a*.43);
        c=Blend(c,cream,front*Ease.Ramp(muzzleEdge,-1.64,-5.35));
        if(coatHost==CoatHost.Dog){
            double brow=Ellipse(a-9.18,y-7.65,3.12,1.91);
            c=Blend(c,cream,.81*front*Ease.Ramp(brow,1.35,.62));
        }
        return c;
    }
    int HostTail(int c,double u){
        var ink=cardDye;
        if(coatHost==CoatHost.Panda || coatHost==CoatHost.Raccoon){
            double v=Ease.Fraction((coatHost==CoatHost.Panda?4.32:5.1)*u+.26);
            int deep=Blend(ink.Detail,0x312628,.26),light=Blend(ink.Base,ink.Bib,.46);
            return Blend(deep,light,Ease.Window(v,.04,.2,.52,.72));
        }
        if(coatHost==CoatHost.Fox || coatHost==CoatHost.Dog)return Blend(c,ink.Bib,Ease.Ramp(u,.72,.91));
        return c;
    }
}
#endif
