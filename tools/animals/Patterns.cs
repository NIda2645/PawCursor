using System;

internal sealed partial class Cat
{
    void NativeColours(){
        if(coatPattern!=null){
            fur=look.Colour(coat,0);stripe=patternPaint;
            seam=RGB(coatPattern.Seam);border=RGB(coatPattern.Border);
            shadeLo=RGB(coatPattern.Shadow);shadeHi=RGB(coatPattern.Light);
        }
        if(look[0]!=0){
            fur=look[0];
            seam=Blend(fur,RGB(0x342036),.65);
            border=seam;
            shadeLo=Blend(fur,RGB(0x241c37),.69);
            shadeHi=Blend(fur,RGB(0xfffbef),.86);
        }
        if(look[1]!=0)muzzle=bellyPaint;
        if(look[2]!=0){
            if(look.IsLining(coat))peach=patternPaint;
            else stripe=patternPaint;
        }
        if(look[3]!=0){iris=look[3];if(coat==0)lid=iris;}
        if(look[5]!=0&&coat==3)apricot=tipPaint;
#if PAW_CARD_LAB
        SetSkinInk();
#endif
    }
    int AccessoryColour(int id,double shade){
        int col;
        switch(id){
            case ButtonFoot:col=footPaint;break;
            case NosePink:col=Blend(peach,seam,.24);break;
            case HatCloth:col=hatPaint;break;
            case HatDark:col=Blend(hatPaint,RGB(0x3b213e),.27);break;
            case HatTrim:col=Blend(hatPaint,RGB(0xfff8da),.59);break;
            case HatLight:col=RGB(0xfff3b8);break;
            case Trim:col=Blend(neckPaint,RGB(0xfff4dc),.59);break;
            case NeckDark:col=Blend(neckPaint,RGB(0x341e34),.42);break;
            case Charm:col=RGB(0xffc341);break;
            default:col=neckPaint;break;
        }
        return Blend(col,shade>0?RGB(0xfff8eb):RGB(0x24162f),Math.Abs(shade)*.23);
    }
    static double Ellipse(double x,double y,double rx,double ry){
        return (x*x)/(rx*rx)+(y*y)/(ry*ry);
    }
    // Skull-local coordinates keep the M, cheek bars and whisker pads fixed to the face.
    int CoatMask(double x,double y,double z)
    {
        double point=Ease.Ramp(z,0,12);
        double a=x-8, b=y-1;
        double mask=Ease.Ramp(a*a*.006+b*b*.008,1.9,.20);
        int col=Blend(fur,RGB(coatPattern.Mask),point*mask);
        if(z<0)return col;
        double bridge=Ease.Ramp(x,4,1)*Ease.Window(y,-6,-3,3,7);
        col=Blend(col,RGB(coatPattern.Bridge),bridge);
        double pad=(x-3.4)*(x-3.4)+(y+7)*(y+7)*1.35;
        col=Blend(col,RGB(coatPattern.Pad),Ease.Ramp(pad,45,15)*point);
        return Blend(col,overlayPaint,coatPattern.FaceInk(x,y)*Ease.Ramp(z,0,4));
    }

