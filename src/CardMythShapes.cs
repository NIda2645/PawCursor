#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The clock is absolute. A card thumbnail can render a single pose and
    // the live companion can skip frames without losing the follow-through.
    double cubTime,cubWake,cubShow,cubQuiet,cubSwim;
    int priorCub;
    bool CubHat {get{return look.CardHead!=0 || look.Hat!=HatType.None;}}
    void CubPose()
    {
        // Let an interrupted idle flourish settle while the legs take the
        // first step. A thumbnail, seek or new roster entry starts cleanly.
        double dt=beat-cubTime;
        bool pivot=myth==CardMyths.Kappa&&CardRestWalk&&CardState=="walk";
        bool rest=!CardReduced&&CardSeconds<0&&(CardState=="idle"||CardState=="sit"||pivot);
        bool swimming=CardState=="run"||(CardState=="walk"&&!pivot)||CardState=="pounce";
        if(CardReduced||priorCub!=myth||dt<=0||dt>.13){
            cubQuiet=rest?1:0;cubSwim=swimming?1:0;
        }else{
            cubQuiet=Ease.Limit(cubQuiet+(rest?4.43:-6.04)*dt);
            cubSwim=Ease.Limit(cubSwim+(swimming?3.88:-3.31)*dt);
        }
        priorCub=myth;
        if(!CardReduced&&look.CardTrick==CardGestures.Ripple&&CardSeconds>=0)
            cubSwim=Math.Max(cubSwim,CardGestures.RippleTravel(CardSeconds/CardGestures.Duration(CardGestures.Ripple)));
        cubTime=CardReduced?.38:beat;
        cubWake=Ease.Ramp(p.head.y,21,47)*(1-Ease.Limit(p.tuck+.82*p.snooze));
        if(IsWild)cubWake=Ease.Ramp(p.head.y,7,19)*(1-Ease.Limit(p.tuck+.95*p.snooze));
        cubShow=Ease.Smooth(cubQuiet)*cubWake*Ease.Window(Ease.Fraction(cubTime*.207),.13,.27,.46,.60);
        cubShow*=1-Ease.Limit(p.call+p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch+p.spinner+p.gesture);
        double t=cubTime,listen=Ease.Pulse(Ease.Fraction(t*.241),.46,.11)*cubWake;
        // These little spirits have eyelids even though their source
        // skeletons keep the eyes open. Close them as the nap deepens.
        if(myth==CardMyths.Blossom||myth==CardMyths.Moonlet||
           myth==CardMyths.Firefly||myth==CardMyths.Genie)
            p.open*=1-Ease.Ramp(p.snooze,.18,.94);
        if(myth==CardMyths.Moon){
            p.spreadL+=.22+.16*listen;p.earR+=.12+.29*listen;
        }else if(myth==CardMyths.Qilin){
            p.spreadL+=.93+.12*listen;p.spreadR+=.93;
            p.earL+=.20;p.earR+=.22;
        }else if(myth==CardMyths.Phoenix){
            double flutter=Ease.Window(Ease.Fraction(t*.256),.11,.21,.41,.50)*cubWake;
            double lift=flutter*(.54+.46*Math.Sin(t*13.6));
            p.fl+=new V(8,11,1)*lift;p.fr+=new V(-8,11,1)*lift;
        }else if(myth==CardMyths.Fox){
            p.earL+=.13*listen;p.earR-=.075*listen;
        }else if(myth==CardMyths.Tiger){
            p.earL+=.17*listen;p.earR-=.11*listen;
            p.look.z+=.18*cubShow;p.look.x-=.33*cubShow;
        }else if(myth==CardMyths.Pegasus){
            p.head.y+=1.8*cubShow;
            p.look.y-=.14*cubShow;p.earR+=.15*listen;
        }else if(myth==CardMyths.Baku){
            p.head.y+=1.7*cubShow;p.look.y-=.21*cubShow;
        }else if(myth==CardMyths.SunCrow){
            double lift=cubShow*(.56+.44*Math.Sin(t*7.3));
            p.fl+=new V(21,24,-2)*lift;p.fr+=new V(-21,24,-2)*lift;
        }else if(myth==CardMyths.Baize){
            p.look.z+=.12*Math.Cos(t*3.2)*cubShow;
            p.look.y-=.105*cubShow;
        }else if(myth==CardMyths.CloudWhale){
            // Lower and lengthen the penguin spine into a buoyant little whale.
            double bob=(1.7+2.76*Math.Sin(t*2.71))*cubWake;
            double rise=bob+6.65*cubShow;
            p.head+=new V(0,-8.4+rise,10.7);
            p.head+=new V(0,8.84,-6.35)*p.stretch;
            p.chest+=new V(0,1.8+rise,-4.07);
            p.hips+=new V(0,11+rise,-11);
            p.fl.y+=rise;p.fr.y+=rise;
            p.look.y-=.18*cubShow;p.look.z+=.105*Math.Cos(t*2.71)*cubWake;
        }else if(myth==CardMyths.Griffin){
            double bow=cubShow*(.5-.5*Math.Cos(3.61*t+.3));
            p.head.y-=7.08*bow;p.chest.y-=2.5*bow;
            p.look.y+=.48*bow;p.earR-=.18*bow;
        }else if(myth==CardMyths.Blossom||myth==CardMyths.Moonlet){
            double floatY=(2+1.74*Math.Sin(t*2.31))*cubWake;
            p.offset.y+=floatY+5.4*cubShow;
            p.head.y+=3.86*cubWake;p.hips.z+=6.72;
            p.head+=new V(0,-5.01,4.62)*p.stretch;
            p.chest+=new V(0,-6.13,9.21)*p.stretch;
            p.look.z+=.12*Math.Sin(t*2.6)*cubWake;
        }else if(myth==CardMyths.Mushroom){
            double yawn=cubShow*(.65-.35*Math.Cos(t*5.56));
            p.look.y-=.38*yawn;p.happy+=yawn;
            p.mouth+=yawn;p.head.y+=2.9*yawn;
        }else if(myth==CardMyths.Snail){
            p.head.y+=4.3*cubWake;p.hips.y+=7;
            p.look.x+=.33*cubShow;
            p.look.z+=.19*cubShow;
        }else if(myth==CardMyths.ClockMouse){
            double tick=Math.Sin(12.42*t)*cubShow;
            p.look.z+=.23*tick;p.earL+=.34*listen;
            p.head.y+=1.1*tick;p.tailSide+=.22*listen;
        }else if(myth==CardMyths.FrostDeer){
            p.look.y+=.37*cubShow;p.look.z+=.11*listen;
            p.head.y-=6.42*cubShow;p.earR+=.17*listen;
            p.spreadL+=.94;p.spreadR+=.94;
        }else if(myth==CardMyths.Sapling){
            p.hips.y-=12;p.chest.y-=15;p.head.y-=19;
            double free=1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch);
            p.fl.y-=14*free;p.fr.y-=14*free;
            p.look.y+=.36*cubShow;p.head.y+=2.16*cubShow;
            p.fl.x-=4.21*cubShow;p.fr.x+=4.21*cubShow;
        }else if(myth==CardMyths.Firefly){
            p.head.y+=6.24*cubShow;
            p.look.z+=.16*cubShow;p.look.x-=.23*cubShow;
        }else if(myth==CardMyths.Magma){
            double puff=Ease.Pulse(Ease.Fraction(t*1.73),.26,.24)*cubShow;
            p.head.y+=3.35*puff;p.mouth+=.61*puff;
            p.scale+=.049*puff;p.earR+=.28*listen;
        }else if(myth==CardMyths.Crane){
            double lift=cubShow*(.48+.47*Math.Sin(6.12*t));
            p.head.y+=1.92*lift;p.look.y+=.27*cubShow;
            p.fl+=new V(18,13,0)*lift;p.fr+=new V(-18,13,0)*lift;
        }else if(myth==CardMyths.Teapot){
            p.head.y-=8.1;p.look.z+=.14*listen;
            p.head.y+=1.64*cubShow;p.look.y-=.08*cubShow;
        }else if(myth==CardMyths.KunPeng){
            double wave=Math.Sin(t*3.37)*cubWake;
            double rise=3.16*wave+13.21*cubShow;
            p.hips+=new V(0,13.72+rise,-9.12);
            p.chest+=new V(0,2.74+rise,-3.84);
            p.head+=new V(0,-9.81+rise+8.73*cubShow,9.44);
            // Leave the ball between the flippers, clear of the chin.
            p.head+=new V(0,7.64,-4.81)*p.stretch;
            p.look.y-=.18*cubShow;
            p.look.z+=.09*wave;p.look.x+=.21*wave;
        }else if(myth==CardMyths.LionDance){
            double bob=cubShow*(.5-.5*Math.Cos(t*7.27-1.5));
            double shake=Math.Sin(t*9.47)*cubShow;
            p.chest.y-=3.37*bob;
            p.head+=new V(shake*3.32,-6.94*bob+3.41*cubShow,4.52*bob);
            p.look+=new V(.27*shake,.39*bob-.15*cubShow,-.25*shake);
            p.tailSide+=.39*shake;
        }else if(myth==CardMyths.Merling){
            double wave=Math.Sin(t*2.87)*cubWake;
            double lift=3.23*wave+2.17*cubShow;
            p.hips.y+=2.72+lift;p.chest.y+=4+lift;p.head.y+=6.81+lift;
            p.look+=new V(.12*wave,.17*cubShow,-.15*cubShow+.09*wave);
            p.smile+=.73*cubShow;
        }else if(myth==CardMyths.Eclipse){
            double bite=EclipseBite();
            p.head+=new V(4.83*cubShow,4.71*cubShow-6.71*bite,2.23*bite);
            p.look+=new V(.37*(cubShow-bite),-.17*cubShow+.27*bite,.18*cubShow);
            p.open*=1-.89*bite;p.earR+=.44*bite;
        }else if(myth==CardMyths.Kappa){
            double bite=KappaSnack();
            p.hips.y-=13.61;p.chest.y-=16.84;p.head.y-=21.82+5.31*bite;
            double free=1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch);
            p.fl.y-=13.71*free;p.fr.y-=13.71*free;
            p.look+=new V(.12*cubShow,.31*bite,.11*cubShow);
            p.happy+=bite;p.mouth+=.79*bite;
        }else if(myth==CardMyths.Opera){
            double veil=OperaSweep();
            p.head.y+=3.42+4.27*veil;
            p.head.x+=4.1*cubShow*Math.Sin(t*6.17);
            p.look.z+=.28*Math.Sin(t*6.17)*cubShow;
            p.open=Ease.Mix(p.open,1,cubShow*.82)*(1-.94*veil);
            p.happy*=1-.89*cubShow;
        }else if(myth==CardMyths.Kui){
            double air=ThunderJump(),land=ThunderBeat();
            p.offset.y+=13.52*air;
            p.hips+=new V(0,8.72-5.91*land,8.17);
            p.chest+=new V(0,4.21-7.32*land,-2.84);
            p.head+=new V(0,1.48-9.14*land,-4.26);
            p.look.y+=.34*land-.15*air;p.look.z+=.13*air;
            p.open*=1-.93*land;p.mouth+=.38*air;
        }else if(myth==CardMyths.Yeti){
            double rub=cubShow*Ease.Window(Ease.Fraction(t*.207),.12,.18,.321,.365);
            double free=1-Ease.Limit(p.slapL+p.slapR+Math.Abs(p.groom)+p.stretch);
            p.hips.y-=12.13;p.chest.y-=14.33;p.head.y-=17.54+2.51*rub;
            p.fl.y-=13.48*free;p.fr.y-=13.48*free;
            p.head.x+=2.71*Math.Sin(18.82*t)*rub;
            p.look.y+=.38*cubShow;p.look.z+=.21*(cubShow-rub);
        }else if(myth==CardMyths.Genie){
            double wave=Math.Sin(t*3.03)*cubWake;
            double reach=Ease.Limit(p.slapL+p.slapR+p.stretch);
            p.hips.z+=5.98;
            p.hips.y+=24.36;p.chest.y+=24.36;
            p.head.y+=32.77+7.63*cubWake+4.39*cubShow;
            // Swirl out of the lamp to meet a tap. The lamp stays behind
            // the short arms while the gaze and contact points stay live.
            p.head=V.Mix(p.head,new V(p.head.x,40.31,28.61),reach);
            p.chest=V.Mix(p.chest,new V(p.chest.x,28.34,13.64),reach);
            p.hips.z-=12.24*reach;
            p.offset.y+=5.47+3.81*wave+5.22*cubShow;
            p.look.z+=.13*wave;p.look.x+=.29*cubShow;
            p.happy+=.43*cubShow;
        }else if(myth==CardMyths.Mimic){
            double snap=TreasurePop();
            p.head.y-=7.43;p.look.y+=.18*snap;
            p.offset.y+=cubWake*(2.34+2.14*Math.Sin(t*4.34))+5.62*snap;
            p.earL+=.31*snap;p.earR+=.31*snap;
        }else if(myth==CardMyths.Ember){
            double inhale=cubShow*Ease.Pulse(Ease.Fraction(t*.207),.247,.114);
            double blast=DragonSneeze();
            p.head.y+=5.14*inhale-7.73*blast;
            p.head.z+=4.51*blast;
            p.look.y+=-.41*inhale+.28*blast;p.look.x-=.4*cubShow;
            p.open*=1-.98*blast;p.mouth+=.84*blast;
            p.tailSide+=.38*blast;
        }
        CubGlide();
        // The lamp's puff and the wave crest share a single ascent. Leave
        // room for the tip of the tallest cap as the lamp banks away.
        if(myth==CardMyths.Genie){
            double start=CubHat?6:10;
            double space=look.CardHead==8?4.8:CubHat?7:5.8;
            if(p.offset.y>start)p.offset.y=start+space*Math.Tanh((p.offset.y-start)/space);
        }
    }

    V CubHead(double x,double y,double z)
    {
        return head+face.Project(x,y,z)*headSize;
    }

    // Brush strokes are sequences of depth-tested solids, including the
    // tapered tip. Ground contact bends the tips on a roll or a nap.
    void Tuft(V root,V bend,V end,double r0,double wide,double r1,int part)
    {
        int n=(int)Ease.Bound(((root-bend).Length+(bend-end).Length)*.56,5,32);
        for(int i=0;i<=n;i++){
            double u=(double)i/n;
            double r=Ease.Mix(r0,r1,u)+4*u*(1-u)*wide;
            Round(AboveFloor(V.Quad(root,bend,end,u),r),r,part);
        }
    }

    void Petal(V root,V tip,V normal,double width,double depth,int paint)
    {
        V dir=(tip-root).Unit(body.up);
        V side=dir.Cross(normal).Unit(face.side);
        var axes=new Axes(side,dir,side.Cross(dir).Unit(normal));
        V center=(root+tip)*.5;
        Oval(AboveFloor(center,depth),axes,width,Math.Max(1,(tip-root).Length*.55),depth,paint);
    }

    void MoonBunny()
    {
        // Pin osmanthus to the mobile ear.
        Axes a=earBasis[1];
        double s=earScale;
        V blossom=earOrigin[1]+a.Project(3,10.5,4.7)*s;
        Petal(blossom,blossom+a.Project(7.2,8,.8)*s,a.nose,2.9*s,2.6*s,CubMint);
        for(int i=0;i<4;i++){
            double r=i*Math.PI*.5+.21;
            V end=blossom+a.Project(Math.Cos(r)*6.8,Math.Sin(r)*6.8,.9)*s;
            Petal(blossom,end,a.nose,2.83*s,2.27*s,CubAccent);
        }
        Round(blossom+a.nose*2.25*s,2.32*s,CubMilk);
        cubFleckA=blossom+a.side*5;
        cubFleckB=earOrigin[0]+earBasis[0].Project(-6,19,3)*s;

        // Curled cloud tail with a bright crescent on the upper rim.
        V basePt=hips+body.Project(0,3,-12);
        double sway=Math.Sin(cubTime*2.2)*cubWake;
        V bulb=basePt+body.Project(7+3*sway,5+cubWake*3,-7);
        Round(AboveFloor(bulb,10),10,CubBib);
        Round(AboveFloor(bulb+body.Project(-9,-2,1),7),7,CubFur);
        Round(AboveFloor(bulb+body.Project(8,-2,2),6),6,CubFur);
        for(int i=0;i<=19;i++){
            double u=i/19.0,angle=4.72*u-2.23;
            double r=1.03+2.44*Math.Sin(Math.PI*u);
            V q=bulb+body.Project(Math.Sin(angle)*10,12-Math.Cos(angle)*10,-.9);
            Round(AboveFloor(q,r),r,CubGold);
        }
        for(int side=-1;side<=1;side+=2){
            V shoulder=V.Mix(chest,hips,.22)+body.Project(side*12,1,-1);
            double wave=1.5*Math.Sin(cubTime*2.3+side*.13)*cubWake;
            for(int k=0;k<3;k++){
                V end=shoulder+body.Project(side*(19-k*3),wave+9-7.5*k,-11+k*3);
                V bend=shoulder+body.Project(side*(10-k),wave+1-4*k,-2);
                Tuft(shoulder,bend,end,4.1,1.36,1.8,k==1?CubFur:CubBib);
            }
        }
    }

    void JadeQilin()
    {
        double t=cubTime;
        double scale=headSize*(1-.52*p.tuck);
        V basePt=CubHead(0,13,CubHat?-6:3);
        V horn=basePt+face.Project(-2,18,CubHat?-10:-5)*scale;
        Tuft(basePt,basePt+face.Project(1.6,13,1.5)*scale,horn,4.15*scale,-.3,1.66*scale,CubGold);
        V stem=horn-face.up*2*scale;
        for(int side=-1;side<=1;side+=2){
            double lift=(2+Math.Sin(t*2.4+side*.6))*cubWake;
            V bud=stem+face.Project(side*8.6+3.1,4+side*3.35+lift,-1)*scale;
            Petal(stem,bud,face.nose,3.2*scale,2.45*scale,side>0?CubMint:CubTip);
            V tuft=CubHead(side*15,-3,-4);
            Tuft(tuft,CubHead(side*25,-3,-6),CubHead(side*27,4,-9),6,1.7,1.6,CubMark);
            Round(CubHead(side*18,-8.1,-1),5.9,CubTip);
            V fore=CubHead(side*6,13,1);
            Tuft(fore,fore+face.Project(side*2,9,-6)*scale,fore+face.Project(side*7,6.5,-13.5)*scale,4.2,.72,1.4,CubTip);
        }
        for(int i=0;i<7;i++){
            double u=i/6.0;
            V q=V.Mix(CubHead(0,6,-13),chest-body.nose*11,u);
            V tip=q+body.Project(Math.Sin(3*t-u*5)*2.5*cubWake,8,-12+u*4);
            Tuft(q,q+body.up*9,tip,7-u,1.4,2,i%2==0?CubMark:CubTip);
        }
        V root=hips+body.Project(0,2,-10);
        double wave=cubWake*Math.Sin(t*2.22+p.tailSide*.55);
        V tailEnd=root+body.Project(29+5*wave,4+16*cubWake,-17-9*wave);
        Tuft(root,root+body.Project(21,-7,-21),tailEnd,5,0,3.4,CubFur);
        for(int i=0;i<3;i++){
            double flow=3.8*Math.Sin(t*2.4-.62*i)*cubWake;
            V end=tailEnd+body.Project(-3+11*i+flow,17-4*i+flow,-10+i*3);
            Tuft(tailEnd,tailEnd+body.Project(i*7.5,10-8*i,-9),end,3.2,2.58,1.17,i==1?CubTip:CubMark);
        }
        Round(tailEnd+body.nose*2.6,2.7,CubGold);
        cubFleckA=horn-face.side*8; cubFleckB=tailEnd+body.side*10;
    }

    void LuckyPixiu()
    {
        double t=cubTime,wave=cubWake*Math.Sin(t*2.74);
        double sc=headSize*(1-.51*p.tuck);
        for(int side=-1;side<=1;side+=2){
            V start=CubHead(side*(CubHat?11:8),11,-1);
            V top=start+face.Project(side*6,16,-5)*sc;
            Tuft(start,start+face.Project(side*10,9,-4)*sc,top,5.3*sc,.1,2.86*sc,CubGold);
            Tuft(top,top+face.Project(-side*1.7,3,-1)*sc,top+face.Project(-side*5.4,1,0)*sc,
                2.86*sc,.15,1.42*sc,CubMilk);
            // Lion curls frame the head. Their tight scrolls turn in opposite directions.
            for(int i=0;i<4;i++){
                V c=CubHead(side*(20-i*.82),5.7-i*5.6,-3.6+3.35*i);
                Round(c,7.07-i*.32,i%2==0?CubMark:CubTip);
            }
            V curl=CubHead(side*20,-2,6.65);
            for(int i=0;i<=14;i++){
                double a=.41*i,u=i/14.0,r=5.13-u*4.24;
                V q=curl+face.Project(side*r*Math.Cos(a),r*Math.Sin(a),u*.95);
                Round(q,1.57-.44*u,CubMilk);
            }
            V shoulder=V.Mix(hips,chest,.71)+body.Project(side*12,2,-1);
            for(int k=0;k<3;k++){
                double lift=cubWake*(1.8*Math.Sin(t*3.6-.41*k)+1);
                V end=shoulder+body.Project(side*(14-k*2),lift+9-k*6.22,-13+k*4);
                Petal(shoulder,end,body.nose,3.76,3.65,k==1?CubMark:CubGold);
            }
        }
        V root=hips+body.Project(0,1.6,-11);
        double rise=.23+.77*cubWake;
        V c0=root+body.Project(29+wave*2.5,5+rise*15,-7-11*wave);
        V startLoop=c0-body.up*9;
        Tuft(root,root+body.Project(22,3,-15),startLoop,5.02,0,4.32,CubTip);
        var plane=body.Turn(.23+.49*wave,-.16,.1*wave);
        for(int i=0;i<=23;i++){
            double u=i/23.0,a=u*5.34,r=4.32-1.6*u;
            V q=c0+plane.Project(9.4*Math.Sin(a),-9.4*Math.Cos(a),0);
            Round(AboveFloor(q,r),r,CubMark);
        }
        c0=AboveFloor(c0,8);
        cubFleckA=c0+plane.side*9; cubFleckB=c0-plane.side*8;
        Oval(c0,plane,8.1,8.1,3.24,CubGold);
        for(int i=-1;i<=1;i+=2){
            V facePt=c0+plane.nose*2.32*i;
            Oval(facePt,plane,6.51,6.51,1.7,CubMilk);
            Oval(facePt+plane.nose*1.53*i,plane,2.6,2.6,.83,CubDark);
        }
    }

    void FlameChick()
    {
        double t=cubTime,sc=headSize*(1-.48*p.tuck);
        V crown=CubHead(0,13,CubHat?-6:0);
        for(int i=-1;i<=1;i++){
            double a=Math.Abs(i),wave=Math.Sin(3.23*t-.8*i)*cubWake;
            V q=crown+face.Project(12*i,16-5*a+wave,-10+4*a-2*wave)*sc;
            Tuft(crown,crown+face.Project(i*6,14,2.1)*sc,q,3.86,1.28,1.64,CubTip);
            Round(q+face.Project(i,1.73,1.37),3.06,CubAccent);
        }
        for(int i=0;i<2;i++){
            int side=1-i*2;
            V hand=paws[i],shoulder=chest+body.Project(side*13.8,-1.2,1.2);
            double lift=Ease.Ramp(p.Foot(i).y,18,39);
            for(int j=0;j<4;j++){
                V tip=hand+body.Project(side*(14-3.76*j+lift*3),8-j*5.16+5*lift,-10+3.81*j);
                V root=V.Mix(shoulder,hand,.35);
                Tuft(root,V.Mix(root,tip,.5)+body.up*2.6,tip,4.12,1.26,1.71,j%2==0?CubTip:CubWarm);
                Round(AboveFloor(tip,2.3),2.34,CubAccent);
            }
            V covert=V.Mix(hand,shoulder,.43)+body.Project(side*4,.3,3);
            Oval(covert,body.Turn(0,0,side*.57),5.71,9.1,4.42,CubFur);
            Petal(covert+body.Project(side*.3,3,3.35),covert+body.Project(side*2,-2,3.9),body.nose,1.9,1.4,CubMilk);
        }
        // Fan five long plumes. Phase delay travels out from the spine
        // to each separately modelled, gold-tipped feather.
        V basePt=hips+body.Project(0,4,-9);
        for(int j=-2;j<=2;j++){
            double phase=t*2.4-j*.72,side=j*.5,outer=Math.Abs(side);
            double flare=cubWake*(.5+.5*Math.Sin(phase));
            V tip=basePt+body.Project(side*(37+10*flare)+2*Math.Sin(phase-.3),
                4+cubWake*(44-30*outer+6*Math.Cos(phase)),-21-(1-outer)*15);
            V ctrl=basePt+body.Project(side*25,-4+3*flare,-27);
            Tuft(basePt,ctrl,tip,3.5,.79,2.56,j%2==0?CubTip:CubWarm);
            V root=V.Quad(basePt,ctrl,tip,.65);
            V end=tip+(tip-root).Unit(body.up)*6;
            Petal(root,end,body.nose,5.46,4.5,j%2==0?CubTip:CubWarm);
            V spot=V.Mix(root,end,.62);
            if(j==2)cubFleckA=spot+body.side*5;
            if(j==-2)cubFleckB=spot-body.side*5;
            V dir=(end-root).Unit(body.up);
            V normal=body.nose.Reject(dir).Unit(body.up);
            for(int front=-1;front<=1;front+=2){
                V mark=spot+normal*(front*3.95);
                Petal(mark-dir*5.3,mark+dir*4,normal,3.37,1.44,CubAccent);
                Round(AboveFloor(mark+normal*(1.16*front),1.99),1.93,CubMilk);
            }
        }
    }

    // Keep one material per plume. A continuous length coordinate avoids
    // rounding the gradient to the individual spheres used for depth.
    // Resting tips form two uneven waves beside, not above, the ears.
    // The inner plumes open out for the petal flourish.
    static readonly V[] plumeRest={
        new V(-48,1,-13),new V(-49,20,-23),new V(-42,36,-31),new V(-29,42,-22),
        new V(25,44,-37),new V(40,39,-24),new V(48,28,-16),new V(52,12,-32),new V(46,-2,-14)};
    V foxBase;
    V[] foxAxis;
    int FoxSilk(V q,int id){
        int k=id-Tail;
        double t=Ease.Limit((q-foxBase).Dot(foxAxis[k]));
        double part=k%3;
        int baseInk=Blend(fur,muzzle,.25+.68*Ease.Ramp(t,.05,.48));
        int rose=Blend(tipPaint,stripe,.58*Ease.Ramp(t,.76+.03*part,1.04));
        return Blend(baseInk,rose,Ease.Ramp(t,.38+.063*part,.91+.03*part));
    }
    void NineTails()
    {
        double t=cubTime,fold=Ease.Limit(p.tuck);
        double air=Ease.Ramp(p.offset.y,0,16);
        double open=cubWake*(1-.48*air);
        V root=hips+body.Project(2*Math.Sin(p.tailSide),4,-9);
        foxBase=root;
        if(foxAxis==null)foxAxis=new V[9];
        for(int i=-4;i<=4;i++){
            int k=Math.Abs(i);
            double n=i*.25,phase=t*1.94-.54*i;
            double wave=Math.Sin(phase)*cubWake;
            V rest=plumeRest[i+4];
            double side=i<0?-1:1,fan=Ease.Ramp(rest.y,0,44);
            double flourish=Ease.Smooth(cubShow);
            double a=n*1.62;
            double x=Ease.Mix(rest.x,Math.Sin(a)*(53-5.1*(k%2)),flourish);
            double y=Ease.Mix(rest.y,Math.Cos(a)*(57-6*(k%2)),flourish);
            V tip=root+body.Project(x*(.57+.43*open)+2.73*wave,2+open*(y+3*Math.Cos(phase)),
                rest.z-11*air*fan-3*wave);
            V control=root+body.Project(x*.78,-5+open*(y*.18+2.51*wave),rest.z*1.32-5);
            V curl=body.Project(-side*(4.1+2.29*fan)+1.98*wave,4.46+3.1*fan+1.86*wave,6.3*Math.Cos(phase+.47))*open;
            double spread=(1-.36*fold)*(.71+.29*open);
            V end=tip;
            for(int j=0;j<=36;j++){
                double u=j/36.0;
                double width=(3.41-1.44*u+(5.21+.41*(k%2))*Math.Sin(Math.PI*u*u))*spread;
                V q=V.Quad(root,control,tip,u)+curl*(u*u*(4*u-3));
                q+=body.Project(2.01*Math.Sin(phase-u*3),2.15*Math.Cos(phase-u*4),3.4*Math.Sin(phase-u*3.6))*u*open;
                if(open<.74){
                    int node=(int)(u*Segments+.5);
                    V folded=tail[node]+body.Project(n*18*u,Math.Abs(side)*6*u,-7*fan*u);
                    q=V.Mix(q,folded,Ease.Ramp(open,.74,0)*.72);
                }
                end=AboveFloor(q,width);
                Round(end,width,Tail+i+4);
            }
            V path=end-root;foxAxis[i+4]=path*(1.0/Math.Max(path.Squared,1));
            if(i==3)cubFleckA=end+body.side*6;
            if(i==-3)cubFleckB=end-body.side*6;
        }
    }

    void SeaDragon()
    {
        double t=cubTime;
        double sc=headSize*(1-.55*p.tuck);
        for(int side=-1;side<=1;side+=2){
            // Forked antlers, two webbed ear fins and a pair of drifting barbels.
            V a=CubHead(side*(CubHat?13:10),11,-4);
            V elbow=a+face.Project(side*5.2,9,-3)*sc;
            V tine=elbow+face.Project(side*2,11,-5)*sc;
            Tuft(a,elbow+face.side*side*5*sc,tine,4.1*sc,-.6,2.21*sc,CubGold);
            V spur=elbow+face.Project(side*10,6,-1)*sc;
            Tuft(elbow,spur-face.up*7*sc,spur,2.8*sc,-.23,1.93*sc,CubGold);
            Round(tine,2.51*sc,CubMilk);Round(spur,2.34*sc,CubMilk);
            V ear=CubHead(side*15,4,-6);
            for(int j=0;j<3;j++){
                V end=ear+face.Project(side*(15-j*1.85),6-j*6.93,-6+j*4)*sc;
                Petal(ear,end,face.nose,5,3.46,j==1?CubTip:CubMark);
                Tuft(ear+face.nose*2.21,end+face.nose*2,end,1.64,0,1.19,CubMint);
            }
            double drift=Math.Sin(2.5*t+side*.75)*cubWake;
            V cheek=CubHead(side*12.8,-5.1,12);
            V endPoint=cheek+face.Project(side*(21.7+2*drift),.12+drift*4.4,-1.41)*sc;
            Tuft(cheek,cheek+face.Project(side*9,-11+drift,4)*sc,endPoint,1.33,.16,.81,CubMilk);
            Round(AboveFloor(endPoint,1.57),1.56,CubGold);
        }
        for(int i=0;i<5;i++){
            V r=V.Mix(CubHead(0,12,-6),CubHead(0,-11,-16),i*.25);
            V tip=r+face.Project(1.34*Math.Sin(t*3-i*.5),11,-12);
            Tuft(r,r+face.up*9,tip,6,1.5,1.4,i%2==0?CubMark:CubTip);
        }
        for(int i=0;i<5;i++){
            V r=V.Mix(chest,hips,i/4.0)+brow*11;
            V tip=r+brow*(10.6-i*.8)-bodyFwd*6.6;
            Tuft(r,r+brow*8,tip,5.65,0,1.42,CubMark);
        }

        V root=hips+body.Project(0,4,-10);
        double wave=Math.Sin(2.53*t)*cubWake;
        V bend=root+body.Project(30+6*wave,-14,-20);
        V fin=root+body.Project(36+3*wave,2+21*cubWake,-20-8*wave);
            double stream=Ease.Smooth(cubSwim);
            bend=V.Mix(bend,root+body.Project(13.61*Math.Sin(t*5.37-.72),-7.32,-24.16),stream);
            fin=V.Mix(fin,root+body.Project(16.34*Math.Sin(t*5.37+1.81),4.61+7.23*wave,-39.66),stream);
        for(int j=0;j<=24;j++){
            double u=j/24.0,r=6.62-u*3.87;
            V q=V.Quad(root,bend,fin,u)+body.Project(6,1.8*wave,7)*Math.Sin(u*Ease.Tau)*cubWake;
            Round(AboveFloor(q,r),r,CubFur);
            if(j%4==1){
                V end=q+body.Project(2,r+4.14,-2);
                Tuft(q,q+body.up*r,end,3.73,0,1.25,CubTip);
            }
        }
        for(int j=-1;j<=1;j++){
            V end=fin+body.Project(7+j*9.8,14-j*5.2+2.66*wave,-6.71*j);
            Tuft(fin,V.Mix(fin,end,.5)+body.Project(-2,2,-3),end,3.46,1.95,1.25,j==0?CubMint:CubMark);
        }
        // The pearl drifts in a small arc beside the head, then settles.
        V pearl=CubHead(-41.1-3.2*Math.Sin(t*1.8)*cubWake,-15+6.46*Math.Cos(t*2.4)*cubWake,20);
        pearl=AboveFloor(pearl,6);
        cubFleckA=pearl-body.side*6; cubFleckB=pearl+body.side*3;
        Round(pearl,5.46,CubMint);
        Round(pearl+new V(-1.57,-1.79,4.79),1.61,CubShine);
    }

    void CubFeatures()
    {
        switch(myth){
            case CardMyths.Moon:MoonBunny();break;
            case CardMyths.Qilin:JadeQilin();break;
            case CardMyths.Pixiu:LuckyPixiu();break;
            case CardMyths.Phoenix:FlameChick();break;
            case CardMyths.Fox:NineTails();break;
            case CardMyths.Dragon:SeaDragon();break;
            case CardMyths.Tiger:SnowTiger();break;
            case CardMyths.Pegasus:WindHorse();break;
            case CardMyths.Baku:DreamTapir();break;
            case CardMyths.SunCrow:SolarCrow();break;
            case CardMyths.Baize:PeaceBaize();break;
            case CardMyths.Griffin:WindGriffin();break;
            case CardMyths.ClockMouse:ClockworkMouse();break;
            case CardMyths.Magma:VolcanoPuff();break;
        }
    }
}
#endif
