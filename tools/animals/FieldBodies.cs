using System;

internal sealed partial class Cat
{
    void FieldShape()
    {
        double wake=Ease.Ramp(p.head.y,22,43)*(1-Ease.Limit(p.tuck));
        switch(animal.Guest){
            case GroveKind.Alpaca:
                p.head.y+=10.8*wake;
                p.head.z+=1.6*wake;
                break;
            case GroveKind.Sloth:
                p.look.z+=.061*wake*Math.Sin(beat*1.17);
                break;
            case GroveKind.Platypus:
                p.look.y-=.083*wake;
                break;
        }
    }

    void FieldEar(int s,V root,Axes basis,double scale)
    {
        var k=animal.Guest;
        // Platypuses, sloths and pangolins have no conspicuous pinnae.
        if(k!=GroveKind.Kangaroo && k!=GroveKind.Alpaca)return;
        bool roo=k==GroveKind.Kangaroo;
        double height=animal.Ear*scale*(roo?1.43:1.19);
        root+=face.Project(roo?-.62*s:-1.56*s,0,-1.62)*scale;
        double w=(roo?5.82:4.71)*scale;
        V centerPt=AboveFloor(root+basis.up*(height*.47),w);
        Oval(centerPt,basis,w,height*.61,3.66*scale,GCoat);
        Oval(centerPt+basis.nose*(2.61*scale),basis,w*.69,height*.51,1.58*scale,FEar);
        if(roo)Oval(AboveFloor(centerPt+basis.up*(height*.534),w*.61),basis,
            w*.476,height*.104,2.17*scale,GDetail);
    }

    void FieldTail()
    {
        var k=animal.Guest;
        V root=hips+body.Project(0,2.73,-9.85);
        int tip=look[5]!=0?GTip:GDetail;
        double sweep=p.tiltTip*2.93+Math.Sin(beat*2.13)*animal.Wag;
        if(k==GroveKind.Sloth || k==GroveKind.Alpaca){
            // Small, soft tail tuft. Keep it visible against the rump.
            bool longCoat=k==GroveKind.Alpaca;
            V end=AboveFloor(root+body.Project(2.21+sweep,2.12,-(longCoat?11.2:7.81)),5.86);
            Oval(end,body.Turn(.15,-.49,0),longCoat?6.86:5.94,6.32,longCoat?9.24:5.63,look[5]==0?GLight:GTip);
            if(longCoat){
                for(int i=-1;i<=1;i++)Round(AboveFloor(end+body.Project(i*3.28,1.14,-4.13),4.13),4.51,look[5]==0?GLight:GTip);
            }
            return;
        }
        if(k==GroveKind.Platypus){
            V end=AboveFloor(root+body.Project(19.58+sweep,3.01*p.gesture-16.25,-23.5),4.79);
#if PAW_CARD_LAB
            if(p.shoreSwim>0)end=ShorePaddle(root,end,false);
#endif
            V axis=(end-root).Unit(body.nose*-1);
            V right=body.up.Cross(axis).Unit(body.side);
            Axes frame=new Axes(right,axis.Cross(right),axis);
            Oval(V.Mix(root,end,.53),frame,10.93,5.31,(end-root).Length*.625,PaddleMaterial(root,end,look[5]==0?GShade:GTip));
            Oval(V.Mix(root,end,.28),frame,8.93,5.64,(end-root).Length*.42,GCoat);
            return;
        }
        double fold=Ease.Limit(1-p.tuck*.56);
        if(look.Print==PrintType.Ring)tail[0]=root;
        if(k==GroveKind.Pangolin){
            // Tapering overlapping scales continue from the hips. On a tuck
            // the distal plates fold forward and complete the front ring.
            double u=Ease.Ramp(p.gesture,.11,.91);
            for(int i=0;i<=13;i++){
                double t=i/13.0;
                double radius=11.31*(1-.81*t);
                V travel=V.Quad(root,root+body.Project(18,-11,-32),
                    root+body.Project((30.57+sweep)*fold,-14,-33.5*fold),t);
                // Sweep the tip around the outside of the rolled flank.
                double angle=t*2.78;
                V tucked=root+body.Project(29.15*Math.Sin(angle),-3.1+8.2*t,
                    28.91*(1-Math.Cos(angle)));
                V sweepOut=body.side*(u*(1-u)*76*t*t);
                V pos=AboveFloor(V.Mix(travel,tucked,u)+sweepOut,radius*.76);
                Axes plate=body.Turn(Ease.Mix(-.19-.72*t,Math.PI*.5-angle,u),-.23+.16*u,0);
                Oval(pos,plate,radius,radius*.77,6.36-2.47*t,RingNode(i>=9?tip:i%2==0?FPlate:GCoat,pos,i*2));
                if(look.Print==PrintType.Ring&&i>0)tail[2*i-1]=V.Mix(tail[2*i-2],pos,.5);
            }
            return;
        }
        // Kangaroo tail counterbalances the paired hind feet on the hop.
        V last=root;
        int steps=look.Print==PrintType.Ring?Segments:22;
        for(int j=1;j<=steps;j++){
            double t=j/(double)steps,r=11.43-9.36*t;
            V pos=V.Quad(root,root+body.Project(7,-14,-25),
                root+body.Project(33.8*fold+sweep,-20.4+p.tiltTip*11,-42.9*fold),t);
            pos=AboveFloor(pos,r);
            Line3(last,pos,r,RingNode(t>.74?tip:GCoat,pos,j));last=pos;
        }
    }

