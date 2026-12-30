#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void ClockworkMouse()
    {
        double t=cubTime,wave=Math.Sin(t*2.71)*cubWake;
        double turn=Ease.Ramp(Ease.Fraction(t*.207),.14,.52)*cubShow;
        // A brass winding key with two actual holes. The loops rotate
        // about the shaft and retain their thickness in profile.
        V start=hips+body.Project(0,1,-10);
        V axle=start+body.Project(34.88+4.72*wave,11.73+8.92*cubWake,-13.71);
        Tuft(start,start+body.Project(26,-11,-16),axle,4.7,-.72,3.54,CubMark);
        Axes key=body.Turn((-.2+turn*Ease.Tau)*cubWake,.13,-.28+.27*wave);
        Oval(axle,key,6.62,4.26,6.42,CubTip);
        V bar=axle+key.up*11.6;
        Line3(axle,bar,2.92,CubGold);
        for(int side=-1;side<=1;side+=2){
            V hub=bar+key.Project(6.86*side,3.61,0);
            if(side>0)cubFleckA=hub+key.up*7;
            for(int i=0;i<18;i++){
                double a=i*Ease.Tau/18,b=(i+1)*Ease.Tau/18;
                V p0=hub+key.Project(Math.Cos(a)*7.13,Math.Sin(a)*7.14,0);
                V p1=hub+key.Project(Math.Cos(b)*7.13,Math.Sin(b)*7.14,0);
                Line3(p0,p1,2.45,CubGold);
            }
            // Each toothed wheel rides the moving ear. The pin and minute
            // hand rotate independently with a short accelerating wind-up.
            int n=side>0?1:0;
            Axes plate=earBasis[n];
            V clock=earOrigin[n]+plate.Project(1.87*side,5.36,4.53)*earScale;
            Oval(clock,plate,10.33,10.33,3.21,CubMark);
            Oval(clock+plate.nose*1.72,plate,9.42,9.42,2.74,CubAccent);
            for(int k=0;k<10;k++){
                double a=k*Ease.Tau/10+side*(.36*t+turn*Ease.Tau);
                Axes tooth=plate.Turn(0,0,a);
                Oval(clock+tooth.up*9.96,tooth,1.89,2.26,1.59,CubGold);
            }
            V dial=clock+plate.nose*3.81;
            Oval(dial,plate,7.14,7.14,1.69,CubBib);
            V pin=dial+plate.nose*1.63;
            double minutes=t*.93+turn*Ease.Tau;
            Line3(pin,pin+plate.Project(4.93*Math.Sin(minutes),4.93*Math.Cos(minutes),0),.86,CubMark);
            Line3(pin,pin+plate.Project(-2.92,-1.86,0),.82,CubMark);
            Round(pin+plate.nose*.89,1.42,CubTip);
            if(side<0)cubFleckB=clock-plate.side*8;
        }
    }

    void FrozenDeer()
    {
        double t=cubTime;
        double frost=Ease.Smooth(cubShow);
        double wave=Math.Sin(t*2.5)*cubWake;
        Spine();for(int i=0;i<4;i++)DrawLeg(i);
        var skull=Posture.SkullRadii*headSize;
        Oval(head,face,skull.x,skull.y,skull.z,Skull);
        V nose=CubHead(0,-4.43,17.93);
        Oval(nose,face,7.53,5.53,6.56,CubBib);
        Oval(nose+face.Project(0,1.21,5.36),face,4.09,2.74,2.32,CubMark);
        Round(nose+face.Project(-1.28,2.16,7.21),.93,CubShine);
        for(int s=-1;s<=1;s+=2){
            double sc=headSize*(1-.54*p.tuck);
            double twitch=s==1?p.earL:p.earR;
            V ear=CubHead(s*20.91,9.34+.42*wave,-3.41);
            var a=face.Turn(.1*s,.09+twitch*.23,s*(-1.08+.18*twitch));
            Oval(ear,a,5.8*sc,11.2*sc,3.85*sc,CubFur);
            Oval(ear+a.nose*2.66*sc,a,3.71*sc,8.22*sc,1.65*sc,CubAccent);
            Tuft(ear+a.nose*3.73*sc,ear+a.up*3.02*sc+a.nose*4.25*sc,
                ear+a.up*6.21*sc+a.nose*3.72*sc,1.12,0,.68,CubShine);
            V root=CubHead(s*(CubHat?12.66:8.87),12.84,-2.71);
            V elbow=root+face.Project(s*5.13,9.81,-3.53)*sc;
            V rack=root+face.Project(s*(20+1.76*frost),15.14+4.26*frost,-5.17)*sc;
            Tuft(root,elbow-face.side*(s*4),elbow,3.46,.31,3.33,CubMark);
            Tuft(elbow,elbow+face.Project(s*9.11,-.26,0)*sc,rack,3.44,-.19,2.25,CubTip);
            for(int j=0;j<3;j++){
                double u=j*.5;
                V tine=V.Mix(elbow,rack,u);
                double size=3.12+(.36+.41*u)*frost;
                double height=5+u*1.71+frost*3.33;
                V top=tine+face.Project(s*(2.42+5.31*u),height,-2.14)*sc;
                Tuft(tine,tine+face.Project(s*1.13,5,-.42)*sc,top,2.84,0,1.62,CubTip);
                Axes crystal=face.Turn(.24*u,-.11,s*(-.15-.71*u+.13*wave));
                Oval(top,crystal,size*.87,size*1.74,2.85,j==1?CubAccent:CubMint);
                Oval(top+crystal.Project(-.57,1.16,2.22),crystal,.99,2.16,1,CubShine);
                if(j==2){if(s==1)cubFleckA=top;else cubFleckB=top;}
            }
            if(s==1){
                V dew=rack-face.up*(4.11+1.31*frost)+face.side*(1.25*wave);
                Tuft(rack,V.Mix(dew,rack,.5),dew,.82,.05,1.84,CubMint);
                Round(dew,2.28,CubMint);
            }
            for(int j=0;j<3;j++){
                V r=V.Mix(chest,hips,.28+.19*j)+body.Project(s*(14.87+j*.26),6.48-j*1.94,0);
                V edge=r+body.Project(s*(4.12-j),3.37,-7);
                Petal(r,edge,body.side*s,2.76,1.67,j%2==0?CubBib:CubAccent);
                V bib=V.Mix(head,chest,.56)+body.Project(s*(12.63-4.54*j),.48,6.81);
                V point=bib+body.Project(s*(3.1-j),-8.64-4.14*j,4.41);
                Tuft(bib,bib+body.Project(s*2.53,-3.89,7.33),point,5.55,1.19,.91,CubBib);
            }
        }
        for(int i=0;i<4;i++){
            V hoof=AboveFloor(pawCenters[i]+pawAxes[i].nose*2.37,4.83);
            Oval(hoof,pawAxes[i],5.79,4.82,6.83,CubMark);
        }
        V bob=hips+body.Project(-4.78+7.13*wave,7.77,-15.92);
        Oval(bob,body.Turn(.47*wave,.44,0),8.22,8.46,10.87,CubBib);
        Round(bob-body.nose*7.62,4.23,CubTip);
    }

    void VolcanoPuff()
    {
        double t=cubTime;
        double awake=Ease.Limit(cubWake);
        double pulse=cubShow*Ease.Pulse(Ease.Fraction(t*1.73),.26,.24);
        // Rounded basalt plates point away from the face. Their warm
        // seams open a little as the hot bubble reaches the surface.
        V mound=V.Mix(hips,chest,.23)+body.Project(0,9.57,-8.92);
        Oval(mound,body,20.18,16.52,19.26,CubFur);
        // Broad outer plates form a single dark mantle. Amber stays inside
        // the moving vent so the animal has one luminous focal point.
        for(int j=0;j<2;j++){
            int count=j==0?8:6;
            for(int i=0;i<count;i++){
                double angle=(i+.52*j)*Ease.Tau/count;
                V dir=body.Project(Math.Sin(angle),0,-Math.Cos(angle));
                if(dir.Dot(body.nose)>.27)continue;
                double rise=1.7*Math.Cos(3.11*i+.78*j);
                V basePt=mound+dir*(14.1-j*4.14)+body.up*(-4.21+j*9.3);
                V end=basePt+dir*(13.66-j*1.7)+body.up*(3.21+7.14*j+rise+2.3*pulse);
                Tuft(basePt,basePt+dir*6.8+body.up*(3.51+j),end,7.24,-.32,2.19,j==0?CubMark:CubFur);
            }
        }
        // The little crater has a cool rim around a bright moving pool.
        V vent=mound+body.Project(15.83,15.76,-8.41);
        Axes crater=body.Turn(.04,-.22,-.27);
        Tuft(vent-crater.up*6,vent+crater.up*3.82,vent+crater.up*9,11.31,-1.3,7.54,CubMark);
        V lip=vent+crater.up*(10.61+1.74*pulse);
        Oval(lip,crater,10.07,4.22,10.01,CubTip);
        Oval(lip+crater.up*2.52,crater,7.23,3.11,7.15,CubAccent);
        Round(lip+crater.up*(3+3.13*pulse),4.1+1.72*pulse,CubGold);
        cubFleckA=lip+crater.side*5.91;cubFleckB=lip-crater.side*6.16;
        for(int i=0;i<5;i++){
            double u=Ease.Fraction(t*1.35+i*.27);
            double h=4*u*(1-u);
            double show=(.17+.83*cubShow)*Ease.Window(u,0,.17,.81,1)*awake;
            if(show<.17)continue;
            int s=i%2==0?1:-1;
            V q=lip+crater.Project(s*(6+4.16*i)*u,h*(19.72+2.7*i),8.62*Math.Cos(i*2.95)*u);
            Round(q,3.47*show,i%2==0?CubGold:CubTip);
            Round(q+crater.Project(-.72,1.26,2.71)*show,1.47*show,CubMilk);
        }
        for(int s=-1;s<=1;s+=2){
            V ember=CubHead(8.11*s,13.29,-4.86);
            V flame=ember+face.Project(2.51*s,10.24+4.81*pulse,-6.41);
            Tuft(ember,V.Mix(ember,flame,.47)+face.side*(3.57*s),flame,4.63,.39,.87,CubTip);
            Tuft(ember+face.nose*2.53,V.Mix(ember,flame,.48)+face.nose*2.61,
                V.Mix(ember,flame,.62)+face.nose*2.88,3.44,.15,.91,CubGold);
            V start=CubHead(s*15.71,2.41,-2);
            for(int i=0;i<3;i++){
                V end=start+face.Project(s*(17.41-2.56*i),6.12-7.31*i,-2.31);
                Tuft(start,V.Mix(start,end,.47)+face.up*3.11,end,5.67,.53,1.57,CubFur);
                Round(end,2.51,i==1?CubTip:CubGold);
            }
        }
    }
}
#endif
