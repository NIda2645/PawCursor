#if PAW_CARD_LAB
using System;
using System.Drawing;

internal static partial class CardGestures
{
    // These indices are the persisted card numbers. All timings are in seconds.
    internal const int Count=24;
    internal const int Firefly=19,Ripple=20,Conch=21,Cups=22,Accordion=23,Parasol=24;
    static readonly string[] names={"","小小喷嚏","站岗敬礼","蒙眼偷看","左右摆舞","吹泡泡",
        "给你抱抱","咚咚小鼓","顶球杂技","纸飞机投手","摘星送你",
        "小爪作揖","跳房子","彩带体操","吹转风车","点心时间","翻开绘本","浇水开花","放飞风筝",
        "萤火逗趣","穿过涟漪","海螺来信","叠叠杯","小小手风琴","伞下听雨"};
    static readonly string[] stories={"",
        "鼻尖痒痒，仰头吸两口气，阿嚏！",
        "小爪举到眉边，认真巡视左右。",
        "两只爪子蒙住眼睛，悄悄挪开一只。",
        "左右扭扭，跟着节拍挥动小爪。",
        "鼓起脸颊，吹出一串彩色泡泡。",
        "张开双臂，抱紧一点，再轻轻蹭蹭。",
        "两只小爪轮流敲鼓，最后合击一下。",
        "把彩球抛起来，用脑袋轻轻顶回去。",
        "瞄准，挥爪！纸飞机兜了一圈，飞回来啦。",
        "踮脚摘下流星，捧到你面前。",
        "两只前爪拢在一起，向你连作三个揖。",
        "看准脚下的格子，左一跳，右一跳，再蹦回中间。",
        "小爪一绕，彩带在空中画出两个圆。",
        "深吸一口气，吹得四色小风车呼呼转。",
        "捧起一块芝麻小圆饼，咔嚓咔嚓，吃得只剩碎屑。",
        "摊开一本画册，翻过书页找小鱼。",
        "给小花盆浇水，等一颗种子开出花。",
        "抖开风筝线，让小燕子在头顶兜个圈再收回来。",
        "跟着萤火虫转转眼，咦，它飞到脸上了！",
        "顺着弧线穿过两道发光的水纹，留下一串小水珠。",
        "侧过身听听海螺，一条发光的小鱼从里面游出来了。",
        "左边放一只，右边放一只，再给小杯塔戴上尖尖帽。",
        "一推一拉，风箱里跳出几个彩色音符。",
        "撑开小花伞，等雨停了，轻轻抖掉伞沿的水珠。"};
    static readonly int[] tiers={0,1,1,2,2,3,3,3,4,4,5,1,2,3,2,3,4,5,5,2,4,5,3,4,5};
    static readonly double[] lengths={0,2.50,3.10,3.24,3.60,3.46,3.38,3.65,3.94,3.86,4.35,
        3.16,3.46,3.63,3.74,3.66,4.11,4.27,4.35,3.93,4.08,4.27,4.26,3.98,4.31};
    static bool Valid(int v){return v>0&&v<=Count;}
    internal static string Name(int v){return Valid(v)?names[v]:"";}
    internal static string Description(int v){return Valid(v)?stories[v]:"";}
    internal static int Tier(int v){return Valid(v)?tiers[v]:0;}
    internal static double Duration(int v){return Valid(v)?lengths[v]:0;}

    // Keep the free eye and the hand holding a prop visible in profile.
    internal static bool MirrorTrick(int v,double facing)
    {
        return v==3?facing>.34:(v==2||v==5||v==9||v==10||v==13||v==14||v==17||v==18||
            v==Firefly||v==Ripple||v==Conch||v==Parasol)&&facing<-.34;
    }
    static bool FliesOrSwims(Creature a)
    {
        return a!=null&&(Grove.Swimmer(a.Guest)||a.Guest==GroveKind.Bat||a.Guest==GroveKind.Firefly||
            a.Guest==GroveKind.Owl||a.Guest==GroveKind.Woodpecker||a.Guest==GroveKind.Peacock||
            a.Guest==GroveKind.None&&(a.Gait==GaitType.Waddle||a.Gait==GaitType.Bee||
                a.Gait==GaitType.Butterfly||a.Gait==GaitType.Ladybird));
    }
    static bool FliesOrSwims(int tide)
    {
        return CardTide.Swims(tide)||tide>=CardTide.Eagle&&tide<=CardTide.Puffin||
            tide>=CardTide.Hummer&&tide<=CardTide.Dragonfly||tide==CardTide.Pterosaur||
            tide==CardTide.Beetle||tide==CardTide.Luna;
    }

