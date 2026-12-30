#if PAW_CARD_LAB
using System;

// The frame travels with the skull or sternum. Coordinates stay in model
// units so all details enter the same depth pass as fur, feet and ears.
internal sealed partial class Cat
{
    struct WearFrame
    {
        readonly Cat cat;
        internal readonly V origin;
        internal readonly Axes axes;
        internal readonly double scale;
        internal WearFrame(Cat owner,V at,Axes a,double size){
            cat=owner;origin=at;axes=a;scale=size;
        }
        internal V Point(double x,double y,double z){
            return origin+axes.Project(x,y,z)*scale;
        }
        internal WearFrame Move(double x,double y,double z){
            return new WearFrame(cat,Point(x,y,z),axes,scale);
        }
        internal WearFrame Turn(double yaw,double nod,double lean){
            return new WearFrame(cat,origin,axes.Turn(yaw,nod,lean),scale);
        }
        // Follow the actual support plane of each tilted bead or feather.
        // Leave one unit for the shared silhouette filter's extra edge pixel.
        const double RestMargin=1.04;
        V Lift(V q,double radius){
            double low=cat.p.offset.y+radius+RestMargin-q.Dot(Axes.Camera.up);
            return low<=0?q:q+Axes.Camera.up*low;
        }
        internal void Dot(double x,double y,double z,double r,int dye){
            cat.Round(Lift(Point(x,y,z),scale*r),scale*r,dye);
        }
        internal void Oval(double x,double y,double z,double a,double b,double c,int dye){
            V q=Point(x,y,z);
            if(q.Dot(Axes.Camera.up)-cat.p.offset.y<Math.Max(a,Math.Max(b,c))*scale+RestMargin){
                V up=axes.Inverse(Axes.Camera.up);
                q=Lift(q,new V(up.x*a,up.y*b,up.z*c).Length*scale);
            }
            cat.Oval(q,axes,a*scale,b*scale,c*scale,dye);
        }
        internal void Rod(double x,double y,double z,double u,double v,double w,double r,int dye){
            cat.Line3(Lift(Point(x,y,z),r*scale),Lift(Point(u,v,w),r*scale),r*scale,dye);
        }
        internal void Curve(V from,V bend,V to,double a,double b,int dye,int count){
            from=origin+axes.Transform(from)*scale;
            bend=origin+axes.Transform(bend)*scale;
            to=origin+axes.Transform(to)*scale;
            for(int i=0;i<=count;i++){
                double u=i/(double)count,r=Ease.Mix(a,b,u)*scale;
                cat.Round(Lift(V.Quad(from,bend,to,u),r),r,dye);
            }
        }
        internal void Star(double r,int dye){
            Dot(0,0,0,r*.55,dye);
            for(int i=0;i<5;i++){
                var f=Turn(0,0,i*Ease.Tau/5);
                f.Oval(0,r*.47,0,r*.31,r*.58,r*.28,dye);
            }
        }
    }

    double WearTime {get{return CardReduced?.42:beat;}}

