#if PAW_CARD_LAB
using System;

// The position in each table is the saved item number. Append new styles.
internal static partial class CardWear
{
    internal const int HeadCount=34, NeckCount=32;
    sealed class Style
    {
        internal readonly string Name, Description;
        internal readonly int Tier;
        internal readonly int[] Paint;
        internal Style(string name,int tier,string description,params int[] paint){
            Name=name;Tier=tier;Description=description;Paint=paint;
        }
    }

    // Palettes are local to the model. A hat and a necklace never share
    // swatches, even if the stock outfit has saved custom cloth colours.
    static readonly Style off=new Style("不戴",0,"取下这件配饰。");
    static readonly Style[] heads={
        off,
        new Style("蜜橘",1,"一颗熟透的小橘子，叶尖还挂着露珠。",
            0xff9422,0xcc5627,0xffc240,0x438252,0xa5d554,0x784633,0xefff9c,0xfffae5),
        new Style("兔耳帽",1,"奶油色绒帽，两只粉耳朵一高一低。",
            0xfff7e7,0xbe8480,0xffbac5,0xed708b,0xf5cd97,0x6d3844,0xffe39d,0xffffff),
        new Style("蘑菇伞",1,"红伞盖缀满奶白斑点，伞下藏着一圈褶边。",
            0xef4246,0x9d2440,0xff7463,0xffeed1,0xe5a267,0x933924,0xffce71,0xfff7ee),
        new Style("草莓蛋糕",2,"夹着一层果酱，奶油上点着一根小蜡烛。",
            0xffc77f,0x9f4c40,0xff6e88,0xfffae1,0xe53054,0x50a65e,0xff9d21,0xfffdba),
        new Style("海风船长",2,"白色水手帽，藏蓝帽檐上别着一枚金锚。",
            0xfff9e8,0x19204a,0x3d66a5,0xef4346,0xe69522,0x34254c,0xffcd4e,0xfff7ac),
        new Style("叮当小丑",3,"弯弯的双色帽尖上，金铃随着脚步晃动。",
            0xe72b63,0x57235c,0xff7590,0x2ed5c5,0x126c8d,0xf17627,0xffc138,0xfffad5),
        new Style("星际飞碟",3,"圆舱里有位小乘客，舷灯绕着飞碟转圈。",
            0x7267db,0x352b73,0xc4a5ff,0x51d6f0,0x1577be,0x9bef6c,0xffcf41,0xebffff),
        new Style("浮光王冠",4,"小金冠贴着头顶，红宝石闪着细碎的光。",
            0xffba24,0xb15015,0xffde61,0xc32950,0x7f134b,0x36dccd,0xffed7d,0xfffde3),
        new Style("彩虹小马",4,"糖霜独角沿螺纹盘起，两侧卷着彩虹鬃毛。",
            0xfff2ed,0x513477,0xfa599a,0xffb62b,0x41d9bb,0x8470fc,0xffdf78,0xf7ffff),
        new Style("极光月舟",5,"弯月在极光里轻摇，一颗小星星悬在船头。",
            0x83f5eb,0x36317e,0x7486ff,0xffca49,0xee7ad6,0x45d8cd,0xfff09e,0xf8ffff),
        new Style("午后草帽",1,"浅麦色帽檐，缀着一圈红绸和奶白小雏菊。",
            0xefb861,0xbc6e3b,0xfdda8e,0xe04254,0x763941,0x698853,0xffe253,0xfff7d4),
        new Style("泡澡小鸭",1,"一只会歪头的橡皮鸭，背后藏着两颗小泡泡。",
            0xffcf27,0xb36d13,0xffea67,0xff8c1b,0x332e40,0x82e6ff,0xffe990,0xfffff6),
        new Style("面包师",1,"蓬松的厨师帽，红格布上别了一只小面包。",
            0xfaf1dd,0xa37a67,0xfff5f1,0xe4483e,0xae3147,0x77392a,0xf3a23d,0xfffcf3),
        new Style("三色团子",1,"抹茶、牛奶和草莓，三颗团子串起来刚刚好。",
            0x72c685,0x285d53,0xbbe9a1,0xfff5de,0xfc82a1,0x512c3c,0xe7a04d,0xfffbee),
        new Style("晴天风车",2,"天蓝色软帽，四叶风车在头顶悠悠转。",
            0x4ca2e0,0x2b4a87,0x8fd6ff,0xf45b52,0x2dcf9e,0x8257ab,0xffcf39,0xfffadd),
        new Style("王牌飞行员",2,"皮革小帽和黄铜护目镜，镜片映着天空。",
            0x99533a,0x472941,0xd78a49,0x43aadc,0x345591,0x773d26,0xeeb24b,0xe6ffff),
        new Style("雨后蓝莓",2,"蓝紫色小圆伞，伞尖挂着晶亮的雨滴。",
            0x6553ab,0x353470,0x96a2f1,0x8bdbf3,0x2583b7,0x64c599,0xffe596,0xdffaff),
        new Style("南瓜夜灯",2,"南瓜眯起眼睛，瓜梗旁一片卷叶轻轻颤。",
            0xff8b1c,0x893529,0xffad22,0x491f3a,0x80c352,0x347255,0xffc830,0xfff586),
        new Style("蒸汽小火车",3,"小火车开到耳朵旁，烟囱里冒出一团团蒸汽。",
            0xe23736,0x39284c,0xffbd50,0x3788ae,0x1c506e,0xe75221,0xffcd49,0xfffbea),
        new Style("暮色巫师",3,"弯弯的帽尖挂着星星，走路时也在摇晃。",
            0x493286,0x241d4b,0x7961c6,0xef8148,0xab396f,0xcb9ae6,0xffbf32,0xfff29e),
        new Style("游金鱼灯",3,"水红色鱼灯在头顶浮游，纱尾一点点散开。",
            0xec4840,0x90303d,0xff933d,0xfff1c2,0x3c2446,0xff7577,0xffd428,0xfff7c3),
        new Style("新春醒狮",4,"绣球、卷眉和大眼睛。抖抖脑袋，醒狮也眨一眨眼。",
            0xec3941,0x522133,0xfd7b3f,0xfff4d2,0x2f293b,0x28b9a8,0xffc32c,0xfffbcb),
        new Style("云端旅店",5,"一座糖果塔楼，云朵托着一盏小灯缓缓起伏。",
            0x81ccd9,0x453669,0xc6b1ff,0xfde0a0,0xeb6b9b,0x6b71d7,0xffd66c,0xfffff4),
        new Style("袖珍星系",5,"一大一小两颗卫星沿着星环追逐。",
            0x6e6cf1,0x312450,0xbaa8ff,0x62edec,0xfe92ce,0x3576c9,0xffd057,0xfcffdc),
        new Style("布谷鸟钟",3,"钟摆一晃，小鸟悄悄从屋檐下探头。",
            0xc37a3f,0x472335,0xffc378,0xe9402d,0x8e362d,0xfe6655,0xffcc23,0xfffddd),
        new Style("迷你潜艇",4,"螺旋桨在转，潜望镜探出头来，后面冒出一串泡泡。",
            0xfbaa20,0x14335c,0x95f5fe,0x298def,0xe96431,0xef4542,0xffdd48,0xf4ffff),
        new Style("珊瑚小岛",2,"珊瑚枝间冒出小泡泡，海星躲在柔软的沙床上。",
            0x29afbf,0x254a70,0x8cefe4,0xf75e5c,0x319776,0xff94a4,0xffc33b,0xfdfced),
        new Style("喷水小鲸",2,"小蓝鲸尾巴一翘，头顶的水柱跟着一起一落。",
            0x4387d8,0x273561,0xe4fbfa,0x3867bf,0x55e2fb,0xff8a8f,0xffd450,0xf9ffff),
        new Style("刨冰企鹅",2,"一杯蓝莓碎冰，一颗小樱桃，还有探头的小企鹅。",
            0x53c4f3,0x243b62,0x9ee9f6,0xf5719b,0x362241,0xeb3935,0xffb42d,0xf8fdf6),
        new Style("海角灯塔",3,"红白灯塔立在小小的礁石上，灯光绕着塔顶巡航。",
            0x2b8fcb,0x273058,0x9aebfc,0xed4138,0x5a3440,0x66d4ef,0xffc12b,0xfffef5),
        new Style("复古耳机",1,"三道音量条轻轻跳动，连耳朵也想跟着打拍子。",
            0x41ccb9,0x393457,0xbcfbf0,0xf75f5c,0x185579,0xc85e9b,0xffcc54,0xfffdee),
        new Style("云朵热气球",4,"条纹气球浮在两朵白云之间，藤篮随风摇摆。",
            0x7950bc,0x633e52,0xfff2d9,0xf5706a,0xb67236,0x61dddb,0xffbc48,0xfffefa),
        new Style("清露睡莲",3,"浅粉的莲瓣舒展开，一颗露珠在花瓣上打滚。",
            0x41ddf4,0x28465c,0xffe0ef,0xd94784,0x48995b,0xff94bd,0xffcc55,0xfffff6),
        new Style("旋转木马",5,"彩灯亮起来，三匹小木马沿着金色轨道缓缓旋转。",
            0x49d0cf,0x4d3369,0xfff0b5,0xd4597d,0x524186,0xe33e5d,0xffc142,0xfffbf1)
    };
    static readonly Style[] necks={
        off,
        new Style("水手领",1,"海蓝翻领滚着白边，胸前系一条红领巾。",
            0x3666b9,0x1f2a67,0xfffbed,0xf33549,0x991c3b,0xff8683,0xffc646,0xfffae2),
        new Style("向日葵",1,"两片绿叶，托着一朵朝阳开的花。",
            0x4e9b5c,0x215467,0xadd94e,0xffb920,0x8e452f,0xda7624,0xffe969,0xfff1c3),
        new Style("救生圈",2,"红白相间的充气圈，海浪蓝的绳扣挂在前面。",
            0xf5433a,0xbc2138,0xfff6dc,0x39cae1,0x215891,0x86dbed,0xffc147,0xffffff),
        new Style("绒球冬领",2,"一圈蓬松白绒，两颗绒球错落垂在胸前。",
            0xb44e98,0x632f70,0xfff5df,0xe66299,0xd8b2cb,0xffb9bc,0xffcb65,0xfffef7),
        new Style("蝴蝶胸针",3,"蓝紫蝶翼缓缓扇动，金线勾出翅脉。",
            0x744ed0,0x302459,0xc59bff,0x30cddd,0x1378ba,0xee68b8,0xffc350,0xfffaea),
        new Style("许愿星坠",3,"深蓝丝带下，一颗镶着蓝宝石的金星轻轻摇晃。",
            0x344394,0x342059,0x648ee7,0x17b6ec,0x2760bd,0xe97620,0xffd14c,0xfffaec),
        new Style("彩糖花环",4,"彩糖串成一圈，夹着几朵小白花。",
            0xff6287,0x2b806f,0xff942d,0x46d8c0,0x9773ef,0x59a4fa,0xffda49,0xfff9e9),
        new Style("极光双翼",5,"两扇羽翼从肩头舒展，胸前嵌着一颗极光石。",
            0x6c65cb,0x393070,0xb888ff,0x39e8dc,0x5285ec,0xf384d0,0xffdc70,0xecfffb),
        new Style("萝卜围脖",1,"一根带着嫩叶的胡萝卜，摇摇晃晃挂在胸口。",
            0x85bf49,0x237040,0xcbe774,0xff8731,0xb53b25,0x57ac55,0xffc546,0xfff3cd),
        new Style("荷包蛋",1,"烤面包色的绒带，正中别一枚太阳蛋。",
            0xe09956,0x954332,0xfff5d8,0xffbe39,0xe67012,0xce6c40,0xffd448,0xfffff3),
        new Style("森林邮差",1,"一封寄给你的信，封蜡上还有个小爪印。",
            0x39785f,0x5b3d34,0xf9c67b,0xfff0bb,0x9a5a37,0xd83a41,0xffc13c,0xfffef9),
        new Style("糖霜雨云",2,"奶油软云落下三颗摇晃的蓝色雨滴。",
            0x5899e0,0x3852a1,0xbbdfff,0xfffff1,0x47cde7,0x6c7ace,0xd4f8ff,0xffffff),
        new Style("蜂蜜小罐",2,"小蜜蜂守在罐沿上，金色蜂蜜刚刚溢出来。",
            0xe39630,0x5b3931,0xffe48b,0xe77022,0x8c451f,0x77cecb,0xffbd26,0xfff7cb),
        new Style("口袋相机",2,"复古小相机，蓝色玻璃镜片里有一个小光点。",
            0x2a8a8c,0x25334c,0x99e1d5,0xffefce,0x304f8e,0x69b6ec,0xf9ab39,0xffffff),
        new Style("蝙蝠礼结",3,"圆圆的小蝙蝠在胸前扑棱翅膀，露出两颗尖牙。",
            0x6e4bad,0x2b225c,0x9985ef,0xc74891,0x583594,0xf69aa9,0xffc552,0xfffdd8),
        new Style("午后怀表",3,"齿轮包住一只金表，细小的指针一圈圈转动。",
            0x83543c,0x36253b,0xf3a74f,0xfff0b2,0x459a99,0xe75835,0xffc83b,0xfffad6),
        new Style("如意绣球",3,"交织的小金结，下面的两束流苏一长一短。",
            0xe03c41,0x881e43,0xff8b44,0xfbec8d,0x27b492,0xec5256,0xffc735,0xfff5b0),
        new Style("人鱼珍珠",4,"七瓣小贝壳里，一颗粉白珍珠闪着细碎的光。",
            0x7bd7dc,0x53378d,0xa7ebff,0xf797ba,0x8f73c9,0xf7c7e5,0xffd768,0xfffbf6),
        new Style("熔火龙翼",4,"两片小龙翼护着一颗火种，翼膜跟着呼吸张合。",
            0xc33648,0x571a41,0xff6442,0xf89d32,0x8c2049,0xfc4d36,0xffd251,0xfff496),
        new Style("星河沙漏",5,"透明的沙漏里缓缓落下星尘，沙子漏完会翻个身。",
            0x556ed2,0x342751,0xa694ff,0x61d6ef,0x8762ec,0xe889e7,0xffd374,0xfffbd6),
        new Style("糖果扭蛋机",2,"扭一扭小旋钮，彩糖在玻璃球里蹦来蹦去。",
            0xf03356,0x63254b,0x92edf8,0xff7087,0x5a9cf4,0x3bcb72,0xffcf24,0xfffeed),
        new Style("萤火提灯",3,"灯笼一明一暗，两只小萤火虫绕着灯芯飞。",
            0x396664,0x382a55,0x9cd762,0xbef566,0x734832,0x78be42,0xffaf30,0xfffb9a),
        new Style("纸船远航",3,"张起一面小白帆，纸船随着浪花起伏。",
            0x3277bc,0x293572,0xc9f7ff,0x38bde3,0x424494,0xf65638,0xffcb54,0xfffdea),
        new Style("掌心花房",4,"一朵小花在金边玻璃罩里摇头晃脑，旁边闪着微光。",
            0x3b9977,0x365555,0x88e4eb,0xa0df53,0x773649,0xff91ab,0xffd34c,0xfefbf0),
        new Style("黄铜船舵",1,"风向变了，小船舵也跟着慢慢偏转。",
            0x214f96,0x243549,0xbd6936,0xb96e39,0x623332,0x19a9c2,0xffc74d,0xfffcee),
        new Style("软糖水母",2,"透亮的软糖伞帽一鼓一收，触手像细丝带一样漂浮。",
            0x8968cd,0x272046,0xa4ebff,0xb38bff,0x613373,0xf399cc,0xf6d654,0xfffbf7),
        new Style("鲷鱼烧包",2,"一只烤得金黄的小挎包，鱼鳞和尾巴都做成了酥皮。",
            0xaa4e31,0x4c2a32,0xf5b555,0xe28828,0x823428,0xee7a4a,0xffb63f,0xfffadb),
        new Style("越洋罗盘",3,"黄铜边框里，一根红蓝指针随小伙伴转动。",
            0x157bbd,0x1b3450,0xf6f3cb,0xe83e44,0x992a40,0x4dd9ab,0xffb945,0xfffffa),
        new Style("磁带随身听",1,"把一盒夏天挂在脖子上，两枚小卷轮转个不停。",
            0x44345f,0x272443,0x72d5ff,0xf86584,0x35315f,0x76e6cd,0xffd746,0xfffad7),
        new Style("林间望远镜",2,"两片薄荷绿的镜片里，映着林间漏下来的光。",
            0x358c78,0x243e56,0x82f9ed,0x996a4d,0x2f5a53,0x4cc7b6,0xfbd16c,0xfffde1),
        new Style("一池金鱼",4,"微型的金边池塘，两条小鱼追着对方的尾巴游。",
            0x368ca6,0x15335c,0x76d8e3,0xfb593e,0x29466b,0xffa738,0xffc954,0xfffef0),
        new Style("星光摩天轮",5,"六节彩色小座舱绕着星星转，始终稳稳朝下。",
            0x464288,0x342554,0x98edff,0xf5707d,0x824dcc,0x4ed5ae,0xffc344,0xfffef0)
    };

