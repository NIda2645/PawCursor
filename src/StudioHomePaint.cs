#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using Pocket;

internal sealed partial class CardRoom
{
    void PaintHome(Graphics g,float scale){
        if(scale<=0||IsDisposed)return;
        if(paintingHome){paintAfter=true;return;}
        if(ClockRepaint(g,scale))return;
        paintingHome=true;
        var state=g.Save();hits.Clear();
        renderer.OnPlinth=true;
        try{
        PenKit.Quality(g);g.InterpolationMode=InterpolationMode.HighQualityBilinear;
        Afternoon(g);
        g.ScaleTransform(scale,scale);
        if(atlasOpen)PaintPackGuide(g);
        else if(modal>0)PaintUnwrap(g);
        else{
            Zone(R(0,0,W,86),"drag");
            Scene(g);
            HeaderHome(g);
            if(Browsing){BrowserLayer(g,scale);WornRack(g);}
            else if(drawer!=0)ShelfLayer(g,scale);
            DockHome(g);
            if(popup!="")MenuHome(g);
            if(heldTile!=null&&moved){
                var circle=R(mx-35,my-35,70,70);
                Drop(g,circle,35);Fill(g,circle,A(Color.White,211),35);
                TileArt(g,heldTile.Card,R(mx-30,my-30,60,60));
            }
        }
        PaintTabFocus(g);
        if(notice.Length>0&&notifyTo>now)FloatTag(g,notice,540,modal>0?57:87);
        Frame(g,R(.7f,.7f,W-1.4f,H-1.4f),A(Color.White,190),1.25f,16);
        }finally{
            if(renderer!=null)renderer.OnPlinth=false;
            g.Restore(state);paintingHome=false;
            if(paintAfter&&!IsDisposed){paintAfter=false;Invalidate();}
        }
    }
    void FloatTag(Graphics g,string text,float x,float y){
        float w=Math.Min(803,Math.Max(58,28+14*text.Length));
        var box=R(Math.Min(W-w-15,Math.Max(15,x-w/2)),y-17,w,34);
        Fill(g,box,A(night,225),17);Label(g,text,box,13,Color.White);
    }
    void HomeButton(Graphics g,RectangleF r,string text,string op,bool strong){
        bool hot=over==op;
        if(strong)Drop(g,r,r.Height/2);
        Fill(g,r,strong?(hot?C(0x454052):night):hot?C(0xffecd8):C(0xf7f0e6),r.Height/2);
        Label(g,text,r,14,strong?Color.White:night,true);Zone(r,op);
    }
    static void Glyph(Graphics g,string name,float x,float y,Color tone){
        using(var pen=new Pen(tone,1.65f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}){
            if(name=="x"){
                g.DrawLine(pen,x-5,y-5,x+5,y+5);g.DrawLine(pen,x+5,y-5,x-5,y+5);
            }else if(name=="down"||name=="up"){
                int d=name=="down"?1:-1;
                Stroke(g,tone,1.7f,P(x-4,y-2*d),P(x,y+2*d),P(x+4,y-2*d));
            }else if(name=="next"||name=="prev"){
                int d=name=="next"?1:-1;
                Stroke(g,tone,1.8f,P(x-2*d,y-4.5f),P(x+2*d,y),P(x-2*d,y+4.5f));
            }else if(name=="undo"){
                g.DrawBezier(pen,x-4,y-3,x+10,y-7,x+11,y+7,x,y+6);
                Stroke(g,tone,1.65f,P(x-3,y-7),P(x-7,y-3),P(x-3,y+.5f));
                g.DrawLine(pen,x-7,y-3,x,y-3);
            }else if(name=="lens"){
                g.DrawEllipse(pen,x-7,y-7,11,11);g.DrawLine(pen,x+2.5f,y+2.5f,x+7,y+7);
            }else if(name=="gear"){
                var pts=new PointF[32];
                for(int j=0;j<32;j++){
                    double a=j*Math.PI/16+.10,d=j%4<2?9:7.15;
                    pts[j]=P(x+(float)(d*Math.Cos(a)),y+(float)(d*Math.Sin(a)));
                }
                pen.Width=1.35f;
                g.DrawPolygon(pen,pts);g.DrawEllipse(pen,x-3.1f,y-3.1f,6.2f,6.2f);
            }else if(name=="dots"){
                for(int i=-1;i<=1;i++)Oval(g,tone,x+i*5,y,1.45f,1.45f);
            }else if(name=="tick"){
                Stroke(g,tone,2,P(x-4,y),P(x-1,y+3),P(x+4,y-3));
            }
        }
    }
    void HomeIcon(Graphics g,string op,string glyph,float x,float y,string title,bool disk=false,float radius=18){
        bool hover=over==op;
        var r=R(x-radius,y-radius,radius*2,radius*2);
        if(disk||hover){
            Fill(g,r,A(Color.White,hover?235:130),radius);
            Frame(g,r,A(Color.White,138),1,radius);
        }
        Glyph(g,glyph,x,y,hover?sienna:C(0x665b54));
        Zone(r,op);
        if(hover&&popup==""&&title.Length>0&&now-lastOverAt>.52&&pressed=="")
            FloatTag(g,title,x,y+(y>500?-36:37));
    }
    void BrandHome(Graphics g){
        float logoH=129f*homeLogo.Height/homeLogo.Width;
        g.DrawImage(homeLogo,R(29,47-logoH/2,129,logoH));
        Label(g,"Studio",R(169,29,82,36),15,C(0x82777b),false,-1);
    }
    void HeaderHome(Graphics g){
        BrandHome(g);
        if(DailyMode)HeaderClock(g,true);
        if(session.CanUndo)HomeIcon(g,"undo","undo",832,47,"撤销  Ctrl + Z");
        if(session.Changed){
            HomeButton(g,R(859,26,112,42),ApplyCaption(),"apply",true);
        }
        HomeIcon(g,"settings","gear",1005,47,"设置",true);
        HomeIcon(g,"close","x",1046,47,"收起");
    }
    static readonly string[] dockTitles={"换伙伴","装扮","卡册"};
    void DockHome(Graphics g){
        var bg=R(MenuLeft,610,364,66);
        Drop(g,bg,26,2);Fill(g,bg,A(C(0xfffcf7),240),26);
        Frame(g,bg,A(Color.White,235),1,26);
        float x=MenuLeft+7;
        for(int i=0;i<3;i++){
            string key="dock"+(i+1);
            bool on=drawer==i+1,hot=over==key;
            float w=i==0?123:110;
            var r=R(x,616,w,54);
            if(on||hot)Fill(g,r,on?C(0xf6e5cd):C(0xfcf3e6),19);
            float h=39;
            float itemWidth=h*dockArt[i].Width/dockArt[i].Height;
            g.DrawImage(dockArt[i],R(x+30-itemWidth/2,644-h*.5f-(hot?2:0),itemWidth,h));
            Label(g,dockTitles[i],R(x+51,616,w-57,54),15,on?sienna:night,true);
            if(i==2&&(DailyMode?book.CanContinue:session.Prefs.Held>=0)){
                Oval(g,Color.White,x+42,627,5,5);Oval(g,sunny,x+42,627,3.5f,3.5f);
            }
            Zone(r,key);x+=w+3;
        }
    }
    // Hold just the settled shelf, at display resolution. The animal can
    // breathe independently without re-rasterizing eight still portraits.
    Bitmap shelfImage;
    int shelfEpoch,cachedEpoch=-1,cachedStart,cachedFocus;
    float cachedScale;
    string cachedHover;
    readonly List<KeyValuePair<RectangleF,string>> shelfZones=new List<KeyValuePair<RectangleF,string>>();
    void ShelfLayer(Graphics g,float scale){
        if(slide<1||tileOffset!=0||editing!=""||popup!=""||over=="details"||
           over=="search"||over=="collapse"||over=="clearSearch"){
            ShelfHome(g);return;
        }
        int top=(int)Math.Floor(389*scale);
        int w=(int)Math.Ceiling(W*scale),h=(int)Math.Ceiling(235*scale);
        int selectedKey=keyboardMode?keyboardTile:-1;
        if(shelfImage==null||cachedScale!=scale||cachedEpoch!=shelfEpoch||
           cachedHover!=over||cachedStart!=startTile||cachedFocus!=selectedKey){
            if(shelfImage==null||shelfImage.Width!=w||shelfImage.Height!=h){
                if(shelfImage!=null)shelfImage.Dispose();
                shelfImage=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
            }
            int first=hits.Count;
            using(var ctx=Graphics.FromImage(shelfImage)){
                ctx.Clear(Color.Transparent);PenKit.Quality(ctx);
                ctx.InterpolationMode=InterpolationMode.HighQualityBilinear;
                ctx.TranslateTransform(0,-top);ctx.ScaleTransform(scale,scale);
                ShelfHome(ctx);
            }
            shelfZones.Clear();
            for(int i=first;i<hits.Count;i++)shelfZones.Add(hits[i]);
            cachedScale=scale;cachedEpoch=shelfEpoch;cachedHover=over;
            cachedStart=startTile;cachedFocus=selectedKey;
        }else hits.AddRange(shelfZones);
        var state=g.Save();g.ResetTransform();
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.DrawImageUnscaled(shelfImage,0,top);g.Restore(state);
    }
    void ShelfHome(Graphics g){
        float top=402+174*(1-Fold);
        if(Fold<.01f)return;
        var board=R(32,top,1016,200);
        Drop(g,board,28);Fill(g,board,A(C(0xfffcf8),240),28);
        Frame(g,board,A(Color.White,232),1.2f,28);
        Zone(board,"blank");
        string header=StudioIndex.Filters[drawer][category];
        var menu=R(49,top+5,102,40);
        if(over=="filter")Fill(g,menu,C(0xf8ead6),16);
        Label(g,header,R(59,top+5,67,40),15,night,true,-1);
        Glyph(g,popup=="filter"?"up":"down",133,top+25,night);Zone(menu,"filter");
        string count=strip.SeenCount.ToString();
        if(category==0&&finding=="")count=book.Known.Count+" / "+book.Total;
        Label(g,count,R(150,top+5,139,40),13,warm,false,-1);
        float y=top+25;
        var guide=R(276,top+7,109,36);
        Fill(g,guide,over=="atlas"?C(0xf8dfc0):C(0xf9ebd9),16);
        Label(g,"卡包图鉴  ›",guide,14,sienna,true);Zone(guide,"atlas");
        if(editing=="search"||finding!=""){
            var area=R(722,y-17,249,34);
            Fill(g,area,Color.White,14);Frame(g,area,C(0xe8dac9),1.2f,14);
            Zone(area,"search");
            if(editing=="search")PlaceEditor();
            else Label(g,finding,R(736,y-16,199,32),14,night,false,-1);
            HomeIcon(g,"clearSearch","x",954,y,"",false,15);
        }else{
            HomeIcon(g,"details","dots",941,y,"管理卡片与图鉴");
            HomeIcon(g,"search","lens",980,y,"搜索  /");
        }
        HomeIcon(g,"collapse","down",1016,y,"收起");
        var saved=g.Save();
        g.SetClip(R(47,top+47,986,145),CombineMode.Intersect);
        float stride=ItemStride;
        int from=Math.Max(0,startTile-2),to=Math.Min(strip.Items.Count,startTile+showCount+3);
        for(int i=from;i<to;i++){
            float x=114+(i-startTile)*stride+tileOffset;
            if(x<0||x>1080)continue;
            DrawTile(g,i,x,top+116);
        }
        if(DailyMode&&strip.Items.Count==1&&strip.Items[0].IsPacket&&book.Seen==0){
            string lead=InProgress?"卡片已经摆好啦":book.CanTear?"第一包里有 5 张新卡":"等伙伴带来第一包";
            Label(g,lead,R(215,top+76,650,35),18,night,true);
            Label(g,book.CanContinue?"轻点左边的卡包，翻开的卡就会出现在这里。":"领到的卡包会自动收在这里，随时可以回来拆。",R(215,top+114,650,35),15,warm);
        }
        if(strip.Items.Count==0){
            string line1=finding!=""?"没找到「"+ShortName(finding,18)+"」":
                category==9?"还没有星标的卡片":"这里暂时没有卡片";
            Label(g,line1,R(230,top+68,620,33),16,night,true);
            if(finding!=""){
                HomeButton(g,R(403,top+116,126,34),"清除搜索","clearSearch",false);
                HomeButton(g,R(548,top+116,136,34),"去图鉴搜索","atlasFind",true);
            }
            else HomeButton(g,R(465,top+116,150,34),book.CanContinue?"去拆一包":"查看领包进度","gift",false);
        }
        g.Restore(saved);
        if(startTile>0)ShelfArrow(g,56,top+122,false);
        if(strip.Items.Count>startTile+showCount)ShelfArrow(g,1023,top+122,true);
    }
    void ShelfArrow(Graphics g,float x,float y,bool next){
        var box=R(x-15,y-15,30,30);
        Drop(g,box,15);Fill(g,box,Color.White,15);
        HomeIcon(g,next?"laterTiles":"earlier",next?"next":"prev",x,y,"",false,15);
    }
    void DrawTile(Graphics g,int index,float x,float y){
        var item=strip.Items[index];var c=item.Card;
        string key="pick"+index;bool hot=over==key,selectedHere=c!=null&&session.Wearing(c)&&!session.ShowingPair;
        var box=R(x-55,y-67,110,134);
        if(keyboardMode&&index==keyboardTile)Frame(g,box,C(0xcd873d),1.8f,15);
        float ty=y-12-(hot&&!reduce?3:0);
        if(item.IsPacket){
            if(!book.CanContinue)DrawWaitClock(g,x,ty,hot);
            else Packet(g,item.Set,x,ty,.252f,-6,false,0);
        }else{
            var panel=R(x-38,ty-49,76,98);
            if(selectedHere||hot)Frame(g,R(x-42,ty-53,84,106),selectedHere?sunny:C(0xecbb87),2,12);
            PlatePaper(g,panel,c.Edition,9,false);
            TileArt(g,c,R(x-35,ty-34,70,70));
        }
        if(item.Locked){
            var badge=R(x+17,y-65,24,21);
            Fill(g,badge,A(Color.White,224),8);Label(g,"试",badge,12,sienna,true);
        }
        string name=item.Name;
        if(c!=null&&!c.IsItem&&session.Active.Key==StudioSession.Identity(c)&&session.Active.Alias!="")name=session.Active.Title;
        Label(g,name,R(x-55,y+35,110,29),14,selectedHere?sienna:night,true);
        var hit=RectangleF.Intersect(box,R(48,y-69,984,138));
        if(hit.Width>0)Zone(hit,key);
    }
}
#endif
