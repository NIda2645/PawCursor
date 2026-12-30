#if PAW_CARD_LAB
using System;
using System.Drawing;

internal sealed partial class Cat
{
    internal bool CardReduced;
    internal bool CardRestWalk;
    internal string CardState="sit";
    internal double CardSeconds=-1;
    int cardId;
    internal bool DeferCardGlow;
    internal void DrawCardGlow(Graphics g){
        if(look.CardAura!=0)
            CardFlairs.Paint(g,look.CardAura,cardId,p,beat,CardRestWalk?"idle":CardState,CardReduced);
    }
    void CardAccents(Graphics g){
        if(!DeferCardGlow)DrawCardGlow(g);
        if(CardSeconds>=0 && look.CardTrick!=0)
            GestureProps(g,look.CardTrick,cardId,CardSeconds);
    }
}

internal sealed partial class Kitten
{
    // Run on the existing quiet-seat clock, leaving taps, hands and motion in
    // charge. The same rest cannot start both a rolled trick and grooming.
    internal int CardEquipped;
    internal double CardSeconds=-1;
    const double TrickRelease=.20;
    double cardCooldown,cardRelease,retrySeat;
    double seatedX,seatedY;
    int playingTrick,cardOwner,retryTrick;
    bool airborneTrick,roseFromRest;
    Posture lastTrick;
    V trickTravel;
    void ResetTrick(){
        CardSeconds=-1;playingTrick=0;cardOwner=-1;
        cardCooldown=cardRelease=retrySeat=0;
        retryTrick=0;
        roseFromRest=false;
    }
    void LeaveTrick(FrameInput f){
        // A click or a fresh stride can arrive while the prop is still
        // appearing. Keep one attempt per rest, but let the next proper
        // pause show a performance the user has barely seen.
        if(playingTrick!=0&&CardSeconds>=0&&CardSeconds<.45*CardGestures.Duration(playingTrick)){
            cardCooldown=Math.Min(cardCooldown,f.time+1.08);
            retryTrick=playingTrick;retrySeat=0;
        }
        CardSeconds=-1;playingTrick=0;
    }
    void SeatTrick(FrameInput f,double dt,ref double lieAt,ref double sleepAt){
        if(CardEquipped!=retryTrick||cardOwner!=f.animal)retryTrick=0;
        // A pinned pet need not stop mid-performance just because the
        // pointer crosses a distant part of the screen.
        bool distant=playingTrick!=0&&f.anchored&&!f.classic&&f.pointerSpeed>=5&&
            (Math.Abs(f.gazeX-x)>126*f.unit||Math.Abs(f.gazeY-y)>136*f.unit);
        // A single pixel of hand jitter can exceed the velocity limit for
        // the entire 50 ms observation window. Test against the seat's
        // original pointer position so slow motion cannot accumulate.
        bool jitter=playingTrick!=0&&f.guided&&(!f.suppressIdle||f.pointerSpeed>0)&&
            Math.Abs(f.gazeX-seatedX)<=1&&Math.Abs(f.gazeY-seatedY)<=1&&path.screenSpeed<48;
        bool moving=!distant&&!jitter&&(f.suppressIdle||f.pointerSpeed>=16||path.screenSpeed>=16);
        if(CardEquipped<=0||action!="sit"||moving||f.BusyForIdle||
           paw!=0||calling>=0||hold>0||path.pivoting||SteppingToTap||steppingBack||
           busyAge>.05||manual!=""||nextDemo!=""||!string.IsNullOrEmpty(f.demo)||
           signatureLength>0){
            retrySeat=0;LeaveTrick(f);return;
        }
        if(playingTrick!=CardEquipped||cardOwner!=f.animal){
            if(playingTrick!=0){
                LeaveTrick(f);retryTrick=CardEquipped;retrySeat=0;
                cardCooldown=f.time+TrickRelease;
                return;
            }
            // Require a longer, uninterrupted seat for a retry. Several
            // short pauses in one drag must not repeat the same opening.
            bool retry=retryTrick!=0;
            if(retry){
                idleQuirkTried=true;retrySeat+=dt;
                if(quickRest)lieAt=Math.Max(lieAt,Math.Min(4.32,rest+1.57-retrySeat));
                if(retrySeat<(quickRest?1.45:1.25))return;
            }
            // Classic follow tries its random quirk after .36 s in the seat.
            // The equipped trick gets first turn, still easing into the pose.
            if(f.time<cardCooldown||age<(quickRest?.28:.48)||idleQuirkTried&&!retry||
               !CardGestures.Supports(CardEquipped,f.animal)||
               !quickRest&&rest+CardGestures.Duration(CardEquipped)>sleepAt-1.65)return;
            playingTrick=CardEquipped;cardOwner=f.animal;CardSeconds=0;idleQuirkTried=true;
            seatedX=f.gazeX;seatedY=f.gazeY;
            cardCooldown=f.time+25;retryTrick=0;
        }
        CardSeconds+=dt;
        double remain=CardGestures.Duration(playingTrick)-CardSeconds;
        if(remain<=0){CardSeconds=-1;playingTrick=0;cardRelease=0;return;}
        // After leaving a text field, borrow only awake lying time. The
        // normal sleep deadline still has room for the complete transition.
        lieAt=Math.Max(lieAt,rest+remain+.1);
        if(quickRest)sleepAt=Math.Max(sleepAt,lieAt+1.51);
    }
    void TrickPose(FrameInput f,double dt){
        if(playingTrick!=0&&CardEquipped==playingTrick&&cardOwner==f.animal&&
           state=="sit"&&!f.reduced&&!f.reset){
            V before=pose.offset;
            CardGestures.Pose(playingTrick,f.animal,ref pose,CardSeconds);
            if(playingTrick==8&&f.guided&&!f.anchored&&!f.noPointer&&f.unit>0)
                CardGestures.TrackToss(ref pose,new V((f.gazeX-x)/f.unit,(f.gazeY-y)/f.unit,1),CardSeconds);
            trickTravel=pose.offset-before;
            airborneTrick=playingTrick==CardGestures.Ripple;
            lastTrick=pose;cardRelease=TrickRelease;
            return;
        }
        LeaveTrick(f);
        if(cardRelease<=0)return;
        if(cardOwner!=f.animal||f.reset||hit!=0){cardRelease=0;return;}
        // Let the live walker, camera and hit clock react immediately. Ease
        // the raised wrists around the cheeks, landing by the contact frame.
        cardRelease=Math.Max(0,cardRelease-dt);
        if(paw!=0)cardRelease=Math.Min(cardRelease,TrickRelease*Ease.Limit(1-swatTime/.4));
        if(cardRelease<=0)return;
        double w=Ease.Smooth(cardRelease/TrickRelease);
        Posture q=Posture.Mix(pose,lastTrick,w);
        // Keep only the trick's extra travel while landing from a hop.
        q.offset=pose.offset+trickTravel*w;
        q.yaw=pose.yaw;q.pivot=pose.pivot;
        // Unfold the tucked feet with the rest of the glide. An abrupt
        // switch to the walk anchors would stretch a duck's legs in midair.
        if(!airborneTrick){
            q.pitch=pose.pitch;q.roll=pose.roll;q.ground=pose.ground;
            q.bl=pose.bl;q.br=pose.br;q.curlBL=pose.curlBL;q.curlBR=pose.curlBR;
        }
        q.slapL=pose.slapL;q.slapR=pose.slapR;q.call=pose.call;
        for(int i=0;i<2;i++){
            double arc=4*w*(1-w)*Ease.Ramp(lastTrick.Foot(i).y,12,42);
            q.Put(i,q.Foot(i)+new V(i==0?4:-4,1.8,6.5)*arc);
        }
        pose=q;
    }
}
#endif
