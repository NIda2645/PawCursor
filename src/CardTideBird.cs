#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideBirdPose(){
        bool wading=TideLong,eagle=tide==CardTide.Eagle,flame=tide==CardTide.Flamingo;
        tideFlight=Ease.Limit(p.cradle.z);
        double air=Ease.Ramp(1-p.ground,.08,.91)*Ease.Ramp(tideFlight,.12,.87);
        double up=Ease.Ramp(p.head.y,32,47)*Ease.Ramp(p.head.z,30,17);
        double still=Ease.Ramp(p.head.y,42,51)*(1-tideFlight);
        double awake=Ease.Ramp(p.head.y,29,49)*tideWake;
        switch(tide){
            case CardTide.Hummer:tideCrown=new V(14.77,13.09,13.62);break;
            case CardTide.Swallow:tideCrown=new V(17.85,15.29,16.2);break;
            case CardTide.Pelican:tideCrown=new V(18.6,17.66,17.3);break;
            case CardTide.Eagle:tideCrown=new V(19.6,16.84,17.94);break;
            case CardTide.Flamingo:tideCrown=new V(13.2,12.15,13.4);break;
            case CardTide.Crane:tideCrown=new V(13.35,12,13.61);break;
            case CardTide.Toucan:tideCrown=new V(18.89,17.52,17.1);break;
            case CardTide.Dove:tideCrown=new V(17.1,15.74,15.15);break;
            case CardTide.Cockatoo:tideCrown=new V(20.64,18.52,18.24);break;
            case CardTide.Kingfisher:tideCrown=new V(20.2,16.27,17.1);break;
            default:tideCrown=new V(20.98,18.14,18.26);break;
        }
        if(tide==CardTide.Hummer){TideHover();return;}
        if(wading){
            double extension=(flame?30.75:32.41)*awake;
            double lift=awake*(flame?12.7:12.35);
            double swing=Math.Sin(beat*2.38);
            p.hips.y+=lift;p.chest.y+=.88*lift;
            p.head.y+=extension+.84*swing*up;
            p.head.z+=4.87+6.4*air;
            p.head.x+=(1.84*swing-(flame?7.24:1.37))*up;
            p.look.y+=flame?.16:-.03;
            if(flame){
                double foot=still*(CardState=="sit"||CardState=="idle"?1:0);
                double lean=foot*.84;
                p.hips.x-=4.9*lean;p.chest.x-=4.21*lean;p.head.x-=4.8*lean;
                p.bl=V.Mix(p.bl,new V(6.8,22.1+1.2*swing,6.4),foot);
                p.br.x+=1.12*foot;
            }
            for(int i=0;i<2;i++){
                p.Put(i,p.Foot(i)+new V(0,.89*lift,-4.6*up));
                int s=i==0?1:-1;
                V foot=V.Mix(p.Foot(i+2),new V(s*5.8,18.2+1.03*s,-51.4),air);
                p.Put(i+2,foot);
            }
        }else{
            double size=tide==CardTide.Kingfisher?.84:tide==CardTide.Dove?.91:1;
            p.hips.y+=(size-1)*11;p.chest.y+=(size-1)*22;
            p.head.y+=(size-1)*32+(eagle?3.6:0);
            if(tide==CardTide.Toucan||tide==CardTide.Puffin){
                p.look.y-=.08;
                p.head.y+=2.1;
            }
            if(tide==CardTide.Dove){
                p.look.z+=.068*Math.Sin(beat*2.34)*still;
                p.head.z+=1.16*Math.Cos(beat*4.11)*still;
            }
            if(eagle)p.look.y+=.046*up;
            if(tide==CardTide.Kingfisher)p.look.y+=.141*still;
        }
    }
    void TideBird(){
        bool wading=TideLong;
        double rx=tide==CardTide.Hummer?12.45:tide==CardTide.Swallow?15.38:wading?15.12:tide==CardTide.Eagle?19.6:tide==CardTide.Kingfisher?16.6:
            tide==CardTide.Puffin?19.84:tide==CardTide.Dove?17.7:18.8;
        double belly=wading?14.04:rx*.96;
        V axis=(chest-hips).Unit(body.up);
        if(wading)axis=V.Mix(axis,body.nose,.34).Unit(axis);
        V x=body.side.Reject(axis).Unit(body.side);
        tideRibFrame=new Axes(x,axis,axis.Cross(x));
        tideRibs=new V(rx,(wading?14.73:14.53)+.5*(chest-hips).Length,belly);
        tideMass=AboveFloor(V.Mix(hips,chest,.49),TideHeight(tideRibFrame,tideRibs));
        TideOval(tideMass,tideRibFrame,tideRibs,TBody);
        TideBirdNeck();
        TideFan();
        for(int i=0;i<2;i++){
            TideLeg(i);
            TideWing(i);
        }
        TideOval(head,face,tideCrown,TSkull);
        TideCrest();
        TideBeak();
    }
    void TideBirdNeck(){
        if(TideLong){
            bool crane=tide==CardTide.Crane;
            double curl=Ease.Ramp((head-chest).Length,18,32)*(1-.67*tideFlight);
            V a=chest+body.nose*6,b=V.Mix(a,head,.24)+body.nose*((crane?12.8:21.7)*curl)+body.side*(crane?0:8.34*curl),
                c=V.Mix(a,head,.71)-body.nose*(crane?12.8:24.84)*curl;
            int steps=crane?22:44;
            for(int i=0;i<=steps;i++){
                double t=i/(double)steps;
                V q=V.Mix(V.Quad(a,b,c,t),V.Quad(b,c,head,t),t);
                double r=5.73+2.9*Ease.Ramp(t,.38,0)+.56*Ease.Ramp(t,.6,.98);
                Round(TideLift(q,r),r,crane&&i>3?TMark:TFur);
                if(crane&&i>5)Round(q-body.nose*(r*.74),r*.44,TBib);
                if(i==(crane?9:18)){
                    tideRadius=r+1.17;tideNeck=q;
                    V y=V.Quad(b-a,c-b,head-c,t).Unit(body.up);
                    V x=body.side.Reject(y).Unit(body.side);
                    tideBand=new Axes(x,y,y.Cross(x));
                }
            }
        }else{
            double h=tide==CardTide.Hummer?9.36:tide==CardTide.Dove?12.33:tide==CardTide.Puffin?15.82:14.15;
            int bib=tide==CardTide.Eagle||tide==CardTide.Toucan||tide==CardTide.Puffin?TBib:TFur;
            TideTube(chest,V.Mix(chest,head,.46),head,h,11.42,bib,7);
            tideNeck=V.Mix(chest,head,.27);
            tideRadius=tideRibs.x*.94;
            V y=V.Mix(body.up,(head-chest).Unit(body.up),.68).Unit(body.up);
            V x=body.side.Reject(y).Unit(body.side);
            tideBand=new Axes(x,y,y.Cross(x));
        }
    }
    void TideLeg(int i){
        if(tide==CardTide.Hummer&&tideFlight>.28){
            V tip=hips+body.Project(4.5*(1-i*2),-9.81,-9.97);
            Line3(tip,tip-body.up*3.31,1.54,TFoot);return;
        }
        int s=1-i*2;
        bool longLeg=TideLong,web=tide==CardTide.Puffin||tide==CardTide.Flamingo;
        bool eagle=tide==CardTide.Eagle;
        V root=hips+body.side*(s*(longLeg?7:8.6))+body.nose*2.4;
        V toe=paws[i+2];
        double flying=Ease.Ramp(-(toe-hips).Dot(body.nose),9,32);
        V joint=V.Mix(root,toe,longLeg?.38:.58)-body.nose*((longLeg?5.87:2.31)*(1-flying));
        V axis=body.Turn(.21*s,1.92*flying,0).nose;
        if(longLeg){
            if(tide==CardTide.Flamingo&&i==0){
                double k=Ease.Ramp((toe-hips).Dot(body.up),-27,-12)*(1-flying);
                joint-=body.nose*(10.14*k);
                joint-=body.up*(5.8*k);
                joint+=body.side*(3.8*k);toe+=body.side*(4.45*k);
                axis=V.Mix(axis,body.up*(-1),k).Unit(axis);
            }
            Line3(root,joint,1.89,TFoot);
            Round(joint,2.33,TFoot);
            Line3(joint,toe,1.56,TFoot);
        }else{
            TideTube(root,V.Mix(root,joint,.42),joint,6.79,eagle?4.67:3.14,TFur,4);
            Line3(joint,toe,2.07,TFoot);
        }
        if(web){
            TideRibbon(toe-axis*.43,toe+axis*6.29,body.side,5.72,1.97,TFoot);
        }
        for(int j=-1;j<=1;j++){
            V tip=TideLift(toe+body.side*(j*(web?4.66:3.26))+axis*((web?8.62:7.41)-1.72*Math.Abs(j)),1.42);
            Line3(toe,tip,web?1.57:1.25,TFoot);
            if(eagle)Line3(tip,TideLift(tip+axis*1.75-body.up,1.06),1.1,TJet);
        }
    }
    void TideFan(){
        if(tide==CardTide.Swallow||tide==CardTide.Hummer){TideFork();return;}
        bool dove=tide==CardTide.Dove,crane=tide==CardTide.Crane;
        double sweep=.07*Math.Sin(beat*3.33);
        double size=tide==CardTide.Eagle?26.74:tide==CardTide.Cockatoo?31.86:
            tide==CardTide.Toucan?27.67:dove?26.18:crane?24.16:17.75;
        V root=hips-body.nose*5.8;
        for(int j=-3;j<=3;j++){
            double a=(dove?.155:.081)*j*(1+.39*tideFlight);
            double pitch=dove?.24+.14*Math.Sin(beat*2.28):crane?-.37:.015+.15*p.cradle.y;
            var basis=body.Turn(sweep-a,pitch,0);
            V first=root+body.side*(j*1.41);
            V last=TideLift(first-basis.nose*(size-Math.Abs(j)*(dove?.59:1.28)),2.18);
            int paint=tide==CardTide.Eagle||dove||tide==CardTide.Cockatoo?(j%2==0?TBib:TFoam):TQuill;
            TideRibbon(first,last,body.side,3.55,1.79,paint);
            if(tide==CardTide.Toucan)TideRibbon(V.Mix(first,last,.67),last+body.nose*(-1),body.side,3.12,1.92,TWhite);
        }
    }
}
#endif
