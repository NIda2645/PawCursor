#if PAW_CARD_LAB
// Stable reward numbers. Each one borrows the gait and skeleton of an
// existing built-in companion, so no external pack is needed on reload.
internal static class CardMyths
{
    internal const int Moon=1,Qilin=2,Pixiu=3,Phoenix=4,Fox=5,Dragon=6;
    internal const int Tiger=7,Tortoise=8,Pegasus=9,Baku=10,SunCrow=11,Baize=12;
    internal const int CloudWhale=13,Griffin=14,Blossom=15,Moonlet=16,Mushroom=17,Snail=18;
    internal const int ClockMouse=19,FrostDeer=20,Sapling=21,Firefly=22,Magma=23,Crane=24,Teapot=25;
    internal const int KunPeng=26,LionDance=27,Merling=28;
    internal const int Eclipse=29,Kappa=30,Opera=31,Kui=32;
    internal const int Yeti=33,Genie=34,Mimic=35,Ember=36;
    internal const int Count=Ember;

    sealed class Cub
    {
        internal readonly string Name,Story;
        internal readonly int Id,Tier;
        internal readonly PetLook Preset;
        internal PetLook Look { get; private set; }

        internal Cub(byte myth,int recipe,int tier,string name,string story,params int[] colors)
        {
            Name=name;Story=story;Id=AnimalBook.First+recipe;Tier=tier;
            var look=new PetLook{Myth=myth};
            for(int i=0;i<colors.Length;i++)look[i]=colors[i]|unchecked((int)0xff000000);
            Preset=look;Look=look;
        }
        // Store the old paint for exact migration. Slots 6 and 7 belong to
        // the wearer, even if the palette of the species itself changes.
        internal Cub Tones(int coat,int bib,int detail,int eyes,int feet,int tail,int accent){
            var v=Preset;
            int[] rgb={coat,bib,detail,eyes,feet,tail,accent};
            for(int i=0;i<rgb.Length;i++)v[i==6?8:i]=rgb[i]|unchecked((int)0xff000000);
            Look=v;return this;
        }
    }

