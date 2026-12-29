using System;

internal sealed partial class Cat
{
    void MeadowDetails(double u)
    {
        switch(animal.Guest){
            case GroveKind.Lion:
                Mane(u,false);break;
            case GroveKind.Sheep:
                Mane(u,true);
                for(int row=0;row<3;row++)for(int j=0;j<9;j++){
                    double a=j*Ease.Tau/9+row*.39;
                    V axis=body.side*Math.Cos(a)+body.Transform(back)*Math.Sin(a);
                    V pos=V.Mix(hips,chest,.04+.347*row)+axis*(14.31+1.36*u);
                    Round(AboveFloor(pos,5.51),6.29+.67*u,GSoft);
                }
                break;
            case GroveKind.Elephant:TrunkWave(u);break;
            case GroveKind.Giraffe:case GroveKind.Cow:case GroveKind.Pig:
                FarmFace(u);break;
            case GroveKind.Beaver:
                for(int s=-1;s<=1;s+=2){
                    V at=head+face.Project(s*1.73,-8.1-p.mouth,17.2)*headSize;
                    Oval(at,face,1.65,2.91,1.27,GIvory);
                    for(int j=0;j<2;j++){
                        V whisker=head+face.Project(6.24*s,-5.25-1.8*j,16.2)*headSize;
                        Line3(whisker,whisker+face.Project(9.76*s,1.3-j*2.75,-1.1),.4,GEdge);
                    }
                }
                break;
            case GroveKind.Woodpecker:
                for(int j=-1;j<=1;j++){
                    V start=head+face.Project(4.52*j,12.73,-5.93)*headSize;
                    V tip=start+face.Project(2.43*j,8.46-2.33*Math.Abs(j),-9.2);
                    Chain(start,V.Mix(start,tip,.43)+face.up*2.46,tip,5.07,.96,GCrimson,8);
                }
                if(u>.035){
                    double emerge=Ease.Ramp(u,0,.75);
                    V floor=hips+body.nose*57.6;
                    floor+=Axes.Camera.up*(p.offset.y-floor.Dot(Axes.Camera.up));
                    double radius=6.73*emerge;
                    V low=floor+Axes.Camera.up*radius;
                    V high=floor+Axes.Camera.up*(53.1*emerge);
                    Line3(low,high,radius,GWood);
                    Oval(high+Axes.Camera.up*radius*.77,body,5.34*emerge,2.49*emerge,4.51*emerge,GGold);
                    for(int j=-1;j<=1;j+=2){
                        V bark=body.side*(j*radius*.89)+body.nose*(radius*.43);
                        Line3(V.Mix(low,high,.19)+bark,V.Mix(low,high,.56+.15*j)+bark,.87*emerge,GGold);
                    }
                }
                break;
            case GroveKind.Peacock:TrainFan(u);break;
        }
    }

    void Mane(double u,bool wool)
    {
        int count=wool?18:14;
        V centerPt=head-face.nose*(wool?4.82:6.44);
        double fluff=u*(1.27+.73*Math.Sin(beat*21));
        for(int j=0;j<count;j++){
            double angle=Ease.Tau*j/count;
            double x=Math.Cos(angle),y=Math.Sin(angle);
            V norm=face.side*x+face.up*y;
            V from=centerPt+face.Project(x*16.86,y*13.81,0)*headSize;
            double len=(wool?2.72:6.18)+fluff;
            V pos=from+norm*len;
            if(wool){
                Round(AboveFloor(pos,5.86),6.41+fluff*.31,GSoft);
            }else{
                int id=j%3==1?GShade:GDetail;
                Oval(AboveFloor(pos,6.43),face.Turn(0,0,angle),8.95,7.65,7.21,id);
                V point=AboveFloor(pos+norm*11-face.up*4.07,1.21);
                Chain(pos,V.Mix(pos,point,.51)+face.side*2.26,point,6.05,1.23,id,6);
            }
        }
        if(wool){
            for(int j=-2;j<=2;j++){
                V tuft=head+face.Project(j*5.99,15.18-.54*j*j,5.93)*headSize;
                Round(tuft,5.41+fluff*.35,GSoft);
            }
        }
    }

