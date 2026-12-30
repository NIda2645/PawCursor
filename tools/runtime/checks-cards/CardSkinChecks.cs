#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Collections.Generic;
using Pocket;
using System.Diagnostics;

internal sealed partial class Cat
{
    // Take the actual material before rim tint, lighting, eye masks and
    // outlines. A single paint-bucket fill must fail even on a shaded rig.
    internal int SwatchInk(double u,double v,bool side){
        if(look.CardCoat==32)
            return TideSpots((u-.5)*(side?48:31),(v-.5)*28,side?.69:.31+.25*v);
        if(look.CardCoat==31)
            return BlackIce(new V((u-.5)*26,(.5-v)*29,side?15-41*u:17-23*u),!side);
        if(side){
            double arc=1.5-2.41*v;
            return SkinBody(hips+bodyAcr*(13.7*Math.Cos(arc))+brow*(13.7*Math.Sin(arc))+
                bodyFwd*(length*(1.26-1.58*u)));
        }
        double lat=1.51-2.56*v,lon=(u-.5)*2.83;
        return SkinFace(20.8*Math.Sin(lon)*Math.Cos(lat),16*Math.Sin(lat),17.2*Math.Cos(lon)*Math.Cos(lat));
    }

    internal int[] SkinSnapshot(){return (int[])pixels.Clone();}
    internal int[] WaterSample(){
        var colors=new int[256];
        for(int i=0;i<colors.Length;i++)colors[i]=TideSpots((i%16-8)*2.4,(i/16-8)*2.4,.53);
        return colors;
    }
    static bool FurPatch(int part){return part==HmShade||part==HmCoat||part==HmBib||part==HmMark||part==HmPatch;}
    internal int CheckSkinGeometry(Cat raw){
        int protectedSamples=0;
        if(xMin!=raw.xMin||xMax!=raw.xMax||yMin!=raw.yMin||yMax!=raw.yMax)
            throw new InvalidDataException("Coat changed model extents");
        for(int y=yMin;y<=yMax;y++)for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
            int part=parts[i];
            // The folded ears and the tail tufts swap their fur segments
            // to match the new markings. No other geometry may change.
            bool tuft=(home==CardHome.Fold||home==CardHome.Cavy||home==CardHome.Persian)&&
                FurPatch(part)&&FurPatch(raw.parts[i]);
            if(part!=raw.parts[i]&&!tuft||part!=0&&depth[i]!=raw.depth[i])
                throw new InvalidDataException("Depth or coverage on "+look.Buddy+" at "+x+"/"+y+
                    " material "+raw.parts[i]+"->"+part+" depth "+raw.depth[i]+"->"+depth[i]);
            // Compare the material before the silhouette and creases take
            // on the new coat's rim tint. Include eyes painted on a skull.
            bool eyes=home!=0?(part==HmSpark||part==HmEye||part==HmInk):part==TGlint||part==TJet;
            double xx=(x+.5)/samples-X0,yy=(y+.5)/samples-Y0;
            if(tide!=0&&part==TSkull){
                int d=TideWaterMask(face.Inverse(new V(xx,yy,depth[i])-head));
                eyes=d==TEye||d==TGlint||d==TJet||d==TDark||d==TWhite;
            }
            if(eyes){
                if(Pigment(xx,yy,depth[i],part,0)!=raw.Pigment(xx,yy,depth[i],part,0))
                    throw new InvalidDataException("Changed eye or nose on "+look.Buddy+" material "+part);
                protectedSamples++;
            }
        }
        return protectedSamples;
    }
    internal int CompareSkin(int[] saved,bool checkCoverage){
        int changed=0;
        for(int i=0;i<pixels.Length;i++)if(pixels[i]!=saved[i]){
            if(checkCoverage && (parts[i]==0 || saved[i]==0 || pixels[i]==0))
                throw new InvalidDataException("A skin changed the model silhouette");
            changed++;
        }
        return changed;
    }
}

