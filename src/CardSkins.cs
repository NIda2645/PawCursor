#if PAW_CARD_LAB
// Saved ids are stable. The palette is applied only to the renderer's copy
// so removing a coat reveals the companion's exact previous outfit again.
internal static class CardSkins
{
    internal const int Count=32;

    internal sealed class Dye
    {
        internal readonly string Name,Description;
        internal readonly int Tier;
        internal readonly int Base,Bib,Detail,Iris,Paws,Tail,Accent,Edge,Glint;
        internal Dye(string name,int tier,string description,
            int coat,int bib,int detail,int iris,int paws,int tail,int accent,int edge,int glint){
            Name=name;Description=description;Tier=tier;
            Base=coat;Bib=bib;Detail=detail;Iris=iris;Paws=paws;Tail=tail;Accent=accent;Edge=edge;Glint=glint;
        }
    }
    static readonly Dye[] dyes={
        null,
        new Dye("星夜黑猫",3,"乌黑的短毛泛着银灰底绒，喉下只留一小簇白毛。",
            0x282631,0xe9e3d8,0x171620,0xecc35c,0x24232b,0x1c1a24,0x42414e,0x514c59,0xc6ccd0),
        new Dye("巧克力花斑",1,"乳白的鼻梁微微偏向一边，咖啡色的大斑从耳根落到背侧。",
            0xf3eadc,0xfffaf2,0x59362f,0x91af83,0xfdf5eb,0x4c332c,0x996548,0x694e47,0xfff2dc),
        new Dye("杏白净梵",1,"身上大半是暖白毛，耳畔一抹浅杏与杏色长尾遥相呼应。",
            0xfff5e9,0xfffbf5,0xcb8151,0x82a484,0xfff8f2,0xc48456,0xeab781,0x94756a,0xfff1dd),
        new Dye("奶糖虎斑",1,"额头有浅浅的山形纹，焦糖条纹从背脊舒展开，爪尖乳白。",
            0xe9a054,0xfff0d7,0x9c4b26,0xb28b40,0xfff0da,0x9c5832,0xcf7b38,0x815034,0xffe1b2),
        new Dye("浅杏渐层",2,"柔和的杏色从耳根晕开，绒毛尖透着一层淡淡的暖棕。",
            0xefc499,0xfff3df,0xb37550,0x91ab85,0xf6ddbe,0xcb895d,0xe5ac79,0x946550,0xffe2ba),
        new Dye("雾蓝虎斑",2,"雾蓝色的短毛间藏着深浅相间的细纹。",
            0x889ab0,0xf1f4f4,0x394966,0xcca357,0xe9eef1,0x39455a,0x53657c,0x3d4658,0xf6e4bb),
        new Dye("暖栗玳瑁",2,"深褐色与赤栗色的毛簇在背上交错，半边脸颊带着浅琥珀色。",
            0x59423c,0xc99970,0x342c2e,0xafb169,0x704d37,0x443134,0xcd7842,0x4b3633,0xe9ac65),
        new Dye("黑白燕尾",3,"黑背和白胸相接，鼻梁有一道微偏的白线，白脚尖有高有低。",
            0x292931,0xfff9ef,0x1b1c23,0xccab52,0xfaf1e2,0xfff6eb,0x393941,0x4c4445,0xe8e3d5),
        new Dye("霜银渐层",3,"银灰毛尖从头顶一路轻覆到背脊，脸颊和下巴几乎雪白。",
            0xe6e5e1,0xfffdfa,0x838994,0x73ac98,0xf7f5ef,0x676b73,0xadb1b9,0x787c84,0xffffff),
        new Dye("乌木云纹",3,"深茶底色上卷着浓淡相间的黑褐旋纹，尾梢颜色最深。",
            0x92623e,0xf2dcc3,0x392926,0xab944e,0xa37250,0x34282b,0xb47b4a,0x50352b,0xecc599),
        new Dye("赤金野兔色",4,"暖红棕的背毛有深色毛尖，耳朵和脊背的轮廓像描了一道茶色。",
            0xcd8147,0xf3d0a7,0x5c392b,0xc39e4d,0xa66136,0x573328,0xac5931,0x683e2e,0xf6c991),
        new Dye("淡三花",4,"浅杏、暖白和烟灰色的斑块顺着背部自然铺开。",
            0xf5e9d5,0xfffaf0,0x6b6870,0x99ac8b,0xfff7ee,0xf3eadd,0xe6a976,0x73615b,0xffe2b9),
        new Dye("月影",5,"深灰绒毛在肩侧映出柔和的银光，转过身能看见浅灰尾尖。",
            0x434450,0x868a94,0x242531,0xd6b360,0x302e39,0x969aa1,0x636676,0x484554,0xb2b8bf),
        new Dye("银霜重点色",5,"浅色鼻梁上浮出一道道细虎纹，耳尖与尾环也染着灰褐。",
            0xe6d9c9,0xfff6e7,0x534842,0x769eb7,0x706259,0x554740,0x9b8a7a,0x6a5b56,0xe6d5bf),
        new Dye("青灰踏雪",1,"青灰色的背毛，四爪像踩过一小片雪。",
            0x899298,0xfffbf2,0x394554,0xe6b459,0xfffbed,0x384450,0x747f88,0x465261,0xffeac0),
        new Dye("栗棕偏分",1,"浅栗和白毛在鼻梁偏向一侧交会，耳根和背部有深色毛尖。",
            0xd99f77,0xfff8ee,0x884d39,0x84ad8d,0xfff9f5,0x885240,0xc38162,0x795448,0xf5d4bc),
        new Dye("沙褐鱼骨纹",1,"几缕细长的深褐纹从脊背向两侧散开，喉下是浅米色。",
            0xc5ab89,0xf4e5ca,0x5d4d41,0xaf9550,0xd1b799,0x514137,0xa08868,0x705b47,0xefdebf),
        new Dye("焦糖渐层",2,"焦糖色从耳根晕开，脸颊和胸口留一片柔软的奶油白。",
            0xefb865,0xfff0d2,0x874821,0xbaa554,0xffe0af,0x85512f,0xcd7836,0x80513a,0xffe2b2),
        new Dye("丁香重点色",2,"温柔的米灰底毛搭配浅灰棕面罩，耳尖和爪子颜色略深。",
            0xf5e8dc,0xfdf3e9,0x8c7974,0x7b9fb0,0x9e8a84,0x907c77,0xc4aaa0,0x79625d,0xece0d9),
        new Dye("蓝灰花白",2,"鼻侧偏着一块蓝灰斑，另一侧耳根和后腰也藏着灰色。",
            0xf7f4ef,0xfffdf7,0x54616f,0xb99d4d,0xfaf9f6,0x515765,0x82909c,0x65707e,0xe4e6e6),
        new Dye("赤橘加白",3,"一片橘红从头顶延伸到背部，胸前长着蓬松的白毛，尾纹一深一浅。",
            0xd5763d,0xfff6e7,0x984620,0xb89048,0xfff8ee,0xffe8c7,0xe49555,0x7d4b34,0xffdeb3),
        new Dye("玳瑁加白",3,"深巧克力色和橘色毛簇勾出不对称的脸斑，胸口和前爪留白。",
            0x473937,0xfff8ed,0x29252b,0xb99750,0xfff6e7,0xc68753,0xc6783f,0x563830,0xe9b776),
        new Dye("雪地豹点",3,"细砂色的背上散着大小不一的褐斑，靠近腹侧慢慢变浅。",
            0xe3cfb4,0xfff5e2,0x806044,0x7ca4a2,0xe6cfae,0x634831,0xb39773,0x78654d,0xf8e4ca),
        new Dye("银灰大理石",4,"银灰侧腹的宽纹向肩后旋回，脊背颜色深，四爪透出银白。",
            0xa4a6a6,0xe9e6dd,0x41434a,0xb5a45e,0xd2d0c9,0x393941,0x787c81,0x565761,0xebe8df),
        new Dye("黑金渐层",4,"深色毛尖覆在金棕底绒上，颊边与胸口露出温暖的浅金色。",
            0xbb8a53,0xf5dfb7,0x3c302a,0xa0ae6f,0xc0925a,0x372d2a,0x86603e,0x524136,0xeed5a0),
        new Dye("蓝乳玳瑁",5,"蓝灰与乳杏色的长短毛簇自然交织，一缕浅色毛从鼻梁偏向耳边。",
            0x858992,0xf1dfca,0x525864,0xc09755,0xa49a8e,0x5e616d,0xe2b684,0x626067,0xf2d1a9),
        new Dye("海豹重点色",1,"奶油色的背毛渐渐变深，耳朵、鼻尖和爪子染上海豹棕。",
            0xf9ead1,0xfff6e7,0x472d30,0x49cafa,0x513234,0x39262c,0x95603e,0x69443b,0xe2f9ff),
        new Dye("琥珀三花",2,"琥珀色和墨黑色的斑块交错，一道白毛偏偏绕过鼻尖。",
            0xfff1cd,0xfffaee,0x302735,0x65bb8a,0xfffcf7,0x392735,0xed7f25,0x76402c,0xffb95c),
        new Dye("蓝陨石",2,"银蓝毛尖散着深浅不一的墨斑，一对棕色眉点跟着耳朵抬起来。",
            0xb7c5dd,0xfffbf5,0x262435,0x79c8f0,0xfffdf0,0xfff7ec,0xcf7339,0x383348,0x657397),
        new Dye("云豹金纹",3,"金褐色的云斑沿腰侧铺开，深色边缘留着一弯月牙。",
            0xd9ad78,0xffedce,0x493732,0x95a67b,0xf2d6ad,0x45312c,0x9d623e,0x584035,0xecbe81),
        new Dye("黑冰小丑",3,"小丑鱼专属。橘色小脸后面，雪白的宽腰带在黑鳍间弯弯绕绕。",
            0x272437,0xfff9ef,0x191827,0xe99240,0x393446,0xf8731d,0xff8620,0x473144,0xffffff),
        new Dye("星砂潮汐",4,"蝠鲼、刺鲀和翻车鱼的蓝背缀满白色小斑，游动时掠过一线水光。",
            0x14648c,0xe3fbf8,0x142c55,0x22cac1,0x117da6,0x244977,0x36d5c8,0x192e4e,0xfffee1)
    };

