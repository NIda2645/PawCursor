#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void LampSpirit()
    {
        double t=cubTime,u=Ease.Fraction(t*.207);
        double wave=Math.Sin(3.03*t)*cubWake;
        V waist=V.Mix(head,chest,.18)+body.Project(-3.22*wave,-15.39,-2.76);
        V lamp=V.Mix(hips,chest,.53)+body.Project(-5.32,-22.31-2.19*wave,8.47);
        lamp=AboveFloor(lamp,13.76);
        Axes a=body.Turn(.17+.11*wave,.04,.13*wave-.18*cubShow);
        Oval(lamp-a.up*8.41,a,13.71,3.27,9.78,CubGold);
        Oval(lamp-a.up*6.71,a,11.51,3.72,9.14,CubWarm);
        Oval(lamp,a,21.44,10.27,13.68,CubGold);
        Oval(lamp+a.up*5,a,17.73,4.11,13.07,CubMilk);
        Oval(lamp+a.up*8.31,a,11.91,2.83,10.31,CubGold);
        V jewel=lamp+a.nose*13.44;
        Oval(jewel,a,5.43,5.74,2.49,CubMark);
        Oval(jewel+a.nose*1.71,a,4.37,4.53,2.24,CubAccent);
        Round(jewel+a.Project(-1.09,1.62,3.54),1.17,CubShine);
        V spout=lamp+a.Project(33.51,11.83,-1.77);
        V nose=lamp+a.Project(18.22,.42,.14);
        Tuft(nose,nose+a.Project(8.31,-.48,0),spout,7.89,-.54,3.67,CubGold);
        Oval(spout,a.Turn(0,0,-.82),4.88,2.24,4.59,CubMilk);
        // Hollow gold handle with a second highlight around the upper curve.
        for(int j=0;j<=24;j++){
            double angle=j*Ease.Tau/24;
            V rim=lamp+a.Project(-21.41+8.89*Math.Sin(angle),4.83+8.86*Math.Cos(angle),0);
            Round(rim,2.44,CubGold);
            if(Math.Cos(angle)>.28)Round(rim+a.Project(0,.61,1.63),.99,CubMilk);
        }
        V source=lamp+a.up*10.31;
        for(int i=0;i<20;i++){
            double b=i/19.0,r=4.03+5.79*b;
            double alpha=5.74*t-8.63*b;
            V whorl=V.Mix(source,waist,b)+body.Project(6.69*Math.Cos(alpha),0,3.21*Math.Sin(alpha))*Math.Sin(Math.PI*b);
            Round(whorl,r,CubFur);
            V curl=whorl+body.Project(Math.Cos(alpha)*r,0,Math.Sin(alpha)*r);
            Round(curl,.53*r,CubBib);
        }
        Oval(waist,body,12.74,12.71,11.54,CubTip);
        Oval(waist-body.up*7,body,11.64,2.43,10.31,CubGold);
        Oval(waist+body.Project(0,-.73,5.47),body,8.68,9.68,7.12,CubFur);
        Oval(head,face,21.61,18.73,18.61,CubFur);
        Oval(head+face.Project(0,-3.44,8.59),face,18.83,14.11,11.21,CubBib);
        CubEyes(head,face,9.42,.69,18.32,.28,4.74);
        V chin=head+face.Project(0,-5.37,19.86);
        CubSmile(chin,face,3.81);
        V handle=head+face.Project(0,-1.54,19.29);
        Oval(handle,face,2.34,1.39,1.69,CubMark);
        cubFleckA=spout;cubFleckB=waist;
        for(int s=-1;s<=1;s+=2){
            V start=head+face.Project(s*14.73,5.28,-1.54);
            V tip=start+face.Project(19.31*s,17.62+3.71*wave*s,-6.63);
            V fold=V.Mix(start,tip,.55)+face.Project(s*5.68,-5.11,.34);
            Tuft(start,fold,tip,10.11,2.11,1.64,CubFur);
            Tuft(start+face.nose*6.26,fold+face.nose*9.34,tip,6.11,.61,.76,CubTip);
            V ear=V.Quad(start,fold,tip,.41)-face.up*6.13;
            for(int j=0;j<14;j++){
                double theta=Ease.Tau*j/14;
                Round(ear+face.Project(3.81*Math.Cos(theta),4.21*Math.Sin(theta),3.41),1.19,CubGold);
            }
            Round(ear+face.Project(wave*1.94,-6.23,3.51),2.53,CubAccent);
            V cheek=head+face.Project(s*13.44,-4.91,16.72);
            Oval(cheek,face.Turn(s*.54,0,.17*s),3.41,1.71,.91,CubAccent);
            V arm=waist+body.Project(s*8.27,2.87,1.24);
            V pose=arm+body.Project(s*(10.49+4.37*cubShow),-4.07+2.74*wave*s+12.81*cubShow,8.57);
            double tap=Ease.Limit((s>0?p.slapL:p.slapR)+Math.Max(0,s*p.groom));
            V palm=V.Mix(pose,paws[s>0?0:1],tap);
            palm=V.Mix(palm,Place(new V(9.38*s,10.13,39.83)),p.stretch);
            V elbow=V.Mix(arm,palm,.47)+body.Project(s*5.44,-8.67,-1.84);
            Tuft(arm,elbow,palm,5.37,.38,3.68,CubFur);
            Round(V.Quad(arm,elbow,palm,.72),4.99,CubGold);
            Round(palm,5.38,CubFur);
            Round(palm+body.Project(-2.36*s,2.83,2.37),2.87,CubBib);
        }
        V crown=head+face.Project(0,13.42,.64);
        if(CubHat)CubCrown(head+face.Project(0,17.69,3.41),face,.92);
        else{
            Oval(crown,face,22.38,10.31,17.07,CubTip);
            Oval(crown+face.up*3.67,face,19.16,9.44,15.21,CubMark);
            for(int s=-1;s<=1;s+=2){
                V end=crown+face.Project(18.92*s,-1.41,1.78);
                Tuft(crown+face.Project(0,-2.27,16.51),crown+face.Project(13.41*s,4.28,15.68),end,
                    3.11,.89,3.89,CubTip);
            }
            V pin=crown+face.Project(0,-1.1,17.61);
            Round(pin,5.41,CubGold);
            Round(pin+face.nose*2.73,4.04,CubAccent);
            Round(pin+face.Project(-1.11,1.81,5.91),1.12,CubMilk);
            V plume=pin+face.Project(-7.18+3.42*wave,19.98,-2.98);
            Petal(pin,plume,face.nose,4.86,2.18,CubFur);
            Line3(pin+face.nose*1.94,V.Mix(pin,plume,.81)+face.nose*2.03,.81,CubMilk);
        }
        CubNeck(head+face.Project(0,-16.21,2.63),face,13.96,.78);
        for(int j=0;j<3;j++){
            double h=(u-.149-j*.074)/.272;
            if(h<=0||h>=1)continue;
            double r=(j==0?9.28:6.29)*Math.Sin(h*Math.PI)*cubShow;
            if(r<.28)continue;
            V star=spout+a.Project(16.93*Math.Sin(h*3.41),63.71*h,6.42*Math.Cos(6.73*h));
            Axes ray=a.Turn(0,0,h*3.76);
            for(int k=0;k<5;k++){
                V end=star+ray.Turn(0,0,k*Ease.Tau/5).up*(r*1.24);
                Tuft(star,V.Mix(star,end,.51),end,r*.43,-.08*r,.11*r,j%2==0?CubGold:CubMilk);
            }
            Round(star+ray.nose*.29*r,r*.29,CubShine);
            if(j==0)cubFleckA=star;
        }
    }
}
#endif
