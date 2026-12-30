using System;

// All details use the same depth buffer as the live wardrobe. The shell,
// crest and folded forelegs each have their own local pattern coordinates.
internal sealed partial class Cat
{
    const int MicroHead=245, MicroAbdomen=246, MicroShell=247, MicroLeg=248,
        MicroWing=249, MicroTongue=250, MicroScale=251, MicroClaw=252;
    V microShell;
    int MicroInk(V q,int id,double light)
    {
        bool crab=animal.Guest==GroveKind.Hermit;
        bool lizard=animal.Guest==GroveKind.Chameleon;
        int form=look.Variety,c=fur;
        double hue=lizard?Ease.Limit(p.gesture):0;
        if(hue>0)c=Blend(c,RGB(0x42cde7),hue*.86);
        if(id==MicroTongue)return Velvet(RGB(0xf96886),light);
        if(id==MicroShell){
            V v=body.Inverse(q-microShell);
            double y=v.y/21.35,z=v.z/22.63;
            double r=Math.Sqrt(y*y+z*z);
            double scroll=Ease.Fraction(r*2.18-Math.Atan2(y,z)/Ease.Tau);
            double ridge=Ease.Ramp(scroll,.7,.89)*Ease.Ramp(scroll,1,.947);
            c=Blend(patternPaint,tipPaint,.19+.66*scroll);
            c=Blend(c,bellyPaint,.87*ridge+.1*Ease.Ramp(r,.72,.12));
            if(form==2 && r>.39 && r<.86)c=Blend(c,bellyPaint,.5*Ease.Pulse(scroll,.52,.13));
            if(look.Print==PrintType.Ring)c=Blend(c,overlayPaint,Ease.Pulse(r,.69,.13));
            return Velvet(c,light);
        }
        V v1=body.Inverse(q-chest);
        double x=Math.Abs(v1.x),y1=v1.y,z1=v1.z;
        if(id==MicroHead){
            V h=face.Inverse(q-head);
            double ax=Math.Abs(h.x);
            c=Blend(c,bellyPaint,Ease.Ramp(h.y+.019*ax*ax,-2.37,-5.13));
            if(form==2 && !crab && !lizard)c=Blend(c,tipPaint,Ease.Ramp(h.y,2,8));
            if(h.z>2 && Ellipse(ax-9.4,h.y+3.4,2.3,1.31)<1)c=Blend(c,RGB(0xff8490),.67);
            if(look.Print==PrintType.Freckles && h.z>2){
                double d=Math.Min(Ellipse(ax-8.35,h.y+3.38,1.48,1.38),Ellipse(ax-12.06,h.y+1.84,1.21,1.51));
                if(d<1)c=overlayPaint;
            }
            if(look.Print==PrintType.Dapple && Ellipse(h.x+5,h.y-5.72,5.2,4.5)<1)c=overlayPaint;
            if(look.Print==PrintType.Saddle)c=Blend(c,overlayPaint,Ease.Ramp(h.y+.013*ax*ax,5.2,6.78));
        }else if(id==MicroLeg||id==MicroClaw){
            if(crab && form==1){
                // The electric blue bands wrap around the walking legs.
                double a=Ease.Fraction((id==MicroLeg?y1-.36*x:z1+.12*x)/8.26);
                int blue=Blend(footPaint,fur,id==MicroClaw?.41:.09);
                c=Blend(blue,patternPaint,Ease.Ramp(Math.Abs(a-.5),.21,.28));
            }
            if(crab && form==2){
                double a=Ease.Fraction((x+.29*z1)/5.96)-.5,b=Ease.Fraction((y1+.28*z1)/5.2)-.5;
                if(a*a+b*b<.043)c=bellyPaint;
            }
            if(!crab && !lizard && form==1)c=Blend(c,patternPaint,.5*Ease.Pulse(Ease.Fraction(y1/6),.5,.26));
        }else if(id==MicroWing){
            double u=Math.Abs(x-5.1)+.21*z1;
            double vein=Math.Abs(Ease.Fraction((z1+x*.84)/7)-.5);
            c=Blend(c,patternPaint,.23+.6*Ease.Ramp(Math.Abs(u),2.4,.53));
            if(form==1)c=Blend(c,bellyPaint,.61*Ease.Ramp(vein,.16,.038));
            if(form==2)c=Blend(c,bellyPaint,Ease.Ramp(z1,-7,-24));
        }else if(id==MicroAbdomen && lizard){
            double ribbon=Math.Abs(Ease.Fraction((z1-.27*y1)/10.95)-.5);
            double high=Ease.Ramp(y1,-6,3);
            if(form==1){
                double gap=Ease.Ramp(Math.Abs(Ease.Fraction(y1/6)-.5),.065,.22);
                c=Blend(c,patternPaint,high*Ease.Ramp(ribbon,.31,.19)*(.59+.41*gap));
            }else if(form==2)c=Blend(c,bellyPaint,high*Ease.Ramp(ribbon,.242,.14));
            else c=Blend(c,patternPaint,.75*high*Ease.Ramp(ribbon,.21,.09));
            c=Blend(c,bellyPaint,Ease.Ramp(y1,-4,-8));
        }
        if(id!=MicroHead && !crab){
            if(look.Print==PrintType.Ring&&id==MicroAbdomen)c=TailTint(c,.87*Ease.Pulse(z1+.18*y1,-7.84,4.73));
            if(look.Print==PrintType.Saddle)c=Blend(c,overlayPaint,Ease.Ramp(y1,-1,5)*Ease.Ramp(z1,2,-5));
        }
        return Velvet(c,light);
    }

