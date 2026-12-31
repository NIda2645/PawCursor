#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

internal sealed partial class CardRoom
{
    // This custom-painted page exposes the very same visible actions to
    // keyboard navigation and to Windows accessibility clients. Hidden rows
    // and controls covered by a popover aren't focusable.
    string tabStopKey="";
    bool paintingHome,paintAfter;
    string ActionName(string op){
        if(session==null||!StudioPage)return null;
        if(atlasOpen)return AtlasName(op);
        switch(op){
            case "atlas":return "卡包图鉴";case "atlasFind":return "去图鉴搜索";
            case "allResults":return "清空筛选";
            case "jumpItem":return "定位当前伙伴";
            case "dock1":return "换伙伴";case "dock2":return "装扮";case "dock3":return "卡册";
            case "name":return "改名，"+session.Active.Title;
            case "model":return "摸摸"+session.Active.Title;
            case "gift":return InProgress?"继续开包":book.CanTear?"拆卡包":"查看领包进度";
            case "pace":return "查看陪伴卡包，"+book.Schedule.Status+
                (book.Schedule.HasToday?"，今天已领 "+book.Schedule.Today+" 包":"")+"，待拆 "+Unopened+" 包";
            case "paceOpen":return "去拆一包";case "paceDone":return "知道了";
            case "apply":return ApplyCaption();
            case "undo":return "撤销上一步";case "settings":return "设置";
            case "close":return "收起 Studio";
            case "filter":return drawer>0?"切换分类，"+StudioIndex.Filters[drawer][category]:null;
            case "details":return drawer==2?"精细搭配与拍照":"管理卡片与图鉴";
            case "earlier":return "上一组";case "laterTiles":return "下一组";
            case "collapse":return "收起列表";case "clearSearch":return "清空搜索";
            case "search":return "搜索";case "outline":return "身体描边";
            case "motion":return "减弱动态";case "quiet":return "卡包音效";
            case "zoom":return "预览大小 "+Zoom+"%，左右键调节";
            case "moreSettings":return "更多设置";
            case "updates":return "软件更新";
            case "rotation":return "随机换伙伴，"+book.Schedule.Rotation.Label;
            case "rotateTry":return "随机预览一位伙伴，桌面暂时不变";
            case "rotateStars":return "只选星标伙伴"+(book.Schedule.Rotation.Stars?"，已开启":"，已关闭");
            case "rotate0":case "rotate1":case "rotate2":case "rotate4":
                int m=op[6]-'0';
                return CompanionRotation.Caption(m)+(book.Schedule.Rotation.Mode==m?"，已选中":"");
            case "rotationBack":case "updateBack":return "返回设置";
            case "updateApp":return "检查主程序更新";
            case "updatePets":return "检查小伙伴更新";
            case "updateDaily":return "每天自动检查一次"+(parentStudio!=null&&parentStudio.UpdateOptions!=null&&parentStudio.UpdateOptions.Automatic?"，已开启":"，已关闭");
            case "updateSource0":return "按系统地区自动选择更新源";
            case "updateSource1":return "优先使用 Gitee";
            case "updateSource2":return "优先使用 GitHub";
            case "friends":return "换位伙伴";case "guide":return "可试穿的装扮";
            case "packNext":return "下一个主题";case "packPrev":return "上一个主题";
            case "tear":return "拆开"+book.Sets[ChosenPack].Name+(book.FreshSlot?"，本包有通用新卡":"");
            case "autoFan":return autoFan?"暂停自动翻":"自动逐张翻";
            case "later":return "稍后再拆";case "done":return "回到伙伴身边";case "again":return "再拆一包";
            case "confirm":return alternative==null?null:"换成"+alternative.Title+"试试";
            case "abandon":return "放弃预览并收起";
            case "escape":return "返回";
            case "acceptOptions":return popup=="commitOptions"?"替换并应用":"放弃并返回";
            case "dismiss":return ResolvingOptions?"继续编辑":popup=="discard"?"继续预览":popup=="offer"?"先不用":null;
        }
        if(Browsing&&op.StartsWith("saveTile",StringComparison.Ordinal)){
            int i=Suffix(op,8);if(i<0||i>=strip.Items.Count)return null;
            return (strip.Items[i].Star?"取消星标，":"添加星标，")+strip.Items[i].Name;
        }
        if(Browsing&&op.StartsWith("takeOff",StringComparison.Ordinal)){
            int i=Suffix(op,7);if(i<0||i>=Rewards.Slots.Length)return null;
            var k=Rewards.Slots[i];var entry=book.Extra(k,Rewards.Wearing(session.Active.Look,k));
            return entry==null?null:"取下"+entry.Title;
        }
        if(Browsing&&op.StartsWith("scope",StringComparison.Ordinal)){
            int i=Suffix(op,5);
            return i<0||i>=ScopeLength?null:StudioIndex.Scopes[i]+"，"+strip.ScopeCounts[i];
        }
        if(op.StartsWith("kind",StringComparison.Ordinal)){
            int i=Suffix(op,4);
            if(Browsing)return i<0||i>=strip.Sections.Length?null:strip.Sections[i]+"，"+strip.Counts[i];
            return drawer>0&&i>=0&&i<StudioIndex.Filters[drawer].Length?StudioIndex.Filters[drawer][i]:null;
        }
        if(op.StartsWith("prize",StringComparison.Ordinal)){
            int i=Suffix(op,5);
            if(prizes!=null&&i>=0&&i<5&&!book.IsOpen(i))return "翻开第 "+(i+1)+" 张卡";
            return prizes!=null&&i>=0&&i<5?prizes[i].Finish+"，"+prizes[i].Name+(prizes[i].First?"，新收集":""):null;
        }
        var tile=GetTile(op);
        return tile==null?null:tile.Name+(tile.Other?"，需更换伙伴":"")+(tile.Star?"，星标":"")+(tile.Locked?"，试穿":tile.Card!=null&&session.Wearing(tile.Card)?"，已选择":"");
    }
    string ApplyCaption(){
        if(session.CanUse(session.Active))return "用在桌面";
        return book.Wish!=null&&book.Wish==session.Missing()?"取消心愿":"许个心愿";
    }
    bool Focusable(int i){
        if(!StudioPage||i<0||i>=hits.Count||!Visible&&parentStudio!=null)return false;
        var z=hits[i];
        if(z.Value=="dismiss"&&z.Key.Width>W-1||z.Key.Width<8||z.Key.Top>=H)return false;
        if(z.Value=="filter"&&drawer==0)return false;
        return ActionName(z.Value)!=null;
    }
    bool TryArea(string op,out RectangleF box){
        for(int i=hits.Count-1;i>=0;i--)if(hits[i].Value==op&&Focusable(i)){
            box=hits[i].Key;return true;
        }
        box=RectangleF.Empty;return false;
    }
    void FocusOperation(string op){
        tabStopKey=op;keyboardMode=false;
#if !PAW_PORTABLE
        if(IsHandleCreated){
            int child=0;
            for(int i=0;i<hits.Count;i++)if(Focusable(i)){
                if(hits[i].Value==op){AccessibilityNotifyClients(AccessibleEvents.Focus,child);break;}
                child++;
            }
        }
#endif
        RedrawHome();
    }
    bool NavigateHome(Keys keys,bool repeat){
        if(keys==Keys.Tab||keys==(Keys.Tab|Keys.Shift)){
            var list=new List<string>();
            for(int i=0;i<hits.Count;i++)if(Focusable(i))list.Add(hits[i].Value);
            if(list.Count==0)return true;
            int n=list.IndexOf(tabStopKey);
            bool next=keys==Keys.Tab;
            FocusOperation(list[n<0?next?0:list.Count-1:(n+(next?1:-1)+list.Count)%list.Count]);
            return true;
        }
        if(tabStopKey=="")return false;
        RectangleF box;
        if(!TryArea(tabStopKey,out box)){tabStopKey="";return false;}
        if(keys==Keys.Right||keys==Keys.Left||Browsing&&(keys==Keys.Up||keys==Keys.Down)){
            if(tabStopKey=="zoom"){
                Protect(delegate{session.Prefs.Resize(Zoom+(keys==Keys.Right?2:-2));});return true;
            }
            if(tabStopKey.StartsWith("pick",StringComparison.Ordinal)){
                keyboardMode=true;keyboardTile=Suffix(tabStopKey,4);
            }
            tabStopKey="";
        }
        if(keys!=Keys.Enter&&keys!=Keys.Space)return false;
        if(!repeat)InvokeHome(tabStopKey);
        return true;
    }
    void InvokeHome(string op){
        RectangleF r;if(!TryArea(op,out r))return;
        tabStopKey="";touchedPart=0;
        if(op=="zoom"){FocusOperation(op);return;}
        RunHome(op=="tear"?"reveal":op);
    }
    void PaintTabFocus(Graphics g){
        if(tabStopKey=="")return;
        RectangleF r;
        if(!TryArea(tabStopKey,out r)){tabStopKey="";return;}
        r.Inflate(3,3);
        Frame(g,r,A(Color.White,235),4,12);Frame(g,r,C(0xa94f20),2,12);
    }
#if !PAW_PORTABLE
    protected override AccessibleObject CreateAccessibilityInstance(){return new RoomAccess(this);}
    sealed class RoomAccess : Control.ControlAccessibleObject
    {
        readonly CardRoom room;
        internal RoomAccess(CardRoom owner):base(owner){room=owner;}
        public override string Name {get{return "PawCursor Studio";} set{}}
        public override int GetChildCount(){
            if(!room.StudioPage)return base.GetChildCount();
            if(room.editing!="")return 1;
            int n=0;for(int i=0;i<room.hits.Count;i++)if(room.Focusable(i))n++;
            return n;
        }
        public override AccessibleObject GetChild(int index){
            if(!room.StudioPage)return base.GetChild(index);
            if(room.editing!="")return index==0?room.homeEdit.AccessibilityObject:null;
            for(int i=0;i<room.hits.Count;i++)
                if(room.Focusable(i)&&index--==0)return new RoomControl(room,room.hits[i].Value);
            return null;
        }
        public override AccessibleObject HitTest(int x,int y){
            if(room.StudioPage)for(int i=room.hits.Count-1;i>=0;i--)if(room.Focusable(i)){
                var item=new RoomControl(room,room.hits[i].Value);
                if(item.Bounds.Contains(x,y))return item;
            }
            return base.HitTest(x,y);
        }
        public override AccessibleObject GetFocused(){
            if(room.StudioPage){
                if(room.editing!="")return room.homeEdit.AccessibilityObject;
                if(room.tabStopKey!="")return new RoomControl(room,room.tabStopKey);
                if(room.keyboardMode&&room.keyboardTile>=0)return new RoomControl(room,"pick"+room.keyboardTile);
            }
            return base.GetFocused();
        }
    }
    sealed class RoomControl : AccessibleObject
    {
        readonly CardRoom room;
        readonly string op;
        internal RoomControl(CardRoom owner,string command){room=owner;op=command;}
        public override AccessibleObject Parent {get{return room.AccessibilityObject;}}
        public override string Name {get{return room.ActionName(op);}set{}}
        public override Rectangle Bounds {
            get{
                RectangleF b;if(room.IsDisposed||!room.TryArea(op,out b))return Rectangle.Empty;
                float s=room.ScaleUi;
                return room.RectangleToScreen(Rectangle.Ceiling(R(b.X*s,b.Y*s,b.Width*s,b.Height*s)));
            }
        }
        public override AccessibleRole Role {get{
            if(op=="quiet"||op=="motion"||op=="outline")return AccessibleRole.CheckButton;
            if(op=="zoom")return AccessibleRole.Slider;
            if(op.StartsWith("dock",StringComparison.Ordinal)||op.StartsWith("atlasTab",StringComparison.Ordinal)||op.StartsWith("atlasSet",StringComparison.Ordinal))return AccessibleRole.PageTab;
            if(op=="atlasMissing")return AccessibleRole.CheckButton;
            return AccessibleRole.PushButton;
        }}
        public override AccessibleStates State {get{
            RectangleF b;if(room.IsDisposed||!room.TryArea(op,out b))return AccessibleStates.Unavailable;
            var s=AccessibleStates.Focusable;
            if(room.tabStopKey==op)s|=AccessibleStates.Focused;
            if(room.atlasOpen){
                if(op=="atlasMissing"&&room.atlasMissing)s|=AccessibleStates.Checked;
                if(!room.AtlasSearch&&!room.atlasInfo&&(op=="atlasSet"+room.atlasSet||op=="atlasTab"+room.atlasTab))s|=AccessibleStates.Selected;
            }
            if(op=="motion"&&room.reduce||op=="quiet"&&room.Audible||op=="outline"&&Cat.BodyOutline)s|=AccessibleStates.Checked;
            if(op=="dock"+room.drawer||room.Browsing&&(op=="scope"+room.scope||op=="kind"+room.category))s|=AccessibleStates.Selected;
            return s;
        }}
        public override string DefaultAction {get{return "选择";}}
        public override void DoDefaultAction(){if(!room.IsDisposed)room.InvokeHome(op);}
        public override void Select(AccessibleSelection flags){
            if(!room.IsDisposed&&(flags&AccessibleSelection.TakeFocus)!=0)room.FocusOperation(op);
        }
    }
#endif
}
#endif
