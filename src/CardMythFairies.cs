#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The little fliers follow the stock tripod contacts. Two outer arms
    // are free to unfurl on the downbeat and lift during a click or a wash.
    void SpritesFeet(V waist,int gown,int feet,double reach)
    {
        double air=Ease.Limit(p.cradle.z);
        for(int i=0;i<4;i++){
            bool front=i<2;
            double side=1-2*(i%2);
            V origin=waist+body.Project(side*(front?7.42:4.6),front?4:-6,front?1.4:-1.5);
            double touching=front?Ease.Limit(Math.Abs(p.groom)+p.slapL+p.slapR+p.stretch+p.call):0;
            V end=paws[i];
            if(front){
                V move=origin+body.Project(side*(6.17+6.34*reach),-3.1+reach*8.94,5.8);
                end=V.Mix(V.Mix(end,move,.78+.21*air),end,touching);
                end=V.Mix(end,Place(new V(9.76*side,10.53,39.48)),p.stretch);
            }else end=V.Mix(end,origin+body.Project(3.55*side,-6,-2.86),.57*air+.22*reach);
            end=AboveFloor(end,3.61);
            Tuft(origin,V.Mix(origin,end,.48)+body.Project(2.1*side,front?-3:1.91,-1.1),
                end,4.42,.56,2.66,gown);
            Oval(end,body.Turn(side*.3,-.15,0),3.6,3.78,4.54,feet);
        }
    }

    void CherryPetal()
    {
        double t=cubTime;
        V waist=V.Mix(chest,hips,.17)+body.Project(0,1.12,1.69);
        V stem=waist+body.Project(0,6,-3);
        // Front and rear pairs hinge at different phases. Centres stay
        // inside the flower's calyx, even at the top of a wingbeat.
        double flight=Ease.Limit(p.cradle.z+.84*cubShow);
        double wave=Math.Sin(t*5.62);
        double beatA=Math.Sin(t*13.8);
        double angle=Ease.Mix(.14*wave+.66,.47+.52*beatA,flight);
        for(int s=-1;s<=1;s+=2){
            for(int i=0;i<2;i++){
                Axes wing=body.Turn(s*(.17+.29*i),.03,s*(angle+.27-.75*i));
                V basePt=stem+body.side*(7*s);
                V tip=basePt+wing.Project((i==0?39:25.6)*s,4,-12-3*i);
                V ribbon=tip+wing.Project(-3*s,2,1.56);
                Petal(basePt,tip,wing.nose,11.73,3.56,CubTip);
                Petal(basePt+wing.nose*1.37,ribbon,wing.nose,8.73,3.14,i==0?CubFur:CubTip);
                Petal(basePt+wing.nose*3.68,V.Mix(basePt,tip,.79)+wing.nose*3.14,
                    wing.nose,4.12,2.13,CubBib);
                if(i==0){if(s>0)cubFleckA=tip;else cubFleckB=tip;}
            }
        }
        Oval(waist,body,11.83,12.36,12.61,CubAccent);
        Oval(V.Mix(waist,head,.48),body,10.8,11.94,11.87,CubBib);
        for(int i=0;i<7;i++){
            var a=body.Turn(i*Ease.Tau/7.0+.16*wave,0,0);
            V r=waist+a.Project(0,1.05,6.4);
            Petal(r,r+a.Project(0,-10.8+3.46*cubShow,10.8),a.nose+a.up,5.54,2.42,i%2==0?CubMint:CubAccent);
        }
        SpritesFeet(waist,CubAccent,CubBib,cubShow);
        // Staggered opening keeps each lobe distinct in profile. The
        // inner, pale pink petals roll back to reveal crimson tips.
        for(int i=0;i<7;i++){
            double a=i*Ease.Tau/7;
            double k=Ease.Smooth(cubShow*1.46-.34*Math.Abs(Math.Sin(2*a)));
            Axes rosette=face.Turn(0,0,a);
            double cap=CubHat&&i==0?.54:1;
            V start=head+rosette.Project(0,7,-1);
            V petal=head+rosette.Project(0,(19.22+4.7*k)*cap,-7.82+4.31*k);
            double r=(7.92+2.89*k)*cap;
            Oval(petal,rosette,r,9.02*cap,6.91,CubTip);
            Petal(start+rosette.nose*1.7,petal+rosette.Project(0,7,3.8)*cap,
                rosette.nose,r*.91,5.33,CubFur);
            Round(petal+rosette.Project(-1.31,3.72,5.57)*cap,1.96*cap,CubShine);
        }
        Oval(head,face,17.38,15.24,14.64,CubBib);
        CubEyes(head,face,7.87,1.24,12.7,.41,3.86);
        CubSmile(head+face.Project(0,-3.05,14.31),face,3.17);
        for(int sign=-1;sign<=1;sign+=2){
            V spot=head+face.Project(11.54*sign,-3.36,10.61);
            Oval(spot,face.Turn(.58*sign,0,0),3.16,1.82,1.28,CubFur);
        }
        if(cubShow>.04)for(int i=0;i<6;i++){
            double u=Ease.Fraction(t*.71+i/6.0);
            double k=cubShow*Ease.Window(u,0,.17,.81,1);
            if(k<.12)continue;
            int sign=i%2==0?1:-1;
            V q=stem+body.Project(sign*(32+5.45*Math.Sin(6.43*u+i)+13*u),22-38*u,7.5*Math.Sin(t*2+i));
            Oval(AboveFloor(q,3.1),body.Turn(t*.26+i,.27,5.4*u+i),2.41*k,4.44*k,1.77*k,i%3==1?CubTip:CubFur);
        }
        headSize=.981;
        CubClothes(head+face.Project(0,-11.16,1.66),face.Turn(0,.08,0),15.43,.76);
    }

    void MoonCompanion()
    {
        double t=cubTime;
        double sway=Math.Sin(t*2.31)*cubWake;
        V waist=V.Mix(chest,hips,.23);
        V moon=waist+body.Project(-2,11.45,-5.7);
        Axes plane=body.Turn(.14+.08*sway-.67*Math.Sin(p.yaw)*cubSwim,-.11,.48+.16*sway+.24*cubShow);
        // A two-sided arc tapers at both points. It rocks like a cradle
        // while a small star travels in depth from the tip to the hand.
        for(int i=0;i<=46;i++){
            double u=i/46.0,a=4.46*u-2.01;
            double size=1.22+8.29*Math.Sin(Math.PI*u);
            V q=moon+plane.Project(-30.14*Math.Cos(a),28.52*Math.Sin(a),1.92*Math.Sin(a));
            Round(AboveFloor(q,size),size,CubGold);
            Round(AboveFloor(q+plane.nose*(size*.36)+plane.side*(.18*size),size*.82),size*.82,CubMilk);
            if(i==46)cubFleckA=q;
            if(i==0)cubFleckB=q;
        }
        Oval(waist,body,13.72,13.41,14.27,CubFur);
        Oval(V.Mix(head,waist,.49),body,12.12,11.54,13.77,CubBib);
        for(int i=-1;i<=1;i++){
            V point=waist+body.Project(12*i,-9,4-3*i*i);
            Tuft(waist,V.Mix(waist,point,.55)+body.nose*7.8,point,6.43,1.16,2.31,i==0?CubCool:CubFur);
            Round(point,2.68,CubAccent);
        }
        SpritesFeet(waist,CubFur,CubBib,cubShow);
        Oval(head,face,18.54,16.51,15.12,CubFur);
        Oval(head+face.Project(0,-2.3,5.26),face,16.34,12.6,11.88,CubBib);
        CubEyes(head,face,7.74,-.42,15.9,.44,3.83);
        CubSmile(head+face.Project(0,-4.2,17.07),face,3.15);
        for(int s=-1;s<=1;s+=2){
            V root=head+face.Project(s*12.1,6.46,-2.53);
            V tip=root+face.Project(s*6.83,14.97+1.6*sway,-5);
            Tuft(root,root+face.Project(s*8.1,7.91,1.11),tip,6.68,.46,1.69,CubFur);
            Round(tip,2.47,CubAccent);
            V cheek=head+face.Project(11.7*s,-4.28,13.52);
            Oval(cheek,face.Turn(.58*s,0,0),3.72,1.73,1.52,CubTip);
        }
        CubStar(head+face.Project(0,9,12.89),face.Turn(0,-.58,.16),4.71,CubGold);
        double arc=Ease.Fraction(t*.207);
        double go=Ease.Window(arc,.136,.333,.443,.585)*cubWake*Ease.Smooth(cubQuiet);
        V tip0=moon+plane.Project(21,24,1);
        V catchPoint=waist+body.Project(25.41,13.65,15.41);
        V flight=V.Quad(tip0,moon+body.Project(45,43,14),catchPoint,go);
        flight+=body.Project(3.22*sway,3.19*Math.Cos(2.31*t),0)*cubWake;
        for(int k=0;k<3;k++){
            V q=V.Mix(flight,tip0,.049*k)+body.Project(1.57+2*k,6+3*k,-3*k);
            Round(q,(2.23-.42*k)*(.49+.51*cubShow),k==0?CubGold:CubAccent);
        }
        CubStar(flight,body.Turn(.26,-.23,.83*sway+3.67*go),6.83,CubGold);
        Round(flight+body.Project(-.29,1.47,3.19),1.57,CubShine);
        cubFleckA=flight;
        headSize=1.03;
        CubClothes(head+face.Project(0,-11.48,2.68),face.Turn(0,.08,0),16.17,.79);
    }
}
#endif
