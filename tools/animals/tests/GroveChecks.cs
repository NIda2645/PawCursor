#if PAW_PACKS
using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using Pocket;

sealed partial class StudioWindow
{
    internal void CheckGuestGallery(){
        var book=new Roster();
        int shark=AnimalBook.Groups[IndexOf("pack.grove.shark")].Presets[0];
        book.Select(Partner.New(Partner.Cat,shark));
        var st=new State{Book=book,Coat=shark,Lang=0,Size=1,Dpi=1,ArtReady=true};
        using(var view=Snapshot(st,0,false)){}
        var themes=new[]{GalleryMap.Theme.Home,GalleryMap.Theme.Woods,GalleryMap.Theme.Dusk,GalleryMap.Theme.Farm,
            GalleryMap.Theme.Savanna,GalleryMap.Theme.Tide,GalleryMap.Theme.Wilds};
        int[] expected={9,9,8,6,6,6,8};
        if(page!=0||PageCount!=themes.Length||Selection.Id!=shark)throw new InvalidDataException("Home must preserve the desktop pet");
        var visible=new HashSet<int>();
        for(int n=0;n<themes.Length;n++){
            ClickCard("lookTopic",(int)themes[n]);
            if(Library.Pages[page].Key!=themes[n]||Selection.Id!=shark)throw new InvalidDataException("Browsing changed the preview");
            int count=0;
            foreach(var z in zones){
                if(z.Tag!="lookSpecies" && (z.Tag!="lookCast"||z.Index==Partner.Pair))continue;
                if(!visible.Add(z.Tag=="lookCast"?-z.Index:z.Index))throw new InvalidDataException("Duplicate gallery item");
                if(n==0&&count<2&&AnimalBook.Groups[z.Index].Code!=(count==0?"cat":"shiba"))throw new InvalidDataException("Pets order");
                count++;
            }
            if(count!=expected[n])throw new InvalidDataException("Wrong count in "+themes[n]);
        }
        if(visible.Count!=AnimalBook.Groups.Length+2)throw new InvalidDataException("Missing gallery entries");
        ClickCard("lookCurrent",0);ClickCard("lookAll",0);
        if(page!=Library.First(GalleryMap.Theme.Tide))throw new InvalidDataException("Current look return");
        ClickCard("lookCast",Partner.Pair);ClickCard("lookAll",0);
        if(page!=Library.First(GalleryMap.Theme.Tide))throw new InvalidDataException("Pair return");
        ClickCard("lookTopic",(int)GalleryMap.Theme.Home);
        ClickCard("lookSpecies",0);ClickCard("lookAll",0);
        if(!DressKey(System.Windows.Forms.Keys.Right)||AnimalBook.For(Selection.Id).Code!="shiba")
            throw new InvalidDataException("Keyboard home navigation");
        if(book.Current.Id!=shark||book.Active!=Partner.Cat)throw new InvalidDataException("Unconfirmed preview leaked");
        st.ArtReady=false;
        using(var view=Snapshot(st,0,true)){}
        foreach(var z in zones)if(z.Tag=="lookCast")throw new InvalidDataException("Figure without art");
        Console.WriteLine("Gallery: 7 sections, 52 unique cards, first row, keyboard, return, unavailable artwork and draft isolation verified.");
    }
    internal void CheckGuestAction(int id,string label)
    {
        var book=new Roster();
        book.Select(Partner.New(Partner.Cat,id));
        using(var b=Snapshot(new State{Book=book,Coat=id,Lang=0,Size=1,Dpi=1,ArtReady=true},2,false)){}
        int hits=0;
        foreach(var z in zones)if(z.Index==1 && z.Tag=="cat" && z.Label==label)hits++;
        if(Selection.Id!=id || PartnerShortcut(1)!=1 || PartnerShortcut(2)!=3 || hits!=2)
            throw new InvalidDataException("Missing quick action or action panel entry "+label);
        Dispatch("cat",1);
        double peak=0;
        for(int i=0;i<190;i++){StepPreview(1/60.0);peak=Math.Max(peak,previewKitten.pose.gesture);}
        if(peak<.90)throw new InvalidDataException("Studio action not visible "+label);
    }
}

