using System;

// The signed family key chooses a fixed, local art rig. Packs can supply
// colours, dimensions and PCM only. Their changing positions in the catalogue
// never determine species, actions or materials.
internal enum GroveKind {
    None, Squirrel, Hedgehog, Owl, Capybara, Panda, Koala, Deer, Otter, Bat, Axolotl, Turtle, Firefly,
    Lion, Tiger, Elephant, Giraffe, Sheep, Cow, Pig, Monkey, Beaver, Skunk, Woodpecker, Peacock,
    Seal, Shark, Octopus, Jellyfish, Pangolin, Sloth, Platypus, Alpaca, Kangaroo, Hermit, Chameleon, Mantis
}

internal static partial class Grove
{
    internal static bool Marine(GroveKind k){return k>=GroveKind.Seal && k<=GroveKind.Jellyfish;}
    internal static bool Swimmer(GroveKind k){return Marine(k)||k==GroveKind.Axolotl||k==GroveKind.Turtle;}
    internal static bool Field(GroveKind k){return k>=GroveKind.Pangolin && k<=GroveKind.Kangaroo;}
    internal static bool Micro(GroveKind k){return k>=GroveKind.Hermit && k<=GroveKind.Mantis;}
    internal static GroveKind Bind(string family,string rig)
    {
        switch(family){
            case "grove.squirrel":if(rig=="raccoon")return GroveKind.Squirrel;break;
            case "grove.hedgehog":if(rig=="raccoon")return GroveKind.Hedgehog;break;
            case "grove.capybara":if(rig=="raccoon")return GroveKind.Capybara;break;
            case "grove.panda":if(rig=="raccoon")return GroveKind.Panda;break;
            case "grove.koala":if(rig=="raccoon")return GroveKind.Koala;break;
            case "grove.deer":if(rig=="raccoon")return GroveKind.Deer;break;
            case "grove.otter":if(rig=="ferret")return GroveKind.Otter;break;
            case "grove.owl":if(rig=="sparrow")return GroveKind.Owl;break;
            case "grove.bat":if(rig=="sparrow")return GroveKind.Bat;break;
            case "grove.axolotl":if(rig=="gecko")return GroveKind.Axolotl;break;
            case "grove.turtle":if(rig=="gecko")return GroveKind.Turtle;break;
            case "grove.firefly":if(rig=="bee")return GroveKind.Firefly;break;
            case "grove.lion":if(rig=="raccoon")return GroveKind.Lion;break;
            case "grove.tiger":if(rig=="raccoon")return GroveKind.Tiger;break;
            case "grove.elephant":if(rig=="raccoon")return GroveKind.Elephant;break;
            case "grove.giraffe":if(rig=="raccoon")return GroveKind.Giraffe;break;
            case "grove.sheep":if(rig=="raccoon")return GroveKind.Sheep;break;
            case "grove.cow":if(rig=="raccoon")return GroveKind.Cow;break;
            case "grove.pig":if(rig=="raccoon")return GroveKind.Pig;break;
            case "grove.monkey":if(rig=="raccoon")return GroveKind.Monkey;break;
            case "grove.beaver":if(rig=="raccoon")return GroveKind.Beaver;break;
            case "grove.skunk":if(rig=="raccoon")return GroveKind.Skunk;break;
            case "grove.woodpecker":if(rig=="sparrow")return GroveKind.Woodpecker;break;
            case "grove.peacock":if(rig=="sparrow")return GroveKind.Peacock;break;
            case "grove.seal":if(rig=="gecko")return GroveKind.Seal;break;
            case "grove.shark":if(rig=="gecko")return GroveKind.Shark;break;
            case "grove.octopus":if(rig=="gecko")return GroveKind.Octopus;break;
            case "grove.jellyfish":if(rig=="gecko")return GroveKind.Jellyfish;break;
            case "grove.pangolin":if(rig=="raccoon")return GroveKind.Pangolin;break;
            case "grove.sloth":if(rig=="raccoon")return GroveKind.Sloth;break;
            case "grove.platypus":if(rig=="raccoon")return GroveKind.Platypus;break;
            case "grove.alpaca":if(rig=="raccoon")return GroveKind.Alpaca;break;
            case "grove.kangaroo":if(rig=="raccoon")return GroveKind.Kangaroo;break;
            case "grove.hermit":if(rig=="gecko")return GroveKind.Hermit;break;
            case "grove.chameleon":if(rig=="gecko")return GroveKind.Chameleon;break;
            case "grove.mantis":if(rig=="gecko")return GroveKind.Mantis;break;
            default:return GroveKind.None;
        }
        throw new System.IO.InvalidDataException("Incompatible companion skeleton.");
    }