    void FieldDetails(double u)
    {
        switch(animal.Guest){
            case GroveKind.Pangolin:Plates(u);break;
            case GroveKind.Sloth:SlothBranch(u);break;
            case GroveKind.Platypus:BillAndWebs(u);break;
            case GroveKind.Alpaca:AlpacaFace(u);break;
            case GroveKind.Kangaroo:Joey(u);break;
        }
    }

    void Plates(double u)
    {
        double bend=Ease.Ramp(u,.41,.86);
        V nose=head+face.Project(0,-4.81,13.65-2.9*bend)*headSize;
        V end=AboveFloor(nose+face.Project(0,-3.1,11.07-4.22*bend)*headSize,3.15);
        Chain(nose,V.Mix(nose,end,.47)+face.up*1.24,end,6.47,2.78,GSoft,9);
        Oval(end+face.nose*1.45,face,2.69,2.22,2.23,GInk);
        // Draw a continuous curved, tiled mantle. It slides over the lowered
        // face as the neck and forequarters draw up underneath the scales.
        V basePt=AboveFloor(V.Mix(hips,chest,.48)+body.Project(0,4,-8.7),18.93);
        double t=Ease.Ramp(u,.13,.92);
        fieldShell=AboveFloor(basePt+body.Project(0,3.73,16.8)*t,19.54+8.3*t);
        double size=20.35+8.71*t;
        Oval(fieldShell,body,size,size*.96,21.6+11.9*t,FScale);
        for(int i=0;i<2;i++){
            V paw=pawCenters[i];
            for(int claw=-1;claw<=1;claw++){
                V at=paw+pawAxes[i].Project(claw*2.63,0,4.1);
                V pt=AboveFloor(at+pawAxes[i].Project(0,-1.4,5.7-Math.Abs(claw)),1.01);
                Chain(at,V.Mix(at,pt,.54)+pawAxes[i].up*1.53,pt,1.44,.58,FClaw,4);
            }
        }
    }

    void SlothBranch(double u)
    {
        V nose=head+face.Project(0,-2.31,17.1)*headSize;
        Oval(nose,face,4.52,3.09,2.55,GInk);
        Oval(nose+face.Project(-1.06,1.22,2.16),face,1.13,.69,.34,GShade);
        if(u>.11){
            double k=Ease.Ramp(u,.11,.85);
            V at=Grip+body.nose*.36;
            var branch=body.Turn(-.07,.11,-.72*p.cradle.y);
            V root=AboveFloor(at-branch.up*(26.55*k),3.5*k);
            V top=at+branch.up*(35*k);
            Line3(root,top,4.81*k,GWood);
            for(int i=-1;i<=1;i+=2){
                V stem=V.Mix(root,top,i>0?.68:.8);
                Axes twig=branch.Turn(.1,.09,-p.cradle.y*(i>0?.98:.21));
                V tip=stem+twig.up*(11.48*k);
                Line3(stem,tip,1.63*k,GWood);
                Oval(tip+twig.up*(3.48*k),twig,3.41*k,6.27*k,1.96*k,GLeaf);
            }
        }
        for(int i=0;i<2;i++){
            int s=1-2*i;
            for(int j=-1;j<=1;j++){
                V a=pawCenters[i]+body.Project(j*2.92,1.41,3.1);
                V b=AboveFloor(a+body.Project(-2.4*s*u,-2.63,3.55),.84);
                Chain(a,a+body.Project(0,2.45,3.27),b,1.59,.68,FClaw,6);
            }
        }
    }