    void CardHeadwear(){
        bool rabbit=animal!=null && animal.Ears==EarsType.Long;
        double tuck=Ease.Limit(p.tuck);
        double s=headSize*(1-.46*tuck)*(rabbit?.79:Bird?1.07:.96);
        double y=15.8*headSize, z=(rabbit?8.1:5.6)*headSize;
        double lean=.075*(p.spreadL-p.spreadR);
        if(IsWild && !Grove.Marine(animal.Guest)){
            if(animal.Guest==GroveKind.Hermit){y=12.95;z=3.4;s*=.9;}
            else if(animal.Guest==GroveKind.Chameleon){y=13.5;z=5.2;}
            else if(animal.Gait==GaitType.Leap){y=12.24;z=1.8;s*=.73;}
            else if(animal.Gait==GaitType.Creep || animal.Gait==GaitType.Slither){y=10.96;z=3.7;}
        }
        if(animal!=null && animal.Guest==GroveKind.Hedgehog){y+=2.2;z+=3.8;}
        if(home==CardHome.Papillon||home==CardHome.Dachshund||myth==CardMyths.FrostDeer){
            // A low brim can meet the far eye during the long head tilt.
            // Keep it seated on the upper skull in both directions.
            int hat=look.CardHead;
            if(hat==5||hat==11||hat==15||hat==17||hat==20){
                y+=.46*headSize;
                z-=(myth==CardMyths.FrostDeer?4.73:3.2)*headSize;
            }
        }
        // Bring the entire piece inwards when the crown tips into the ground.
        // Moving individual beads would flatten or tear the shape on a roll.
        double floor=face.up.Dot(Axes.Camera.up);
        double press=Ease.Ramp(floor,.27,-.69)*Ease.Ramp(head.Dot(Axes.Camera.up)-p.offset.y,37,16);
        s*=1-.51*press;
        // Seat the circlet on the front of the skull, clear of the moving ears.
        // The entire piece inherits the same head transform as the face.
        double pitch=.055;
        // Frogs have two raised eyes and a low, wide skull. Keep the
        // species anchor just behind the brows. The other smooth-skinned
        // animals also have a dedicated support above instead of cat ears.
        if(look.CardHead==8 && IsWild && animal.Kind=="frog" && look.Buddy==0 && look.Myth==0){
            y=11.84;z=1.52;lean=0;
            s=.555*(1-.46*tuck)*(1-.51*press);
        }else if(look.CardHead==8 && !IsWild){
            bool hamster=animal!=null && animal.Ham!=null;
            double width=rabbit?.593:hamster?.715:Bird?.747:animal==null?.59:.632;
            double forward=rabbit?8.24:hamster?6.9:Bird?4.18:animal==null?8.53:7.18;
            double rise=hamster?16.56:16;
            double radius=hamster?17.92:17.2;
            double height=rise*Math.Sqrt(1-forward*forward/(radius*radius));
            // The lower gold band sinks just into the fur. Pitch keeps its
            // front and back seated instead of balancing on the rear edge.
            pitch=Math.Atan(rise*rise*forward/(radius*radius*height))*.74;
            s=headSize*width*(1-.46*tuck)*(1-.51*press);
            y=(height-(animal==null?.31:.54))*headSize;
            z=forward*headSize;
            lean=0;
        }
        V root=head+face.Project(0,y*(1-.53*press),z*(1-.35*press));
        DressHead(new WearFrame(this,root,face.Turn(-.045,pitch,lean),s),look.CardHead);
    }

    void DressHead(WearFrame f,int style){
        double t=WearTime;
        WearPalette(true,style,t);
        switch(style){
            case 1:WearOrange(f.Turn(.12,0,-.14),t);break;
            case 2:WearBunny(f,t);break;
            case 3:WearMushroom(f.Turn(0,0,.14));break;
            case 4:WearCake(f,t);break;
            case 5:WearCaptain(f.Turn(.03,0,-.095));break;
            case 6:WearJester(f,t);break;
            case 7:WearSaucer(f,t);break;
            case 8:WearCrown(f,t);break;
            case 9:WearUnicorn(f,t);break;
            case 10:WearMoon(f,t);break;
            default:DressStoryHat(f,style,t);break;
        }
    }

    static void WearOrange(WearFrame f,double t){
        f.Oval(0,5.3,0,9.95,8.35,9.48,HBase);
        f.Oval(0,12.83,0,3.65,1.08,3.55,HLight);
        f.Rod(0,12.9,0,-1.12,16.61,-.68,1.23,HSpot);
        var leaf=f.Move(-.6,15,-.46).Turn(.13,-.15,.46+.12*Math.Sin(3*t));
        leaf.Oval(4.23,0,0,5.91,2.68,3.18,HAccent);
        leaf.Oval(4.41,.86,1.08,5.35,1.96,2.2,HDetail);
        leaf.Dot(7.27,2.08,1.87,1.4,HGlow);
        f.Oval(-4.4,9.75,6.03,2.24,1.28,1.6,HGold);
        f.Dot(-7,7.2,6.22,.86,HGlow);
        f.Dot(4.6,3.2,8.18,.81,HDeep);
        f.Dot(6.23,4.9,7.29,.68,HDeep);
    }

