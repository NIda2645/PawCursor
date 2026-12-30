#if PAW_CARD_LAB
using System;

// Buddy models own their whole 3D surface. Their material numbers overlap
// the stock snake segments, which never occur in this render path.
internal sealed partial class Cat
{
    int tide;
    const int TBody=120,TSkull=121,TFur=122,TBib=123,TMark=124,TEye=125,
        TFoot=126,TQuill=127,TBill=128,TDark=129,TWhite=130,TGlint=131,
        TShade=132,TWarm=133,TSun=134,TIce=135,TRose=136,TRed=137,
        TTeal=138,TOcean=139,TTip=140,TJet=141,TLight=142,TCoral=143,
        TCream=144,TSand=145,TSky=146,TSteel=147,TViolet=148,TPlum=149,
        TOrange=150,TFoam=151,TGold=152,TMint=153,THoney=154;
    readonly int[] tidePaint=new int[THoney-TBody+1];
    V tideCrown,tideRibs,tideMass,tideNeck;
    Axes tideRibFrame,tideBand;
    double tideRadius,tideFlight,tideWake,tideWave,tideDraw;
    bool TideLong {get{return tide==CardTide.Flamingo||tide==CardTide.Crane;}}
    bool TideFossil {get{return tide>=CardTide.Rex&&tide<=CardTide.Ankylo;}}
    bool TideFlight {get{return tide<=CardTide.Puffin||tide>=CardTide.Hummer&&tide<=CardTide.Pelican;}}
    void TideSolve(){
        squish=Ease.Bound(1+(p.scale-1)*.72,.82,1.18);
        wide=1/Math.Sqrt(squish);
        tideWake=Ease.Limit(1-Math.Max(p.tuck,p.snooze));
        tideDraw=Ease.Limit(Math.Max(p.slapL,p.slapR));
        if(!CardTide.Swims(tide))tideOwner=0;
        if(tide!=CardTide.Cobra)cobraLive=false;
        if(TideFossil)TideFossilPose();else if(TideFlight)TideBirdPose();else TideWaterPose();
        body=Axes.Camera.Turn(p.yaw,p.pitch,p.roll);
        center=Axes.Camera.Transform(p.offset+V.Y*p.pivot);
        hips=Place(p.hips);chest=Place(p.chest);head=Place(p.head);
        face=body.Turn(p.look.x,p.look.y,p.look.z);
        headSize=tideCrown.y/16;
        V delta=p.chest-p.hips;
        length=Math.Max(1,delta.Length);forward=delta.Unit(V.Z);
        across=V.Y.Cross(forward).Unit(V.X);back=forward.Cross(across).Unit(V.Y);
        stand=Ease.Ramp(forward.y,.13,.76);
        double floor=p.offset.y;
        double lift=Math.Max(0,Math.Max(floor+TideHeight(face,tideCrown)-head.Dot(Axes.Camera.up),
            floor+7.5-Math.Min(hips.Dot(Axes.Camera.up),chest.Dot(Axes.Camera.up))));
        if(lift>0){
            var shift=Axes.Camera.up*lift;
            center+=shift;hips+=shift;chest+=shift;head+=shift;
        }
        for(int i=0;i<4;i++){
            V toe=Place(p.Foot(i));
            if(i>=2&&TideFlight)toe+=Axes.Camera.up*1.7;
            paws[i]=pawCenters[i]=TideLift(toe,1.5);
            mounts[i]=i<2?chest:hips;knees[i]=V.Mix(mounts[i],paws[i],.5);
            pawAxes[i]=body;
        }
    }
    V TideLift(V q,double clearance){
        if(CardTide.Swims(tide))clearance+=3.26;
        return q+Axes.Camera.up*Math.Max(0,clearance-q.Dot(Axes.Camera.up));
    }
    static double TideHeight(Axes a,V r){
        var normal=a.Inverse(Axes.Camera.up);
        return new V(normal.x*r.x,normal.y*r.y,normal.z*r.z).Length;
    }
    void TideOval(V q,Axes frame,V radii,int dye){
        Oval(TideLift(q,TideHeight(frame,radii)),frame,radii.x,radii.y,radii.z,dye);
    }
    void TideBuild(){
        yarnRadius=0;
        TideColours();
        tideNeck=V.Mix(chest,head,.25);
        tideRadius=16;
        tideBand=body;
        if(TideFossil)TideFossilBody();else if(TideFlight)TideBird();else TideWater();
        if(CardTide.Swims(tide))TideNoFootShadows();
        TideWear();TideToy();
    }
    void TideOrb(V point,Axes frame,double r,int rim){
        double open=Ease.Limit(p.open*(1-.93*p.happy));
        Round(point,r,rim);
        if(open<.2){
            V a=point+frame.Project(-r*.72,0,r*.92);
            V b=point+frame.Project(r*.72,0,r*.92);
            TideTube(a,(a+b)*.5+frame.up*(r*.53),b,.84,.84,TJet,8);
            return;
        }
        V eye=point+frame.Project(.54*p.gazeX,.36*p.gazeY,r*.54);
        TideOval(eye,frame,new V(r*.84,r*.88*open,r*.74),TEye);
        eye+=frame.nose*(r*.26);
        TideOval(eye,frame,new V(r*.69,r*.69*open,r*.57),TJet);
        if(open>.39){
            Round(eye+frame.Project(-r*.27,r*.29,r*.43),r*.211,TGlint);
            Round(eye+frame.Project(r*.19,-r*.18,r*.51),r*.102,TGlint);
        }
    }
    void TideWear(){
        double k=Ease.Bound(headSize,.59,1.16);
        bool lobster=tide==CardTide.Lobster;
        bool stalks=tide==CardTide.Fiddler||tide==CardTide.Mudskipper||lobster;
        bool brow=tide==CardTide.Croc||tide==CardTide.HornedFrog||tide==CardTide.Dragonfly;
        if(look.CardHead>0&&look.CardHead<=CardWear.HeadCount){
            // Leave room for raised eyes as the head pitches forward.
            double rear=lobster?-2.7:stalks?-4.2:brow?-2.45:tideCrown.z*.28;
            double high=lobster?tideCrown.y+.38:tideCrown.y*(brow?.99:.95);
            V crown=head+face.Project(0,high,rear);
            if(stalks||brow)k*=lobster||brow?.93:.78;
            double floor=crown.Dot(Axes.Camera.up);
            k*=.55+.45*Ease.Ramp(floor,8,18);
            DressHead(new WearFrame(this,crown,face.Turn(0,.04,0),k),look.CardHead);
        }else if((stalks||brow)&&look.Hat==HatType.Ribbon){
            // A temple ribbon vanishes behind a raised eye. Tie it at
            // the centre of the head between the stalks instead.
            V knot=head+face.Project(0,tideCrown.y+2.28,stalks&&!lobster?-2.66:1.6);
            BowTie(knot,face.Turn(0,.07,-.11),.86*k,true);
        }else if(look.Hat==HatType.Ribbon&&tide==CardTide.Manta){
            BowTie(head+face.Project(2.23,9.27,7.16),face.Turn(.03,.05,-.18),.67,true);
        }else if(look.Hat==HatType.Leaf&&(stalks&&!lobster||tide==CardTide.Bobtail||tide==CardTide.Manta)){
            // The stalked eyes need a rear stem. Bring it forward above
            // the squid's domed mantle or the ray's low, broad disc.
            V at=head;
            double scale=headSize;
            bool ray=tide==CardTide.Manta;
            V root=head+face.Project(0,tideCrown.y-1.3,stalks?-1.6:4.81);
            double z=stalks?(tide==CardTide.Fiddler?-7.8:-4.7):(ray?6.2:8.73);
            V bud=head+face.Project(0,tideCrown.y+(stalks?5.4:ray?3.31:4.61),z);
            Line3(root,bud,1.12*k,HatDark);
            if(ray)headSize=.78;
            head=bud-face.Project(0,16.25*headSize,6.4*(IsWild?headSize:1));
            try{Headwear();}finally{head=at;headSize=scale;}
        }else if(tide==CardTide.Mudskipper&&(look.Hat==HatType.Beret||look.Hat==HatType.Knit)){
            // Seat the classic brim behind the eyes as they rise and retract.
            V at=head;
            head+=face.Project(0,1.83,-4.96);
            try{Headwear();}finally{head=at;}
        }else if(look.Hat!=HatType.None)Headwear();
        if(look.CardNeck==0&&look.Collar==CollarType.None)return;
        bool flank=tide==CardTide.Dolphin||tide==CardTide.Humpback||tide==CardTide.Narwhal||
            tide==CardTide.Clownfish||tide==CardTide.Sunfish||tide==CardTide.Hammerhead||
            tide==CardTide.Manatee||tide==CardTide.Croc||lobster;
        if(flank){
            // These bands wrap a horizontal body. Keep the pin on the
            // same shoulder throughout a turn, clear of the dorsal fin.
            V forward=tideBand.up*(-1);
            V lateral=body.side.Reject(forward).Unit(body.side);
            tideBand=new Axes(lateral,forward,forward.Cross(lateral));
        }
        // Keep the band in front of the high, moving shoulder joints.
        if(tide==CardTide.Croc){
            tideRadius+=1.71;
            tideNeck+=body.nose*1.67-body.up*.58;
        }
        double small=Math.Min(1,tideRadius/17.9);
        if(look.CardNeck>0&&look.CardNeck<=CardWear.NeckCount)
            CardNeckwear(tideNeck,tideBand,tideRadius,small,flank);
        else if(look.Collar!=CollarType.None){
            // The original bell hangs from the trailing edge of the band.
            // Secure it to the leading edge on swimmers with wide fins.
            bool bell=look.Collar==CollarType.Bell;
            bool whale=tide==CardTide.Dolphin||tide==CardTide.Humpback||tide==CardTide.Narwhal;
            double turn=1.09;
            if(lobster){
                turn=2.11;tideRadius+=1.16;tideNeck+=body.nose*1.15;
            }else if(tide==CardTide.Croc)turn=1.41;
            else if(tide==CardTide.Hammerhead){
                turn=.24;tideRadius+=.86;tideNeck-=body.up*1.29;
            }else if(bell&&tide==CardTide.Seahorse){
                // The narrow throat is set back from the rounded chest.
                tideBand=tideBand.Turn(.23,0,0);
                tideRadius+=1.29;tideNeck+=body.nose*4.62-body.up*.91;
            }else if(bell&&tide==CardTide.Manatee){
                // Clip the bell ahead of the flipper as it rubs the cheek.
                turn=.74;tideRadius+=1.81;tideNeck-=body.up*2.01;
            }else if(whale){
                if(tide==CardTide.Humpback)tideRadius+=.83;
                if(bell)turn=.82;
            }
            Axes ring=flank?tideBand.Turn(turn,0,0):tideBand;
            if(bell&&(whale||tide==CardTide.Hammerhead||tide==CardTide.Manatee))ring=new Axes(ring.side*(-1),ring.up*(-1),ring.nose);
            ClassicNeck(tideNeck,ring,tideRadius,small,bell,false);
        }
    }
    void TideRibbon(V start,V end,V spread,double width,double depth,int dye){
        V d=end-start;
        V axis=d.Unit(body.nose);
        V lateral=spread.Reject(axis).Unit(body.side.Reject(axis).Unit(body.up));
        Axes a=new Axes(lateral,lateral.Cross(axis),axis);
        TideOval((start+end)*.5,a,new V(width,depth,.5*d.Length+.91),dye);
    }
    void TideTube(V a,V b,V c,double r,double s,int dye,int n){
        for(int i=0;i<=n;i++){
            double t=i/(double)n,radius=Ease.Mix(r,s,t);
            Round(TideLift(V.Quad(a,b,c,t),radius),radius,dye);
        }
    }
}
#endif
