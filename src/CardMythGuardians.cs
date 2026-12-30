#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // Draw a small bell with a hinged cap. Its weight always hangs toward
    // the floor, even when the tail carrying it folds across a sleeping cub.
    V CubBell(V hook,double swing,double size)
    {
        var ring=Axes.Camera.Turn(0,0,swing);
        V q=AboveFloor(hook-ring.up*9.46*size,5.4*size);
        Line3(hook,q,1.35*size,CubMark);
        Round(q+ring.up*3.8*size,2.42*size,CubWarm);
        Round(q,5.38*size,CubGold);
        Oval(q+ring.up*.08,ring,5.86*size,1.15*size,5.82*size,CubMilk);
        Round(q+ring.Project(0,-2.57,4.46)*size,1.23*size,CubMark);
        Line3(q+ring.Project(0,-2.89,4.37)*size,q+ring.Project(0,-4.98,2.01)*size,.61*size,CubMark);
        return q;
    }

    void SnowTiger()
    {
        double t=cubTime,wave=cubWake*Math.Sin(t*2.37),shake=cubShow*Math.Sin(t*11.5);
        for(int side=-1;side<=1;side+=2){
            // A short swept ruff, with two dark stripes on each shoulder.
            V cheek=CubHead(side*15,-4,.48);
            for(int j=0;j<3;j++){
                V end=CubHead(side*(25.8-1.7*j),-1.5-4.89*j,.42);
                Tuft(cheek,CubHead(21*side,-7,-2),end,4.66,1.52,.96,j==1?CubMark:CubFur);
            }
            V origin=V.Mix(chest,hips,.33);
            for(int i=0;i<2;i++){
                V q=origin+body.Project(side*(12.4+i),4.2-i*6,-3.3);
                Tuft(q+body.up*4,q+body.Project(side*4,-1,4),
                    q+body.Project(side*1.6,-4,7.4),3,.36,1.16,CubMark);
            }
            V ankle=pawCenters[side==1?0:1];
            Round(AboveFloor(ankle+body.up*4.7,5.3),5.35,CubMark);
        }
        double wake=.21+.79*cubWake;
        V tailRoot=hips+body.Project(0,.6,-12);
        V bend=tailRoot+body.Project(52+wave*6,-16,-17);
        V top=tailRoot+body.Project(45+wave*6+shake*5,9+25*wake+9*cubShow,-12+wave*8);
        V tip=top+body.Project(-13.86+2.35*wave+4.3*shake,2+5*wave,6.27);
        for(int k=0;k<=46;k++){
            double u=k/46.0;
            V q=u<.78?V.Quad(tailRoot,bend,top,u/.78):
                V.Quad(top,top+body.Project(-1,11,0),tip,(u-.78)/.22);
            double r=6.16-1.15*u;
            Round(AboveFloor(q,r),r,(int)(u*11.2)%2==0?CubFur:CubMark);
        }
        Round(tip,5.26,CubTip);
        cubFleckA=CubBell(tip,.21*wave+.62*cubShow*Math.Sin(t*11.5-.87),1.16);
        cubFleckB=cubFleckA+body.side*6;
    }

    void Lotus(V root,Axes basis,double scale,double open)
    {
        for(int i=0;i<7;i++){
            double a=Ease.Tau*i/7;
            V dir=basis.nose*Math.Cos(a)+basis.side*Math.Sin(a);
            V end=root+(dir*(4+4.78*open)+basis.up*(9.4-6.2*open))*scale;
            Petal(root,end,dir-basis.up,3.38*scale,1.69*scale,CubAccent);
            Petal(root+dir*1.5*scale,end+dir*.4*scale+basis.up*.41*scale,
                dir-basis.up,1.01*scale,1.96*scale,CubShine);
        }
        Round(root+basis.up*3.54*scale,3.25*scale,CubGold);
    }

    void LotusTortoise()
    {
        double t=cubTime;
        // A domed carapace with a scalloped rim and individual jade scutes.
        V shell=V.Mix(hips,chest,.35)+body.up*5;
        Oval(shell,body,21.6,8.3,24.8,CubBib);
        Oval(shell+body.up*4,body,21.48,15.88,24.22,CubMark);
        for(int i=0;i<9;i++){
            double a=i*Ease.Tau/9;
            var basis=body.Turn(a,0,0);
            V dir=body.Project(Math.Sin(a),0,Math.Cos(a)*1.12);
            V center=shell+dir*16.22+body.up*13.31;
            Oval(center,basis.Turn(0,.64,0),6.42,3.4,7.5,i%3==0?CubFur:CubTip);
            Oval(shell+dir*20+body.up*4,basis,5.9,3.34,3.84,CubTip);
            Round(center+basis.up*2.65+basis.nose*3.54,1.93,CubGold);
        }
        Oval(shell+body.up*18.63,body,10,3.44,11,CubFur);
        V stem=shell+body.up*19.58;
        for(int i=-1;i<=1;i+=2){
            var tilt=body.Turn(i*.41,0,i*.16);
            V leaf=stem+body.Project(i*8,2.4,-3.7);
            Oval(leaf,tilt,7.68,2.22,5.72,CubMint);
            V cheek=CubHead(16*i,-7.5,14.2);
            Round(cheek,1.8,CubAccent);
        }
        Lotus(stem+body.up*3.12,body,1.14,.29+.71*cubShow);
        // One serpent winds around the shell, following the lotus with its
        // own gaze and a quick tongue flick. It curls back for a nap.
        double sway=3.55*Math.Sin(t*2.83)*cubWake;
        V start=shell+body.Project(-13,5,-15);
        V basePt=shell+body.Project(21,10,-6);
        V chin=shell+body.Project(20+sway+7*cubShow,7+16*cubWake+14*cubShow,3+4.7*cubShow);
        Tuft(start,shell+body.Project(17,8,-38),basePt,3.54,.63,4.1,CubMint);
        Tuft(basePt,basePt+body.Project(13+.4*sway,10,3),chin,4.35,0,3.75,CubMint);
        Axes gaze=body.Turn(-.48+.025*sway,-.12-.1*cubShow,-.14);
        Oval(chin,gaze,7.69,6.43,7.94,CubMint);
        Oval(chin+gaze.Project(0,-2.44,2.56),gaze,6.68,3.8,6.17,CubBib);
        double live=(1-Ease.Pulse(Ease.Fraction(t*.42),.66,.044))*cubWake;
        for(int s=-1;s<=1;s+=2){
            V eye=chin+gaze.Project(3.83*s,.76,6.68);
            Oval(eye,gaze,1.53,.48+1.4*live,1.05,CubMark);
            if(live>.6)Round(eye+gaze.Project(-.35,.73,1),.59,CubShine);
            Round(chin+gaze.Project(s*5.1,-1.26,5.41),1.29,CubAccent);
        }
        double lick=Ease.Pulse(Ease.Fraction(t*.62),.94,.115)*cubWake;
        if(lick>.03){
            V lip=chin+gaze.Project(0,-2.47,8.31);
            Line3(lip,lip+gaze.Project(-1,-1.83,5.55)*lick,.67,CubAccent);
        }
        cubFleckA=chin+gaze.side*8;cubFleckB=stem-body.side*8;
    }
}
#endif
