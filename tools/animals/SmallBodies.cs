using System;

internal static partial class AnimalMotion
{
    static bool Bug(Creature a){return a.Gait==GaitType.Bee||a.Gait==GaitType.Butterfly||a.Gait==GaitType.Ladybird;}
    // Encode the wave as a unit vector so it stays continuous over the
    // stride wrap. The third component fades between travel and rest.
    static void LittleStride(Creature a,ref Posture p,double t,double run,double length){
        double sway=S(t),lean=C(t);
        p.cradle=new V(sway,lean,1);
        if(a.Gait==GaitType.Slither){
            p.hips=new V(0,8,0);
            p.chest=new V(6*sway,12,14);
            p.head=new V(9.25*S(t+.12),20.3+1.72*C(t*2),29);
            p.look=new V(.236*lean,-.07,.083*sway);
            return;
        }
        if(a.Gait==GaitType.Creep){
            double support=.65-.16*run;
            p.hips=new V(-3.73*sway,11.9+.87*C(2*t),-11.34);
            p.chest=new V(3.62*sway,13.7+.58*S(2*t),10.7);
            p.head=new V(4.1*sway,18.76+1.1*C(2*t+.1),24.7);
            for(int i=0;i<4;i++){
                int side=i%2==0?1:-1;
                double k=i==0||i==3?0:.5;
                var v=Contact(side*(i<2?21.6:22.1),i<2?12.9:-14.5,t+k,support,length,6.35);
                v.x+=.55*v.y*side;
                p.Put(i,v);
            }
            p.look=new V(-.157*lean,-.051+.043*sway,.085*sway);
            return;
        }
        if(a.Gait==GaitType.Leap){
            // Paired release; toes leave last, palms catch the landing.
            double crouch=Ease.Pulse(t,.137,.132)+Ease.Pulse(t,.814,.107);
            double reach=Ease.Window(t,.113,.32,.56,.8);
            double flight=Ease.Window(t,.18,.44,.475,.76);
            double lift=a.Bounce*(1+.415*run)*flight;
            p.hips=new V(0,14.1+lift+1.36*reach-3.19*crouch,-5-8.83*reach);
            p.chest=new V(0,19+lift+3.86*S(t)-4.04*crouch,7.24+4*reach);
            p.head=new V(0,32+lift+5.4*S(t-.018)-6.7*crouch,12+8.2*reach);
            p.look=new V(0,.12-.216*S(t),.014*sway);
            for(int i=0;i<2;i++){
                int n=1-2*i;
                V back=Contact(16*n,-10.43,t,.213,length,10.8+6*run);
                V front=Contact(10*n,19,t-.697-.013*i,.281,length,15+9*run);
                back.z-=reach*14.8;front.z+=reach*4;
                p.Put(i,front);p.Put(i+2,back);
            }
            return;
        }
        bool flutter=a.Gait==GaitType.Butterfly;
        double air=flutter?.84+.16*run:Ease.Ramp(run,.095,.62);
        double h=Ease.Mix(16.95+.57*S(t*2), (flutter?31.2:27.1)+a.Bounce*(.74*sway+.36*run),air);
        p.hips=new V(1.2*lean,h,-10.5);
        p.chest=new V(.88*lean,h+3.6,2.8);
        p.head=new V(lean,h+11.5,18.25);
        p.look=new V(.09*lean,.132+.067*sway,.1*lean);
        p.roll=.124*lean*air;p.pitch=.095*run;
        p.ground=1-air;
        p.cradle.z=air;
        for(int i=0;i<4;i++){
            int side=i%2==0?1:-1;
            // The front and hind leg on one side swing in phase with the
            // middle leg on the opposite side. Tuck all six for flight.
            V step=Contact(13.25*side,i<2?15:-15,t+(side<0?.5:0),.57,length,4.31);
            V tucked=new V(8.2*side,h-11.5+2.4*S(t*2+i*.23),i<2?6:-16);
            p.Put(i,V.Mix(step,tucked,air));
        }
    }
    static void LittleAction(Creature a,ref Posture p,string state,double t,double jump){
        Posture act=p;
        bool spin=state=="spinFall",happy=state=="purr360",wheel=state=="roll";
        bool wash=state=="wash"||state=="earScratch";
        bool asleep=state=="sleep"||state=="lieDown"||state=="wake";
        bool leap=state=="pounce",pet=state=="pet";
        bool gecko=a.Gait==GaitType.Creep,bug=Bug(a),frog=a.Gait==GaitType.Leap;
        double phase=wheel?act.pitch/Ease.Tau:0;
        double wave=wheel?S(phase):0;
        double cycle=wheel?.5-.5*C(phase):0;
        double pulse=S(t*.52);
        double sleep=asleep?Ease.Ramp(act.head.y,51,23):0;
        double play=state=="knead"?Ease.Window(t,.019,.33,2.13,2.61):0;
        double joy=happy?Ease.Window(t,.03,.32,2.1,2.58):0;
        double clean=wash?Ease.Window(t,.11,.46,2.01,2.36):0;
        double stagger=spin?Ease.Window(t,.08,.54,1.57,2.18):0;
        double down=spin?Ease.Window(t,1.42,1.88,2.68,3.51):0;
        double alert=state=="startle"?Ease.Pulse(t,.23,.197):0;
        double low=Ease.Limit(Math.Max(sleep,down)+(pet?.46+.12*pulse:0));
        double sway=spin?S(t*1.38)*stagger:happy?S(t*1.12)*joy:wave;
        double pump=leap?Ease.Window(jump,.214,.389,.634,.843):0;
        double land=leap?Ease.Pulse(jump,.16,.133)+Ease.Pulse(jump,.821,.117):0;
        double side=1.42*sway+(pet?act.head.x*.37:0);
        p=CleanAction(act,state,t);
        p.cradle=new V(.39*S(t*.31),.39*C(t*.31),0);
        p.look.z+=.148*Ease.Pulse(Ease.Fraction(t/4.85),.34,.14);
        if(a.Gait==GaitType.Slither){
            // Tongue flick and head sweep. Keep the supporting coil on
            // the surface even when the pointer triggers a long dash.
            double glance=S(t*1.39)*play;
            double seek=clean*(.71+.29*S(t*1.51));
            double fold=Ease.Limit(low+.69*cycle+.61*land);
            double lean=side*6.1+1.57*S(t*.308)+glance*6.68+clean*6.2*S(t*.65);
            double surge=leap?Ease.Window(jump,.18,.526,.684,1):0;
            p.hips=new V(0,8,0);
            p.chest=new V(lean*.55,26.8-12.1*fold+pulse-12.7*surge,1+3.1*fold+13*surge);
            p.head=new V(lean,42.3-18.45*fold+pulse-5.6*play-9*seek+3.45*joy+4.25*alert-19.7*surge,
                9.9+6*fold+3*seek+2.1*play+4.17*joy+20*surge);
            p.head.y=Math.Max(21.5,p.head.y);
            p.look.x+=.235*sway+.21*glance+.196*clean*S(t*.65+.14);
            p.look.y+=.07*fold+.117*play+.11*surge;
            p.look.z+=.18*seek;
            p.tiltTip=.91*play+.46*joy+.41*cycle;
            p.mouth=Ease.Limit(.64*surge+.39*play*(1+S(4.4*t))+.28*joy);
            p.cradle=new V(S(t*2.71),C(t*2.71),.883*surge);
            p.fl=p.fr=p.head+new V(0,-1,16);
            return;
        }
        double bob=happy?Ease.Pulse(t,.68,.38)+.71*Ease.Pulse(t,1.47,.355):0;
        double action=wash?clean*S(t*1.26-.125):0;
        double lifted=0;
        if(gecko){
            double scan=play*S(t*1.14);
            p.hips=new V(.25*side-2.71*wave,11.75-1.38*low-1.52*cycle,-11);
            p.chest=new V(.51*side+3.15*wave,13.51+.89*pulse-3.1*low+2*scan,9.5+2*pump);
            p.head=new V(side+4.6*wave+4.19*scan,22.45+.98*pulse-9.1*low+3*scan+4.75*bob+3*alert-2.83*clean,23.4+3*low+3.4*pump);
            p.look.x+=.35*wave+.29*scan+.11*action+.195*sway;
            p.look.y+=.15*clean+.046*play;
            p.cradle.x+=1.03*wave+.81*joy*S(t*.93);
            p.cradle.y+=.76*cycle;
            p.mouth=.31*clean*Ease.Pulse(Ease.Fraction(t*1.93),.51,.28);
            // Run toward a target in a low burst. No vertical cat leap.
            if(leap)p.offset.y=act.offset.y*.097;
        }else if(frog){
            double press=land+cycle*.48;
            double shoot=Ease.Limit(pump+.57*bob);
            p.offset.y=leap?act.offset.y*.97:13.49*bob+5.11*alert;
            p.hips=new V(.25*side,14.28-1.61*low-3.12*press+1.23*shoot,-6-7.85*shoot);
            p.chest=new V(.51*side,20.12+.98*pulse-4.01*low-4.83*press,7+3.1*shoot);
            p.head=new V(side,32.64+1.19*pulse-9.9*low-5.86*press+2.1*alert,12.4+3*low+6.68*shoot);
            p.look.y+=.134*low-.096*shoot+.064*press;
            p.look.z+=.14*wave;
            p.earL=play*1.83*(1.11+S(t*1.96))+.77*cycle;
            p.ground=1-Ease.Ramp(p.offset.y,1,9);
        }else{
            double flutter=Ease.Limit(joy+pump+play*.69+alert+.51*cycle+stagger);
            double fly=Ease.Limit(joy+pump+.21*alert+.51*cycle+.88*stagger);
            double h=16.87+8.48*fly-1.43*low+(.43+2.8*fly)*pulse;
            p.offset.y=leap?act.offset.y*.42:joy*7.18*(1-C(t*1.04));
            p.hips=new V(.36*side,h,-8.3);
            p.chest=new V(.65*side,h+4.4,1.8);
            p.head=new V(side,h+12.87-4.02*low-3.5*clean,17.92);
            p.cradle.z=flutter;
            p.yaw=joy*.425*S(t*.94)+.29*wave;
            p.roll=fly*.18*S(t*.93)+stagger*.207*C(t*1.33);
            p.ground=1-fly;
            lifted=fly*10.65;
            p.look.y+=.26*clean;
        }
        for(int i=0;i<4;i++){
            int n=i%2==0?1:-1;
            bool front=i<2;
            V q=new V((bug?12.65:gecko?22.5:front?10.82:17.63)*n,lifted,front?(bug?14:gecko?15:19):(bug?-14:gecko?-16:-11));
            if(front&&wash){
                double touch=Ease.Limit(n*action);
                p.groom=action;
                V wipe=p.head+new V(n*(bug?14.82:gecko?13.41:18.11),bug?6.26:gecko?-2.46:1.7,bug?9.13:gecko?13.95:11.94);
                q=V.Mix(q,wipe,touch);
                q.x+=n*6.72*touch*(1-touch)*4;
                q.z+=5.27*touch*(1-touch)*4;
            }
            if(frog){
                double air=leap?Ease.Window(jump,front?.176:.251,front?.359:.367,front?.55:.594,front?.773:.858):bob;
                double kick=leap?Ease.Window(jump,.2,.37,.578,.821):bob;
                q.z+=(front?10.64:-26.75)*kick;
                q.y+=(front?8.58:10.5)*air;
                if(!front)q.x+=n*(1.96*air+1.89*land);
            }
            if(gecko&&leap){
                double phaseStep=Ease.Fraction(jump*2.45+(i==0||i==3?0:.5));
                q=V.Mix(q,Contact(22.5*n,front?15:-16,phaseStep,.59,29,5.72),pump);
            }
            if(bug&&lifted>0)q.z+=lifted*(front?-.385:.272);
            p.Put(i,q);
        }
    }
    static void LittleSwipe(Creature a,ref Posture p,Posture prior,int paw,double up,double hit,double sign){
        if(a.Gait==GaitType.Slither){
            p.hips=prior.hips;
            p.chest=prior.chest+new V(-3*sign*up,-10.2*hit,9.74*hit);
            p.head=prior.head+new V(sign*(5*hit-7*up),4*up-20.52*hit,15.54*hit-6.3*up);
            p.head.y=Math.Max(24.8,p.head.y);
            p.look.y+=.335*hit;
            p.fl=p.fr=p.head+new V(0,-3,15.7);p.mouth+=.31*up;
            return;
        }
        p.chest=prior.chest+new V(-1.61*sign*up,3.1*up-3*hit,3.45*hit);
        p.hips=prior.hips;
        p.head=prior.head+new V(-2.5*sign*up,3.7*up-4.6*hit,4.47*hit);
        for(int i=0;i<2;i++){
            double s=i==0?1:-1;
            V q=prior.Foot(i);
            if(paw==3||paw==i+1){
                q=V.Mix(q,prior.chest+new V(s*(Bug(a)?14:21),6.7,13.8),up);
                q=V.Mix(q,new V(s*9.1,1.21,Bug(a)?23:35),hit);
            }
            p.Put(i,q);
        }
    }
}
internal sealed partial class Cat
{
    const int SnakeEdge=92;
    const int SpiralCount=69;
    readonly V[] snakePath=new V[SpiralCount+1];
    readonly Axes[] wings=new Axes[4];
    readonly V[] hinges=new V[4];
    readonly V[] wingSize=new V[4];
    void LittleBuild(){
        switch(animal.Gait){
            case GaitType.Slither:SnakeBody();break;
            case GaitType.Creep:GeckoBody();break;
            case GaitType.Leap:FrogBody();break;
            default:InsectBody();break;
        }
        LittleHead();
    }
    void SnakeBody(){
        double motion=Ease.Limit(p.cradle.z);
        V basePoint=V.Mix(hips,hips+body.side*(p.cradle.x*8.56),motion);
        for(int k=0;k<=SpiralCount;k++){
            double t=k/(double)SpiralCount;
            double r=8.63-.73*Ease.Ramp(t,0,.39)-6.23*Ease.Ramp(t,.71,1.06);
            V q;
            if(t<.245){
                double u=t/.245;
                V jaw=head-face.nose*3.21-face.up*1.4;
                V ctrl=chest*2-(jaw+basePoint)*.5;
                q=V.Quad(jaw,ctrl,basePoint,u);
            }else{
                double u=(t-.245)/.755;
                double a=(u*1.08-.12)*Ease.Tau;
                double radius=(1.7+21.75*Ease.Ramp(u,.0,.38)+7.3*u);
                double above=2.93*Ease.Pulse(u,.26,.28)-1.1*Ease.Ramp(u,.5,.86);
                V coil=hips+body.Project(Math.Sin(a)*radius,above,-.868*Math.Cos(a)*radius);
                V trail=hips+body.Project((Math.Cos(u*8.18)*p.cradle.x-Math.Sin(u*8.18)*p.cradle.y)*(8.56+1.82*u),0,-57.24*u);
                double wag=(.91+.19*p.tiltTip)*Math.Sin(beat*4.19);
                q=V.Mix(coil,trail,motion)+body.Project(4.3*wag,2.4*wag,.3)*Ease.Ramp(u,.84,1);
                q-=body.up*(4.56*Ease.Ramp(u,.76,1));
            }
            q=AboveFloor(q,r);
            snakePath[k]=q;
            if(k>0)Round(V.Mix(snakePath[k-1],q,.5),r+.018,SnakeEdge+k);
            Round(q,r,SnakeEdge+k);
        }
        double taste=Ease.Window(Ease.Fraction(beat/2.75),.045,.137,.186,.312)*Ease.Ramp(eyeOpen,.05,.65);
        taste=Math.Max(taste,Ease.Limit(1.53*p.mouth+Math.Max(p.slapL,p.slapR)));
        if(taste>.045){
            V a=head+face.Project(0,-3.24,15.1);
            V b=a+face.Project(1.06*taste*Math.Sin(beat*18),-1.9*taste,8.3*taste);
            Line3(a,b,.778,WFoot);
            for(int j=-1;j<=1;j+=2)Line3(b,b+face.Project(1.97*j,-.62,2.76)*taste,.56,WFoot);
        }
        paws[0]=paws[1]=head+face.Project(0,-2.32,16);
    }
    void GeckoBody(){
        V v=(chest-hips).Unit(body.nose);
        V across=body.up.Cross(v).Unit(body.side)*(-1);
        V u=v.Cross(across).Unit(body.up);
        var axis=new Axes(across,u,v);
        V center=V.Mix(hips,chest,.43);
        Oval(center,axis,12.42,10.74,20.91,Trunk);
        Chain(hips,center,chest,10.71,9.21,Trunk,7);
        Chain(chest,V.Mix(chest,head,.48),head,9.73,9.09,Trunk,5);
        V prev=hips;
        double wave=p.cradle.x,step=p.cradle.y;
        for(int i=0;i<=Segments;i++){
            double t=(double)i/Segments;
            double phase=t*4.57;
            double wag=-(wave*Math.Cos(phase)-step*Math.Sin(phase))*7.5;
            double shift=(1-p.cradle.z)*12.54*Math.Sin(beat*1.58+t*.85);
            if(animal.Guest==GroveKind.Axolotl){
                // The undulation travels back from the hips, with a
                // longer excursion at the fin tip than at the tail base.
                wag=-(wave*Math.Cos(phase)+step*Math.Sin(phase))*(11.4+2.8*t);
                shift*=.28;
            }
            double r=animal.Fluff*(.784+.332*Math.Sin(t*Math.PI*1.61))*(1-.78*Ease.Ramp(t,.49,1));
            V q=hips+body.Project(t*(wag+shift),-2.4*t+1.68*Math.Sin(beat*3.12)*t*t,-animal.Length*t);
            q=AboveFloor(q,r);
            if(i>0)Round(V.Mix(prev,q,.48),r,Tail+i);
            Round(q,r,Tail+i);prev=q;
        }
        for(int i=0;i<4;i++)WebFoot(i,true);
    }
    void FrogBody(){
        Oval(V.Mix(hips,chest,.43),body,18.55,15.87,20.52,Trunk);
        Chain(chest,V.Mix(chest,head,.5),head,14.72,13.25,Trunk,5);
        double inflate=Ease.Limit(.075+.098*Math.Sin(beat*3.26)+p.mouth*.83+p.call*.34+p.earL*.34);
        V throat=V.Mix(chest,head,.24)+body.nose*(7.99+inflate*1.78)-body.up*2.9;
        Oval(throat,body,12.19+1.02*inflate,9.27+3.2*inflate,8.7+4.98*inflate,WSoft);
        for(int i=0;i<4;i++)WebFoot(i,false);
    }
    void WebFoot(int i,bool gecko){
        int n=(i%2==0?1:-1);
        bool front=i<2;
        V side=body.side*n;
        V start=(front?chest:hips)+side*(gecko?6.86:10.72);
        V foot=paws[i]+body.up*.69;
        V bend=V.Mix(start,foot,.45);
        if(gecko&&Grove.Swimmer(animal.Guest)){
            double extend=front?(i==0?p.wristL:p.wristR):0;
            bend+=side*(4.91+2.2*(1-p.cradle.z))+body.nose*(front?-4.6:3.1);
            if(front&&p.stretch>0)bend+=(side*2.6-body.up*3.9)*p.stretch;
            Chain(start,bend,foot,4.37,1.73,Leg+i,10);
            bool turtle=animal.Guest==GroveKind.Turtle;
            double sweep=turtle?1.5+.48*p.cradle.y:1.95+.59*p.cradle.z;
            double fanAngle=Ease.Mix(sweep,.36,extend);
            if(front&&p.stretch>0)fanAngle=Ease.Mix(fanAngle,turtle?-.52:-.36,Ease.Smooth(p.stretch));
            var fan=body.Turn(n*fanAngle,.063,-n*.22);
            Oval(foot,fan,turtle?3.71:2.61,1.81,turtle?5.9:3.16,WFoot);
            int toes=turtle||!front?5:4;
            for(int k=0;k<toes;k++){
                double t=k-.5*(toes-1);
                V fingertip=foot+fan.Project(t*1.63,-.48,5.67-.58*Math.Abs(t));
                Line3(foot+fan.Project(t*.8,0,1),fingertip,.74,WFoot);
            }
            return;
        }
        if(!gecko&&!front){
            double extended=Ease.Ramp((foot-start).Dot(body.nose),-14,-32);
            V thigh=V.Mix(hips+side*17.23+body.nose*3.5+body.up*.6,bend+side*4.1,extended);
            Oval(thigh,body.Turn(n*-.183,.32,0),8.77,9.16,13.53,Leg+i);
            V heel=V.Mix(foot,thigh,.39)+side*3.6-body.nose*8.33;
            Chain(thigh,heel+side*3.45,heel,6.32,4.59,Leg+i,6);
            Chain(heel,foot+side*2.27,foot,4.42,2.97,Leg+i,5);
        }else{
            bend+=side*(gecko?9.11:7.68)+body.nose*(front?-10.34:8.8);
            if(front&&p.groom*n>0)bend+=body.nose*(18.13*n*p.groom);
            Chain(start,bend,foot,gecko?4.95:5.76,gecko?1.92:2.38,Leg+i,12);
        }
        bool pad=gecko&&animal.Layout==SurfaceLayout.Lagoon;
        double lift=Ease.Ramp(p.Foot(i).y,.38,6.75);
        double turn=(front?.586:1.217)*n;
        var ax=body.Turn(turn,pad?-.17*lift:0,0);
        V mid=foot+ax.nose*1.29;
        Oval(mid,ax,3.97,1.81,3.36,WFoot);
        int count=gecko||!front?5:4;
        for(int k=0;k<count;k++){
            double t=k-(count-1)*.5;
            // Only the climbing type unfolds adhesive pads. The ground
            // geckos have thin knuckles followed by a small curved claw.
            double peel=pad?.42*lift*(1-.166*Math.Abs(t)):0;
            Axes f=ax.Turn((gecko?.53:.42)*t,-peel,0);
            V tip=mid+f.nose*((gecko?7.45:6.48)-.64*Math.Abs(t));
            tip=AboveFloor(tip,pad?1.41:1.62);
            Line3(mid,tip,gecko?.85:1.03,WFoot);
            if(gecko&&!pad){
                Oval(tip,f,.93,.96,1.5,WFoot);
                Line3(tip,AboveFloor(tip+f.nose*1.99-f.up*1.46,.54),.53,WBlack);
            }else Oval(tip,f,pad?1.34:1.62,1.21,pad?1.97:1.72,WFoot);
        }
    }
    void InsectBody(){
        bool butterfly=animal.Gait==GaitType.Butterfly,red=animal.Gait==GaitType.Ladybird;
        for(int k=0;k<4;k++)wingSize[k]=new V();
        double flying=Ease.Limit(p.cradle.z);
        double flap=Math.Sin(beat*(butterfly?14.62:red?28.51:52.35));
        double flex=Ease.Pulse(Ease.Fraction(beat/3.87),.22,.105);
        double raised=Ease.Limit(flying+(red?.105:.51)*flex);
        V hull=V.Mix(hips,chest,.145);
        double r=butterfly?6.32:red?16.71:13.7;
        Oval(hull,body.Turn(0,-.179,0),r,r*.89,butterfly?18.94:17.26,Trunk);
        Round(chest,butterfly?8:11.29,WStripe);
        Chain(chest,chest+body.nose*6.1+body.up*2.4,head,butterfly?6.3:8.9,7,WStripe,7);
        for(int side=-1;side<=1;side+=2){
            int k=side==1?0:1;
            for(int i=0;i<3;i++){
                int pair=k+(i==2?2:0);
                V from=V.Mix(hips,chest,1.11-.47*i)+body.side*side*(butterfly?4.65:7.43)-body.up*3.04;
                V toe=paws[pair];
                if(i==1){
                    V other=V.Mix(paws[1-k],paws[3-k],.5);
                    // Mirror the other tripod around the local sagittal plane.
                    toe=other+body.side*(side*3.54-2*(other-this.center).Dot(body.side));
                    double support=Ease.Limit(Math.Abs(p.groom)+Math.Max(p.slapL,p.slapR));
                    toe=V.Mix(toe,AboveFloor(Place(new V(side*16.2,1.46,0)),1.46),support);
                }
                V knee=V.Mix(from,toe,.59)+body.side*(side*(2.9+2.4*raised))+body.up*3.41;
                Line3(from,knee,1.36,WFoot);Line3(knee,toe,1.23,WFoot);
                Oval(toe,body,2.35,1.44,2.42,WFoot);
            }
            if(red){
                double open=Ease.Ramp(raised,.04,.74);
                var baseWing=body.Turn(-side*.29*open,0,side*.94*open);
                V joint=hull+body.up*3.44+baseWing.side*(side*(7.52+6.91*open));
                BugWing(k+2,joint,baseWing,10.28,11.82,17.74);
                if(raised<=.23)continue;
            }
            double fold=butterfly?1.015:red?-.19:.32;
            double angle=fold+.28*flex+flying*((butterfly?.585:.61)*flap+(butterfly?-.43:.14));
            // The rigid forewing opens first and shelters the lifting
            // surface. Keep its upstroke below the open shell.
            if(red)angle=-.205+flying*(.246+.308*flap);
            V anchor=chest+body.side*(side*(red?7.41:3.62))+body.up*(red?5.34:butterfly?4.56:8.52);
            Axes f=body.Turn(side*(butterfly?.025:.29),-.12,side*angle);
            double spread=red?Ease.Ramp(raised,.23,.88):1;
            V center=anchor+f.side*(side*(butterfly?18.62:12.96*spread))-f.nose*(butterfly?4.2:7.26);
            if(butterfly){
                BugWing(k,center+f.nose*4.61,f.Turn(-.355*side,0,0),20.18,1.57,14.75);
                BugWing(k+2,center-f.nose*13.42-f.side*(side*2.4),f.Turn(.46*side,0,0),15.36,1.42,11.81);
            }else{
                BugWing(k,center,f.Turn(side*.292,0,0),16.88*spread,1.59,8.73*spread);
                if(!red)BugWing(k+2,center-f.nose*6.83-f.side*(side*4.3),f,10.94,1.53,7.61);
            }
        }
    }
    static double Support(V r,V n){
        return new V(n.x*r.x,n.y*r.y,n.z*r.z).Length;
    }
    void BugWing(int i,V center,Axes rot,double x,double y,double z){
        if(x<.22 || z<.22)return;
        // A shared separating plane for the wing and rotating skull is a
        // conservative check even at the tips. Preserve the hinge by picking
        // the smallest correction among local directions around the shoulder.
        V wing=new V(x,y,z),skull=new V(14.4,12.4,12.64);
        V away=body.nose*(-1),lateral=body.side*(i%2==0?1:-1);
        V delta=center-head,normal=away;
        double best=-1000;
        for(int k=0;k<8;k++){
            V axis=k==0?away:k==1?delta.Unit(away):k==2?rot.up*(delta.Dot(rot.up)>0?1:-1):
                (away+lateral*((k-3)*.43)-body.up*.14).Unit(away);
            double gap=delta.Dot(axis)-Support(skull,face.Inverse(axis))-Support(wing,rot.Inverse(axis));
            if(gap>best){normal=axis;best=gap;}
            if(gap>.66)break;
        }
        if(best<.66)center+=normal*(.66-best);
        wings[i]=rot;hinges[i]=center;wingSize[i]=wing;
        Oval(center,rot,x,y,z,WWing+i);
    }
    double littleWidth;
    void LittleHead(){
        bool frog=animal.Gait==GaitType.Leap,snake=animal.Gait==GaitType.Slither;
        double r=frog?20:Insect?14.4:16.94;
        double z=Insect?12.64:frog?14.3:15.64;
        double y=Insect?12.4:frog?11.5:11.03;
        littleWidth=r;
        Oval(head,face,r,y,z,Skull);
        if(snake||!Insect)Oval(head-face.up*2.47+face.nose*4,face,r*.91,y*.731,z*.829,Skull);
        double opened=Ease.Limit(p.open*(1-.94*p.happy));
        for(int n=-1;n<=1;n+=2){
            double x=n*r*(frog?.57:Insect?.466:.626);
            double h=frog?7.72:Insect?.36:2.12;
            double d=frog?5.53:Insect?10.9:11.45;
            V eye=head+face.Project(x,h,d);
            Axes f=face.Turn(n*(frog?.19:Insect?.239:.469),-.114,0);
            if(frog){
                Oval(eye,f,8.14,8.12,7.6,Skull);
                eye+=f.nose*6.19+f.up*.247;
            }
            double size=animal.Eye*(snake?.98:1.02);
            if(opened<.14){
                for(int j=0;j<=10;j++){
                    double t=j/5.0-1;
                    V q=eye+f.Project(t*size*.85,.75-1.35*t*t,(frog?1.41:1.37)-t*t*.48);
                    Round(q,.56,WBlack);
                }
            }else{
                double ex=.78*irisX,ey=.68*irisY;
                if(p.dizzy>.02){ex+=1.1*Math.Cos(beat*15)*p.dizzy;ey+=1.05*Math.Sin(beat*15)*p.dizzy;}
                if(!frog&&!Insect)Oval(eye,f,size*1.17,size*1.28*opened,1.57,WSoft);
                Oval(eye+f.nose*.45,f,size,size*1.08*opened,2.03,WEye);
                double k=frog&&animal.Layout==SurfaceLayout.Tree?.378:animal.Gait==GaitType.Creep?.486:.732;
                V pupilAt=eye+f.Project(ex-.225*n,ey*opened,2.11);
                Oval(pupilAt,f,k*size,.83*size*opened,1.04,WBlack);
                if(opened>.54){
                    Round(pupilAt+f.Project(-.84,1.31*opened,.93),1.17,WLight);
                    Round(pupilAt+f.Project(.89,-1.22*opened,.94),.537,WLight);
                }
            }
            if(Insect){
                double q=.58*Math.Sin(beat*6.62+n);
                V root=head+face.Project(n*6.9,8.26,3.87);
                V tip=root+face.Project(n*(6.76+q),10.85+.81*q,3.16);
                Chain(root,root+face.Project(n*2.86,10.21,1.43),tip,1.04,.776,WTip,12);
                Round(tip,2.11,WTip);
            }
            if(!Insect){
                double front=frog?15.26:17.07;
                Oval(head+face.Project(n*2.93,-.3,front),face,.54,.608,.55,WDetail);
            }
        }
        double smile=Ease.Limit(.44+.64*p.smile+.61*p.happy);
        double opening=Ease.Limit(p.mouth);
        double mid=Insect?-3.91:-3.76;
        double depth=Insect?12.15:frog?15.76:16.96;
        double width=Insect?2.95:frog?7.3:4.14;
        if(opening>.11)Oval(head+face.Project(0,mid,depth),face,width*.91,.53+2.9*opening,.75,WSmile);
        else for(int j=-8;j<=8;j++){
            double t=j/8.0;
            V a=head+face.Project(width*t,mid+1.79*smile*t*t,depth-(frog?.94:.21)*t*t);
            Round(a,.481,WSmile);
        }
    }
    int LittleColour(V q,int id){
        if(id==Skull){
            V a=face.Inverse(q-head);
            double x=a.x,y=a.y,z=a.z,u=Math.Abs(x);
            bool frog=animal.Gait==GaitType.Leap;
            double front=Ease.Ramp(z,1,7);
            int c=fur;
            if(!Insect){
                double cheek=Ease.Ramp(y,-3.46+.008*x*x,-5.87+.008*x*x);
                c=Blend(c,bellyPaint,cheek*Ease.Ramp(z,-10,3));
                if(frog){
                    double dots=Felt(Ellipse(u-14.76,y+2.34,3.98,1.86),.39);
                    c=Blend(c,tipPaint,dots*front);
                    double fleck=Felt(Ellipse(u-5.8,y-8.2,1.75,1.58),.22);
                    c=Blend(c,patternPaint,fleck*.72*front);
                }else{
                    double scale=Ease.Ramp(y,.7,6.3);
                    if(animal.Guest==GroveKind.Axolotl)c=Blend(c,bellyPaint,.18*scale);
                    else if(animal.Layout==SurfaceLayout.Leopard||animal.Layout==SurfaceLayout.Corn) {
                        double mark=Math.Min(Ellipse(u-7.2,y-7.88,2.45,1.88),Ellipse(u-12.7,y-5.75,1.72,2.25));
                        c=Blend(c,patternPaint,Felt(mark,.36)*scale);
                    }else{
                        c=Blend(c,patternPaint,.7*Ease.Ramp(u,10,14)*Ease.Pulse(y,2.61,3.73)*Ease.Ramp(z,13,5));
                    }
                }
            }else if(y<0&&z>0)c=Blend(c,RGB(0xff8f89),.617*front*Felt(Ellipse(u-8.58,y+4.66,2.7,1.4),.41));
            if(look.Print==PrintType.Natural)return c;
            double ink=0;
            if(look.Print==PrintType.Splash)ink=Felt(Ellipse(x-7,y-5.3,4.65,5.98),.23);
            if(look.Print==PrintType.Cheeks)ink=Felt(Ellipse(u-littleWidth*.632,y+(frog?1.86:4.26),3.55,1.75),.376);
            if(look.Print==PrintType.Freckles)
                ink=Felt(Math.Min(Ellipse(u-4.62,y-4.23,1.12,1.17),Math.Min(Ellipse(u-1.78,y-5.6,1.3,1.46),Ellipse(u-3.88,y-7.59,1.12,1.09))),.26);
            if(look.Print==PrintType.Saddle)ink=Ease.Ramp(y,4+.024*x*x,6+.024*x*x);
            if(look.Print==PrintType.Dapple)ink=Felt(Ellipse(x+4,y-6.27,5.85,4.77),.28);
            return Blend(c,overlayPaint,ink*front);
        }
        if(id>=SnakeEdge){
            int j=id-SnakeEdge;
            V v=q-snakePath[j];
            double h=v.Dot(body.up);
            int c=fur;
            bool rings=animal.Layout!=SurfaceLayout.Vine;
            double mark=rings?Ease.Ramp(Math.Abs(Ease.Fraction(j/(animal.Layout==SurfaceLayout.Corn?9.0:7.85))-.5),.215,.155):
                Ease.Ramp(Math.Abs(Ease.Fraction(j*.147)-.5),.23,.092)*Ease.Pulse(h,3.38,4.42);
            if(look.Print==PrintType.Ring)mark=Ease.Ramp(Math.Abs(Ease.Fraction(j/8.51)-.5),.255,.189);
            c=Blend(c,look.Print==PrintType.Ring?overlayPaint:patternPaint,mark);
            c=Blend(c,bellyPaint,Ease.Ramp(h,-1.6,-4.49));
            return Blend(c,tipPaint,Ease.Ramp(j,56,64));
        }
        if(id>=Tail&&id<=Tail+Segments){
            int k=id-Tail;
            if(animal.Guest==GroveKind.Axolotl && look.Print!=PrintType.Ring)
                return Blend(fur,tipPaint,Ease.Ramp(k,7,24));
            double band=Ease.Ramp(Math.Abs(Ease.Fraction(k/7.15)-.5),.252,.149);
            int col=Blend(fur,look.Print==PrintType.Ring?overlayPaint:patternPaint,band);
            return Blend(col,tipPaint,Ease.Ramp(k,16,23));
        }
        if(id>=WWing&&id<WWing+4){
            int k=id-WWing;
            V v=wings[k].Inverse(q-hinges[k]);
            double x=v.x/wingSize[k].x*(k%2==0?1:-1),z=v.z/wingSize[k].z;
            double uv=x*x+z*z;
            if(animal.Gait==GaitType.Ladybird&&k>=2){
                double spot=Math.Min(Ellipse(x-.29,z-.44,.32,.172),Math.Min(Ellipse(x-.67,z+.076,.28,.18),Ellipse(x-.26,z+.56,.31,.189)));
                if((x+.653)*(x+.653)+z*z*3.1<.094)spot=0;
                return Blend(bellyPaint,patternPaint,Math.Max(Ease.Ramp(x,-.54,-.76),Felt(spot,.18)));
            }
            if(animal.Gait==GaitType.Butterfly){
                double edge=Ease.Ramp(uv,.55,.78);
                int baseCol=Blend(bellyPaint,fur,.73*Ease.Ramp(x,-.24,-.96));
                double veins=Math.Min(Math.Abs(z-.14-.363*x),Math.Abs(z+.144+.379*x));
                int c=Blend(baseCol,patternPaint,Math.Max(edge,.8*Ease.Ramp(veins,.072,.012)));
                if(uv>.606&&uv<.886&&Math.Abs(Ease.Fraction(z*3.03)-.5)<.23)c=RGB(0xfff1cb);
                return c;
            }
            if(animal.Guest==GroveKind.Firefly){
                double vein=Ease.Pulse(z-.31*x,.17,.11);
                int membrane=Blend(RGB(0xd5dfd8),RGB(0x73929b),Math.Max(.64*vein,Ease.Ramp(uv,.53,.96)));
                return Blend(membrane,fur,.12);
            }
            int fill=animal.Gait==GaitType.Ladybird?RGB(0xc4e4dd):bellyPaint;
            return Blend(fill,RGB(0xffffff),.16+.65*Ease.Ramp(uv,.61,.96));
        }
        V pos=body.Inverse(q-hips);
        double az=Math.Abs(pos.x);
        if(Insect){
            if(animal.Gait==GaitType.Bee)return Math.Abs(Ease.Fraction((pos.z+pos.y*.19+2)*.0816)-.5)<.212?patternPaint:fur;
            if(animal.Gait==GaitType.Butterfly)return Ease.Fraction(pos.z*.142)>.74?patternPaint:fur;
            return patternPaint;
        }
        double speck=Math.Min(Ellipse(az-5.9,pos.z-.8,3.5,3.91),Ellipse(az-8.3,pos.z-12.1,2.63,3.26));
        if(animal.Gait==GaitType.Leap){
            if(animal.Layout==SurfaceLayout.Tree)return Blend(fur,patternPaint,Ease.Ramp(az,11,16)*Ease.Ramp(pos.y,11,4));
            speck=Math.Min(speck,Ellipse(az-17.83,pos.z-2.52,3.73,5.46));
        }
        if(look.Print==PrintType.Saddle&&pos.y>3&&pos.z>-2&&pos.z<12.4)return overlayPaint;
        double inkSpots=Felt(Math.Min(speck,Ellipse(az-1.64,pos.z-6.58,2.21,2.42)),.3)*Ease.Ramp(pos.y,-2,3);
        int col0=Blend(fur,patternPaint,inkSpots);
        return Blend(col0,bellyPaint,Ease.Ramp(pos.y,-2.83,-5.6));
    }
}
