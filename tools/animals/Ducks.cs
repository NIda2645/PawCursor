using System;

internal sealed partial class Cat
{
    // A single rig serves the two plumages. Native pigment is chosen before
    // a user dye is applied, so a recolour never changes the bill or motion.
    bool Drake { get { return animal.Coat==RGB(0x168670); } }
    readonly V[] duckShoulder=new V[2],duckSpan=new V[2];
    readonly double[] duckReach=new double[2];
    V duckCenter,duckNeck;
    void DuckBody()
    {
        double flight=1-Ease.Limit(p.ground);
        duckCenter=V.Mix(hips,chest,.31);
        duckNeck=(head-chest).Unit(body.up);
        var shell=body.Turn(0,-.09+.07*flight,0);
        Oval(duckCenter,shell,19.9,16.54,24.45,Trunk);
        Oval(chest,body,16.9,15.54,16.72,Trunk);
        Round(V.Mix(chest,head,.41),13.76,Trunk);
        // The rump fans into three overlapping feathers, raised when the
        // bird pivots for a dabble and tucked into the slipstream in flight.
        for(int i=-1;i<=1;i++){
            var feather=body.Turn(.31*i,.49+.18*p.cradle.y-.36*flight,.075*i);
            V root=hips+body.Project(-i*3.69,1.5,-14.3);
            Oval(root-feather.nose*(7.65-1.1*Math.Abs(i)),feather,5.11,4.13,11.78,Trunk);
        }
        for(int i=0;i<2;i++){
            DuckWing(i);
            DuckFoot(i,flight);
        }
    }

    void DuckWing(int i){
        double side=i==0?1:-1,spread=Ease.Limit(p.cradle.z);
        // Build the blade around the shoulder-tip direction. The folded
        // wing rests against the flank and rolls out as it extends.
        V root=V.Mix(chest,hips,.33)+body.Project(14.37*side,1.63,3.1);
        V tip=paws[i]-body.up*2.6;
        V span=(tip-root).Unit(body.nose*(-1));
        double length=Math.Max(4,(tip-root).Length);
        V lateral=body.side*side;
        V down=V.Mix(body.up,body.nose,spread).Reject(span).Unit(lateral.Cross(span).Unit(body.up));
        V thick=down.Cross(span).Unit(lateral);
        duckShoulder[i]=root;duckSpan[i]=span;duckReach[i]=1/length;
        var wing=new Axes(thick,down,span);
        Oval(V.Mix(root,tip,.39)+lateral*1.61,wing,5.64-2.48*spread,8.83,.493*length+3.72,Leg+i);
        for(int j=-1;j<=1;j++){
            double f=3.86+1.15*spread;
            V start=V.Mix(root,tip,.42)+down*(j*f*.68)+lateral*.77;
            V end=tip+down*(j*f*1.11)+span*((spread*4.61+1.21)*(1-.22*j*j));
            V line=(end-start).Unit(span);
            var axis=new Axes(thick,line.Cross(thick).Unit(down),line);
            Oval(V.Mix(start,end,.5),axis,3.71-1.92*spread,3.55,.5*(end-start).Length+1.25,Tip+i);
        }
    }
    void DuckFoot(int i,double flight){
        int n=i+2,side=i==0?1:-1;
        double lift=Ease.Ramp(p.Foot(n).y,0,6);
        double draw=Ease.Ramp(flight,.24,.94);
        V ankle=paws[n]-Axes.Camera.up*1.8;
        V upper=V.Mix(hips,chest,.26)+body.Project(side*8,-5,1.4);
        V hock=V.Mix(upper,ankle,.56)-body.nose*3.14+body.side*side;
        Round(V.Mix(upper,hock,.42),5.16,Trunk);
        for(int j=0;j<5;j++)Round(V.Quad(upper,hock,ankle,.25*j),2.2,Leg+n);
        Axes foot=body.Turn(side*.196,2.83*draw-.254*lift*(1-draw),0);
        V pad=ankle+foot.nose*3.91-foot.up*.62;
        pawCenters[n]=pad;
        Oval(pad,foot,5.39,1.73,6.35,Tip+n);
        // Three splayed toes joined by a thinner, scalloped web.
        for(int j=-1;j<=1;j++){
            Axes toe=foot.Turn(.556*j,0,0);
            V q=ankle+toe.nose*6.86-foot.up*.69;
            Oval(q,toe,1.87,1.81,7.04-.52*j*j,Tip+n);
            if(j!=0){
                Axes web=foot.Turn(.278*j,0,0);
                Oval(ankle+web.nose*7.38-foot.up*1.27,web,2.82,1.08,4.49,Tip+n);
            }
        }
    }
    void DuckFace(){
        V s=Posture.SkullRadii*headSize;
        Oval(head,face,s.x,s.y,s.z,Skull);
        for(int n=-1;n<=1;n+=2)
            Oval(head+face.Project(n*13.35,-4.2,5)*headSize,face,7.78*headSize,7.12*headSize,8.01*headSize,Skull);
        if(look.Hat==HatType.None){
            for(int j=0;j<2;j++){
                var crest=face.Turn(0,-.83-.22*j,.25-.48*j);
                Oval(head+face.Project(1.1-2.6*j,15.76,-3.1)*headSize,crest,2.85,6.68-j*1.06,2.82,Skull);
            }
        }
        // The upper scoop tapers into the face. The jaw opens around the
        // hinge at its base, so it cannot detach when quacking.
        double open=Ease.Limit(p.mouth);
        var lower=face.Turn(0,.34*open,0);
        V pivot=head+face.Project(0,-5.12,13.1)*headSize;
        Oval(pivot+lower.nose*(5.19*headSize),lower,7.62*headSize,1.82*headSize,7.34*headSize,Beak);
        if(open>.04)Oval(pivot+lower.nose*(6.1*headSize)+lower.up*(1.37*headSize),
            lower,5.41*headSize,.74*headSize,5.85*headSize,Tongue);
        Oval(head+face.Project(0,-2.99,18.41)*headSize,face,8.31*headSize,2.09*headSize,7.89*headSize,Beak);
        Oval(head+face.Project(0,-2.86,15.48)*headSize,face,5.18*headSize,3.25*headSize,4.86*headSize,Beak);
    }