sealed partial class Effects
{
    // Use the signed PCM directly, without looking anything up via the
    // current animal, so a stale bank or a template call fails the test.
    internal static byte[] ExpectedGroveReply(CompanionPack item)
    {
        double rate=1+.009*((item.Seed*7)%17-8);
        return RenderLayers(L(item.Call,rate,.94));
    }
}

internal static partial class AnimalAudit
{
#if PAW_RELEASE_CHANNEL
    static void CheckStarters(string directory)
    {
        var root=Directory.CreateDirectory(Path.Combine(directory,"first-run-"+Guid.NewGuid().ToString("N"))).FullName;
        var library=new CompanionLibrary(root);
        library.InstallStarters();
        LoadGrove(root);
        var files=Directory.GetFiles(root,"*.paw");
        Require(files.Length==36,"Starter count");
        var upgrade=new CompanionLibrary(Path.Combine(root,"upgrade"));
        upgrade.Prepare();
        var previous=Path.Combine(upgrade.Folder,Path.GetFileName(files[0]));
        File.Copy(files[0],previous);
        var stamp=File.GetLastWriteTimeUtc(previous);
        using(var input=File.Open(previous,FileMode.Open,FileAccess.Read,FileShare.Read)){
            upgrade.InstallStarters();
            Require(File.GetLastWriteTimeUtc(previous)==stamp,"Existing package replaced");
        }
        var snapshot=upgrade.Scan();
        Require(snapshot.Faults==0&&snapshot.Extras.Length==36,"Upgrade collection");
        File.Delete(previous);
        upgrade.InstallStarters();
        Require(!File.Exists(previous)&&upgrade.Scan().Extras.Length==35,"Deleted package resurrected");
        Console.WriteLine("Bundled companions: clean install, upgrade, local file preservation and removal passed.");
    }
#endif
    static void GuestOnDesktop(int id,int mode)
    {
        var choice=Partner.New(Partner.Cat,id);
        choice.Spot=mode;
        var guide=DesktopGuide.ForDesktop();
        var k=new Kitten();
        typeof(Kitten).GetField("rng",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(k,new PickGesture());
        var area=new RectangleF(0,0,1680,1000);
        double peak=0;
        int frames=0;
        for(int i=0;i<790;i++){
            var f=new FrameInput{dt=1/60.0,time=i/60.0,x=810,y=450,unit=1,reset=i==0};
            guide.Cat(k,choice,area,1,f);
            if(k.InSignature){frames++;peak=Math.Max(peak,k.pose.gesture);}
        }
        Require(peak>.53 && frames>=40,"Desktop gesture "+id+" in mode "+mode);
    }
    static void CheckGroveCoats(int id,Creature spec,Cat cat)
    {
        var original=PetLook.Original(id);
        Require(original.Variety==0,"Legacy preset changed "+id);
        var first=GroveCoat.Get(spec,1);
        var second=GroveCoat.Get(spec,2);
        Require(first!=null&&second!=null&&first.Zh!=second.Zh&&first.En!=second.En,"Missing coat "+id);
        var looks=new[]{original,GroveCoat.Select(original,1),GroveCoat.Select(original,2)};
        for(int v=0;v<3;v++){
            PetLook saved;
            Require(PetLook.Read(id,looks[v].Pack(),out saved)&&saved.Equals(looks[v]),"Coat storage "+id+"/"+v);
            if(v==0)continue;
            var test=looks[v];
            var sit=Pose(id,"sit",.24);sit.yaw=-.45;
            for(int i=0;i<5;i++)for(int j=0;j<5;j++){
                test.Hat=(HatType)i;test.Collar=(CollarType)j;
                Require(cat.AuditPose(id,sit,.24,test)&&cat.HasHat()==(i!=0)&&cat.HasNeck()==(j!=0),
                    "Coat accessories "+id+"/"+v+" "+i+"/"+j);
            }
        }
        int[] changed=new int[3];
        foreach(double yaw in new[]{-.15,-1.4,2.79}){
            var p=Pose(id,"sit",.43);p.yaw=yaw;
            var pixels=new int[3][];
            for(int v=0;v<3;v++)pixels[v]=cat.Colours(id,p,looks[v]);
            for(int v=0;v<3;v++)for(int px=0;px<pixels[v].Length;px++)
                if(pixels[v][px]!=pixels[(v+1)%3][px])changed[v]++;
        }
        for(int v=0;v<3;v++)Require(changed[v]>24,"Identical coats "+id+"/"+v);
    }
    static void LoadGrove(string path)
    {
        var library=new CompanionLibrary(path);
        var snapshot=library.Scan();
        int expectedModels=Enum.GetValues(typeof(GroveKind)).Length-1;
        Require(snapshot.Faults==0 && snapshot.Extras.Length==expectedModels,
            "Expected "+expectedModels+" signed companions, got "+snapshot.Extras.Length+" "+snapshot.Diagnostic);
        PawCatalog.Publish(snapshot);
        var seen=new HashSet<GroveKind>();
        var recordings=new HashSet<string>();
        PetLook invalid;
        Require(!PetLook.Read(0,PetLook.Original(0).Pack()+" coat1",out invalid),"Unexpected coat on stock cat");
        using(var cat=new Cat(1))
        foreach(var item in snapshot.Extras){
            int id=PawCatalog.IdFor(item.Key);
            var spec=AnimalBook.Get(id);
            Require(id>=PawCatalog.BuiltInCount && spec.Guest!=GroveKind.None &&
                    seen.Add(spec.Guest),"Duplicate or missing companion "+item.Key);
            Require(item.Call!=null && recordings.Add(CompanionLibrary.VoiceHash(item.Call)),"Companion sound "+item.Key);
            Require(AnimalBook.For(id).Code=="pack."+item.Family,"Companion family "+item.Key);
            CheckGroveCoats(id,spec,cat);
            for(int l=0;l<Locale.Count;l++){
                string expected=Grove.Label(spec.Guest,1,l);
                Require(!String.IsNullOrEmpty(expected) && PartnerTitles.Action(id,1,l)==expected,
                        "Missing gesture name "+item.Key);
            }
            var k=Actor();
            double peak=0;
            for(int i=-240;i<=310;i++){
                Advance(k,id,"knead",i);
                peak=Math.Max(peak,k.pose.gesture);
            }
            Require(peak>.90 && k.pose.gesture<.01,"Gesture onset or return "+item.Key);
        }
        using(var studio=new StudioWindow()){
            studio.CheckGuestGallery();
            foreach(var item in snapshot.Extras){
                int id=PawCatalog.IdFor(item.Key);
                studio.CheckGuestAction(id,Grove.Label(AnimalBook.Get(id).Guest,1,0));
                GuestOnDesktop(id,Partner.Classic);
                GuestOnDesktop(id,0);
            }
        }
        using(var mixer=new Effects(true)){
            mixer.SetVolume(100);
            double now=1;
            var gestures=new HashSet<string>();
            foreach(var item in snapshot.Extras){
                int id=PawCatalog.IdFor(item.Key);
                mixer.PartnerStep(id,"meow",now++,0,true,null);
                Require(mixer.CurrentSource==item.Family && Effects.Recording(id)==item.Family,
                    "Template audio identity "+item.Key);
                var reply=mixer.LastClip();
                ValidateSound(reply,item.Key);
                Require(CompanionLibrary.VoiceHash(reply)==CompanionLibrary.VoiceHash(Effects.ExpectedGroveReply(item)),
                    "Template or stale recording "+item.Key);
                mixer.PartnerStep(id,"knead",now++,0,false,null);
                Require(mixer.AuditedClip=="@rub","Wrong Studio gesture audio "+item.Key);
                var cue=mixer.LastClip();
                ValidateSound(cue,item.Key);
                Require(gestures.Add(CompanionLibrary.VoiceHash(cue)),"Duplicate gesture audio "+item.Key);
            }
        }
        Console.WriteLine("Verified {0} signed species, {1} appearances, {2} extra accessory combinations, independent audio, Studio gestures and labels.",seen.Count,seen.Count*3,seen.Count*50);
    }
}
#endif
