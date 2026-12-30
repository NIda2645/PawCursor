using System;

internal sealed partial class Cat
{
    // IDs 1..62 are shared with the original surface and accessory renderer.
    const int WDetail=65, WEye=66, WBlack=67, WLight=68, WFoot=69, WTip=70, WSmile=71, WSoft=72,
        WFlesh=73,WGlove=74,WBoot=75,WStripe=76,WTrim=77,WLabel=78,WWing=79,WCover=80;
    bool IsWild{get{return animal!=null&&animal.Muzzle==MuzzleType.Smooth;}}
    bool Pear{get{return animal!=null&&animal.Gait==GaitType.Pear;}}
    bool Insect{get{return animal!=null&&(animal.Gait==GaitType.Bee||animal.Gait==GaitType.Ladybird||animal.Gait==GaitType.Butterfly);}}
    void WildSolve(){
        // Poses are local, so the same user gesture rotates the contact points,
        // clothes and pigment axes together through a full turn.
        squish=Ease.Bound(1+(p.scale-1)*.65,.828,1.138);
        wide=1/Math.Sqrt(squish);
        Axes camera=Pear?Axes.Camera.Turn(0,-.233,0):Axes.Camera;
        body=camera.Turn(p.yaw,p.pitch,p.roll);
        center=Axes.Camera.Transform(p.offset)+camera.up*p.pivot;
        face=body.Turn(p.look.x*(Pear?.55:.81),p.look.y-(Pear?.082:.13),p.look.z*(Pear?.44:.79));
        headSize=Pear?.652:Insect?.77:animal.Gait==GaitType.Slither?.806:animal.Gait==GaitType.Creep?.824:1.017;
        hips=Place(p.hips);chest=Place(p.chest);head=Place(p.head);
        double lift=p.offset.y-Math.Min(hips.Dot(camera.up)-(Pear?19:8),Math.Min(chest.Dot(camera.up)-(Pear?13:8),head.Dot(camera.up)-(Pear?10:12)));
        if(lift>0){
            V d=camera.up*lift;
            center+=d;head+=d;chest+=d;hips+=d;
        }
        V delta=p.chest-p.hips;
        length=Math.Max(1,delta.Length);forward=delta.Unit(V.Z);
        across=V.Y.Cross(forward).Unit(V.X);back=forward.Cross(across).Unit(V.Y);
        stand=Pear?1:0;
        for(int i=0;i<4;i++){
            var loc=p.Foot(i);
            V pt=Place(loc);
            double floor=(Pear&&i<2?3.32:1.45)+p.offset.y;
            pt+=camera.up*Math.Max(0,floor-pt.Dot(camera.up));
            pawCenters[i]=paws[i]=pt;
            mounts[i]=i<2?chest:hips;
            knees[i]=V.Mix(pt,mounts[i],.5);
            pawAxes[i]=body;
        }
    }
    void WildBuild(){
        yarnRadius=0;
        if(Pear)MilkFrog();
        else LittleBuild();
        Garment();
        if(Grove.Swimmer(animal.Guest)){MarineBubble();return;}
        if(p.stretch>.06){
            yarnRadius=9.45*Ease.Ramp(p.stretch,.06,.42);
            yarnPos=AboveFloor(Place(new V(0,yarnRadius+.2,44)),yarnRadius);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
    }
    void WildCollar(ref V pos,ref Axes collar,ref double r,ref double s,ref V front,ref V axis,ref V side){
        if(Grove.Marine(animal.Guest)){MarineCollar(ref pos,ref collar,ref r,ref s,ref front,ref axis,ref side);return;}
        if(Pear){
            pos=V.Mix(chest,head,.266);
            s=.682;
            r=15.37;
        }else{
            double k=Insect?.31:.37;
            if(animal.Gait==GaitType.Slither)k=.29;
            pos=V.Mix(chest,head,k);s=Insect?.61:.71;
            r=Insect?12.7:animal.Gait==GaitType.Slither?11.4:animal.Gait==GaitType.Creep?13.7:17.77;
            if(!Insect){
                axis=V.Mix(axis,body.up,.23).Unit(body.up);
                side=body.side.Reject(axis).Unit(body.side);
                front=axis.Cross(side).Unit(body.nose);
                collar=new Axes(side,axis,front);
            }
        }
    }
    void Chain(V start,V middle,V end,double root,double tip,int material,int samples){
        for(int i=0;i<=samples;i++){
            double t=i/(double)samples;
            Round(V.Quad(start,middle,end,t),Ease.Mix(root,tip,t),material);
        }
    }
    void Line3(V a,V b,double radius,int code){
        V axis=(b-a).Unit(body.up);
        V side=body.side.Reject(axis).Unit(body.up.Reject(axis).Unit(body.nose));
        Oval((a+b)*.5,new Axes(side,axis,axis.Cross(side)),radius,(b-a).Length*.5+radius,radius,code);
    }
    int WildPaint(V q,int id,double shade){
        int c;
        switch(id){
            case WEye:c=iris;break;
            case WSmile:case WBlack:return pupil;
            case WLight:return RGB(0xfffdf3);
            case WDetail:c=patternPaint;break;
            case WFoot:c=animal.Guest==GroveKind.Firefly&&look[4]==0?Blend(fur,RGB(0x566776),.66):footPaint;break;
            case WTip:c=tipPaint;break;
            case WSoft:c=bellyPaint;break;
            case WStripe:c=fur;break;
            case WTrim:c=Blend(patternPaint,bellyPaint,.58);break;
            case WLabel:c=overlayPaint;break;
            default:c=Pear?PearColour(q,id):LittleColour(q,id);break;
        }
        if(look.Variety!=0 && id!=WEye && id!=WLabel && (look.Print==PrintType.Natural || c!=overlayPaint))
            c=CoatMark(q,id,c);
        double k=Pear?.31:.247;
        if(id==WEye)k*=.76;
        return Blend(c,shade>0?RGB(0xfffcdf):look.Variety==0?animal.Edge:seam,Math.Abs(shade)*k);
    }
}