    int DuckMask(double x,double y,double z){
        double ax=Math.Abs(x);
        int fill=fur;
        if(Drake){
            fill=Blend(fur,RGB(0x102c42),.31*Ease.Ramp(y,5,15));
            fill=Blend(fill,muzzle,Ease.Ramp(y,-11.32,-13.47));
        }else{
            double chin=Ease.Ramp(y-.021*ax*ax,-5.19,-12.84);
            fill=Blend(fur,muzzle,chin*.87);
        }
        if(z>4&&ax>7&&y<0){
            double ink=Ease.Ramp(Ellipse(ax-13.25,y+5.6,4.34,2.4),1.14,.17);
            fill=Blend(fill,patternPaint,ink*(Drake?.53:.77));
        }
        return fill;
    }
    int DuckTorsoInk(V q){
        V d=body.Inverse(q-duckCenter);
        if(Drake){
            int plumage=Blend(muzzle,RGB(0x667080),.51+.29*Ease.Ramp(d.y,-3,7));
            plumage=Blend(plumage,RGB(0x273141),Ease.Ramp(d.z,-16,-21));
            double bib=Ease.Ramp(d.z+.78*d.y,12.32,14.1);
            int chestnut=Blend(RGB(0xb3613e),RGB(0x803c2a),Ease.Ramp(d.y,-12,8));
            plumage=Blend(plumage,chestnut,bib);
            // Clip the drake's white ring to the moving neck cylinder. A
            // horizontal colour split would also paint raised tail feathers.
            V radius=q-chest;
            double h=radius.Dot(duckNeck);
            double band=Ease.Ramp(radius.Squared-h*h,364,284);
            plumage=Blend(plumage,muzzle,band*Ease.Ramp(h,2.61,3.81));
            return Blend(plumage,fur,band*Ease.Ramp(h,6.13,7.43));
        }
        double warm=Ease.Ramp(d.z*.48-d.y-.018*d.x*d.x,1.47,5.85);
        return Blend(fur,muzzle,warm);
    }
    int DuckLimbInk(int id,V q){
        int i=(id-Leg)&3;
        if(i>=2){
            int tone=look[4]!=0?footPaint:animal.Sole;
            return id<Tip?Blend(tone,seam,.24):Blend(tone,footPaint,.24*Ease.Ramp((q-pawCenters[i]).Squared,15,76));
        }
        double u=(q-duckShoulder[i]).Dot(duckSpan[i])*duckReach[i];
        int baseInk=look[5]!=0?tipPaint:Drake?RGB(0x786353):Blend(tipPaint,RGB(0xff9c22),.31);
        int end=look.Print==PrintType.Tips?overlayPaint:Drake?RGB(0x383a4e):Blend(baseInk,muzzle,.43);
        if(Drake){
            double border=Ease.Window(u,.46,.51,.8,.87);
            baseInk=Blend(baseInk,muzzle,border);
            baseInk=Blend(baseInk,look[5]!=0?tipPaint:RGB(0x3c5da8),Ease.Window(u,.52,.56,.74,.792));
        }
        return Blend(baseInk,end,Ease.Ramp(u,.84,.98));
    }
    int DuckBillInk(V q){
        V d=face.Inverse(q-head)*invHead;
        int tone=Blend(footPaint,seam,.21*Ease.Ramp(d.y,-4.03,-6.2));
        double slit=Ease.Ramp(Math.Abs(d.y+4.4-.0076*d.x*d.x),.64,.27);
        tone=Blend(tone,RGB(0x903c26),slit*.74);
        if(d.y>-2.3&&d.z>16){
            double spot=Ease.Ramp(Ellipse(Math.Abs(d.x)-2.86,d.z-19.54,.825,1.32),1.38,.52);
            tone=Blend(tone,seam,spot*.78);
        }
        return tone;
    }
}
