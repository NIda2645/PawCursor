#if PAW_CARD_LAB
using System;
internal sealed partial class Cat
{
    static bool TideMottle(V v){
        double u=Ease.Fraction((v.x+.26*v.z)/10+.23)-.5;
        double h=Ease.Fraction((v.z-.37*v.y)/9.3+.46)-.5;
        return u*u+h*h<.046;
    }
    void TideShorePose(){
        if(tide==CardTide.Dragonfly){
            tideCrown=new V(15.2,11.73,12.68);
            double hover=tideWake*(1-Ease.Limit(p.cradle.z));
            p.offset.y+=hover*(9.81+1.52*Math.Sin(beat*3.21));
            p.ground*=1-hover;
            p.look.y-=.13;
        }else{
            tideCrown=new V(22.42,13.58,16.87);
            p.head.z+=2.56;p.head.y-=4.76;
            p.look.y-=.13;
        }
    }
    void TideTusk(){
        V basePoint=head+face.Project(-1.91,4.19,14.23);
        var jaw=face.Turn(-.028,-.28,0);
        for(int i=0;i<=24;i++){
            double u=i/24.0;
            double radius=3.18-2.38*u;
            V q=basePoint+jaw.nose*(33.82*u);
            TideOval(q,jaw,new V(radius,radius,1.98),TBill);
            double phase=9.31*u*3.14;
            V spiral=q+jaw.Project(Math.Cos(phase)*radius,Math.Sin(phase)*radius,0);
            Round(spiral,.82-.32*u,TSand);
        }
        TideSmile(16.46,-3.37,6.79,TJet);
    }
    void TideWalrus(){
        V mass=V.Mix(hips,chest,.53);
        TideRib(TideLift(mass,17.16),body,21.37,17.16,26.97);
        TideTube(chest,(chest+head)*.5,head,16.74,13.52,TFur,6);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=V.Mix(chest,head,.22);tideRadius=19.72;
        for(int s=-1;s<=1;s+=2){
            int i=s>0?0:1;
            double phase=tideWave-.21*s*tideTurn;
            double stroke=tideWake*(.38+.62*tideSwim);
            V arm=chest+body.Project(s*15.78,-4.61,-2.1);
            V elbow=arm+body.Project(s*9.63,-3.83+3.41*stroke*Math.Cos(phase),-4.74);
            V paddle=arm+body.Project(s*(15.71+4.14*stroke*Math.Cos(phase)),
                -9.68+6.38*stroke*Math.Cos(phase),-9.63-10.24*stroke*Math.Sin(phase));
            paddle=V.Mix(paddle,paws[i],i==0?p.slapL:p.slapR);
            TideRibbon(arm,elbow,body.nose,7.16,5.15,TFoot);
            for(int j=-1;j<=1;j++){
                V digit=paddle+body.Project(s*3.36,-.58,j*4.21);
                TideRibbon(elbow,digit,body.nose,3.63,2.84,TFoot);
            }
            V tip=hips+body.Project(s*13.47-6.26*tideTurn,1.79+8.62*stroke*Math.Sin(phase-1.29),-26.85);
            TideRibbon(hips-body.nose*5.63,tip,body.side,8.57,3.52,TQuill);
            V root=head+face.Project(s*9.84,-5.73,13.1);
            V end=TideLift(root+face.Project(s*.78,-16.74,4.35),1.61);
            TideTube(root,root+face.Project(s*1.87,-9.13,6.74),end,3.14,1.14,TWhite,13);
            V pad=head+face.Project(s*4.94,-4.73,14.28);
            TideOval(pad,face,new V(7.82,6.86,5.53),TBib);
            for(int j=0;j<3;j++){
                V a=pad+face.Project(s*3,2.16-j*2.13,4.92);
                V b=pad+face.Project(s*(13.23+j*1.24),1.27-j*3.37,6.52);
                TideTube(a,V.Mix(a,b,.51)+face.up*1.14,b,.89,.57,TCream,9);
                Round(a,.83,TMark);
            }
        }
        V button=head+face.Project(0,-.54,17.71);
        TideOval(button,face,new V(5.92,3.39,3.36),TBill);
        for(int s=-1;s<=1;s+=2)Round(button+face.Project(s*2.18,.12,2.92),1.21,TJet);
        if(p.mouth>.15)TideOval(button-face.up*9.54,face,new V(5.1,3.66*p.mouth,1.13),TPlum);
    }
    void TideSkipper(){
        V axis=(chest-hips).Unit(body.nose);
        V cross=body.side.Reject(axis).Unit(body.side);
        var frame=new Axes(cross,cross.Cross(axis),axis);
        TideRib((hips+chest)*.5,frame,12.41,11.34,20.52);
        TideOval(head,face,tideCrown,TSkull);
        tideNeck=head-face.Project(0,5.84,4.67);
        tideBand=face.Turn(0,.19,0);tideRadius=15.74;
        double rise=Ease.Window(Ease.Fraction(beat*.38),.11,.33,.69,.91)*tideWake;
        for(int j=0;j<=14;j++){
            double u=j/14.0;
            V root=tideMass+frame.Project(0,8.86,9.66-u*23.51);
            double height=(7.44+9.61*rise)*Math.Sin(Math.PI*(u*.88+.08));
            V tip=root+frame.Project(0,height,-7.86*(1-.34*rise));
            TideRibbon(root,tip,frame.nose,2.74,1.62,j%3==0?TMark:TFoot);
            if(j%3==0)Round(tip,1.63,TBill);
        }
        V rootTail=hips-frame.nose*4;
        var fin=frame.Turn(-.43*Math.Sin(tideWave),0,.17);
        TideTube(rootTail,rootTail-fin.nose*11,rootTail-fin.nose*21,7.7,3.05,TFur,10);
        TideFishFin(rootTail-fin.nose*18,fin,11.53,7.93,1.83,TQuill,TFoot);
        for(int s=-1;s<=1;s+=2){
            double wink=Ease.Pulse(Ease.Fraction(beat*.46+s*.057),.58,.097);
            V eye=head+face.Project(s*7.31,10.61-wink*5.68,5.87);
            TideOrb(eye,face.Turn(s*.14,-.17,0),6.93,TFur);
            V shoulder=chest+frame.Project(s*8.4,-1.76,-1);
            double stroke=tideWake*(.43+.57*tideSwim);
            double wave=tideWave+.17*s;
            V end=shoulder+frame.Project(s*(13.27+3.42*stroke*Math.Cos(wave)),
                -5.24+5.17*stroke*Math.Sin(wave),-8.14-7.32*stroke*Math.Cos(wave));
            end=V.Mix(end,paws[s>0?0:1],s>0?p.slapL:p.slapR);
            TideRibbon(shoulder,end,frame.nose,6.84,3.41,TFoot);
            for(int k=-1;k<=1;k++){
                V last=end+frame.Project(s*4.38,1.31*k,k*3.54-4.62);
                TideRibbon((shoulder+end)*.5,last,frame.nose,2.62,2.45,k==0?TQuill:TFoot);
            }
        }
        TideSmile(14.5,-1.81,8.38,TMark);
    }
    void TideHorned(){
        V q=V.Mix(hips,chest,.64);
        TideRib(TideLift(q,15.52),body,23.51,15.52,21.49);
        TideOval(head,face,tideCrown,TSkull);
        // The horned frog's wide jaw rides above the band and the forelegs.
        tideNeck=V.Mix(chest,head,.27)-body.up*(look.CardNeck>0?3.24:.81);tideRadius=21.59;
        for(int i=0;i<4;i++){
            int s=i%2==0?1:-1;
            bool front=i<2;
            V foot=TideLift(paws[i],2.21);
            V start=(front?chest:hips)+body.Project(s*13.74,0,front?2:0);
            V elbow=(start+foot)*.5+body.Project(s*(front?6.21:11.39),3.1,front?-6.81:7.18);
            TideTube(start,V.Mix(start,elbow,.42),elbow,front?6.17:10.87,front?4.37:8.36,TFur,8);
            Round(elbow+body.up*(front?3.74:7.26),front?2.92:4.54,TMark);
            TideTube(elbow,V.Mix(elbow,foot,.58),foot,front?4.36:5.61,2.61,TFoot,9);
            for(int j=-1;j<=1;j++){
                V toe=TideLift(foot+body.Project(j*3.54+s*.81,-.74,5.53-1.21*Math.Abs(j)),1.36);
                Line3(foot,toe,1.47,TFoot);
                Round(toe,1.79,TBill);
            }
            if(!front)continue;
            V eye=head+face.Project(s*12.27,9.49,6.79);
            V peak=eye+face.Project(s*3.78,12.82,-5.91);
            TideTube(eye,eye+face.Project(s*1.18,6.32,-3.21),peak,8.11,1.26,TFur,10);
            TideOrb(eye+face.nose*3.19,face.Turn(.29*s,-.17,0),7.08,TMark);
            Round(head+face.Project(s*3.82,2.54,16.38),.92,TMark);
        }
        double open=Ease.Limit(p.mouth);
        for(int i=-14;i<=14;i++){
            double u=i/14.0;
            V pt=head+face.Project(21.86*Math.Sin(u),-2.21+2.68*u*u,16.96*Math.Cos(u));
            Round(pt,1.02,TMark);
        }
        if(open>.12)TideOval(head+face.Project(0,-3.64,15.12),face,new V(13.6,4.61*open,2.41),TPlum);
    }
}
#endif
