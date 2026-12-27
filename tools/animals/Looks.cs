using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using Pocket;

internal enum PrintType { Natural, Blaze, Tips, Saddle, Splash, Socks=6, Freckles, Domino, Cap, Cheeks, Bib, Ring, Belt, Dapple, Brows, Wingmark }
internal enum HatType { None, Leaf, Beret, Knit, Ribbon }
internal enum CollarType { None, Scarf, Bell, Bow, Bandana }

// Each copy is a complete draft. Zero is "use the native pigment", including
// nuanced original coats. Nonzero colours are opaque ARGB, including black.
internal struct PetLook : IEquatable<PetLook>
{
    internal PrintType Print;
    internal bool Long;
    internal HatType Hat;
    internal CollarType Collar;
    int coat,bib,detail,eye,foot,tip,hat,neck,overlay;
    internal int this[int i] {
        get {switch(i){case 0:return coat;case 1:return bib;case 2:return detail;case 3:return eye;
            case 4:return foot;case 5:return tip;case 6:return hat;case 7:return neck;case 8:return overlay;default:throw new ArgumentException();}}
        set {switch(i){case 0:coat=value;break;case 1:bib=value;break;case 2:detail=value;break;case 3:eye=value;break;
            case 4:foot=value;break;case 5:tip=value;break;case 6:hat=value;break;case 7:neck=value;break;case 8:overlay=value;break;default:throw new ArgumentException();}}
    }
    public bool Equals(PetLook b){
        if(Long!=b.Long||Print!=b.Print||Hat!=b.Hat||Collar!=b.Collar)return false;
        for(int i=0;i<9;i++)if(this[i]!=b[i])return false;
        return true;
    }
    public bool IsBlush(int id){
        var a=AnimalBook.Get(id);
        return a!=null && (a.Gait==GaitType.Waddle || a.Ears==EarsType.Long&&a.Mask==MaskType.Plain);
    }
    public bool IsLining(int id){return id==0||id==9;}
    public int Colour(int id,int k){
        if(this[k]!=0)return this[k];
        var spec=AnimalBook.Get(id);
        if(id>=Outfits.Figure&&k==0)return Shelf.Tone(id-Outfits.Figure).ToArgb();
        if(id>=Outfits.Figure&&k==8)return unchecked((int)0xffffd675);
        if(k==8){
            switch(Print){
                case PrintType.Belt:case PrintType.Brows:return unchecked((int)0xfffff9e8);
                case PrintType.Wingmark:return unchecked((int)0xffb21e4a);
                case PrintType.Cheeks:return unchecked((int)0xfff49996);
                case PrintType.Socks:case PrintType.Ring:return unchecked((int)0xffffeed9);
                case PrintType.Domino:return unchecked((int)0xff6b443d);
                default:return spec==null?Cat.BaseColour(AnimalBook.Rig(id),2):spec.Gait==GaitType.Waddle?spec.Edge:spec.Detail;
            }
        }
        if(k==6)return Hat==HatType.Leaf?unchecked((int)0xff79ac56):unchecked((int)0xffd85752);
        if(k==7)return spec!=null && spec.Wear!=WearType.Leaf?spec.Accent:unchecked((int)0xff257e79);
        if(k==5&&spec!=null&&spec.Group=="mustelid")return spec.Detail;
        if(k==5&&spec!=null&&(spec.Ham!=null||spec.Muzzle==MuzzleType.Smooth))return spec.Inner;
        if(id>=Outfits.Figure)return unchecked((int)0xffffefb6);
        if(k==2 && IsLining(id))return unchecked((int)0xffff918b);
        if(k==2 && IsBlush(id))return spec.Inner;
        if(spec==null)return Cat.BaseColour(AnimalBook.Rig(id),k);
        bool bird=spec.Gait==GaitType.Waddle;
        switch(k){
            case 0:return spec.Coat;
            case 1:return spec.Cream;
            case 2:return bird?spec.Edge:spec.Detail;
            case 3:return spec.Iris;
            case 4:return bird?spec.Detail:spec.Sole;
            default:return bird?spec.Coat:spec.Bands>0?spec.Detail:spec.Cream;
        }
    }
    internal static PetLook Original(int id){
        var v=new PetLook();
        var a=AnimalBook.Get(id);
        if(a!=null){
            v.Long=a.Plush;v.Hat=a.Hat;v.Collar=a.Collar;v.Print=a.DefaultPrint;
        }
        if(id==AnimalBook.Honey||id==AnimalBook.Mist){
            bool mist=id==AnimalBook.Mist;
            int[] colors=mist?new[]{0x8592a0,0xfff7ee,0x39384c,0x4b9896,0x443a4b,0xc6d9e6}:
                new[]{0xd87e37,0xffedcd,0x642f2c,0x86442c,0x64312c,0xffce7c};
            for(int i=0;i<colors.Length;i++)v[i]=colors[i]|unchecked((int)0xff000000);
        }
        return v;
    }
    internal string Pack(){
        var b=new StringBuilder(Print+" "+Hat+" "+Collar);
        for(int i=0;i<9;i++)b.Append(" "+this[i].ToString("x8",CultureInfo.InvariantCulture));
        if(Long)b.Append(" long");
        return b.ToString();
    }
    internal static bool Read(int id,string text,out PetLook v){
        v=new PetLook();
        v.Long=text.EndsWith(" long",StringComparison.Ordinal);
        if(v.Long){
            var spec=AnimalBook.Get(id);
            if(spec==null||spec.Ham==null)return false;
            text=text.Substring(0,text.Length-5);
        }
        string[] fields=text.Split(' ');
        bool retired=fields[0]=="Heart"||fields[0]=="5";
        if(retired)fields[0]="Natural";
        if((fields.Length!=11&&fields.Length!=12) || !Enum.TryParse(fields[0],out v.Print) || !Outfits.PrintAllowed(id,v.Print)
            ||!Enum.TryParse(fields[1],out v.Hat) || !Enum.IsDefined(typeof(HatType),v.Hat)
            ||!Enum.TryParse(fields[2],out v.Collar) || !Enum.IsDefined(typeof(CollarType),v.Collar))return false;
        for(int i=0;i<fields.Length-3;i++){
            int c;
            if(fields[i+3].Length!=8||!int.TryParse(fields[i+3],NumberStyles.HexNumber,CultureInfo.InvariantCulture,out c)||
                (c!=0 && (uint)c>>24!=255))return false;
            v[i]=c;
        }
        if(retired)v[8]=0;
        return true;
    }
}