internal sealed partial class CardRoom
{
    internal void SkinSamples(string dest){
        using(var b=new Bitmap(1230,1125,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(b)){
            PenKit.Quality(g);g.Clear(Color.FromArgb(247,243,237));
            for(int n=27;n<=32;n++){
                var trial=book.Extra(RewardKind.Coat,n).Sample();
                PetLook sample;
                if(!trial.Resolve(out sample)||!Rewards.ValidLook(trial.Id,sample))
                    throw new InvalidDataException("Missing preview "+n);
                var saved=g.Save();
                g.TranslateTransform(35+(n-27)%3*400,36+(n-27)/3*550);
                g.ScaleTransform(1.5f,1.5f);Front(g,trial,false);g.Restore(saved);
                SetDetail(trial);
                if(modelCard==null||modelLook.CardCoat!=n||!Rewards.ValidLook(modelCard.Id,modelLook))
                    throw new InvalidDataException("Bad display model "+n);
                if(n>=31){
                    if(!modelCard.Trial||modelLook.Buddy!=CardSkins.HostBuddy(n)||CanSave(modelCard,modelLook))
                        throw new InvalidDataException("Locked sea model "+n);
                    selected=trial;TryDetail();
                    if(!target.Trial||draft.CardCoat!=n||CanSave(target,draft)||Choice!=null)
                        throw new InvalidDataException("Locked coat applied "+n);
                }
            }
            if(book.Cards.Count!=0||book.Known.Count!=0)throw new InvalidDataException("Preview granted a reward");
            b.Save(Path.Combine(dest,"coats-cards.png"),ImageFormat.Png);
        }
        Console.WriteLine("Six uncollected cards rendered. Locked hosts can preview only.");
    }
}

internal static class CardSkinChecks
{
    static string dest;
    static Color Ink(int rgb){return Color.FromArgb(rgb|unchecked((int)0xff000000));}
    static void Check(bool good,string message){
        if(!good)throw new InvalidOperationException(message);
    }
    static Posture Pose(int id,int seq,double time,double angle){
        var spec=AnimalBook.Get(id);
        Posture p;
        string state;
        if(seq==0){state="sit";p=Moves.Sit(time,false);}
        else if(seq==1){state="idle";p=Moves.Idle(time);}
        else if(seq==2){
            state="run";double len=spec==null?100:spec.Dash;
            p=Moves.Locomotion(1,time,len);
            if(spec!=null)AnimalMotion.Travel(spec,ref p,time,1,len);
        }
        else{state="sleep";p=Moves.Sleep(time);}
        if(spec!=null)AnimalMotion.Expression(spec,ref p,state,time);
        p.yaw=angle;
        return p;
    }

    static void Draw(Cat model,Graphics g,int id,int skin,int seq,double angle,double time,float x,float y,float zoom){
        Check(CardSkins.Supports(skin,id),"unsupported "+id+" / "+skin);
        var look=PetLook.Original(id);
        look.CardCoat=(byte)skin;
        look.Hat=HatType.None;look.Collar=CollarType.None;
        model.Preview=look;
        var saved=g.Save();
        g.TranslateTransform(x,y);g.ScaleTransform(zoom,zoom);
        model.Draw(g,id,Pose(id,seq,time,angle),time);
        g.Restore(saved);
    }

