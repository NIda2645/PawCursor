#if PAW_CARD_LAB
// Stable collection numbers. The stock skeleton supplies contact timings and
// gaze. Geometry, feather groups, fins and local material masks are built here.
internal static class CardTide
{
    internal const int Eagle=1,Flamingo=2,Toucan=3,Dove=4,Cockatoo=5,Crane=6,
        Kingfisher=7,Puffin=8,Dolphin=9,Humpback=10,Puffer=11,Manta=12,
        Clownfish=13,Salamander=14,Fiddler=15,Seahorse=16,Hummer=17,Swallow=18,
        Pelican=19,Dragonfly=20,Walrus=21,Narwhal=22,Mudskipper=23,HornedFrog=24,
        Rex=25,Trike=26,Stego=27,Longneck=28,Pterosaur=29,Ankylo=30,
        Croc=31,Cobra=32,Lobster=33,Sunfish=34,Hammerhead=35,Manatee=36,
        Maratus=37,Beetle=38,Luna=39,Glaucus=40,Bobtail=41,Angler=42;
    internal const int Count=Angler;
    const int CrowRig=71,DuckRig=64,ParrotRig=66,SparrowRig=69,GlideRig=47,CrawlRig=50,
        HoverRig=56,LeapRig=53,BipedRig=7,FootRig=3,BeetleRig=58,MothRig=57;

