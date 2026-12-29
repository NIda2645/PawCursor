using System;

// A perching bird has its own flight feathers, toe arrangement, bill and
// local feather markings. It shares the desktop's normal depth pass and
// animation clock. Materials 170..192 stay outside the reptile tail range.
internal sealed partial class Cat
{
    // The surface pass asks for this on every pixel, including other pets.
    // Resolve the flags only when the recipe changes.
    string perchKind;
    bool isPercher,Hookbill,TreeSparrow;
    bool Percher {
        get {
            if(animal==null)return false;
            if(!Object.ReferenceEquals(perchKind,animal.Kind)){
                perchKind=animal.Kind;
                Hookbill=perchKind=="parrot";
                TreeSparrow=perchKind=="sparrow";
                isPercher=Hookbill||TreeSparrow||perchKind=="crow";
            }
            return isPercher;
        }
    }
    const int PerchCover=170,PerchQuill=172,PerchTail=184,PerchLower=189,
        PerchFoot=190,PerchNail=191,PerchNostril=192;
    readonly V[] perchShoulder=new V[2],perchSpan=new V[2];
    int perchWing,perchFlight,perchThroat,perchBreast;
    V perchBreastOrigin;
    void PerchBody()
    {
        bool parrot=Hookbill,sparrow=TreeSparrow;
        double spread=Ease.Limit(p.cradle.z);
        perchWing=look[5]!=0||look.Variety!=0?tipPaint:parrot?fur:sparrow?Blend(fur,animal.Accent,.54):animal.Accent;
        perchFlight=look[5]!=0||look.Variety!=0?Blend(tipPaint,seam,.28):animal.Accent;
        perchThroat=Blend(pupil,fur,.16);
        perchBreast=parrot?Blend(fur,muzzle,.74):muzzle;
        // A single tilted breast follows the spine from perch to flight.
        // Project its actual vertical radius so the bird can settle to rest.
        V spine=(chest-hips).Unit(body.up),across=body.side.Reject(spine).Unit(body.side);
        var rot=new Axes(across,spine,spine.Cross(across));
        double rx=sparrow?19.1:parrot?17.85:17.32;
        double ry=14.76+.5*(chest-hips).Length,rz=sparrow?18.48:17.81;
        V sky=rot.Inverse(Axes.Camera.up);
        double bound=new V(sky.x*rx,sky.y*ry,sky.z*rz).Length;
        perchBreastOrigin=AboveFloor(V.Mix(hips,chest,.53),bound);
        Oval(perchBreastOrigin,rot,rx,ry,rz,Trunk);
        Round(V.Mix(chest,head,.44),13.15,Trunk);
        // Separate shoulder, primaries and coverts. The wing bends outside
        // the rib cage even while the tip is reaching forward for a click.
        for(int i=0;i<2;i++){
            PerchWing(i,spread);
            PerchToes(i,parrot);
        }
        if(animal.Guest==GroveKind.Bat||animal.Guest==GroveKind.Peacock)return;
        double lift=p.cradle.y;
        double sweep=animal.Wag*Math.Sin(beat*3.6)*.093;
        double pitch=(sparrow?.08:parrot?-.29:-.19)+.26*lift+.17*spread;
        V root=hips-body.nose*7.15+body.up*1.74;
        // Central long pair for parrots. Shorter, more square fan for
        // crows. Sparrows hold the tapered tail just above the back.
        for(int j=-2;j<=2;j++){
            double len=parrot?31.4-3.53*Math.Abs(j):sparrow?21.45-1.2*Math.Abs(j):26.69-.38*Math.Abs(j);
            var ax=body.Turn(sweep-(.112+.082*spread)*j,pitch+.012*Math.Abs(j),0);
            V start=root+body.side*(j*2.13);
            V end=AboveFloor(start-ax.nose*len,2.14);
            Feather(start,end,body.side,parrot?3.17:3.51,1.89,PerchTail+j+2);
        }
    }
    void Feather(V basePoint,V tip,V fan,double width,double thickness,int id)
    {
        V delta=tip-basePoint,axis=delta.Unit(body.nose);
        V cross=fan.Reject(axis).Unit(body.side.Reject(axis).Unit(body.up));
        Axes a=new Axes(cross,cross.Cross(axis),axis);
        Oval(V.Mix(basePoint,tip,.5),a,width,thickness,delta.Length*.5+1.45,id);
    }
    void PerchWing(int i,double spread)
    {
        int sign=1-i*2;
        V side=body.side*sign;
        V anchor=chest+side*13.25-body.up*1.88;
        V tip=Place(p.Foot(i));
        double lateral=(tip-chest).Dot(side);
        if(lateral<18.68)tip+=side*(18.68-lateral);
        tip=AboveFloor(tip,4.63);
        double sweep=Ease.Limit(Math.Max(spread,Ease.Ramp(lateral,21,36)));
        double folded=Ease.Ramp((tip-chest).Dot(body.nose),-3,-13)*(1-sweep);
        tip-=body.nose*(folded*(TreeSparrow?5.27:7.53));
        V flex=V.Mix(anchor,tip,.45)+side*(5.84-3.82*sweep)+body.nose*(1.31+2.44*sweep);
        V margin=body.up*(.95-.68*sweep)-body.nose*(.48+.52*sweep);
        V chord=margin.Reject((tip-flex).Unit(side)).Unit(body.nose*(-1));
        V delta=tip-anchor;
        perchShoulder[i]=anchor;
        perchSpan[i]=delta/Math.Max(1,delta.Squared);
        if(animal.Guest==GroveKind.Bat){
            BatWing(anchor,flex,tip,chord,side,sweep);
            return;
        }
        double depth=TreeSparrow?6.31:5.85;
        double span=TreeSparrow?5.23:Hookbill?7.38:8.35;
        double fan=TreeSparrow?10.8:Hookbill?13.21:16.37;
        Feather(anchor,flex,margin,8.42,depth,PerchCover+i);
        for(int j=0;j<5;j++){
            double f=j/4.0;
            V basePoint=V.Mix(anchor,flex,.48+.29*f)+chord*((f-.5)*7.4);
            V end=V.Mix(tip,flex,f*f*(.24+.11*sweep))
                 +chord*((f-.35)*(11.53+fan*sweep));
            end+=delta.Unit(side)*(2.14+span*sweep)*(1-.96*f*f);
            end=AboveFloor(end,3.52);
            Feather(basePoint,end,chord,3.29+.61*(1-sweep),2.49-.40*f,PerchQuill+6*i+j);
        }
        Feather(anchor+body.nose*1.59,flex+delta*.16+side*1.82,margin,7.83,5.57,PerchCover+i);
    }
    void PerchToes(int i,bool parrot)
    {
        int sign=1-i*2;
        double fold=Ease.Limit(1-p.ground);
        V root=hips+body.side*(sign*7.92)+body.nose*2.78-body.up*4.41;
        V basePoint=AboveFloor(paws[i+2]-Axes.Camera.up*2.45+body.nose*2.52,1.89);
        V ankle=AboveFloor(V.Mix(root,basePoint,.63)-body.nose*2.42,2.79);
        Line3(root,ankle,2.8,Trunk);
        Line3(ankle,basePoint,1.78,PerchFoot);
        pawCenters[i+2]=basePoint;
        var axes=body.Turn(sign*.209,fold*.64,0);
        Oval(basePoint,axes,2.71,1.73,2.28,PerchFoot);
        for(int k=0;k<4;k++){
            bool front=k<(parrot?2:3);
            double side=parrot?(k%2==0?-3.18:3.18):front?(k-1)*5.13:-.37;
            double reach=front?(parrot?8.85:k==1?10.38:7.06):parrot?-6.55:-5.86;
            V end=AboveFloor(basePoint+axes.Project(sign*side,-.37,reach*(1-.49*fold)),1.38);
            Line3(basePoint,end,1.26,PerchFoot);
            Round(AboveFloor(end+axes.nose*(front?1.17:-1.17)-axes.up*.28,.98),.97,PerchNail);
        }
    }
    void PerchFace()
    {
        bool parrot=Hookbill,sparrow=TreeSparrow;
        V skull=Posture.SkullRadii*headSize;
        Oval(head,face,skull.x*(parrot?1.0:sparrow?.958:.926),skull.y,skull.z,Skull);
        if(animal.Guest==GroveKind.Bat || animal.Guest==GroveKind.Owl)return;
        double opening=Ease.Limit(p.mouth);
        // The maxilla stays attached to the skull. The lower jaw hinges
        // from the hinge behind it, leaving room for a tongue on calls.
        double width=parrot?6.23:sparrow?4.33:4.53;
        double height=parrot?4.16:sparrow?2.49:2.63;
        double depth=animal.Nose*(parrot?1.46:sparrow?1.45:1.88);
        int steps=parrot?16:sparrow?8:12;
        for(int j=0;j<=steps;j++){
            double f=j/(double)steps;
            double x=width*(1-.84*f*f);
            double h=height*(1-.817*f);
            double drop=parrot?7.36*f*f:1.45*f;
            double reach=parrot?Math.Sin(f*1.84):f;
            V c=head+face.Project(0,(parrot?-1.64:-2.23)-drop,15.54+reach*depth)*headSize;
            var hook=parrot?face.Turn(0,1.44*f*f,0):face;
            Oval(c,hook,x*headSize,h*headSize,(parrot?2.14:1.92)*headSize,Beak);
        }
        for(int i=-1;i<=1;i+=2){
            V nostril=head+face.Project(i*width*.58,(parrot?1.03:-.95),17.89)*headSize;
            Round(nostril,.58,PerchNostril);
        }
        double bottom=parrot?-5.51:-4.75;
        Axes mandible=face.Turn(0,.09+.41*opening,0);
        V jaw=head+face.Project(0,bottom,15.11)*headSize;
        double len=depth*(parrot?.67:.92);
        Oval(jaw+mandible.nose*(len*.42),mandible,width*.82,parrot?2.35:1.56,len*.69,PerchLower);
        if(opening>.12)Oval(jaw+mandible.nose*(len*.52)+mandible.up*1.67,mandible,width*.62,opening,len*.51,Tongue);
    }
    int PerchMask(double x,double y,double z)
    {
        double ax=Math.Abs(x);
        if(Hookbill){
            double cheeks=Ellipse(ax-12.46,y+4.96,5.96,4.63);
            double ring=Ellipse(ax-9.7,y-.62,6.78,7.31);
            int c=Blend(fur,muzzle,.51*Ease.Ramp(y,2,-10)*Ease.Ramp(z,-7,8));
            if(z<.1)return c;
            c=Blend(c,Blend(muzzle,RGB(0xfff6da),.84),Ease.Ramp(ring,1.17,.82));
            return Blend(c,patternPaint,Ease.Ramp(cheeks,1.29,.64)*Ease.Ramp(z,1,5));
        }
        if(TreeSparrow){
            double cap=Ease.Ramp(y+.062*ax*ax*.14+.18*z,5,7.15);
            double pale=Ease.Ramp(z,-10,1)*(1-cap);
            int c=Blend(fur,muzzle,pale);
            if(z<.21)return c;
            double mask=Ease.Ramp(Ellipse(ax-10.41,y-.51,9.21,2.38),1.15,.74);
            double chin=Ease.Ramp(Ellipse(ax,y+10.53,4.91,7.36),1.37,.68);
            double patch=Ease.Ramp(Ellipse(ax-15.76,y+5.32,2.65,3.17),1.16,.73);
            double blush=Ease.Ramp(Ellipse(ax-11.39,y+5.53,3.91,2.62),1.34,.48);
            c=Blend(c,patternPaint,blush);
            return Blend(c,perchThroat,Math.Max(chin,Math.Max(patch,mask))*.91*Ease.Ramp(z,.21,7));
        }
        int feather=Blend(fur,perchWing,.47*Ease.Ramp(y,7,14));
        if(z<.5)return feather;
        double glint=Ease.Ramp(Ellipse(ax-14,y+4.07,6.58,3.17),1.43,.46);
        return Blend(feather,patternPaint,glint*.72*Ease.Ramp(z,.5,8.5));
    }
    int PerchInk(V q,int id,double light)
    {
        if(id==Beak)return Velvet(!Hookbill&&!TreeSparrow?Blend(footPaint,RGB(0x8891ac),.17):footPaint,light);
        if(id==PerchLower)return Velvet(Blend(footPaint,pupil,.24),light);
        if(id==PerchNostril||id==PerchNail)return Velvet(Blend(footPaint,pupil,.68),light);
        if(id==Tongue)return Velvet(RGB(0xbc5151),light);
        if(id==PerchFoot)return Velvet(look.Variety!=0?footPaint:look[4]==0?animal.Sole:Blend(animal.Sole,footPaint,.65),light);
        if(id==Trunk){
            V u=body.Inverse(q-perchBreastOrigin);
            double bib=Ellipse(u.x,u.y+1.31,TreeSparrow?17.43:15.61,19.62);
            int c=Blend(fur,perchBreast,Ease.Ramp(bib,1.25,.76)*Ease.Ramp(u.z,.11,7.26));
            if(TreeSparrow&&u.z>7)c=Blend(c,perchThroat,Ease.Ramp(Ellipse(u.x,u.y-13.76,5.37,6.27),1.17,.61));
            if(!TreeSparrow&&!Hookbill)c=Blend(c,muzzle,Ease.Ramp(u.y,9,-7)*.72);
            if(look.Variety!=0)c=CoatMark(q,id,c);
            return Velvet(PrintedBody(q,c),light);
        }
        if(id<PerchCover||id>=PerchLower)return Velvet(fur,light);
        int baseInk=perchFlight;
        if(id>=PerchTail){
            if((id-PerchTail)%2==1)baseInk=Blend(baseInk,Hookbill?perchWing:seam,.24);
            double d=-(q-hips).Dot(body.nose);
            if(look.Print==PrintType.Tips)baseInk=Blend(baseInk,overlayPaint,Ease.Ramp(d,TreeSparrow?18:24,TreeSparrow?22:28));
        }else{
            bool cover=id<PerchQuill;
            int wing=cover?id-PerchCover:(id-PerchQuill)/6;
            double t=(q-perchShoulder[wing]).Dot(perchSpan[wing]);
            if(cover)baseInk=Blend(perchWing,fur,.48*Ease.Ramp(t,.65,-.02));
            else if((id-PerchQuill)%2==0)baseInk=Blend(baseInk,seam,.29);
            if(TreeSparrow){
                double bar=Ease.Pulse(t,.41,.087)+Ease.Pulse(t,.627,.081);
                baseInk=Blend(baseInk,muzzle,.89*bar);
            }else if(Hookbill){
                baseInk=Blend(baseInk,perchFlight,Ease.Ramp(t,.29,.70));
                baseInk=Blend(baseInk,muzzle,.82*Ease.Pulse(t,.46,.263));
            }
            if(look.Print==PrintType.Tips)baseInk=Blend(baseInk,overlayPaint,Ease.Ramp(t,.69,.86));
        }
        if(look.Variety!=0 && look.Print!=PrintType.Tips)baseInk=CoatMark(q,id,baseInk);
        return Velvet(baseInk,light);
    }
}
