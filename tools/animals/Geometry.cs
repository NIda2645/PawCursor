using System;

// All geometry is written to Cat's ordinary depth and part buffers. No image
// overlays. Ears, paws, scarf ends, face marks and tail occlude one another.
internal sealed partial class Cat
{
    Creature animal;
    const int Cloth=48,Trim=49,Charm=50,Beak=51,Tongue=52,EarLeft=53,EarRight=54;
    const int HatCloth=55, HatTrim=56, HatLight=57, NeckDark=58, HatDark=59;
    bool Bird {get{return animal!=null && animal.Gait==GaitType.Waddle;}}
    bool hangingYarn;
    double earScale;
    void ShapePose()
    {
        if(Grove.Field(animal.Guest))FieldShape();
        // Never move a support point merely to change a body's proportions.
        // Scale torso height away from the bearing feet, keep wrist targets.
        double wake=Ease.Ramp(p.head.y,29,48)*(1-p.tuck);
        double down=animal.Drop*wake;
        if(animal.Guest==GroveKind.Giraffe){
            // Extend the neck, not the weight-bearing legs. Fold it for sleep.
            double high=Ease.Ramp(p.head.y,18,39)*(1-p.tuck);
            p.head.y+=15.6*high;p.head.z+=1.8*high;
        }
        p.hips.y-=down*Ease.Ramp(p.hips.y,13,23);
        p.chest.y-=down*.94;p.head.y-=down;
        if(p.groom!=0){
            int i=p.groom>0?0:1;
            V f=p.Foot(i);f.y-=down*Math.Abs(p.groom);p.Put(i,f);
        }
        if(Ham!=null)HamsterPose();
        if(animal.Tail==TailType.Plume){
            double raised=Ease.Ramp(p.tailRise,.13,.92);
            p.tailRise-=.62*raised*(1-p.tuck);
            p.bend*=.68;p.tailSide+=.19*raised;
            p.hook*=.84;p.tiltTip*=.59;
        }
    }
    void Corkscrew()
    {
        // A curled tail starts just above the pelvis even in a sitting pose.
        // The free end spirals towards one flank. Keep the sleeping wrap.
        double w=Ease.Ramp(p.head.y,28,45)*(1-p.tuck);
        if(w<=0)return;
        double sway=animal.Wag*(.16*Math.Sin(beat*8.5)+.09*Math.Sin(beat*5.3));
        V away=body.Transform(across.Cross(V.Y))*(-1);
        V side=body.Transform(across);
        double turn=.41+.49*stand+sway;
        V outwards=away*Math.Cos(turn)+side*Math.Sin(turn);
        V root=hips+away*10.7+side*(stand*5.9)+body.up*2.25;
        double bend=4.16+.26*Math.Sin(beat*3.4);
        double r=animal.Length/bend;
        for(int i=0;i<=Segments;i++){
            double t=i/(double)Segments,angle=bend*t-.14;
            V q=root+outwards*(r*(Math.Sin(angle)+.13954))
                +body.up*(r*(.990216-Math.Cos(angle)))+side*(t*t*7);
            tail[i]=V.Mix(tail[i],q,w);
        }
    }
    void FurTail()
    {
#if PAW_CARD_LAB
        if(myth!=0)return;
#endif
        if(animal.Guest!=GroveKind.None && GroveTail())return;
        if(Ham!=null){HamsterTail();return;}
        if(animal.Tail==TailType.None)return;
        if(animal.Tail==TailType.Bob) {
            V q=hips-body.nose*(14+3*stand)+body.up*(4+1.65*p.tailRise);
            q+=Axes.Camera.up*Math.Max(0,animal.Fluff-q.Dot(Axes.Camera.up));
            Round(q,animal.Fluff,Tail+Segments);
            return;
        }
        if(animal.Tail==TailType.Curl)Corkscrew();
        // Arc-length based pigments share the same taper on a curved tail.
        for(int j=0;j<=Segments;j++) {
            double t=(double)j/Segments;
            double form=animal.Tail==TailType.Curl?
                (.58+.42*Ease.Window(t,-.1,.38,.71,1.04)-.18*t):
                (.28+.72*Math.Pow(Math.Max(0,Math.Sin(Math.PI*t)),.67));
            double r=animal.Fluff*form;
            double dy=p.offset.y+r-tail[j].Dot(Axes.Camera.up);
            if(dy>0)tail[j]+=Axes.Camera.up*(dy*Ease.Limit(p.ground));
            Round(tail[j],r,Tail+j);
        }
    }
    void EarPair(int side)
    {
        EarsType shape=animal.Ears;
        if(shape==EarsType.None||shape==EarsType.Tuft)return;
        double spread=side>0?p.spreadL:p.spreadR;
        double fold=side>0?p.earL:p.earR;
        double rest=Ease.Ramp(p.head.y,38,22);
        double baseX=shape==EarsType.Long?8.6:shape==EarsType.Lop?15.4:shape==EarsType.Round?14:12.2;
        double baseY=shape==EarsType.Long?10.5:shape==EarsType.Lop?10:9;
        if(Ham!=null){baseX=14.6;baseY=10.34;}
        double part=animal.Spread+spread*.78;
        if(shape==EarsType.Long) {
            fold+=rest*.86+.16+.07*Math.Sin(beat*3+side*.43);
            part+=.36*p.tuck+rest*.19;
        }
        if(shape==EarsType.Lop){
            part=2.85-part*.8+.09*Math.Sin(beat*3.4+.4*side);
            baseX=17;baseY=11.5;
            fold=.03+.22*fold+.14*rest;
        }
        double compact=1-.29*p.tuck;
        earScale=headSize*(1-(shape==EarsType.Long?.74:.58)*p.tuck);
        var axis=face.Turn(0,-fold,-side*part);
        var center=head+face.Project(side*baseX,baseY,shape==EarsType.Lop?3:-1.8)*headSize*compact;
        // Once the head rests sideways long ears bend along the floor.
        // Rotate the ear frame, including its markings, as a single unit.
        if(shape==EarsType.Long||shape==EarsType.Lop||shape==EarsType.Point){
            V sky=Axes.Camera.up;
            double margin=shape==EarsType.Point?3.1:6.5;
            double gap=center.Dot(sky)-p.offset.y;
            double lower=Ease.Bound((margin*earScale-gap)/(animal.Ear*1.1*earScale),-1,.7);
            double slope=axis.up.Dot(sky);
            if(slope<lower){
                V flat=axis.up.Reject(sky).Unit((face.nose*(-1)).Reject(sky).Unit(face.side));
                V up=flat*Math.Sqrt(Math.Max(0,1-lower*lower))+sky*lower;
                V newSide=axis.side.Reject(up).Unit(axis.nose.Cross(up).Unit(axis.side));
                axis=new Axes(newSide,up,up.Cross(newSide).Unit(axis.nose));
            }
        }
        int k=side>0?1:0;
        earOrigin[k]=center;earBasis[k]=axis;
        int id=side>0?EarLeft:EarRight;
        double radius=animal.Ear,scale=earScale;
        if(shape==EarsType.Point){
            for(int i=0;i<=17;i++){
                double t=i/17.0, r=(8.85-7.45*Math.Pow(t,1.33))*scale;
                V q=center+axis.Project(-side*t*1.65,radius*t,-(1.3+fold)*t*t)*scale;
                Oval(q,axis,r,2.8*scale,r*.66+1.02*scale,id);
            }
        }else if(shape==EarsType.Round){
            if(animal.Guest!=GroveKind.None && GroveEar(side,center,axis,scale))return;
            Oval(center+axis.up*(radius*.41*scale),axis,(Ham!=null?.83*radius:8.3)*scale,radius*.83*scale,4.8*scale,id);
        }else{
            double width=shape==EarsType.Long?6.35:7.65;
            Oval(center+axis.up*(radius*.47*scale),axis,width*scale,radius*.65*scale,4.9*scale,id);
        }
    }
    void FaceParts()
    {
        V skull=Posture.SkullRadii*headSize;
        Oval(head,face,skull.x,skull.y,skull.z,Skull);
        for(int i=-1;i<=1;i+=2) {
            EarPair(i);
            double fold=Ease.Limit(p.groom*i+p.tuck*.7);
            double f=animal.Cheek*(1-fold);
            if(f>.08) {
                V root=head+face.Project(i*14.6,-4.6,2.8)*headSize;
                Oval(root,face,(5.35+f)*headSize,7.4*headSize,9.3*headSize,Skull);
                if(animal.Muzzle==MuzzleType.Point) {
                    for(int j=0;j<=7;j++){
                        double t=j/7.0;
                        V feather=root+face.Project(i*(3.7+f*1.95)*t,2.8*t,-1.2*t)*headSize;
                        Round(feather,headSize*(4.8-3.9*t)*(1-.42*fold),Skull);
                    }
                }
            }
        }
        if(Bird){
            double open=Ease.Limit(p.mouth);
            V tip=head+face.Project(0,-3.8,16.25)*headSize;
            Oval(tip+face.up*.6,face,4.7*headSize,2.15*headSize,animal.Nose*headSize,Beak);
            Oval(tip-face.up*(1.1+2.5*open),face,3.65*headSize,1.65*headSize,animal.Nose*.81*headSize,Beak);
            if(open>.13)Oval(tip-face.up*(.48+open*1.2),face,3,1.5*open,animal.Nose*.73,Tongue);
            if(animal.Ears==EarsType.Tuft) {
                for(int n=0;n<3;n++) {
                    V root=head+face.Project((n-1)*3.1,15.3,-.7)*headSize;
                    Axes basis=face.Turn(0,-.46+p.earL,.52-.46*n);
                    Oval(root+basis.up*(2.1-n*.61),basis,2.44,animal.Ear-n*1.1,2.6,Skull);
                }
            }
        }else{
            double r=animal.Nose;
            for(int side=-1;side<=1;side+=2) {
                double w=animal.Muzzle==MuzzleType.Split?3.95:5.2;
                V q=head+face.Project(side*w*.5,-4.85,14.85)*headSize;
                Oval(q,face,w*headSize,4.12*headSize,(2.4+r*.73)*headSize,Skull);
            }
        }
    }
    void Flippers()
    {
        // The upper arm follows the shoulder. Lower tips can reach a target
        // in front of the face during a wipe or land on the swat beat.
        for(int i=0;i<2;i++){
            double s=i==0?1:-1;
            V root=chest+body.side*(13.5*s)-body.up*1.8;
            V tip=paws[i];
            double stretch=(tip-root).Length;
            double wipe=Ease.Limit(s*p.groom);
            V mid=V.Mix(root,tip,.45)+body.side*(s*(5+Ease.Ramp(stretch,19,35)*4.4+wipe*4));
            mid+=body.nose*(8*wipe)-body.up*(6*wipe);
            for(int n=0;n<=15;n++){
                double u=n/15.0;
                Round(V.Quad(root,mid,tip,u),6.7-3.3*u*u,Leg+i);
            }
            V foot=paws[i+2]+body.nose*3.9;
            double h=foot.Dot(Axes.Camera.up);
            foot-=Axes.Camera.up*(Math.Min(1.3,Math.Max(0,h-p.offset.y-3.55)));
            pawCenters[i+2]=foot;
            Oval(foot,body,7.9,3.72,9.2,Tip+i+2);
            Round(V.Mix(foot,hips,.39),6.9,Leg+i+2);
        }
    }
    V AboveFloor(V q,double radius)
    {
        return q+Axes.Camera.up*Math.Max(0,p.offset.y+radius-q.Dot(Axes.Camera.up))*Ease.Limit(p.ground);
    }
    // A bird picks up one end of the yarn. Keeping the line in the same
    // depth pass as the bill lets it disappear behind the head on a turn.
    void BeakToy(){
        hangingYarn=true;
        bool small=Percher&&TreeSparrow;
        double t=Ease.Ramp(p.stretch,.06,.43);
        yarnRadius=(small?7.4:8.5)*t;
        V grip;
        if(animal.Guest==GroveKind.Bat||animal.Guest==GroveKind.Owl){
            bool bat=animal.Guest==GroveKind.Bat;
            grip=head+face.Project(0,-3.8,16.4)*headSize+face.Project(0,bat?-2.1:-3.25,bat?.6:2.42);
        }else if(animal.Kind=="duck")grip=head+face.Project(0,-4.9,24.2)*headSize;
        else if(Percher){
            double reach=animal.Nose*(Hookbill?1.41:small?1.45:1.88);
            grip=head+face.Project(0,Hookbill?-8.2:-4.16,15.46+reach)*headSize;
        }else grip=head+face.Project(0,-4.87,16.25+animal.Nose*.78)*headSize;
        double swing=Math.Sin(beat*4.35);
        V toward=grip+body.Project(2.82*swing,0,3.89+1.01*Math.Cos(beat*3.21));
        double hang=yarnRadius+6.2-.83*swing*swing;
        V at=toward-Axes.Camera.up*hang;
        double ground=p.offset.y+yarnRadius+.15-at.Dot(Axes.Camera.up);
        if(ground>0)at+=Axes.Camera.up*ground+body.nose*Math.Min(ground*.72,7.1);
        yarnPos=V.Mix(grip,at,t);
        if(t>.1){
            V control=V.Mix(grip,yarnPos,.49)-Axes.Camera.up*(1.82*t)+body.side*(swing*.59);
            Chain(grip,control,yarnPos,.82*t,1.07*t,Yarn,7);
        }
        Ball(yarnPos,(float)yarnRadius,Yarn);
    }
    void Garment()
    {
#if PAW_CARD_LAB
        GarmentHead();
        GarmentNeck();
    }
    void GarmentHead()
    {
        if(look.CardHead>0 && look.CardHead<=CardWear.HeadCount)CardHeadwear();
        else if(look.Hat!=HatType.None)Headwear();
    }
    void GarmentNeck()
    {
        bool customNeck=look.CardNeck>0 && look.CardNeck<=CardWear.NeckCount;
        if(!customNeck && look.Collar==CollarType.None)return;
#else
        if(look.Hat!=HatType.None)Headwear();
        if(look.Collar==CollarType.None)return;
#endif
        double shrink=(1-.36*p.tuck)*(1-.09*Ease.Limit(p.groom*p.groom));
        bool bell=look.Collar==CollarType.Bell;
        V axis=(head-chest).Unit(body.up),across=body.side.Reject(axis).Unit(body.side);
        V front=axis.Cross(across).Unit(body.nose);
        V center=V.Mix(chest,head,Bird?.20:.295);
        Axes collar=new Axes(across,axis,front);
        double r=(Bird?19.35:Ham!=null?Math.Max(18.7,Ham.Width+.87+(look.Long?1.6:0)):coat==Cameo?21:19.1)*shrink;
        if(Mustelid)r=(animal.Kind=="ferret"?13.9:12.85)*shrink;
        if(IsWild)WildCollar(ref center,ref collar,ref r,ref shrink,ref front,ref axis,ref across);
#if PAW_CARD_LAB
        if(home!=0)FitHomeCollar(ref center,ref r,shrink);
        if(animal!=null&&animal.Guest==GroveKind.Shark&&look.Buddy==0&&look.Myth==0){
            // Clear the widest part of the gill. A brim otherwise hides
            // most of the band and leaves just a fleck below the jaw.
            r=marineWidth+.65;
            center-=body.up*2.66;
            if(!customNeck)collar=collar.Turn(.79,0,0);
        }
        if(customNeck){
            CardNeckwear(center,collar,r,shrink);
            return;
        }
        ClassicNeck(center,collar,r,shrink,bell,false);
    }
    void ClassicNeck(V center,Axes collar,double r,double shrink,bool bell,bool standalone)
    {
        V axis=collar.up,front=collar.nose,across=collar.side;
#endif
        bool bow=look.Collar==CollarType.Bow;
#if PAW_CARD_LAB
        if(standalone)WearBand(new WearFrame(this,center,collar,shrink),r/shrink-2.56,bell||bow?2.68:4.22,2.56,Cloth);
        else
#endif
        Oval(center,collar,r,(bell||bow?3.35:5.55)*shrink,r,Cloth);
        V knot=AboveFloor(center+front*(r+.75)-axis*2.2,4);
#if PAW_CARD_LAB
        // The classic bow and bell include fixed model-space offsets. The
        // standalone view enlarges those along with the rest of the mesh.
        if(standalone)knot+=(front*(bow?1.45:.75)-axis*(bell?3.25:2.2))*(shrink-1);
#endif
        if(bow){
            BowTie(knot+front*.7,collar,shrink,false);
        }else if(look.Collar==CollarType.Bandana){
            for(int j=0;j<=10;j++){
                double t=j*.1;
                V a=AboveFloor(knot+(front*(1.2*t+2.3*Math.Sin(t*Math.PI))-axis*(t*10))*shrink,2.7);
                Oval(a,collar,(13-11*t)*shrink,2.6*shrink,2.2*shrink,j==7||j==8?Trim:Cloth);
            }
        }else if(bell){
            V ball=AboveFloor(knot-axis*1.05,3.65*shrink);
            Round(ball,3.65*shrink,Charm);
            Round(ball+(axis*.82+front*2.94-across*1.2)*shrink,.89*shrink,Trim);
        }else{
            knot=center+(front*.875+across*.52)*r-axis*1.2;
#if PAW_CARD_LAB
            if(standalone)knot-=axis*(1.2*(shrink-1));
#endif
            knot=AboveFloor(knot,4.47*shrink);
            Round(knot,4.47*shrink,Trim);
            for(int i=0;i<11;i++){
                double t=i/10.0;
                V a=knot+(across*(4.75+1.7*Math.Sin(beat*3.1))+front*(Bird?2.46:4.88)-axis*12.3)*shrink*t;
                a+=front*((Bird?.5:1.5)*Math.Sin(t*Math.PI)*shrink);
                Oval(AboveFloor(a,2.4*shrink),collar,3.56*shrink,2.3*shrink,1.81*shrink,i>=6&&i<=7?Trim:Cloth);
            }
        }
    }
    void BowTie(V c,Axes a,double s,bool onHead)
    {
        int fill=onHead?HatCloth:Cloth,light=onHead?HatTrim:Trim;
        for(int n=-1;n<=1;n+=2){
            Oval(c+a.side*(6.25*s*n),a.Turn(0,0,.14*n),5.74*s,5.75*s,3.15*s,fill);
            Oval(c+a.side*(5.65*s*n)+a.nose*(2.63*s),a.Turn(0,0,.27*n),2.8*s,1.36*s,.95*s,onHead?HatDark:NeckDark);
            Oval(c+a.side*(8.88*s*n)+a.nose*2*s+a.up*2.4*s,a,1.35*s,1.1*s,.96*s,light);
        }
        Round(c+a.nose*(1.75*s),3.81*s,light);
    }
    void Headwear()
    {
        double small=(1-.43*p.tuck)*headSize;
        double listen=.12*p.spreadL-.13*p.spreadR;
        if(look.Hat==HatType.Leaf){
            Axes f=face.Turn(0,-.28,.45+listen+.09*Math.Sin(beat*4));
            V sprout=head+face.up*(16.25*headSize)+face.nose*6.4*(IsWild?headSize:1);
            Round(sprout,2.56*small,HatDark);
            Oval(sprout+f.side*(3.3*small)+f.up*(1.35*small),f,5.56*small,2.65*small,2.72*small,HatCloth);
            var l=f.Turn(0,0,-1.06);
            Oval(sprout-l.side*(3.15*small)+l.up*1.25*small,l,4.64*small,2.42*small,2.4*small,HatTrim);
            return;
        }
        if(look.Hat==HatType.Ribbon){
#if PAW_CARD_LAB
            if(home==CardHome.Pony){
                // Pin the bow to the forelock between the ears.
                BowTie(head+face.Project(-.34,16.26,14.23)*headSize,face.Turn(-.11,.06,-.25+listen),.84*small,true);
                return;
            }
            // The right eye stalk hides a temple-mounted ribbon. Clip the
            // same bow between the stalks, on the top edge of the shell.
            if(animal!=null && animal.Guest==GroveKind.Hermit){
                BowTie(head+face.Project(.85,14.2,6.3),face.Turn(.08,.09,-.17+listen),.88*small,true);
                return;
            }
            if(animal!=null && animal.Kind=="frog" && look.Buddy==0 && look.Myth==0){
                // The outer brow is part of the eye on these three frogs.
                BowTie(head+face.Project(.65,14.68,7.84),face.Turn(.05,.07,-.11+listen),.72*small,true);
                return;
            }
#endif
            Axes f=face.Turn(.34,.16,-.36+listen);
            BowTie(head+face.Project(10.6,13.88,9.3)*headSize,f,.76*small,true);
            return;
        }
        bool longEar=animal!=null && animal.Ears==EarsType.Long;
        bool beret=look.Hat==HatType.Beret;
        double size=small*(longEar?.77:Bird?1.12:.94);
        Axes brim=face.Turn(-.16,.16,beret?.235+listen:.035+listen);
        V center=head+face.Project(beret?-2.2:0,15.9,longEar?7.7:4.4)*headSize;
        if(beret){
            Oval(center,brim,11*size,2.9*size,9.14*size,HatDark);
            Oval(center+brim.up*3.25*size-brim.side*1.48*size,brim,13.18*size,5.95*size,10.94*size,HatCloth);
            Round(center+brim.up*9.11*size-brim.side*2.06*size,1.85*size,HatDark);
            Oval(center+brim.up*3.8*size-brim.side*5.8*size+brim.nose*9.54*size,brim,1.92*size,1.86*size,1.3*size,HatLight);
        }else{
            V top=center+brim.up*5.2*size;
            Oval(top,brim,9.95*size,9.6*size,9.38*size,HatCloth);
            Oval(center+brim.up*2*size,brim,11.98*size,4.04*size,11.3*size,HatTrim);
            Oval(center+brim.up*2.25*size+brim.nose*10.8*size,brim,2.78*size,2.35*size,.85*size,HatCloth);
            Round(top+brim.up*9.85*size+brim.side*(1.84*size+.67*Math.Sin(beat*4)),4.64*size,HatLight);
        }
    }
    void BuildAnimal()
    {
#if PAW_CARD_LAB
        // The capybara's orange, crown feathers, crab stalks and bat wings
        // check the stock slots for clearance. Mark those slots occupied
        // on this render copy only, keeping the saved outfit independent.
        var stockHat=look.Hat;
        var stockCollar=look.Collar;
        if(look.CardHead>0 && look.CardHead<=CardWear.HeadCount)look.Hat=HatType.Beret;
        if(look.CardNeck>0 && look.CardNeck<=CardWear.NeckCount)look.Collar=CollarType.Bell;
        try{BuildDressedAnimal();}
        finally{look.Hat=stockHat;look.Collar=stockCollar;}
    }
    void BuildDressedAnimal()
    {
#endif
        if(Grove.Marine(animal.Guest)){MarineBody();return;}
        if(Grove.Micro(animal.Guest)){MicroBody();return;}
        if(IsWild){WildBuild();if(animal.Guest!=GroveKind.None)GroveDetails();return;}
        if(Mustelid){MustelidBody();if(animal.Guest!=GroveKind.None)GroveDetails();return;}
        if(!Percher)FurTail();
        if(Ham!=null){
            HamsterTorso();HamsterFeet();Snack();
        }else if(Percher)PerchBody();
        else if(animal.Kind=="duck")DuckBody();
        else if(Bird){
            V belly=V.Mix(hips,chest,.42);
            Oval(belly,body,20,21.9,18.15,Trunk);
            Round(hips,17.6,Trunk);Round(chest,16.9,Trunk);
            Round(V.Mix(chest,head,.48),14.4,Trunk);
            Flippers();
        }else{
            Spine();
            for(int n=0;n<4;n++)DrawLeg(n);
        }
        Garment();
        if(Ham!=null)HamsterFace();
        else if(Percher)PerchFace();
        else if(animal.Kind=="duck")DuckFace();
        else FaceParts();
        if(animal.Guest!=GroveKind.None)GroveDetails();
        yarnRadius=0;
        if(p.stretch>.06){
#if PAW_CARD_LAB
            if(myth==CardMyths.Dragon){CubBubble();return;}
#endif
            if(Bird){BeakToy();return;}
            yarnRadius=10.2*Ease.Ramp(p.stretch,.06,.42);
            yarnPos=Place(new V(0,yarnRadius+.2,43.2));
            yarnPos+=Axes.Camera.up*Math.Max(0,yarnRadius-yarnPos.Dot(Axes.Camera.up)+p.offset.y);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
    }
}
