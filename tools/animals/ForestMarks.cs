using System;

internal sealed partial class Cat
{
    // Marks move with the skull, spine, feather shaft or a particular
    // tail section. Accessory, eye and prop materials pass through unchanged.
    int ForestMark(V q,int id,int c)
    {
        bool second=look.Variety==2;
        var kind=animal.Guest;
        if(id==Skull){
            V v=face.Inverse(q-head)/headSize;
            double x=Math.Abs(v.x),y=v.y,z=v.z;
            double front=Ease.Ramp(z,0,5);
            switch(kind){
                case GroveKind.Squirrel:{
                    // The pale eye ring and white muzzle expand in winter.
                    double ring=Ellipse(x-9.71,y-1.05,second?6.76:6.34,second?7.42:6.89);
                    double eye=Ease.Ramp(ring,1.23,.89)*Ease.Ramp(ring,.6,.78);
                    double chin=Ease.Ramp(y+.024*x*x,second?-1.3:-3.32,second?-4.86:-6.81);
                    double tint=Ease.Ramp(x,10.41,18.91)*Ease.Ramp(y,10,3);
                    c=Blend(c,patternPaint,front*tint*(second?.55:.21));
                    return Blend(c,bellyPaint,Math.Max(chin,eye*(second?.78:.53))*front*.88);
                }
                case GroveKind.Hedgehog:{
                    double disc=Ellipse(x-10.83,y+1.13,9.44,7.29);
                    double mask=Math.Min(disc,Ellipse(x,y+3.21,8.43,4.62));
                    double edge=Ease.Ramp(y+.029*x*x,9.31,13.42);
                    c=Blend(c,bellyPaint,front*.63*(1-edge));
                    return Blend(c,patternPaint,front*Ease.Ramp(mask,1.37,.69)*(second?.94:.23));
                }
                case GroveKind.Owl:{
                    // Streaks follow the brow ridge and frame a pale disc.
                    double disc=Ellipse(x-9.46,y+.84,9.87,11.72);
                    double outside=Ease.Ramp(disc,.82,1.19);
                    double rim=Ease.Ramp(disc,.78,.94)*Ease.Ramp(disc,1.31,1.04);
                    double cap=Ease.Ramp(y-.45*x,3.71,8.49);
                    double streak=ForestDashes(v.x+.18*y,y+.41*z,5.31,8.16);
                    c=Blend(c,patternPaint,outside*streak*(second?.3:.63));
                    c=Blend(c,bellyPaint,cap*streak*(second?.39:.7));
                    return Blend(c,patternPaint,front*rim*(second?.55:.78));
                }
                case GroveKind.Capybara:{
                    double patch=Ease.Ramp(x,7.46,16.57)*Ease.Ramp(y,4.8,-8.2);
                    double browBand=Ease.Ramp(y-.022*x*x,6.5,11.28);
                    c=Blend(c,patternPaint,browBand*(second?.58:.25));
                    c=Blend(c,bellyPaint,patch*(second?.28:.52));
                    return Blend(c,patternPaint,ForestStreak(v.x-.42*z,y,5.54,6.83,false)*.12);
                }
                case GroveKind.Panda:{
                    double dx=x-10.44,dy=y-.24;
                    double bib=Ellipse(.85*dx+.53*dy,.85*dy-.53*dx,7.72,10.93);
                    double patch=Ease.Ramp(bib,1.24,.83)*front;
                    int faceBase=Blend(fur,bellyPaint,Ease.Ramp(y,-2,-6));
                    if(second){
                        // An albino animal has a light face and no dark mask.
                        int warm=Blend(faceBase,peach,.36);
                        return Blend(faceBase,warm,patch*.43);
                    }
                    return Blend(faceBase,patternPaint,patch);
                }
                case GroveKind.Koala:{
                    double cheek=Ellipse(x-14.8,y+6.05,6.46,4.18);
                    double under=Ease.Ramp(y+.014*x*x,-3.91,-7.28);
                    double white=Math.Max(under,Ease.Ramp(cheek,1.41,.79));
                    c=Blend(c,bellyPaint,white*front*(second?.91:.65));
                    double flank=Ease.Ramp(x,12.45,18.39)*Ease.Ramp(y,-3,8);
                    return Blend(c,patternPaint,flank*(second?.51:.14));
                }
                case GroveKind.Deer:{
                    double browDot=Math.Min(Ellipse(x-12.8,y-7.23,3.54,1.92),Ellipse(x-7.24,y-11.87,1.64,1.77));
                    double bridge=Ease.Ramp(x,5.43,1.06)*Ease.Ramp(y,-4.38,3);
                    if(second && y>5.1)c=Blend(c,fur,Ease.Ramp(y,5.1,7.81));
                    c=Blend(c,patternPaint,bridge*(second?.63:.28));
                    return Blend(c,bellyPaint,Ease.Ramp(browDot,1.22,.6)*front*(second?.21:.89));
                }
                case GroveKind.Otter:{
                    double cheek=Ease.Ramp(y+.018*x*x,second?-1.77:.39,second?-4.41:-2.9);
                    c=Blend(c,bellyPaint,cheek*front);
                    if(!second)return c;
                    double fleck=Math.Min(Ellipse(v.x-7.65,y+5.6,1.89,1.61),Ellipse(v.x+11.37,y+6.72,2.31,1.74));
                    return Blend(c,patternPaint,Ease.Ramp(fleck,1.32,.68)*front);
                }
            }
            return c;
        }
        if(id==Trunk){
            V d=q-hips;
            double x=d.Dot(bodyAcr),s=d.Dot(bodyFwd),h=d.Dot(brow);
            double a=Math.Abs(x),f=s*invLen;
            switch(kind){
                case GroveKind.Squirrel:{
                    double pale=Ease.Ramp(h+.23*a,second?-.21:-4.75,second?-7.84:-10.61);
                    double back=Ease.Ramp(h,3,14)*Ease.Ramp(a,8.2,3.24);
                    int coatInk=Blend(fur,patternPaint,back*(second?.52:.24));
                    return Blend(coatInk,bellyPaint,pale);
                }
                case GroveKind.Owl:{
                    V v=body.Inverse(q-perchBreastOrigin);
                    double gate=Ease.Ramp(v.z,-4.3,3.6)*Ease.Ramp(v.y,15.1,8.4);
                    double stripe=ForestStreak(v.x-.10*v.y,v.y+.34*Math.Abs(v.x),7.1,second?11.6:9.6,true);
                    int plumage=Blend(c,patternPaint,gate*stripe*(second?.63:.86));
                    double fine=ForestDashes(v.x+.19*v.y,v.y,4.55,9.91);
                    return Blend(plumage,bellyPaint,fine*(1-gate)*.61);
                }
                case GroveKind.Capybara:{
                    double deck=Ease.Ramp(h,-7.13,13.72);
                    double grain=ForestStreak(x+.23*s,h+.91*s,5.43,7.61,false);
                    int coatInk=Blend(fur,patternPaint,deck*(second?.61:.37));
                    c=Blend(coatInk,bellyPaint,Ease.Ramp(h,-4.39,-13.32)*(second?.64:.81));
                    return Blend(c,patternPaint,grain*(second?.26:.20));
                }
                case GroveKind.Panda:{
                    double band=Ease.Window(f,.54,.82,1.01,1.22)*Ease.Ramp(h,-15,-6);
                    int cream=Blend(fur,bellyPaint,Ease.Ramp(h,-4,-11));
                    return Blend(cream,patternPaint,band*(second?.22:1));
                }
                case GroveKind.Koala:{
                    double patch=Math.Min(Ellipse(x-9.17,s-2.16,5.92,4.24),Ellipse(x+9.46,s-1.23,6.41,4.21));
                    patch=Math.Min(patch,Ellipse(x+1.31,s+3.86,4.93,2.85));
                    double rump=Ease.Ramp(patch,1.35,.68)*Ease.Ramp(h,2.45,8.72);
                    double collar=Ease.Ramp(h,-1,-9)*Ease.Ramp(f,.21,.92);
                    c=Blend(c,patternPaint,Ease.Ramp(h,1.3,15)*(second?.41:.13));
                    return Blend(c,bellyPaint,Math.Max(rump,collar));
                }
                case GroveKind.Deer:{
                    // Stagger both sides of the animal and fade the flank
                    // spots into a longer, darker winter coat.
                    double offset=s+.15*x;
                    double line=Ease.Ramp(h,7.4,13.71)*Ease.Ramp(a,5.7,1.05);
                    double spot=ForestDashes(offset,h+.006*s*s,9.01,8.41)*Ease.Ramp(a,2.1,7.2)*Ease.Ramp(h,-5,0);
                    int baseInk=Blend(fur,patternPaint,line*(second?.93:.68));
                    double ventral=Ease.Ramp(h,-4.14,-10.2)*Ease.Ramp(f,.09,.42);
                    return Blend(baseInk,bellyPaint,Math.Max(ventral,spot*(second?.13:.98)));
                }
                case GroveKind.Otter:{
                    double chin=Ease.Ramp(h+.22*a,-2.41,-6.88)*Ease.Ramp(f,second?.31:.18,.87);
                    c=Blend(c,bellyPaint,chin);
                    if(!second)return c;
                    double spots=ForestDashes(x+.29*s,s,8.88,8.6);
                    return Blend(c,patternPaint,spots*chin*.92);
                }
            }
        }
        if(kind==GroveKind.Squirrel && id>=Tail && id<=Tail+Segments){
            int index=id-Tail;
            double t=index/(double)Segments;
            V local=body.Inverse(q-tail[index]);
            double rim=Ease.Ramp(Math.Abs(local.x+.12*local.y),7.31,13.8);
            int down=Blend(fur,patternPaint,Ease.Ramp(t,.09,.69)*(second?.52:.32));
            int coatInk=Blend(down,bellyPaint,rim*(second?.46:.17));
            return Blend(coatInk,tipPaint,Ease.Ramp(t,second?.72:.81,.94));
        }
        if(kind==GroveKind.Hedgehog && (id==GDetail || id==GShade)){
            V u=body.Inverse(q-hips);
            double quills=ForestDashes(u.x-.46*u.z,u.y+.33*u.z,5.61,7.38);
            double set=ForestDashes(u.y+.41*u.x,u.z-.28*u.x,6.27,8.45);
            int spine=Blend(c,fur,set*(second?.37:.67));
            return Blend(spine,bellyPaint,quills*(second?.38:.83));
        }
        if(kind==GroveKind.Owl && id>=PerchCover && id<PerchTail){
            int side=id<PerchQuill?id-PerchCover:(id-PerchQuill)/6;
            double reach=(q-perchShoulder[side]).Dot(perchSpan[side]);
            double stria=Ease.Pulse(reach,.27,.074)+Ease.Pulse(reach,.72,.08);
            return Blend(c,patternPaint,Math.Min(1,stria)*(second?.48:.83));
        }
        if(kind==GroveKind.Koala && id==GCoat){
            V u=face.Inverse(q-head)/headSize;
            double edge=Ease.Ramp(Math.Abs(u.x),20.6,28.73);
            return Blend(c,bellyPaint,edge*(second?.86:.5));
        }
        if(kind==GroveKind.Panda && second && (id==GDetail || (id>=Leg && id<Tip+4 && look[4]==0)))
            return Blend(c,bellyPaint,.74);
        return c;
    }