    // Coat, bib, markings, iris, paws, tail, hat, collar, accent.
    static readonly Cub[] cubs={
        null,
        new Cub(Moon,4,4,"桂月玉兔","耳畔开了桂花，蹦一蹦就洒下一点月光。",
            0xe9edff,0xfffcf3,0x7880d9,0x7354b2,0xb3b0ef,0xffce61,0xe5a83a,0x8493e4,0xf9b441),
        new Cub(Qilin,2,4,"青芽麒麟","独角上冒出嫩芽，云鬃跟着脚步轻摇。",
            0x8ce0c0,0xfff6d9,0x15887d,0x12776d,0x336766,0x39bfa2,0xfdc555,0x249483,0xfeb548)
            .Tones(0xacd6c2,0xfbf1d7,0x326e65,0x286e63,0x425951,0x67a894,0xe2ab4b),
        new Cub(Pixiu,9,4,"招财貔貅","尾巴卷着一枚小钱，睡着也舍不得松开。",
            0xffc766,0xfff4d6,0xcd473c,0x984c30,0xb14a31,0xe28133,0xc83229,0x2f9286,0xffdf72)
            .Tones(0xedbb6a,0xfbf0d4,0xac503b,0x7a4334,0x984436,0xca783c,0xe9bc66),
        new Cub(Phoenix,11,4,"焰羽雏凤","抖抖小翅膀，五根长尾羽依次扬起。",
            0xff8956,0xffefb6,0xf57263,0x96453c,0xffbd35,0xe93851,0xffbd40,0xd73945,0xffd54e)
            .Tones(0xef9260,0xfff1c9,0xc95242,0x823e31,0xc98637,0xc9473e,0xf4bc5a),
        new Cub(Fox,0,5,"桃雪九尾狐","九条绒尾迎风散开，尾尖飘出桃花瓣。",
            0xfff0e9,0xfffff6,0xc9426a,0xb13868,0xb76576,0xff8fa8,0xf05471,0xca4672,0xffb451)
            .Tones(0xfceee5,0xfffbf5,0xa54f5c,0x86434b,0x9d6158,0xe19891,0xe0a264),
        new Cub(Dragon,10,5,"沧海灵龙","两绺龙须随风轻摆，小龙总爱追着宝珠跑。",
            0x50cae0,0xe8ffef,0x2857a3,0x115b92,0x3455a1,0x2679c2,0xffca60,0x1d69b0,0xffc458)
            .Tones(0x87c1c9,0xe6f8ed,0x2f567d,0x285678,0x375674,0x477f9b,0xe7b852),
        new Cub(Tiger,14,3,"霜铃白虎","小虎尾翘起来，铃铛摇出一串雪花。",
            0xe9f6ff,0xfff9ed,0x324882,0x158cbc,0xa3b8dc,0x62cfe8,0xe55237,0xf59f3e,0xf7be33)
            .Tones(0xedf2f3,0xfffaf0,0x46566e,0x548a93,0xa2afc6,0x819ab6,0xe5b269),
        new Cub(Tortoise,50,4,"莲池玄武","莲花开在龟背上，小蛇绕着花苞探头打招呼。",
            0x67c8a2,0xffefb3,0x205069,0x235373,0x51a098,0x248a86,0x3585a1,0xffb043,0xfb8bb9),
        new Cub(Pegasus,3,4,"照夜天马","抖开两扇羽翼，鬃毛和长尾一起扬起来。",
            0xfff6e7,0xffe4ce,0x7861a6,0x2b92ba,0x70599a,0xe882bf,0xf99d73,0x3f96bd,0x66cfdf)
            .Tones(0xf8f0df,0xf0ddd0,0x655980,0x527788,0x645573,0xb2acca,0x9583ab),
        new Cub(Baku,18,3,"织梦小貘","鼻尖打个卷，把飘来的小噩梦吸进肚子。",
            0x9288e7,0xffedcf,0x493878,0x8751a9,0x57467b,0xff8cb5,0x7a5cda,0xe99685,0xffc553)
            .Tones(0xa49bc4,0xf4ecdb,0x524567,0x625586,0x433850,0xc8919e,0xdbaf74),
        new Cub(SunCrow,72,5,"朝霞金乌","三足小乌一展翅，背后的太阳就亮起一圈金芒。",
            0x343263,0xe97542,0x36254f,0xff9837,0xffb237,0xf55035,0xeb5f35,0xffc248,0xffcb38)
            .Tones(0x373250,0xd78047,0x32243f,0xe2a444,0xdc993f,0xca5432,0xf3bb52),
        new Cub(Baize,6,5,"太平白泽","额心的琉璃眼悄悄睁开，云须轻轻打一个结。",
            0xfcf4db,0xfffcf0,0x427d9e,0x3f7cbb,0x4d83a1,0x6dcac1,0xdb6444,0xffbd62,0xc74546)
            .Tones(0xf4edda,0xfffbf2,0x4a707f,0x477588,0x577586,0x84b4a8,0xa24f42),
        new Cub(CloudWhale,7,5,"晴空云鲸","一朵云托起圆滚滚的小鲸鱼，头顶喷出两弯彩虹。",
            0x68ceff,0xfffbf6,0x286cb6,0x183e76,0x162349,0xff8eac,0xffc55f,0x8798fb,0xb4e8ff),
        new Cub(Griffin,1,4,"晨风狮鹫","狮尾一晃，低头行个礼，背上的大翅膀齐刷刷展开。",
            0xfff1d5,0xfffcf9,0x744331,0x269ea7,0xba693a,0xf4a33e,0xfaad35,0x319ba8,0x168184)
            .Tones(0xf3e1bf,0xfbf7ec,0x614331,0x567e73,0x985f3e,0xd49544,0x4c7469),
        new Cub(Blossom,57,4,"绯樱花精","花瓣一片片舒展，翅膀扇起一阵樱花雨。",
            0xffa2c4,0xffebcc,0x983162,0x823b6c,0x462147,0xe14c78,0x59c79e,0xffc253,0x35b482)
            .Tones(0xf6bbbf,0xfff0d9,0x974657,0x804254,0x513341,0xcc737e,0x63966c),
        new Cub(Moonlet,56,5,"星轨月灵","坐着一弯小月亮，伸手接住绕回来的星星。",
            0x7256cc,0xf0ecff,0x413798,0x5d57ca,0x231945,0xff92ca,0xffb935,0x1ea4cd,0x69dbf9)
            .Tones(0x7869ad,0xf5f0fc,0x493d73,0x5f5597,0x2e284b,0xd898ae,0x93bfce),
        new Cub(Mushroom,53,3,"萤火菇灵","顶着一把蘑菇小伞，打个哈欠，惊起几只萤火虫。",
            0xff6853,0xffefb4,0x973e35,0x8b4f1b,0x462432,0xffa542,0x9ae35d,0xc37419,0x3d9565),
        new Cub(Snail,51,3,"蜜橙螺仙","背上的小屋冒出白烟，窗户里还有邻居探出头。",
            0xf9a038,0xffefbf,0x983b40,0x804217,0x532633,0xef5942,0xfac64b,0x5da48b,0x36ada6)
            .Tones(0xedac5d,0xfff0cc,0x89463c,0x733a27,0x513131,0xca6642,0x458576),
        new Cub(ClockMouse,19,3,"发条钟鼠","小耳朵上的齿轮转起来，尾巴末端的发条跟着上紧。",
            0x74d4cd,0xfff3d1,0x8a4c3d,0x45909a,0x532b31,0xf69049,0xda593a,0x498c9c,0xfcd05e)
            .Tones(0x9fbfbe,0xf8ecca,0x754638,0x4d8080,0x4b302c,0xd69051,0xd9ac5b),
        new Cub(FrostDeer,13,5,"冰川角鹿","低下头许个愿，枝角结出一串亮闪闪的冰晶。",
            0xa0c5ff,0xebfdff,0x365199,0x4a5abe,0x437097,0x5be2f3,0x644cba,0x7df2dd,0xeb95e2)
            .Tones(0xa8c5df,0xf2fcff,0x455e82,0x506887,0x566e83,0x81bbc4,0xb3a6d2),
        new Cub(Sapling,43,4,"雨林木灵","两只小树根捧着种子，轻轻一吹就长出了花。",
            0xa46038,0xffdf9d,0x713c2c,0x58392d,0x472620,0x9bdc56,0x5ba140,0xda7659,0x27936c)
            .Tones(0xaa714e,0xf3d7a6,0x68422c,0x543827,0x442721,0x97b76a,0x387355),
        new Cub(Firefly,47,5,"萤灯小龙","尾灯亮了，暖光沿着一节节灯笼游到鼻尖。",
            0xd94735,0xffdfa1,0x773132,0xe0563c,0x472346,0xf48636,0xfa5f29,0xe79f38,0x339e95)
            .Tones(0xc75742,0xf8d398,0x713531,0xac4736,0x4e2b30,0xe38b47,0x498176),
        new Cub(Magma,23,4,"熔岩刺团","背后的小火山噗噗冒泡，软刺缝里溅出星火。",
            0x54416e,0xffd7a0,0x362343,0xf68327,0x34172d,0xee4f35,0xffb130,0xe65536,0xff9e32)
            .Tones(0x736377,0xf9d3ac,0x433649,0xa05131,0x382b37,0xc55939,0xffad4b),
        new Cub(Crane,69,4,"纸鹤信使","折纸翅膀一张一合，藏在胸口的小信封打开了。",
            0xfff9e6,0xffe4cd,0xa14144,0x714363,0x40314c,0xf65c65,0x805349,0xbb3e49,0x57b9ad)
            .Tones(0xfff9ea,0xf3dfcc,0x9b5146,0x5e4245,0x453139,0xcc5553,0x77938c),
        new Cub(Teapot,65,3,"茶壶精灵","壶盖悄悄顶起来，藏在里面的小茶团探出脑袋。",
            0xe1f5ee,0xffefc4,0x236680,0x407786,0x163353,0x469fbb,0xc2a648,0x3688aa,0x6dd8ac)
            .Tones(0xe2f0eb,0xf7e8c3,0x385d6d,0x4b777f,0x2a4051,0x6094a4,0x76b7a2),
        new Cub(KunPeng,71,5,"云海鲲鹏","小鲲跃出水面，两片鱼鳍化作一双金翅。",
            0x186583,0xfff5ce,0x163a61,0xffa141,0x101a41,0xf5723c,0x37b7ac,0xdc794e,0x17c6b6)
            .Tones(0x30677b,0xf8ebc8,0x223d59,0xda8d44,0x132135,0xd78349,0x68b1aa),
        new Cub(LionDance,12,5,"锣鼓醒狮","卷眉一抖，摇头摆尾来采青。咔哒一声，嘴里蹦出一枚小元宝。",
            0xe23535,0xfff5d7,0x861934,0x25c7ac,0x311731,0xff8031,0xf07824,0x4fb993,0x26b29b),
        new Cub(Merling,8,5,"月泉鲛灵","小鲛灵捧着一枚扇贝，眼角滑下的水滴在贝壳里变成明珠。",
            0x9ee6fa,0xe9fff9,0x2c438c,0x36dac3,0x212044,0xbf79ed,0xc763b3,0x1fb7bf,0xf783af)
            .Tones(0xb6dde7,0xf0fcf9,0x475182,0x489c93,0x30284a,0x9a8ec4,0xd997a5),
        new Cub(Eclipse,2,5,"逐月天狗","金月绕过流星尾，小天狗一口衔住，悄悄咬成了一弯月牙。",
            0x32325f,0xffe1b3,0x27224a,0xf9933b,0x120f33,0x8067cf,0x61bec8,0xb6463f,0xf55245)
            .Tones(0x403d5f,0xf8e0bb,0x2e2845,0xde913a,0x241d36,0x877ba8,0xb87753),
        new Cub(Kappa,44,3,"荷盘河童","头顶小池塘，怀里一根脆黄瓜。啊呜一口，溅起几朵水花。",
            0x83ce58,0xfff0bb,0x205953,0x377e70,0x183139,0x379c52,0xeac34b,0x419a79,0xf47a92)
            .Tones(0x9ac478,0xf9eecb,0x345950,0x3a735d,0x2e3f38,0x508d5e,0xd1858a),
        new Cub(Opera,20,5,"变脸灵猫","水袖一扬，红脸换成蓝脸。眨眨眼，又换了一张金脸。",
            0xe33343,0xfff7dc,0x331939,0x4fcfdd,0x181427,0x1157ad,0xe11c41,0x417bc3,0x30c1c1)
            .Tones(0xbe4038,0xfff2dc,0x372635,0x58898a,0x251b24,0x3c5269,0xd6a456),
        new Cub(Kui,5,4,"雷鼓夔牛","两只弯角蓄满雷光，独脚往下一踏，咚！闪电从鼓边跳出来。",
            0x2a99aa,0xffedc3,0x234471,0xf0ac38,0x172544,0x215e94,0xffb438,0x9c625b,0xdb4935)
            .Tones(0x477d85,0xfaedcd,0x344c65,0xca8d42,0x273240,0x3b637c,0xb55b44),
        new Cub(Yeti,45,3,"绒雪球怪","毛茸茸的大手搓呀搓，掌心里站起一只小雪人。",
            0xe9f8ff,0x98dbff,0x304a90,0x4f7fb2,0x131c4c,0x548bc9,0xf7ad42,0xf05c73,0xf05153)
            .Tones(0xeaf4fc,0xb9d9ef,0x41587f,0x567898,0x223247,0x7697b6,0xca756e),
        new Cub(Genie,58,5,"许愿灯灵","一缕蓝烟托起长耳灯灵，伸手一点，金星顺着灯嘴飞出来。",
            0x4ad3db,0xc6fcff,0x3150a3,0x2458c5,0x1e1648,0x7559d6,0xf09439,0xffbb53,0xe74782),
        new Cub(Mimic,66,4,"飞翼宝箱","拍拍小翅膀，箱盖咔哒一弹，金币在空中翻了几个跟头。",
            0xaf543b,0xfff5d3,0x6e3442,0x67ccff,0x291637,0x52bace,0x307bae,0xe9993d,0xf14c68)
            .Tones(0xa56544,0xfceece,0x633b36,0x8ac2c9,0x311d22,0x7aaeba,0xc86e59),
        new Cub(Ember,1,5,"炽焰幼龙","撑开一对小骨翼，猛地打了个喷嚏，鼻尖冒出一串火苗。",
            0xf25336,0xffe1a3,0x673046,0x57e8d8,0x271732,0x7f2753,0x30b5ba,0xff9a37,0xff932d)
            .Tones(0xd9663d,0xf9dfb0,0x683c42,0x70b0a7,0x382129,0x8b3e3a,0xe59344)
    };

