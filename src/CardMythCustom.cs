#if PAW_CARD_LAB
using System;

internal sealed partial class Cat
{
    // These companions use the existing contact/gaze solution with their
    // own solids. All accessories and the ball still share the depth buffer.
    bool CustomCub()
    {
        bool dressed=false;
        switch(myth){
            case CardMyths.Tortoise:TortoiseBody();break;
            case CardMyths.CloudWhale:SkyWhale();dressed=true;break;
            case CardMyths.Blossom:CherryPetal();dressed=true;break;
            case CardMyths.Moonlet:MoonCompanion();dressed=true;break;
            case CardMyths.Mushroom:MushroomSprite();dressed=true;break;
            case CardMyths.Snail:OrangeSnail();dressed=true;break;
            case CardMyths.FrostDeer:FrozenDeer();break;
            case CardMyths.Sapling:RainTree();dressed=true;break;
            case CardMyths.Firefly:LanternDrake();dressed=true;break;
            case CardMyths.Crane:FoldedCrane();dressed=true;break;
            case CardMyths.Teapot:TeaKettle();dressed=true;break;
            case CardMyths.KunPeng:SeaRoc();dressed=true;break;
            case CardMyths.LionDance:FestivalLion();dressed=true;break;
            case CardMyths.Merling:PearlKeeper();dressed=true;break;
            case CardMyths.Eclipse:MoonChaser();dressed=true;break;
            case CardMyths.Kappa:LilyKappa();dressed=true;break;
            case CardMyths.Opera:MaskDancer();dressed=true;break;
            case CardMyths.Kui:ThunderKui();dressed=true;break;
            case CardMyths.Yeti:FurryYeti();dressed=true;break;
            case CardMyths.Genie:LampSpirit();dressed=true;break;
            case CardMyths.Mimic:FlyingChest();dressed=true;break;
            case CardMyths.Ember:EmberDrake();dressed=true;break;
            default:return false;
        }
        if(!dressed)Garment();
        yarnRadius=0;
        if(p.stretch>.06){
            if(CardMyths.Aquatic(myth)){CubBubble();return true;}
            yarnRadius=9.45*Ease.Ramp(p.stretch,.06,.42);
            yarnPos=AboveFloor(Place(new V(0,yarnRadius+.2,44)),yarnRadius);
            Ball(yarnPos,(float)yarnRadius,Yarn);
        }
        return true;
    }

    // The whale and the roc cradle the bubble with their extended fins.
    // Keep its centre between the hands as it inflates, free of the floor.
    void CubBubble()
    {
        double radius=9.45*Ease.Ramp(p.stretch,.06,.42);
        double forward=myth==CardMyths.KunPeng?50.41:myth==CardMyths.CloudWhale?56.12:44;
        double drift=CardReduced?0:.84*Math.Sin(3.08*cubTime);
        V point=Place(new V(0,10.96+drift,forward));
        FloatingToy(AboveFloor(point,radius+.47),radius);
    }

    void CubClothes(V at,Axes basis,double radius,double scale)
    {
        if(look.CardHead>0&&look.CardHead<=CardWear.HeadCount)CardHeadwear();
        else if(look.Hat!=HatType.None)Headwear();
        CubNeck(at,basis,radius,scale);
    }

    void CubNeck(V at,Axes basis,double radius,double scale)
    {
        if(look.CardNeck>0&&look.CardNeck<=CardWear.NeckCount)CardNeckwear(at,basis,radius,scale);
        else if(look.Collar!=CollarType.None)ClassicNeck(at,basis,radius,scale,look.Collar==CollarType.Bell,false);
    }

    void CubCrown(V top,Axes axes,double scale)
    {
        if(look.CardHead>0&&look.CardHead<=CardWear.HeadCount){
            DressHead(new WearFrame(this,top,axes,scale),look.CardHead);
        }else if(look.Hat!=HatType.None){
            V oldHead=head;Axes oldFace=face;double oldSize=headSize;
            face=axes;headSize=scale;head=top-axes.Project(0,15.5,4.35)*scale;
            try{Headwear();}
            finally{head=oldHead;face=oldFace;headSize=oldSize;}
        }
    }