    int PrintedFace(double x,double y,double z,int c){
        if(originalSkin)return c;
        double ax=Math.Abs(x);
        if(animal==null&&coat!=RedPanda&&look[1]!=0){
            double chin=Ease.Ramp(y-.017*x*x,-1.8,-5.7)*Ease.Ramp(ax,17.6,13.7);
            c=Blend(c,bellyPaint,chin*Ease.Ramp(z,-1,7));
        }
        if(tintBlush&&look.Print!=PrintType.Cheeks&&z>3&&y<0&&ax>7&&ax<18)
            foreach(Patch mark in animal.Marks)if(mark.pigment==4&&mark.Includes(ax,y))return patternPaint;
        if(look.Print==PrintType.Natural)return c;
        if(look.Print==PrintType.WhiteHeart){
            if(coat==WhiteCat && z>0 && y>0 && ax<7.6){
                double u=ax*(1/7.6);
                double v=(.75*z-.661*y)*1.25;
                if(v>=-1.8-5.9*Math.Sqrt(4*u*(1-u)) && v<=9.2-11*u*Math.Sqrt(u))return overlayPaint;
            }
            return c;
        }
        if(look.Print==PrintType.Cap){
            // Follow the dome of the skull right round to the nape.
            double hair=6.4+.014*ax*ax-7.7*Ease.Ramp(z,10,-12)-1.7*Ease.Pulse(ax,9,6);
            if(echoPrint)hair-=2.8+.12*x;
            return Blend(c,overlayPaint,Ease.Ramp(y,hair-1.7,hair+1.4));
        }
        if(look.Print==PrintType.Splash){
            double u=echoPrint?-x:x;
            double a=Ellipse(u-10.5+.22*y,y-6.8-.18*u,10.37,12.14);
            double b=Ellipse(u+15.4-.21*y,y+3.65,4.7,3.78);
            double edge=Math.Min(a,b)+.069*Math.Sin(y*1.26+u*.44);
            return Blend(c,overlayPaint,Ease.Ramp(edge,1.29,.74)*Ease.Ramp(z,-5,3.5));
        }
        if(look.Print==PrintType.Saddle){
            double nape=Ease.Ramp(z,4,-13)*Ease.Ramp(y,-3,13);
            return Blend(c,overlayPaint,nape*(echoPrint?.67:.38));
        }
        if(z<.1)return c;
#if PAW_CARD_LAB
        if(look.Mark!=0 && (look.Print==PrintType.Freckles||look.Print==PrintType.Blaze)){
            x+=(look.Mark%9-4)*.22;ax=Math.Abs(x);
            y+=((look.Mark/9)%7-3)*.18;
        }
#endif
        double front=Ease.Ramp(z,.1,7);
        switch(look.Print){
            case PrintType.Blaze:{
                double bridge=Ease.Ramp(ax+.17*Math.Sin(y*1.6)+.13*y,3.61,1.03)*Ease.Ramp(y,12.54,6);
                double chin=Ease.Ramp(Ellipse(ax,y+7.2,8.5,5.74),1.44,.71);
                if(animal!=null&&animal.Guest==GroveKind.Capybara)chin=0;
                int pale=look[8]!=0?overlayPaint:Blend(bellyPaint,RGB(0xfffcf2),.81);
                int under=Blend(c,Blend(fur,RGB(0xa78668),.27),.39*Ease.Ramp(ax,1.8,6.15)*Ease.Window(y,-5,-1,9,13)*front);
                return Blend(under,pale,Math.Max(bridge,chin)*front);
            }
            case PrintType.Domino:{
                double ridge=y+.48*(ax-12.1)-.77*Math.Sin(.56*x+.38*y);
                double lobe=Ellipse(ax-12.61,ridge-(x>0?4.43:1.9),x>0?10.54:9.71,x>0?12.44:8.94);
                double mask=Ease.Ramp(lobe,1.47,.74);
                double bridge=Ease.Ramp(Math.Abs(y-3.74-.27*x),6.41,2.23)*Ease.Ramp(ax,13,3);
                return Blend(c,overlayPaint,.84*Math.Max(mask,.55*bridge)*front);
            }
            case PrintType.Freckles:{
                double u=echoPrint?ax+.97:ax, v=echoPrint?y-.95:y;
                double f=Math.Min(Ellipse(u-10.3,v+5.26,1.38,1.14),Ellipse(u-14.18,v+3.72,1.15,1.21));
                f=Math.Min(f,Ellipse(u-13.41,v+7,1.06,1.1));
                if(echoPrint)f=Math.Min(f,Ellipse(u-7.57,v+6.72,1.2,.92));
                return Blend(c,overlayPaint,Ease.Ramp(f,1.52,.5)*front);
            }
            case PrintType.Cheeks:{
                double d=Ellipse(ax-(echoPrint?12.3:13.46),y+(echoPrint?5.82:4.76)-.1*(ax-13),echoPrint?5.97:4.67,echoPrint?3.42:2.74);
                return Blend(c,overlayPaint,Ease.Ramp(d,1.84,.16)*front*(echoPrint?.91:.75));
            }
            case PrintType.Bib:{
                double mask=Ellipse(ax-7.8,y+.94+.15*ax,9.3,10.55);
                double chin=Ellipse(x,y+7,16.8,9.8);
                return Blend(c,look[8]!=0?overlayPaint:bellyPaint,Ease.Ramp(Math.Min(mask,chin),echoPrint?1.51:1.25,.77)*front);
            }
        }
        return c;
    }
    int PrintedBody(V q,int c){
        if(Ham!=null)return c;
        if(originalSkin)return c;
        V rel=q-hips;
        double t=rel.Dot(bodyFwd)*invLen,top=rel.Dot(brow),x=rel.Dot(bodyAcr);
        if(look.Print==PrintType.Ring&&animal!=null){
            switch(animal.Guest){
                case GroveKind.Koala:case GroveKind.Capybara:case GroveKind.Deer:case GroveKind.Panda:
                case GroveKind.Pig:case GroveKind.Sheep:case GroveKind.Sloth:case GroveKind.Alpaca:return RumpInk(rel,c);
            }
        }
        if(Bird){
            V b=body.Inverse(q-V.Mix(hips,chest,.42));
            if(look.Print==PrintType.Bib){
                double u=b.y+(echoPrint?-3:.4);
                double d=Ellipse(b.x,u-3.6,12.78+u*.123,16.87);
                double front=Ease.Ramp(b.z,.6,6.71);
                int edge=Blend(fur,bellyPaint,.31);
                int down=look[8]!=0?overlayPaint:Blend(bellyPaint,RGB(0xfff9ec),echoPrint?.89:.72);
                double white=Ease.Ramp(d,1.17,.85);
                int bib=Blend(edge,down,white);
                return Blend(c,bib,front*Ease.Ramp(u,-16.6,-5.3));
            }
            return c;
        }
        if(animal==null&&coat==Cameo&&(look[0]!=0||look[2]!=0))c=Blend(fur,patternPaint,Ease.Ramp(top,-3,14));
        if(coat!=RedPanda&&(look[1]!=0||look.Print==PrintType.Blaze)){
            double width=10.9+2.78*Ease.Ramp(t,.45,1);
            double bib=Ease.Ramp(top,-3.4,-11.8)*Ease.Ramp(Ellipse(t-.88,x,.59,width),1.39,.63);
            c=Blend(c,bellyPaint,bib);
        }
#if PAW_CARD_LAB
        if(look.Mark!=0 && look.Print==PrintType.Splash)t+=(look.Mark%13-6)*.023;
#endif
        if(look.Print==PrintType.Splash){
            if(echoPrint)x=-x;
            double a=Ellipse(t-.24+.003*x,top-7.66,.38,12.95)+.053*Math.Sin(39*t+.74*x);
            double b=Ellipse(t-.86-.007*x,top-6.59,.27,11.53);
            return Blend(c,overlayPaint,Math.Max(Ease.Ramp(a,1.31,.75)*Ease.Ramp(x,9,2),
                Ease.Ramp(b,1.34,.7)*Ease.Ramp(x,-2,4)));
        }
        if(look.Print==PrintType.Saddle){
            double h=2.8+13.41*(t-.34)*(t-.34)+.71*Math.Sin(9*t+.13*x)-(echoPrint?4.1:0);
            int back=look[8]==0?Blend(overlayPaint,RGB(0x513a32),.24):overlayPaint;
            return Blend(c,back,Ease.Ramp(top,h-3.7,h+3.6)*(echoPrint?.94:.74));
        }
        return c;
    }
    int SockColour(V q,int leg,int c){
        bool socks=look.Print==PrintType.Socks;
        double r=socks?(echoPrint?12.35:9.28):animal==null?9.2:Math.Max(8.7,animal.Socks);
        if(socks)r+=((leg&1)==0?.85:-.66)+(leg<2?0:-1.42);
#if PAW_CARD_LAB
        if(look.Mark!=0&&socks)r+=((look.Mark*(leg+3))%9-4)*.34;
#endif
        int color=look[4]!=0?footPaint:socks?overlayPaint:bellyPaint;
        V v=q-paws[leg];
        double d=v.Squared;
        double tilt=v.Dot(body.side)*((leg&1)==0?.27:-.24);
        r+=tilt;
        return Blend(color,c,Ease.Ramp(d,(r-1.21)*(r-1.21),(r+2.7)*(r+2.7)));
    }
    int PrintedTail(V q,int j,double shade){
        V delta=tail[Math.Min(j+1,Segments)]-tail[Math.Max(j-1,0)];
        double dist=(q-tail[j]).Dot(delta)/Math.Max(delta.Squared,1);
        double t=Ease.Limit((j+(j>0&&j<Segments?2:1)*dist)/Segments);
        int first=coat==RedPanda?fur:animal!=null?fur:Plume?fur:tailBase[j];
        double bands=look.Print==PrintType.Ring?(echoPrint?5.55:3.71):coat==RedPanda?4.4:animal==null?0:animal.Bands;
        if(bands>0){
            double bend=look.Print==PrintType.Ring?.062*Math.Sin(t*14):0;
            double ring=Ease.Ramp(Math.Abs(Ease.Fraction(t*bands+.32+bend)-.5),.288,.162);
            double w=Math.Max(ring,Ease.Ramp(t,.88,.92));
            if(look.Print==PrintType.Ring&&animal!=null&&animal.Guest>=GroveKind.Lion)
                return Velvet(TailTint(first,.89*w),shade);
            // Ring color and tail tip are independent user-controlled channels.
            if(look.Print==PrintType.Ring&&look[8]!=0){
                int band=Blend(first,overlayPaint,ring);
                return Velvet(Blend(band,tipPaint,Ease.Ramp(t,.86,.95)),shade);
            }
            return Velvet(Blend(first,tipPaint,w),shade);
        }
        int end=look.Print==PrintType.Tips&&look[5]==0?overlayPaint:tipPaint;
        return Velvet(Blend(first,end,Ease.Ramp(t,.66,.76)),shade);
    }
}
