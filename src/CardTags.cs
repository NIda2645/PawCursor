#if PAW_CARD_LAB
using System;

internal static class CardTags
{
    const string Swim=" 水生动物 水生生物 水生伙伴 会游泳 水里 水下 游一圈 swim aquatic ";
    const string Fly=" 会飞 飞行 飞一圈 fly flying ";
    const string Bird=" 小鸟 鸟类 飞禽 bird ";
    const string Insect=" 昆虫 小虫 insect ";
    const string Cats=" 小猫 猫猫 家猫 猫咪 喵喵 喵星人 cat ";
    const string Dogs=" 小狗 狗狗 狗子 汪汪 汪星人 犬 dog ";

    // New editions have a stable one-based card style. These names are
    // search hints, independent of the model used to draw the card.
    static readonly string[] home={
        "", "corgi","poodle","dachshund","samoyed","schnauzer","golden retriever","beagle","pug",
        "chinchilla","guinea pig cavy","sugar glider","sphynx","scottish fold","malayan tapir","ring tailed lemur","long eared jerboa",
        "border collie","dalmatian","old english sheepdog","serval","giant anteater","opossum","bactrian camel","donkey",
        "husky","pomeranian","labrador retriever","bichon frise","persian","bengal","bat-eared fox","wombat",
        "marmot","badger","snow leopard","gray wolf grey wolf","papillon","lynx","pony","brown bear","mole","crested porcupine"
    };
    static readonly string[] tide={
        "", "bald eagle","flamingo","toucan","dove pigeon 鸽子","cockatoo parrot","red crowned crane","kingfisher","puffin",
        "bottlenose dolphin","humpback whale","porcupine fish pufferfish","manta ray","clownfish fish","fire salamander","fiddler crab","seahorse",
        "hummingbird","swallow","pelican","dragonfly","walrus","narwhal","mudskipper","horned frog 青蛙",
        "t rex tyrannosaurus","triceratops","stegosaurus","brachiosaurus","pterosaur","ankylosaurus","crocodile","cobra snake",
        "lobster","sunfish fish","hammerhead shark 鲨鱼","manatee","peacock spider","rhinoceros beetle","moon moth","blue dragon sea slug","bobtail squid","anglerfish fish"
    };
    static readonly string[] myths={
        "", "moon rabbit 玉兔","qilin","pixiu","phoenix 凤凰","nine tailed fox","sea dragon","white tiger","black tortoise",
        "pegasus","baku tapir","sun crow","bai ze","cloud whale","griffin","blossom fairy","moon spirit",
        "mushroom","snail","clockwork mouse","frost deer","sapling","firefly dragon","magma","paper crane",
        "teapot","kunpeng","lion dance 舞狮","merling","eclipse hound","kappa","opera","kui",
        "yeti 雪人","genie","mimic","ember dragon"
    };
    static string Alias(string[] names,int v){
        return v>0&&v<names.Length?names[v]+" ":"";
    }
    // Keep a print in the same family as the base animal, even if the
    // original name on the card is only "蓝环" or "巧克力浅腹".
    internal static string AltTitle(Creature a,string print){
        string family=a==null?"":PartnerTitles.Breed(a,0);
        if(string.IsNullOrEmpty(family)||print.Contains(family))return print;
        return family+"·"+print;
    }
    internal static string Words(CardSeries.Entry e){
        string text=e.Title+" "+Rewards.Types[(int)e.Kind]+" "+Rewards.Grades[e.Edition]+" ";
        int v=e.Style;
        switch(e.Kind){
            case RewardKind.Pet:{
                if(e.Id<0||e.Id>=Cat.CoatCount)return text;
                var family=AnimalBook.For(e.Id);var a=AnimalBook.Get(e.Id);
                text+=family.Zh+" "+family.En;
                if(e.Series==0)text+=" 家庭宠物";
                if(e.Style==0)text+=" "+Locale.Get(0).Coats[e.Id]+" "+Locale.Get(2).Coats[e.Id];
                if(family.Code=="cat")text+=Cats;
                if(a==null)return text;
                string breed=PartnerTitles.Breed(a,0);
                text+=" "+breed+" "+PartnerTitles.Breed(a,2);
                // For a guest, Kind and Group may belong to its donor rig.
                // A jellyfish borrows a gecko rig and a bat uses a sparrow.
                if(a.Guest==GroveKind.None){
                    text+=" "+a.Kind;
                    if(a.Ham!=null)text+=" "+breed+(breed.EndsWith("仓鼠",StringComparison.Ordinal)?"":"仓鼠")+
                        (a.Plush?" 长毛仓鼠 long hair":" 短毛仓鼠 short hair")+" hamster";
                    if(a.Kind=="shiba")text+=Dogs;
                    if(a.Group=="birds"||a.Gait==GaitType.Waddle)text+=Bird;
                    if(a.Group=="insects")text+=Insect;
                }else{
                    if(a.Guest==GroveKind.Owl||a.Guest==GroveKind.Woodpecker||a.Guest==GroveKind.Peacock)text+=Bird;
                    if(a.Guest==GroveKind.Firefly||a.Guest==GroveKind.Mantis)text+=Insect;
                }
                if(FlightMotion.Winged(a))text+=Fly;
                if(Grove.Swimmer(a.Guest))text+=Swim;
                else if(ShoreMotion.Candidate(a))text+=" 水陆 水岸 会游泳 swim";
                return text;
            }
            case RewardKind.Figure:return text+(v<25?"卜卜":"五球");
            case RewardKind.Home:
                text+=Alias(home,v);
                if(v>=CardHome.Corgi&&v<=CardHome.Pug||v>=CardHome.Collie&&v<=CardHome.Sheepdog||
                    v>=CardHome.Husky&&v<=CardHome.Bichon||v==CardHome.Papillon)text+="家庭宠物"+Dogs;
                if(v==CardHome.Sphynx||v==CardHome.Fold||v==CardHome.Persian||v==CardHome.Bengal)
                    text+="家庭宠物"+Cats;
                if(v==CardHome.Poodle)text+="贵宾犬 泰迪";
                if(v==CardHome.Collie)text+="边牧";
                if(v==CardHome.Sheepdog)text+="古牧";
                if(v==CardHome.Husky)text+="二哈";
                if(v==CardHome.Sphynx)text+="无毛猫";
                if(v==CardHome.Cavy)text+="荷兰猪 天竺鼠";
                if(v==CardHome.Dalmatian)text+="大麦町";
                if(v==CardHome.Pony)text+="小马";
                return text;
            case RewardKind.Tide:
                text+=Alias(tide,v);
                if(CardTide.Swims(v))text+=Swim+"海洋 ";
                if(FlightMotion.Winged(v))text+=Fly;
                if(v<=CardTide.Puffin||v>=CardTide.Hummer&&v<=CardTide.Pelican)text+=Bird;
                if(v>=CardTide.Rex&&v<=CardTide.Ankylo)text+=v==CardTide.Pterosaur?"史前 飞行爬行动物 ":"恐龙 史前 ";
                if(v==CardTide.Cobra||v==CardTide.Croc)text+="爬行 爬宠 ";
                if(v==CardTide.Maratus)text+="蜘蛛 ";
                if(v==CardTide.Dragonfly||v==CardTide.Beetle||v==CardTide.Luna)text+=Insect;
                if(v==CardTide.Puffer)text+="河豚";
                if(v==CardTide.Manta)text+="魔鬼鱼";
                if(v==CardTide.Hammerhead)text+="锤头鲨";
                return text;
            case RewardKind.Head:return text+"穿戴 饰品 帽子 头部";
            case RewardKind.Neck:return text+"穿戴 饰品 项链 脖子";
            case RewardKind.Trail:return text+"脚印 足印 痕迹 尾迹 足迹特效 脚印特效 trail footprints"+
                (v==8?" 火焰足迹 火焰脚印 火苗 fire":v==1?" 黑色脚印 黑爪印":v==2?" 灰色脚印 灰爪印":"");
            case RewardKind.Myth:return text+Alias(myths,v)+"灵兽 神兽 幻兽"+
                (CardMyths.Aquatic(v)?Swim:CardMyths.Floats(v)?Fly:"");
            case RewardKind.Trick:return text+"彩蛋 表演";
            case RewardKind.Coat:return text+"皮肤 花纹";
            default:return text;
        }
    }
}
#endif
