#if PAW_CARD_LAB && PAW_CARD_CHALLENGE
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using Pocket;

// Compile alongside CardHostChecks with PAW_CARD_CHALLENGE. The standard
// apply phase seeds a private profile. Run challengeLife, challengeSky,
// challengeRays or challengeRates against that same temporary directory.
// Feed the regular renderer a repeatable pointer trajectory. Never open
// a native overlay or post an input event.
partial class DesktopCat
{
    static int PackId(GroveKind guest){
        for(int i=AnimalBook.First;i<Cat.CoatCount;i++)
            if(AnimalBook.Get(i).Guest==guest)return i;
        throw new InvalidOperationException("Missing specimen "+guest);
    }
    int DressChallenge(CardBook book,int code,int mode,int size,bool hat,int gesture=0){
        int n=code%100;
        RewardKind k=code<100?RewardKind.Myth:code<200?RewardKind.Home:code<300?RewardKind.Tide:RewardKind.Pet;
        int id=code>=300?code-300:Rewards.BaseId(k,n);
        CardCloset.Live=new CardCloset(null);
        Role(id,size,mode);
        var e=k==RewardKind.Pet?book.Entries.Find(r=>r.Kind==k&&r.Id==id):book.Extra(k,n);
        var v=k==RewardKind.Myth?CardMyths.Look(n):k==RewardKind.Home?CardHome.Look(n):
            k==RewardKind.Tide?CardTide.Look(n):PetLook.Original(id);
        if(hat){
            v.CardHead=(byte)(34-2*(code%4));
            v.CardNeck=(byte)(25+code%8);
        }
        if(gesture!=0&&!CardGestures.Fits(gesture,id,v))return -1;
        v.CardTrick=(byte)(gesture!=0?gesture:CardGestures.Fits(20,id,v)?20:CardGestures.Fits(24,id,v)?24:19);
        CardCloset.Live.Wear(e.Make(777,90+code,0).Clothed(v));
        CreateSurface();
        return id;
    }
    static Point RayPoint(double a,double r){
        return new Point(960+(int)Math.Round(r*Math.Cos(a)),540+(int)Math.Round(r*Math.Sin(a)));
    }
    Input ChallengeSample(string trace,int i,double t,double dt){
        var f=new Input{pointer=new Point(960,540),time=1+t,dt=dt,reset=i==0,demo=""};
        if(trace=="star"||trace=="rush"||trace=="crawl"){
            double leg=trace=="star"?1.3:trace=="rush"?.86:1.65;
            double extent=trace=="star"?300:trace=="rush"?410:116;
            double turns=t/leg,angle=Math.Floor(turns)*Math.PI/4;
            double u=Ease.Fraction(turns);
            double reach=Ease.Ramp(u,.03,.435)-Ease.Ramp(u,.55,.96);
            f.pointer=RayPoint(angle,extent*reach);
        }else if(trace=="chat"){
            bool field=t>=1.52&&t<5.1||t>=6.1&&t<8.75;
            int step=(int)(18*Ease.Ramp(t,1,5)+34*Ease.Ramp(t,6,10));
            f.pointer=new Point(580+step,440+(i/18%2)*2);
            f.textPointer=field;f.precision=t>3.1&&t<3.75;
            f.leftHeld=t>=3&&t<3.84;f.dragging=f.leftHeld&&t>3.1;
            f.raw=t>=3&&t<3+dt*.95?1:0;
            f.menu=t>9.43&&t<9.96;
        }else if(trace=="input"){
            double pull=Ease.Ramp(t,3.35,4.98)-Ease.Ramp(t,5.72,7.24);
            f.pointer=new Point(565+(int)(785*pull),465+(int)(236*pull));
            f.raw=i==33||i==198?1:i==79?2:i==131?4:0;
            f.leftHeld=i==33||i>=198&&i<318;
            f.dragging=i>209&&i<318;f.grab=f.dragging;
            f.scroll=i==420||i==434?120:i==475?-120:0;
        }else if(trace=="wake"){
            double s=Ease.Ramp(t,16.35,17.18);
            f.pointer=new Point(430+(int)(1030*s),310+(int)(526*s));
        }else if(trace=="swap"){
            f.pointer=new Point(740,460);
            f.reset=i%144==0;
        }
        f.press=f.raw>=3?3:f.raw;return f;
    }
    unsafe void MotionChallenge(CardBook book,string folder,string phase){
        var old=CardCloset.Live;
        area=pocketArea=new Rectangle(0,0,1920,1080);
        ready=true;yarn=true;
        guide.Policy=ClassicFollow.HideOnText|ClassicFollow.NoMark;
        int jelly=300+PackId(GroveKind.Jellyfish);
        int[] actors=phase=="challengeMini"?new[]{300,14,228,26}:new[]{
            300,313,14,228,26,34,115,123,202,209,jelly,28};
        bool touch=phase=="challengeTouch";
        bool reach=phase=="challengeReach"||touch,study=phase=="challengeMythBody";
        bool high=phase=="challengeHigh";
        bool roof=phase=="challengeRoof"||high,dock=phase=="challengeDock",sky=phase=="challengeSky";
        bool album=phase=="challengeAlbum"||reach||study||roof,rates=phase=="challengeRates";
        bool edit=phase=="challengeTyping";
        bool kun=phase=="challengeKun",life=phase=="challengeLife"||kun||album||edit;
        if(kun)actors=new[]{26};
        if(reach)actors=new[]{34,26,13,15,16,22};
        if(roof)actors=new[]{300,313,115,26,123,34};
        if(high)actors=new[]{300,313,115,202,228,14};
        if(study){
            actors=new int[CardMyths.Count];
            for(int i=0;i<actors.Length;i++)actors[i]=i+1;
        }
        int countFrames=0,blank=0,clipped=0,blocked=0,caught=0,swapped=0,longest=0,caretHits=0;
        int masks=0,edgeMasks=0;
        using(var probe=touch?new Cat(2):null)
        using(var page=album?new Bitmap(1260,1200,PixelFormat.Format32bppPArgb):null)
        using(var g=album?Graphics.FromImage(page):null)
        using(var log=new StreamWriter(Path.Combine(folder,"challenge.csv"))){
            log.WriteLine("code,mode,trace,frame,time,dpi,unit,cx,cy,x,y,step,gap,cubX,cubY,tip,alpha,clip,state,hit,pad,contact,trick,ball,action");
            foreach(int mode in roof||sky?new[]{Partner.Smart}:life&&!album?new[]{Partner.Classic,Partner.Smart}:new[]{Partner.Classic})
            foreach(int actor in actors){
                int row=Array.IndexOf(actors,actor);
                if(album&&row%6==0){
                    g.Clear(Color.WhiteSmoke);
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                }
                for(int who=sky?1:0;who<=(sky?CardGestures.Count:0);who++)
                foreach(string name in edit?new[]{"chat"}:roof||sky?new[]{"wake"}:dock?new[]{"input"}:album?new[]{"input","wake"}:rates?new[]{"24","48","100","144"}:
                    life?new[]{"chat","input","wake","swap"}:new[]{"star","rush","crawl"}){
                    dpi=rates?new[]{1f,1.25f,1.75f,2f}[row%4]:1.5f;
                    int gesture=high?new[]{8,18,24,19,21,18}[row]:who;
                    int code=actor,id=DressChallenge(book,actor,mode,rates?row%3:2,true,gesture);
                    if(id<0)continue;
                    double dt=name=="wake"||name=="swap"?1.0/30:1.0/60;
                    int frames=roof||sky?233:name=="star"?624:name=="rush"?413:name=="crawl"?792:
                        name=="chat"?790:name=="input"?640:name=="wake"?717:576;
                    if(rates){
                        dt=1.0/int.Parse(name,CultureInfo.InvariantCulture);
                        frames=(int)Math.Round(6.88/dt);
                    }
                    double px=0,py=0,unit=scale*dpi;
                    int run=0;
                    for(int i=0;i<frames;i++){
                        var input=ChallengeSample(rates?"rush":name,i,i*dt,dt);
                        if(edit){
                            // Two typed lines, including a selection and
                            // an IME menu. Supply geometry, never real keys.
                            int col=i<366?(i-92)/8:(i-366)/6;
                            caret=!input.textPointer?RectangleF.Empty:new RectangleF(594+17*(col%15),432+24*(col/15),2,22);
                        }
                        if(name=="swap"&&i>0&&i%144==0){
                            // Stage draft and return, including a same-rig
                            // outfit swap, followed by a different model.
                            studio.OpenTestDraft(BuildStudioState(1));
                            studio.FittingForTest(true);studio.FittingForTest(false);
                            code=i==144?actor:i==288?14:actor;
                            id=DressChallenge(book,code,mode,2,i!=144);
                            swapped++;
                        }
                        var r=Render(input);countFrames++;
                        if(touch&&name=="input"&&(i==43||i==89||i==144||i==213||i==233||i==260)){
                            var dress=CurrentOutfit;
                            for(int h=0;h<=CardWear.HeadCount+4;h++){
                                dress.CardHead=h<=CardWear.HeadCount?(byte)h:(byte)0;
                                dress.Hat=h>CardWear.HeadCount?(HatType)(h-CardWear.HeadCount):HatType.None;
                                dress.CardNeck=(byte)(1+(h*7+code)%CardWear.NeckCount);
                                for(int j=0;j<12;j++){
                                    var q=kitten.pose;q.yaw=Math.PI*j/6;
                                    masks++;
                                    if(!probe.TouchMask(id,dress,q,r.state,1+i*dt))continue;
                                    if(edgeMasks++<8)Console.WriteLine("contact edge {0}, {1}, hat {2}, angle {3}",code,i,h,j);
                                }
                            }
                        }
                        if(album){
                            int tile=name=="input"?(i==43?0:i==260?1:i==445?2:-1):
                                (i==99?3:i==455?4:i==514?5:-1);
                            if(reach)tile=name=="input"?(i==43?0:i==89?1:i==233?2:i==260?3:i==329?4:-1):i==455?5:-1;
                            if(roof)tile=i==1?0:i==22?1:i==42?2:i==104?3:i==142?4:i==157?5:-1;
                            if(high)tile=i==85?0:i==100?1:i==110?2:i==133?3:i==139?4:i==147?5:-1;
                            if(tile>=0){
                                if(reach)Console.WriteLine(code+" "+name+" "+i+" "+model.InspectReach());
                                int l=210*tile,h=200*(row%6);
                                g.FillRectangle(Brushes.White,l+2,h+2,206,196);
                                g.DrawImage(bitmap,new Rectangle(l+10,h-3,190,190));
                                if(roof){
                                    float ux=(float)(l+10+190.0*(input.pointer.X-r.origin.X)/side);
                                    float uy=(float)(h-3+190.0*(input.pointer.Y-r.origin.Y)/side);
                                    g.DrawEllipse(Pens.DarkViolet,ux-4,uy-4,8,8);
                                    g.FillEllipse(Brushes.LimeGreen,ux-1,uy-1,2,2);
                                    Console.WriteLine(code+" "+i+" "+model.RoofPart());
                                }
                                g.DrawString(code+" "+r.state+" "+i,SystemFonts.DefaultFont,Brushes.DimGray,l+45,h+170);
                            }
                        }
                        if(model.ReadTestLook().CardHead!=CurrentOutfit.CardHead||
                           model.ReadTestLook().Myth!=CurrentOutfit.Myth||
                           model.ReadTestLook().Buddy!=CurrentOutfit.Buddy||DesktopRole.Id!=id)
                            throw new InvalidDataException("Stale costume "+code+" / "+name+" / "+i);
                        int tx=input.pointer.X-r.origin.X,ty=input.pointer.Y-r.origin.Y;
                        int ink=(uint)tx<(uint)side&&(uint)ty<(uint)side?
                            (int)((uint)((int*)dibPixels)[ty*side+tx]>>24):0;
                        if(guide.Alpha==255&&ink>=160&&kitten.ContactWeight==0&&!kitten.SteppingToTap&&!kitten.ball){
                            blocked++;longest=Math.Max(longest,++run);
                        }else run=0;
                        if(edit&&!caret.IsEmpty&&guide.Alpha==255){
                            int col=(int)caret.X-r.origin.X,rowTop=(int)caret.Y-r.origin.Y;
                            for(int cy=rowTop;cy<rowTop+caret.Height;cy++)
                                if((uint)col<(uint)side&&(uint)cy<(uint)side&&
                                   ((uint)((int*)dibPixels)[cy*side+col]>>24)>=160){caretHits++;break;}
                        }
                        bool crop=InkOutside(r.origin,area,Rectangle.Empty)||model.TallMask();
                        if(kun&&(crop||name=="swap"&&i==159||name=="input"&&i==635)){
                            Console.WriteLine("{0} {1} {2} {3}",mode,name,i,crop?model.EdgeDescription():"safe");
                            bitmap.Save(Path.Combine(folder,mode+name+i+".png"),ImageFormat.Png);
                        }
                        if(crop)clipped++;
                        if(!model.HasBody()||guide.Alpha==0&&name!="chat")blank++;
                        double x=kitten.x,y=kitten.y;
                        double d=input.reset?0:Math.Sqrt((px-x)*(px-x)+(py-y)*(py-y))/unit;
                        double dx=(input.pointer.X-x)/unit,dy=(input.pointer.Y-y)/unit;
                        double gap=Math.Sqrt(dx*dx+dy*dy);
                        double strike=r.hit==0?0:model.StrikeDistance(dx,dy,r.hit);
                        if(r.hit!=0)caught++;
                        px=x;py=y;
                        log.WriteLine("{0},{1},{2},{3},{4:f3},{5:f2},{6:f3},{7},{8},{9:f2},{10:f2},{11:f3},{12:f3},{13:f2},{14:f2},{15},{16},{17},{18},{19},{20:f2},{21:f3},{22:f3},{23},{24}",
                            code,mode,name,i,i*dt,dpi,unit,input.pointer.X,input.pointer.Y,x,y,d,gap,
                            cubX,cubY,ink,guide.Alpha,crop?1:0,r.state,r.hit,strike,kitten.ContactWeight,
                            kitten.CardSeconds,kitten.ball?1:0,kitten.CardEquipped);
                    }
                    log.Flush();
                }
                if(album&&(row%6==5||row==actors.Length-1))page.Save(Path.Combine(folder,"poses-"+row/6+".png"));
            }
        }
        CardCloset.Live=old;
        if(edit)caret=RectangleF.Empty;
        Console.WriteLine("{0} frames, {1} contacts, {2} blank, {3} clipped, {4} taps, {5} swaps",
            countFrames,blocked,blank,clipped,caught,swapped);
        Console.WriteLine("Longest overlap {0}, typed caret hits {1}",longest,caretHits);
        if(sky||roof)Expect(blocked==0,"overhead props clear the smart pointer");
        if(phase=="challengeLife")Expect(caught==72&&swapped==72,"all taps and costume changes");
        if(edit)Expect(caught==0&&caretHits==0,"contact-free typing and selection");
        if(touch)Expect(edgeMasks==0,masks+" dressed taps and drags, "+edgeMasks+" contacted edges");
        Expect(blank+clipped==0,"motion challenge");
    }
}
internal sealed partial class Cat
{
    internal bool HasBody(){return xMax>xMin&&yMax>yMin;}
    internal bool TouchMask(int id,PetLook outfit,Posture pose,string state,double t){
        p=pose;coat=id;beat=t;Preview=outfit;CardState=state;CardSeconds=-1;
        Clear();Solve();Palette();Build();
        dirtyX0=xMin;dirtyX1=xMax;dirtyY0=yMin;dirtyY1=yMax;
        return TallMask();
    }
    internal int RoofPart(){
        int x=(int)Math.Round((CardSmartTip.x+X0)*samples),y=(int)Math.Round((CardSmartTip.y+Y0)*samples);
        return (uint)x<w&&(uint)y<h?parts[y*w+x]:-1;
    }
    internal string InspectReach(){
        Func<V,string> pt=v=>string.Format("({0:0},{1:0},{2:0})",v.x,v.y,v.z);
        return string.Format("slap {0:f2} {1:f2} stretch {2:f2} open {3:f2} snooze {4:f2} head {5} chest {6} hands {7} {8} yarn {9} r={10:f1}",
            p.slapL,p.slapR,p.stretch,p.open,p.snooze,pt(head),pt(chest),pt(paws[0]),pt(paws[1]),pt(yarnPos),yarnRadius);
    }
    internal string EdgeDescription(){
        int d=radius+1;
        for(int x=d;x<w-d;x++){
            if(parts[w*d+x]!=0)return "top "+x+" "+parts[w*d+x]+" "+cubFleckA.y+" "+cubFleckB.y;
            if(parts[(h-1-d)*w+x]!=0)return "bottom "+x+" "+parts[(h-1-d)*w+x];
        }
        for(int y=d;y<h-d;y++){
            if(parts[y*w+d]!=0)return "left "+y+" "+parts[y*w+d];
            if(parts[(y+1)*w-d-1]!=0)return "right "+y+" "+parts[(y+1)*w-d-1];
        }
        return "outside";
    }
}
#endif
