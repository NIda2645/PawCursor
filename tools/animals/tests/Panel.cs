using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Pocket;

// Exercise the same commands the panel exposes. Only reachable hit zones
// count. Render every step from the real paint path and keep selected frames.
sealed partial class StudioWindow
{
    void ClickCard(string tag,int index){
        foreach(HitZone z in zones){
            if(z.Tag!=tag||z.Index!=index)continue;
            string actual;int i;
            if(!FindZone(Point.Round(new PointF((z.Rect.Left+z.Rect.Width*.5f)*dpi,(z.Rect.Top+z.Rect.Height*.5f)*dpi)),out actual,out i)
              ||actual!=tag||i!=index)throw new InvalidDataException("Covered control "+tag+" "+index);
            Dispatch(tag,index);
            using(var b=Frame(1,false)){}
            return;
        }
        throw new InvalidDataException("Unreachable control "+tag+" "+index);
    }
    void Shot(string dir,string name,bool night){
        using(var b=Frame(1,night))b.Save(Path.Combine(dir,name+".png"));
    }
    int IndexOf(string kind){
        for(int i=0;i<AnimalBook.Groups.Length;i++)if(AnimalBook.Groups[i].Code==kind)return i;
        return -1;
    }
    internal void ShootStyles(string dir){
        int fox=IndexOf("fox");
        if(fox<0)return;
        ClickCard("lookSpecies",fox);
        ClickCard("lookView",1);
        ClickCard("tab",3);
        Shot(dir,"outline-on",false);
        ClickCard("bodyOutline",0);if(Cat.BodyOutline)throw new InvalidDataException("Toggle off failed");
        Shot(dir,"outline-off",false);
        Shot(dir,"outline-night",true);
        ClickCard("bodyOutline",0);if(!Cat.BodyOutline)throw new InvalidDataException("Toggle on failed");
        ClickCard("tab",0);
        ClickCard("lookView",0);
        Shot(dir,"presets",false);
        ClickCard("lookTab",1);
        ClickCard("lookPrint",(int)PrintType.Splash);
        ClickCard("lookPart",8);ClickCard("lookPaint",10);
        Shot(dir,"pattern",false);
        ClickCard("lookTab",2);
        ClickCard("lookHat",(int)HatType.Beret);ClickCard("lookPaint",10);
        ClickCard("lookNeck",(int)CollarType.Scarf);ClickCard("lookPaint",15);
        Shot(dir,"wear",false);
        ClickCard("lookAll",0);
        int bunny=IndexOf("rabbit");
        if(bunny>=0){
            ClickCard("lookSpecies",bunny);ClickCard("lookTab",2);
            ClickCard("lookHat",(int)HatType.Knit);ClickCard("lookPaint",12);
            ClickCard("lookNeck",(int)CollarType.Bow);ClickCard("lookPaint",12);
            Shot(dir,"bunny",true);
            ClickCard("lookAll",0);
        }
        ClickCard("lookSpecies",0);
        Shot(dir,"cats",false);
        ClickCard("lookAll",0);
        int hamster=IndexOf("hamster");
        if(hamster>=0){
            ClickCard("lookSpecies",hamster);
            Shot(dir,"hamster",false);
            ClickCard("lookLong",1);Shot(dir,"long",false);
            ClickCard("lookBreed",3);Shot(dir,"robo",false);
            ClickCard("lookBreed",4);ClickCard("lookView",2);Shot(dir,"chinese",false);
            ClickCard("lookAll",0);
        }
        int pear=IndexOf("milkfrog");
        if(pear>=0){
            ClickCard("lookSpecies",pear);
            ClickCard("role",AnimalBook.Groups[pear].Presets[1]);
            ClickCard("lookTab",1);
            ClickCard("lookPrint",(int)PrintType.Wingmark);
            Shot(dir,"sigil",false);
            ClickCard("lookView",2);Shot(dir,"milk-side",false);
            ClickCard("lookAll",0);
        }
        int mustelid=IndexOf("mustelid"),birds=IndexOf("birds");
        if(mustelid>=0){
            ClickCard("lookSpecies",mustelid);
            ClickCard("lookView",0);Shot(dir,"mustelid",false);
            ClickCard("lookAll",0);
        }
        if(birds>=0){
            ClickCard("lookSpecies",birds);
            Shot(dir,"birds",false);
            ClickCard("lookBreed",1);Shot(dir,"parrot",true);
            ClickCard("lookBreed",2);Shot(dir,"sparrow",false);
            ClickCard("lookBreed",3);Shot(dir,"crow",true);
            ClickCard("lookAll",0);
        }
        ClickCard("lookCast",1);Shot(dir,"bubu",false);
        ClickCard("lookTab",1);ClickCard("lookPaint",12);
        ClickCard("lookPrint",(int)PrintType.Freckles);ClickCard("lookPaint",9);
        Shot(dir,"print",false);
        ClickCard("lookTab",2);ClickCard("lookHat",2);ClickCard("lookNeck",1);Shot(dir,"bud",false);
        ClickCard("lookAll",0);ClickCard("lookCast",2);ClickCard("lookTheme",0);
        ClickCard("role",26);ClickCard("lookTab",2);ClickCard("lookHat",3);ClickCard("lookNeck",3);
        ClickCard("lookTheme",2);Shot(dir,"balls",false);
        ClickCard("lookAll",0);Shot(dir,"together",false);
    }
    internal int CheckStyleRoute(string folder){
        var s=new State{Book=new Roster(),Coat=0,Lang=0,Size=1,Dpi=1,ArtReady=true};
        s.Book.Select(Partner.New(0,0));
        using(var b=Snapshot(s,0,false)){}
        int total=0;
        for(int i=0;i<AnimalBook.Groups.Length;i++){
            int target=TilePage(i);
            while(page!=target)ClickCard("lookNext",0);
            ClickCard("lookSpecies",i);
            foreach(int k in Group.Presets){
                if(Group.Tabs){
                    var list=AnimalBook.Lines(Group);
                    for(int a=0;a<list.Count;a++)if(list[a].Contains(k))ClickCard("lookBreed",a);
                }
                ClickCard("role",k);
                if(Selection.Id!=k)throw new InvalidDataException("Wrong preset "+k);
                total++;
            }
            int id=Selection.Id;
            ClickCard("lookTab",1);
            var patterns=AnimalBook.Patterns(id);
            ClickCard("lookPrint",(int)patterns[Math.Min(2,patterns.Length-1)]);
            ClickCard("lookPart",0);
            ClickCard("lookPaint",14);
            PetLook last=looks[id];
            if(last.Print!=patterns[Math.Min(2,patterns.Length-1)]||last[0]!=C(swatches[14]).ToArgb())throw new InvalidDataException("Swatch");
            ClickCard("lookTab",2);
            ClickCard("lookHat",2);ClickCard("lookPaint",10);
            ClickCard("lookNeck",3);ClickCard("lookPaint",15);
            var v=looks[id];
            if(v.Hat!=HatType.Beret||v.Collar!=CollarType.Bow||v[6]!=C(swatches[10]).ToArgb()||v[7]!=C(swatches[15]).ToArgb()
                ||v.Print!=last.Print||v[0]!=last[0])throw new InvalidDataException("Accessory isolation");
            ClickCard("lookUndo",0);
            if(looks[id][7]==v[7])throw new InvalidDataException("No undo");
            ClickCard("lookRedo",0);
            if(!looks[id].Equals(v))throw new InvalidDataException("No redo");
            ClickCard("lookReset",0);
            if(!looks[id].Equals(PetLook.Original(id)))throw new InvalidDataException("Reset");
            ClickCard("lookUndo",0);
            ClickCard("lookAll",0);
        }
        if(!ChangedLooks())throw new InvalidDataException("Missing draft");
        string tmp=Path.Combine(folder,"settings-"+Guid.NewGuid().ToString("N"));
        Outfits.Load(tmp);
        if(!SaveDress())throw new InvalidDataException("Save");
        Outfits.Load(tmp);
        if(ChangedLooks())throw new InvalidDataException("Restart");
        for(int i=0;i<looks.Length;i++)if(!looks[i].Equals(Outfits.Saved[i]))throw new InvalidDataException("Mismatch");
        if(!Outfits.Save(looks))throw new InvalidDataException("Second save");
        File.Delete(Outfits.PathName);Directory.Delete(tmp);
        Outfits.Load(tmp);Outfits.PathName=null;
        int result;
        if(!ColourCode("#3EAa00",out result)||result!=C(0x3eaa00).ToArgb()||ColourCode("#abc",out result)||ColourCode("1Xffaa",out result))
            throw new InvalidDataException("Hex");
        return total;
    }
}