    void TrunkWave(double u)
    {
        // Integrate a bending centreline. The nose curls from the tip while
        // the base stays attached between the tusks, even when the head nods.
        double droop=Ease.Ramp(p.head.y,15,44);
        V q=head+face.Project(0,-2.72,15.72)*headSize;
        double side=.87+.16*Math.Sin(beat*7);
        for(int j=0;j<=20;j++){
            double t=j/20.0;
            double angle=t*t*(.55+2.01*u)+u*.37;
            double x=side*Math.Sin(angle)+.078*Math.Sin(beat*3+t*4);
            double y=-Math.Cos(angle)*(.65+.35*droop);
            double z=.27+.36*t+.31*(1-droop);
            double radius=6.18-2.83*t+.47*Ease.Ramp(t,.83,1);
            q=AboveFloor(q+face.Project(x,y,z)*(1.35+.44*u),radius);
            Round(q,radius,GCoat);
        }
        for(int s=-1;s<=1;s+=2){
            Round(q+face.Project(s*1.25,.64,3.23),.85,GShade);
            V root=head+face.Project(s*6.97,-6,14.87)*headSize;
            Chain(root,root+face.Project(s*1.21,-5.41,3.59),
                AboveFloor(root+face.Project(s*2.14,-4.32,7.58),1.28),1.95,.62,GIvory,6);
        }
    }

    void FarmFace(double u)
    {
        bool pig=animal.Guest==GroveKind.Pig,cow=animal.Guest==GroveKind.Cow;
        double munch=u*Math.Sin(beat*(pig?16:11));
        double depth=pig?5.77:5.93;
        double width=pig?8.77:11.27;
        V snout=head+face.Project((pig?0:1.62)*munch,-5.62+.72*munch,16.68+u*.9)*headSize;
        Oval(snout,face,width,pig?5.5:6.47,depth,pig?GInner:cow?GBlush:GSoft);
        for(int s=-1;s<=1;s+=2){
            V hole=snout+face.Project(s*(pig?3.08:4.18),1.33,depth-.35);
            Oval(hole,face.Turn(0,0,.28*s),pig?1.17:.94,pig?2.1:1.47,1.02,pig?GDetail:GEdge);
            if(pig)continue;
            double h=(1-.53*p.tuck)*headSize;
            V root=head+face.Project(9.25*s,12,-2)*headSize;
            V end=root+face.Project(s*(cow?7.88:2.05),cow?9.86:11.83,-.7)*h;
            Chain(root,root+face.Project(s*(cow?6.95:1),3.5,0)*h,end,(cow?3.74:2.27)*h,
                (cow?1.12:1.75)*h,cow?GGold:GCoat,8);
            if(!cow)Round(end,3.51*h,GDetail);
        }
        if(pig)return;
        V lips=snout+face.Project(0,-2.51,depth-.28);
        Oval(lips,face,2.71,.49+p.mouth*1.79,.49,GEdge);
        if(u>.16){
            double size=Ease.Ramp(u,.16,.64);
            V sprig=face.Project(12,1.38+3*munch,1.72)*size;
            Line3(lips,lips+sprig,.71*size,GStem);
            for(int j=0;j<2;j++){
                Axes a=face.Turn(.21,.2,j==0?-2.13+.26*munch:-.89+.24*munch);
                V at=lips+sprig*(.69+.26*j)+a.up*(3.84*size);
                Oval(at,a,(cow?1.58:2.94)*size,6.15*size,.84*size,GLeaf);
            }
        }
    }

    void TrainFan(double u)
    {
        if(look.Hat==HatType.None)for(int j=-1;j<=1;j++){
            V start=head+face.Project(j*1.25,14.22,-2.55)*headSize;
            V tuft=start+face.Project(j*4.63,9.24-1.46*Math.Abs(j),-2.31);
            Line3(start,tuft,.87,GEdge);Round(tuft,2.45,GTeal);
        }
        V root=hips+body.Project(0,4,-10);
        // Closed feathers point behind the feet. Opening lifts them first
        // and then fans them out, keeping the eye spots on the feather plane.
        double high=Ease.Ramp(u,0,.75);
        double wide=Ease.Ramp(u,.18,1);
        double w=(.176+1.09*wide);
        for(int j=-7;j<=7;j++){
            double a=j*w/7.0+.015*u*Math.Sin(beat*12.74+j*.55);
            double radius=32+34*high+3.1*(j%2==0?1:0);
            V direction=body.Project(Math.Sin(a),Math.Cos(a)*high,-Math.Cos(a)*(1.02-.78*high));
            V tip=AboveFloor(root+direction*radius,5.35);
            V forward=(tip-root).Unit(body.up);
            V right=forward.Cross(body.nose).Unit(body.side);
            Axes basis=new Axes(right,forward,right.Cross(forward));
            V front=basis.nose;
            if(front.Dot(body.nose)<0)front=front*-1;
            double r=2.22+4.34*wide;
            Oval(V.Mix(root,tip,.56),basis,r,(tip-root).Length*.553,1.67,j%2==0?GTeal:GWing);
            V spot=tip+front*1.2;
            Oval(spot,basis,.94*r,7.16,1.7,GGold);
            Oval(spot+front*.9,basis,.76*r,5.79,1.68,GTeal);
            Oval(spot+front*1.69-forward*.88,basis,.49*r,3.58,1.29,GTailEye);
        }
    }
}