    sealed class Entry
    {
        internal readonly string Name,Note;
        internal readonly int Tier,Id;
        internal readonly PetLook Look;
        internal Entry(int value,int recipe,int rarity,string name,string note,params int[] colors){
            Id=AnimalBook.First+recipe;Tier=rarity;Name=name;Note=note;
            var v=new PetLook{Buddy=(byte)(100+value)};
            for(int i=0;i<colors.Length;i++)v[i]=unchecked((int)0xff000000)|colors[i];
            Look=v;
        }
    }
    // Body, bib, detail, iris, feet, flight feathers, hat, collar, accent.
    static readonly Entry[] all={
        null,
        new Entry(Eagle,CrowRig,3,"白头海雕","迎风张开宽阔的翅膀，翼尖的长羽一根根分开。",
            0x654132,0xfff9e8,0x382935,0xffb530,0xffb232,0x33293a,0x398caa,0xec6950,0xffc839),
        new Entry(Flamingo,CrowRig,2,"火烈鸟","长颈弯成一道弧，歇脚时轻轻收起一条腿。",
            0xff96a5,0xffd6cd,0xff527b,0xffcb45,0xed6780,0x372f42,0x43bdaf,0xed6881,0xffbdad),
        new Entry(Toucan,ParrotRig,2,"巨嘴鸟","金橙色大喙微微向下弯，末端点了一滴墨。",
            0x23273b,0xfff4ce,0xf94a37,0x4cb7ea,0x6e90b4,0x303653,0x25ab99,0xea543d,0xffaf25),
        new Entry(Dove,SparrowRig,1,"白鸽","乳白的尾羽铺成小扇子，颈侧闪过一抹青紫。",
            0xf4f5ff,0xfffef7,0x7da5b1,0x995d43,0xe97883,0xc2cce6,0xebc155,0x84b6c7,0xf08d84),
        new Entry(Cockatoo,ParrotRig,2,"葵花凤头鹦鹉","脑袋一歪，弯弯的柠檬黄冠羽跟着竖起来。",
            0xfff9e8,0xfffdf4,0xffde54,0x6795a8,0x817795,0xe6e3cd,0x1ba990,0xec814e,0x413b49),
        new Entry(Crane,CrowRig,3,"丹顶鹤","朱红的头顶衬着黑白长颈，起飞时长腿向后舒展。",
            0xf8f5ef,0xfffdf2,0x222737,0xc8803f,0x464055,0x2b3042,0xfbc047,0xcf4d44,0xa3a66d),
        new Entry(Kingfisher,SparrowRig,1,"翠鸟","蓝绿的背羽闪着亮斑，尖喙朝前，掠过水面。",
            0x1196ac,0xf58e39,0x184b76,0x674538,0xff7441,0x1767a2,0xffc450,0xf36b3f,0x22334a),
        new Entry(Puffin,DuckRig,1,"海鹦","黑头巾下露出白脸蛋，彩喙和橘红脚蹼格外醒目。",
            0x293042,0xfffaf0,0x41566d,0x7b4f43,0xf58034,0x1c2335,0x55bcd4,0xf35638,0xff643c),
        new Entry(Dolphin,GlideRig,2,"宽吻海豚","圆额头下藏着微笑，尾鳍一上一下轻拍水面。",
            0x71bada,0xe1f7ff,0x3975a3,0x34628e,0x7db0d6,0x4c91bc,0xffbb4d,0x317fbd,0x56dabf),
        new Entry(Humpback,GlideRig,3,"座头鲸","长长的白色胸鳍慢慢划开，露出下颌的细褶。",
            0x285486,0xe8f6f5,0x142c55,0x5394bf,0xbbdef1,0x19395d,0xffc660,0x49c4bd,0x84b1ce),
        new Entry(Puffer,GlideRig,1,"刺鲀","圆滚滚的肚皮鼓起来，短短的小刺也跟着立起。",
            0xf4bf57,0xfff2c6,0x975733,0x498d9a,0xda873e,0xf2a544,0x6ba7c8,0xf07c45,0xff9974),
        new Entry(Manta,GlideRig,3,"蝠鲼","宽大的胸鳍像双翼一样起伏，细尾巴在身后划出弧线。",
            0x29456d,0xf0f8ff,0x172441,0x46a8b6,0x3b77aa,0x385480,0xf3c357,0x4ec9c4,0x90d5ec),
        new Entry(Clownfish,GlideRig,1,"小丑鱼","黑边的白腰带绕过橙色身子，扇形尾鳍左右摇摆。",
            0xff7c24,0xfffae9,0x30283c,0xd59542,0xf25422,0xffad34,0x43cabe,0x427fcc,0xff9952),
        new Entry(Salamander,CrawlRig,1,"火蝾螈","漆黑的背上散落金色斑点，贴着地面迈开短腿。",
            0x26283a,0x4a4a56,0xffcf32,0xffba31,0x28253a,0x36334b,0x64c7b3,0xe36a42,0xffac21),
        new Entry(Fiddler,CrawlRig,2,"招潮蟹","高高举起一只大螯，向路过的伙伴挥手。",
            0xe5753a,0xffda9e,0x9d3534,0x7aa294,0xf79043,0xd65734,0x68aece,0xe65436,0xffbb53),
        new Entry(Seahorse,GlideRig,2,"海马","一对小鳍轻轻振动，卷成螺旋的小尾巴跟着舒展。",
            0xffb343,0xffebad,0xd46028,0x2b93a1,0xf89038,0xf58040,0x54bdb4,0xe5793b,0xff7850),
        new Entry(Hummer,SparrowRig,2,"红喉蜂鸟","双翅扫出小小的八字，悬在半空探出长喙。",
            0x27ad86,0xecffe8,0xd62059,0x3f6964,0x483344,0x277285,0xf7cc4a,0xea5362,0x271d35),
        new Entry(Swallow,SparrowRig,1,"家燕","短喙下系着一小片红，转弯时剪刀尾会张开。",
            0x27436e,0xfff3e2,0xd95c38,0x7688a2,0x574858,0x182741,0x7ad3ec,0xebe0a5,0x252435),
        new Entry(Pelican,DuckRig,2,"白鹈鹕","长喙下的橙色喉囊一鼓一收，像刚捞到一口鱼。",
            0xfffcf2,0xffe3b3,0xee8973,0x509ab4,0xee8b46,0x343345,0x61baad,0xef9551,0xffb439),
        new Entry(Dragonfly,HoverRig,1,"蓝蜻蜓","两对翅膀交替拍动，蓝色长尾像一串小珠子。",
            0x389cd6,0xd6f8ff,0x224267,0x5ddabc,0x26334e,0x80cdee,0xffac35,0x77dabe,0x51e6c9),
        new Entry(Walrus,CrawlRig,2,"海象","两颗象牙从胡子里探出来，前鳍划水，后鳍轻轻舒展。",
            0xb8744a,0xf0bb84,0x704239,0x765440,0x874d3d,0x70433e,0xffc45c,0x789ebd,0x54302a),
        new Entry(Narwhal,GlideRig,3,"独角鲸","额前伸出一根螺纹长牙，浅色斑点从背上一路洒到尾巴。",
            0x7f93c5,0xf0f2ff,0x4e658f,0x3e6096,0x9ea5d3,0x4a6dae,0x5bbfca,0xffb43b,0xffebb9),
        new Entry(Mudskipper,CrawlRig,1,"弹涂鱼","眼睛顶在头上张望，两片胸鳍像小桨一样向后划。",
            0x879351,0xffdd8f,0x4a5631,0xf6c958,0xba7e3d,0x526d47,0xffb947,0x64dcbc,0x58d7ce),
        new Entry(HornedFrog,LeapRig,2,"南美角蛙","小角翘在眼睛上方，蹬一下后腿就弹了出去。",
            0x8ebf36,0xffe8a1,0x733d27,0xf7a52c,0xb8c43a,0x518437,0xf59342,0x60be87,0xf8b833),
        new Entry(Rex,BipedRig,2,"小霸王龙","迈开有力的后腿，一对小短手兴奋地抓了抓。",
            0x5dbe77,0xffeda9,0x287357,0xff9a45,0x47845c,0x287d60,0xf7bb38,0xf77536,0xfcc554),
        new Entry(Trike,FootRig,2,"三角龙","扇形头盾上一圈小尖角，点头时三根长角一起晃。",
            0x9397e9,0xffe6c6,0x5c51a3,0x39bdda,0x6260ad,0x7d70c8,0xffc343,0x57cacc,0xffb661),
        new Entry(Stego,FootRig,1,"剑龙","两排晚霞色背板一路排到尾巴，四枚尾刺随步轻轻摆动。",
            0x68b99c,0xffeda9,0x238d80,0x387264,0x4d8e79,0xf36d56,0xf7bd46,0xf87b48,0xffad4c),
        new Entry(Longneck,FootRig,2,"腕龙","伸出长脖子四处张望，走累了便把下巴放低。",
            0x65c9d8,0xffefbb,0x2a94b7,0x52619c,0x4994a6,0x458aad,0xf8cf53,0x4dd1bb,0x67e8c9),
        new Entry(Pterosaur,CrowRig,3,"翼龙","迎风亮出长长的头冠，张开的翼膜随翅骨舒展。",
            0xf58b43,0xffe1ac,0xdb5144,0x4a8282,0x754a3b,0xb1434d,0x67d6b9,0x617edf,0xffbe55),
        new Entry(Ankylo,FootRig,2,"甲龙","背甲一片压着一片，沉甸甸的尾锤慢半拍才甩回来。",
            0xc79359,0xffecb9,0x845640,0x3f857e,0xa3744e,0x835143,0xf7cc55,0x48c3b0,0xf8c466),
        new Entry(Croc,CrawlRig,1,"小鳄鱼","四条短腿贴向身侧，摆动长尾从水中游过。",
            0x78a946,0xffe9a6,0x385c3c,0xffb44d,0x567737,0x527939,0xe2b644,0xf76b54,0xc4d752),
        new Entry(Cobra,GlideRig,2,"眼镜蛇","盘成一圈抬头张望，颈部的花纹展开，舌尖轻轻一探。",
            0xbb7736,0xffde98,0x49333b,0xfca636,0xf45464,0x7c4435,0xf9bf43,0xcf644b,0xffb748),
        new Entry(Lobster,CrawlRig,2,"龙虾","两只大钳子轮流开合，长触须从头顶向外探出。",
            0xe44238,0xffb773,0x972b3f,0x73b3b9,0xed6735,0xb53139,0x5edace,0x3ab3a1,0xff804d),
        new Entry(Sunfish,GlideRig,1,"翻车鱼","圆盘一样的身体慢慢摇晃，一上一下两把大鳍推着它向前游。",
            0x81a8c1,0xe1f6ff,0x47638d,0xffbf63,0x5982a3,0x456792,0x5dd0ba,0xf47558,0x8cbedd),
        new Entry(Hammerhead,GlideRig,3,"双髻鲨","一双大眼睛分列在锤头两端，新月形尾鳍左右一甩就转了弯。",
            0x5792b9,0xe4f4ff,0x32486f,0x76caca,0x4b83a6,0x3a6295,0x51c19a,0xff9c37,0x8ac8dc),
        new Entry(Manatee,GlideRig,2,"海牛","捧起小鳍肢蹭一蹭脸颊，宽圆的尾巴像船桨一样上下划。",
            0x979cae,0xe1dfea,0x645264,0x698ab3,0x737f9b,0x697a9a,0xffbd51,0x4dada7,0xd3c5c0),
        new Entry(Maratus,LeapRig,2,"孔雀跳蛛","抬起一对长足，身后的小彩扇跟着左右摆。",
            0x35465b,0xffedd7,0xf2623d,0x31d9cd,0x283349,0x245a91,0xffd454,0xfa7d5b,0x29c3c4),
        new Entry(Beetle,BeetleRig,1,"独角仙","头顶一根分叉的长角，起飞时先掀开两片硬鞘。",
            0x7b3e31,0xf6b36d,0x341f2b,0x65d9cd,0x47262a,0xa95d32,0xffbd52,0x61d8be,0xe39953),
        new Entry(Luna,MothRig,2,"绿尾大蚕蛾","薄荷绿的翅膀缀着月牙斑，两条细长的尾突随风飘。",
            0x91e1af,0xfff6dd,0x894253,0x429aa3,0x713c37,0x49bfa2,0xf9cb62,0xd97a60,0xfbc55a),
        new Entry(Glaucus,GlideRig,3,"蓝龙海蛞蝓","六簇蓝色鳃枝像小扇子，在水里一张一合。",
            0x67cbef,0xf3f7ff,0x184792,0x41cad4,0x2996da,0x3459b5,0xf5c450,0xf36557,0x2664bf),
        new Entry(Bobtail,GlideRig,2,"耳乌贼","小耳朵似的鳍轻轻拍动，卷起的腕足探向前方。",
            0xe08cbd,0xffe6cd,0x8f4990,0x49c2c8,0xb871b5,0xd067a3,0xf8c23a,0x55cfba,0xffbd8a),
        new Entry(Angler,GlideRig,3,"深海鮟鱇","额前的小灯一摇一晃，脸颊上也亮起一串光点。",
            0x4c548d,0xb8d6ee,0x242550,0x54e7d5,0x6667ae,0x323874,0xe3ac58,0x32cbbf,0x8dfaf0)
    };
    // Studio action order: clean, explore, pounce, reply, turn and triple tap.
    // Quiet animals can answer with motion and water sounds.
    static readonly string[,] captions={
        {null,null,null,null,null,null},
        {"理羽毛","侧头寻食","振翅腾空","鸣一声","昂首踱步","拍翅三连"},
        {"理羽毛","侧头探看","长腿起飞","鸣一声","长腿踱步","拍翅三连"},
        {"梳羽毛","点头起舞","振翅起飞","啼一声","歪头招手","拍翅三连"},
        {"梳羽毛","跳步啄食","振翅起飞","咕咕叫","雀跃欢跳","拍翅三连"},
        {"理羽毛","点头起舞","展翅起飞","鸣一声","歪头招手","拍翅三连"},
        {"理羽毛","低头探看","展翅腾空","长鸣一声","迈步起舞","拍翅三连"},
        {"理羽毛","跳步探看","振翅掠过","啾一声","雀跃欢跳","拍翅三连"},
        {"理羽毛","低头觅食","振翅起飞","轻叫一声","展翅摇摆","拍翅三连"},
        {"低头探看","摆头嬉戏","摆尾冲刺","哨音回应","摇身游动","吻端三点"},
        {"低头探看","摆头探路","摆尾快游","轻轻鲸鸣","摇身游动","连点三下"},
        {"低头探看","鼓起肚皮","摆尾快游","咕噜一声","鼓腮摇摆","连点三下"},
        {"俯身滑翔","舒展双鳍","贴水掠过","划水回应","摆鳍滑行","连点三下"},
        {"低头探看","摆头探路","摆尾快游","咕噜冒泡","摇身游动","连点三下"},
        {"擦擦嘴角","摆头探路","贴地快跑","轻拍水面","摆尾扭身","轻拍三下"},
        {"摇摇大螯","探头张望","摆足划水","咔哒一声","挥螯摇摆","挥螯三下"},
        {"低头探看","探头张望","摆鳍快游","水滴轻响","卷尾摇摆","连点三下"},
        {"理羽毛","点头探看","振翅掠过","振翅嗡鸣","悬停摇摆","拍翅三连"},
        {"理羽毛","跳步啄食","振翅掠过","啾啾叫","雀跃欢跳","拍翅三连"},
        {"理羽毛","低头觅食","展翅起飞","轻声回应","展翅摇摆","拍翅三连"},
        {"转头梳理","展开双翅","振翅掠过","振翅嗡鸣","欢快盘飞","轻点三下"},
        {"蹭蹭脸","摆头探路","划鳍快游","划水回应","摆头摇身","拍鳍三下"},
        {"低头探看","摆头探路","摆尾快游","水中回声","摇身游动","连点三下"},
        {"蹭蹭脸","摆头探路","划鳍快游","轻拍水面","摆尾摇身","拍鳍三下"},
        {"前足擦眼","鼓鼓腮","蓄力一跳","呱呱叫","连蹦两下","轻拍三下"},
        {"歪头蹭蹭","踏踏脚","蹬腿小跳","嗷呜一声","摇摆踏步","短爪三拍"},
        {"晃晃尖角","低头探看","蹬地跃起","低吼一声","转身摆尾","踏脚三下"},
        {"晃晃脑袋","俯身伸脚","蹬地跃起","低声回应","转身摆尾","踏脚三下"},
        {"晃晃长颈","俯身探看","蹬地跃起","低吟一声","转身摆尾","踏脚三下"},
        {"整理翼膜","侧头探看","展翼腾空","鸣一声","昂首踱步","拍翼三连"},
        {"晃晃脑袋","俯身伸脚","蹬地跃起","甲片轻响","甩甩尾锤","踏脚三下"},
        {"抬抬长吻","摆头探路","摆尾突进","低吼一声","摆尾扭身","轻拍三下"},
        {"低头探路","吐信探看","贴地突进","轻吐蛇信","探头摇摆","连点三下"},
        {"晃晃触须","摆头探路","摆足划水","双钳轻响","挥钳摇摆","挥钳三下"},
        {"低头探看","摆鳍探路","摆鳍快游","划水回应","摇身游动","连点三下"},
        {"俯身探看","摆头探路","摆尾冲刺","划水回应","摆头游动","连点三下"},
        {"低头探看","探头张望","摆尾快游","咕噜一声","摇身游动","连点三下"},
        {"擦擦眼睛","展开彩扇","蹬足一跳","轻轻回应","举足起舞","点足三下"},
        {"摆摆触角","掀开翅鞘","展翅飞起","振翅嗡鸣","转身振翅","点足三下"},
        {"摆摆触角","舒展翅膀","振翅掠过","轻轻振翅","翩翩起舞","点足三下"},
        {"低头探看","伸展鳃枝","顺流快游","水声轻响","摇身游动","连点三下"},
        {"低头探看","探出腕足","摆鳍快游","咕噜冒泡","摇身游动","连点三下"},
        {"低头探看","摇摇灯笼","摆尾快游","咕噜一声","摇身游动","连点三下"}
    };
    internal static string ActionName(int v,int key){
        int i=key==12?5:key==8?4:key>=0&&key<=3?key:-1;
        return i>=0&&Valid(v)&&v<captions.GetLength(0)?captions[v,i]:null;
    }
    internal static bool Swims(int v){
        return v>=Dolphin&&v<=Seahorse&&v!=Salamander ||
            v>=Walrus&&v<=Mudskipper || v==Croc || v>=Lobster&&v<=Manatee ||
            v>=Glaucus&&v<=Angler;
    }
    static bool Valid(int v){return v>0&&v<=Count;}
    internal static string Name(int v){return Valid(v)?all[v].Name:"";}
    internal static string Description(int v){return Valid(v)?all[v].Note:"";}
    internal static int Tier(int v){return Valid(v)?all[v].Tier:0;}
    internal static int BaseId(int v){return Valid(v)?all[v].Id:-1;}
    internal static PetLook Look(int v){return Valid(v)?all[v].Look:new PetLook();}
}
#endif