internal static class Outfits
{
    internal const int Figure=256;
    internal static readonly PrintType[] Stickers={PrintType.Natural,PrintType.Freckles,PrintType.Cheeks,PrintType.Dapple};
    internal static bool PrintAllowed(int id,PrintType print){
        return id<Cat.CoatCount?Array.IndexOf(AnimalBook.Patterns(id),print)>=0:id>=Figure && id<Figure+Shelf.Count && Array.IndexOf(Stickers,print)>=0;
    }
    internal static PetLook[] Saved=Originals();
    internal static PetLook[] Fitting;
    internal static string PathName;
    static PetLook[] Originals(){
        var a=new PetLook[Figure+Shelf.Count];
        for(int k=0;k<a.Length;k++)a[k]=PetLook.Original(k);
        return a;
    }
    internal static void Load(string folder){
        PathName=Path.Combine(folder,"outfits-v1.txt");
        Saved=Originals();Fitting=null;
        if(!File.Exists(PathName))return;
        try{
            foreach(string record in File.ReadAllLines(PathName)){
                int k=record.IndexOf(' '),id;
                PetLook item;
                if(k<1 || !int.TryParse(record.Substring(0,k),out id) || id<0 || id>=Saved.Length)continue;
                if(PetLook.Read(id,record.Substring(k+1),out item))Saved[id]=item;
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    internal static bool Save(PetLook[] looks){
        if(PathName!=null){
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(PathName));
                var rows=new List<string>();
                for(int i=0;i<looks.Length;i++)
                    if(!looks[i].Equals(PetLook.Original(i)))rows.Add(i+" "+looks[i].Pack());
                string tmp=PathName+".tmp";
                File.WriteAllLines(tmp,rows.ToArray(),new UTF8Encoding(false));
                if(File.Exists(PathName))File.Replace(tmp,PathName,null);else File.Move(tmp,PathName);
            }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
        }
        Saved=(PetLook[])looks.Clone();
        return true;
    }
}

internal sealed class AnimalFamily
{
    public string Code,Zh,En;
    public PrintType[] Designs;
    public List<int> Presets=new List<int>();
    public bool Tabs{get{return Code=="birds"||Code=="mustelid"||Code=="hamster";}}
    public AnimalFamily(string code,string zh,string en,params PrintType[] designs){
        Code=code;Zh=zh;En=en;Designs=designs;
    }
}

internal static partial class AnimalBook
{
    public const int Honey=14,Mist=15;
    public static int Rig(int id){return id==Honey||id==Mist?Cat.RedPanda:id;}
    static AnimalFamily[] families;
    internal static AnimalFamily[] Groups {
        get{
            if(families==null){
                var cats=new AnimalFamily("cat","猫咪","Cat",PrintType.Natural,PrintType.Freckles,PrintType.Splash,PrintType.Socks,PrintType.Domino);
                var panda=new AnimalFamily("panda","小熊猫","Red panda",PrintType.Natural,PrintType.Ring,PrintType.Freckles,PrintType.Blaze,PrintType.Saddle);
                var list=new List<AnimalFamily>{cats,panda};
                for(int k=0;k<First;k++)(Rig(k)==Cat.RedPanda?panda:cats).Presets.Add(k);
                for(int i=0;i<Count;i++){
                    Creature a=Items[i];
                    bool bird=a.Gait==GaitType.Waddle;
                    string key=bird?"birds":a.Group;
                    var f=list.Find(delegate(AnimalFamily x){return x.Code==key;});
                    if(f==null){f=new AnimalFamily(key,bird?"鸟类":a.Zh,bird?"Birds":a.En,a.Designs);list.Add(f);}
                    f.Presets.Add(First+i);
                }
                // Let new visitors discover flight and the duck first.
                // Existing ids stay immutable, including saved chick and penguin outfits.
                var birds=list.Find(delegate(AnimalFamily f){return f.Code=="birds";});
                if(birds!=null)birds.Presets.Sort(delegate(int l,int r){
                    int x=BirdOrder(Get(l).Kind),y=BirdOrder(Get(r).Kind);
                    return x==y?l.CompareTo(r):x.CompareTo(y);
                });
                families=list.ToArray();
            }
            return families;
        }
    }
    static int BirdOrder(string kind){
        switch(kind){
            case "duck":return 0;
            case "parrot":return 1;
            case "sparrow":return 2;
            case "crow":return 3;
            case "chick":return 4;
            default:return 5;
        }
    }
    internal static PrintType[] Patterns(int id){
        var a=Get(id);
        return a==null?For(id).Designs:a.Designs;
    }
    internal static string LineKey(int id){
        var a=Get(id);
        return a.Ham!=null?a.Ham.Line:a.Kind;
    }
    internal static AnimalFamily For(int id){
        foreach(var g in Groups)if(g.Presets.Contains(id))return g;
        throw new ArgumentException("Missing animal id "+id);
    }
}

internal sealed partial class Cat
{
    internal static int BaseColour(int id,int k){
        switch(k){
            case 0:return RGB(Furs[id]);
            case 1:return RGB(id==RedPanda?0xfff4da:id==4?0xf3f4f5:0xffedcf);
            case 2:return RGB(Marks[id]);
            case 3:return RGB(Irises[id]);
            case 4:return id==RedPanda?Espresso:RGB(0xfff5e8);
            default:return RGB(id==RedPanda?0xffb864:id==3?0xf48c45:Marks[id]);
        }
    }
    internal PetLook? Preview;
    PetLook look;
    int bellyPaint,patternPaint,footPaint,tipPaint,hatPaint,neckPaint,overlayPaint;
    bool originalSkin,tintBlush;
    void StartLook(int id){
        look=Preview??(Outfits.Fitting??Outfits.Saved)[id];
        tintBlush=look.IsBlush(id);
        overlayPaint=look.Colour(id,8);
        bellyPaint=look.Colour(id,1);patternPaint=look.Colour(id,2);
        footPaint=look.Colour(id,4);tipPaint=look.Colour(id,5);
        hatPaint=look.Colour(id,6);neckPaint=look.Colour(id,7);
        originalSkin=look.Print==PrintType.Natural&&look[0]==0&&look[1]==0&&look[2]==0&&look[4]==0&&look[5]==0;
        coat=AnimalBook.Rig(id);
    }
}
