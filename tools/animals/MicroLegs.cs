using System;

internal sealed partial class Cat
{
    void HermitBody()
    {
        double hide=Ease.Limit(p.earR);
        microShell=AboveFloor(hips+body.Project(0,8.52,-1.61),21.68);
        Oval(microShell,body,21.74,21.35,22.63,MicroShell);
        V opening=microShell+body.Project(0,-5.11,13.85);
        Oval(opening,body,20.45,15.67,6.83,WTip);
        Oval(opening+body.nose*2.14,body,18.94,13.24,6,WDetail);
        Oval(chest,body,15.23,11,13.58,MicroAbdomen);
        Chain(chest,V.Mix(head,chest,.41),head,11.1,8.85,MicroLeg,7);
        for(int i=0;i<2;i++){
            int s=1-2*i;
            V rear=paws[i+2];
#if PAW_CARD_LAB
            rear=HermitStep(rear,s);
#endif
            for(int j=-1;j<=1;j++){
                bool outer=j!=0;
                V q=outer?rear:Place(new V(23.6*s,0,-6));
                V centerPt=Place(new V(23*s,1.45,-6));
                if(!outer)q=AboveFloor(q-(rear-centerPt),1.65)+body.up*Math.Max(0,(paws[3-i]-centerPt).Dot(body.up)-1.45);
                q+=body.Project(1.86*s,0,8.65*j);
                V from=hips+body.Project(10.51*s,-4.4,6*j);
                V knee=from+body.Project((11.7-2.5*hide)*s,2.41,3.3*j);
                V end=AboveFloor(q+body.side*(s*(4.4-7*hide)),1.4);
                Line3(from,knee,3.23,MicroLeg);
#if PAW_CARD_LAB
                HermitShin(knee,knee+body.Project(6.1*s,-3.57,0),end);
#else
                Chain(knee,knee+body.Project(6.1*s,-3.57,0),end,3.31,.86,MicroLeg,7);
#endif
                Round(end,1.72,WFoot);
            }
            double reach=i==0?p.slapL:p.slapR;
            V shoulder=chest+body.side*(10*s);
            V claw=AboveFloor(paws[i],8.87);
            V hinge=V.Mix(shoulder,claw,.57)+body.Project(s*5.92,-2.7,-4.5);
            Chain(shoulder,hinge,claw,3.95,4.18,MicroLeg,8);
            double cradle=Ease.Limit(p.stretch);
            Axes axis=body.Turn(s*Ease.Mix(.63,-.535,cradle),
                Ease.Mix(-.84-.13*hide+.63*reach,-.06,cradle),s*Ease.Mix(-.55,-.17,cradle));
            double size=i==0?1:.86;
            Oval(claw,axis,7.89*size,7.1*size,7.62*size,MicroClaw);
            double aperture=1.15-.71*reach-.45*hide+.32*Math.Sin(beat*4.54+i);
            for(int j=-1;j<=1;j+=2){
                V root=claw+axis.Project(0,j*4.36,3.4)*size;
                V bend=claw+axis.Project(0,j*(7.52+aperture),10.31)*size;
                V tip=claw+axis.Project(0,j*(1.16+2.12*aperture),14.65)*size;
                Chain(root,bend,tip,3.46*size,1.19*size,MicroClaw,8);
                Round(tip,1.45*size,WSoft);
            }
            paws[i]=claw;
        }
    }