    static void Sheet(int first,string filename){
        const int w=169,h=149;
        int columns=7,rows=Math.Min(first>=15?6:7,CardSkins.Count-first+1);
        int[] species={0,0,0,18,34,12,20};
        double[] angles={-.12,-1.14,2.56,-.36,-.27,-.51,-.42};
        int[] poses={0,1,1,0,0,0,0};
        int[] hues={0,0x7647ab,0xb86715,0xac3959,0x225caf,0x09756b};
        using(var b=new Bitmap(columns*w+145,h*rows+67+(first==1?48:0)))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(3))
        using(var title=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var small=new Font("Microsoft YaHei UI",13,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x433856)))
        using(var muted=new SolidBrush(Ink(0xeeeef8))){
            PenKit.Quality(g);g.Clear(Ink(0xfaf9fc));
            string[] names={"正面","侧面","背面","柴犬","仓鼠","小熊猫","兔子"};
            g.DrawString("花色",title,ink,23,19);
            for(int i=0;i<columns;i++){
                if(first==1)g.DrawString(names[i],title,ink,139+i*w+68,57+h+12);
                if(first==1 && i>2)continue;
                g.DrawString(names[i],title,ink,139+i*w+68,19);
            }
            for(int row=0;row<rows;row++){
                int n=first+row;
                int top=57+row*h+(first==1 && row>0?48:0);
                if(row%2==0)g.FillRectangle(muted,0,top,b.Width,h);
                using(var warm=new SolidBrush(Ink(hues[Rewards.Rank(RewardKind.Coat,n)])))
                    g.DrawString(CardSkins.Name(n),title,warm,23,top+65);
                g.DrawString(n==1?"01  ·  黑猫专属":n.ToString("00"),small,ink,23,top+41);
                for(int k=0;k<columns;k++){
                    int id=n==1?0:species[k];
                    int state=n==1 && k>2?k==6?3:k==5?2:1:poses[k];
                    double angle=n==1 && k>2?k==5?1.25:k==4?.11:k==6?-.42:1.89:angles[k];
                    float x=139+k*w+w/2;
                    if(n==1 && k>2){
                        string[] posesBlack={"转身","站立","奔跑","熟睡"};
                        g.DrawString(posesBlack[k-3],title,ink,x-17,19);
                    }
                    Draw(model,g,id,n,state,angle,.43,x,top+115,k==6?1.04f:1.19f);
                }
            }
            b.Save(Path.Combine(dest,filename),ImageFormat.Png);
        }
    }

    static void Showcase(string name,bool dressed){
        const int w=290,h=289,cols=4;
        int[] ids={0,0,1,18,34,13,12,2,16,21,0,4,13,18,8,20,12,18,34,20,16,13,18,0,4,0,0,0,0,0,0,0};
        int[] hats={8,5,3,1,2,5,6,4,7,8,9,4,10,6,1,2,4,6,7,3,5,9,10,6,5,8,17,12,23,18,25,16};
        int[] necks={6,1,7,2,4,3,6,8,5,1,3,7,8,6,5,2,7,1,8,4,2,3,6,7,5,8,10,21,11,16,3,19};
        using(var b=new Bitmap(cols*w,h*8+60))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(3))
        using(var title=new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var small=new Font("Microsoft YaHei UI",14,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var pale=new SolidBrush(Ink(0xf3f2fe)))
        using(var muted=new SolidBrush(Ink(0x323046)))
        using(var ink=new SolidBrush(Ink(0x282739))){
            PenKit.Quality(g);g.Clear(Ink(0x282739));
            g.DrawString(dressed?"花色与穿戴  /  搭配展示":"特别花色  /  正面与转身",title,pale,26,17);
            var centered=new StringFormat{Alignment=StringAlignment.Center};
            for(int i=0;i<ids.Length;i++){
                int n=i+1;
                int buddy=n<27?0:dressed?new[]{29,10,17,30,113,111}[n-27]:CardSkins.HostBuddy(n);
                int id=buddy!=0?BuddyId(buddy):n>=27?Rewards.Host(RewardKind.Coat,n):dressed?ids[i]:0;
                int x=i%cols*w,y=60+i/cols*h;
                bool dark=(i%cols+i/cols)%2==1;
                if(!dark)g.FillRectangle(pale,x,y,w,h);
                else g.FillRectangle(muted,x,y,w,h);
                bool turn=n>=29;
                var look=buddy!=0?BuddyLook(buddy):PetLook.Original(id);
                look.Hat=HatType.None;look.Collar=CollarType.None;
                look.CardCoat=(byte)n;
                if(dressed){
                    CardWear.Apply(ref look,true,hats[i]);
                    CardWear.Apply(ref look,false,necks[i]);
                }
                model.Preview=look;
                var saved=g.Save();
                float zoom=buddy>100?1.94f:turn?1.79f:dressed?1.88f:2.01f;
                g.TranslateTransform(x+132,y+195);g.ScaleTransform(zoom,zoom);
                model.Draw(g,id,Pose(id,turn?1:0,.43,buddy==112?-.49:turn?-.86:-.27),.43);
                g.Restore(saved);
                g.DrawString(CardSkins.Name(n),title,dark?pale:ink,x+w*.5f,y+229,centered);
                if(dressed){
                    string pair=CardWear.Name(true,hats[i])+"  ·  "+CardWear.Name(false,necks[i]);
                    g.DrawString(pair,small,dark?pale:ink,x+w*.5f,y+255,centered);
                }
            }
            centered.Dispose();
            b.Save(Path.Combine(dest,name+".png"),ImageFormat.Png);
        }
    }
    static int BuddyId(int buddy){return buddy>100?CardTide.BaseId(buddy-100):CardHome.BaseId(buddy);}
    static PetLook BuddyLook(int buddy){return buddy>100?CardTide.Look(buddy-100):CardHome.Look(buddy);}
    static string BuddyName(int buddy){return buddy>100?CardTide.Name(buddy-100):CardHome.Name(buddy);}
    static int InkDistance(Color a,Color b){
        return Math.Max(Math.Abs(a.R-b.R),Math.Max(Math.Abs(a.G-b.G),Math.Abs(a.B-b.B)));
    }
    static void Swatches(){
        const int columns=4,w=334,h=139,sw=144,sh=87;
        int count=CardSkins.Count,total=0,least=int.MaxValue;
        using(var model=new Cat(1))
        using(var atlas=new Bitmap(columns*w+36,88+h*((count+columns-1)/columns)))
        using(var g=Graphics.FromImage(atlas))
        using(var stamp=new Bitmap(sw,sh))
        using(var ink=new SolidBrush(Ink(0x264555)))
        using(var label=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var title=new Font("Microsoft YaHei UI",22,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var csv=new StreamWriter(Path.Combine(dest,"patterns.csv"),false,new System.Text.UTF8Encoding(true))){
            g.Clear(Ink(0xf6f3e9));PenKit.Quality(g);
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.DrawString("伙伴花纹   /   原色纹样",title,ink,32,16);
            g.DrawString("左侧取面部，右侧取躯干。鳐鱼取两块翼面。关闭光照、描边、眼睛及装备。",label,ink,34,51);
            csv.WriteLine("id,name,samples,faceOrWing,flankOrWing,combined");
            for(int n=1;n<=count;n++){
                int buddy=CardSkins.HostBuddy(n);
                int id=buddy!=0?BuddyId(buddy):Rewards.Host(RewardKind.Coat,n);
                var look=buddy!=0?BuddyLook(buddy):PetLook.Original(id);
                look.CardCoat=(byte)n;
                model.CardReduced=true;model.Preview=look;
                var saved=g.Save();g.TranslateTransform(-260,-260);
                model.Draw(g,id,Pose(id,1,.68,-.81),.68);g.Restore(saved);
                int x=32+(n-1)%columns*w,y=87+(n-1)/columns*h;
                g.DrawString(n.ToString("00")+"    "+CardSkins.Name(n),label,ink,x,y);
                var changes=new int[2];
                for(int p=0;p<2;p++){
                    for(int j=0;j<sh;j++)for(int i=0;i<sw;i++){
                        var c=Ink(model.SwatchInk((i+.5)/sw,(j+.5)/sh,p==1));
                        stamp.SetPixel(i,j,c);
                        // Ignore channel noise or slow ramps. Count pairs
                        // separated by a short step on the same material.
                        if(i>=6&&InkDistance(c,stamp.GetPixel(i-6,j))>=36||
                           j>=6&&InkDistance(c,stamp.GetPixel(i,j-6))>=36)changes[p]++;
                    }
                    g.DrawImageUnscaled(stamp,x+p*(sw+7),y+28);
                }
                int both=changes[0]+changes[1];
                csv.WriteLine("{0},{1},{2},{3},{4},{5}",n,CardSkins.Name(n),2*sw*sh,changes[0],changes[1],both);
                Check(both>=160,"No local pattern in coat "+n);
                total+=2*sw*sh;least=Math.Min(least,both);
            }
            atlas.Save(Path.Combine(dest,"coats-patterns.png"),ImageFormat.Png);
        }
        Console.WriteLine("Unlit swatches: "+count+" coats, "+total+" samples, min "+least+" local contrasts.");
    }
    static readonly int[] Species={0,0,0,0,13,29,10,13,29,1,3,17,20,30,113,112,111,134};
    static readonly int[] Coats={27,28,29,30,27,27,28,28,28,29,29,29,30,30,31,32,32,32};
    static void NaturalSheet(int first,string file){
        int rows=6,w=209,h=172;
        using(var b=new Bitmap(158+6*w,54+rows*h))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(3))
        using(var label=new Font("Microsoft YaHei UI",17,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var small=new Font("Microsoft YaHei UI",14,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x29283a)))
        using(var wash=new SolidBrush(Ink(0xf4eee3)))
        using(var color=new SolidBrush(Ink(0x286466)))
        using(var center=new StringFormat{Alignment=StringAlignment.Center}){
            string[] labels={"原本花色","正面","侧面","背面","转身","穿戴"};
            string[] states={"sit","sit","idle","idle","run","sit"};
            int[] poses={0,0,1,1,2,0};
            double[] angles={-.32,-.18,-1.3,2.98,1.18,-.36};
            PenKit.Quality(g);g.Clear(Ink(0xfffdf8));
            g.DrawString("自然花色",label,ink,19,16);
            for(int k=0;k<labels.Length;k++)g.DrawString(labels[k],label,ink,158+(k+.5f)*w,16,center);
            for(int i=0;i<rows;i++){
                int row=first+i,top=54+h*i,n=Coats[row],buddy=Species[row];
                int id=buddy==0?Rewards.Host(RewardKind.Coat,n):BuddyId(buddy);
                var look=buddy==0?PetLook.Original(id):BuddyLook(buddy);
                Check(CardSkins.Supports(n,id,buddy),"bad swatch "+row);
                if(i%2==0)g.FillRectangle(wash,0,top,b.Width,h);
                string pet=buddy==0?(n==29?"柴犬":"黑猫"):BuddyName(buddy);
                g.DrawString(n+"   ·   "+pet,small,ink,19,top+58);
                g.DrawString(CardSkins.Name(n),label,color,19,top+85);
                for(int k=0;k<6;k++){
                    double t=k==4?.83:.31;
                    var trial=look;
                    if(k>0)Rewards.Wear(ref trial,RewardKind.Coat,n);
                    if(k==5){
                        Rewards.Wear(ref trial,RewardKind.Head,1+row*5%CardWear.HeadCount);
                        Rewards.Wear(ref trial,RewardKind.Neck,1+row*7%CardWear.NeckCount);
                    }
                    Check(Rewards.ValidLook(id,trial),"invalid wardrobe "+buddy+" / "+n);
                    model.Preview=trial;model.CardState=states[k];
                    var saved=g.Save();
                    float zoom=buddy==134?1.17f:buddy==112?1.3f:k==5?1.47f:1.53f;
                    g.TranslateTransform(158+(k+.5f)*w+(k==2?-9:k==4?9:0),top+(buddy>100?144:137));
                    g.ScaleTransform(zoom,zoom);
                    model.Draw(g,id,Pose(id,poses[k],t,angles[k]),t);
                    g.Restore(saved);
                }
            }
            b.Save(Path.Combine(dest,file+".png"),ImageFormat.Png);
        }
    }
    static void BuddyCoverage(){
        int pairs=0,denied=0,frames=0,restored=0,samples=0;
        var states=new[]{"sit","idle","run","sleep"};
        using(var b=new Bitmap(222,218))
        using(var g=Graphics.FromImage(b))
        using(var raw=new Cat(2))
        using(var model=new Cat(2)){
            g.TranslateTransform(110,158);
            for(int which=0;which<CardHome.Count+CardTide.Count;which++){
                int buddy=which<CardHome.Count?which+1:which-CardHome.Count+101;
                int id=BuddyId(buddy);
                var plain=BuddyLook(buddy);
                for(int n=1;n<=CardSkins.Count;n++){
                    var candidate=plain;
                    Rewards.Wear(ref candidate,RewardKind.Coat,n);
                    bool available=CardSkins.Supports(n,id,buddy);
                    Check(Rewards.ValidLook(id,candidate)==available,"saved outfit restrictions");
                    Check(Rewards.Supports(RewardKind.Coat,n,id,plain)==available,"wardrobe restrictions");
                    var tested=candidate;
                    CardSkins.Apply(id,ref tested);
                    Check(tested.CardCoat==(available?n:0),"temporary palette restrictions");
                    if(!available){denied++;continue;}
                    Check(candidate.Equals(tested),"buddy colours overwritten");
                    Check(!CardSkins.Supports(n,(id+1)%Cat.CoatCount,buddy),"wrong skeleton");
                    PetLook read;
                    Check(PetLook.Read(id,candidate.Pack(),out read)&&read.Equals(candidate),"saved buddy coat");
                    tested=read;tested.Myth=1;
                    CardSkins.Apply(id,ref tested);
                    Check(tested.CardCoat==0,"myth must stay unchanged");
                    pairs++;
                    for(int pose=0;pose<4;pose++){
                        model.CardState=raw.CardState=states[pose];
                        model.CardReduced=raw.CardReduced=pose==3;
                        for(int j=0;j<24;j++){
                            var dressed=plain;
                            int hat=(j+3*pose)%CardWear.HeadCount+1,neck=(j+5*pose)%CardWear.NeckCount+1;
                            if(pose>0){
                                Rewards.Wear(ref dressed,RewardKind.Head,hat);
                                Rewards.Wear(ref dressed,RewardKind.Neck,neck);
                            }
                            string original=dressed.Pack();
                            double t=.03+j*.061+pose*1.72;
                            var p=Pose(id,pose,t,j*Math.PI/12);
                            raw.Preview=dressed;raw.Draw(g,id,p,t);
                            var old=raw.SkinSnapshot();
                            Rewards.Wear(ref dressed,RewardKind.Coat,n);
                            model.Preview=dressed;model.Draw(g,id,p,t);
                            samples+=model.CheckSkinGeometry(raw);
                            Check(model.CompareSkin(old,false)>32,"invisible coat "+n+" on "+buddy);
                            frames++;
                            Rewards.Wear(ref dressed,RewardKind.Coat,0);
                            model.Preview=dressed;model.Draw(g,id,p,t);
                            Check(model.CompareSkin(old,false)==0&&dressed.Pack()==original,
                                "restoration failed "+buddy+" / "+n+" at "+pose+" / "+j);
                            restored++;
                        }
                    }
                }
            }
        }
        Check(pairs==14&&samples>0,"unexpected buddy coverage");
        Console.WriteLine("Buddy coverage: "+pairs+" supported, "+denied+" excluded, "+frames+" covered poses, "+
            samples+" protected pupil or nose samples, "+restored+" exact restorations.");
    }
    static void WaterMotion(){
        int moving=0;
        using(var b=new Bitmap(230,220))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(2)){
            g.TranslateTransform(115,161);
            var v=CardTide.Look(CardTide.Manta);v.CardCoat=32;
            int id=BuddyId(v.Buddy);
            model.Preview=v;
            foreach(bool reduced in new[]{false,true}){
                model.CardReduced=reduced;
                model.Draw(g,id,Pose(id,1,.18,-.33),.18);
                var before=model.WaterSample();
                model.Draw(g,id,Pose(id,1,2.14,-.33),2.14);
                var after=model.WaterSample();
                int changed=0;
                for(int i=0;i<before.Length;i++)if(before[i]!=after[i])changed++;
                if(reduced)Check(changed==0,"reduced tide shimmer");
                else{moving=changed;Check(changed>8,"missing tide shimmer");}
            }
        }
        Console.WriteLine("Coat 32 changed "+moving+" of 256 fixed surface samples, zero with reduced motion");
    }
    static void RestoreAndMotion(){
        using(var b=new Bitmap(340,340))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(2)){
            PenKit.Quality(g);g.TranslateTransform(170,220);
            int restored=0;
            for(int id=0;id<Cat.CoatCount;id++){
                if(!CardSkins.Supports(2,id))continue;
                var v=PetLook.Original(id);
                v[0]=unchecked((int)0xffb28f74);v[1]=unchecked((int)0xffe7d5be);
                v[3]=unchecked((int)0xff55b2ac);
                CardWear.Apply(ref v,true,6);CardWear.Apply(ref v,false,2);
                var pose=Pose(id,0,.35,-.23);
                model.Preview=v;
                model.Draw(g,id,pose,.35);
                int[] reference=model.SkinSnapshot();
                string old=v.Pack();
                for(int n=1;n<=CardSkins.Count;n++){
                    if(!CardSkins.Supports(n,id))continue;
                    v.CardCoat=(byte)n;model.Preview=v;model.Draw(g,id,pose,.35);
                    Check(model.CompareSkin(reference,false)>128,"invisible coat "+n+" on "+id);
                    v.CardCoat=0;model.Preview=v;model.Draw(g,id,pose,.35);
                    Check(model.CompareSkin(reference,false)==0 && model.Preview.Value.Pack()==old,
                        "failed to restore "+id+" after "+n);
                    restored++;
                }
            }
            Console.WriteLine("Restored the previous outfit and exact surface after "+restored+" swaps");
            foreach(int n in new[]{1,13,14,21,22,23,24,25,26}){
                var pose=Pose(0,1,.35,-.48);
                model.Preview=new PetLook{CardCoat=(byte)n};
                model.CardReduced=false;
                model.Draw(g,0,pose,.17);int[] before=model.SkinSnapshot();
                model.Draw(g,0,pose,2.31);
                int changed=model.CompareSkin(before,true);
                Check(changed>=8,"missing moving detail "+n);
                model.CardReduced=true;
                model.Draw(g,0,pose,.17);before=model.SkinSnapshot();
                model.Draw(g,0,pose,2.31);
                Check(model.CompareSkin(before,true)==0,"reduced motion "+n);
                Console.WriteLine("Coat "+n+" changed "+changed+" visible samples, zero with reduced motion");
            }
        }
    }
    static void Sweep(){
        int models=0,looks=0,frames=0;
        int compatible=0;
        var names=new HashSet<string>();
        var catalog=CardSeries.Extras().FindAll(e=>e.Kind==RewardKind.Coat&&e.Style<100);
        Check(catalog.Count==CardSkins.Count,"mismatched number of coat rewards");
        for(int n=1;n<=CardSkins.Count;n++){
            Check(names.Add(CardSkins.Name(n)),"duplicate name");
            Check(CardSkins.Description(n).Length>7 && CardSkins.Tier(n)>0 && CardSkins.Tier(n)<=5,"bad tier or text");
            var entry=catalog.Find(e=>e.Style==n);
            Check(entry!=null&&entry.Title==CardSkins.Name(n)&&entry.Edition==Rewards.Rank(RewardKind.Coat,n)&&entry.Edition>=CardSkins.Tier(n),"missing coat card "+n);
            var sample=entry.Sample();
            PetLook preview;
            Check(sample.Resolve(out preview)&&preview.CardCoat==n&&CardSkins.Supports(n,sample.Id,preview.Buddy),"wrong sample "+n);
        }
        var clock=Stopwatch.StartNew();
        using(var b=new Bitmap(212,200))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(1)){
            for(int id=0;id<Cat.CoatCount;id++){
                bool eligible=false;
                for(int n=1;n<=CardSkins.Count;n++){
                    var look=PetLook.Original(id);
                    look.CardCoat=(byte)n;
                    var temp=look;
                    CardSkins.Apply(id,ref temp);
                    if(!CardSkins.Supports(n,id)){
                        Check(temp.CardCoat==0,"unsupported coat remained");
                        continue;
                    }
                    if(n==1){Check(id==0,"black cat exclusive");compatible++;}
                    eligible=true;
                    Check(temp[0]!=0 && temp[1]!=0 && temp[2]!=0 && temp[3]!=0,"palette");
                    PetLook round;
                    Check(PetLook.Read(id,look.Pack(),out round) && round.Equals(look),"round-trip");
                    temp=round;temp.Myth=1;
                    CardSkins.Apply(id,ref temp);
                    Check(temp.CardCoat==0,"myth should preserve original pigments");
                    temp=round;temp.Buddy=1;
                    CardSkins.Apply(id,ref temp);
                    Check((temp.CardCoat!=0)==CardSkins.Supports(n,id,1),"unexpected buddy coat");
                    for(int step=0;step<4;step++){
                        double angle=step==0?-.13:step==1?2.9:step==2?-1.21:.32;
                        Draw(model,g,id,n,step,angle,.25+.15*step,105,139,1);
                        frames++;
                    }
                    looks++;
                }
                if(eligible)models++;
            }
        }
        Check(compatible==1 && models>=40,"unexpected roster");
        Console.WriteLine("Skin sweep: "+models+" models, "+looks+" valid pairings, "+frames+" frames in "+clock.ElapsedMilliseconds+" ms");
    }
    [STAThread] static int Main(string[] args){
        try{
            string root=AppDomain.CurrentDomain.BaseDirectory;
            dest=args.Length>0?args[0]:Path.Combine(root,"skins");
            Directory.CreateDirectory(dest);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            if(Array.IndexOf(args,"--buddies")>=0){BuddyCoverage();return 0;}
            Swatches();
            if(Array.IndexOf(args,"--patterns")>=0)return 0;
            string folder=Path.Combine(root,"skin-preview-"+Guid.NewGuid().ToString("N"));
            Outfits.Load(folder);
            using(var cards=new CardRoom(new CardBook(folder,new Random(342)),true,0))cards.SkinSamples(dest);
            NaturalSheet(0,"coats-27-30");NaturalSheet(6,"coats-home");
            NaturalSheet(12,"coats-water");
            if(Array.IndexOf(args,"--nature")>=0)return 0;
            Sheet(1,"coats-01-07.png");Sheet(8,"coats-08-14.png");
            Sheet(15,"coats-15-20.png");Sheet(21,"coats-21-26.png");
            Showcase("coats-all",false);Showcase("coats-worn",true);
            if(Array.IndexOf(args,"--all")>=0){Sweep();RestoreAndMotion();BuddyCoverage();WaterMotion();}
            return 0;
        }catch(Exception error){Console.Error.WriteLine(error);return 1;}
    }
}
#endif
