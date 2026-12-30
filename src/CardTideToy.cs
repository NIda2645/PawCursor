#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // The existing drag gesture owns the timing. The species mesh supplies
    // the contact point so the ball follows both the turn and the head bob.
    void TideTake(V point,V direction,double size){
        if(p.stretch<=.06)return;
        yarnRadius=size*Ease.Ramp(p.stretch,.06,.42);
        yarnPos=TideLift(point+direction*yarnRadius,yarnRadius+.13);
    }
    void TideUnderbill(V tip){
        double radius=tide==CardTide.Hummer?6.64:tide==CardTide.Swallow?7.18:8.21;
        V hang=face.nose*.47-Axes.Camera.up*.82;
        TideTake(tip,hang.Unit(face.nose)*.89,radius);
    }
    void TideToy(){
        if(p.stretch<=.06)return;
        if(yarnRadius<=0){
            if(TideFossil){
                // Match the two short hands of a rex. Other dinosaurs roll
                // the yarn on the floor between the planted front feet.
                if(tide==CardTide.Rex)TideTake(chest+body.Project(0,-10.27,22.13),new V(),8.91);
                else{
                    V at=(paws[0]+paws[1])*.5+body.nose*7.26;
                    at-=Axes.Camera.up*at.Dot(Axes.Camera.up);
                    TideTake(at,Axes.Camera.up,9.78);
                }
            }else{
                double z=tideCrown.z-.47,y=-.31*tideCrown.y;
                double size=Ease.Bound(tideCrown.y*.49,6.76,8.89);
                switch(tide){
                    case CardTide.Dolphin:y=-6.91;z=29.78;break;
                    case CardTide.Humpback:y=-7.11;z=23.86;break;
                    case CardTide.Narwhal:y=-8.67;z=16.38;break;
                    case CardTide.Manta:y=-3.91;z=20.13;break;
                    case CardTide.Seahorse:y=-6.53;z=29.32;break;
                    case CardTide.Walrus:y=-9.1;z=19.3;size=7.75;break;
                    case CardTide.Croc:y=-5.82;z=33.92;break;
                    case CardTide.Cobra:y=-2.67;z=15.32;break;
                    case CardTide.Sunfish:y=-3.6;z=29.53;break;
                    case CardTide.Manatee:y=-6.11;z=22.57;break;
                    case CardTide.Angler:y=-6.94;z=24.12;break;
                }
                TideTake(head+face.Project(0,y,z),face.Project(0,-.30,.87),size);
            }
        }
        // A subpixel take point isn't a toy. Don't leave a yarn grip in
        // the last frame after a swimmer has released its bubble.
        if(yarnRadius<=.05){yarnRadius=0;return;}
        if(CardTide.Swims(tide))FloatingToy(yarnPos,yarnRadius);
        else Ball(yarnPos,(float)yarnRadius,Yarn);
    }
}
#endif