    static void WearBunny(WearFrame f,double t){
        f.Oval(0,2,0,11.93,6.09,10.58,HBase);
        f.Oval(0,0,0,12.96,2.7,11.25,HLight);
        for(int side=-1;side<=1;side+=2){
            var ear=f.Move(side*4.7,5.6,-.37).Turn(0,-.095,-side*(side>0?.42:.21)+.09*Math.Sin(t*3+side));
            double height=side>0?7.04:8.76;
            ear.Oval(0,height*.74,0,4.47,height,3.28,HBase);
            ear.Oval(0,height*.78,2.52,2.55,height*.76,1.16,HLight);
            ear.Oval(0,height*.53,3.25,1.27,height*.43,.74,HAccent);
            f.Dot(side*10.5,1.04,5.36,3.8,HBase);
            f.Dot(side*3.34,3.49,9.59,1.04,HSpot);
            f.Oval(side*5.6,1.46,9.96,1.56,.96,.83,HAccent);
        }
        f.Dot(0,2.55,10.76,1.14,HAccent);
        f.Dot(-.33,2.97,11.74,.46,HGlow);
    }

    static void WearMushroom(WearFrame f){
        f.Oval(0,1,0,8.5,5,7.7,HDetail);
        f.Oval(0,2.29,0,13.88,2.4,12.82,HAccent);
        for(int j=0;j<12;j++){
            var rib=f.Turn(j*Ease.Tau/12,0,0);
            rib.Oval(0,1.67,10,2.24,1.38,3.68,HAccent);
        }
        f.Oval(0,4.28,0,14.72,3.3,13.61,HDeep);
        f.Oval(0,5.32,0,14.56,4.24,13.5,HBase);
        f.Oval(0,7.6,0,12.1,7.76,11.57,HBase);
        for(int i=0;i<7;i++){
            var spot=f.Turn((i+.12)*Ease.Tau/7,0,0);
            spot.Move(0,7.2,12.1).Turn(0,-.47,0).Oval(0,0,0,2.62,2.84,1.27,HGlow);
        }
        for(int i=0;i<4;i++){
            var spot=f.Turn((i+.52)*Ease.Tau/4,0,0);
            spot.Move(0,13.59,6.1).Turn(0,.42,0).Oval(0,0,0,2.28,.98,2.8,HGlow);
        }
    }

    static void WearCake(WearFrame f,double t){
        f.Oval(0,-.1,0,12.4,2.26,11.66,HAccent);
        f.Oval(0,2.35,0,10.9,3.13,10.74,HBase);
        f.Oval(0,4.03,0,10.94,1.62,10.75,HDetail);
        f.Oval(0,5.97,0,10.8,2.08,10.74,HBase);
        f.Oval(0,7.39,0,11.45,2.2,11.26,HAccent);
        for(int i=0;i<12;i++){
            var rim=f.Turn(i*Ease.Tau/12,0,0);
            rim.Oval(0,7.71,9.25,2.94,i%2==0?2.9:2.06,2.39,HAccent);
        }
        for(int i=0;i<3;i++){
            var berry=f.Turn(i*Ease.Tau/3,0,0).Move(0,10.58,6.53).Turn(0,.29,.2);
            berry.Oval(0,0,0,2.97,3.84,2.94,HDetail);
            berry.Oval(0,-2.22,1.16,3.45,.76,1.88,HSpot);
            berry.Dot(-.95,1.28,2.47,.83,HGlow);
        }
        f.Rod(0,8.1,0,0,15.45,0,1.48,HLight);
        f.Oval(0,12.62,0,1.63,.84,1.63,HAccent);
        var flame=f.Move(0,18.46,0).Turn(0,0,.28*Math.Sin(t*6));
        flame.Oval(0,0,0,2.25,3.04+.51*Math.Sin(8*t),2.24,HGold);
        flame.Oval(0,-.47,1.6,1.39,1.92,.97,HGlow);
    }