    static bool Valid(int v){return v>=1 && v<=Count;}
    internal static string Name(int v){return Valid(v)?dyes[v].Name:"原本花色";}
    internal static string Description(int v){return Valid(v)?dyes[v].Description:"恢复这只伙伴先前的花色。";}
    internal static int Tier(int v){return Valid(v)?dyes[v].Tier:0;}
    internal static Dye Palette(int v){return Valid(v)?dyes[v]:null;}
    // A zero host uses the first compatible stock companion. Some coats
    // need a species' own silhouette, even for an uncollected card preview.
    internal static int HostBuddy(int v){
        return v==31?100+CardTide.Clownfish:v==32?100+CardTide.Manta:0;
    }
    internal static bool Supports(int v,int id,int buddy){
        if(buddy==0)return Supports(v,id);
        if(!Valid(v)||id<0||id>=Cat.CoatCount||id!=(buddy>100?CardTide.BaseId(buddy-100):CardHome.BaseId(buddy)))return false;
        switch(v){
            case 27:return buddy==CardHome.Persian||buddy==CardHome.Fold;
            case 28:return buddy==CardHome.Cavy||buddy==CardHome.Fold||buddy==CardHome.Persian;
            case 29:return buddy==CardHome.Collie||buddy==CardHome.Corgi||buddy==CardHome.Dachshund;
            case 30:return buddy==CardHome.Bengal||buddy==CardHome.Serval;
            case 31:return buddy==100+CardTide.Clownfish;
            case 32:return buddy==100+CardTide.Manta||buddy==100+CardTide.Puffer||buddy==100+CardTide.Sunfish;
            default:return false;
        }
    }
    internal static bool Supports(int v,int id){
        if(!Valid(v) || id<0 || id>=Cat.CoatCount)return false;
        if(v==1)return id==0;
        if(HostBuddy(v)!=0)return false;
        if(v==27||v==28||v==30)return id<Cat.RedPanda||id==Cat.Cameo;
        if(v==29)return id>=AnimalBook.First&&AnimalBook.Get(id)!=null&&AnimalBook.Get(id).Kind=="shiba";
        if(id<AnimalBook.First)return true;
        var a=AnimalBook.Get(id);
        if(a==null || a.Guest!=GroveKind.None)return false;
        return a.Ham!=null || a.Kind=="fox" || a.Kind=="shiba" || a.Kind=="raccoon" ||
            a.Kind=="rabbit" || a.Kind=="lop" || a.Kind=="ferret" || a.Kind=="weasel";
    }

    internal static bool Refined(int v){
        return v>=1 && v<=26;
    }
    internal static void Apply(int id,ref PetLook value){
        if(value.CardCoat==0)return;
        if(value.Myth!=0 || !Supports(value.CardCoat,id,value.Buddy)){value.CardCoat=0;return;}
        // A buddy owns its material map. Its eye, nose, whisker and
        // accessory pigments must survive even while trying on a coat.
        if(value.Buddy!=0)return;
        Dye ink=dyes[value.CardCoat];
        const int opaque=unchecked((int)0xff000000);
        // Resolve the native iris before discarding any variety override.
        value[3]=Refined(value.CardCoat)?value.Colour(id,3):ink.Iris|opaque;
        value.Print=PrintType.Natural;value.Variety=0;
        value[0]=ink.Base|opaque;value[1]=ink.Bib|opaque;value[2]=ink.Detail|opaque;
        value[4]=(value.CardCoat==18 && id==Cat.Siamese?0x683b32:ink.Paws)|opaque;value[5]=ink.Tail|opaque;
        value[8]=ink.Accent|opaque;
    }
}
#endif