    void BillAndWebs(double u)
    {
        V bill=head+face.Project(0,-4.7,20.64)*headSize;
        Oval(bill,face,10.53,3.54,9.79,FBill);
        Oval(bill-face.up*(1.93+p.mouth*2.29),face,9.98,2.38,9.71,GDetail);
        for(int s=-1;s<=1;s+=2)
            Oval(bill+face.Project(3.31*s,2.87,3.21),face,1.13,.67,1.44,GInk);
        for(int i=0;i<4;i++){
            var axis=pawAxes[i];
            V pad=AboveFloor(pawCenters[i]+axis.nose*3.47,2.32);
            Oval(pad,axis,7.31,2.36,7.32,FWeb);
            for(int j=-1;j<=1;j++){
                var ray=axis.Turn(j*.52,0,0);
                Oval(AboveFloor(pad+ray.nose*5.29,1.63),ray,2.49,1.36,4.42,FWeb);
            }
        }
        if(u<.05)return;
        for(int i=0;i<8;i++){
            int side=(i%2==0)?1:-1;
            double time=Ease.Limit((p.cradle.x-.21-.046*i)*3.15);
            double r=Ease.Window(time,0,.13,.73,1)*u*(1.69+.51*(i%3));
            if(r<.15)continue;
            V pos=head+body.Project(side*(10+time*(28+3*(i%3))),-5+time*(34-53*time)+3.1*(i%2),24.4+time*9.2);
            Round(AboveFloor(pos,r),r,FWater);
            Round(AboveFloor(pos+Axes.Camera.Project(-.37,.47,.69)*r,.4*r),.35*r,GIvory);
        }
    }

    void AlpacaFace(double u)
    {
        // A continuous fleece surface smooths the joints of the longer
        // neck. Keep its outer radius under the scarf or collar.
        V neck=head-chest;
        if(neck.Squared>23*23 && p.tuck<.32){
            V mid=V.Mix(chest,head,.37)+body.Transform(forward)*1.39;
            Line3(mid-neck*.54,mid+neck*.54,15.42+.58*stand,Trunk);
        }
        for(int i=-2;i<=2;i++){
            double fold=look.Hat==HatType.None?1:.55;
            V tuft=head+face.Project(i*6.13,12.05+2.51*fold-.53*i*i,7.73)*headSize;
            Round(tuft,(6.25+.62*Math.Cos(i*2.31))*fold,FFleece);
        }
        V muzzle=head+face.Project(0,-5.88,15.23)*headSize;
        Oval(muzzle,face,8.37,5.1,5.66,FPouch);
        V nose=muzzle+face.Project(0,1.89,5.14);
        Oval(nose,face,2.67,1.53,1.12,GInk);
        V centerPt=nose-face.up*2.28;
        Line3(nose,centerPt,.46,GInk);
        for(int i=-1;i<=1;i+=2){
            V end=centerPt+face.Project(i*3.1,.31,-.1);
            Chain(centerPt,centerPt+face.Project(i*1.82,-1.85-p.mouth,0),end,.58,.38,GInk,7);
        }
        if(u<.04)return;
        for(int j=-1;j<=1;j++){
            Axes blade=face.Turn(.21,.09,-1.73+j*.26+.18*p.cradle.x);
            V end=centerPt+blade.up*((14.3-1.8*Math.Abs(j))*u);
            Line3(centerPt,end,.76*u,GStem);
            Oval(end,blade,1.95*u,5.74*u,.97*u,GLeaf);
        }
    }

    void Joey(double u)
    {
        for(int i=2;i<4;i++){
            var foot=pawAxes[i];
            Oval(AboveFloor(pawCenters[i]+foot.nose*3.43,3.28),foot,6.69,3.45,12.11,FHeel);
        }
        double rise=Ease.Ramp(p.head.y,26,59)*(1-Ease.Limit(p.tuck));
        if(rise<.07)return;
        V pocket=V.Mix(hips,chest,.37)-body.Transform(back)*(15.87*rise);
        Oval(pocket,body,13.48*rise,10.3*rise,7.16*rise,FPouch);
        V rim=pocket+body.Project(0,4.12,2.73)*rise;
        Oval(rim,body,13.17*rise,2.67*rise,4.67*rise,GSoft);
        double peek=Ease.Ramp(u,.15,.9);
        if(peek<.064)return;
        double r=rise*peek*1.13;
        V baby=pocket+body.Project(0,13.42*peek,9.2*peek);
        Axes turn=body.Turn(.17*p.cradle.x,.04,.11*Math.Sin(beat*5.92));
        Oval(baby,turn,8.51*r,7.13*r,6.69*r,GCoat);
        for(int s=-1;s<=1;s+=2){
            var ear=turn.Turn(0,.02,-s*.41);
            V root=baby+turn.Project(5.4*s,5.03,1.6)*r;
            Oval(root,ear,2.54*r,4.57*r,1.52*r,GDetail);
            Oval(root+ear.nose*r,ear,1.44*r,3.29*r,.98*r,GInner);
            V eye=baby+turn.Project(4.01*s,1.19,5.91)*r;
            Round(eye,1.46*r,GInk);
            Round(eye+turn.Project(-.35,.45,1.19)*r,.42*r,FWhite);
            Round(rim+turn.Project(5.44*s,1.83,3.55)*r,1.98*r,GCoat);
        }
        V snout=baby+turn.Project(0,-2.61,6.12)*r;
        Oval(snout,turn,3.12*r,2.14*r,1.92*r,GSoft);
        Round(snout+turn.Project(0,.81,1.67)*r,.97*r,GInk);
    }
}