    static Style Get(bool head,int value){
        var table=head?heads:necks;
        return value>0 && value<table.Length?table[value]:off;
    }
    internal static string Name(bool head,int value){return Get(head,value).Name;}
    internal static string Description(bool head,int value){return Get(head,value).Description;}
    internal static int Tier(bool head,int value){return Get(head,value).Tier;}
    internal static int[] Colours(bool head,int value){return Get(head,value).Paint;}
    internal static bool Supports(bool head,int value,int id){
        return id>=0 && id<Cat.CoatCount && (value>=0 && value<=(head?HeadCount:NeckCount) ||
            value>=101 && value<=104);
    }
    internal static void Apply(ref PetLook look,bool head,int value){
        if(value<0 || value>(head?HeadCount:NeckCount))throw new ArgumentOutOfRangeException("value");
        if(head){
            look.CardHead=(byte)value;
            if(value!=0)look.Hat=HatType.None;
        }else{
            look.CardNeck=(byte)value;
            if(value!=0)look.Collar=CollarType.None;
        }
    }
}

internal sealed partial class Cat
{
    // Two holes in the byte part map, between insect wings and the snake
    // and between the last snake segment and the perching birds.
    const int HBase=84,HDeep=85,HLight=86,HAccent=87,HDetail=88,HSpot=89,HGold=90,HGlow=91;
    const int NBase=162,NDeep=163,NLight=164,NAccent=165,NDetail=166,NSpot=167,NGold=168,NGlow=169;
    readonly int[] headDyes=new int[8],neckDyes=new int[8];

