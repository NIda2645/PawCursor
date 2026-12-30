#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Each quill grows from the back, with a dark shaft, pale band and
    // tapered cap. The three rows open in sequence from shoulders to rump.
    void ForestSpines(){
        for(int row=0;row<3;row++){
            double offset=.62-row*.31;
            V anchor=V.Mix(hips,chest,offset);
            double open=Ease.Ramp(homeAct,.17*row,.68+.16*row);
            int count=row==2?8:5+row;
            for(int j=0;j<count;j++){
                double v=(double)j/(count-1)*2-1,angle=v*(1.25+.19*open);
                double x=Math.Sin(angle),y=Math.Cos(angle);
                V root=anchor+body.Project(10.18*x,11.76*y,0);
                double sweep=-homeLift*(2.84+.64*row)-4.67*p.snooze+3.79*p.call;
                double rise=(12.98+(2-row)*4.63+10.72*open+sweep)*(1-.64*p.tuck);
                double back=(16.71+row*5.63-7.18*open-.58*sweep)*(1-.33*p.tuck);
                double sway=Math.Sin(homeClock*8.21+j*.54-row*.32)*open;
                V ray=body.Project(x*(12.89+6.41*open),y*rise+1.79*sway,-back);
                V dir=ray.Unit(body.nose);
                V side=body.side.Reject(dir).Unit(body.up);
                var spike=new WearFrame(this,root,new Axes(side,dir.Cross(side),dir),1);
                double d=ray.Length*(.95+.09*Math.Sin(j*2.41+.63*row));
                spike.Oval(0,0,d*.28,5.22,5.22,d*.51,HmMark);
                spike.Oval(0,0,d*.64,3.57,3.57,d*.31,HmCoat);
                spike.Oval(0,0,d*.82,2.42,2.42,d*.21,HmMark);
                if((j+row)%3!=1)spike.Oval(0,0,d,1.62,1.57,d*.17,HmBib);
            }
        }
    }

    void HomeForestTail(WearFrame f){
        double s=HomeTailSide,wag=homeWag;
        if(home==CardHome.Bear){
            f.Dot(1.34*wag,3.26,-5.93,5.48,HmPatch);return;
        }
        if(home==CardHome.Mole){
            f.Curve(new V(),new V(s*4.41,1.58,-10.39),new V(s*8.36,5.59+3.67*wag,-13.94),
                2.49,.82,HmBlush,14);return;
        }
        if(home==CardHome.Porcupine){
            for(int j=-2;j<=2;j++){
                var tip=f.Turn(.29*j,.07+.27*homeAct,0);
                tip.Oval(0,0,-7.33,2.93,3.34,9.11,HmMark);
                tip.Oval(0,0,-14.88,1.69,1.83,4.18,HmBib);
            }
            return;
        }
        if(home==CardHome.Lynx){
            var brush=f.Turn(-.42*s-.48*wag,.35+.34*homeAct,0);
            brush.Oval(0,2.31,-9.16,5.94,6.51,11.89,HmCoat);
            brush.Oval(0,2.88,-18.37,5.31,5.66,6.44,HmMark);
            brush.Oval(0,-.87,-12.71,4.61,3.87,5.81,HmBib);return;
        }
        if(home==CardHome.Papillon){
            var plume=f.Turn(-.22*s-.31*wag,0,0);
            double width=s*(13.89+4.31*wag),high=14.81*(1-.58*p.tuck),back=12.83;
            double turn=4.36-.94*p.tuck;
            ArcBasis(plume,high,back,turn,width,HmBib,HmSoft);
            for(int j=0;j<=28;j++){
                double u=j/28.0,angle=u*turn,arch=Math.Sin(Math.PI*u);
                double x=width*u,y=high*(1-Math.Cos(angle)),z=-back*Math.Sin(angle);
                plume.Dot(x,y,z,4.16+3.42*arch-1.61*u,HmLoop);
                if(j>=9 && j<=26 && j%3==0){
                    var wisp=plume.Move(x,y,z).Turn(.21*s,.39-.77*u,.36*s);
                    wisp.Oval(1.51*s,-4.63,0,3.72,7.69+1.23*arch,3.68,HmLoopTip);
                }
            }
            return;
        }
        var train=f.Turn(-s*(.14+stand*.44)-wag*.36,0,0);
        for(int j=-2;j<=2;j++){
            V end=new V(s*(6.22+7.73*wag)+2.8*j,-21.19-2.96*Math.Sin(j*1.81),-21.83+1.68*j);
            end.y+=(11.12+1.07*j)*homeLift;end.z-=6.83*homeLift;
            V bend=new V(j*3.21,8.32+3.83*homeLift,-17.3);
            V start=new V(1.62*j,1.3,0);
            V q=train.axes.Transform(start);
            for(int k=1;k<=4;k++){
                V next=train.axes.Transform(V.Quad(start,bend,end,k*.25));
                V axis=(next-q).Unit(body.nose),side=body.side.Reject(axis).Unit(body.up);
                var lockOfHair=new WearFrame(this,train.origin+(q+next)*.5,
                    new Axes(side,axis.Cross(side),axis),1);
                double width=5.22-.54*k;
                lockOfHair.Oval(0,0,0,width,width,(next-q).Length*.54+3.12,j%2==0?HmPatch:HmBib);
                q=next;
            }
        }
    }

    int ForestBack(double u,double h,double side){
        int c=fur;
        double bib=Ease.Ramp(h,-3,-11);
        switch(home){
            case CardHome.Papillon:
                double islands=Math.Min(Ellipse(u-.23,side+6.1,.31,13.82),Ellipse(u-.52,side-8.2,.22,8.61));
                c=Blend(c,house.Patch,Ease.Ramp(islands,1.08,.89)*Ease.Ramp(h,-5,3));
                c=Blend(c,stripe,Ease.Ramp(islands,.69,.52)*Ease.Ramp(h,3,11));break;
            case CardHome.Lynx:
                double row=h*.133+u*.47,shift=side>0?.41:0;
                double dx=Ease.Fraction(u*4.17+.47*Math.Floor(row)+shift)-.49;
                double dy=Ease.Fraction(row)-.52;
                double dot=(dx+.36*dy)*(dx+.36*dy)+dy*dy*.78;
                c=Blend(c,house.Patch,Ease.Ramp(h,1,13)*.51);
                c=Blend(c,stripe,.88*Ease.Ramp(dot,.041,.021)*Ease.Ramp(h,-8,0));break;
            case CardHome.Pony:
                double patch=Math.Min(Ellipse(u-.22,side+8.2,.25,11.78),Ellipse(u-.68,side-4.4,.22,15.61));
                bib=Math.Max(bib,Ease.Ramp(patch+.036*h,1.04,.89));
                bib=Math.Max(bib,Ease.Ramp(u+.021*side,.92,1.19));break;
            case CardHome.Bear:
                c=Blend(c,house.Patch,Ease.Ramp(h,3,-17)*.48);
                bib*=.18;break;
            case CardHome.Mole:
                c=Blend(c,stripe,Ease.Ramp(h,0,18)*.63);bib*=.6;break;
            case CardHome.Porcupine:
                c=Blend(c,stripe,Ease.Ramp(h,-1,11));bib*=.27;break;
        }
        return Blend(c,muzzle,bib);
    }
    int ForestMask(double x,double y,double z){
        double a=Math.Abs(x),front=Ease.Ramp(z,0,7);
        int c=fur;
        switch(home){
            case CardHome.Papillon:
                double patch=Ease.Ramp(a-.022*(y-4)*(y-4),2.63,3.71)*Ease.Ramp(y,-10,-6.3);
                c=Blend(fur,house.Patch,patch);
                c=Blend(c,stripe,patch*Math.Max(Ease.Ramp(y,6.5,10.5),Ease.Ramp(z,8,-1)));
                break;
            case CardHome.Lynx:
                double cheek=Ease.Ramp(y-.027*a*a,-3.36,-6.17);
                c=Blend(c,muzzle,cheek*front);
                c=Blend(c,stripe,front*Ease.Ramp(y,6.9,10.38)*
                    Math.Max(Ease.Pulse(a-.38*y,-.93,1.47),Ease.Pulse(a+.27*y,8.8,1.36)));
                c=Blend(c,stripe,front*Ease.Ramp(Ellipse(a-14.12,y+.23*a,4.12,1.19),1.11,.33));break;
            case CardHome.Pony:
                c=Blend(c,muzzle,front*Ease.Ramp(a-.018*y*y,4.37,3.19));break;
            case CardHome.Bear:
                c=Blend(c,house.Patch,front*Ease.Ramp(Ellipse(a-10.86,y-1.34,6.51,6.31),1.15,.56));
                break;
            case CardHome.Mole:
                c=Blend(c,stripe,.49*Ease.Ramp(y,1,13));
                c=Blend(c,muzzle,.63*front*Ease.Ramp(y,-2.11,-8.72));break;
            case CardHome.Porcupine:
                c=Blend(c,house.Patch,front*Ease.Ramp(y,-.44,-4.7));
                c=Blend(c,muzzle,front*Ease.Ramp(y,-7.41,-12.61));break;
        }
        return c;
    }
}
#endif