    internal static string Label(GroveKind kind,int key,int lang)
    {
        bool zh=lang<=1;
        if(key==3){
            switch(kind){
                case GroveKind.Seal:return zh?"海豹叫":"Bark";
                case GroveKind.Shark:return zh?"破浪声":"Swish";
                case GroveKind.Octopus:return zh?"吸盘声":"Pop";
                case GroveKind.Jellyfish:return zh?"水波声":"Ripple";
                case GroveKind.Pangolin:return zh?"鳞片轻响":"Scales";
                case GroveKind.Sloth:return zh?"树枝轻响":"Creak";
                case GroveKind.Platypus:return zh?"水花声":"Splash";
                case GroveKind.Alpaca:return zh?"哼哼叫":"Hum";
                case GroveKind.Kangaroo:return zh?"落地声":"Thump";
                case GroveKind.Hermit:return zh?"贝壳轻响":"Clink";
                case GroveKind.Chameleon:return zh?"吐舌声":"Flick";
                case GroveKind.Mantis:return zh?"合镰声":"Click";
                case GroveKind.Lion:return zh?"低吼":"Roar";
                case GroveKind.Tiger:return zh?"轻声喷气":"Chuff";
                case GroveKind.Elephant:return zh?"吹小号":"Trumpet";
                case GroveKind.Giraffe:return zh?"咔嚓一口":"Crunch";
                case GroveKind.Sheep:return zh?"咩咩叫":"Bleat";
                case GroveKind.Cow:return zh?"哞哞叫":"Moo";
                case GroveKind.Pig:return zh?"哼唧":"Oink";
                case GroveKind.Monkey:return zh?"咕咕叫":"Hoot";
                case GroveKind.Beaver:return zh?"拍水声":"Splash";
                case GroveKind.Skunk:return zh?"嗅一嗅":"Sniff";
                case GroveKind.Woodpecker:return zh?"敲树干":"Drum";
                case GroveKind.Peacock:return zh?"抖羽毛":"Rustle";
                case GroveKind.Panda:return zh?"咔嚓一口":"Crunch";
                case GroveKind.Owl:return zh?"咕咕叫":"Hoot";
                case GroveKind.Axolotl:return zh?"咕噜气泡":"Bubbles";
                case GroveKind.Firefly:return zh?"振翅":"Flutter";
                case GroveKind.Turtle:return zh?"轻轻踏步":"Tap";
                case GroveKind.Hedgehog:case GroveKind.Capybara:return zh?"哼哼":"Snuffle";
                default:return zh?"回应一下":"Call";
            }
        }
        if(Marine(kind)||Micro(kind)){
            bool marine=Marine(kind);
            switch(key){
                case 0:
                    if(kind==GroveKind.Seal)return zh?"拍拍侧鳍":"Pat flippers";
                    if(kind==GroveKind.Shark)return zh?"摆摆尾鳍":"Flick tail";
                    if(marine)return zh?"舒展触腕":"Stretch";
                    return zh?"探头张望":"Look around";
                case 2:
                    if(kind==GroveKind.Jellyfish)return zh?"向上浮动":"Rise up";
                    if(kind==GroveKind.Mantis)return zh?"俯身突袭":"Lunge";
                    return marine?(zh?"加速游动":"Swim faster"):(zh?"向前突进":"Dash");
                case 4:return zh?"左侧轻点":"Tap left";
                case 5:return zh?"右侧轻点":"Tap right";
                case 6:return zh?"两侧齐点":"Double tap";
                case 7:return zh?"左右摇摆":"Sway";
                case 8:return zh?"摇摆起舞":"Dance";
                case 9:return zh?"晕乎乎":"Dizzy";
                case 10:return zh?"闭眼小憩":"Rest";
                case 11:return zh?"打盹醒来":"Wake up";
                case 12:return zh?"连点三下":"Triple tap";
            }
        }
        if(kind==GroveKind.Kangaroo&&key==2)return zh?"蹬腿跃起":"Bound";
        if(AnimalMotion.GroundedGuest(kind)){
            switch(key){
                case 0:return zh?"甩甩耳朵":"Ear flick";
                case 2:return zh?"小跑追赶":"Quick trot";
                case 4:return zh?"左脚轻踏":"Tap left";
                case 5:return zh?"右脚轻踏":"Tap right";
                case 6:return zh?"双脚轻踏":"Tap both";
                case 7:return zh?"俯身摇摆":"Dip & sway";
                case 8:return zh?"点头问好":"Nod hello";
                case 12:return zh?"轻踏三下":"Triple tap";
            }
        }
        if(kind==GroveKind.Bat && key==0)return zh?"理理翅膀":"Groom wings";
        if(kind==GroveKind.Bat && key==7)return zh?"振翅":"Flutter";
        if(kind==GroveKind.Bat && key==10)return zh?"闭眼小憩":"Doze";
        if(kind==GroveKind.Turtle && key==2)return zh?"探头快走":"Quick step";
        if(kind==GroveKind.Turtle && key==7)return zh?"左右探头":"Look around";
        if(kind==GroveKind.Turtle && key==8)return zh?"探头点点":"Peek & nod";
        if(kind==GroveKind.Otter && key==8)return zh?"左右蹦跳":"Bouncy hops";
        if(key==7 && (kind==GroveKind.Peacock || kind==GroveKind.Owl || kind==GroveKind.Woodpecker))
            return zh?"俯身抖羽":"Ruffle wings";
        if(key!=1)return null;
        switch(kind){
            case GroveKind.Squirrel:return zh?"捧松果":"Nibble a cone";
            case GroveKind.Hedgehog:return zh?"缩成团":"Curl up";
            case GroveKind.Capybara:return zh?"顶橘子":"Balance fruit";
            case GroveKind.Panda:return zh?"啃竹子":"Nibble bamboo";
            case GroveKind.Koala:return zh?"抱树枝":"Hug a branch";
            case GroveKind.Deer:return zh?"侧耳听风":"Listen";
            case GroveKind.Otter:return zh?"搓石子":"Roll a pebble";
            case GroveKind.Owl:return zh?"歪头观察":"Tilt and peer";
            case GroveKind.Bat:return zh?"裹裹翅膀":"Wing hug";
            case GroveKind.Axolotl:return zh?"摇摇小鳃":"Wave gills";
            case GroveKind.Turtle:return zh?"缩头探头":"Peek out";
            case GroveKind.Firefly:return zh?"点亮尾灯":"Glow";
            case GroveKind.Lion:return zh?"蓬松鬃毛":"Fluff mane";
            case GroveKind.Tiger:return zh?"潜行张望":"Stalk";
            case GroveKind.Elephant:return zh?"卷鼻问好":"Trunk wave";
            case GroveKind.Giraffe:return zh?"够树叶":"Reach leaves";
            case GroveKind.Sheep:return zh?"抖抖羊毛":"Shake fleece";
            case GroveKind.Cow:return zh?"反刍嚼草":"Chew grass";
            case GroveKind.Pig:return zh?"拱拱鼻子":"Root around";
            case GroveKind.Monkey:return zh?"挠挠耳朵":"Scratch ear";
            case GroveKind.Beaver:return zh?"大尾拍水":"Tail slap";
            case GroveKind.Skunk:return zh?"炸毛跺脚":"Stomp";
            case GroveKind.Woodpecker:return zh?"笃笃啄木":"Tap on bark";
            case GroveKind.Peacock:return zh?"开屏":"Fan tail";
            case GroveKind.Seal:return zh?"拍鳍鼓掌":"Flipper clap";
            case GroveKind.Shark:return zh?"摆尾露齿":"Toothy grin";
            case GroveKind.Octopus:return zh?"卷卷触腕":"Curl arms";
            case GroveKind.Jellyfish:return zh?"收伞发光":"Glow pulse";
            case GroveKind.Pangolin:return zh?"卷鳞成球":"Curl up";
            case GroveKind.Sloth:return zh?"抱住树枝":"Hug branch";
            case GroveKind.Platypus:return zh?"甩甩水珠":"Shake off";
            case GroveKind.Alpaca:return zh?"慢嚼青草":"Graze";
            case GroveKind.Kangaroo:return zh?"宝宝探头":"Joey peeks";
            case GroveKind.Hermit:return zh?"藏壳探头":"Peek out";
            case GroveKind.Chameleon:return zh?"变色吐舌":"Tongue flick";
            case GroveKind.Mantis:return zh?"举镰捕猎":"Strike";
        }
        return null;
    }