    void ChameleonBody()
    {
        V centerPt=V.Mix(chest,hips,.49);
        Oval(centerPt,body,12.52,15.47,20.6,MicroAbdomen);
        Chain(chest,V.Mix(chest,head,.42),head,10.79,10.2,MicroAbdomen,7);
        for(int j=-3;j<=3;j++)
            Round(centerPt+body.Project(0,15.2-.44*j*j,4.5*j),2.5,WDetail);
        // A muscular tail turns into a narrow spiral in its own vertical plane.
        V dir=(body.nose*-1+body.side*(.58+.17*p.cradle.x)).Unit(body.side);
        V root=hips,prev=root;
        double pulse=1+.045*Math.Sin(beat*3.8)+p.gesture*.13;
        for(int j=1;j<=42;j++){
            double t=j/42.0;
            double r=(16.47-14.8*t)*pulse;
            double a=-2.01+t*Ease.Tau*1.55;
            V point=hips+dir*(21.87+Math.Cos(a)*r)+body.up*(8.98+Math.Sin(a)*r);
            point=V.Mix(root,point,Ease.Ramp(t,0,.16));
            double w=5.46-3.81*t;
            point=AboveFloor(point,w);
            int id=t>.67?WTip:MicroScale;
            Line3(prev,point,w,id);
            Round(point,w,id);prev=point;
        }
        for(int i=0;i<4;i++){
            int s=(i%2==0?1:-1);
            V from=(i<2?chest:hips)+body.side*(s*7.8);
            V foot=AboveFloor(paws[i],2.01);
            V bend=V.Mix(from,foot,.51)+body.Project(s*8.53,3.29,i<2?-6.77:6.77);
            Line3(from,bend,3.84,MicroLeg);Line3(bend,foot,2.76,MicroLeg);
            Oval(foot,body,3.88,2.06,4.24,WFoot);
            for(int j=-1;j<=1;j+=2){
                V toe=AboveFloor(foot+body.Project(3.72*s,-.42,4.36*j),1.25);
                Line3(foot,toe,1.82,WFoot);
            }
        }
    }

    void MantisBody()
    {
        V anchor=V.Mix(hips,chest,.16);
        Oval(anchor,body.Turn(0,-.17,0),9.85,9.46,19.8,MicroAbdomen);
        Oval(anchor-body.up*2.9,body.Turn(0,-.18,0),9.1,7.3,18.8,WSoft);
        Line3(anchor,chest,7.85,MicroLeg);
        Chain(chest,V.Mix(chest,head,.49),head,7.26,5.8,MicroLeg,7);
        for(int i=0;i<2;i++){
            int s=1-2*i;
            Axes wing=body.Turn(s*.11,-.27,s*.19);
            V at=anchor+body.Project(s*5.8,5.51,-3.27);
            Oval(at,wing,6.23,4.34,19.89,MicroWing);
            Line3(at+wing.Project(0,3.77,13.16),at+wing.Project(0,2.58,-15),.88,WTip);
            V rear=paws[i+2];
            V mirror=paws[3-i];
            for(int j=0;j<2;j++){
                V from=(j==0?chest:hips)+body.side*(5.29*s);
                V foot=j==0?mirror+body.Project(46*s,0,19.3):rear;
                foot=AboveFloor(foot,1.38);
                V knee=V.Mix(from,foot,.59)+body.Project(4.12*s,9.65,j==0?-1.8:-7.53);
                Line3(from,knee,2.11,MicroLeg);
                Line3(knee,foot,1.48,WDetail);
                if(look.Variety>0)Oval(V.Mix(knee,foot,.53),body.Turn(0,.58,-s*.39),3.74,6.28,2.34,look.Variety==2?WSoft:MicroWing);
                Line3(foot,AboveFloor(foot+body.Project(3.21*s,0,3.67),1.17),1.39,WFoot);
            }
            V mount=chest+body.side*(7.6*s);
            V end=AboveFloor(paws[i],2.84);
            V elbow=V.Mix(mount,end,.52)+body.Project(5.52*s,-8.04,-1.83);
            V wrist=end+body.Project(3.5*s,7.86,-1.62);
            Line3(mount,elbow,2.29,MicroLeg);
            Line3(elbow,wrist,3.15,MicroLeg);
            if(look.Variety>0)Oval(V.Mix(elbow,wrist,.62),body.Turn(0,.44,-s*.31),4.71,6.91,2.56,look.Variety==2?WSoft:MicroWing);
            V tip=AboveFloor(end+body.Project(-s*2.77,-4.66,4.51),1.24);
            Chain(wrist,wrist+body.Project(-s*3.71,-4,7.2),tip,2.7,.87,WFoot,9);
            for(int j=0;j<3;j++){
                V saw=V.Mix(elbow,wrist,.26+.17*j);
                Line3(saw,saw+body.Project(-s*1.46,.16,3.59),.74,WTip);
            }
        }
    }
}
