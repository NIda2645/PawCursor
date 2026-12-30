using System;

internal sealed partial class Cat
{
    bool Mustelid {get{return animal!=null && animal.Group=="mustelid";}}
    bool isFerret;
    V MustelidPad{get{return new V(4.05,3.47,5.68)*(isFerret?1:.94);}}
    void MustelidBody(){
        isFerret=animal.Kind=="ferret";
        double r=isFerret?11.85:10.83;
        double w=Ease.Bound(Math.Sqrt(40/Math.Max(26,length)),.91,1.13);
        // The lumbar arc is transported between the two grounded girdles.
        // cradle holds a lateral bend, a dorsal arch and a tail flare.
        V bow=V.Mix(hips,chest,.47)+body.Transform(back)*(p.cradle.y*2.0)
            +body.Transform(across)*(2*p.cradle.x);
        for(int i=0;i<=21;i++){
            double t=i/21.0;
            double scale=1.055-.143*Math.Sin(Math.PI*t)-.085*t;
            double width=r*w*scale;
            Round(AboveFloor(V.Quad(hips,bow,chest,t),width),width,Trunk);
        }
        for(int i=0;i<4;i++)MustelidLeg(i);
        MustelidChin();
        // The neck follows the forward reach with its own, delayed flexion.
        V neck=V.Mix(chest,head,.47)-body.nose*2.13;
        for(int i=1;i<10;i++){
            double t=i/10.0;
            double radius=r*Ease.Mix(.98*w,.79,Ease.Smooth(t));
            Round(AboveFloor(V.Quad(chest,neck,head,t),radius),radius,Trunk);
        }
        MustelidBrush();
        Garment();
        // Skull, cheek, lip and muzzle are all in the moving face frame.
        V skull=Posture.SkullRadii*headSize;
        Oval(head,face,skull.x,skull.y,skull.z,Skull);
        for(int n=-1;n<=1;n+=2){
            EarPair(n);
            double tuft=animal.Cheek*(1-Ease.Limit(n*p.groom));
            V cheek=head+face.Project(n*13.26,-4.14,4.18)*headSize;
            Oval(cheek,face,(6.5+tuft)*headSize,7.36*headSize,8.5*headSize,Skull);
            V muzzleRoot=head+face.Project(n*2.37,-4.34,15.52)*headSize;
            Oval(muzzleRoot,face,(isFerret?5.96:5.34)*headSize,4.62*headSize,
                (2.47+animal.Nose)*headSize,Skull);
        }
        if(isFerret){
            V nose=head+face.Project(0,-2.74,17.85+animal.Nose)*headSize;
            Oval(nose,face,2.83*headSize,1.66*headSize,1.48*headSize,NosePink);
        }
        yarnRadius=0;
        if(p.stretch>.06){
            yarnRadius=10.2*Ease.Ramp(p.stretch,.06,.42);
            yarnPos=AboveFloor(Place(new V(0,yarnRadius+.2,43.2)),yarnRadius);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
    }
    void MustelidChin(){
        // A turn can add a corrective step after the gait is sampled.
        // Reserve a plane between each rising pad and the chin. Never
        // slide the feet to solve a contact, or interfere with a wipe.
        double lift=0;
        V r=Posture.SkullRadii*headSize,s=MustelidPad;
        for(int i=0;i<2;i++){
            if((i==0?p.groom:-p.groom)>0)continue;
            V d=head-pawCenters[i];
            if(d.Squared>26*26)continue;
            V n=d.Unit(Axes.Camera.up);
            double up=n.Dot(Axes.Camera.up);
            if(up<.45)continue;
            V u=face.Inverse(n),v=pawAxes[i].Inverse(n);
            double skull=new V(r.x*u.x,r.y*u.y,r.z*u.z).Length;
            double pad=new V(s.x*v.x,s.y*v.y,s.z*v.z).Length;
            lift=Math.Max(lift,(skull+pad+.18-d.Length)/up);
        }
        head+=Axes.Camera.up*lift;
    }
    void MustelidLeg(int i){
        int n=i%2==0?1:-1;
        bool front=i<2;
        V start=V.Mix(front?chest:hips,mounts[i],.67);
        V target=paws[i];
        V ctrl=V.Mix(start,target,.49)+(knees[i]-V.Mix(mounts[i],target,.50))*.87;
        if(front&&n*p.groom>0){
            // Arc around the muzzle and keep the elbow outside the bib.
            V outside=V.Mix(start,target,.49)+body.Project(11.45*n,-6,9.44);
            ctrl=V.Mix(ctrl,outside,Ease.Limit(n*p.groom));
        }
        double upper=(front?6.02:7.05)*(isFerret?1.02:.91);
        for(int j=0;j<=11;j++){
            double t=j/11.0;
            double width=Ease.Mix(upper,3.14,Ease.Smooth(t));
            V q=V.Quad(start,ctrl,target,t);
            Round(AboveFloor(q,width),width,j<2?Trunk:Leg+i);
        }
        V pad=pawCenters[i];
        Axes f=pawAxes[i];
        double size=isFerret?1:.94;
        V up=f.Inverse(Axes.Camera.up),s=MustelidPad;
        double sole=new V(up.x*s.x,up.y*s.y,up.z*s.z).Length;
        double shift=Ease.Ramp(p.Foot(i).y,4,0)*Ease.Limit(p.ground);
        pad-=Axes.Camera.up*(Math.Max(0,Math.Min(1.8,pad.Dot(Axes.Camera.up)-p.offset.y-sole))*shift);
        pawCenters[i]=AboveFloor(pad,sole);
        Oval(pawCenters[i],f,s.x,s.y,s.z,Tip+i);
        for(int toe=-1;toe<=1;toe++){
            V q=pawCenters[i]+f.Project(2.02*toe,-.36,4.18-.5*Math.Abs(toe))*size;
            Round(AboveFloor(q,1.68),1.68*size,Tip+i);
        }
    }
    void MustelidBrush(){
        int end=look[5]!=0?tipPaint:Blend(stripe,fur,isFerret?.11:.29);
        for(int j=0;j<=Segments;j++){
            double t=(double)j/Segments;
            double fluff=(.78+.22*Math.Sin(Math.PI*t))*(1-.56*Ease.Ramp(t,.53,1));
            double r=animal.Fluff*fluff*(1+p.cradle.z*.25);
#if PAW_CARD_LAB
            if(p.shoreSwim>0)tail[j]=ShoreBrush(t,tail[j]);
#endif
            tail[j]=AboveFloor(tail[j],r);
            tailBase[j]=Blend(fur,end,(isFerret?.26:.05)+(isFerret?.74:.95)*Ease.Ramp(t,.15,.91));
            if(j>0)Round(V.Mix(tail[j-1],tail[j],.5),r,Tail+j);
            Round(tail[j],r,Tail+j);
        }
    }
    int MustelidBodyInk(V q){
        V d=q-hips;
        double t=d.Dot(bodyFwd)*invLen;
        double h=d.Dot(brow);
        double side=Math.Abs(d.Dot(bodyAcr));
        double guard=Ease.Ramp(h,-.7,12)*Ease.Ramp(t,1.21,.86);
        int coatPaint=Blend(fur,stripe,guard*(isFerret?.43:.15));
        double pale=Ease.Ramp(h+side*.21,-2.47,-7.65);
        double breast=Ease.Ramp(t,.61,1.11);
        return Blend(coatPaint,muzzle,pale*(isFerret?.59:.39)+breast*pale*(isFerret?.41:.61));
    }
    int MustelidMask(double x,double y,double z){
        // Feathered guard hair bands are in skull coordinates. No pigment
        // from a far-side limb or the collar can bleed through the face.
        double ax=Math.Abs(x);
        double front=Ease.Ramp(z,-4.4,8.1);
        if(front<=0)return fur;
        double cap=Ease.Ramp(y-.037*ax*ax,-2.83,9.2);
        int basePaint=Blend(fur,muzzle,isFerret?cap*.79:cap*.083);
        double band=Ellipse(ax-10.1,y-1.1+.14*(ax-10.1),isFerret?9.55:8.17,isFerret?6.5:5.74);
        double mask=Ease.Ramp(band,1.5,.65);
        double bridge=Ease.Ramp(ax,8.3,4.88)*Ease.Window(y,-3.77,-1.32,2.04,4.7);
        double guard=Math.Max(mask,bridge*(isFerret?.785:.52));
        basePaint=Blend(basePaint,stripe,guard*(isFerret?.96:.67));
        double chin=Ease.Ramp(y-.022*ax*ax,-4.2,-7.21);
        double lip=Ease.Ramp(Ellipse(ax,-y-6.38,9.11,5.99),1.26,.63);
        double white=Math.Max(chin,lip)*Ease.Ramp(ax,21.59,16.7);
        if(isFerret)white=Math.Max(white,.91*Ease.Ramp(Ellipse(ax-10.45,y-8.5,5.75,2.36),1.29,.48));
        return Blend(fur,Blend(basePaint,muzzle,white),front);
    }
}

internal static partial class AnimalMotion
{
    static void MustelidStrike(Creature a,ref Posture p,int paw,double t){
        bool both=paw==3;
        double side=both?0:paw==1?1:-1;
        double raised=Ease.Window(t,.005,.206,.232,.4);
        double drop=Ease.Window(t,.232,.40,.518,.845);
        double carry=Ease.Window(t,.005,.194,.616,.962);
        double load=Ease.Pulse(t,.417,.125);
        double chestUp=(both?10.61:5.73)*raised;
        p.chest+=new V(-side*raised*2.53,chestUp-2.1*load,drop*4.81-3.11*raised);
        p.hips+=new V(-side*raised*.93,-3.65*raised+1.02*load,2.64*drop);
        p.head+=new V(-side*raised*4.25,chestUp-2.21*load,-5.14*raised+1.86*drop);
        p.look.z-=side*.173*raised;p.look.y+=.14*drop-.068*raised;
        p.earL+=.247*load;p.earR+=.22*load;
        p.open*=1-.34*load;p.spark=.69*carry;
        p.cradle.y+=2.35*raised;
        p.tailSide+=.293*side*raised;p.tailRise+=.14*load;
        for(int i=0;i<2;i++){
            if(!both&&i!=paw-1)continue;
            double sign=1-2*i;
            V home=p.Foot(i);
            V tip=V.Mix(home,new V(sign*13.4,5.98,31),carry);
            V wrist=V.Mix(tip,new V(sign*(both?26.3:24.5),30.05,24.8),raised);
            wrist=V.Mix(wrist,new V(sign*(both?8.1:6.45),0,37.5),drop);
            // Swing outside the cheek on the upstroke as well as the strike.
            // This keeps the next paw clear during a fast three-swat burst.
            wrist.x+=sign*4.91*(4*raised*(1-raised));
            p.Put(i,wrist);
            if(i==0)p.wristL=.65*raised;
            else p.wristR=.65*raised;
        }
    }
    static void MustelidToy(Creature a,ref Posture p,double t,double weight){
        double wave=S(t*(a.Kind=="ferret"?2.21:2.68));
        double sway=S(t*.58);
        Posture q=p;
        q.hips=new V(2.21*sway,21,-19);
        q.chest=new V(0,20.42,16.8);
        q.head=new V(.92*wave,38.74+.64*wave,29.61);
        q.look=new V(.078*wave,.167,.095*sway);
        q.stretch=1;q.cradle=new V(1.5*sway,4.51,.33);
        q.smile=.63;q.spark=.73;q.blush=.415;
        q.fl=new V(10.48,6.67+2.8*wave,36.5);q.fr=new V(-10.48,6.67-2.8*wave,36.5);
        q.tailSide+=.28*S(.83*t);q.tailRise+=.15;
        p=Posture.Mix(p,q,weight);
    }
    // Alternating four-foot crawl, then a gathered gallop. In the fast gait
    // each pair launches within a few degrees of its mate. Both phases
    // retain the same -distance slope in the stance portion of Contact().
    static void MustelidMove(Creature a,ref Posture p,double t,double run,double length){
        bool hunt=a.Kind=="weasel";
        double speed=Ease.Smooth(run);
        double width=hunt?7.06:7.87;
        double half=hunt?21.78:19.51;
        double wave=S(t),pulse=-C(2*t);
        double gather=.5+.5*C(t-.91);
        double air=Ease.Window(t,.224,.366,.454,.601);
        double load=Ease.Pulse(t,.187,.116)+.74*Ease.Pulse(t,.642,.109);
        double height=a.Bounce*(pulse*.57*(1-speed)+speed*(air*2.97-load*.91));
        double sway=wave*(hunt?2.63:2.34)*(1-.71*speed);
        double span=half+speed*(4.65*air-3.79*gather);
        p=Posture.Stand();
        p.hips=new V(sway,19.26+height+speed*2.13*S(t-.31),-span);
        p.chest=new V(-.83*sway,18.31+height+speed*2.09*S(t+.15),span-2);
        // On collection the chin leads the back up, leaving room for
        // a short corrective step from the world-space foot solver.
        double chin=(hunt?29.61:31.67)+height+1.19*S(2*t-.12)+2.87*speed*gather;
        p.head=new V(-.62*sway,chin,span+14.74+1.78*air*speed);
        p.cradle=new V(-1.28*sway,2.51+(hunt?6.65:8.72)*gather*speed,.23*speed);
        p.Tail(.076+.059*S(t*2-.14),-.13-.26*S(t-.14),-.445,.31*C(t-.19));
        p.earL=.09*pulse+.17*speed;p.earR=.065*pulse+.18*speed;
        p.look=new V(.056*C(t),.02+.048*S(t*2-.17),-.042*wave);
        p.hipTilt=.072*wave;p.chestTilt=-.046*wave;
        for(int i=0;i<4;i++){
            bool front=i<2;
            double sign=i%2==0?1:-1;
            double slow=i==0?0:i==1?.5:i==2?.618:.118;
            double fast=i==0?.451:i==1?.419:i==2?.997:1.026;
            if(i==3)slow+=1;
            double cycle=Ease.Mix(slow,fast,speed);
            double support=Ease.Mix(.622,front?.263:.243,speed);
            // The short forelegs fold below the chin. The hind feet have
            // a little more room to tuck when the back is arched.
            double clearance=front?4.58+speed*2.13:5.13+speed*3.84;
            V q=Contact(width*sign,front?half-1:-half,t+cycle,support,length,clearance);
            // When the feet pass one another under the belly, let the
            // rear feet travel just outside the narrower forefoot track.
            if(!front)q.x+=sign*Ease.Ramp(q.z,-14,-3)*4.34;
            p.Put(i,q);
        }
    }

