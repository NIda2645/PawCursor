#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideFossilPose(){
        tideFlight=Ease.Limit(p.cradle.z);
        if(tide==CardTide.Pterosaur){
            tideCrown=new V(15.73,14.63,14.91);
            p.head.y+=4.63;p.head.z+=5.57;
            p.look.y+=.062;
            return;
        }
        if(tide==CardTide.Rex){
            tideCrown=new V(21.52,17.81,19.78);
            p.hips.z-=4.29;p.hips.y+=2.21*tideWake;
            p.chest.z+=4.9;
            p.head.z+=9.21-2.62*p.stretch;p.head.y+=2.74+9.38*p.stretch;
            p.look.y-=.14*p.stretch;
            p.look.z+=.056*tideWake*Math.Sin(beat*2.88);
            p.mouth=Ease.Limit(p.mouth+tideWake*.36*Ease.Pulse(Ease.Fraction(beat*.33),.61,.116));
            return;
        }
        bool tall=tide==CardTide.Longneck;
        bool armoured=tide==CardTide.Ankylo;
        double seated=Ease.Ramp(p.hips.y,23,13)*Ease.Ramp(Math.Abs(p.roll),.99,.38);
        double tallness=tideWake*Ease.Ramp(p.head.y,19,45);
        double low=1-tallness;
        double leg=(tall?4.7:armoured?-2.47:0)*tallness;
        double shoulder=tall?5.6:armoured?-2.37:-.61;
        double reaching=Ease.Limit(Math.Max(tideDraw,Math.Max(p.wristL,p.wristR)));
        double bob=Math.Sin(beat*2.8);
        p.hips.y=Ease.Mix(p.hips.y,23.68+leg-5.64*low,.66);
        p.chest.y=Ease.Mix(p.chest.y,23.86+leg+shoulder-6.25*low,.68);
        double plant=seated*(1-reaching)*tideWake*Ease.Ramp(p.chest.z-p.hips.z,24,9);
        p.hips.z-=plant*7.48;p.hips.y-=plant*4.12;
        p.chest.z=Ease.Mix(p.chest.z,13.73,plant*.92);
        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;
            V toe=p.Foot(i);
            V target=i<2?new V(9.95*s,toe.y,18.63):new V(13.68*s,toe.y,-10.59);
            p.Put(i,V.Mix(toe,target,plant));
        }
        if(tall){
            tideCrown=new V(16.26,13.34,15.74);
            p.head.y=Ease.Mix(p.head.y,p.chest.y+12.63+32.41*tallness,.88)+bob*1.47;
            p.head.z=Ease.Mix(p.head.z,p.chest.z+14.67+4.3*low,.69);
            p.head.x+=2.84*tallness*Math.Sin(beat*1.89);
            p.look.y-=.064;
            p.head.y-=7.63*p.stretch;p.head.z+=4.32*p.stretch;
            p.look.y+=.31*p.stretch;
        }else{
            tideCrown=tide==CardTide.Trike?new V(20.61,17.42,18.6):armoured?
                new V(17.64,13.78,16.1):new V(15.61,13.56,15.13);
            double extend=tide==CardTide.Trike?16.37:19.14;
            p.head.y=Ease.Mix(p.head.y,p.chest.y+7.16+2.1*bob-2.82*low,.74-.28*reaching);
            p.head.z=Ease.Mix(p.head.z,p.chest.z+extend,.82-.36*reaching);
            p.look.y-=.099;
        }
        if(CardSeconds>=0)p.head.y+=7.84*tallness;
    }
    void TideFossilBody(){
        if(tide==CardTide.Pterosaur){TidePterosaur();return;}
        bool rex=tide==CardTide.Rex,trike=tide==CardTide.Trike,armour=tide==CardTide.Ankylo;
        bool tall=tide==CardTide.Longneck;
        V axis=(chest-hips).Unit(body.nose);
        V x=body.side.Reject(axis).Unit(body.side);
        Axes frame=new Axes(x,x.Cross(axis),axis);
        double girth=rex?17.33:trike?18.44:armour?20.83:tall?16.81:17.26;
        double height=rex?16.24:armour?15.29:tall?17.45:17.82;
        double span=.5*(chest-hips).Length+(rex?14.67:13.21);
        V mass=TideLift(V.Mix(chest,hips,.54),height);
        TideRib(mass,frame,girth,height,span);
        V curve=(head+chest)*.5+body.nose*(tall?8.31:3.2);
        if(tall){
            V a=chest,b=V.Mix(chest,head,.32)+body.nose*13.3,c=V.Mix(chest,head,.64)-body.nose*3.62;
            for(int i=0;i<=21;i++){
                double s=i/21.0;
                V q=V.Mix(V.Quad(a,b,c,s),V.Quad(b,c,head,s),s);
                double size=8.19+6.77*Ease.Ramp(s,.54,.0);
                Round(TideLift(q,size),size,TFur);
                Round(TideLift(q+body.nose*(size*.68),size*.46),size*.46,TBib);
                if(i%4==1&&i<16)for(int n=-1;n<=1;n+=2)
                    Round(q+body.side*(size*.91*n),2.21,TMark);
                if(i==12)tideNeck=q;
            }
            tideRadius=10.31;
            V y=(head-chest).Unit(body.up);
            V left=body.side.Reject(y).Unit(body.side);
            tideBand=new Axes(left,y,y.Cross(left));
        }else{
            TideTube(chest,curve,head,14.32,11.51,TFur,9);
            tideNeck=V.Mix(chest,head,rex?.24:.41);tideRadius=rex?17.46:15.87;
            V y=V.Mix(body.up,(head-chest).Unit(body.up),.67).Unit(body.up);
            V left=body.side.Reject(y).Unit(body.side);
            tideBand=new Axes(left,y,y.Cross(left));
        }
        for(int i=0;i<4;i++)TideFossilLimb(i);
        TideFossilTail();
        if(armour)TideShell();
        if(tide==CardTide.Stego)TideSpines();
        TideOval(head,face,tideCrown,TSkull);
        if(trike)TideFrill();
        TideJaw();
    }
    void TideFossilLimb(int i){
        bool front=i<2;
        int s=i%2==0?1:-1;
        bool rex=tide==CardTide.Rex;
        V root=(front?chest:hips)+body.side*(s*(rex?10.31:11.63));
        V toe=paws[i];
        if(front&&rex){
            double grab=Ease.Pulse(Ease.Fraction(beat*.49),.54,.19)+.38*Math.Cos(beat*5.34);
            V elbow=root+body.Project(s*1.88,-5.68,5.92);
            V finger=root+body.Project(s*3.41,-5.91+3.78*grab,12.7);
            finger=V.Mix(finger,toe,Math.Max(tideDraw,CardSeconds>=0?.58:0));
            if(p.stretch>0)finger=V.Mix(finger,chest+body.Project(s*8.37,-8.91,19.68),p.stretch);
            TideTube(root,elbow,finger,4.46,2.64,TFur,9);
            for(int j=-1;j<=1;j+=2){
                V claw=finger+body.Project(s*1.84*j,-2.49,3.16);
                Line3(finger,claw,1.21,TCream);
            }
            paws[i]=finger;return;
        }
        toe=TideLift(toe,4.12);
        if(rex)toe+=body.nose*2.86;
        V knee=V.Mix(root,toe,.48)+body.Project(s*1.44,1.63,front?-2.48:rex?7.15:3.54);
        double width=front?7.38:rex?10.63:8.64;
        TideTube(root,V.Mix(root,knee,.37),knee,width,width*.82,TFur,6);
        TideTube(knee,V.Mix(knee,toe,.61),toe,width*.83,5.14,TFoot,6);
        TideOval(toe,body,new V(6.14,4.34,rex?8.61:6.78),TFoot);
        for(int j=-1;j<=1;j++){
            V nail=toe+body.Project(3.16*j,-1.69,(rex?7.61:5.13)-1.09*Math.Abs(j));
            TideOval(nail,body,new V(1.87,1.87,2.74),TCream);
        }
        paws[i]=toe;
    }
    int TideFossilMask(V v){
        double x=Math.Abs(v.x),y=v.y,z=v.z;
        int paint=TFur;
        double eye=4.68,h=2.92,spread=.59;
        switch(tide){
            case CardTide.Rex:
                if(y<-3.92)paint=TBib;
                if(y>6.8&&z<9.11&&Ellipse(x-12.72,z+2.12,6.63,8.24)<1)paint=TMark;
                if(x>14.3&&Ellipse(z-6.37,y+1.94,3.61,1.37)<1)paint=TLight;
                eye=4.83;h=3.14;spread=.622;break;
            case CardTide.Trike:
                if(y<-.32)paint=TBib;
                if(z>3&&y>3&&x<6.81)paint=TShade;
                break;
            case CardTide.Pterosaur:
                if(y<-.46)paint=TBib;
                if(y>4.29&&z<6.92)paint=TMark;
                eye=4.07;h=1.42;break;
            case CardTide.Longneck:
                if(y<-2.43)paint=TBib;
                if(y>6.83&&TideMottle(v))paint=TMark;
                eye=4.26;h=1.82;break;
            case CardTide.Ankylo:
                if(y>5.87)paint=TMark;
                if(y<-2.16)paint=TBib;
                eye=4.11;h=1.18;break;
            default:
                if(y<-1.73)paint=TBib;
                if(x>8&&y>6.17)paint=TMark;
                eye=4.38;h=1.63;break;
        }
        return TideEyes(v,spread,h,eye,paint,TBib);
    }
    int TideFossilBib(V v){
        if(v.y<(tide==CardTide.Rex?-2.32:-3.3)+.014*v.x*v.x)return TBib;
        if(tide==CardTide.Rex){
            if(v.y>1.83+7.31*Math.Abs(Ease.Fraction(v.z*.113+v.x*.021)-.47)*4.73)return TMark;
        }else if(tide==CardTide.Longneck){
            if(v.y>1.3&&TideMottle(v*.76))return TMark;
        }else if(v.y>1&&TideMottle(v*.58))return TLight;
        return TFur;
    }
}
#endif