    static void WearCaptain(WearFrame f){
        f.Oval(0,1.64,0,11.94,3.94,10.21,HDeep);
        f.Oval(0,5.12,-1.42,14.5,5.32,12.74,HBase);
        f.Oval(0,1.35,1.4,12.1,2.66,10.23,HLight);
        f.Oval(0,.13,7.94,11.66,1.83,8.37,HDeep);
        f.Oval(0,.42,7.5,11.36,1.44,8.53,HLight);
        f.Oval(0,.93,7.39,11.62,1.34,7.86,HDeep);
        var badge=f.Move(0,4.21,10.72).Turn(0,-.1,0);
        badge.Oval(0,0,0,5.1,5.44,1.66,HDetail);
        badge.Oval(0,0,.74,4.35,4.65,1.34,HDeep);
        badge.Rod(0,-2.62,2.31,0,2.76,2.31,.79,HGold);
        badge.Rod(-1.82,1,2.27,1.82,1,2.27,.66,HGold);
        badge.Curve(new V(-2.91,-.81,2),new V(0,-4.43,2.69),new V(2.91,-.81,2),.7,.7,HGold,9);
        badge.Dot(0,2.84,2.14,1.11,HGlow);
        for(int side=-1;side<=1;side+=2)f.Dot(9.93*side,1.81,7.18,1.63,HGold);
    }

    static void WearJester(WearFrame f,double t){
        f.Oval(0,2.65,0,11.4,6.18,9.8,HDeep);
        for(int s=-1;s<=1;s+=2){
            var cap=f.Turn(0,.025,s*.01);
            double dip=9.49+Math.Sin(t*3.64+s)*1.75;
            int dye=s<0?HBase:HAccent;
            cap.Curve(new V(3.6*s,3.2,0),new V(10*s,22.6,-.6),new V(15.45*s,dip,1.25),6.65,1.68,dye,27);
            cap.Dot(15.8*s,dip-1.21,1.59,3.45,HGold);
            cap.Dot(15.8*s-.86,dip+.3,4.08,.98,HGlow);
            cap.Oval(15.8*s,dip-2.8,4.12,.53,1.06,.54,HDeep);
        }
        for(int j=0;j<12;j++){
            var trim=f.Turn(j*Ease.Tau/12,0,0);
            trim.Oval(0,1.7,9.06,3.4,2.6,2.29,j%2==0?HGold:HDeep);
        }
        f.Move(0,4.93,9.45).Star(4,HGold);
    }

    static void WearSaucer(WearFrame root,double t){
        var f=root.Move(0,3.3+Math.Sin(t*2.35)*1.21,0).Turn(0,.09,.09*Math.Sin(t*2.42));
        f.Oval(0,-1.36,0,11.17,3.8,10.74,HDeep);
        f.Oval(0,-3.62,0,7.28,2.49,7.28,HAccent);
        f.Oval(0,1.4,0,15.06,3.29,14.8,HBase);
        f.Oval(0,2.82,0,13.8,2.2,13.6,HLight);
        f.Oval(0,6.72,0,8.37,8.3,8.13,HDetail);
        f.Oval(0,7.64,0,7.6,7.37,7.87,HAccent);
        f.Oval(0,8.4,5.12,5.43,4.83,3.43,HSpot);
        for(int i=-1;i<=1;i+=2){
            f.Oval(i*2.14,8.89,8.09,1.04,1.66,.8,HDeep);
            f.Dot(i*2.14-.28,9.4,8.72,.43,HGlow);
        }
        f.Dot(-4.28,12.15,4.42,1.42,HGlow);
        for(int i=0;i<9;i++){
            var rim=f.Turn(i*Ease.Tau/9+t*.89,0,0);
            rim.Oval(0,.99,14.51,2.07,1.53,.94,i%3==0?HGold:HGlow);
        }
    }

