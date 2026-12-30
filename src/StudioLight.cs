#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // A desktop pet needs a conspicuous rim against unknown applications.
    // On the controlled, warm background the same switch adds a one-pixel
    // keyline. Never change the desktop's global setting during a frame.
    internal bool OnPlinth;
    static unsafe double StudioSlope(byte* ids,float* depth,int i,float z){
        byte n=ids[i];
        return (n==Trunk||n>=Leg&&n<Tail)&&Math.Abs(depth[i]-z)<8.9f?depth[i]:z;
    }
    unsafe int StudioTint(double x,double y,float z,byte id,byte* bp,float* dp,int gap,int jump){
        // The normal is read from the same visible surface as the pigment.
        // A broader normal just around the shoulders joins the two forelegs
        // without blending the coat's markings across the silhouette.
        double fac=.5*samples/gap;
        double dx=((bp[-gap]!=0?dp[-gap]:z)-(bp[gap]!=0?dp[gap]:z))*fac;
        double dy=((bp[-jump]!=0?dp[-jump]:z)-(bp[jump]!=0?dp[jump]:z))*fac;
        double shine=(-.39*dx-.50*dy+.825)/Math.Sqrt(1+dx*dx+dy*dy)-.52;
        bool bodyPart=id==Trunk||id>=Leg&&id<Tip;
        double high=y*Axes.Camera.up.y+z*Axes.Camera.up.z;
        int a=radius,b=a*w;
        if(bodyPart&&animal==null&&myth==0&&home==0&&tide==0){
            double sx=(StudioSlope(bp,dp,-a,z)-StudioSlope(bp,dp,a,z))*.5*samples/a;
            double sy=(StudioSlope(bp,dp,-b,z)-StudioSlope(bp,dp,b,z))*.5*samples/a;
            double broad=(-.39*sx-.50*sy+.825)/Math.Sqrt(1+sx*sx+sy*sy)-.52;
            double cap=Ease.Limit(1-Math.Abs((high-20)/27));
            double bowl=Ease.Bound(.16-.011*x+(high-24)*.009,-.41,.31);
            shine+=(.62*broad+.38*bowl-shine)*(.35+.56*cap);
            dx+=(sx-dx)*.84;dy+=(sy-dy)*.84;
        }
        if(id<84){
            if(high<5)shine-=.28*Ease.Ramp(high,5,-.3);
            double contact=0;
            if(bp[-a]!=0)contact+=Ease.Bound((dp[-a]-z-2)*.06,0,.56);
            if(bp[a]!=0)contact+=Ease.Bound((dp[a]-z-2)*.06,0,.58);
            if(bp[-b]!=0)contact+=Ease.Bound((dp[-b]-z-1)*.063,0,.93);
            if(bp[b]!=0)contact+=Ease.Bound((dp[b]-z-3)*.066,0,.37);
            shine=shine*1.09-.19*contact;
        }
        int color=Pigment(x,y,z,id,shine);
        if(id<84){
            if(coat==0&&cardDye==null&&animal==null&&myth==0&&home==0&&tide==0&&
              ((color>>16)&255)<65&&(color&255)<96){
                double n=1/Math.Sqrt(1+dx*dx+dy*dy);
                double wash=Ease.Limit(.42-x*.015+(high-20)*.004);
                double light=(1-n)*(.2+.72*Ease.Ramp(-dx*n,-.6,.9))*(bodyPart?.28:1);
                color=Blend(color,0x746c99,wash*(id==Skull?.031:id>=Tail?.038:.055));
                color=Blend(color,0xab9caf,Math.Min(.24*light,.19));
                color=shine>0?Blend(color,0x5e5876,shine*.33):Blend(color,0x070511,-shine*.34);
            }else if((color&255)>160&&((color>>16)&255)>180&&shine<0){
                color=Blend(color,0xa48b9c,Math.Min(.14,-shine*.18));
            }
        }
        if(BodyOutline&&(bp[-1]==0||bp[1]==0||bp[-w]==0||bp[w]==0))
            color=Blend(color,border,coat==0&&cardDye==null&&animal==null?.095:.51);
        return color;
    }
}
#endif