    // Control both the live idle event and a repeatable Studio preview.
    internal static void Pose(GroveKind kind,ref Posture p,double t,int variant)
    {
        if(t<=0 || t>=1)return;
        double side=(variant&1)==0?1:-1;
        double hold=Ease.Window(t,0,.29,.69,1);
        double pulse=Ease.Pulse(t,.38,.108)+.84*Ease.Pulse(t,.61,.125);
        double sway=hold*Math.Sin((t-.22)*Ease.Tau);
        p.gesture=hold;
        if(Marine(kind)){MarinePose(kind,ref p,t,variant);return;}
        if(Field(kind)){FieldPose(kind,ref p,t,variant);return;}
        if(Micro(kind)){MicroPose(kind,ref p,t,variant);return;}
        switch(kind){
            case GroveKind.Squirrel:
            case GroveKind.Panda:
            case GroveKind.Koala:
            case GroveKind.Otter:{
                bool hug=kind==GroveKind.Koala,stone=kind==GroveKind.Otter;
                double bob=hug?0:pulse;
                double width=hug?8.4:stone?6.4:7.6;
                double z=stone?p.chest.z+20:27.4;
                double y=stone?p.chest.y-6.3:31.5;
                for(int i=0;i<2;i++){
                    int s=1-2*i;
                    V place=new V(s*width+side*sway*(stone?4:1.4),
                        y+1.95*bob+s*(hug?4.3:stone?3.9*sway:1.75),z+1.8*hold);
                    p.Put(i,V.Mix(p.Foot(i),place,hold));
                }
                p.chest.y+=1.35*hold;
                p.head.y-=(stone?-2.7:4.4)*hold+(stone?0:1.5)*bob;
                p.look.y+=.32*hold+.09*bob;
                p.look.z+=side*(hug?.32*hold:.11*sway);
                p.open*=1-(hug?.94*hold:.57*bob);
                p.mouth+=.34*bob;p.smile+=.45*hold;
                p.tiltTip+=.36*sway;
                break;
            }
            case GroveKind.Hedgehog:{
                double roll=Ease.Window(t,.1,.34,.62,.98);
                p.gesture=roll;
                p.head=V.Mix(p.head,new V(0,24,15),roll);
                p.chest=V.Mix(p.chest,new V(0,22,2),roll);
                p.hips.z+=3*roll;p.open*=1-roll;
                p.look.y+=.49*roll;p.earR+=.44*hold;p.earL+=.44*hold;
                p.tuck+=.78*roll;break;
            }
            case GroveKind.Capybara:
                p.look.z+=.23*side*sway;p.look.y-=.15*hold;
                p.head.y+=1.95*hold-2.3*pulse;p.open*=1-.94*hold;
                p.smile+=.54*hold;p.earL+=.54*Ease.Pulse(t,.69,.1);
                break;
            case GroveKind.Deer:
                p.earL+=.61*Ease.Pulse(t,.24,.16);p.earR+=.51*Ease.Pulse(t,.63,.16);
                p.spreadR+=.42*hold;p.head.y+=4*hold;
                p.look.x+=side*(.51*hold-.88*Ease.Window(t,.45,.65,.71,.96));
                p.look.y-=.18*hold;p.tiltTip+=.52*pulse;
                break;
            case GroveKind.Owl:
                p.look.x+=side*(.77*hold-1.26*Ease.Window(t,.43,.58,.69,.97));
                p.look.z+=side*(.52*hold-.94*Ease.Window(t,.46,.63,.68,.97));
                p.head.x+=side*4*sway;p.head.y-=2.2*pulse;
                p.pupil+=.48*hold;p.open=Ease.Mix(p.open,1,hold);
                break;
            case GroveKind.Bat:
                for(int i=0;i<2;i++){
                    int s=1-i*2;
                    p.Put(i,V.Mix(p.Foot(i),p.chest+new V(14*s,3.6,18),hold));
                }
                p.head.y-=4.6*hold;p.look.y+=.21*hold;p.open*=1-.98*hold;
                p.earL+=.54*pulse;
                break;
            case GroveKind.Axolotl:
                p.head+=new V(3.4*side*sway,3*hold+1.8*pulse,-.6*hold);
                p.look.z+=.21*sway;p.cradle.x+=.47*sway;
                p.smile+=.81*hold;p.open*=1-.51*pulse;
                break;
            case GroveKind.Turtle:{
                double peek=Ease.Window(t,.41,.5,.56,.65);
                double shy=Ease.Window(t,.04,.26,.65,.94);
                p.gesture=shy;
                p.head=V.Mix(p.head,V.Mix(p.chest,p.hips,.26)+new V(0,-2,5),shy-.28*peek);
                p.look.x+=.43*side*peek;p.open*=1-shy*(1-.81*peek);
                break;
            }
            case GroveKind.Firefly:
                p.gesture=Ease.Limit(.37*hold+.88*pulse);
                p.hips.y+=7*hold+3*pulse;p.chest.y+=2*hold;
                p.cradle.z+=.48*hold;p.look.z+=.22*side*sway;
                break;
            case GroveKind.Lion:
                p.head.y+=4*hold;
                p.look.z+=.34*hold*Math.Sin(6*Ease.Tau*t);
                p.look.y-=.31*hold;p.mouth+=.58*pulse;p.open*=1-.69*hold;
                p.earL+=.41*pulse;p.earR+=.39*pulse;break;
            case GroveKind.Tiger:
                p.head+=new V(5.7*side*sway,-8.1*hold,5.3*hold);
                p.chest.y-=6*hold;p.look.x+=.48*sway;p.earL+=.48*hold;p.earR+=.54*hold;
                p.pupil+=.55*hold;p.open*=1-.35*hold;p.tiltTip+=.92*pulse;break;
            case GroveKind.Elephant:
                p.look.y-=.21*hold;p.head.y+=1.7*hold;p.look.z+=.136*sway;
                p.spreadR+=.41*pulse;p.spreadL+=.39*pulse;p.smile+=.37*hold;break;
            case GroveKind.Giraffe:
                p.head.y+=6.1*hold;p.look.y-=.24*hold;p.look.x+=.3*sway;
                p.mouth+=.44*pulse;p.open*=1-.44*pulse;break;
            case GroveKind.Sheep:{
                double fluff=Math.Sin(t*Ease.Tau*5)*hold;
                p.chest.x+=2.3*fluff;p.head.x-=2.8*fluff;p.look.z+=.18*fluff;
                p.spreadR+=.36*hold;p.spreadL+=.37*hold;p.open*=1-.98*hold;break;
            }
            case GroveKind.Cow:
                p.head.y-=1.8*pulse;p.head.x+=1.35*sway;p.look.z+=.19*sway;
                p.mouth+=.51*pulse;p.open*=1-.52*hold;p.earL+=.48*pulse;break;
            case GroveKind.Pig:
                p.head+=new V(3*side*sway,-6*hold-1.6*pulse,4.9*hold);
                p.chest.y-=5*hold;p.look.y+=.45*hold;p.look.x+=.32*sway;
                p.earR+=.49*pulse;p.open*=1-.63*hold;break;
            case GroveKind.Monkey:{
                int index=side>0?0:1;
                double itch=hold*Math.Sin(t*Ease.Tau*5);
                V ear=p.head+new V(side*(25.6+1.7*itch),1.2+4.2*itch,6.4);
                p.Put(index,V.Mix(p.Foot(index),ear,hold)+new V(side*42,4,4)*(hold*(1-hold)));
                p.look.z+=.21*side*hold;p.earL+=.3*pulse;p.open*=1-.74*hold;
                p.smile+=.36*hold;break;
            }
            case GroveKind.Beaver:
                p.gesture=hold*(1-Ease.Window(t,.453,.503,.566,.87));
                p.chest.y+=2.4*hold-3.2*Ease.Pulse(t,.555,.09);
                p.look.x+=.55*side*hold;p.open*=1-.61*Ease.Pulse(t,.54,.08);break;
            case GroveKind.Skunk:
                p.head.y+=2.6*hold-2.1*pulse;p.tiltTip+=.65*hold;
                p.fl.y+=6*Ease.Pulse(t,.31,.092);p.fr.y+=6*Ease.Pulse(t,.58,.1);
                p.earR+=.47*hold;p.earL+=.42*hold;break;
            case GroveKind.Woodpecker:{
                double tap=hold*(.5+.5*Math.Cos(t*Ease.Tau*8));
                p.head.z+=6.6*tap;p.head.y-=4.3*tap;p.chest.z+=2*tap;
                p.look.y+=.21*tap;p.open*=1-.96*tap;break;
            }
            case GroveKind.Peacock:
                p.chest.y+=2.6*hold;p.head.y+=4*hold;p.look.z+=.18*sway;
                p.look.x+=.37*side*sway;p.cradle.z+=.26*hold;break;
        }
    }
}