    static void WearCrown(WearFrame f,double t){
        f.Oval(0,3.65,0,11.68,4.53,10.24,HDeep);
        f.Oval(0,4.92,0,12.01,4.14,10.64,HBase);
        f.Oval(0,2.1,0,11.88,1.77,10.83,HGold);
        f.Oval(0,.81,0,11.72,1.24,10.54,HBase);
        for(int i=0;i<6;i++){
            var tooth=f.Turn(i*Ease.Tau/6,0,0);
            double h=i==0?13.64:i%2==0?10.51:11.65;
            for(int j=0;j<=12;j++){
                double k=j/12.0;
                tooth.Oval(0,4.61+(h-4.61)*k,9+2.64*k,6.42-5.31*k,2.08,2.69-k*.92,HBase);
            }
            tooth.Dot(0,h+.73,11.8,2.13,HGold);
            tooth.Dot(-.54,h+1.45,13.28,.78,HGlow);
            tooth.Oval(0,5.65,11.48,3.09,3.57,1.79,HGold);
            tooth.Oval(0,5.65,12.41,2.35,2.92,1.47,i%2==0?HAccent:HSpot);
            tooth.Dot(-.73,6.76,13.62,.78,HGlow);
        }
        f.Move(-3.9,9.04,11.15).Turn(0,0,.17).Star(1.87+.63*Math.Sin(t*4.77),HGlow);
    }

    static void WearUnicorn(WearFrame f,double t){
        f.Oval(0,1.52,0,12.73,4.18,9.82,HBase);
        for(int side=-1;side<=1;side+=2){
            var ear=f.Move(side*8.64,3.17,-1.71).Turn(0,-.11,side*(-.52+.08*Math.Sin(t*2.24)));
            ear.Curve(new V(0,0,0),new V(0,4.21,.21),new V(0,10.84,-.83),4.59,1.28,HBase,10);
            ear.Oval(0,4.15,2.61,2.16,4.39,1.08,HLight);
        }
        var horn=f.Move(0,5.13,2.7).Turn(0,-.21,0);
        for(int i=0;i<5;i++){
            double r=5.56-.98*i;
            horn.Move(0,i*3.1,0).Turn(0,0,.22).Oval(0,0,0,r,3.18-i*.16,r,i%2==0?HGold:HAccent);
        }
        horn.Dot(-.27,14.39,.84,1.25+.38*Math.Sin(t*4.91),HGlow);
        for(int i=0;i<7;i++){
            double a=(i-3)*.41;
            var curl=f.Turn(a,0,0).Move(0,3.16+1.52*Math.Cos(4*a),8.37);
            curl.Turn(0,.15,-.52).Oval(0,0,0,3.61,4.66,3.02,HLight+i%4);
            curl.Dot(-.72,1.62,2.45,.87,HGlow);
        }
    }

    static void WearMoon(WearFrame root,double t){
        var f=root.Move(0,2.13+1.47*Math.Sin(t*1.91),0).Turn(.12*Math.Sin(1.21*t),-.14,.12*Math.Sin(2.31*t));
        // Both tips taper along a crescent, leaving open space around the star.
        for(int i=0;i<=34;i++){
            double k=i/34.0,a=Ease.Mix(-1.87,1.34,k);
            double r=1.17+3.57*Math.Sin(k*Math.PI);
            double x=Math.Sin(a)*10.96,y=11.49-Math.Cos(a)*9.55;
            f.Dot(x,y,0,r,HAccent);
            f.Dot(x*.94,y+.76,1.17,r*.81,HGold);
        }
        for(int i=0;i<6;i++){
            double x=(i-2.5)*4.42;
            var puff=f.Move(x,-.23+Math.Sin(t*2+i*.84)*.73,-.72);
            puff.Oval(0,0,0,5.11,3.41,5.16,i%2==0?HLight:HSpot);
            puff.Oval(-.82,.82,2.01,3.41,2.5,3.57,i%2==0?HSpot:HBase);
        }
        var star=f.Move(-1.79,13.68+.67*Math.Sin(t*2.61),1.21).Turn(.43*Math.Sin(1.8*t),-.06,.26*Math.Sin(2.27*t));
        star.Star(6.64,HLight);
        star.Move(0,0,1.41).Star(5.51,HBase);
        star.Dot(-.79,1.28,4.1,1.18,HGlow);
        f.Move(9.55,16.24+.98*Math.Sin(t*2.55),-1.2).Turn(0,0,-.22).Star(3.71,HDetail);
    }
}
#endif