    // Project the little eyes onto a curved cheek. Lids, pupils, catchlights
    // and the sleepy smile follow gaze and blink just like the larger pets.
    void CubEyes(V skull,Axes basis,double dx,double y,double z,double turn,double size)
    {
        double open=Ease.Limit(p.open*(1-1.17*p.happy));
        for(int s=-1;s<=1;s+=2){
            Axes f=basis.Turn(s*turn,-.08,0);
            V eye=skull+basis.Project(dx*s,y,z);
            if(open<.16){
                for(int j=-4;j<=4;j++){
                    double u=j*.25;
                    V q=eye+f.Project(u*size,.91-1.53*u*u,1.35-.136*u*u);
                    Round(q,size*.186,CubDark);
                }
                continue;
            }
            Oval(eye,f,size,1.19*size*open,1.93,CubMark);
            double ex=irisX,ey=irisY;
            if(p.dizzy>.02){ex+=Math.Cos(beat*16)*p.dizzy;ey+=Math.Sin(beat*16)*p.dizzy;}
            V center=eye+f.Project(ex,open*ey,1.36);
            Oval(center,f,.84*size,size*open,1.21,CubDark);
            if(open>.56){
                Round(center+f.Project(-.31*size,.42*size*open,.97),.29*size,CubShine);
                Round(center+f.Project(.35*size,-.4*size*open,1.08),.16*size,CubShine);
            }
        }
    }

    void CubSmile(V at,Axes basis,double width)
    {
        double mouth=Ease.Limit(p.mouth);
        double grin=.64+.91*p.happy+.68*p.smile;
        if(mouth>.15){
            Oval(at,basis,width,.44+mouth*width*.89,1.22,CubDark);
            Oval(at+basis.Project(0,-.26*width*mouth,1.08),basis,width*.64,
                mouth*width*.47,.44,CubWarm);
        }else for(int i=-8;i<=8;i++){
            double u=i*.125;
            V q=at+basis.Project(u*width,grin*u*u,.8-.54*u*u);
            Round(q,.66,CubDark);
        }
    }

    // Small stars use a double-sided solid with five round, tapered arms.
    void CubStar(V center,Axes plane,double radius,int color)
    {
        Round(center,.52*radius,color);
        for(int k=0;k<5;k++){
            Axes a=plane.Turn(0,0,k*Ease.Tau/5);
            Oval(center+a.up*(radius*.45),a,radius*.3,radius*.59,radius*.32,color);
        }
    }

    void TortoiseBody()
    {
        Chain(hips,V.Mix(chest,hips,.53),chest,10.1,10.84,CubFur,6);
        Chain(chest,V.Mix(chest,head,.5),head,10.2,9.1,CubFur,5);
        V start=hips+body.Project(0,1,-7);
        Tuft(start,start+body.Project(0,-4,-9),
            start+body.Project(Math.Sin(cubTime*3)*cubWake*5,1,-15),4.72,0,1.53,CubTip);
        for(int i=0;i<4;i++){
            int side=i%2==0?1:-1;
            bool fore=i<2;
            V root=(fore?chest:hips)+body.side*(side*11.31);
            V foot=AboveFloor(paws[i]+body.up*1.84,4.07);
            V knee=V.Mix(root,foot,.59)+body.Project(side*3.39,2.71,fore?-3.9:3.38);
            Chain(root,knee,foot,6.44,4.98,CubFur,7);
            Axes toe=body.Turn((fore?.44:1.04)*side,0,.04*side);
            Oval(foot,toe,6.28,4.18,6.99,CubTip);
            Oval(foot+toe.up*2.87,toe,5.21,1.78,5.13,CubFur);
            for(int j=-1;j<=1;j++){
                V nail=AboveFloor(foot+toe.Project(j*3.36,-1.39,6.18-Math.Abs(j)),1.76);
                Oval(nail,toe,1.62,1.66,2.52,CubBib);
            }
        }
        LittleHead();
        LotusTortoise();
    }
}
#endif
