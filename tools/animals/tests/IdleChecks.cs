using System;
using System.Drawing;
using System.Reflection;
using Pocket;

internal sealed partial class Kitten
{
    internal bool InSignature { get { return signatureLength>0; } }
}

internal static partial class AnimalAudit
{
    // Win the idle lottery deterministically without exposing a command in the UI.
    sealed class PickGesture : Random {
        public override double NextDouble(){return .21;}
        public override int Next(int max){return 0;}
    }

    static void IdleChecks()
    {
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var area=new RectangleF(0,0,1680,1000);
        int tested=0;
        foreach(var role in new[]{Partner.New(0,Cat.WhiteCat),Partner.New(1,0),
            Partner.New(2,Wardrobe.FirstBall),Partner.New(2,Wardrobe.Group),Partner.New(Partner.Pair,0)})
        for(int spot=Partner.Classic;spot<=0;spot++)
        for(int test=0;test<6;test++){
            var choice=role;choice.Spot=spot;
            var guide=DesktopGuide.ForDesktop();
            var k=new Kitten();
            var cast=new Companions();
            bool pet=choice.Kind==Partner.Cat;
            typeof(Kitten).GetField("rng",flags).SetValue(k,new PickGesture());
            var tricks=typeof(DesktopGuide).GetField("tricks",flags).GetValue(guide);
            typeof(IdleTricks).GetField("random",flags).SetValue(tricks,new PickGesture());
            int first=-1,end=-1,clicks=0;
            cast.Sound+=delegate(Cue cue){if(cue!=Cue.None)clicks++;};
            bool quick=pet && spot==Partner.Classic;
            int at=quick?18:50;
            for(int i=0;i<1200;i++){
                int since=first<0?-1:i-first;
                var f=new FrameInput{dt=1.0/60,time=i/60.0,x=810,y=450,unit=1,reset=i==0,
                    reduced=test==3,precision=test==4,textPointer=test==5};
                if(test==1 && since==at)f.press=1;
                if(test==2 && since>=at)f.x+=122;
                if(pet)guide.Cat(k,choice,area,1,f);
                else guide.Cast(cast,choice,area,1,f);
                if(pet && k.hit!=0)clicks++;
                if(pet?k.InSignature:cast.Actors.Actor(0).Idle.Weight>0){
                    Require(end<0,"repeated trick within one rest");
                    if(first<0)first=i;
                }else if(first>=0 && end<0)end=i;
            }
            string label=choice.Serialize()+" test "+test;
            if(test>=3)Require(first<0,"protected "+label);
            else{
                Require(first>0 && end>first,"missing trick "+label);
                if(test==0){
                    Require(Math.Abs(end-first-(quick?43:108))<=1,"gesture duration "+label);
                    Require((pet?k.state=="sleep":cast.Actors.Sleeping) && clicks==0,"quiet sleep "+label);
                }else{
                    Require(end-first>=at && end-first<=at+6,"late interruption "+label);
                    if(test==1 && !choice.Fixed)Require(clicks==1,"lost or repeated tap "+label);
                }
            }
            tested++;
        }
        Console.WriteLine("{0} idle gesture, interruption, sleep and protected desktop checks",tested);
    }
}