    // Narrow tapering guard hairs on the capybara, broader chevron-tipped
    // shafts over the breast of an owl. Vary the spacing and tilt by row.
    static double ForestStreak(double x,double y,double dx,double dy,bool feather)
    {
        double b=y/dy,row=Math.Floor(b);
        double a=x/dx+.47*row,cell=Math.Floor(a);
        double seed=Ease.Fraction(row*.618+cell*.354);
        double v=b-row-.48+.12*(seed-.5);
        double u=Math.Abs(a-cell-.4-.2*seed+v*(seed-.5)*.51);
        double gate=Ease.Ramp(Math.Abs(v),.42,.23+.06*seed);
        double stem=Ease.Ramp(u,feather?.174:.127,.017)*gate;
        if(!feather)return stem*(.43+.57*seed);
        double bar=Ease.Ramp(Math.Abs(v+.09-.52*u),.163,.022)*Ease.Ramp(u,.396,.17);
        return Math.Max(stem,bar*.86);
    }

    // Elliptical flecks with offset centres and unequal widths. The small
    // coordinate skew varies the silhouette without a per-pixel noise texture.
    static double ForestDashes(double x,double y,double dx,double dy)
    {
        double row=Math.Floor(y/dy);
        double a=x/dx+.47*row,cell=Math.Floor(a);
        double seed=Ease.Fraction(row*.618+cell*.354);
        double u=Ease.Fraction(a)-.41-.17*seed;
        double v=Ease.Fraction(y/dy)-.53+.08*seed;
        double edge=u*u/(.038+.035*seed)+v*v/(.118-.053*seed);
        return Ease.Ramp(edge,1.33,.53);
    }
}
