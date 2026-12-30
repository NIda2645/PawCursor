#if PAW_CARD_LAB
using System;

internal static partial class CardGestures
{
    static double Reach(double t,double a,double b,double c,double d){return Ease.Window(t,a,b,c,d);}
    static double Beat(double t,double when,double span){return Ease.Pulse(t,when,span);}
    static double Wave(double cycles){return Math.Sin(cycles*Ease.Tau);}

    // Coordinates specify the sole in model space, just as in Posture.Put().
    // Swing around the chest on both lift and release, with a rounded brake
    // at the top. Feet remain on their original targets at the endpoints.
    static void Paw(ref Posture p,int i,V target,double weight,double curl,double wrist)
    {
        int sign=i==0?1:-1;
        V arc=new V(sign*4.4,2.3,7.4)*(4*weight*(1-weight));
        p.Put(i,V.Mix(p.Foot(i),target,weight)+arc);
        if(i==0){p.curlFL=curl*weight;p.wristL=wrist*weight;}
        else{p.curlFR=curl*weight;p.wristR=wrist*weight;}
    }

    static void Sneeze(ref Posture p,double u,bool compact)
    {
        double sniff=Beat(u,.18,.105)+Beat(u,.335,.097);
        double inhale=Reach(u,.32,.48,.515,.575);
        double sneeze=Reach(u,.514,.586,.603,.711);
        double spring=Beat(u,.748,.093),tremor=Wave(u*11)*Reach(u,.15,.32,.486,.552);
        double lift=2.3*sniff+5.55*inhale-12.6*sneeze+2.7*spring;
        p.head+=new V(1.1*tremor,lift,7.3*sneeze-2.7*inhale)*(compact?.73:1);
        p.chest.y+=lift*.42;p.scale+=.035*inhale-.06*sneeze;
        p.look.y+=.11*sniff-.34*inhale+.66*sneeze-.11*spring;
        p.look.z+=.094*tremor+.17*spring;
        p.open=1-.49*sniff-.91*Reach(u,.37,.515,.686,.79);
        p.mouth=.22*sniff+.47*inhale+.87*sneeze;
        p.earL+=.42*Beat(u,.62,.082)-.17*spring;
        p.earR+=.43*Beat(u,.643,.086)-.21*spring;
        p.spreadL+=.29*sneeze;p.spreadR+=.36*sneeze;
        p.tiltTip+=.42*Beat(u,.66,.153);
    }

    static void Salute(ref Posture p,double u)
    {
        double snap=Reach(u,.113,.271,.72,.827);
        double scan=.39*Reach(u,.28,.37,.412,.543)-.42*Reach(u,.423,.584,.616,.715);
        double nod=Beat(u,.751,.075),load=Beat(u,.095,.07);
        p.head+=new V(-3*snap+3.5*scan,1.86*snap-3*load-5*nod,-1.74*snap);
        p.chest+=new V(-2.88*snap,2.65*snap-2*load-1.9*nod,-.58*snap);
        p.look.x+=scan;p.look.y+=.185*nod-.07*snap;
        p.look.z+=.108*snap;p.gazeX=1.8*scan;
        p.chestTilt+=.094*snap;
        p.spark=.61*snap;p.open=1-.82*nod;
        Paw(ref p,0,p.HeadCenter+new V(17.5+11*scan,5.7+1.53*Beat(u,.27,.06),17.8-10*scan),snap,.14,.85);
        p.groom=.71*snap;p.earL+=.24*snap;
        p.tailSide+=.13*Wave(u*3.5)*snap;
    }

    static void Hide(ref Posture p,double u)
    {
        double up=Reach(u,.075,.279,.682,.85),peek=Reach(u,.36,.475,.568,.649);
        double again=Beat(u,.683,.053);
        p.chest+=new V(1.12*peek,-4.68*up,1.8*up);
        p.head+=new V(3.4*peek,-10*up+1.81*peek-1.25*again,1.86*up);
        p.look=new V(.159*peek,.056*up,-.148*peek);
        p.open=1-Reach(u,.21,.274,.704,.769)*(1-peek);
        p.pupil+=.56*peek;p.gazeX=.54*peek;p.blush=.8*up;
        p.earL+=.51*up-.29*peek;p.earR+=.47*up+.24*again;
        p.spreadL+=.34*up;p.spreadR+=.33*up;
        for(int i=0;i<2;i++){
            int sign=1-2*i;
            double lift=Reach(u-.021*i,.091,.277,.703,.86);
            double aside=i==0?peek:0;
            V q=p.HeadCenter+new V(sign*9.7+10.9*aside+(i==1?3.6*peek:0),-1.4-14.1*aside,20.75-6.78*aside);
            Paw(ref p,i,q,lift,.15,.77);
        }
    }