    internal static bool Supports(int v,int id)
    {
        if(!Valid(v)||id<0||id>=Cat.CoatCount)return false;
        if(v==Firefly||v==Conch)return true;
        if(v==Ripple){
            // These stock IDs also host gliders, winged or aquatic forms.
            // Fits below checks the physical form before it can be worn.
            return FliesOrSwims(AnimalBook.Get(id))||id==17||id==19||id==25||
                id==26||id==60||id==63||id==66;
        }
        if(id<AnimalBook.First)return true;
        Creature a=AnimalBook.Get(id);
        if(a==null)return false;
        // Only the stock four-paw rigs share the raised wrist targets.
        if(a.Guest==GroveKind.None){
            if(a.Kind=="fox" || a.Kind=="shiba" || a.Kind=="raccoon" || a.Kind=="rabbit" || a.Kind=="lop")return true;
            if(a.Kind=="chick" || a.Kind=="penguin" || a.Kind=="duck")return v==1||v==4||v==5||v==12;
            return a.Ham!=null && (v==1||v==5);
        }
        switch(a.Guest){
            case GroveKind.Squirrel:case GroveKind.Panda:case GroveKind.Koala:case GroveKind.Monkey:
            case GroveKind.Skunk:case GroveKind.Beaver:case GroveKind.Lion:case GroveKind.Tiger:
                return true;
            case GroveKind.Capybara:case GroveKind.Deer:case GroveKind.Cow:case GroveKind.Pig:
            case GroveKind.Sheep:case GroveKind.Hedgehog:
                return v==1||v==5;
            default:return false;
        }
    }

    // Supports describes the skeleton. A new companion can inherit that gait
    // and still have hooves, a projecting snout or a crest in the ball's path.
    internal static bool Fits(int v,int id,PetLook look)
    {
        if(!Supports(v,id))return false;
        if(look.Myth!=0){
            if(look.Buddy!=0||CardMyths.BaseId(look.Myth)!=id)return false;
            if(v==Firefly||v==Conch)return true;
            if(v==Ripple)return CardMyths.Floats(look.Myth);
            switch(look.Myth){
                case CardMyths.Qilin:case CardMyths.FrostDeer:
                    return v==1||v==4||v==5||v==12;
                case CardMyths.Pegasus:case CardMyths.Phoenix:return v==1||v==4||v==5;
                case CardMyths.Baku:return v==1;
                case CardMyths.CloudWhale:return v==1||v==5;
                case CardMyths.LionDance:return v==1||v==4||v==11||v==12;
                case CardMyths.Merling:return v==1||v==5;
                case CardMyths.Kui:return v==1||v==12;
                case CardMyths.Opera:return v==1;
                case CardMyths.Eclipse:return v!=8;
                case CardMyths.Ember:case CardMyths.Dragon:return v==1||v==4||v==5||v==11;
                case CardMyths.Teapot:return v==1||v==4||v==12;
                case CardMyths.Moon:case CardMyths.Pixiu:
                case CardMyths.Baize:
                    return v!=8;
                case CardMyths.Griffin:return v!=3&&v!=8&&v!=12;
                default:return true;
            }
        }
        if(look.Buddy==0)return v!=Ripple||FliesOrSwims(AnimalBook.Get(id));
        if(look.Buddy>100){
            int number=look.Buddy-100;
            if(CardTide.BaseId(number)!=id)return false;
            if(v==Firefly||v==Conch)return true;
            if(v==Ripple)return FliesOrSwims(number);
            // Flippers and long beaks cannot grip the props.
            return number==CardTide.Puffin?(v==1||v==4||v==12):number==CardTide.Pelican&&v==1;
        }
        if(CardHome.BaseId(look.Buddy)!=id)return false;
        if(v==Firefly||v==Conch)return true;
        if(v==Ripple)return look.Buddy==CardHome.Glider;
        if(v>=Cups&&look.Buddy==CardHome.Pony)return false;
        switch(look.Buddy){
            case CardHome.Anteater:case CardHome.Tapir:
            case CardHome.Camel:case CardHome.Donkey:
                return v==1||v==4||v==12;
            case CardHome.Jerboa:case CardHome.Glider:
                return v==1||v==2||v==4||v==5||v==6||v==12;
            case CardHome.Serval:case CardHome.Sheepdog:case CardHome.Chinchilla:case CardHome.BatFox:
                return v!=8;
            default:return true;
        }
    }

