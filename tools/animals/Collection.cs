using System;
using System.Collections.Generic;
using System.Drawing;
using Pocket;

// The gallery is a presentation layer. A gallery item always resolves to a
// native Partner, preserving ids, per-family audio, placement and physics.
sealed partial class StudioWindow
{
    readonly Dictionary<string,int> lineMemory=new Dictionary<string,int>();
    static readonly int[][] costumeGroups={
        new[]{0,1,4,5,6,7,8,9},new[]{10,11,12,13,14,15,16},new[]{17,18,19,20,21,22,23,24},
        new[]{25,26,27,28,29},new[]{30,31,32,33,34,35,36,37,38,39},new[]{40}};
    readonly int[] rememberedCostume={0,10,17,25,30,40};
    int CostumeSection(int id){
        for(int i=0;i<costumeGroups.Length;i++)if(Array.IndexOf(costumeGroups[i],id)>=0)return i;
        return 0;
    }
    void KeepCostume(int id){
        rememberedCostume[CostumeSection(id)]=id;
        if(colorPart!=0&&colorPart!=8 || looks!=null&&looks[Outfits.Figure+id].Print==PrintType.Natural)colorPart=0;
    }
    List<int> VisiblePresets{
        get{
            if(family!=0)return new List<int>(costumeGroups[CostumeSection(Selection.Id)]);
#if PAW_PACKS
            return PresetPage();
#else
            if(!Group.Tabs&&Group.Presets.Count>15){
                int first=Group.Presets.IndexOf(Selection.Id)/15*15;
                return Group.Presets.GetRange(first,Math.Min(15,Group.Presets.Count-first));
            }
            var groups=AnimalBook.Lines(Group);
            foreach(var sub in groups)if(sub.Contains(Selection.Id))return sub;
            return groups[0];
#endif
        }
    }
    GalleryMap galleryMap;
    GalleryMap Library{
        get{
            var all=AnimalBook.Groups;
            if(galleryMap==null||galleryMap.Source!=all||galleryMap.Figures!=current.ArtReady)
                galleryMap=new GalleryMap(all,current.ArtReady);
            return galleryMap;
        }
    }
    int PageCount{get{return Library.Pages.Count;}}
    int TilePage(int slot){return Library.PageOf(slot);}
    void BrowsePage(int next){
        if(next<0||next>=PageCount)return;
        page=next;focus=-1;places=false;Invalidate();
    }
    int returnFromPair;
    void OpenFamily(int kind){
        if(kind==Partner.Pair)returnFromPair=page;
        SelectFamily(kind);
        detailView=true;lookTab=view=colorPart=0;wearPart=6;
        if(kind==Partner.Bubu||kind==Partner.Balls)KeepCostume(Selection.Id);
        Invalidate();
    }
    bool NavigateGallery(string tag,int idx){
        switch(tag){
            case "lookTopic":BrowsePage(Library.First((GalleryMap.Theme)idx));return true;
            case "lookCast":OpenFamily(idx);return true;
            case "lookCurrent":
                if(family==0)OpenSpecies(Array.IndexOf(AnimalBook.Groups,Group));else OpenFamily(family);
                return true;
            case "lookTheme":
                int k=(family==1?0:3)+idx;
                ChooseId(rememberedCostume[k]);focus=-1;return true;
            case "lookBreed":
                var line=AnimalBook.Lines(Group)[idx];
                int id;string code=AnimalBook.LineKey(line[0]);
                if(!lineMemory.TryGetValue(code,out id))id=line[0];
                ChooseId(id);focus=-1;return true;
#if PAW_PACKS
            case "lookPagePrev":case "lookPageNext":case "lookSub":
                SelectPresetPage(idx);return true;
#else
            case "lookSub":
                ChooseId(Group.Presets[idx*15]);focus=-1;return true;
#endif
            default:return false;
        }
    }
    string BreedName(Creature a){return PartnerTitles.Breed(a,current.Lang);}
    string GroupCaption(int kind){
        if(kind==1)return T("卜卜","Bubu");
        if(kind==2)return T("五球","Five balls");
        if(kind==3)return T("双宠","Pair");
        return GroupName(Group);
    }
    void CompanionGallery(Graphics g){
        if(!detailView){SpeciesGrid(g);return;}
        int id=LookId;
        Btn(g,R(Rx,138,112,30),T("‹   小伙伴","‹   Friends"),"lookAll",0,false,12);
        string name=GroupCaption(family);
        var item=family==0?AnimalBook.Get(id):null;
        if(item!=null&&Group.Tabs)name+="  ·  "+BreedName(item);
        Write(g,name,R(Rx+124,138,156,30),14,ink,true,true);
        if(family==3){PairPage(g);return;}
        if(!Selection.Group){
            HistoryButton(g,Rx+286,true);
            HistoryButton(g,Rx+353,false);
            Btn(g,R(Rx+429,138,120,30),T("还原这款","Reset preset"),"lookReset",0,false,12);
        }
        if(family!=0){
            string[] sections=family==1?
                new[]{T("经典","Classic"),T("节日","Festive"),T("装扮","Outfits")}:
                new[]{T("单球","Solo"),T("主题造型","Costumes"),T("五球同台","All five")};
            Bar(g,R(Rx,178,Rw,36),sections,CostumeSection(Selection.Id)%3,"lookTheme",12.5f);
        }else if(item!=null&&item.Guest!=GroveKind.None&&lookTab==1){
            var coats=new[]{CoatTitle(item,0),CoatTitle(item,1),CoatTitle(item,2)};
            Bar(g,R(Rx,178,Rw,36),coats,looks[id].Variety,"lookCoat",12.5f);
        }else if(item!=null&&Group.Tabs){
            var groups=AnimalBook.Lines(Group);
            string[] labels=new string[groups.Count];int selected=0;
            for(int j=0;j<groups.Count;j++){
                labels[j]=BreedName(AnimalBook.Get(groups[j][0]));
                if(groups[j].Contains(id))selected=j;
            }
            Bar(g,R(Rx,178,Rw,36),labels,selected,"lookBreed",12.5f);
#if PAW_PACKS
        }else if(Group.Presets.Count>PresetLimit){
            int limit=PresetLimit;
            string[] sections=new string[(Group.Presets.Count+limit-1)/limit];
            for(int i=0;i<sections.Length;i++)sections[i]=sections.Length>6?(i+1).ToString():T("第 "+(i+1)+" 组","Group "+(i+1));
            Bar(g,R(Rx,178,Rw,36),sections,Group.Presets.IndexOf(id)/limit,"lookSub",12.5f);
#else
        }else if(Group.Presets.Count>15){
            string[] sections=new string[(Group.Presets.Count+14)/15];
            for(int i=0;i<sections.Length;i++)sections[i]=T("第 "+(i+1)+" 组","Group "+(i+1));
            Bar(g,R(Rx,178,Rw,36),sections,Group.Presets.IndexOf(id)/15,"lookSub",12.5f);
#endif
        }else{
            Write(g,Loc.Coats[id],R(Rx,179,239,30),13,ink,true,true);
            bool compare=item!=null&&item.Guest!=GroveKind.None&&lookTab==0;
            Write(g,compare?T("切换左侧视角，同时对比三款花色","Turn the preview to compare all three."):
                T("可在左侧切换视角，点击伙伴试动作","Change the view or tap your pet to play."),R(Rx+245,179,304,30),12,muted);
        }
        if(Selection.Group){GroupStage(g);return;}
        string[] tabs={T("预设","Presets"),family==0?T("花色","Markings"):T("配色与贴花","Colour & print"),T("配件","Accessories")};
#if PAW_PACKS
        PresetTabs(g,tabs);
#else
        Bar(g,R(Rx,222,Rw,36),tabs,lookTab,"lookTab",13);
#endif
        if(lookTab==0)Presets(g);
        if(lookTab==1){if(family==0)FurEditor(g,id,looks[id]);else PrintEditor(g,id,looks[id]);}
        if(lookTab==2)Jewelry(g,id,looks[id]);
    }
    void ThemeIcon(Graphics g,GalleryMap.Theme key,float x,float y,Color color){
        var saved=g.Save();
        g.TranslateTransform(x,y);
        using(var pen=new Pen(color,1.65f)){
            pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;
            pen.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
            switch(key){
                case GalleryMap.Theme.Home:
                    using(var paw=new SolidBrush(color)){
                        g.FillEllipse(paw,1,6,3.7f,4.5f);g.FillEllipse(paw,5,2,4,5);
                        g.FillEllipse(paw,11,2,4,5);g.FillEllipse(paw,15.3f,6,3.7f,4.5f);
                        using(var pad=new System.Drawing.Drawing2D.GraphicsPath()){
                            pad.AddBezier(5,12,9,6,11,6,15,12);
                            pad.AddBezier(15,12,19,19,12,17,10,16.7f);
                            pad.AddBezier(10,16.7f,8,17,1,19,5,12);
                            g.FillPath(paw,pad);
                        }
                    }
                    break;
                case GalleryMap.Theme.Woods:
                    g.DrawPolygon(pen,new[]{new PointF(10,1),new PointF(4.5f,8),new PointF(7.2f,8),
                        new PointF(2,15),new PointF(18,15),new PointF(12.8f,8),new PointF(15.5f,8)});
                    g.DrawLine(pen,10,15,10,19);break;
                case GalleryMap.Theme.Dusk:
                    g.DrawBezier(pen,8,2,-5,8,7,25,17,12);
                    g.DrawBezier(pen,8,2,6,9,11,14,17,12);
                    g.DrawLine(pen,15,1,15,6);g.DrawLine(pen,12.5f,3.5f,17.5f,3.5f);break;
                case GalleryMap.Theme.Farm:
                    g.DrawLines(pen,new[]{new PointF(1,9),new PointF(5,4),new PointF(10,2),new PointF(15,4),new PointF(19,9)});
                    g.DrawLines(pen,new[]{new PointF(3,8),new PointF(3,17),new PointF(17,17),new PointF(17,8)});
                    g.DrawRectangle(pen,7,10,6,7);g.DrawLine(pen,9,6,11,6);break;
                case GalleryMap.Theme.Savanna:
                    g.DrawArc(pen,5,5,10,10,180,180);
                    for(int i=0;i<=4;i++){
                        double a=i*Math.PI/4;
                        g.DrawLine(pen,10+(float)Math.Cos(a)*7.4f,10-(float)Math.Sin(a)*7.4f,10+(float)Math.Cos(a)*9,10-(float)Math.Sin(a)*9);
                    }
                    g.DrawLine(pen,2,13,18,13);g.DrawLine(pen,5,17,15,17);break;
                case GalleryMap.Theme.Tide:
                    for(int i=5;i<18;i+=5)g.DrawBezier(pen,1,i,8,i-7,12,i+7,19,i);
                    break;
                case GalleryMap.Theme.Wilds:
                    g.DrawBezier(pen,5,15,0,3,13,6,17,2);
                    g.DrawBezier(pen,17,2,18,11,14,18,5,15);
                    g.DrawLine(pen,2,18,12,9);break;
                default:
                    for(int i=0;i<4;i++)g.DrawRectangle(pen,2+i%2*9,2+i/2*9,6,6);
                    break;
            }
        }
        g.Restore(saved);
    }
    void TopicList(Graphics g,GalleryMap lib,GalleryMap.Section selected){
        FillRound(g,R(Rx,180,132,388),14,panel,Color.Transparent,0);
        float step=Math.Min(54,378f/lib.Sections.Count);
        for(int i=0;i<lib.Sections.Count;i++){
            var s=lib.Sections[i];int k=(int)s.Key;
            bool active=s==selected,hover=IsHover("lookTopic",k);
            var box=R(Rx+5,186+i*step,122,step-3);
            if(active||hover)FillRound(g,box,10,active?soft:peach,active?line:Color.Transparent,1);
            var color=active||hover?accentInk:muted;
            ThemeIcon(g,s.Key,box.X+10,box.Y+box.Height/2-10,color);
            string name=T(s.Zh,s.En);
            Write(g,name,R(box.Left+36,box.Y,box.Width-39,box.Height),13,active?accentInk:ink,active,true);
            AddZone(box,"lookTopic",k,name,active);
        }
    }
    void SpeciesGrid(Graphics g){
        var all=AnimalBook.Groups;var lib=Library;
        page=Math.Max(0,Math.Min(page,PageCount-1));
        var section=lib.Pages[page];
        int first=(page-section.First)*GalleryMap.Capacity;
        int total=Math.Min(GalleryMap.Capacity,section.Slots.Count-first);
        bool home=section.Key==GalleryMap.Theme.Home;
        bool withFigures=home&&current.ArtReady;
        if(withFigures){
            if(art.Count>64-total-5)ClearLooks();
            if(art.Count==0 && galleryIcons!=null)galleryIcons.Restore(art);
        }
        Write(g,T("伙伴分类","Collections"),R(Rx+2,137,92,34),16,ink,true,true);
        Write(g,T("共 "+lib.Count+" 组",lib.Count+" groups"),R(Rx+94,137,90,34),12,muted,false,true);
        if(section.Pages>1){
            Btn(g,R(Rx+184,139,31,29),"‹","lookPrev",0);
            Write(g,(page-section.First+1)+" / "+section.Pages,R(Rx+216,139,57,29),12,muted);
            Btn(g,R(Rx+274,139,31,29),"›","lookNext",0);
        }
        if(current.ArtReady)Btn(g,R(Rx+321,137,101,32),T("双宠同台","Pair mode"),"lookCast",Partner.Pair,family==Partner.Pair,12.5f);
        Btn(g,R(Rx+431,137,118,32),T("当前搭配","Current look"),"lookCurrent",0,false,12.5f);
        TopicList(g,lib,section);
        const float gap=8;
        float startX=Rx+144,space=Rw-144;
        bool tall=!home && total<=6;
        for(int i=0;i<total;i++){
            int slot=section.Slots[first+i];
            bool classic=home&&i>=lib.HomePets;
            if(classic&&i==lib.HomePets){
                Write(g,T("经典伙伴","Classics"),R(startX+2,435,82,27),13,muted,true,true);
                Divider(g,startX+78,449,startX+space);
            }
            int col=classic?i-lib.HomePets:i%GalleryMap.Columns;
            int amount=classic?total-lib.HomePets:Math.Min(GalleryMap.Columns,(home?lib.HomePets:total)-i+col);
            if(amount==1)amount=GalleryMap.Columns;
            float w=(space-(amount-1)*gap)/amount;
            float h=classic?100:home?121:tall?190:124;
            var box=R(startX+col*(w+gap),classic?468:180+(h+gap)*(i/GalleryMap.Columns),w,h);
            int key=slot<0?-slot:slot;
            string tag=slot<0?"lookCast":"lookSpecies";
            bool on=slot<0?family==-slot:family==0&&Group==all[slot];
            bool hover=IsHover(tag,key);
            FillRound(g,box,13,on?peach:hover?panel:soft,on||hover?accent:line,on?1.65f:1);
            string label=slot<0?GroupCaption(-slot):GroupName(all[slot]);
            float side=Math.Min(w+1,h-(tall?51:22)),cx=box.Left+box.Width*.5f,cy=box.Top+(h-(tall?48:23))*.5f+1;
            if(slot==-Partner.Balls){
                for(int n=0;n<5;n++){
                    float d=side*.53f,x=cx+(n%3-1+(n>=3?.5f:0))*d*.76f;
                    float y=cy+(n<3?-.19f:.18f)*side;
                    int k=Outfits.Figure+25+n;
                    g.DrawImage(Sample(k,looks[k],-57,n+1),R(x-d*.5f,y-d*.5f,d,d));
                }
            }else{
                int id=slot<0?Outfits.Figure+drafts[1].Id:lastIds[slot];
                var spec=slot<0?null:AnimalBook.Get(id);
                bool fan=spec!=null&&spec.Guest==GroveKind.Peacock;
                int angle=fan?0:spec!=null&&spec.Guest==GroveKind.Shark?-105:-66;
                g.DrawImage(Sample(id,looks[id],angle,slot==-Partner.Bubu?0:-1,fan),R(cx-side*.5f,cy-side*.5f,side,side));
            }
            if(on)Check(g,box.Right-14,box.Top+14);
            Write(g,label,R(box.Left+4,box.Bottom-(tall?50:26),w-8,23),tall?14:13,on?accentInk:ink,true);
            if(tall){
                string hint=PartnerTitles.Action(lastIds[slot],1,current.Lang);
                Write(g,hint,R(box.Left+4,box.Bottom-29,w-8,23),12,muted);
            }
            AddZone(box,tag,key,label,on);
        }
        if(withFigures && (galleryIcons==null || !galleryIcons.Matches(figureSlots)))
            galleryIcons=new FigureIcons(figureSlots,art);
    }
    void HamsterPresets(Graphics g){
        int id=Selection.Id;
        var shape=AnimalBook.Get(id).Ham;
        string scale=shape.Size==HamSize.Large?T("大型","Large"):shape.Size==HamSize.Small?T("小型","Small"):T("中型","Medium");
        Write(g,scale+T("  ·  毛长","  ·  Fur"),R(Rx,273,146,35),14,ink,true,true);
        Bar(g,R(Rx+151,271,197,38),new[]{T("短毛","Short"),T("长毛","Long")},looks[id].Long?1:0,"lookLong",13);
        if(shape.Size!=HamSize.Large)Write(g,T("长毛为创意造型","Long is stylized"),R(Rx+354,271,195,38),11.6f,muted);
        var group=VisiblePresets;
        float w=(Rw-(group.Count-1)*8)/group.Count;
        for(int i=0;i<group.Count;i++){
            int k=group[i];
            string label=Loc.Coats[k];int dot=label.IndexOf('·');if(dot>=0)label=label.Substring(dot+1);
            var card=R(Rx+(w+8)*i,324,w,137);
            ArtTile(g,card,k,looks[k],"role",k,label,id==k,-82,12,looks[k].Long?T("长毛","Long"):T("短毛","Short"));
        }
        string hint=shape.Size==HamSize.Large?T("厚腮、圆耳，长毛沿两侧垂到身后。","Large round ears and full cheeks."):
            shape.Size==HamSize.Small?T("体型最小，招牌白眉，走起路来步子更碎。","A tiny frame with quick steps."):
            AnimalBook.Get(id).Tail==TailType.Thread?T("身形偏长，转身能看见细尾巴。","Longer body with a fine tail."):
            shape.Spine>=3?T("圆滚滚的身子，背线更宽，腰侧有弧形过渡。","Round frame with a broad dorsal stripe."):
            T("耳朵更大，背线细，口鼻略尖。","Larger ears with a finer dorsal stripe.");
        Write(g,hint,R(Rx,469,Rw,32),12.5f,muted,false,true);
        Btn(g,R(Rx,518,269,40),T("调整花色   ›","Edit markings   ›"),"lookTab",1,true,13);
        Btn(g,R(Rx+279,518,270,40),T("试戴配件   ›","Try accessories   ›"),"lookTab",2,false,13);
    }
    void DollPresets(Graphics g){
        var presets=VisiblePresets;
        float h=presets.Count>5?136:165;
        int cols=presets.Count==5||presets.Count>8?5:4;
        float w=(Rw-8*(cols-1))/cols;
        for(int i=0;i<presets.Count;i++){
            int k=presets[i],id=Outfits.Figure+k;
            var card=R(Rx+(w+8)*(i%cols),270+(i/cols)*(h+8),w,h);
            Partner p=Selection;p.Id=k;
            ArtTile(g,card,id,looks[id],"role",k,words.Name(p),Selection.Id==k,-60,12,null);
        }
        if(presets.Count==5){
            Write(g,T("单独搭配每一颗球，五球同台时也会一起带上。","Each ball keeps its look on stage."),R(Rx,457,Rw,28),13,muted,false,true);
            Btn(g,R(Rx,510,Rw,43),T("看五球同台","See all five"),"lookTheme",2,true,13);
        }
    }
    void GroupStage(Graphics g){
        Write(g,T("五球同台","Five together"),R(Rx,244,Rw,34),17,ink,true);
        for(int i=0;i<5;i++){
            int id=25+i;Partner p=Selection;p.Id=id;
            ArtTile(g,R(Rx+i*111.4f,293,103.4f,136),Outfits.Figure+id,looks[Outfits.Figure+id],"role",id,words.Name(p),false,-57,12,null);
        }
        Write(g,T("点一颗球单独装扮，再选「五球同台」就能一同出场。","Dress one ball, then return here to see all five."),R(Rx,449,Rw,30),12.5f,muted);
        Btn(g,R(Rx,505,Rw,45),T("试试合体动作","Try group actions"),"tab",2,true,13.5f);
    }
    void PrintEditor(Graphics g,int id,PetLook look){
        string[] labels={T("原造型","Original"),T("星星","Stars"),T("腮红","Blush"),T("小花","Flower")};
        for(int i=0;i<labels.Length;i++){
            var candidate=look;candidate.Print=Outfits.Stickers[i];
            ArtTile(g,R(Rx+139.25f*i,269,131.25f,101),id,candidate,"lookPrint",(int)candidate.Print,labels[i],candidate.Print==look.Print,-60,12,null);
        }
        foreach(int k in new int[]{0,8}){
            if(k==8&&look.Print==PrintType.Natural)continue;
            var r=R(Rx+(k==0?0:152),386,144,39);
            bool on=colorPart==k;
            FillRound(g,r,9,on?peach:soft,on||IsHover("lookPart",k)?accent:line,1);
            Dot(g,r.Left+22,r.Top+19,11,line);
            Dot(g,r.Left+22,r.Top+19,10,Color.FromArgb(look.Colour(id,k)));
            Write(g,AreaLabel(k),R(r.Left+41,r.Top,89,38),13,on?accentInk:ink,true);
            AddZone(r,"lookPart",k,AreaLabel(k),on);
        }
        if(colorPart!=8||look.Print==PrintType.Natural)colorPart=0;
        ColourPanel(g,id,look,colorPart,449);
    }
}