    static void Dance(ref Posture p,double u,bool bird)
    {
        double music=Reach(u,.07,.202,.727,.864),phase=(u-.138)*3.75;
        double sway=Wave(phase)*music,swing=Wave(phase-.103)*music;
        double hop=.5*(1-Wave(2*phase+.25))*music,finish=Beat(u,.802,.085);
        p.hips+=new V(3.47*sway,2.5*hop,0);
        p.chest+=new V(6.44*sway,4.28*hop+3*finish,-1.65*hop);
        p.head+=new V(9.57*swing,5.32*hop+3.11*finish,-1.79*hop);
        p.look=new V(.27*sway,-.13+.051*hop,-.31*swing);
        p.hipTilt=.13*sway;p.chestTilt=-.18*sway;
        p.happy=.68*hop;p.smile=.95;p.mouth=.26*hop;
        p.earL+=.19*swing;p.earR-=.19*swing;
        p.tailSide+=.48*swing;p.tiltTip+=.31*sway;
        for(int i=0;i<2;i++){
            int sign=1-2*i;
            double up=Ease.Limit(.49+sign*sway*.51+.54*finish);
            V tip=p.chest+new V(sign*(26+5*(1-up)),(bird?-13:-21)+up*(bird?26:36),bird?5:15);
            Paw(ref p,i,tip,Reach(u,.09,.205,.817,.912),.18,.38*up);
        }
    }

    static void Blow(ref Posture p,double u,bool bird,bool tiny)
    {
        double inhale=Beat(u,.214,.142);
        double exhale=Reach(u,.235,.344,.54,.647),watch=Reach(u,.491,.7,.759,.887);
        double lip=Beat(u,.328,.068)+Beat(u,.438,.061)+Beat(u,.556,.091);
        p.head+=new V(2.72*watch,3.2*inhale-2*exhale+3*watch,4.05*exhale-2.16*inhale);
        p.chest.y+=2.42*inhale-1.09*exhale;p.scale+=.02*inhale-.016*exhale;
        p.look+=new V(.12+.31*watch,-.17*inhale-.19*watch-.076*lip,-.136*watch);
        p.gazeX=.76*watch;p.gazeY=.66*watch;
        p.mouth=.22*inhale+.32*exhale+.18*lip;
        p.open=1-.75*inhale-.94*Beat(u,.815,.051);
        p.pupil+=.37*watch;p.tiltTip+=.25*lip;p.blush=.76*exhale;
        if(tiny)return;
        for(int i=0;i<2;i++){
            int sign=1-2*i;
            V target=bird?p.chest+new V(28*sign,-4,4):p.HeadCenter+new V(15.74*sign,-17,13.88);
            Paw(ref p,i,target,Reach(u-.015*i,.127,.271,.544,.744),.33,.38);
        }
    }

    static void Hug(ref Posture p,double u)
    {
        double spread=Reach(u,.073,.245,.323,.456);
        double hold=Reach(u,.304,.48,.67,.843),sway=Wave((u-.432)*3.48)*hold;
        p.chest+=new V(1.86*sway,1.84*spread-3.07*hold,4.5*hold);
        p.head+=new V(4.6*sway,2.91*spread-7.31*hold,6.33*hold);
        p.look+=new V(.137*sway,.23*hold-.07*spread,.25*sway);
        p.happy=.96*hold;p.smile=.96;p.blush=.97*hold;
        p.earL+=.21*hold;p.earR+=.26*hold;
        p.tailSide+=.22*sway;
        for(int i=0;i<2;i++){
            int sign=1-2*i;
            double reach=Reach(u-.016*i,.086,.26,.723,.893);
            double shut=Reach(u-.023*i,.296,.454,.676,.826);
            V open=new V(sign*32,35+2.17*sign,16.86);
            V around=new V(-sign*4.21+2*sway,24.9+5.95*sign,31.86-1.18*sign);
            V end=V.Mix(open,around,shut)+V.Z*(6.55*Wave(.5*shut));
            Paw(ref p,i,end,reach,.23+.17*shut,.49*(1-shut));
        }
    }
}
#endif
