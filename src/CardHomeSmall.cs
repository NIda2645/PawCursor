#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void HomeSails(){
        double spread=Math.Max(homeHop,homeAct);
        for(int s=-1;s<=1;s+=2){
            int k=s>0?0:1;
            V prev=AboveFloor(paws[k],2.53);
            for(int j=1;j<=10;j++){
                double u=j/11.0,arc=Math.Sin(Math.PI*u);
                V flank=V.Mix(chest,hips,u)+body.Project(s*8.69,-2.87,0);
                V edge=V.Mix(paws[k],paws[k+2],u)+body.Project(s*arc*(1.86+7.35*spread),arc*(3.78+2.13*spread),0);
                V axis=(edge-flank).Unit(body.side);
                V back=bodyFwd.Reject(axis).Unit(body.nose);
                var plane=new Axes(axis,axis.Cross(back).Unit(body.up),back);
                var film=new WearFrame(this,V.Mix(flank,edge,.53),plane,1);
                film.Oval(0,0,0,(edge-flank).Length*.55+1.75,1.36,4.98,HmSoft);
                edge=AboveFloor(edge,2.52);
                Line3(prev,edge,1.39,HmShade);prev=edge;
            }
            Line3(prev,AboveFloor(paws[k+2],2.53),1.39,HmShade);
        }
    }
    void HomeSmallTail(WearFrame f){
        if(home==CardHome.Sphynx||home==CardHome.Fold){
            bool folded=home==CardHome.Fold;
            for(int j=0;j<=Segments;j++){
                double u=j/(double)Segments;
                double r=folded?5.78-2.1*u*u:3.69-2.55*u;
                int dye=folded?(j>23||j%6<2?HmMark:HmCoat):(j>21?HmPatch:HmCoat);
                if(look.CardCoat==27)dye=u<.25?HmPatch:HmMark;
                if(look.CardCoat==28)dye=u<.14?HmBib:u>.64||u<.37?HmMark:HmPatch;
                Round(AboveFloor(tail[j],r+.35),r,dye);
            }
            return;
        }
        bool chin=home==CardHome.Chinchilla, lemur=home==CardHome.Lemur, mouse=home==CardHome.Jerboa;
        double wake=homeWake,tilt=homeWag*.21+.44*stand+.28*(1-wake);
        f=f.Turn(-tilt,0,0);
        int total=lemur?51:43;
        for(int j=0;j<=total;j++){
            double u=j/(double)total;
            double arch=Math.Sin(u*Math.PI);
            double x=(1-wake)*u*u*28+u*(6.41+4*homeWag),y,z,r;
            int dye=HmCoat;
            if(chin){
                x+=u*u*14;
                y=5*u+wake*(21.15*u+4.43*Math.Sin(u*4.54+homeClock*1.76)*u);
                z=-39.6*u+11*u*u*u;
                r=4.61+4.45*arch-1.2*u;
                dye=u>.79?HmMark:u>.68?HmShade:HmCoat;
            }else if(lemur){
                x+=24*u*u+u*(5.31*Math.Sin(u*7+homeClock*1.54));
                y=wake*(72*u+9*arch-11.1*u*u*u)+(1-wake)*(2-8*u);
                z=-23.47*arch-12*u+(1-wake)*u*17;
                y-=23.35*homeLift*u*u;
                z-=36.13*homeLift*u*u;
                r=4.19+.69*arch-u*.44;
                dye=j/4%2==0?HmMark:HmBib;
            }else if(mouse){
                double up=.55+.44*homeHop+.42*homeLift;
                x+=9*u;
                y=wake*(up*17.54*u+9*Math.Sin(7*u-1.27*homeLift)*u)-2*arch;
                z=-52*u+7.49*Math.Sin(u*5.64);
                r=2.18-.93*u;
                if(u>.73){
                    r+=3.24*Ease.Pulse(u,.89,.17);
                    dye=u>.91?HmBib:HmMark;
                }
            }else{
                x+=19.16*u*u;
                y=wake*(15.27*arch+4.14*u*Math.Sin(homeClock*2.1+2*u))+(1-wake)*3.1;
                z=-46*u+8.12*u*u;
                r=4.71+1.37*arch-1.45*u;
                dye=u>.73?HmMark:u>.66?HmBib:HmCoat;
            }
            double reach=mouse?30:chin?24:lemur?29:27;
            V fold=new V(reach*Math.Sin(2.22*u),-6.3*u,-reach*.73*Math.Sin(4.16*u));
            V end=V.Mix(fold,new V(x,y,z),wake);
            f.Dot(end.x,end.y,end.z,r,dye);
        }
    }
    void HomeSmall(WearFrame f){
        if(home==CardHome.Tapir){HomeTapir(f);return;}
        bool chin=home==CardHome.Chinchilla,small=home==CardHome.Cavy;
        bool glide=home==CardHome.Glider,mouse=home==CardHome.Jerboa;
        bool fold=home==CardHome.Fold,hairless=home==CardHome.Sphynx;
        bool primate=home==CardHome.Lemur;
        for(int s=-1;s<=1;s+=2){
            double curl=s>0?p.earL:p.earR,spread=s>0?p.spreadL:p.spreadR;
            double x=s*((HomeCap?1.74:0)+(fold?14.18:12.51));
            if(hairless){
                HomePointEar(f,s,curl,spread+.24,23.91,9.65);
                var bridge=f.Move(s*11.85,8,12.06).Turn(.55*s,-.22,-.16*s);
                bridge.Oval(0,0,0,5.78,1.05,1.24,HmPatch);
            }else if(fold||small){
                var ear=f.Move(x,fold?10.88:9.35,-1.68).Turn(.26*s,-.49-curl*.46,-.23*s);
                int c=small?(s<0?HmPatch:HmMark):HmShade;
                if(look.CardCoat==28)c=s<0?HmMark:HmPatch;
                ear.Oval(0,2.41,0,7.54,5.54,5.77,c);
                var flap=ear.Move(2.06*s,-.3,3.89).Turn(.31*s,-.39,.35*s);
                flap.Oval(0,-.47,0,6.46,5.65,3.25,c);
                int tip=fold?HmCoat:HmPatch;
                if(look.CardCoat==27||look.CardCoat==28)tip=HmPatch;
                flap.Oval(-1.92*s,-3.41,.25,4.12,4.16,2.44,tip);
            }else if(primate){
                var ear=f.Move(16.78*s,5.25,-.31).Turn(.31*s,-.25-.27*curl,-.51*s);
                ear.Oval(0,4.46,0,5.39,7.92,4.51,HmBib);
                ear.Oval(0,4.09,3.66,2.88,4.92,1.45,HmPatch);
                for(int j=0;j<3;j++)f.Oval((16.57+j)*s,-6.45+j*2.87,2.91,4.51,3.4,5.23,HmBib);
            }else{
                double height=mouse?15.18:chin?9.37:8.19;
                double width=mouse?7.16:chin?10.4:7.67;
                double tilt=mouse?.34:chin?.66:.74;
                var ear=f.Move(x,10.34,-.84).Turn(s*.34,-.16-.77*curl,-s*(tilt+.55*spread));
                height*=1-.54*p.tuck;
                ear.Oval(0,.73*height,0,width,height,3.84,glide?HmMark:HmShade);
                ear.Oval(0,.8*height,2.56,width*.8,height*.86,1.92,HmEar);
                ear.Oval(-1.36*s,.66*height,3.58,width*.46,height*.62,1.21,HmBlush);
                ear.Oval(-.49*s,.22*height,3.23,width*.45,3.94,2.27,chin?HmBib:HmCoat);
            }
            if(chin||fold){
                var cheek=f.Move(13.76*s,-4.31,6.64).Turn(.31*s,0,-s*.15);
                cheek.Oval(0,0,0,6.29,7.31,6.34,HmSoft);
                cheek.Oval(-.41*s,-2.22,3.11,5.53,5.36,5.14,HmBib);
            }
        }
        if(hairless){
            for(int j=0;j<3;j++){
                double y=8.41+j*1.93,z=14.21-1.5*j;
                f.Curve(new V(-5.01,y,z-.23),new V(0,y+1.4,z+.63),
                    new V(5.01,y,z-.23),.52,.51,HmShade,9);
            }
        }
        double r=glide?6.56:mouse?6.21:small?4.87:primate?5.83:fold?5.67:5.43;
        HomeEyes(f,hairless?8.81:9.67,1.39,hairless?14.87:14.67,r,.47);
        double noseZ=primate?22.01:small?20.91:glide?20.07:18.18;
        int jaw=primate?HmMark:hairless?HmPatch:HmBib;
        for(int s=-1;s<=1;s+=2){
            f.Oval(2.41*s,-5.42,15.62,4.06,3.03,noseZ-14.73,jaw);
            if(chin||small||mouse){
                for(int j=0;j<3;j++){
                    double y=-5.61-j*.92;
                    f.Curve(new V(7.33*s,y,15.62),new V(13.41*s,y+1,16.5),
                        new V((20.33-j*.53)*s,y+1.36-j*1.49,10.92),.38,.26,HmWhisker,18);
                }
            }
        }
        double chew=small?(.64+.58*Math.Sin(12*homeClock))*Math.Max(homeAct,p.cradle.y):0;
        HomeNose(f.Move(0,-3.58+chew,noseZ),primate?.92:small?.78:.66,!chin&&!primate);
        if(!primate)HomeSmile(f.Move(0,-6.52+.42*chew,noseZ+.4),2.97,homePant);
        if(small){
            var leaf=f.Move(2.1,-6.21+.54*chew,noseZ+1.17).Turn(-.14,-.17,-.49+.19*chew);
            leaf.Oval(4.53,0,0,5.11,2.24,.92,HmLeaf);
            leaf.Rod(1.4,0,.86,8.6,0,.73,.36,HmVein);
        }
    }
    void HomeTapir(WearFrame f){
        for(int s=-1;s<=1;s+=2){
            double fold=s>0?p.earL:p.earR;
            var ear=f.Move(12.23*s,10.3,-2.63).Turn(.31*s,-.18-fold*.47,-.41*s);
            ear.Oval(0,5.73,0,5.18,8.11,3.69,HmBib);
            ear.Oval(0,4.21,.06,5.47,7.36,3.95,HmCoat);
            ear.Oval(0,4.78,2.46,3.61,5.13,2.76,HmMark);
        }
        HomeEyes(f,10.2,1.16,14.01,4.71,.48);
        V from=new V(0,-3.66,14.41),mid=new V(0,-1.17,26.63);
        V end=new V(Math.Sin(homeClock*5.09)*4.4*homeAct,-10.13+6.77*homeAct,26.78+homeAct*2);
        f.Curve(from,mid,end,7.79,4.24,HmCoat,12);
        var tip=f.Move(end.x,end.y,end.z).Turn(0,.43-.27*homeAct,0);
        tip.Oval(0,-.04,1.97,4.37,3.86,2.94,HmPatch);
        for(int s=-1;s<=1;s+=2)tip.Oval(s*1.74,-.11,4.54,1.16,1.41,1.22,HmMark);
    }
}
#endif
