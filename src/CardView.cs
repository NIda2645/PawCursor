#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using Pocket;

internal sealed partial class Cat
{
    internal V CardGrip { get {return head+face.Project(0,-4.6,16.7)*headSize;} }
}

internal sealed partial class CardRoom
{
    void Zone(RectangleF box,string op){hits.Add(new KeyValuePair<RectangleF,string>(box,op));}
    bool IsWish(PetCard c){var desired=book.Wish;return desired!=null&&desired.Plate==c.Plate;}
    void Button(Graphics g,RectangleF r,string title,string op,bool on=false,int size=15){
        bool hot=op==over;
        Zone(r,op);
        Color paint=on?(hot?C(0xd8441b):accent):(hot?C(0xffecda):milk);
        if(hot&&pressed==op)r.Offset(0,1);
        if(on && r.Height>=42)Drop(g,r,r.Height/2,1);
        Fill(g,r,paint,r.Height/2);
        if(!on)Frame(g,r,hot?accent:line,1.3f,r.Height/2);
        Label(g,title,R(r.X+8,r.Y,r.Width-16,r.Height),size,on?milk:hot?accent:ink,true);
    }
    void Header(Graphics g){
        Fill(g,R(0,0,W,75),A(milk,231));
        Fill(g,R(0,74,W,1),line);
        Paw(g,49,38,35,accent,-18);
        Label(g,"PawCursor",R(75,8,134,56),23,ink,true,-1);
        Label(g,session==null?"伙伴卡册":"Studio",R(217,13,75,49),16,soft,true,-1);
        if(selected!=null){
            Button(g,R(407,17,266,40),tab==Pack?book.Pending?"返回本次开包":"返回卡包":tab==Guide?"返回图鉴":"返回我的收藏","back");
        }else{
            for(int i=session==null?0:1;i<4;i++){
                var r=R((session==null?313:244)+135*i,14,134,47);bool active=tab==i;
                if(over=="tab"+i&&!active)Fill(g,r,C(0xfff0df),24);
                Label(g,i==0?(book.Pending?"继续开包":"拆卡包"):i==1?"我的收藏  "+book.Seen:i==2?(session!=null?"卡包图鉴":"全图鉴"):"搭配室",r,16,active?accent:ink,true);
                if(active)Fill(g,R(r.X+40,69,54,5),accent,2.5f);
                Zone(r,"tab"+i);
            }
        }
        var audio=R(879,19,96,37);
        Fill(g,audio,over=="sound"?C(0xffe5d2):C(0xf5efe6),19);
        bool mute=!Audible;
        for(int j=0;j<4;j++){
            float h=mute?2:new[]{7,16,11,6}[j];
            Fill(g,R(894+j*5,38-h/2,2.6f,h),mute?soft:accent,1.3f);
        }
        Label(g,mute?"已静音":"音效开",R(918,19,48,37),13,ink,true);
        Zone(audio,"sound");
        Button(g,R(986,19,74,37),session==null?"控制台":"返回首页","studio",false,13);
    }
    // The paper has fewer than forty distinct rows of colour. Preserve
    // the exact gradient at this scale and paint its opaque runs in bulk.
    sealed class Paper {
        readonly List<int> stops=new List<int>();
        readonly List<Color> colors=new List<Color>();
        float scale;
        internal bool Paint(Graphics g,float dpi){
            if(dpi<=0 || dpi>5 || g.PageScale!=1 ||
               g.PageUnit!=GraphicsUnit.Display&&g.PageUnit!=GraphicsUnit.Pixel)return false;
            using(var m=g.Transform)if(!m.IsIdentity)return false;
            int bottom=(int)Math.Ceiling(H*dpi),right=(int)Math.Ceiling(W*dpi);
            if(dpi!=scale){
                stops.Clear();colors.Clear();
                using(var strip=new Bitmap(2,bottom,System.Drawing.Imaging.PixelFormat.Format32bppPArgb)){
                    using(var draw=Graphics.FromImage(strip)){
                        draw.Clear(milk);draw.ScaleTransform(dpi,dpi);PenKit.Quality(draw);
                        Shade(draw,R(0,0,W,H),C(0xfffdf7),C(0xfff1dc),90,0);
                    }
                    for(int y=0;y<bottom;y++){
                        var c=strip.GetPixel(0,y);
                        if(colors.Count>0&&colors[colors.Count-1]==c)continue;
                        stops.Add(y);colors.Add(c);
                    }
                    stops.Add(bottom);
                }
                scale=dpi;
            }
            var state=g.Save();
            g.SmoothingMode=SmoothingMode.None;g.PixelOffsetMode=PixelOffsetMode.None;
            var clip=g.VisibleClipBounds;
            if(clip.Bottom>bottom||clip.Right>right||clip.Left<0||clip.Top<0)g.Clear(milk);
            using(var brush=new SolidBrush(milk))
                for(int i=0;i<colors.Count;i++){
                    brush.Color=colors[i];g.FillRectangle(brush,0,stops[i],right,stops[i+1]-stops[i]);
                }
            g.Restore(state);
            return true;
        }
    }
    readonly Paper wash=new Paper();
    void PaintRoom(Graphics g,float scale){
        hits.Clear();
        if(haveFlatJackets&&book.Pending&&(reduce||now>=fanAt))ClearFlatJackets();
        bool filled=wash.Paint(g,scale);
        if(!filled)g.Clear(milk);
        var state=g.Save();g.ScaleTransform(scale,scale);PenKit.Quality(g);
        if(!filled)Shade(g,R(0,0,W,H),C(0xfffdf7),C(0xfff1dc),90,0);
        if(proof!=null){PhotoView(g);g.Restore(state);return;}
        if(selected!=null)Detail(g);
        else if(tab==Dress)DressingView(g);
        else if(tab!=Pack)AlbumView(g);
        else if(book.Pending && (reduce || now>=fanAt))Deal(g);
        else Market(g);
        Header(g);
        if(notice.Length>0 && notifyTo>now){
            var r=R(240,676,600,36);Fill(g,r,A(ink,242),18);
            Label(g,notice,R(253,676,574,36),14,milk,true);
        }
        g.Restore(state);
    }
    bool Delivering {get{return !reduce&&!skipIntro && tab==Pack && book.Cards.Count==0 && now<1.47;}}
    void Delivery(Graphics g){
        // The kitten advances by the distance its legs travel. The packet
        // swings from the muzzle, then expands into the foreground.
        float u=Sat(Math.Min(.83,now)/1.28),unfold=(float)Ease.Smooth((now-.83)/.64);
        // After the toss, continue away from the camera until the kitten
        // is fully behind its own packet. Don't vanish in the next gap.
        float tuck=(float)Ease.Smooth((now-.91)/.48);
        float scale=2.12f-1.02f*tuck;
        float x=-58+348*u+39*EaseOut((now-.83)/.49);
        float floor=455-49*tuck;
        double step=348*u/(2.12*59)+.63*Sat((now-.83)/.57);
        var pose=Moves.Locomotion(.48,step,59);
        pose.yaw=1.25+1.09*tuck;
        pose.look.x-=.25;
        var state=g.Save();
        g.TranslateTransform(x,floor);g.ScaleTransform(scale,scale);
        renderer.Preview=PetLook.Original(0);
        renderer.Draw(g,0,pose,now);g.Restore(state);
        float angle=(float)(8*Math.Sin(step*6.283))*(1-unfold);
        V grip=renderer.CardGrip;
        float start=x+(float)grip.x*scale-angle*.43f+3,baseY=floor+(float)grip.y*scale+28;
        Packet(g,0,start+(164-start)*unfold,baseY+(341-baseY)*unfold-54*(float)Math.Sin(Math.PI*unfold),.135f+.755f*unfold,angle,false,0);
    }
    float PacketLean(){
        if(reduce||mx<0||dragging)return 0;
        return 2.7f*Math.Max(-1,Math.Min(1,(mx-(164+series*251))/203));
    }
    void Market(Graphics g){
        double t=reduce?0:now;
        float lean=PacketLean();
        for(int i=0;i<28;i++){
            float x=37+(i*233)%1005,y=118+(i*199+34)%423;
            if(i%5==0)Paw(g,x,y,16,A(mid[series],48),-30+i*5);
            else Spark(g,x,y,5+(i%3)*2,A(mid[series],47+i%3*20));
        }
        bool welcome=book.Pending?openingWelcome:!book.WelcomeDone;
        int opacity=book.Pending?(int)(255*(1-Ease.Smooth((now-opened)/.139))):255;
        Label(g,welcome?"第一包，送给你和小伙伴":"这次想去哪里找伙伴？",R(170,87,740,49),27,A(ink,opacity),true);
        Label(g,welcome?"任选一个主题，体验包里有一位伙伴和四份特别礼物":"每包 2 张主题伙伴和 3 张通用奖励，至少 1 张稀有或更高品质",R(134,134,812,30),15,A(soft,opacity));
        if(book.Pending){Unwrap(g);return;}
        if(Delivering&&now<.89){Delivery(g);return;}
        float reveal=Delivering?EaseOut((now-.89)/.58):1;
        for(int i=0;i<book.Sets.Length;i++){
            bool active=series==i,focus=over=="set"+i;
            float cx=164+251*i,cy=(active?341:360)+(active?(float)Math.Sin(t*2.1)*2.2f:focus?-8:0);
            cy+=(1-reveal)*486;
            if(active&&Delivering){Delivery(g);continue;}
            float tilt=active?lean:(i-1.5f)*(focus?.8f:2.1f);
            Oval(g,A(ink,active?21:12),cx,524,active?106:89,8);
            Packet(g,i,cx,cy,active?.89f:.76f,tilt,active,active?tear:0);
            if(Delivering)continue;
            if(active){
                Zone(R(cx-124,cy-176,249,78),"seal");
                Zone(R(cx-122,cy-98,244,275),"open");
            }else Zone(R(cx-111,cy-166,222,323),"set"+i);
            var set=book.Sets[i];
            Label(g,set.Name+"    "+book.Progress(i)+" / "+set.Pool.Count,R(cx-118,532,236,30),15,active?dark[i]:soft,true);
            if(active)Fill(g,R(cx-26,564,52,3),mid[i],1.5f);
            Zone(R(cx-118,530,236,40),"set"+i);
        }
        if(Delivering)return;
        var wish=book.Wish;
        if(wish==null||welcome)Label(g,book.Sets[series].Line,R(188,573,704,32),15,soft);
        else{
            var r=R(179,573,722,32);
            Spark(g,202,589,10,rim[wish.Edition]);
            var wishInfo=wish.Global?"下次抽到「"+Rewards.Grades[wish.Edition]+"」通用奖励时优先获得":
                series==wish.Series?"这包就能遇见它":"请选「"+book.Sets[wish.Series].Name+"」";
            Label(g,"心愿   "+wish.Title+"     ·     "+wishInfo+"    ›",r,15,over=="wishInfo"?accent:deep[wish.Edition],true);
            Zone(r,"wishInfo");
        }
        Button(g,R(391,612,298,54),welcome?"拆开我的体验包":"拆开「"+book.Sets[series].Name+"」","open",true,19);
        Label(g,"向右撕开封口，或按空格拆包",R(210,672,660,32),14,soft);
    }
    int Spotlight(){
        if(!reduce&&burstAt>=-2&&now>=burstAt-.145&&now<=burstAt+.81&&
           book.IsOpen(burstSlot)&&book.Current(burstSlot).Edition>=2)return burstSlot;
        ReleaseLight();return -1;
    }
    static void Glow(Graphics g,float x,float y,float width,float height,Color color){
        using(var path=new GraphicsPath()){
            path.AddEllipse(x-width,y-height,width*2,height*2);
            using(var glow=new PathGradientBrush(path)){
                glow.CenterColor=color;
                glow.CenterPoint=P(x,y);
                glow.SurroundColors=new[]{A(color,0)};
                g.FillPath(glow,path);
            }
        }
    }
    // Painted underneath only the card being revealed. No modal screen,
    // delay or flashing over the other four choices.
    void SpotlightArt(Graphics g,int rank,float x,float y,float lift){
        if(lift<=0)return;
        float t=Sat((now-burstAt)/.8);
        var state=g.Save();
        g.SetClip(R(0,76,W,H-76),CombineMode.Intersect);
        int tint=rank==5?122:rank==4?100:rank==3?67:46;
        SoftLight(g,x,y,A(rank==5?C(0x132644):deep[rank],(int)(tint*lift)),A(gleam[rank],(int)(220*lift)));
        int rays=rank==5?30:20;
        for(int i=0;i<rays;i++){
            double a=Ease.Tau*i/rays+t*.27;
            float u=(float)Math.Cos(a),v=(float)Math.Sin(a);
            float longSide=141+(57+(29*i%71))*lift;
            Color c=rank==4?prism[i%6]:rank==5?aurora[(i%3)+1]:i%2==0?gleam[rank]:milk;
            float breadth=(i%3==0?13:4)*lift;
            using(var b=new SolidBrush(A(c,(int)((32+52*(1-t))*lift))))
                g.FillPolygon(b,new[]{P(x+u*88+v*breadth,y+v*99-u*breadth),
                    P(x+u*longSide,y+v*longSide),P(x+u*88-v*breadth,y+v*99+u*breadth)});
        }
        if(rank>3){
            for(int i=0;i<3;i++){
                var gs=g.Save();
                g.TranslateTransform(x,y);g.RotateTransform(22*(i-1)+t*16);
                Color color=rank==4?prism[(i*2+1)%prism.Length]:aurora[3];
                float span=142+lift*(40+24*i);
                using(var pen=new Pen(A(color,(int)(152*lift)),1.9f))
                    g.DrawArc(pen,-span,-128,2*span,256,143+51*i+t*98,173);
                double angle=(143+51*i+t*98)*Math.PI/180;
                float px=span*(float)Math.Cos(angle),py=128*(float)Math.Sin(angle);
                Glow(g,px,py,18,18,A(color,(int)(212*lift)));
                Spark(g,px,py,9*lift,milk);g.Restore(gs);
            }
        }
        g.Restore(state);
    }
    void Burst(Graphics g,float x,float y,float scale){
        float t=Sat((now-burstAt)/.82);
        if(t<=0||t>=1||reduce)return;
        int rank=book.Current(burstSlot).Edition;
        int count=10+rank*6;
        for(int j=0;j<count;j++){
            double angle=j*2.4+.6*t;
            float radius=.82f+(.51f+.065f*rank)*EaseOut(t)+.24f*(j%3)/2;
            float px=x+95*scale*radius*(float)Math.Cos(angle),py=y+116*scale*radius*(float)Math.Sin(angle)+33*t*t;
            // Leave the pack title and the buttons clear, even during
            // the largest aurora reveal. Fade near them rather than popping.
            float edge=Math.Min(Sat((py-166)/34),Sat((583-py)/29));
            if(edge<=0)continue;
            Color color=rank==5?aurora[1+j%4]:rank==4?prism[j%prism.Length]:(j%2==0?rim[rank]:gleam[rank]);
            float size=(3+rank+(j%5)*1.8f)*(1-t*t)*edge;
            if(j%3==0){
                if(size<.4f)continue;
                Glow(g,px,py,2*size,2*size,A(color,(int)(157*(1-t)*edge)));
                Spark(g,px,py,size,A(milk,(int)(255*(1-t*t)*edge)));
            }else if(j%3==1)Oval(g,A(color,(int)(231*(1-t*t)*edge)),px,py,size*.34f,size*.34f);
            else Spark(g,px,py,size,A(color,(int)(235*(1-t*t)*edge)));
        }
    }
    bool DealPosition(int i,float progress,float pulse,float lift,out float x,out float y,out float angle){
        bool hover=queuedTurn!=null?queuedTurn=="flip"+i:over=="flip"+i;
        float f=EaseOut((progress-.065*i)/.74);
        x=540+202*(i-2)*f;
        y=366+45*(1-f)+(i-2)*(i-2)*2-18*pulse-(hover&&!reduce?10*(1-lift):0);
        angle=(i-2)*(1-f)*10+(2-i)*lift*1.24f;
        return f==1&&!hover;
    }
    void DealOne(Graphics g,int i,float progress,int spot){
        var card=book.Current(i);
        float turn=flip==i?Sat((now-flipped)/Duration):1;
        bool front=book.IsOpen(i)&&turn>=.5f;
        float pulse=flip==i&&!reduce?(float)Math.Sin(turn*Math.PI):0;
        float x,y,angle,lift=0;
        if(i==spot){
            double age=now-burstAt;
            lift=(float)(Ease.Smooth((age+.145)/.365)*(1-Ease.Smooth((age-.464)/.338)));
        }
        bool settled=DealPosition(i,progress,pulse,lift,out x,out y,out angle);
        if(i==spot)x+=(540-x)*(.12f+.022f*card.Edition)*lift;
        float size=.785f+(.038f+.005f*card.Edition)*pulse+(.048f*card.Edition+.05f)*lift;
        if(lift>0)SpotlightArt(g,card.Edition,x,y,lift);
        var s=g.Save();
        if(progress<.5f&&i<4&&spot<0&&flip<0&&!book.IsOpen(i+1)){
            float nx,ny,turnNext;
            DealPosition(i+1,progress,0,0,out nx,out ny,out turnNext);
            ExcludeBack(g,nx,ny,turnNext,.785f);
        }
        g.TranslateTransform(x,y);g.RotateTransform(angle);
        g.ScaleTransform(size*Math.Max(.025f,Math.Abs((float)Math.Cos(turn*Math.PI))),size);
        g.TranslateTransform(-120,-168);
        if(front||i==spot){
            // The opaque face hides this inset. Keep the whole shadow when
            // the card turns edge-on and the inset becomes subpixel.
            bool trimShadow=front&&turn==1;
            var shadow=g.Save();
            if(trimShadow)g.SetClip(R(12,16,216,304),CombineMode.Exclude);
            Drop(g,R(1,1,238,334),18,i==spot?3:2);
            g.Restore(shadow);
            if(front){
                ReleaseBack(i);
                Front(g,card,false);
                if(lift>.02f)Sheen(g,R(0,0,240,336),Sat((now-burstAt-.06)/.55),113,18);
            }else Reverse(g,card.Edition,i);
        }else DealBack(g,card.Edition,i,settled&&i!=flip);
        g.Restore(s);
        if(i==burstSlot)Burst(g,x,y,size/.785f);
        if(front){
            float markY=y+Math.Max(145,size*168+8);
            if(card.First){
                bool granted=card.Plate==book.Granted;
                Fill(g,R(x-31,markY,62,25),granted?deep[card.Edition]:C(0xffdec3),13);
                Label(g,granted?"如愿啦":"新图鉴",R(x-31,markY,62,25),13,granted?milk:C(0x9b3616),true);
            }else Label(g,card.IsItem?"已收藏":"新个体",R(x-49,markY,98,25),13,soft,true);
        }
        Zone(R(x-120*size,y-171*size,240*size,350*size),"flip"+i);
    }
    void Deal(Graphics g){
        float progress=reduce?1:Sat((now-fanAt)/.66);
        bool ready=book.Complete && flip<0;
        int count=book.Shown;
        string title=ready?"这包里，哪张最戳你？":count==0?"先翻哪一张？":"还有 "+(5-count)+" 张等待揭晓";
        if(count==5&&!ready)title="最后一张";
        int fresh=0;for(int i=0;i<5;i++)if(book.IsOpen(i)&&book.Current(i).First)fresh++;
        string result=fresh==0?"这些款式都收集过，伙伴会保留各自的编号":"图鉴新增 "+fresh+" 款，点卡片试穿或查看伙伴";
        int spot=Spotlight();
        for(int i=0;i<5;i++)if(i!=spot)DealOne(g,i,progress,spot);
        if(spot>=0)DealOne(g,spot,progress,spot);
        Label(g,title,R(130,86,820,47),29,ink,true);
        Label(g,ready?result:book.Sets[book.Current(0).Series].Name+"    /    已翻开 "+count+" 张",R(200,130,680,31),16,soft);
        if(ready){
            if(FreshFit()){
                Button(g,R(214,592,190,54),"再挑一包","again",false,17);
                Button(g,R(418,592,209,54),"收进我的收藏","collect",false,17);
                Button(g,R(641,592,225,54),FreshFitTitle(),"resumeFit",true,18);
            }else{
                Button(g,R(319,592,193,54),"再挑一包","again",false,17);
                Button(g,R(525,592,236,54),"收进我的收藏","collect",true,18);
            }
        }else if(!book.Complete){
            Button(g,R(323,592,183,54),"全部翻开","all",false,16);
            Button(g,R(520,592,237,54),count==0?"翻开第一张":"翻开下一张","next",true,18);
        }
        string hint=ready?"收集到的装扮可以反复使用，搭配室里随时换":"点任意卡片，或按空格逐张翻开";
        if(queuedTurn!=null)hint=queuedTurn=="all"?"接下来会自动翻开剩下的卡片":
            queuedTurn=="next"?"下一张准备好了":"接下来翻第 "+(queuedTurn[4]-'0'+1)+" 张";
        Label(g,hint,R(200,657,680,38),14,queuedTurn!=null?accent:soft);
    }
}
#endif
