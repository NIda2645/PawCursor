using System;

internal sealed partial class Cat
{
    int MarineInk(V q,int id,double light)
    {
        // A bubble may be carried by a companion with its own fur palette.
        // Its reflected light must not be recoloured as a patch of fur.
        if(id==MBubbleShine)return RGB(0xfffdf3);
        bool bell=animal.Guest==GroveKind.Jellyfish;
        bool seal=animal.Guest==GroveKind.Seal;
        bool octo=animal.Guest==GroveKind.Octopus;
        bool shark=animal.Guest==GroveKind.Shark;
        if(id==MBubble){
            V n=(q-bubbleCenter)*(1/Math.Max(.015,bubbleSize));
            double edge=Ease.Limit(1-n.z);
            int water=Blend(RGB(0x47c5e9),RGB(0xa3f8f4),Ease.Limit(.44+.56*n.y));
            water=Blend(water,RGB(0xeafeff),.92*edge*edge);
            return Blend(water,RGB(0xffdfed),.74*Ease.Pulse(n.y,-.57,.22)*Ease.Ramp(n.x,-.29,.47));
        }
        if(id==MArc)return Velvet(Blend(footPaint,overlayPaint,.82),light);
        if(id==MTip)return Velvet(tipPaint,light);
        if(id==MGlow){
            double pulse=Ease.Limit(.12+.56*p.gesture+.44*p.cradle.y);
            return Blend(tipPaint,bellyPaint,pulse);
        }
        bool cap=id==MHead||id==MBell;
        V v=cap?face.Inverse(q-head):body.Inverse(q-chest);
        double x=v.x,y=v.y,z=v.z,ax=Math.Abs(x);
        int c=id==MFin?footPaint:fur;
        double spot=1;
        if(id==MFin){
            if(octo && look.Variety==1){
                double dx=Ease.Fraction((x+.32*y)/13.76)-.5;
                double dy=Ease.Fraction((y-.46*z)/12.71)-.5;
                double ring=Math.Abs(dx*dx+dy*dy-.042);
                c=Blend(c,patternPaint,.93*Ease.Ramp(ring,.029,.012));
            }else if(octo && look.Variety==2){
                double band=Math.Abs(Ease.Fraction((y-.19*z+.16*ax)/7.66)-.5);
                c=Blend(c,bellyPaint,Ease.Ramp(band,.19,.13));
            }
            if(!bell || look.Variety!=2)return Velvet(c,light);
            return Velvet(Blend(c,patternPaint,.56*Ease.Pulse(Ease.Fraction(y/8),.5,.22)),light);
        }
        if(!bell)c=Blend(c,bellyPaint,Ease.Ramp(y,cap?-3:-1.2,cap?-6.45:-6.9));
        if(bell || octo){
            if(bell)c=Blend(c,bellyPaint,Ease.Ramp(y,-1.2,-9.1));
            if(bell && look.Variety==1){
                double a=Ellipse(ax-4.52,Math.Abs(y-10.82)-3.39,4.68,3.44);
                spot=Ease.Ramp(Math.Abs(a-.75),.53,.28)*Ease.Ramp(z,-1,4);
            }else if(bell && look.Variety==2){
                double stripes=Math.Abs(Ease.Fraction((x+.05*z)/8.1)-.5);
                spot=Ease.Ramp(stripes,.185,.072)*Ease.Ramp(y,2,9);
            }else if(octo&&look.Variety==1){
                double side=Ellipse(ax-15.1,y-8.46+.15*z,3.47,3.14);
                double nape=Ellipse(x+.12*y,y-9.76+.24*z,3.75,3.61);
                spot=Ease.Ramp(Math.Abs(side-.72),.56,.21)*Ease.Ramp(y,5.9,8.61);
                spot=Math.Max(spot,Ease.Ramp(Math.Abs(nape-.72),.54,.19)*Ease.Ramp(z,-2,-7));
                if(ax>13.8){
                    double flank=Ellipse(z+2.9,y-1.47,3.58,3.22);
                    spot=Math.Max(spot,Ease.Ramp(Math.Abs(flank-.71),.56,.24));
                }
            }else if(octo && look.Variety==2){
                double wave=Math.Abs(Ease.Fraction((y+.27*x+.16*z)/8.35)-.5);
                spot=Ease.Ramp(wave,.195,.084)*Ease.Ramp(y,2.5,8);
            }else{
                double radius=Ellipse(ax-5.73,y-11.46,3.44,3.63);
                radius=Math.Min(radius,Ellipse(ax-14.61,y-8.55,3.19,3.18));
                // The side of the mantle curves away from the face. Measure
                // this spot across the flank, not through both arms below it.
                if(ax>13.1)radius=Math.Min(radius,Ellipse(z+1.74,y-6.42,3.34,3.41));
                spot=Ease.Ramp(radius,1.16,.52);
            }
        }else if(look.Variety==1&&shark){
            double phase=Math.Abs(Ease.Fraction((z+.28*y+.017*x*x)/8.86)-.5);
            spot=Ease.Ramp(phase,.19,.066)*Ease.Ramp(y,-3,7);
        }else if(look.Variety==2&&seal){
            double harp=Ellipse(ax-13.9,Math.Abs(z)-5.6,5.43,14.88);
            double mask=Ellipse(x,y+1.33,15.4,12.43);
            spot=cap?Ease.Ramp(mask,1.29,.78)*Ease.Ramp(z,1,7):
                Ease.Ramp(harp,1.24,.59)*Ease.Ramp(y,-5,0);
        }else{
            bool whale=shark&&look.Variety==2;
            double r=seal&&look.Variety==1?10.73:whale?7.55:14.56;
            spot=0;
            if(y>(cap?4:-.4)){
                // An equal-area cap joins a cylindrical flank. A single
                // planar grid would stretch each spot into a slash on turns.
                double scale=cap?Math.Sqrt(2*marineHeight/(marineHeight+y)):1;
                double u=cap?(x+.13*z)*scale:z;
                double row=(cap?(z-.13*x)*scale:Math.Atan2(x,y)*15.16)/r;
                if(cap && look.Variety==0)row+=seal?.23:.11;
                double dx=Ease.Fraction(u/r+.5*Math.Floor(row))-.5;
                double dy=Ease.Fraction(row)-.5;
                spot=Ease.Ramp(dx*dx+dy*dy,whale?.056:.061,.019)*Ease.Ramp(y,cap?4:-.4,cap?8:4.8);
            }
        }
        c=Blend(c,patternPaint,spot);
        if(look.Print!=PrintType.Natural){
            double ink;
            switch(look.Print){
                case PrintType.Ring:{
                    // The caudal band follows the peduncle. A jellyfish or
                    // octopus carries the marking on the free ends instead.
                    double t=(q-hips).Dot(bodyFwd);
                    ink=bell||octo||cap?0:Ease.Pulse(t+.18*y,-6.3,5.12)*.81;
                    break;
                }
                case PrintType.Saddle:ink=Ease.Ramp(-z+y*.37,2.46,6.11);break;
                case PrintType.Freckles:ink=Ease.Ramp(Math.Min(Ellipse(ax-4.41,y-6.61,1.92,1.78),Ellipse(ax-9.7,y-10.4,2,2)),1.11,.59);break;
                default:ink=Ease.Ramp(Ellipse(x+12.62,y-8.8,8.3,6.45),1.21,.77);break;
            }
            c=Blend(c,overlayPaint,ink);
        }
        if(bell)c=Blend(c,bellyPaint,.35*Ease.Limit(p.gesture)*Ease.Ramp(y,5,-9));
        return Velvet(c,light);
    }
}
