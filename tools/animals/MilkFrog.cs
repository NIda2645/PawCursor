using System;

// Milk Frog is based on the four supplied model sheets. The face, arms,
// finger pads and the two layers of the shorts have real depth.
internal sealed partial class Cat
{
    bool Shorts{get{return animal.Layout==SurfaceLayout.Shorts;}}
    bool Lemon{get{return animal.Layout==SurfaceLayout.Lemon;}}
    V pearBelly;
    double pearRadius;
    void MilkFrog(){
        bool round=Lemon||Shorts;
        pearRadius=(round?20.24:19.35)*wide;
        pearBelly=hips+body.nose*(round?2.14:1.8);
        // Use a continuous taper up from the wide belly to a little
        // spherical crown. The head has no separate chin or visible seam.
        Oval(pearBelly,body,pearRadius,20.76*squish,pearRadius*1.012,Trunk);
        for(int i=0;i<=12;i++){
            double t=i/12.0;
            double r=Ease.Mix(pearRadius,10.26,Ease.Ramp(t,.04,.938));
            V q=t<.53?V.Mix(pearBelly,chest,t/.53):V.Mix(chest,head,(t-.53)/.47);
            double curve=Math.Sin(t*Math.PI);
            q+=body.nose*(curve*.33);
            double height=Ease.Mix(16.2,10.34,t);
            Oval(q,body,r,height*squish,r*(.987+.016*curve),Trunk);
        }
        double headR=10.33;
        Oval(head,face,headR,10.59,10.51,Trunk);
        for(int n=-1;n<=1;n+=2){
            int i=n>0?0:1;
            MilkLeg(i,n);
            MilkHand(i,n);
        }
        MilkEyes();
        if(Shorts)ShortsFace();
    }
    void MilkLeg(int i,int side){
        V foot=paws[i+2];
        V n=body.side*side;
        V root=hips+n*9.5-body.up*11.34;
        V bend=V.Mix(root,foot,.5)+n*1.01+body.nose*1.63;
        double wide=Lemon||Shorts?8.03:7.22;
        V ankle=foot+body.up*2.54;
        for(int j=0;j<=21;j++){
            double t=j/21.0;
            double r=Ease.Mix(wide,3.05,t*t*(1.98-t));
            Round(V.Quad(root,bend,ankle,t),r,WFlesh);
        }
        var ax=body.Turn(.372*side-.15*p.hipTilt,0,0);
        V pad=foot+ax.nose*3.25+body.up*1.06;
        Oval(pad,ax,5.34,2.62,7.36,WBoot);
        for(int k=-1;k<=1;k++){
            V toe=pad+ax.Project(k*3.23,-.46,5.04-.73*Math.Abs(k));
            Oval(toe,ax.Turn(k*.145,0,0),1.96,2.01,3.16,WBoot);
        }
    }
    V BellyContact(V point,V fallback,double margin){
        V radius=new V(pearRadius,20.76*squish,pearRadius*1.012);
        V local=body.Inverse(point-pearBelly);
        V normal=local.Unit(body.Inverse(fallback));
        return point+body.Transform(FromShell(local,radius,normal,1+margin/pearRadius));
    }
    void MilkHand(int i,int side){
        V palm=paws[i],right=body.side*side;
        // On a side-to-front sweep the straight chord would pull the hand
        // through the stomach. Glide over its shell, including the thumb.
        palm=BellyContact(palm,right,2.63);
        paws[i]=pawCenters[i]=palm;
        V start=chest+right*11.1-body.up*1.37;
        double grasp=Ease.Ramp((palm-hips).Dot(body.nose),4,19);
        V elbow=V.Mix(start,palm,.48)+right*(6.23+10.22*grasp)-body.up*(2.3+6.1*grasp);
        // Hinge well outside the curved abdomen. Bend into the user-facing
        // side of the belly only in the last part of the forearm.
        elbow+=body.nose*(5.38*grasp);
        V end=palm+right*(1.4*grasp)+body.up*1.9;
        for(int j=0;j<=22;j++){
            double t=j/22.0;
            double r=Ease.Mix(5.17,3.14,t*t)+.65*Math.Sin(Math.PI*t);
            V q=V.Quad(start,elbow,end,t);
            if(t>.28){
                q=V.Mix(q,BellyContact(q,right,r*.65),Ease.Ramp(t,.28,.51));
            }
            Round(q,r,j<16?WStripe:WGlove);
        }
        V inward=V.Mix(body.up*(-1),right*(-1),grasp).Unit(right*(-1));
        V along=V.Mix(right,body.up*(-1),grasp).Unit(right);
        var frame=new Axes(along,inward,body.nose);
        Oval(palm,frame,3.82,4.04,2.75,WFoot);
        for(int k=-1;k<=1;k++){
            V origin=palm+along*(k*2.18)+inward*1.26;
            V tip=origin+inward*(3.85-Math.Abs(k)*.74)+body.nose*(.16+.49*k)+along*(k*.4);
            tip=BellyContact(tip,right,1.18);
            Line3(origin,tip,1.17,WFoot);Round(tip,1.27,WFoot);
        }
        V thumb=palm-along*2.96+body.nose*1.24;
        Line3(thumb,BellyContact(thumb+inward*2.16-along*1.32,right,1.11),1.12,WFoot);
    }
    void MilkEyes(){
        double smile=(Shorts?.91:animal.Layout==SurfaceLayout.Calm?.48:.058)+.38*p.smile+.37*p.happy;
        double opened=Ease.Limit(p.open*(1-.94*p.happy));
        for(int n=-1;n<=1;n+=2){
            V eye=head+face.Project(n*5.37,2.23,8.87);
            Axes f=face.Turn(n*.375,-.08,0);
            if(opened<.12){
                Line3(eye-f.side*1.92+f.nose*.77,eye+f.side*1.92+f.nose*.77,.43,WBlack);
                continue;
            }
            double r=animal.Eye*.63;
            double y=Ease.Bound(p.gazeY,-1,1)*.49*opened;
            double x=.53*Ease.Bound(p.gazeX,-1,1)-.21*n;
            if(p.dizzy>.03){x+=.56*Math.Sin(beat*17)*p.dizzy;y+=.55*Math.Cos(beat*17)*p.dizzy;}
            Oval(eye,f,r,r*1.12*opened,1.29,WEye);
            V center=eye+f.Project(x,y,1.09);
            Oval(center,f,r*.613,r*.76*opened,.53,WBlack);
            if(opened>.63)Round(center+f.Project(-.53,.9,.42),.273,WLight);
        }
        double mouth=Ease.Limit(p.mouth);
        if(mouth>.16){
            Oval(head+face.Project(0,-2.96,10.17),face,3.27,.47+1.58*mouth,.51,WSmile);
        }else{
            for(int k=-6;k<=6;k++){
                double t=k/6.0;
                V q=head+face.Project(t*3.83,-2.91+smile*t*t,10.2-.62*t*t);
                Round(q,.422-.15*Math.Pow(Math.Abs(t),4),WSmile);
            }
        }
    }
    void ShortsFace(){
        // The little face belongs to the fabric and follows the waist.
        for(int n=-1;n<=1;n+=2){
            double x=n*5.32,y=-10.32;
            V q=pearBelly+body.Project(x,y,16.95);
            var basis=body.Turn(n*.22,.51,0);
            Oval(q,basis,2.03,2.11,1.03,WEye);
            Oval(q+basis.nose*.86,basis,1.15,1.38,.48,WBlack);
        }
        for(int j=-4;j<=4;j++){
            double t=j/4.0;
            Round(pearBelly+body.Project(t*2.82,-13.68+.78*t*t,15.7+.35*t*t),.363,WBlack);
        }
    }
    int PearColour(V q,int id){
        if(id==WBoot)return tipPaint;
        if(id==WFlesh){
            double thighY=(q-hips).Dot(body.up);
            double rise=(q-paws[(q-hips).Dot(body.side)>0?2:3]).Dot(body.up);
            int thigh=Blend(fur,patternPaint,.215*Ease.Ramp(thighY,-13,-27));
            return Blend(thigh,tipPaint,Ease.Ramp(rise,11,3.36));
        }
        if(id==WGlove){
            double d=Math.Min((q-paws[0]).Length,(q-paws[1]).Length);
            return Blend(fur,footPaint,Ease.Ramp(d,8.75,2));
        }
        V t=body.Inverse(q-pearBelly);
        double x=t.x,y=t.y,u=Math.Abs(x),z=t.z;
        double forward=Ease.Ramp(z,4,10);
        int c=Blend(fur,Shorts?animal.Edge:patternPaint,.24*Ease.Ramp(y,8,-19));
        double patch=Ellipse(x,y-3.75,pearRadius*.907,Lemon?15.7:14.9);
        double cream=Felt(patch,.087)*Ease.Ramp(y,-10.86,-8.98)*forward;
        c=Blend(c,bellyPaint,cream*(Lemon?.82:1));
        if(Shorts){
            double drop=-5.93+.0053*x*x;
            if(y<drop &&
               (y>-20.7+.60*u||z<0&&y>-17+.42*u)){
                c=Blend(patternPaint,bellyPaint,Ease.Ramp(y,drop-2.27,drop)*.66);
                if(y<drop-1.49&&y>drop-2.2)c=Blend(c,animal.Edge,.294);
                return c;
            }
        }
        if(look.Print==PrintType.Natural)return c;
        if(look.Print==PrintType.Wingmark)
            return MilkSigil.Paint(c,overlayPaint,x/pearRadius,(y-(Shorts?.96:-1.72))*(Shorts?.149:.138),cream,samples);
        return c;
    }
}
