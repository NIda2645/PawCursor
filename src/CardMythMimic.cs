#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    double TreasurePop()
    {
        double u=Ease.Fraction(cubTime*.207);
        return cubShow*Ease.Window(u,.189,.277,.397,.534);
    }

    // Each slat wraps around all four walls. The small bevels and hinges
    // keep their thickness even when the chest turns to face away.
    void ChestSlat(V center,Axes a,double width,double depth,double r,int dye)
    {
        for(int s=-1;s<=1;s+=2){
            V left=center+a.Project(-width,0,s*depth);
            V right=center+a.Project(width,0,s*depth);
            Line3(left,right,r,dye);
            Line3(center+a.Project(s*width,0,-depth),center+a.Project(s*width,0,depth),r,dye);
            Round(left,r,dye);Round(right,r,dye);
        }
    }
    void ChestBoard(V center,Axes a,double width,double depth,int dye)
    {
        for(int i=-4;i<=4;i++){
            V plank=center+a.nose*(depth*i*.25);
            Line3(plank-a.side*width,plank+a.side*width,2.63,dye);
        }
    }

    void FlyingChest()
    {
        double t=cubTime,u=Ease.Fraction(t*.207),shake=Math.Sin(t*5.36)*cubWake;
        double pop=TreasurePop();
        double chomp=.18*Ease.Pulse(u,.228,.057)*cubShow+.11*Math.Sin(t*14.1)*pop;
        double open=Ease.Limit(.22*cubWake+.08*shake+.88*pop+chomp+.43*p.mouth);
        V box=V.Mix(hips,head,.37);
        Axes a=body.Turn(.56*p.look.x,.58*p.look.y,.81*p.look.z);
        V joint=box+a.Project(0,2.11,-15.23);
        Axes top=a.Turn(0,-.51*open,0);
        V lid=joint+top.nose*15.23;
        ChestBoard(box-a.up*15.36,a,22.43,15.21,CubMark);
        ChestBoard(box-a.up*.42,a,22.43,15.21,CubDark);
        for(int j=0;j<3;j++)
            ChestSlat(box+a.up*(-12.21+4.52*j),a,22.71,15.37,3.12,CubFur);
        ChestSlat(box-a.up*15.62,a,22.71,15.71,3.06,CubGold);
        ChestSlat(box-a.up*.68,a,22.91,15.93,2.85,CubGold);
        ChestBoard(lid+top.up*1.15,top,22.29,15.17,CubDark);
        for(int j=0;j<4;j++)
            ChestSlat(lid+top.up*(4.32+4.39*j),top,22.73,15.42-.35*j,3.11,CubFur);
        ChestBoard(lid+top.up*17.64,top,22.48,13.61,CubFur);
        ChestSlat(lid+top.up*18.41,top,22.24,13.74,2.78,CubGold);
        ChestSlat(lid+top.up*2.01,top,22.57,15.77,2.86,CubGold);
        V lockFace=box+a.Project(0,-7.32,18.94);
        Oval(lockFace,a,7.67,7.42,3.21,CubMilk);
        Oval(lockFace+a.nose*1.31,a,6.13,6.17,2.93,CubGold);
        Round(lockFace+a.Project(0,1.67,3.83),2.19,CubDark);
        Line3(lockFace+a.nose*3.81,lockFace+a.Project(0,-3.29,3.91),1.46,CubDark);
        V nose=lid+top.Project(0,5.62,18.23);
        Oval(nose,top,3.11,2.27,1.71,CubMark);
        Round(nose+top.Project(-.92,1.12,1.39),.87,CubShine);
        CubEyes(lid,top,9.32,10.87,18.72,.04,5.63);
        for(int s=-1;s<=1;s+=2){
            for(int side=-1;side<=1;side+=2){
                V bottom=box+a.Project(19.44*s,-15.58,15.82*side);
                Line3(bottom,bottom+a.up*15.33,3.63,CubGold);
                V brace=lid+top.Project(19.44*s,1.91,15.76*side);
                Line3(brace,brace+top.up*14.56,3.59,CubGold);
                Round(brace+top.Project(0,8.11,3.33*side),1.38,CubMilk);
                Round(bottom+a.Project(0,7.32,3.44*side),1.34,CubMilk);
                V foot=bottom+a.Project(0,-3.47,-1.4*side);
                Oval(foot,a,4.52,3.73,4.71,CubMark);
            }
            V belt=lid+top.Project(19.44*s,18.41,0);
            Line3(belt-top.nose*14.41,belt+top.nose*14.41,3.77,CubGold);
            V cheek=lid+top.Project(14.19*s,5.29,18.77);
            Oval(cheek,top,2.71,1.38,1.04,CubAccent);
            V tooth=lid+top.Project(12.19*s,1.24,16.71);
            Tuft(tooth,tooth-top.up*3.22,tooth+top.Project(-1.42*s,-6.28,2.32),3.01,.21,.69,CubShine);

            double flap=Math.Sin(t*7.63+1.07*pop)*cubWake;
            double folded=Ease.Limit(p.stretch+Math.Abs(p.groom)+p.slapL+p.slapR);
            V hinge=box+a.Project(22.94*s,.28,-2.82);
            V wrist=hinge+a.Project(11.47*s,6.61+5.33*flap,-3.06);
            wrist=V.Mix(wrist,paws[s>0?0:1],folded);
            Line3(hinge,wrist,6.07,CubTip);
            for(int j=0;j<4;j++){
                V root=V.Mix(wrist,hinge,j*.22);
                V tip=root+a.Project(s*(21.53-1.51*j+3.46*pop),
                    13.71-7.04*j+10.48*flap,-5.13-2.56*j);
                tip=V.Mix(tip,wrist,folded*.94);
                Petal(root,tip,a.nose,5.61,3.15,CubBib);
                Petal(root+a.nose*2.11,V.Mix(root,tip,.58)+a.nose*2.11,a.nose,4.27,2.08,CubTip);
                if(j==0){if(s>0)cubFleckA=tip;else cubFleckB=tip;}
            }
            Round(hinge,6.19,CubMark);
            Round(hinge+a.nose*2.1,4.86,CubGold);
        }
        if(open>.19){
            V tongue=box+a.Project(0,2.13,11.34+4.11*open);
            Oval(tongue,a,9.86,1.89+1.94*open,6.71,CubAccent);
            Oval(tongue+a.Project(0,1.52,4.08),a,7.42,1.69,3.71,CubWarm);
        }
        for(int j=0;j<4;j++){
            double f=(u-.225-.032*j)/.242;
            if(f<=0||f>=1)continue;
            double size=Math.Sin(Math.PI*f)*5.73*cubShow;
            if(size<.28)continue;
            int s=j%2==0?1:-1;
            V coin=box+a.Project(s*(13.47+44.15*f),3.47+(143-11.7*j)*f*(1-f),20.13+5.11*f);
            Axes spin=a.Turn(f*12.73+.53*j,.31,.71*s);
            Oval(coin,spin,size,size,.27*size,CubGold);
            for(int side=-1;side<=1;side+=2){
                V disk=coin+spin.nose*(size*.22*side);
                Oval(disk,spin,size*.78,size*.78,.12*size,CubMilk);
                CubStar(disk+spin.nose*(size*.15*side),spin,size*.47,CubGold);
            }
        }
        CubCrown(lid+top.Project(0,20.91,2.14),top,1.06);
        CubNeck(box-a.up*11.27,a,25.87,1.08);
    }
}
#endif