    static bool Valid(int value){return value>0&&value<=Count;}
    internal static string Name(int value){return Valid(value)?cubs[value].Name:"";}
    internal static string Description(int value){return Valid(value)?cubs[value].Story:"";}
    internal static int Tier(int value){return Valid(value)?cubs[value].Tier:0;}
    internal static int BaseId(int value){return Valid(value)?cubs[value].Id:-1;}
    internal static PetLook Look(int value){return Valid(value)?cubs[value].Look:new PetLook();}
    internal static void RefreshTones(ref PetLook v){
        if(!Valid(v.Myth))return;
        var cub=cubs[v.Myth];
        if(cub.Preset[0]==cub.Look[0]||v[0]!=cub.Preset[0])return;
        for(int i=1;i<6;i++)if(v[i]!=cub.Preset[i])return;
        for(int i=0;i<6;i++)v[i]=cub.Look[i];
        if(v[8]==cub.Preset[8])v[8]=cub.Look[8];
    }
    internal static bool Aquatic(int value)
    {
        return value==Dragon||value==Tortoise||value==CloudWhale||value==KunPeng||
            value==Merling||value==Kappa;
    }
    // Both the walking preview and the desktop trail follow the same
    // airborne / swimming gait as the body solver.
    internal static bool Floats(int value)
    {
        return Aquatic(value)||value==Phoenix||value==Pegasus||value==SunCrow||
            value==Griffin||value==Blossom||value==Moonlet||value==Firefly||
            value==Crane||value==Genie||value==Mimic||value==Ember;
    }

