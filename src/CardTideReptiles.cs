#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    bool cobraLive;
    V cobraHead;
    double cobraClock,cobraCurve,cobraWave;
    void TideUncoil(){
        // The small-animal rig can engage a stride in two frames. Let that
        // change travel down the spine before the last loop opens or closes.
        double dt=beat-cobraClock;
        if(!cobraLive||CardReduced||dt<0||dt>.25){
            cobraWave=tideWave;cobraCurve=tideSwim;
        }else{
            if(CardState=="walk"||CardState=="run"||CardState=="idle"||CardState=="sit")
                p.head=V.Mix(cobraHead,p.head,Ease.Follow(11.67,dt));
            cobraCurve+=Ease.Bound(tideSwim-cobraCurve,-2.42*dt,3.03*dt);
            cobraWave=Ease.Delta(cobraWave+dt*Ease.Mix(1.77,8.14,cobraCurve));
        }
        cobraHead=p.head;
        cobraClock=beat;cobraLive=true;
        tideWave=cobraWave;tideSwim=cobraCurve;
    }
    void TideCobra(){
        double travel=tideSwim;
        V origin=hips+body.Project(6.81*travel*Math.Sin(tideWave),0,-9.32*(1-travel));
        V q=origin;
        for(int j=0;j<=66;j++){
            double f=j/66.0;
            double wave=.91*Math.Cos(tideWave-8.31*f);
            // The straight section advances from the hood towards the tail.
            // Keep the remaining coil's curvature instead of rotating every
            // tail tangent through a full revolution on a start or stop.
            double angle=Ease.Mix(1.49,wave,travel)+6.68*Math.Max(0,f-travel);
            double radius=7.89-.77*f-5.63*Ease.Ramp(f,.58,1);
            double length=Ease.Mix(119.32,69.5,travel)/66;
            if(j>0)q+=body.Project(Math.Sin(angle)*length,0,-Math.Cos(angle)*length);
            V coil=q+body.up*(1.64*Ease.Pulse(f,.29,.28)-5.2*Ease.Ramp(f,.76,1));
            double wag=4.1*Math.Sin(beat*3.86)*Ease.Ramp(f,.81,1)*tideWake;
            coil+=body.Project(.87*wag,Math.Max(0,wag),0);
            int dye=j%10<3?TMark:j%10==3?TBill:TFur;
            Round(TideLift(coil,radius),radius,dye);
        }
        V chin=head-face.Project(0,1.4,3.16);
        V bend=V.Mix(origin,chin,.52)-body.nose*11.51;
        double alert=Ease.Ramp((chin-origin).Length,17.42,41.32);
        double hoodWidth=(.82+.18*Math.Sin(beat*2.41))*(1-.29*travel);
        double spread=Ease.Limit(.41*hoodWidth+.51*alert+.39*p.mouth);
        double shine=.5+.5*Math.Cos(beat*2.3);
        tideRadius=11.41;
        for(int i=0;i<=44;i++){
            double f=i/44.0;
            V neck=V.Quad(origin,bend,chin,f);
            V y=V.Mix(bend-origin,chin-bend,f).Unit(body.up);
            V x=V.Mix(body.side,face.side,f).Reject(y).Unit(body.side);
            Axes frame=new Axes(x,y,y.Cross(x));
            double arc=Ease.Window(f,.04,.62,.72,1);
            double r=8.45-2.46*f;
            double w=r+21.94*spread*arc;
            V hood=neck-frame.nose*.24;
            TideOval(hood,frame,new V(w+1.11,6.61,4.24),TMark);
            TideOval(hood+frame.nose*.31,frame,new V(.88*w,6.38,5.26),TBill);
            TideOval(neck,frame,new V(r+1.42,4.83,r),TFur);
            TideOval(neck+frame.nose*(r*.67),frame,new V(r*.81,4.66,r*.47),i%14==0?TBill:TBib);
            if(i==34){
                tideNeck=neck+frame.nose*3.74;
                tideBand=frame;
            }
            if(i==28){
                for(int s=-1;s<=1;s+=2){
                    V mark=hood+frame.Project(w*.574*s,0,-3.56);
                    TideOval(mark,frame,new V(5.61,6.91,2.49),TMark);
                    TideOval(mark-frame.nose*1.28,frame,new V(3.72,4.62,1.68),TBib);
                    Round(mark+frame.Project(0,-.44,-2.42),2.59,TMark);
                    V end=hood+frame.Project(0,-2.43,-3.84);
                    Line3(mark,end,1.47,TMark);
                    V stripe=hood+frame.Project(w*.688*s,.36,4.19);
                    TideOval(stripe,frame,new V(3.23+shine*.54,5.44,1.49),TMark);
                }
            }
        }
        TideOval(head,face,tideCrown,TSkull);
        TideSmile(14.61,-2.34,6.71,TMark);
        for(int s=-1;s<=1;s+=2)Round(head+face.Project(s*2.47,2.12,14.87),.86,TMark);
        double lick=Ease.Window(Ease.Fraction(beat*.39),.12,.24,.4,.51)*tideWake;
        lick=Math.Max(lick,p.mouth)*(1-p.stretch);
        V mouth=head+face.Project(0,-2.61,14.83);
        if(lick>.08){
            V fork=mouth+face.Project(1.3*Math.Sin(beat*18),-1.31,9.42)*lick;
            Line3(mouth,fork,1.12,TFoot);
            for(int s=-1;s<=1;s+=2)Line3(fork,fork+face.Project(2.37*s,-.43,3.64)*lick,.71,TFoot);
        }
        paws[0]=paws[1]=mouth;
    }
    void TideCroc(){
        V z=(chest-hips).Unit(body.nose);
        V x=body.side.Reject(z).Unit(body.side);
        var a=new Axes(x,x.Cross(z),z);
        TideRib(TideLift(V.Mix(hips,chest,.43),12.13),a,16.39,12.13,23.43);
        TideTube(chest,(chest+head)*.5,head,12.64,10.43,TFur,8);
        tideNeck=V.Mix(chest,head,.23);tideRadius=16.39;
        tideBand=a.Turn(0,-1.38,0).Turn(-1.23,0,0);
        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;
            bool front=i<2;
            V root=(front?chest:hips)+a.Project(10.37*s,-1.7,1.45);
            double phase=tideWave-(front?0:1.24)+.21*s;
            double tuck=Ease.Limit(.26+.69*tideSwim);
            V foot=root+a.Project(s*(14.33-9.37*tuck+1.47*Math.Sin(phase)),
                -6.74+1.83*Math.Sin(phase),-8.12-7.64*tuck+3.18*Math.Cos(phase));
            if(front)foot=V.Mix(foot,paws[i],s>0?p.slapL:p.slapR);
            V arm=V.Mix(root,foot,.51)+a.Project(6.17*s,.67,front?-2.1:3.24);
            TideTube(root,V.Mix(root,arm,.51),arm,6.6,4.36,TFur,6);
            TideTube(arm,V.Mix(arm,foot,.47),foot,4.34,3.46,TFoot,6);
            for(int j=-1;j<=1;j++){
                V end=foot+a.Project(2.61*j+.69*s,-1.21,-5.63+1.29*Math.Abs(j));
                Line3(foot,end,1.77,TFoot);
                Round(end-a.nose,1.38,TBib);
            }
        }
        double motion=tideWake*(.43+.57*tideSwim);
        V start=hips-a.nose*2.21;
        for(int i=0;i<=26;i++){
            double t=i/26.0;
            double radius=11.61-9.72*t;
            double sway=(18.42*Math.Sin(tideWave-4.93*t)*motion-7.41*tideTurn)*t;
            V q0=TideLift(start+a.Project(sway,-7.47*t,-43.71*t),radius);
            Round(q0,radius,TFur);
            if(i%3==0){
                V peak=q0+a.Project(0,.98*radius,-.86);
                TideOval(peak,a,new V(1.92,3.44-2.14*t,2.76),TMark);
            }
        }
        for(int i=-2;i<=2;i++)for(int s=-1;s<=1;s+=2){
            double section=Math.Sqrt(1-.105*i*i);
            V plate=tideMass+a.Project(s*5.4,11.13*section,i*7.29);
            TideOval(plate,a,new V(3.17,3.16,5.68),TQuill);
            TideOval(plate+a.up*2.64,a,new V(1.36,1.68,3.46),TBill);
        }
        TideOval(head,face,tideCrown,TSkull);
        V snout=head+face.Project(0,-1.53,16.64);
        double gap=2.46+6.27*p.mouth;
        V chin=snout-face.up*(4.49+gap);
        TideOval(snout,face,new V(12.82,5.81,17.81),TFur);
        TideOval(chin,face,new V(12.56,3.83,17.6),TBib);
        TideOval(V.Mix(snout,chin,.6),face,new V(12.63,1.31+.51*gap,17.81),TMark);
        for(int s=-1;s<=1;s+=2){
            V ridge=head+face.Project(9.58*s,7.44,5.94);
            TideOrb(ridge,face.Turn(.27*s,-.13,0),6.81,TFoot);
            V bump=snout+face.Project(4.81*s,3.34,13.24);
            Round(bump,2.81,TWarm);Round(bump+face.Project(.21*s,2.1,1.01),1.29,TMark);
        }
        for(int j=-6;j<=6;j++){
            double angle=j*.28;
            V root=snout+face.Project(12.1*Math.Sin(angle),-2.18,16.89*Math.Cos(angle));
            V tip=root-face.up*(4.76+.14*Math.Abs(j));
            if(j%2==0){root-=face.up*(gap+1.79);tip=root+face.up*4.17;}
            TideTube(root,V.Mix(root,tip,.36),tip,1.47,.47,TWhite,4);
        }
    }
}
#endif
