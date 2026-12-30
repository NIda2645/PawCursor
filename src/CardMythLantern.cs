#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Run a crease around a curved lantern shell. The hinge follows the
    // next segment, so the rings bend as the little dragon leaves its coil.
    void LanternDrake()
    {
        double t=cubTime;
        double pulse=Ease.Fraction(t*.62);
        double move=Ease.Limit(p.cradle.z);
        double sway=Math.Sin(t*3.12)*cubWake;
        V previous=head;
        for(int j=0;j<=36;j++){
            double n=j/36.0;
            V q;
            if(j<=12){
                V start=head-face.nose*5.27;
                V curve=chest*2-(start+hips)*.5;
                q=V.Quad(start,curve,hips,j/12.0);
            }else{
                double u=(j-12)/24.0;
                double a=u*5.44-.47;
                V coil=hips+body.Project((23.47+9*u)*Math.Sin(a)*u*(2-u),3.24*u,
                    (19.7+8*u)*Math.Cos(a)*u*(2-u));
                V run=hips+body.Project(12.43*u*(Math.Sin(u*6.23)*p.cradle.y-Math.Cos(u*6.23)*p.cradle.x),
                    2.37*u,-52.56*u);
                q=V.Mix(coil,run,move);
                q+=body.Project(3.15*sway,u*9.41+4.61*sway,-4.26*sway)*u;
            }
            double radius=10.83-4.38*n+.86*Math.Sin(j*.79);
            q=AboveFloor(q,radius);
            double light=Ease.Pulse(pulse,1-n,.16)*cubShow;
            int color=(j/4)%2==0?CubFur:CubTip;
            Round(q,radius,color);
            if(light>.03)Round(q+body.up*radius*(1-light)*.75,
                radius*(1.14*light+.22),CubGold);
            if(j>0){
                Round(V.Mix(previous,q,.5),radius,color);
                if(j%4==2){
                    V dir=(q-previous).Unit(body.nose);
                    V sky=body.up.Reject(dir).Unit(body.side.Reject(dir).Unit(body.nose));
                    V across=sky.Cross(dir).Unit(body.side);
                    Axes band=new Axes(across,sky,dir);
                    double thick=radius+1.26;
                    Oval(q,band,thick,thick,2.31,CubGold);
                    Oval(q+dir*1.67,band,thick*.95,thick*.95,1.11,CubMark);
                    V spine=q+sky*radius;
                    V tip=spine+sky*(6.4+2.3*sway)+dir*4;
                    Petal(spine,tip,across,3.77,2.79,light>.05?CubMilk:CubAccent);
                }
                if(j%8==1){
                    for(int s=-1;s<=1;s+=2){
                        V scale=q+body.Project(s*radius*.79,radius*.44,0);
                        Round(AboveFloor(scale,2.04),2.16,light>.1?CubShine:CubMilk);
                    }
                }
            }
            previous=q;
        }
        // A silk lantern at the tail, with a weighted tassel under it.
        V bulb=previous+body.Project(-4.27*sway,8.72,0);
        double blink=Ease.Pulse(pulse,.09,.11)*cubShow;
        Oval(bulb,body,9.91,11.24,9.91,blink>.19?CubMilk:CubTip);
        Oval(bulb,body,10.21,1.34,10.21,CubGold);
        for(int s=-1;s<=1;s+=2){
            V cap=bulb+body.up*(s*9.51);
            Oval(cap,body,6.71,2.53,6.71,CubGold);
            if(s<0)for(int k=-1;k<=1;k++){
                V tassel=AboveFloor(cap+body.Project(k*3+3*sway,-9.26,1.48*k),1.82);
                Tuft(cap,V.Mix(cap,tassel,.42)-body.side*1.37,tassel,1.61,-.14,1.12,CubFur);
            }
        }
        cubFleckA=bulb-body.side*7.16;
        // Puffy cheeks and the paired golden antennae sway with the head.
        Oval(head,face,22.74,18.71,19.06,CubFur);
        Oval(head+face.Project(0,-6.71,3.15),face,21.27,12.71,16.69,CubBib);
        CubEyes(head,face,10.73,2.27,16.84,.41,4.83);
        V mouth=head+face.Project(0,-6.17,18.93);
        Oval(mouth,face,9.73,5.04,5.41,CubBib);
        CubSmile(mouth+face.Project(0,-2.1,5.11),face,3.75);
        double glow=Ease.Pulse(pulse,.91,.12)*cubShow;
        V pearl=mouth+face.Project(0,1.72,5.44);
        Oval(pearl,face,3.81+glow,2.65+glow,2.33,glow>.09?CubGold:CubFur);
        Round(pearl+face.Project(-.81,.73,2.02),.91,CubShine);
        for(int s=-1;s<=1;s+=2){
            V horn=head+face.Project(s*(CubHat?13.43:9.13),13.75,-3.8);
            V top=horn+face.Project(s*(9.17+2.34*sway),12.77+3.57*glow,-2.61);
            Tuft(horn,horn+face.Project(1.32*s,14.75,-1.61),top,3.66,-.57,1.86,CubGold);
            Round(top,3.02+1.13*glow,CubMilk);
            if(s==1)cubFleckB=top;
            V hinge=head+face.Project(s*17.86,8.64,-2.42);
            for(int j=0;j<3;j++){
                V end=hinge+face.Project(s*(15.71-2.03*j),5.15-9.43*j,2*j);
                Tuft(hinge,V.Mix(hinge,end,.52)-face.up*3.68,end,6.51,1.38,2.14,j==1?CubGold:CubAccent);
            }
            V cheek=mouth+face.Project(6.11*s,-1.32,2.87);
            V whisk=cheek+face.Project(25.31*s,-6.11+4.81*sway,6.33);
            Tuft(cheek,cheek+face.Project(s*12.79,-12.51,4.9),whisk,1.24,.12,.86,CubGold);
            Round(AboveFloor(whisk,1.66),1.6,CubMilk);
            V brow=head+face.Project(s*11.59,9.13,13.22);
            Oval(brow,face.Turn(s*.29,-.19,s*.23),6.82,2.14,2.4,CubMilk);
        }
        headSize=1.18;
        CubCrown(head+face.Project(0,17.82,5.31),face,1.07);
        CubNeck(head+face.Project(0,-17.21,.67),face,17.53,.97);
    }
}
#endif
