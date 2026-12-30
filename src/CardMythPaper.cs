#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Thin overlapping ribs fill a triangular fold. Both back and front
    // are proper depth-tested surfaces with visible paper thickness.
    void FoldFacet(V a,V b,V c,int ink,double thick)
    {
        a=AboveFloor(a,thick);b=AboveFloor(b,thick);c=AboveFloor(c,thick);
        int n=(int)Ease.Bound(Math.Max((a-b).Length,(a-c).Length)/thick,4,42);
        for(int i=0;i<=n;i++){
            double u=i/(double)n;
            Line3(V.Mix(b,a,u),V.Mix(c,a,u),thick,ink);
        }
    }

    void FoldedCrane()
    {
        double t=cubTime;
        double open=Ease.Smooth(cubShow);
        double flight=Ease.Limit(p.cradle.z);
        double sway=cubWake*Math.Sin(3.31*t);
        V prow=V.Mix(chest,hips,.46)+body.Project(0,1.26,17.28);
        V stern=hips+body.Project(0,1.41,-21.62);
        V keel=hips+body.Project(0,-11.43,2.1);
        V ridge=chest+body.Project(0,5.71,-5.51);
        V tailTip=stern+body.Project(3.64*sway,20+5.62*sway,-21.12);
        Oval(V.Mix(chest,hips,.42),body,13.94,14.61,13.98,CubBib);
        for(int s=-1;s<=1;s+=2){
            // A pointed hull and tail. Each wing opens around a high
            // crease with the reverse side of the paper showing underneath.
            int i=s==1?0:1;
            V corner=V.Mix(hips,chest,.46)+body.Project(16.77*s,2.43,-3.24);
            FoldFacet(corner,prow,ridge,CubFur,1.76);
            FoldFacet(corner,keel,prow,CubBib,1.76);
            FoldFacet(corner,keel,stern,CubTip,1.76);
            FoldFacet(corner,ridge,stern,CubFur,1.76);
            FoldFacet(tailTip,corner,stern,CubBib,1.43);
            FoldFacet(tailTip,corner,ridge,CubFur,1.47);
            V point=V.Mix(corner,tailTip,.73);
            FoldFacet(tailTip,point,V.Mix(stern,tailTip,.59),CubTip,1.82);
            V hinge=V.Mix(corner,ridge,.26);
            double lift=open*(.62+.38*Math.Sin(t*6.12));
            V wing=Place(p.Foot(i));
            double lat=Ease.Bound((wing-chest).Dot(body.side)*s,15,47);
            V wingTip=chest+body.Project((lat+14.93+8.04*lift)*s,20.76+16.43*lift+3.41*sway,-24.61+5.62*lift);
            V glide=wing+body.Project(4.82*s,7.83,-8.16);
            double pivot=Ease.Limit(flight+Math.Abs(p.groom)+p.slapL+p.slapR+p.stretch);
            wingTip=V.Mix(wingTip,glide,pivot);
            V back=V.Mix(stern,corner,.43)+body.Project(4.95*s,-3.08,-7.61);
            V edge=corner+body.Project(4.18*s,-7.46,10.43);
            V fold=V.Mix(edge,back,.52)+body.Project(6.13*s,2.41,0);
            FoldFacet(wingTip,edge,fold,CubShine,1.37);
            FoldFacet(wingTip,fold,back,CubBib,1.37);
            FoldFacet(wingTip,edge,hinge,CubFur,1.37);
            FoldFacet(wingTip,hinge,back,CubTip,1.37);
            V edgeLift=(edge-wingTip).Cross(fold-wingTip).Unit(body.nose);
            if(edgeLift.Dot(body.nose)<0)edgeLift*=(-1);
            FoldFacet(wingTip+edgeLift,V.Mix(edge,wingTip,.72)+edgeLift,
                V.Mix(fold,wingTip,.47)+edgeLift,CubTip,1.51);
            Line3(wingTip,fold,1.62,CubGold);
            Line3(wingTip,back,1.47,CubTip);
            if(s==1)cubFleckA=wingTip;else cubFleckB=wingTip;
            V foot=AboveFloor(paws[i+2]+body.Project(0,-2.72,2.12),2.62);
            Line3(hips+body.side*(s*7.78),foot,2.08,CubMark);
            for(int k=-1;k<=1;k++){
                V toe=AboveFloor(foot+body.Project(k*4.68,-.68,7.82-1.61*Math.Abs(k)),1.64);
                Line3(foot,toe,1.56,CubTip);
            }
        }
        V neck=V.Mix(chest,head,.56);
        Tuft(chest,neck-body.nose*6.67,head,9.77,-2.11,8.12,CubFur);
        Oval(head,face,18.76,15.41,15.84,CubFur);
        Oval(head+face.Project(0,-3.46,3.15),face,18.21,12.11,13.28,CubShine);
        CubEyes(head,face,8.73,1.06,14.96,.48,4.21);
        V bill=head+face.Project(0,-5.36,28.17);
        V basePt=head+face.Project(0,-1.22,15.87);
        V low=head+face.Project(0,-8.71-1.74*p.mouth,15.74);
        for(int s=-1;s<=1;s+=2){
            V lip=head+face.Project(s*5.28,-4.76,15.39);
            FoldFacet(bill,basePt,lip,CubGold,1.04);
            FoldFacet(bill,lip,low,CubWarm,1.06);
            V cheek=head+face.Project(s*12.94,-3.63,12.93);
            Oval(cheek,face.Turn(s*.68,-.08,0),3.66,2.29,1.32,CubTip);
        }
        V cap=head+face.Project(0,13.19,-2.87);
        Oval(cap,face.Turn(0,.18,0),9.56,3.61,8.18,CubTip);
        if(!CubHat)CubStar(cap+face.Project(0,1.53,7.36),face,3.6,CubGold);
        CubCrown(cap+face.Project(0,2.54,6.51),face,.98);
        CubNeck(head+face.Project(0,-13.26,1.9),face,15.81,.84);
        // Fold back the sealed flap and raise a little illustrated note.
        Axes letter=body.Turn(.03,-.24,.21+.046*sway);
        V center=prow+body.Project(0,-3.39,3.47);
        V left=center+letter.Project(-11.31,7.11,0);
        V right=center+letter.Project(11.31,7.11,0);
        V l=center+letter.Project(-11.31,-7.11,0),r=center+letter.Project(11.31,-7.11,0);
        FoldFacet(l,r,right,CubAccent,1.13);FoldFacet(right,l,left,CubAccent,1.11);
        V nose=center+letter.Project(0,1.51,1.43);
        FoldFacet(nose,l,r,CubShine,1.23);
        var lid=letter.Turn(0,open*2.97,0);
        V flap=center+letter.Project(0,7.11,1.36)-lid.up*9.13;
        FoldFacet(flap,left,right,CubBib,1.26);
        Round(flap+lid.nose*1.16,2.75,CubTip);
        if(open>.21){
            V note=center+letter.Project(0,6.11+1.03*open,3.11);
            CubStar(note,letter,4.63*open,CubGold);
        }
        headSize=1.02;
    }
}
#endif
