using System;

internal sealed partial class Cat
{
    // A moving wrist may cross a cheek even with safe key poses. Project it
    // along the moving contact normal. For the rear foot that normal points
    // round the outside of the ear, not down the length of the spine.
    static double EggDistance(V point,V size){
        return Math.Sqrt(point.x*point.x/(size.x*size.x)+point.y*point.y/(size.y*size.y)+point.z*point.z/(size.z*size.z));
    }
    static V FromShell(V local,V size,V direction,double target){
        V pos=new V(local.x/size.x,local.y/size.y,local.z/size.z);
        double missing=target*target-pos.Dot(pos);
        if(missing<=0)return new V();
        V v=new V(direction.x/size.x,direction.y/size.y,direction.z/size.z);
        double a=v.Dot(v),b=v.Dot(pos);
        if(a<.00000001)return new V();
        return direction*((Math.Sqrt(b*b+a*missing)-b)/a);
    }
    void CheekClearance(int i){
        V radii=Posture.SkullRadii*headSize;
        V point=face.Inverse(pawCenters[i]-head);
        V side=body.side*(i%2==0?1:-1), up=Axes.Camera.up;
        double reach=Ham!=null?1.158:1.181;
        if(EggDistance(point,radii)<reach){
            V n=(pawCenters[i]-head).Unit(side);
            if(i>=2){
                double kick=Ease.Ramp(p.Foot(i).y,5,20);
                n=V.Mix(n,side,kick*.91);
            }
            double support=1-Ease.Ramp(p.Foot(i).y,0,6);
            n-=up*(Math.Min(0,n.Dot(up))*support);
            n=(n+side*.085).Unit(side);
            V change=face.Transform(FromShell(point,radii,face.Inverse(n),reach));
            paws[i]+=change;pawCenters[i]+=change;knees[i]+=change*.49;
        }
        if(i<2){
            V elbow=face.Inverse(knees[i]-head);
            V dir=(elbow+face.Inverse(side*6)).Unit(V.Y*(-1));
            knees[i]+=face.Transform(FromShell(elbow,radii,dir,1.075));
        }
    }
}
