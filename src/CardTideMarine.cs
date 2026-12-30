#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    void TideWhale(){
        bool huge=tide==CardTide.Humpback;
        double size=huge?1.17:1;
        double wave=(.38+.62*tideSwim)*tideWake;
        double swing=Math.Sin(tideWave-1.86);
        V axis=(head-hips).Unit(body.nose);
        V x=body.side.Reject(axis).Unit(body.side);
        Axes frame=new Axes(x,x.Cross(axis),axis);
        V mass=V.Mix(hips,head,.34);
        TideRib(mass,frame,17.13*size,16.58*size,24.8);
        TideOval(head,face,tideCrown,TSkull);
        // The round jaw extends below the spine, especially on the humpback.
        tideNeck=V.Mix(mass,head,.59)-frame.up*(huge?2.78:1.62);
        tideRadius=17.21*size+(huge?1.82:1.07);
        tideBand=frame.Turn(0,-1.46,0).Turn(-1.19,0,0);

        // The flukes hinge at the narrowest part of the tail stock.
        V start=mass-frame.nose*11.2;
        V tip=start+frame.Project(3.81*swing*wave,3.12+13.83*swing*wave,-29.87);
        V arc=V.Mix(start,tip,.52)+frame.up*(wave*7.21*Math.Sin(tideWave-.34));
        for(int j=0;j<=15;j++){
            double t=j/15.0;
            double w=size*(4.11+10.83*(1-t)*(1-t));
            TideOval(V.Quad(start,arc,tip,t),frame,new V(w,w*1.07,4.91),t<.17?TFur:TShade);
        }
        var fluke=frame.Turn(0,.55*wave*Math.Cos(tideWave-1.49),.14*swing);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<=9;j++){
                double u=j*.1;
                double width=1.23+6.53*Math.Sin(Math.PI*(.19+.79*u));
                V q=tip+fluke.Project(s*(1.15+18.9*u)*size,2.5*u*u,-2.18-7.75*u*u);
                TideOval(q,fluke,new V(2.87,2.86-1.56*u,width),TQuill);
            }
            // Humpbacks paddle with unusually long, pale knobbled flippers.
            double stroke=Math.Sin(tideWave+.86+s*.24);
            V joint=mass+frame.Project(13.24*s*size,-5.27,5.48);
            double reach=huge?27.54:18.16;
            V hand=joint+frame.Project(s*reach,-9.7+6.72*stroke*wave,-(huge?19.7:14.2));
            TideRibbon(joint,hand,frame.nose,huge?7.32:6.15,3.33,huge?TBib:TQuill);
            V outer=hand+frame.Project(s*3.31,1.91,-5.7);
            TideRibbon(V.Mix(joint,hand,.47),outer,frame.nose,4.09,2.31,huge?TFoam:TShade);
            if(huge)for(int j=0;j<6;j++){
                double t=.23+j*.108;
                Round(TideLift(V.Mix(joint,hand,t)+frame.nose*(5.47-2.05*t),1.98),1.98,TFoam);
            }
        }
        if(tide==CardTide.Narwhal){TideTusk();return;}
        for(int j=0;j<11;j++){
            double t=j/10.0;
            double height=huge?6.28:12.61;
            V q=mass+frame.Project(0,12.84*size+t*height,-7.7-9.82*t*t);
            TideOval(q,frame,new V(3.28-1.87*t,3.21,8.63-7.06*t),TQuill);
        }
        double mouth=Ease.Limit(p.mouth+.28*p.call);
        if(huge)TideWhaleChin(mouth);else TideDolphinSnout(mouth);
    }
    void TideDolphinSnout(double mouth){
        V snout=head+face.Project(0,-4.91,19.18);
        TideOval(snout,face,new V(8.09,4.18,10.94),TFur);
        TideOval(snout-face.up*(3.74+2.83*mouth),face,new V(7.38,2.47,10.69),TBib);
        TideOval(snout-face.up*2.41,face,new V(8.01,.81,11.15),TDark);
        for(int s=-1;s<=1;s+=2){
            V a=head+face.Project(s*11.21,-3.19,12.26);
            V b=snout+face.Project(7.13*s,-2.71,-3.37);
            TideTube(a,V.Mix(a,b,.58)-face.up*1.51,b,.91,.7,TDark,8);
        }
        TideOval(head+face.Project(0,14.92,2.17),face,new V(2.76,.67,1.61),TMark);
    }
    void TideWhaleChin(double mouth){
        V chin=head+face.Project(0,-7.74-3.86*mouth,6.33);
        V radii=new V(20.36,10.93,17.52);
        TideOval(chin,face,radii,TBib);
        for(int i=-4;i<=4;i++){
            double a=i*.28;
            V last=chin;
            for(int j=0;j<=9;j++){
                double t=.21+j*.151;
                V q=chin+face.Project(20.51*Math.Sin(a)*Math.Cos(t),-10.98*Math.Sin(t),17.68*Math.Cos(a)*Math.Cos(t));
                if(j>0)Line3(last,q,.54,TSky);
                last=q;
            }
        }
        V prev=head;
        for(int i=-16;i<=16;i++){
            double u=i/16.0;
            V q=chin+face.Project(20.14*Math.Sin(u*1.49),3.64+1.86*u*u,17.23*Math.Cos(u*1.49));
            if(i>-16)Line3(prev,q,.99,TDark);
            prev=q;
        }
        for(int i=-3;i<=3;i++){
            double a=i*.24;
            V q=head+face.Project(20.21*Math.Sin(a),5.37,21.05*Math.Cos(a));
            Round(q,1.59,i%2==0?TLight:TFur);
        }
    }
    void TideRay(){
        double wave=.53+.47*tideSwim;
        double clock=tideWave;
        TideRib(head-body.nose*12.46,body,20.2,8.15,24.6);
        TideOval(head,face,tideCrown,TSkull);
        // A ray's eyes sit just above the disc. Let the band follow
        // the underside of the jaw, even when the head banks in a dive.
        // Leave the opening between the cephalic fins visible above tall clasps.
        int bib=look.CardNeck;
        double drop=bib==9?8.24:bib==4||bib==12||bib==32?7.24:6.4;
        tideNeck=head+face.Project(0,-drop,9.6);
        tideBand=face;tideRadius=15.8;
        for(int s=-1;s<=1;s+=2){
            // The undulation travels outwards. The tips lag the shoulders.
            for(int i=0;i<=23;i++){
                double u=i/23.0;
                double flap=Math.Sin(clock-2.67*u+s*.06)*wave;
                double arc=19.83*flap*u*u+3.11*u;
                V q=head+body.Project(s*(14.5+48.72*u),arc,-5.1-12.16*u-6.1*u*u);
                double chord=21.64*(1-u)+1.72;
                double h=7.22-5.67*u;
                int part=(i>=4&&i<=6)?TMark:TFur;
                TideOval(q,body,new V(3.78,h,chord),part);
                if(i>5&&i<20){
                    V spot=q+body.Project(0,h*.74,chord*.58);
                    TideOval(spot,body,new V(2.64,.86,2.67),i<9?TFoam:TLight);
                }
            }
            V eye=head+face.Project(s*14.24,2.86,15.19);
            TideOrb(eye,face.Turn(s*.33,-.27,0),4.51,TShade);
            V start=head+face.Project(s*8.94,-1,16.37);
            V tip=head+face.Project(s*8.26,-1.83+1.41*Math.Sin(clock),28.1);
            TideTube(start,start+face.Project(-s*4,0,6.2),tip,4.74,2.16,TShade,9);
        }
        V lip=head+face.Project(0,-1.41,19.93);
        TideOval(lip,face,new V(8.42,1.14+2.41*p.mouth,1.12),TJet);
        V root=hips-body.nose*7.3;
        V tail=root+body.Project(8.3*Math.Sin(clock-1.14),5.24+5.36*Math.Cos(clock),-41.86);
        TideTube(root,root+body.Project(-6.63*Math.Sin(clock),-5,-24.7),tail,3.41,1.12,TMark,25);
    }
}
#endif
