#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Local frames use the same depth-tested primitives and ground plane
    // as the wardrobe. A swinging ear can pass behind a hat or in front
    // of the shoulder, just as a loose tail can hide a far-side foot.
    void BuildHome(){
        HomePalette();
        HomeTorso();
        for(int i=0;i<4;i++)HomeLeg(i);
        HomeTail();
        var f=new WearFrame(this,head,face,headSize);
        double width=home==CardHome.Samoyed||home==CardHome.Fold||home==CardHome.Wombat?21.35:
                     home==CardHome.Dachshund||home==CardHome.Sphynx||home==CardHome.Tapir||
                     home==CardHome.Badger||home==CardHome.Wolf?18.92:20.35;
        double deep=home==CardHome.Pug||home==CardHome.Persian?15.44:16.78;
        f.Oval(0,0,0,width,16.47,deep,Skull);
        if(home<=CardHome.Pug)HomeDog(f);
        else if(home<=CardHome.Jerboa)HomeSmall(f);
        else if(home<=CardHome.Donkey)HomeZooFace(f);
        else if(home<=CardHome.Bengal)HomeDomesticFace(f);
        else if(home<=CardHome.Wolf)HomeWildFace(f);
        else HomeForestFace(f);
        Garment();
        yarnRadius=0;
        if(p.stretch>.06){
            yarnRadius=10.2*Ease.Ramp(p.stretch,.06,.42);
            yarnPos=AboveFloor(Place(new V(0,yarnRadius+.2,43.2)),yarnRadius);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
    }

    // A push-off can put the animated knee below the plane of contact.
    // Squash only the lower half of the volume in that case, preserving the
    // top of the thigh and its connection to the socket.
    void HomeMuscle(V centerPt,double r,int part){
        double altitude=centerPt.Dot(Axes.Camera.up)-p.offset.y;
        if(altitude>=r+.63){Round(centerPt,r,part);return;}
        double half=Ease.Bound((altitude+r-.63)*.5,r*.34,r);
        double width=r+.11*(r-half);
        Oval(centerPt+Axes.Camera.up*(half+.63-altitude),Axes.Camera,width,half,width,part);
    }

    void HomeTorso(){
        double thick=house.Chest*(1-.17*p.tuck);
        V curve=Place(spine*2-(p.hips+p.chest)*.5);
        int pieces=home==CardHome.Dachshund?14:10;
        for(int j=0;j<=pieces;j++){
            double u=(double)j/pieces;
            double r=thick*(1+.15*(1-u)*stand-.075*u+.06*Math.Sin(5.9*u));
            if(home==CardHome.Cavy || home==CardHome.Tapir || home==CardHome.Wombat)r+=1.46*Math.Sin(u*Math.PI);
            if(home==CardHome.Marmot)r*=1.12-.24*u;
            V q=V.Quad(hips,curve,chest,u);
            HomeMuscle(q,r,Trunk);
        }
        int neckSteps=home==CardHome.Camel?15:7;
        for(int j=1;j<neckSteps;j++){
            double u=j/(double)neckSteps;
            V q=V.Mix(chest,head,u)+body.nose*(1.38*Math.Sin(Math.PI*u));
            HomeMuscle(q,Ease.Mix(thick*.92,home==CardHome.Sphynx?8.21:home==CardHome.Camel?8.33:11.89,u),Trunk);
        }
        var shoulders=new WearFrame(this,chest,body,1);
        if(stand>.05)
            HomeMuscle(chest+body.Project(0,-3.82,5.32)*stand,thick*.94,Trunk);
        if(home==CardHome.Poodle){
            for(int i=0;i<10;i++){
                double phi=i*Ease.Tau/10;
                shoulders.Dot(12*Math.Cos(phi),2.8+1.5*Math.Sin(2*phi),11.6*Math.Sin(phi),4.57,HmCoat);
            }
        }
        if(home==CardHome.Retriever || home==CardHome.Samoyed){
            double length=home==CardHome.Samoyed?9.2:7.3;
            for(int s=-1;s<=1;s+=2)for(int i=0;i<4;i++){
                var lockOfHair=shoulders.Turn(s*(.19+i*.36),-.22,s*.18);
                lockOfHair.Oval(0,1.4,13.91,5.17,length-i*.55,4.1,i<=1?HmBib:HmSoft);
            }
        }
        if(home==CardHome.Glider)HomeSails();
        if(home>CardHome.Wolf)HomeForestTorso();
        else if(home>CardHome.Donkey)HomeNeighborTorso();
        else if(home>CardHome.Jerboa)HomeZooTorso();
    }

    void FitHomeCollar(ref V at,ref double radius,double shrink){
        // Sample the same profile as the neck at the garment attachment.
        // Let the band graze the coat, including ruffs and long cheek fur.
        double end=home==CardHome.Sphynx?8.21:11.89;
        double fit=Ease.Mix(house.Chest*.92,end,.295)+4.4;
        switch(home){
            case CardHome.Spitz:case CardHome.Persian:case CardHome.Sheepdog:case CardHome.Collie:
            case CardHome.Retriever:case CardHome.Samoyed:case CardHome.Husky:case CardHome.Wolf:
                fit=Math.Max(19.48,house.Chest+4.26);break;
            case CardHome.Poodle:case CardHome.Bichon:fit+=1.29;break;
            case CardHome.Papillon:case CardHome.Lynx:case CardHome.Pony:fit+=1.76;break;
            case CardHome.Bear:case CardHome.Mole:fit+=1.49;break;
            case CardHome.Cavy:case CardHome.Wombat:case CardHome.Marmot:fit+=1.31;break;
        }
        radius=fit*shrink;
        at+=body.nose*(1.09*shrink);
    }

    void HomeLeg(int i){
        bool front=i<2;
        double side=i%2==0?1:-1;
        double mass=(house.Chest/15.7)*(front?.94:1.06);
        if(home==CardHome.Jerboa && !front)mass*=1.31;
        if(home==CardHome.Glider&&front)mass*=.81;
        if(home==CardHome.Marmot&&front)mass*=.74;
        if(home==CardHome.Pony)mass*=.86;
        if(home==CardHome.Bear)mass*=1.12;
        V a=V.Mix(mounts[i],front?chest:hips,front?.47:.3);
        V b=paws[i];
        V bend=V.Mix(a,b,.5)+(knees[i]-V.Mix(a,b,.5))*(home==CardHome.Dachshund?.72:1.24);
        if(home==CardHome.Marmot && front){
            double carry=homeAct*(1-homeHop);
            V wrist=chest+body.Project(side*5.59,-4.27,21.41);
            b=V.Mix(b,wrist,carry);
            pawCenters[i]=V.Mix(pawCenters[i],wrist+body.Project(-.9*side,.13,1.33),carry);paws[i]=b;
            bend=V.Mix(bend,chest+body.Project(side*20.64,-9.72,20.36),carry);
        }
        if(home==CardHome.Jerboa && front && CardSeconds<0){
            // Release the active wrist progressively as it approaches the
            // cheek. The other forepaw stays folded through a running leap.
            double hand=i==0?p.slapL:p.slapR;
            double raised=Ease.Ramp(p.Foot(i).y,10,34)*(1-homeStride);
            double use=Ease.Limit(raised+2.43*hand+Math.Max(0,side*p.groom)*1.43+p.gesture);
            use=Math.Max(use,i==0?homeReachL:homeReachR);
            double carry=homeWake*(1-Ease.Smooth(use));
            V wrist=chest+body.Project(side*6.15,-4.4+1.79*homeLift,12.9+1.4*homeLift);
            b=V.Mix(b,wrist,carry);
            pawCenters[i]+=b-paws[i];paws[i]=b;
            bend=V.Mix(bend,chest+body.Project(side*13.4,-6.86,3),carry);
        }
        int steps=(int)Ease.Bound((a-b).Length*.58,9,23);
        for(int j=0;j<=steps;j++){
            double u=(double)j/steps;
            double r=mass*(4.29+(front?5.91:8.53)*Math.Pow(1-u,1.72));
            if(home==CardHome.Poodle && u>.65)r*=.79;
            HomeMuscle(V.Quad(a,bend,b,u),r,u<.27?Trunk:Leg+i);
        }
        double width=home==CardHome.Dachshund?4.78:home==CardHome.Glider||home==CardHome.Jerboa?3.89:5.63;
        double sole=home==CardHome.Jerboa&&!front?11.26:home==CardHome.Cavy?5.13:7.08;
        var foot=new WearFrame(this,pawCenters[i],pawAxes[i],1);
        foot.Oval(0,0,0,width,4.16,sole,Tip+i);
        if(home>CardHome.Wolf)HomeForestPaw(foot,i);
        else if(home>CardHome.Donkey)HomeNeighborPaw(foot,i);
        if(home==CardHome.Sheepdog)foot.Oval(0,3.67,-1.42,7.67,6.41,7.43,HmBib);
        if(home==CardHome.Camel||home==CardHome.Donkey)foot.Oval(0,-.03,.88,width+.17,3.93,6.27,HmMark);
        if(home==CardHome.Poodle){
            var pom=new WearFrame(this,V.Mix(b,bend,.27),body,1);
            pom.Dot(0,.5,0,6.55,HmPatch);
            for(int j=0;j<5;j++)pom.Turn(j*Ease.Tau/5,0,0).Dot(0,1.1,4.59,2.89,HmPatch);
        }
        if(home==CardHome.Samoyed || home==CardHome.Fold || home==CardHome.Schnauzer)
            for(int j=-1;j<=1;j++)foot.Oval(j*2.88,-.23,4.5,2.32,2.59,3.16,Tip+i);
    }

    void HomeTail(){
        if(home==CardHome.Cavy)return;
        double t=homeClock,wag=homeWag,still=1-homeWake;
        double sign=HomeTailSide;
        var baseFrame=new WearFrame(this,hips+body.Project(0,3.8,-house.Chest*.68),body,1);
        if(home==CardHome.Corgi || home==CardHome.Tapir){
            bool bob=home==CardHome.Corgi;
            var tuft=baseFrame.Turn(-wag*.64,0,0);
            tuft.Oval(0,3.6,-3.62,bob?6.39:2.51,bob?6.02:4.48,bob?6.68:2.77,HmCoat);
            if(bob)tuft.Dot(0,4.87,-7.54,3.75,HmBib);
            return;
        }
        if(home==CardHome.Pug || home==CardHome.Samoyed){
            bool snow=home==CardHome.Samoyed;
            var curl=baseFrame.Turn(.24*wag,.36*still,.15*wag);
            double a=snow?14.14:7.23,b=snow?12.65:6.64;
            double width=sign*(snow?14.6+4.1*wag:6.15);
            ArcBasis(curl,a,b,snow?4.73:5.88,width,HmCoat,snow?HmBib:HmPatch);
            for(int j=0;j<=28;j++){
                double u=j/28.0;
                double angle=u*(snow?4.73:5.88);
                double r=snow?6.72+3.26*Math.Sin(u*Math.PI)-u*3.12:4.27-u*1.45;
                curl.Dot(width*u,a*(1-Math.Cos(angle)),-b*Math.Sin(angle),r,u>(snow?.78:.71)?HmLoopTip:HmLoop);
            }
            return;
        }
        if(home>CardHome.Wolf){HomeForestTail(baseFrame);return;}
        if(home>CardHome.Donkey){HomeNeighborTail(baseFrame);return;}
        if(home>CardHome.Jerboa){HomeZooTail(baseFrame);return;}
        if(home>CardHome.Pug){HomeSmallTail(baseFrame);return;}
        bool flow=home==CardHome.Retriever;
        bool tiny=home==CardHome.Schnauzer;
        bool upright=home==CardHome.Beagle||tiny||home==CardHome.Poodle;
        double length=tiny?18.8:upright?28.6:flow?41.7:36.6;
        double bend=.21*wag+sign*(.16+.65*stand);
        var tailFrame=baseFrame.Turn(-bend-(flow?.46*wag:.23*wag),0,0);
        V root=new V(0,0,0),middle=new V(0,upright?10:1,-length*.69);
        V point=new V(1.48*wag,((upright?.99:flow?.43:.47)+.09*Math.Sin(t*3))*length,-length*(upright?.43:1));
        point.y=Ease.Mix(point.y,-5,still);point.x+=still*length*.61*sign;
        int count=flow?25:20;
        for(int j=0;j<=count;j++){
            double u=(double)j/count;
            V at=V.Quad(root,middle,point,u);
            double r=flow?4.68+2.94*Math.Sin(u*Math.PI)-u*2.87:4.1-u*2.1;
            if(home==CardHome.Poodle)r=2.67;
            int dye=home==CardHome.Beagle?(u>.63?HmBib:HmMark):HmCoat;
            at=V.Mix(at,new V(sign*length*.88*Math.Sin(2.31*u),-6*u,-length*.48*Math.Sin(4.39*u)),still);
            tailFrame.Dot(at.x,at.y,at.z,r,dye);
            if(flow && j%3==0 && u>.11 && u<.95){
                double w=Math.Sin(u*Math.PI);
                tailFrame.Move(at.x,at.y-3.44*w,at.z).Turn(0,.43,.13)
                    .Oval(0,0,0,2.18+1.68*w,2.11+6.32*w,2.55+1.38*w,HmSoft);
            }
            if(j==count)point=at;
        }
        if(home==CardHome.Poodle){
            var tip=tailFrame.Move(point.x,point.y,point.z);
            tip.Dot(0,0,0,7.55,HmPatch);
            for(int i=0;i<5;i++)tip.Turn(i*Ease.Tau/5,0,0).Dot(0,1,5.19,3.57,HmPatch);
        }
    }
}
#endif