    static Posture MustelidStand(Creature a,double t,double sit){
        bool hunt=a.Kind=="weasel";
        double wave=S(t*(hunt?.534:.417));
        double d=hunt?1.42:0;
        double breath=(.52+.42*wave);
        double width=hunt?7.06:7.87;
        Posture p=Posture.Stand();
        p.hips=new V(.58*wave,19.82-.45*d-6.81*sit,-20-d+(9.6+d)*sit);
        p.chest=new V(-.35*wave,19.58-.63*d+7.79*sit+breath,17+d-6.23*sit);
        p.head=new V(.41*wave,34.52-d+13.58*sit+1.05*breath,32+d-9.61*sit);
        p.fl=new V(width,0,19.91-.63*sit);
        p.fr=new V(-width,0,19.91-.63*sit);
        p.bl=new V(width+4.1*sit,0,-20+16.24*sit);
        p.br=new V(-width-4.1*sit,0,-20+16.24*sit);
        p.cradle=new V(.34*wave,4.1-1.64*sit,0);
        p.Tail(.067-.138*sit,.24+1.03*sit+.034*wave,-.64-.17*sit,.385+1.096*sit);
        p.tiltTip=.14*S(t*.716-.081);
        p.smile=.21;
        return p;
    }
    static Posture MustelidTall(Creature a,double t,double level){
        bool hunt=a.Kind=="weasel";
        double breath=S(t*(hunt?.49:.42));
        double d=hunt?1.64:0;
        Posture p=MustelidStand(a,t,1);
        p.hips=V.Mix(p.hips,new V(0,18.44+d,-5),level);
        p.chest=V.Mix(p.chest,new V(0,44.9+2*d+.57*breath,.82),level);
        p.head=V.Mix(p.head,new V(.45*breath,65.51+3*d+breath,9.66),level);
        p.cradle.y*=1-.58*level;
        for(int i=0;i<2;i++){
            double sign=1-2*i;
            V tucked=new V(sign*7.53,28.59+d+.65*breath+sign*.55,15.77);
            p.Put(i,V.Mix(p.Foot(i),tucked,level)+new V(sign*2.71,3.6,5.43)*(4*level*(1-level)));
        }
        p.curlFL=p.curlFR=.43*level;
        p.tailSide-=.108*level;
        return p;
    }
    static void MustelidWash(Creature a,ref Posture p,double t){
        double active=Ease.Window(t,.046,.435,1.98,2.39);
        p=MustelidTall(a,t,.53*active);
        double u=Ease.Fraction(Ease.Limit((t-.392)/1.51)*2);
        double lick=Ease.Window(u,0,.071,.15,.241);
        double high=Ease.Window(u,.24,.455,.541,.86);
        double outside=Ease.Window(u,.103,.358,.571,.972);
        double arc=Ease.Pulse(u,.306,.151);
        p.head.y-=active*(4.32+1.3*lick+1.16*high);
        p.look=new V(.139-.134*outside,.145+.18*lick,-.231*high)*active;
        // The pose frame uses regular, right-handed coordinates until
        // the final projection, exactly like the shared head solver.
        double az=.17+1.042*outside,el=-.44+.963*high;
        V n=new V(Math.Sin(az)*Math.Cos(el),Math.Sin(el),Math.Cos(az)*Math.Cos(el));
        V r=Posture.SkullRadii;
        double s=a.Kind=="ferret"?.897:.841;
        Axes local=new Axes(V.X,V.Y,V.Z).Turn(p.look.x,p.look.y,p.look.z);
        V bodySurface=new V(r.x*n.x,r.y*n.y,r.z*n.z)*s;
        V normal=new V(n.x/r.x,n.y/r.y,n.z/r.z).Unit(V.Z);
        double margin=5.21+3.55*arc+3.18*(1-outside);
        V wrist=p.HeadCenter+local.Transform(bodySurface+normal*margin)-V.Y*Posture.AnkleHeight;
        p.fl=V.Mix(p.fl,wrist,active)+new V(6.77,0,10.2)*(4*active*(1-active));
        p.groom=active;p.curlFL=.39*active;
        p.earL=.56*high*active;p.earR=.18*lick;
        p.happy=(.84*high+.34*lick)*active;
        p.open=1-(.958*high+.48*lick)*active;
        p.mouth=.38*lick*active;p.blush=.61*active;p.smile=.73*active;
    }
    static double MustelidHop(double t,double start,double duration){
        double u=Ease.Limit((t-start)/duration);
        return 4*u*(1-u);
    }
    static void MustelidDance(Creature a,ref Posture p,double t){
        bool hunt=a.Kind=="weasel";
        double first=MustelidHop(t,.32,.34);
        double second=MustelidHop(t,.825,.345);
        double third=MustelidHop(t,1.414,.29);
        double lift=first+.81*second+.597*third;
        double side=first-.81*second+.597*third;
        double active=Ease.Window(t,.063,.286,1.86,2.49);
        double crouch=0;
        for(int i=0;i<3;i++){
            double at=i==0?.32:i==1?.825:1.414;
            double end=at+(i==0?.34:i==1?.345:.29);
            crouch+=.74*Ease.Pulse(t,at-.082,.083)+Ease.Pulse(t,end+.078,.078);
        }
        p=MustelidStand(a,t,0);
        p.offset.y=(hunt?9.25:15.88)*lift;
        p.offset.x=(hunt?3.34:8.5)*side;
        p.yaw=side*(hunt?.286:.56);
        p.roll=side*(hunt?.051:.143);
        p.hips+=new V(-2.67*side,1.54*lift-2.86*crouch,3.02*lift);
        p.chest+=new V(1.43*side,.23*lift-4.1*crouch,-3.15*lift);
        p.head+=new V(3.12*side,3*lift-4.25*crouch,-4.16*lift);
        p.cradle=new V(2.78*side,4.1+lift*(hunt?6.33:10.41)+1.57*crouch,active);
        p.look=new V(.17*side,-.096*lift,.226*side);
        p.fl+=new V(1.72*lift,8.65*lift+1.75*side,-2.13*lift);
        p.fr+=new V(-1.72*lift,8.65*lift-1.75*side,-2.13*lift);
        p.bl+=new V(2.24*lift,7.22*lift,-2.41*lift);
        p.br+=new V(-2.24*lift,6.13*lift,-2.41*lift);
        p.Tail(.37*active,.26-.46*side,-.31,.71*C(1.79*t)*active);
        p.happy=.34*active;p.mouth=active*(hunt?.169:.53)+lift*.173;
        p.blush=.61*active;p.smile=.92*active;
        if(hunt){
            double tall=Ease.Window(t,1.728,2.012,2.23,2.577);
            Posture scan=MustelidTall(a,t,.83);
            scan.look.x=.51*S((t-1.93)*1.02);scan.look.y=-.09;
            p=Posture.Mix(p,scan,tall);
        }
    }
    static void MustelidAct(Creature a,ref Posture p,string state,double t,double jump){
        bool hunt=a.Kind=="weasel";
        bool sit=state=="sit"||state=="loading";
        bool nap=state=="sleep"||state=="lieDown"||state=="wake";
        Posture raw=p;
        double speed=hunt?1.16:.94;
        double twitch=S(t*5.16*speed);
        if(state=="wash"||state=="earScratch"){MustelidWash(a,ref p,t);return;}
        if(state=="purr360"){MustelidDance(a,ref p,t);return;}
        p=MustelidStand(a,t,sit?1:0);
        p.open=raw.open;p.smile=Math.Max(.21,raw.smile);
        p.gazeX=raw.gazeX;p.gazeY=raw.gazeY;p.spinner=raw.spinner;
        if(state=="knead"||state=="peekBug"){
            double tall=Ease.Window(t,.023,.51,2.07,2.57);
            p=MustelidTall(a,t,tall);
            double scan=.46*Ease.Window(t,.36,.58,.79,1.02)
                -.49*Ease.Window(t,.915,1.193,1.386,1.643)
                +.224*Ease.Window(t,1.584,1.784,1.95,2.139);
            p.chest.x+=2.55*scan;p.head.x+=6.18*scan;
            p.look=new V(scan,-.14*tall+.046*twitch*tall,-.35*scan);
            p.head.z+=.56*tall*twitch;p.head.y+=.414*tall*twitch;
            p.earL+=.29*Ease.Pulse(t,.57,.12);p.earR+=.33*Ease.Pulse(t,1.186,.119);
            p.open=1-.92*Ease.Pulse(t,1.485,.084);
            p.spark=.47*tall;
            return;
        }
        if(state=="pounce"||state=="startle"){
            bool startled=state=="startle";
            double u=startled?Ease.Limit(t/.58):jump;
            double air=MustelidHop(u,.26,.52);
            double coil=Ease.Pulse(u,.158,.133);
            double front=Ease.Pulse(u,.802,.064),back=Ease.Pulse(u,.87,.069);
            p.offset.y=raw.offset.y*(hunt?.66:.6);
            p.hips.y-=2.73*coil+4.16*back;
            p.chest.y+=1.72*air-5.47*coil-4.31*front;
            p.head.y+=1.98*air-6.37*coil-4.86*front;
            p.hips.z-=4.73*air;
            p.chest.z+=3.18*air;
            p.head.z+=6.95*air;
            p.fl.y=p.fr.y=9.31*Ease.Window(u,.216,.387,.554,.754);
            p.bl.y=p.br.y=6.42*Ease.Window(u,.301,.464,.743,.85);
            p.fl.z=p.fr.z=19.91+13.63*air+4.32*front;
            p.bl.z=p.br.z=-20-15.66*air+1.72*back;
            p.pitch=raw.pitch*.51;p.pivot=16;
            p.look.y=raw.look.y*.89;
            p.cradle.y=4.12+3.77*coil-4.51*air+1.81*back;
            p.cradle.z=startled?air:coil;
            p.earL=p.earR=.38*air+.29*front;
            p.Tail(.173*air,.23*(1-air),-.34,.25*S(1.51*u));
            p.slapL=raw.slapL;p.slapR=raw.slapR;p.spark=raw.spark;p.smile=.64;
            return;
        }
        if(state=="roll"||state=="spinFall"){
            bool tumble=state=="spinFall";
            double cycle=tumble?t*1.39:raw.pitch/Ease.Tau;
            double dizzy=tumble?Ease.Window(t,.168,.623,2.76,3.43):0;
            double drop=tumble?Ease.Window(t,1.143,1.663,2.69,3.5):.5-.5*C(cycle);
            double twist=tumble?Ease.Window(t,.079,.32,1.2,2.031):1;
            double side=S(cycle)*twist;
            p.cradle.x+=4.03*side;p.cradle.y-=2.2*drop;
            p.hips+=new V(-1.8*side,-6.47*drop,1.7*drop);
            p.chest+=new V(.74*side,-5.92*drop,1.21*drop);
            p.head+=new V(6.41*side,-13.2*drop,2.78*drop);
            p.look=new V(.31*side,.035*drop,.363*side+.164*dizzy);
            p.chestTilt=.26*side;p.hipTilt=-.24*side;
            p.Tail(.175*twist,.43-.44*side,-.63,.83*C(cycle-.13));
            p.dizzy=dizzy;p.phase=t*1.473;
            p.stars=tumble?Ease.Window(t,1.12,1.53,2.52,3.09):0;
            p.happy=tumble?0:.78*drop;p.open=1-.15*drop;
            return;
        }
        if(nap){
            // A waking animal uncurls once. The ensuing play bow
            // should not fold its chin back onto the stretching paws.
            double curled=state=="wake"?1-Ease.Ramp(t,.27,.978):Ease.Ramp(raw.head.y,52.5,24);
            Posture bed=MustelidStand(a,t,1);
            bed.hips=new V(4,12.5,-15);
            bed.chest=new V(-5.2,12.1+.41*C(.35*t),11);
            bed.head=new V(1.75,19.86+.48*C(.35*t),26.2);
            bed.look=new V(.739,.143,.161);
            bed.fl=new V(10,0,13.52);bed.fr=new V(-6.66,0,14.99);
            bed.bl=new V(14,0,-8.41);bed.br=new V(-9.88,0,-10.12);
            bed.cradle=new V(-4.72,1.7,0);
            bed.Tail(-.113,1.32,-.18,1.97);
            p=Posture.Mix(p,bed,curled);
            if(state=="wake"){
                double stretch=Ease.Window(t,.88,1.48,1.82,2.19);
                p.chest+=new V(0,-5.28,1.99)*stretch;
                p.head+=new V(0,-7.14,5.36)*stretch;
                p.hips.y+=3.51*stretch;
                p.cradle.y+=3.25*stretch;
                p.look.y-=.215*stretch;
                p.look.z+=raw.look.z*Ease.Window(t,1.95,2.11,2.58,2.74);
                for(int i=0;i<2;i++){
                    double u=t-i*.118;
                    double reach=Ease.Window(u,.838,1.21,1.93,2.25);
                    double lift=Ease.Pulse(u,1.02,.174)+Ease.Pulse(u,2.09,.158);
                    p.Put(i,p.Foot(i)+new V(0,3.21*lift,13.48*reach));
                }
            }
            p.snooze=raw.snooze;p.open=raw.open;p.mouth=.76*raw.mouth;p.happy=raw.happy;
            p.earL=raw.earL;p.earR=raw.earR;
            return;
        }
        if(state=="pet"){
            double seated=Ease.Ramp(raw.hips.y,26,17);
            p=MustelidStand(a,t,seated);
            p.look=raw.look*.81;p.head.x=raw.head.x;p.head.y+=.92;
            p.happy=raw.happy;p.open=raw.open;p.smile=.96;p.blush=.88;
            p.tailSide+=.31*S(1.3*t);
            return;
        }
        double u2=Ease.Fraction(t*speed/4.74);
        double inspect=Ease.Window(u2,.11,.169,.31,.413);
        double listen=Ease.Window(u2,.54,.65,.756,.91);
        double sniff=(hunt?1.14:.91)*inspect;
        p.look=raw.look*.61;
        p.look.x+=.287*listen-.113*inspect;
        p.look.y+=.184*sniff-.13*listen+.03*twitch*inspect;
        p.look.z+=.149*listen;
        p.head+=new V(2.39*listen,(.52*twitch-(sit?3:7.53))*sniff+2.61*listen,(2.67+.75*twitch)*sniff);
        p.chest.y-=sniff*(sit?1.46:2.63);
        p.earL+=.37*listen;p.earR+=.19*Ease.Pulse(u2,.807,.048);
    }
}