    // Sweep a highlight across the enamel before the parallel light pass.
    // No per-pixel animation arithmetic or changes to the shared swatches.
    void WearPalette(bool top,int style,double t){
        var colours=top?headDyes:neckDyes;
        Array.Copy(CardWear.Colours(top,style),colours,colours.Length);
        int rarity=CardWear.Tier(top,style);
        if(rarity<4)return;
        if(rarity==5){
            double dusk=.5-.5*Math.Cos(t*1.64);
            if(top){
                colours[0]=Blend(colours[0],0xffa0ed,.71*dusk);
                colours[2]=Blend(colours[2],0x47edd7,.82*dusk);
                colours[5]=Blend(colours[5],0xa573fe,.89*dusk);
            }else{
                colours[2]=Blend(colours[2],0x98ffff,.8*dusk);
                colours[3]=Blend(colours[3],0xe38fff,.79*dusk);
                colours[4]=Blend(colours[4],0x26cfc7,.74*dusk);
                colours[5]=Blend(colours[5],0x8d9dff,.66*dusk);
            }
        }
        for(int i=0;i<7;i++){
            double phase=Ease.Fraction(t*.31-i*.071);
            double flash=.38*Ease.Pulse(phase,.23,.15);
            if(i!=1)colours[i]=Blend(colours[i],0xfffdec,flash);
        }
    }
    int CardWearInk(int id,double shade){
        bool top=id<NBase;
        int i=id-(top?HBase:NBase);
        int rgb=(top?headDyes:neckDyes)[i];
        if(i==7)return RGB(rgb);
        double light=shade>0?shade*.44:-shade*.28;
        if(i==6 && shade>.18)light+=.4*Ease.Ramp(shade,.18,.42);
        return Blend(rgb,shade>0?0xfff9e7:0x260f39,light);
    }
}
#endif
