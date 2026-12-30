#if PAW_CARD_LAB
// Only the stride and joint solver are shared with the base animal.
// Keep these numbers stable: the wardrobe persists the individual recipe.
internal static class CardHome
{
    internal const int Count=Porcupine;
    internal const int Corgi=1, Poodle=2, Dachshund=3, Samoyed=4, Schnauzer=5, Retriever=6, Beagle=7, Pug=8;
    internal const int Chinchilla=9, Cavy=10, Glider=11, Sphynx=12, Fold=13, Tapir=14, Lemur=15, Jerboa=16;
    internal const int Collie=17, Dalmatian=18, Sheepdog=19, Serval=20, Anteater=21, Possum=22, Camel=23, Donkey=24;
    internal const int Husky=25, Spitz=26, Labrador=27, Bichon=28, Persian=29, Bengal=30;
    internal const int BatFox=31, Wombat=32, Marmot=33, Badger=34, SnowLeopard=35, Wolf=36;
    internal const int Papillon=37, Lynx=38, Pony=39, Bear=40, Mole=41, Porcupine=42;
    internal sealed class Pet
    {
        internal readonly int Id,Tier;
        internal readonly string Name,Story;
        internal readonly int Coat,Bib,Mark,Patch,Eye,Rim;
        internal readonly double Skull,Chest,Drop,Stretch;
        internal PetLook Look;
        internal Pet(int rig,int tier,string name,string story,int coat,int bib,int mark,int patch,int eye,int edge,
                     double skull,double chest,double drop,double stretch){
            Id=rig;Tier=tier;Name=name;Story=story;
            Coat=coat;Bib=bib;Mark=mark;Patch=patch;Eye=eye;Rim=edge;
            Skull=skull;Chest=chest;Drop=drop;Stretch=stretch;
        }
    }
    static readonly Pet[] models={
        null,
        new Pet(18,1,"柯基","耳朵像两把小扇子，开心时连小短尾和屁股一起摇。",
            0xef9239,0xfff5df,0xc05a28,0xffc763,0x884122,0x87431e,1,15.6,5.1,6.8),
        new Pet(18,1,"卷毛贵宾","头顶一团杏色卷毛，轻轻颠步，脚腕的绒球跟着弹。",
            0xd77937,0xffdb98,0x904528,0xffac57,0x743519,0x793c29,.96,13.6,1.7,0),
        new Pet(18,2,"腊肠犬","身子长，腿儿短。闻到新气味，长耳朵也垂到地面。",
            0x482e31,0xfac778,0x271d2a,0xd07936,0xfcad50,0x251e30,.92,12.6,7.2,17.1),
        new Pet(18,3,"萨摩耶","一团会微笑的白绒雪，蓬松的大尾巴卷在背上。",
            0xfffded,0xffffff,0xb7c6db,0xe5e6ec,0x704437,0x777993,1.06,17.4,-.8,1.5),
        new Pet(18,2,"雪纳瑞","机灵的白眉毛一抬，鼻子底下一蓬小胡子也跟着翘。",
            0x68717d,0xf4f1e5,0x29273b,0xb9c4c8,0xc78140,0x35334c,1,14.6,.4,2),
        new Pet(18,2,"金毛寻回犬","歪一歪头，摇一摇扇子似的大尾巴，等你带它出门。",
            0xefae4a,0xffe0a2,0xab5425,0xd48334,0x6f381c,0x95532d,1.03,16,-1.7,4),
        new Pet(18,1,"比格犬","黑背、白尾尖、棕耳朵，贴着地面嗅嗅再抬起头。",
            0xc56c35,0xfffbeb,0x362736,0x8c3d21,0x945431,0x583143,.98,14.5,2.3,4.2),
        new Pet(18,2,"巴哥犬","一张皱皱的小黑脸，仰起鼻尖打个喷嚏，尾巴卷得更紧了。",
            0xe7be8b,0xffe5b7,0x423037,0x78513e,0xd88a43,0x674339,1.02,16.6,4.7,-2.4),
        new Pet(25,2,"龙猫","大圆耳转向你的方向，银灰蓬尾轻轻拂地。",
            0x9199ba,0xfaf9ff,0x48445e,0xc4c9e3,0x594774,0x544f72,1.04,18.1,3.6,-3),
        new Pet(34,1,"豚鼠","圆滚滚的三花小豚鼠，鼻子一动一动，嘴边还留着菜叶。",
            0xfffcdf,0xfffdf3,0x50313a,0xe19347,0x733921,0x80432e,.97,18,4.8,0),
        new Pet(25,3,"蜜袋鼯","眼睛亮得像两粒黑葡萄，跃起时舒展开柔软的滑翔膜。",
            0x8f8797,0xffefd5,0x2c253b,0xbbb5c2,0x776292,0x383249,.91,12,3.1,-2),
        new Pet(0,2,"斯芬克斯猫","粉粉的折纹，大大的耳朵。听到动静会左右摆耳。",
            0xe8ac9f,0xffd4ba,0x805364,0xac7780,0x72b6b6,0x83546b,.95,12,0,1),
        new Pet(0,2,"苏格兰折耳猫","小耳朵向前扣着，困了就把脑袋埋进圆圆的爪子。",
            0x8897ae,0xfdf5e2,0x465875,0xc2d0d9,0xf1a738,0x44516b,1.08,17.1,3.6,-2),
        new Pet(25,1,"马来貘","身上披着一块白毯子，软软的长鼻子四处探一探。",
            0x353747,0xfffcf2,0x19182d,0x6b6d82,0xdfa150,0x272439,1,17.4,2.3,6.3),
        new Pet(25,3,"环尾狐猴","黑眼圈里藏着两颗琥珀，黑白相间的长尾竖得高高的。",
            0x8f8e9c,0xfffcf0,0x2e2334,0x58505b,0xffaf25,0x403348,.97,13,-1.1,2.2),
        new Pet(20,4,"长耳跳鼠","小脚一蹬，长尾末端的黑白小旗就跟着在空中划个弧。",
            0xebae61,0xfff3da,0x614145,0xc58141,0x6e3e27,0x8b482b,.91,12,3.8,-4),
        new Pet(18,2,"边境牧羊犬","一只耳朵竖着，一只耳朵折着。盯住目标，轻轻压低前身。",
            0x292b40,0xfffcf0,0x181527,0x55586d,0x79cbe0,0x262035,1,15.6,-1.53,3.7),
        new Pet(18,1,"斑点犬","身上洒了一把黑芝麻，听见响动就抬爪侧耳。",
            0xfff8ee,0xffffff,0x302733,0x493944,0x9a592d,0x59505f,.97,14.3,-3,5.1),
        new Pet(18,3,"英国古代牧羊犬","眉毛底下露出一双亮眼睛，甩甩头，吹开蓬松的刘海。",
            0x798197,0xfffef6,0x404356,0xd3d9e3,0x613341,0x54596e,1.04,17.67,-.64,2.2),
        new Pet(0,2,"薮猫","一双圆头长耳转来转去，捕捉草丛里的细小动静。",
            0xf3b656,0xffefbe,0x4b2b2e,0xc47836,0x9fd081,0x7c4127,.96,13.21,-4.61,3.57),
        new Pet(25,2,"大食蚁兽","展开扇子似的大尾巴，长长的鼻尖伸出一小截粉舌头。",
            0xa99a91,0xffedca,0x382f3c,0x726166,0x79472a,0x5a4240,.88,15.66,3.86,8.21),
        new Pet(25,1,"负鼠","粉鼻尖嗅一嗅，细长的尾巴尖卷成小小的圈。",
            0x928b95,0xfff5e4,0x3f3445,0xc7b7b0,0x68464e,0x544451,.97,14.69,2.36,5.41),
        new Pet(25,4,"双峰驼","背上两座小沙丘，仰起头，慢悠悠地嚼着草。",
            0xd39246,0xffdea1,0x764335,0xa56230,0x613826,0x885032,.89,16.41,-1.95,14.48),
        new Pet(25,1,"小毛驴","一溜黑鬃竖在脖子后面，听见你来，长耳朵一前一后地转。",
            0x9895a2,0xfff5e3,0x423447,0x676572,0x87563c,0x4d445a,1,15.28,-1.83,7.44),
        new Pet(18,2,"哈士奇","一只蓝眼睛，一只琥珀眼。嘴巴一抿，仰起头来唱长音。",
            0x515b79,0xf8f9ff,0x25253c,0x989db9,0x76d6ff,0x353650,1.02,15.7,-2.6,5.9),
        new Pet(18,1,"博美犬","耳朵尖尖探出橘色绒球，往前一蹦，背上的蓬尾巴也颤一颤。",
            0xef8a31,0xffedc5,0xa94725,0xffc461,0x713420,0x994423,.96,15.29,4.12,-3.8),
        new Pet(18,1,"拉布拉多犬","巧克力色的垂耳小狗，前爪往下一趴，粗尾巴已经摇起来了。",
            0x89523e,0xd09366,0x472536,0x602e38,0xffb357,0x492330,1.04,17.31,-2.17,6.18),
        new Pet(18,2,"比熊犬","白绒绒的圆脑袋上点着三颗黑扣子，歪过头来挥挥爪。",
            0xfff9ea,0xffffff,0xbcafae,0xe9d6cf,0x662c33,0x887584,1.015,14.87,3.81,-1.89),
        new Pet(0,2,"波斯猫","扁扁的小鼻子，浓浓的奶咖色围脖。眨眨眼，把下巴埋进长毛里。",
            0xefccaa,0xfff7e4,0x603e4c,0xa57468,0x60cfeb,0x714353,1.06,16.87,2.85,-.87),
        new Pet(0,3,"孟加拉豹猫","焦糖金的背上洒满玫瑰斑，压低肩膀，尾巴尖轻轻弹了两下。",
            0xd58c33,0xffdfae,0x47262a,0x88442c,0x9fde67,0x6a3228,.976,13.83,-2.41,5.47),
        new Pet(25,2,"大耳狐","黑靴子踩过草地，两扇大耳朵一前一后地转，听地下的小动静。",
            0xd4a470,0xffedcd,0x33283b,0x956246,0xffbf5c,0x593845,.96,13.14,1.51,2.6),
        new Pet(25,1,"袋熊","圆敦敦的一小团，宽鼻头贴近地面，两只前爪轮流刨土。",
            0x9a7971,0xd9b9a4,0x45313a,0x70535a,0x9a572b,0x523444,1.01,18.14,6.24,4.8),
        new Pet(34,2,"旱獭","把小爪子拢在胸前，挺起圆肚皮，露出两颗小门牙四处张望。",
            0xb77b3d,0xffdaa1,0x533638,0x8b4b30,0x77452f,0x663735,.979,17.41,1.48,2.43),
        new Pet(25,1,"狗獾","黑白两色的脸纹一直延伸到耳边，尖鼻子沿地面嗅出一道弧。",
            0x818397,0xfff9ec,0x292439,0x4b475c,0xe3994e,0x373045,.96,16.69,5.31,10.41),
        new Pet(0,4,"雪豹","一身银灰的花环斑，粗长尾巴卷出一道弧，冰蓝的眼睛追着尾尖转。",
            0xc3c7d3,0xfffaff,0x46435a,0x8587a0,0x7acaf4,0x51516c,1.039,16.84,-2.21,6.86),
        new Pet(18,3,"灰狼","金黄的眼睛望向远处，耳朵一动，沿着肩头的灰色长毛抖了抖。",
            0x87838b,0xffecd1,0x373447,0xc2986b,0xffbf3e,0x373245,.984,15.96,-4.39,8.65),
        new Pet(18,2,"蝴蝶犬","听到脚步声，耳边的两扇长毛像蝴蝶翅膀一样抖了抖。",
            0xfffbed,0xfffffb,0x3b2838,0xba5825,0x955126,0x67353d,.946,13.36,1.56,.68),
        new Pet(0,3,"猞猁","脸颊两侧的长毛迎风翘起，耳尖上的小黑刷转向了草丛。",
            0xd69758,0xffefd1,0x392838,0x915134,0x9de7c4,0x5e3433,1.015,15.58,-2.28,4.91),
        new Pet(25,2,"矮脚马","栗色斑点，奶油色鬃毛，抬起一只前蹄轻轻敲两下。",
            0xbf582f,0xffefd3,0x482e3a,0xffcb78,0x774230,0x632e33,.97,16.18,-1.24,11.84),
        new Pet(25,2,"棕熊","圆耳朵，宽肩膀。伸出厚厚的熊掌捂着嘴打个哈欠。",
            0x97532e,0xf8c183,0x482538,0x6d392e,0xe99e38,0x492934,1.102,18.86,.54,4.96),
        new Pet(34,1,"鼹鼠","粉鼻子嗅到松软的泥土，两只小铲子向外拨开。",
            0x50506e,0xc7bada,0x2b2942,0x82769a,0x9fb8d1,0x332940,.942,15.87,5.58,4.81),
        new Pet(25,4,"冠豪猪","披着黑白相间的长刺，听见动静，背上的刺从前到后竖开。",
            0x564453,0xffe5b9,0x292234,0xa86b4c,0xffbe5c,0x342435,.975,16.34,3.79,5.01)
    };
    static CardHome(){
        for(int i=1;i<models.Length;i++){
            var a=models[i];
            var v=new PetLook{Buddy=(byte)i};
            const int opaque=unchecked((int)0xff000000);
            v[0]=opaque|a.Coat;v[1]=opaque|a.Bib;v[2]=opaque|a.Mark;v[3]=opaque|a.Eye;
            v[4]=opaque|a.Bib;v[5]=opaque|a.Patch;
            a.Look=v;
        }
    }
    internal static Pet Model(int v){return v>0&&v<=Count?models[v]:null;}
    internal static int BaseId(int v){var a=Model(v);return a==null?-1:a.Id;}
    internal static int Tier(int v){var a=Model(v);return a==null?0:a.Tier;}
    internal static string Name(int v){var a=Model(v);return a==null?"":a.Name;}
    internal static string Description(int v){var a=Model(v);return a==null?"":a.Story;}
    internal static PetLook Look(int v){var a=Model(v);return a==null?new PetLook():a.Look;}
    // Keep the quick actions in sync with AnimalMotion.Mammal and the
    // individual replies. A quiet animal may answer with a rustle.
    internal static string ActionName(int v,int key){
        int rig=BaseId(v);
        if(rig<0)return null;
        bool hoof=v==Camel||v==Donkey||v==Tapir||v==Pony;
        switch(key){
            case 0:
                if(hoof)return "蹭蹭脸";
                if(rig==25||rig==34||rig==20)return "擦擦脸";
                break;
            case 1:
                if(hoof)return "抬抬蹄";
                if(rig==25)return "搓搓爪";
                if(v==Cavy)return "啃菜叶";
                if(v==Marmot)return "捧着嚼";
                if(v==Mole)return "捧起爪子";
                if(v==Jerboa)return "刨刨沙";
                break;
            case 2:
                if(v==Glider)return "展膜飞跃";
                if(v==Jerboa)return "蹬腿跳";
                if(rig==25)return "向前一跃";
                if(rig==34)return "快步窜出";
                break;
            case 3:
                switch(v){
                    case Sphynx:case Bengal:return "喵呜一声";
                    case Serval:case BatFox:return "轻声叫";
                    case Lynx:return "轻哼一声";
                    case Pony:return "轻声嘶鸣";
                    case Bear:return "呼一口气";
                    case Mole:case Porcupine:return "抬头回应";
                    case Donkey:return "昂头叫";
                    case Camel:case Wombat:case Badger:return "哼一声";
                    case Marmot:return "吹口哨";
                    case Wolf:return "仰头嚎";
                    case Anteater:case Tapir:return "抬抬鼻";
                    case SnowLeopard:case Jerboa:case Cavy:case Possum:
                    case Lemur:case Chinchilla:case Glider:return "抬头回应";
                }
                break;
            case 8:
                if(rig==25||rig==34)return hoof?"抬蹄张望":"举爪张望";
                if(v==Jerboa)return "连蹦两下";
                break;
            case 12:
                if(hoof)return "踏三下";
                break;
        }
        return null;
    }
}
#endif