    internal static void Pose(int v,int id,ref Posture p,double seconds)
    {
        if(!(seconds>0 && seconds<Duration(v))||!Supports(v,id))return;
        double u=seconds/Duration(v),weight=Ease.Window(u,0,.123,.865,1);
        var species=AnimalBook.Get(id);
        bool bird=species!=null && species.Gait==GaitType.Waddle;
        bool small=species!=null && species.Ham!=null;
        bool mirrored=MirrorTrick(v,Math.Sin(p.yaw));
        Posture q=mirrored?p.Mirror():p;
        if(v==Firefly||v==Ripple||v==Conch){
            if(v==Firefly)ChaseLight(ref q,u);
            if(v==Ripple)CrossRings(ref q,u,species);
            if(v==Conch)ListenShell(ref q,u);
            p=Posture.Mix(p,mirrored?q.Mirror():q,weight);
            return;
        }
        // Settle over the existing hind feet. Leave the support plane,
        // camera heading, gaze clock and the caller's action state alone.
        bool grounded=small || species!=null&&species.Guest!=GroveKind.None;
        if(v!=1 && !(v==5&&grounded) && !bird){
            double standing=Ease.Ramp(p.hips.y,15,27);
            q.hips=new V(q.hips.x*.23,14.3,q.hips.z+5.4*standing);
            q.chest=new V(0,33.4,3.37-standing*1.6);
            q.head=new V(0,62.6,11-standing*1.6);
            q.scale=1+.009*Math.Sin(seconds*3);
            q.curlFL=q.curlFR=q.wristL=q.wristR=0;
            q.chestTilt=q.hipTilt=0;
        }
        q.open=1;q.happy=q.mouth=0;
        q.gazeX=q.gazeY=0;q.look=new V(-.19*Math.Sin(q.yaw),-.11,.04);
        q.smile=.46;q.blush=.31;
        switch(v){
            case 1:Sneeze(ref q,u,bird||small);break;
            case 2:Salute(ref q,u);break;
            case 3:Hide(ref q,u);break;
            case 4:Dance(ref q,u,bird);break;
            case 5:Blow(ref q,u,bird,grounded);break;
            case 6:Hug(ref q,u);break;
            case 7:Drum(ref q,u);break;
            case 8:Ball(ref q,u);break;
            case 9:Launch(ref q,u);break;
            case 10:Catch(ref q,u);break;
            case 11:Bow(ref q,u);break;
            case 12:Hopscotch(ref q,u,bird);break;
            case 13:Ribbon(ref q,u);break;
            case 14:Pinwheel(ref q,u);break;
            case 15:Biscuit(ref q,u);break;
            case 16:Storybook(ref q,u);break;
            case 17:Garden(ref q,u);break;
            case 18:Kite(ref q,u);break;
            case Cups:StackCups(ref q,u);break;
            case Accordion:PlayAccordion(ref q,u);break;
            case Parasol:OpenParasol(ref q,u);break;
        }
        p=Posture.Mix(p,mirrored?q.Mirror():q,weight);
    }

    internal static void Extras(Graphics g,int v,int id,double seconds,Posture p)
    {
        if(!(seconds>0 && seconds<Duration(v))||!Supports(v,id))return;
        DrawProps(g,v,seconds/Duration(v),new View(id,p));
    }
}
#endif
