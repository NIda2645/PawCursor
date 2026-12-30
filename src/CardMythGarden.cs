#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void MushroomSprite()
    {
        double t=cubTime;
        double kick=Ease.Ramp(p.offset.y,1,9);
        double wave=Math.Sin(t*3.67)*cubWake;
        double open=Ease.Limit(cubShow*.83+.17*p.mouth);
        V belly=V.Mix(chest,hips,.53);
        Oval(belly,body,17.38,13.12,16.41,CubAccent);
        Oval(belly+body.Project(0,1.76,5.88),body,15.46,12.13,13.28,CubBib);
        for(int i=0;i<4;i++){
            bool front=i<2;
            double side=i%2==0?1:-1;
            V joint=(front?chest:hips)+body.Project(9.12*side,1.8,0);
            V foot=AboveFloor(paws[i],front?4.62:5.09);
            V knee=V.Mix(joint,foot,.61)+body.Project(7.82*side,3.1,front?-5.1:-1.1);
            Tuft(joint,knee,foot,front?5.39:6.48,.58,4.04,CubBib);
            Oval(foot,body.Turn(.42*side,-.09,0),front?4.87:5.83,front?4.58:5.1,6.33,front?CubBib:CubAccent);
        }
        Oval(head,face,19.22,16.35,16.1,CubBib);
        CubEyes(head,face,8.91,.67,14.16,.44,4.26);
        CubSmile(head+face.Project(0,-4.01,15.88),face,3.56);
        for(int s=-1;s<=1;s+=2){
            V cheek=head+face.Project(s*13.17,-3.82,11.14);
            Oval(cheek,face.Turn(s*.67,0,0),3.76,1.93,1.44,CubWarm);
            Round(cheek+face.Project(-.65,.67,1.15),.97,CubShine);
        }
        // The gills, red dome and ivory spots all lean with the cap.
        // A short squash at takeoff lets the leaf flick up on landing.
        V stem=head+face.Project(0,10.86+1.23*kick,-4.65);
        Axes cap=face.Turn(0,-.19-.08*kick,-.07+.05*wave);
        double high=19.82+2.37*open-2.56*kick;
        Oval(stem,cap,30.45,5.19,24.52,CubBib);
        for(int i=0;i<16;i++){
            double a=Ease.Tau*i/16;
            V q=stem+cap.Project(28.7*Math.Sin(a),-1.81,22.1*Math.Cos(a));
            Petal(stem-cap.up*3.12,q,cap.up,2.72,1.88,CubMilk);
        }
        V center=stem+cap.up*3.32;
        for(int j=0;j<=21;j++){
            double u=.045*j;
            double r=Math.Sqrt(1-u*u);
            Oval(center+cap.up*(u*high),cap,31.74*r,3.84,25.42*r,CubFur);
        }
        for(int ring=0;ring<2;ring++){
            int count=ring==0?8:5;
            for(int i=0;i<count;i++){
                double a=Ease.Tau*i/count+.45*ring;
                double u=(ring==0?.32:.772)+.06*Math.Sin(i*2.51);
                double r=Math.Sqrt(1-u*u);
                V q=center+cap.Project(31.34*r*Math.Sin(a),u*high,25.2*r*Math.Cos(a));
                var basis=cap.Turn(a,-Math.Asin(u),0);
                Oval(q,basis,ring==0?4.97:4.11,4.18,2.16,CubShine);
            }
        }
        V top=center+cap.up*(high+1.7);
        if(!CubHat){
            V bud=top+cap.Project(3.2*wave,6.41,2.27);
            Tuft(top-cap.up*2,top+cap.up*4.54,bud,1.72,.05,1.41,CubAccent);
            for(int s=-1;s<=1;s+=2){
                V leaf=bud+cap.Project(11*s,5.41+3.1*wave*s,1.28);
                Petal(bud,leaf,cap.nose,4.17,2.72,CubAccent);
                Line3(bud+cap.nose*2.41,V.Mix(bud,leaf,.67)+cap.nose*2.64,.57,CubMint);
            }
        }else CubCrown(top,cap,.93);
        CubNeck(head+face.Project(0,-13.23,.75),face,15.84,.85);
        for(int i=0;i<3;i++){
            int side=i==1?-1:1;
            double u=Ease.Fraction(t*.51+i*.34);
            double height=open*(12+27*u);
            V insect=center+cap.Project(side*(21.84+open*(15+5*Math.Sin(7.24*u+i))),-2.14+height,5.72+8*Math.Sin(t*3+i));
            double size=(i==2?.78:1)*open*Ease.Window(u,0,.18,.79,1);
            if(size>.09){
                Round(insect,3.28*size,CubMilk);
                Round(insect+cap.Project(0,.74,2.09)*size,1.41*size,CubGold);
                for(int s=-1;s<=1;s+=2){
                    V wing=insect+cap.Project(s*4.84,3.18+2*Math.Sin(t*18+i),-.4)*size;
                    Petal(insect,wing,cap.nose,1.84*size,1.4*size,CubMint);
                }
            }
            if(i==0)cubFleckA=insect;else if(i==1)cubFleckB=insect;
        }
    }

    void OrangeSnail()
    {
        double t=cubTime;
        double wave=Math.Sin(2.76*t)*cubWake;
        double door=Ease.Smooth(cubShow);
        double run=Ease.Limit(p.cradle.z);
        // A travelling ripple in the sole follows the creep gait. The
        // front edges of the foot can still reach the pointer one at a time.
        V tail=hips+body.Project(4.23*wave,-12.17,-21);
        V chin=V.Mix(chest,head,.73);
        for(int j=0;j<=18;j++){
            double u=j/18.0,w=8.2+8.83*Math.Sin(u*Math.PI);
            double k=run*(Math.Sin(12*u)*p.cradle.x+Math.Cos(12*u)*p.cradle.y);
            V basePt=V.Mix(tail,chin,u)+body.Project(0,-12*u+.91*k,0);
            Oval(AboveFloor(basePt,5.65),body,w,5.71,5.47,CubBib);
            Oval(AboveFloor(basePt-body.up*2.11,2.72),body,w+1.24,2.76,5.43,CubTip);
        }
        Tuft(chest,head-face.up*13.2,head,11.46,.95,12.71,CubBib);
        for(int i=0;i<2;i++){
            V paw=AboveFloor(paws[i],4.52);
            V root=V.Mix(chest,head,.24)+body.side*(i==0?8.8:-8.8);
            Tuft(root,V.Mix(root,paw,.62)-body.up*3,paw,5.17,.27,4.07,CubBib);
            Round(paw,4.81,CubAccent);
        }
        Axes shell=body.Turn(-.25,.08,.052*wave);
        V house=hips+body.Project(2.76,13.51+1.39*wave,-1);
        Oval(house,shell,19.11,26.26,26.41,CubFur);
        for(int s=-1;s<=1;s+=2){
            V prev=house;
            for(int i=0;i<=51;i++){
                double u=i/51.0,r=1.05+21.14*u,a=u*10.66;
                double x=Math.Sqrt(1-r*r/(26.26*26.26))*18.89;
                V q=house+shell.Project(x*s,Math.Cos(a)*r,Math.Sin(a)*r);
                if(i>0)Line3(prev,q,1.82+.61*u,CubBib);
                prev=q;
            }
            V stalk=head+face.Project(s*11.7,5.74,.16);
            V tip=stalk+face.Project(s*(6.61+2.21*wave),4.11+7*cubWake+3.44*door,2);
            Tuft(stalk,stalk+face.Project(2*s,9.84,1),tip,2.63,-.04,1.86,CubTip);
            Round(tip,4.64,CubAccent);
            Round(tip+face.Project(-.6,1.36,3.89),1.14,CubShine);
        }
        // Port and shutter are mounted along the same shell
        // meridian. A tiny neighbour leans over the sill as the lid lifts.
        Axes frame=shell.Turn(.56,-.43,0);
        V port=house+shell.Project(8.03,14.17,18.47);
        Oval(port,frame,9.38,9.28,3.41,CubBib);
        Oval(port+frame.nose*2.02,frame,8.14,8.23,3.04,CubMark);
        V hinge=port+frame.Project(0,7.22,4.12);
        Axes lid=frame.Turn(0,-door*2.26,0);
        V window=hinge-lid.up*7.27;
        Oval(window,lid,8,7.98,1.42,CubAccent);
        Line3(window+lid.Project(-6.77,0,1.47),window+lid.Project(6.77,0,1.47),.97,CubMilk);
        Line3(window+lid.Project(0,-6.77,1.47),window+lid.Project(0,6.77,1.47),.97,CubMilk);
        if(door>.12){
            V friend=port+frame.Project(0,-4.33+4.44*door,-2+8.56*door);
            Oval(friend,frame,6.17,5.43,4.21,CubMint);
            for(int s=-1;s<=1;s+=2){
                Round(friend+frame.Project(s*3.5,3.94,0),1.92,CubMint);
                Round(friend+frame.Project(s*2.93,.24,3.56),1.16,CubDark);
                Round(friend+frame.Project(s*3.15,-2.94,3),1.82,CubShine);
            }
        }
        cubFleckA=house+shell.Project(-8.73,23,-3.12);cubFleckB=hinge;
        Oval(head,face,17.45,12.77,15.03,CubBib);
        CubEyes(head,face,8.22,1.2,13.16,.42,4.02);
        CubSmile(head+face.Project(0,-3.53,14.56),face,3.24);
        for(int s=-1;s<=1;s+=2){
            V spot=head+face.Project(s*12.08,-3.09,10.38);
            Oval(spot,face.Turn(.65*s,0,0),2.81,1.63,1.38,CubWarm);
        }
        CubClothes(head+face.Project(0,-10.91,.73),face,14.61,.74);
    }
}
#endif