    void MicroBody()
    {
        yarnRadius=0;
        bool crab=animal.Guest==GroveKind.Hermit;
        bool lizard=animal.Guest==GroveKind.Chameleon;
        if(crab)HermitBody();
        else if(lizard)ChameleonBody();
        else MantisBody();
        MicroFeatures(crab,lizard);
        // Keep headwear above the crab's stalks instead of burying the
        // brim in the top of the shell.
        V anchor=head;
        if(crab && look.Hat!=HatType.None)head+=face.Project(0,2.01,-1.7);
#if PAW_CARD_LAB
        // Only the hat needs to clear the eye stalks. The collar and the
        // pincer targets must stay on the same anchors as the bare crab.
        GarmentHead();
        head=anchor;
        GarmentNeck();
#else
        Garment();
        head=anchor;
#endif
        if(p.stretch>.06){
            // The crab holds the ball between its pincers. The mantis
            // hooks it with folded forelegs and the chameleon rolls it.
            yarnRadius=(crab?8.85:lizard?9.1:7.84)*Ease.Ramp(p.stretch,.06,.44);
            double y=crab?10.59:lizard?yarnRadius+.25:11.54;
            yarnPos=AboveFloor(Place(new V(0,y,crab?42.4:lizard?43:40)),yarnRadius);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
    }

    void MicroFeatures(bool crab,bool lizard)
    {
        double open=Ease.Limit(p.open*(1-.9*p.happy));
        double depth=crab?12.2:lizard?15.92:11.83;
        if(crab)Oval(head,face,15.8,11.78,depth,MicroHead);
        else if(lizard){
            Oval(head,face,16.7,13.43,depth,MicroHead);
            double crest=(look.Variety==2?10.3:4.2)*(look.Hat==HatType.None?1:.18);
            V top=head+face.Project(0,12+crest,-6);
            for(int j=-2;j<=2;j++){
                V from=head+face.Project(4*j,6,-5);
                Chain(from,from+face.up*5.25,top,5.9,1.36,MicroScale,8);
            }
        }else{
            Oval(head+face.up*2.4,face,16.45,10.29,11.38,MicroHead);
            Oval(head-face.up*3.1,face,11.98,8.42,depth,MicroHead);
        }
        for(int s=-1;s<=1;s+=2){
            V seat=head+face.Project(s*(crab?10.1:13.88),crab?10.37:4.14,crab?7.35:5.76);
            if(crab){
                double retract=Ease.Ramp(p.earR,.31,.76);
                seat+=face.up*(1.9*open-.8*p.earR)-face.Project(2.88*s,5.28,1.6)*retract;
                Line3(head+face.Project(s*8.43,6,6),seat,2.38,MicroLeg);
            }
            if(!lizard){
                V root=head+face.Project(13.7*s,crab?2.1:7.16,crab?5.3:1.4);
                double pulse=.76*Math.Sin(beat*6+s);
                V tip=root+face.Project(s*(crab?8.26:7.71+2*pulse),crab?4.1+pulse:16.87+1.2*pulse,crab?12.2:-4.57);
                V mid=V.Mix(root,tip,.56)+face.up*3.35;
                V prev=root;
                for(int j=1;j<=5;j++){
                    V next=V.Quad(root,mid,tip,j*.2);
                    Line3(prev,next,1.22-.096*j,WTip);prev=next;
                }
                Round(tip,crab?.95:1.43,WTip);
            }
            Axes f=face.Turn(s*(lizard?.47:crab?.165:.327),-.06,0);
            double r=crab?5.71:lizard?7.88:7.19;
            Oval(seat,f,r,r*(lizard?1:1.08),r,crab?WSoft:lizard?MicroScale:WDetail);
            V eye=seat+f.nose*(r*.89);
            if(open<.14){
                for(int j=-4;j<=4;j++){
                    double t=j/4.0;
                    Round(eye+f.Project(3.98*t,.59-.87*t*t,.88-.74*t*t),.64,WBlack);
                }
            }else{
                double dx=.85*Ease.Bound(p.gazeX,-1,1),dy=.63*Ease.Bound(p.gazeY,-1,1);
                if(lizard)dx+=.93*Math.Sin(beat*1.91+2.5*s);
                if(p.dizzy>.01){dx+=Math.Sin(beat*14)*p.dizzy;dy+=Math.Cos(beat*14)*p.dizzy;}
                double size=crab?4.54:5.08;
                Oval(eye,f,size*1.08,size*1.05*open,1.71,WEye);
                V focus=eye+f.Project(dx-.39*s,dy*open,1.26);
                Oval(focus,f,.74*size,.81*size*open,1.05,WBlack);
                if(open>.57){
                    Round(focus+f.Project(-1.08,1.49,.94),1.19,WLight);
                    Round(focus+f.Project(1.16,-1.1,1.02),.53,WLight);
                }
            }
        }
        double width=crab?3.55:lizard?5.8:2.66;
        double h=crab?-.89:lizard?-2.06:-3.12;
        V lips=head+face.Project(0,h,depth-.11);
        if(p.mouth>.26)Oval(lips,face,width*.8,.69+2.1*p.mouth,1,WBlack);
        else for(int j=-6;j<=6;j++){
            double t=j/6.0;
            Round(lips+face.Project(t*width,(.94+.67*p.smile)*t*t,-.36*t*t),.57,WBlack);
        }
        if(lizard){
            double flick=Math.Max(p.earL,.77*Math.Max(p.slapL,p.slapR));
            if(flick>.055){
                V end=AboveFloor(lips+face.Project(-1.3,-1.76,32.4)*flick,2.3);
                Line3(lips,end,1.39,MicroTongue);
                Oval(end,face,2.11,2.28,3.16,MicroTongue);
            }
        }
    }
}