    // The studio's six shortcuts play wash, knead, pounce, reply, happy
    // and three taps. Describe the contacts actually used by each rig.
    static readonly string[,] actions={
        {null,null,null,null,null,null},
        {"揉揉脸","刨刨地","月下飞跳","月光轻响","连蹦两下","三连拍"},
        {"抖抖鬃毛","俯身邀玩","腾云小跳","铃儿响","欢快转身","轻踏三下"},
        {"擦擦脸","搓搓爪","跃起扑击","金玉叮当","站起探头","三连拍"},
        {"理理羽毛","低头轻啄","振翅小跳","火星轻响","摇摆起舞","拍翅三连"},
        {"抖抖绒毛","俯身邀玩","九尾飞扑","轻声回应","甩尾转圈","三连拍"},
        {"理理龙须","搓搓爪","破浪前游","水花响","探身张望","三连拍"},
        {"揉揉脸","搓搓爪","小虎飞扑","风铃响","站起探头","三连拍"},
        {"擦擦嘴角","摆头探路","划水前游","池水响","摆尾扭身","划水三下"},
        {"甩甩鬃毛","俯身行礼","轻盈飞跃","踏风声","欢快转身","轻踏三下"},
        {"擦擦鼻子","捧着吃","快步窜出","梦泡轻响","抬头张望","三连拍"},
        {"理理羽毛","侧头寻宝","展翅起飞","振羽声","神气踱步","拍翅三连"},
        {"揉揉脸","低头刨地","腾空蹦跳","轻声回应","连蹦两下","三连拍"},
        {"转头梳鳍","拍鳍摇摆","腾云小跳","云海回声","摆尾起舞","拍鳍三连"},
        {"抖抖绒毛","俯身行礼","跃起飞扑","振羽声","欢快转圈","三连拍"},
        {"整理花瓣","舒展双翼","振翅掠过","花间轻响","翩翩起舞","轻拍三下"},
        {"擦擦脸","伸伸手","轻盈掠过","星光轻响","欢快盘飞","轻拍三下"},
        {"擦擦眼睛","鼓鼓腮","蓄力一跳","露珠轻响","连蹦两下","轻拍三下"},
        {"擦擦嘴角","探头张望","向前快爬","水泡响","晃晃小屋","轻点三下"},
        {"擦擦脸","捧着吃","快步窜出","发条声","站起探头","三连拍"},
        {"抖抖耳朵","低头行礼","冰上飞跃","冰铃响","欢快转身","轻踏三下"},
        {"擦擦脸","揉揉种子","蹲身小跳","树叶响","张手转圈","轻拍三下"},
        {"低头探路","探头张望","乘风前游","萤灯轻响","探头摇摆","连点三下"},
        {"揉揉脸","捧着吃","快步窜出","火星响","站起探头","三连拍"},
        {"整理纸翼","点头小跳","展翅起飞","折纸声","雀跃欢跳","拍翅三连"},
        {"侧身看看","低头找找","轻盈跳起","茶水响","左右摇摆","轻拍三下"},
        {"转头梳鳍","探头寻宝","腾空跃起","海浪声","左右摇摆","拍鳍三连"},
        {"抖抖狮头","俯身行礼","醒狮飞跃","铃响两声","醒狮转身","三连拍"},
        {"侧身梳理","捧贝摇摆","跃出水面","明珠落水","摆尾起舞","轻拍三下"},
        {"抖抖绒毛","俯身邀玩","腾空扑月","对月轻吠","甩尾转圈","三连拍"},
        {"擦擦眼睛","揉揉肚子","划水前游","池水响","张手转圈","轻拍三下"},
        {"拂袖擦脸","拢拢袖子","小步快跑","轻喵一声","举袖探头","轻拍三下"},
        {"擦擦脸","低头探看","独脚一跃","雷鼓响","连蹦两下","轻点三下"},
        {"擦擦鼻子","搓搓雪球","雪地小跳","雪花响","张手转圈","轻拍三下"},
        {"揉揉眼睛","伸伸手","乘烟飞起","星光轻响","绕灯飞舞","轻拍三下"},
        {"理理翅膀","点头寻宝","弹起飞扑","金币叮当","展翅摇摆","拍翅三连"},
        {"抖抖鳞片","俯身邀玩","展翅飞扑","火苗轻响","甩尾转圈","三连拍"}
    };
    internal static string ActionName(int v,int key){
        if(!Valid(v))return null;
        int index=key==8?4:key==12?5:key>=0&&key<=3?key:-1;
        if(index>=0)return actions[v,index];
        if(v==KunPeng||v==Teapot||v==Merling||v==CloudWhale||v==Tortoise||
            v==Kappa||v==Mimic||v==Genie||v==Firefly){
            if(key==7)return "俯身滑行";
            if(key==10)return "低头小憩";
            if(key==11)return "舒展醒来";
            if(key>=4&&key<=6)return key==4?"左侧轻拍":key==5?"右侧轻拍":"两侧轻拍";
        }
        return null;
    }
}
#endif
