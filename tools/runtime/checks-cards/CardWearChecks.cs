#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

internal sealed partial class Cat
{
    internal void WearCoverage(out int hat,out int neck,out bool edge,out double hy,out double ny){
        hy=ny=200;
        hat=neck=0;edge=false;
        int margin=radius+1;
        for(int y=yMin;y<=yMax;y++){
            for(int x=xMin,i=y*w+x;x<=xMax;x++,i++){
                int id=parts[i];
                bool top=id>=HBase && id<=HGlow || id>=HatCloth && id<=HatLight || id==HatDark;
                if(top)hat++;
                else if(id>=NBase && id<=NGlow || id>=Cloth && id<=Charm || id==NeckDark)neck++;
                else continue;
                double floor=new V((x+.5)/samples-X0,(y+.5)/samples-Y0,depth[i]).Dot(Axes.Camera.up)-p.offset.y;
                if(top)hy=Math.Min(hy,floor);else ny=Math.Min(ny,floor);
                if(x<=margin || x>=w-margin-1 || y<=margin || y>=h-margin-1)edge=true;
            }
        }
    }
}

internal static class CardWearChecks
{
    static string dest;
    static Color Ink(int rgb){return Color.FromArgb(rgb|unchecked((int)0xff000000));}
    static void Check(bool good,string message){
        if(!good)throw new InvalidOperationException(message);
    }
    static string Stamp(bool head,int no,double time,bool still){
        using(var bitmap=new Bitmap(132,132,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(bitmap))
        using(var stream=new MemoryStream()){
            PenKit.Quality(g);
            CardWear.Preview(g,new RectangleF(0,0,132,132),head,no,time,still);
            bitmap.Save(stream,ImageFormat.Png);
            Check(stream.Length>440,"empty preview "+head+no);
            return Convert.ToBase64String(stream.ToArray());
        }
    }
    static void Borders(){
        using(var bitmap=new Bitmap(192,192,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(bitmap)){
            PenKit.Quality(g);
            for(int k=0;k<2;k++){
                bool head=k==0;
                int count=head?CardWear.HeadCount:CardWear.NeckCount;
                for(int n=1;n<=count+4;n++){
                    int value=n<=count?n:n-count+100;
                    for(int frame=0;frame<10;frame++){
                        g.Clear(Color.Transparent);
                        CardWear.Preview(g,new RectangleF(16,16,160,160),head,value,.47*frame,frame==0);
                        for(int i=0;i<bitmap.Width;i++)
                            if(bitmap.GetPixel(15,i).A>=128 || bitmap.GetPixel(176,i).A>=128 ||
                                bitmap.GetPixel(i,15).A>=128 || bitmap.GetPixel(i,176).A>=128)
                                throw new InvalidOperationException("preview overflow "+(head?"head":"neck")+value+" frame "+frame);
                    }
                }
            }
        }
        Console.WriteLine("Verified preview bounds for each item across ten frames");
    }
    static void Metadata(){
        var images=new HashSet<string>();
        var names=new HashSet<string>();
        for(int k=0;k<2;k++){
            bool head=k==0;
            var slot=head?RewardKind.Head:RewardKind.Neck;
            Check(!CardWear.Supports(head,1,-1)&&!CardWear.Supports(head,1,Cat.CoatCount)&&
                !CardWear.Supports(head,100,0)&&!CardWear.Supports(head,105,0),"invalid equipment accepted");
            for(int n=101;n<=104;n++){
                string name=Rewards.Label(slot,n),art=Stamp(head,n,0,true);
                Check(names.Add(name) && images.Add(art),name+" duplicate classic artwork");
                Check(art==Stamp(head,n,5.28,true),name+" reduced motion");
                var look=PetLook.Original(0);
                Rewards.Wear(ref look,slot,1);
                Rewards.Wear(ref look,slot,n);
                Check(Rewards.Wearing(look,slot)==n && (head?look.CardHead:look.CardNeck)==0,name+" classic slot");
            }
            for(int n=1;n<=(head?CardWear.HeadCount:CardWear.NeckCount);n++){
                string name=CardWear.Name(head,n);
                Check(names.Add(name) && CardWear.Description(head,n).Length>5,name+" metadata");
                Check(CardWear.Tier(head,n)>0 && CardWear.Tier(head,n)<=5,name+" rank");
                var look=new PetLook{Hat=HatType.Beret,Collar=CollarType.Scarf};
                CardWear.Apply(ref look,head,n);
                Check(head?look.Hat==0 && look.Collar==CollarType.Scarf:look.Hat==HatType.Beret && look.Collar==0,name+" slot");
                PetLook same;
                Check(PetLook.Read(0,look.Pack(),out same) && same.Equals(look),name+" round trip");
                CardWear.Apply(ref look,head,0);
                Check(look.CardHead==0 && look.CardNeck==0,name+" clear");
                string first=Stamp(head,n,0,true);
                Check(images.Add(first),name+" duplicate artwork");
                Check(first==Stamp(head,n,2.91,true),name+" reduced motion");
                if(CardWear.Tier(head,n)>=3)
                    Check(Stamp(head,n,0,false)!=Stamp(head,n,1.54,false),name+" animation");
            }
        }
        string before=Stamp(true,1,.5,true);
        CardWear.ReleasePreview();CardWear.ReleasePreview();
        Check(before==Stamp(true,1,.5,true),"recreating wardrobe preview after close");
        Console.WriteLine("Verified "+names.Count+" distinct previews, slots, storage, close/reopen and reduced motion");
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
    static void Draw(Cat model,Graphics g,int id,int head,int neck,float x,float y,float zoom,int pose,double angle,double time,PetLook? selected=null){
        var look=selected??PetLook.Original(id);
        Rewards.Wear(ref look,RewardKind.Head,head);Rewards.Wear(ref look,RewardKind.Neck,neck);
        model.Preview=look;
        var saved=g.Save();
        g.TranslateTransform(x,y);g.ScaleTransform(zoom,zoom);
        model.Draw(g,id,Pose(id,pose,time,angle),time);
        g.Restore(saved);
    }
    static void Classics(){
        int[] pets={Find("duck"),18,Find("Alpaca"),Find("Capybara"),20,Find("Seal"),13,Find("Hedgehog")};
        const int w=584,h=199;
        using(var b=new Bitmap(w*2,h*4+64))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(3))
        using(var title=new Font("Microsoft YaHei UI",20,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x3b324b)))
        using(var cool=new SolidBrush(Ink(0xe9f0ff))){
            PenKit.Quality(g);g.Clear(Ink(0xfaf9fc));
            g.DrawString("经典配饰  /  8 款",title,ink,22,14);
            for(int i=0;i<8;i++){
                int x=i%2*w,y=56+i/2*h,n=101+i/2;
                bool head=(i%2)==0;
                if(i/2%2==0)g.FillRectangle(cool,x,y,w,h);
                g.DrawLine(Pens.Gainsboro,w,y,w,y+h);
                g.DrawString(Rewards.Label(head?RewardKind.Head:RewardKind.Neck,n),title,ink,x+21,y+9);
                CardWear.Preview(g,new RectangleF(x+18,y+40,153,151),head,n,.43,true);
                Draw(model,g,0,head?n:0,head?0:n,x+269,y+164,1.67f,0,-.12,.43);
                Draw(model,g,pets[i],head?n:0,head?0:n,x+466,y+158,1.48f,1,-.91,.98);
            }
            b.Save(Path.Combine(dest,"wear-classics.png"),ImageFormat.Png);
        }
    }
    static void Sheet(bool top){
        int count=top?CardWear.HeadCount:CardWear.NeckCount;
        int[] pets={1,18,Cat.Cameo,0,23,12,4,9,21,2};
        int[] colors={0,0x724ca8,0xbd6a21,0xbb3951,0x2266ac,0x087674};
        int w=602,h=207;
        using(var b=new Bitmap(w*2,h*((count+1)/2)+78))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(3))
        using(var large=new Font("Microsoft YaHei UI",24,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var title=new Font("Microsoft YaHei UI",18,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x3b324b)))
        using(var muted=new SolidBrush(Ink(0xf0edf7))){
            PenKit.Quality(g);g.Clear(Ink(0xfaf9fc));
            g.DrawString((top?"头饰":"颈饰")+"  /  "+count+" 款",large,ink,24,18);
            for(int n=1;n<=count;n++){
                int x=(n-1)%2*w,y=72+(n-1)/2*h;
                if((n-1)/2%2==0)g.FillRectangle(muted,x,y,w,h);
                g.DrawLine(Pens.Gainsboro,w,y,w,y+h);
                using(var brush=new SolidBrush(Ink(colors[CardWear.Tier(top,n)])))
                    g.DrawString(n.ToString("00")+"  "+CardWear.Name(top,n),title,brush,x+24,y+14);
                CardWear.Preview(g,new RectangleF(x+18,y+44,153,151),top,n,.43,true);
                int a=top?n:0,c=top?0:n;
                Draw(model,g,0,a,c,x+274,y+170,1.63f,0,-.14,.43);
                Draw(model,g,pets[(n-1)%pets.Length],a,c,x+478,y+162,1.56f,1,-.93,.98);
            }
            b.Save(Path.Combine(dest,top?"wear-heads.png":"wear-necklaces.png"),ImageFormat.Png);
        }
    }
    static int Find(string code){
        int id;
        if(int.TryParse(code,out id))return id;
        for(id=0;id<Cat.CoatCount;id++){
            var pet=AnimalBook.Get(id);
            if(pet!=null && (pet.Kind==code || pet.Guest.ToString()==code))return id;
        }
        throw new Exception("Missing animal "+code);
    }
    static readonly double[] angles={-.12,-1.35,2.87,.74,-.42};
    static readonly int[] states={0,1,1,2,3};
    static readonly double[] times={.38,.78,1.14,.16,1.85};
    static void Motion(string file,string[] animals,int[] hats,int[] bands){
        const int w=186,h=148;
        using(var image=new Bitmap(w*5,h*animals.Length+39))
        using(var g=Graphics.FromImage(image))
        using(var model=new Cat(2))
        using(var textFont=new Font("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var blue=new SolidBrush(Ink(0x2d2945)))
        using(var pink=new SolidBrush(Ink(0xfff1ee))){
            PenKit.Quality(g);g.Clear(Ink(0xf7f5ff));
            string[] names={"坐姿","侧面","背面","奔跑","睡姿"};
            for(int i=0;i<5;i++)g.DrawString(names[i],textFont,blue,w*i+w/2-18,9);
            for(int j=0;j<animals.Length;j++){
                int id=Find(animals[j]);
                if(j%2==1)g.FillRectangle(pink,0,j*h+39,w*5,h);
                for(int i=0;i<5;i++)
                    Draw(model,g,id,hats[j],bands[j],w*i+w/2,j*h+39+111,1.14f,states[i],angles[i],times[i]);
            }
            image.Save(Path.Combine(dest,file+".png"),ImageFormat.Png);
        }
    }
    static List<CardSeries.Entry> Entries(){
        var entries=new List<CardSeries.Entry>();
        foreach(var set in CardSeries.Catalog())foreach(var e in set.Pool)
            if(e.Kind==RewardKind.Pet)entries.Add(e);
        foreach(var e in CardSeries.Extras())if(e.Kind==RewardKind.Myth||Rewards.NewFriend(e.Kind))entries.Add(e);
        return entries;
    }
    sealed class Example {
        internal CardSeries.Entry Pet;
        internal int Count,Item;
        internal bool Head;
    }
    // For each style, show the model where the least of it was visible
    // in portrait. Include a profile and the desktop-sized sprite.
    static void SmallExamples(Example[] samples){
        const int w=334,h=196;
        using(var b=new Bitmap(w*4,h*((samples.Length+3)/4)+47))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(2))
        using(var font=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x3b324b)))
        using(var cool=new SolidBrush(Ink(0xe9f0ff))){
            PenKit.Quality(g);g.Clear(Ink(0xfaf9fc));
            g.DrawString("各款正面可见面积最小的搭配",font,ink,17,12);
            for(int i=0;i<samples.Length;i++){
                var row=samples[i];
                int x=i%4*w,y=i/4*h+43,a=row.Head?row.Item:0,c=row.Head?0:row.Item;
                if((i%4+i/4)%2==0)g.FillRectangle(cool,x,y,w,h);
                PetLook selected;
                Check(row.Pet.Sample().Resolve(out selected),"missing "+row.Pet.Title);
                string label=Rewards.Label(row.Head?RewardKind.Head:RewardKind.Neck,row.Item);
                g.DrawString(label+"  /  "+row.Pet.Title,font,ink,x+17,y+9);
                Draw(model,g,row.Pet.Id,a,c,x+54,y+159,1f,0,-.12,.38,selected);
                Draw(model,g,row.Pet.Id,a,c,x+155,y+176,1.27f,0,-.12,.38,selected);
                Draw(model,g,row.Pet.Id,a,c,x+268,y+176,1.23f,1,-1.13,.78,selected);
            }
            b.Save(Path.Combine(dest,"wear-small.png"),ImageFormat.Png);
        }
    }
    static void Compatibility(){
        int combinations=0,missing=0,hidden=0,cropped=0;
        var ids=new HashSet<int>();
        var entries=Entries();
        var samples=new Example[CardWear.HeadCount+CardWear.NeckCount+8];
        using(var b=new Bitmap(212,200))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(1))
        using(var lines=new StreamWriter(Path.Combine(dest,"wear-compatibility.csv"),false,new System.Text.UTF8Encoding(true))){
            lines.WriteLine("id,animal,slot,item,name,portrait,left,right,back,cropped,allowed");
            var counts=new int[4];
            double[] profile={-.12,-1.35,1.35,2.87};
            foreach(var entry in entries){
                int id=entry.Id;
                ids.Add(id);
                PetLook selected;
                Check(entry.Sample().Resolve(out selected),"missing "+entry.Title);
                for(int k=0;k<2;k++){
                    bool top=k==0;
                    var kind=top?RewardKind.Head:RewardKind.Neck;
                    int max=Rewards.Count(kind);
                    for(int j=1;j<=max+4;j++){
                        int n=j<=max?j:100+j-max,total=0;
                        bool allowed=CardWear.Supports(top,n,id),clipped=false;
                        for(int i=0;i<counts.Length;i++){
                            Draw(model,g,id,top?n:0,top?0:n,105,139,1,i>0?1:0,profile[i],times[i],selected);
                            int hat,neck;bool edge;double hy,ny;
                            model.WearCoverage(out hat,out neck,out edge,out hy,out ny);
                            counts[i]=top?hat:neck;
                            total+=counts[i];
                            if(edge)clipped=true;
                            Check((top?neck:hat)==0,"wrong material for "+entry.Title+" "+kind+n);
                        }
                        combinations++;
                        if(allowed && counts[0]==0)hidden++;
                        if(allowed && clipped)cropped++;
                        if(allowed!=(total>0))missing++;
                        int index=(top?0:CardWear.HeadCount+4)+j-1;
                        if(allowed && (samples[index]==null||counts[0]<samples[index].Count))
                            samples[index]=new Example{Head=top,Item=n,Pet=entry,Count=counts[0]};
                        lines.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}",id,entry.Title,kind,n,
                            Rewards.Label(kind,n),counts[0],counts[1],counts[2],counts[3],clipped,allowed);
                    }
                }
            }
        }
        SmallExamples(samples);
        Console.WriteLine("Compatibility sweep: "+ids.Count+"/"+Cat.CoatCount+" ids, "+entries.Count+" appearances, "+
            combinations+" isolated combinations, "+cropped+" cropped, "+hidden+" missing in portrait, "+missing+" eligibility mismatches");
        Check(ids.Count==Cat.CoatCount && cropped==0 && missing==0 && hidden==0,"check wear-compatibility.csv");
    }
    static void Coverage(){
        int models=0,frames=0,clipped=0,hidden=0,low=0;
        var entries=Entries();
        using(var b=new Bitmap(212,200))
        using(var g=Graphics.FromImage(b))
        using(var model=new Cat(1))
        using(var lines=new StreamWriter(Path.Combine(dest,"wear-coverage.csv"),false,new System.Text.UTF8Encoding(true))){
            lines.WriteLine("id,model,name,head,neck,pose,head_pixels,neck_pixels,cropped,min_head_y,min_neck_y");
            foreach(var entry in entries){
                int id=entry.Id;
                PetLook selected;
                Check(entry.Sample().Resolve(out selected),"missing "+entry.Title);
                var spec=AnimalBook.Get(id);
                models++;
                string label=spec==null?"Cat":spec.Guest!=GroveKind.None?spec.Guest.ToString():spec.Kind;
                for(int n=0;n<CardWear.HeadCount;n++){
                    int c=n%CardWear.NeckCount+1;
                    for(int i=0;i<5;i++){
                        Draw(model,g,id,n+1,c,105,139,1,states[i],angles[i],times[i],selected);
                        int hat,neck;bool edge;double hy,ny;
                        model.WearCoverage(out hat,out neck,out edge,out hy,out ny);
                        frames++;
                        if(edge)clipped++;
                        if(i==0 && (hat<1 || neck<1))hidden++;
                        if(Math.Min(hy,ny)<-.05)low++;
                        lines.WriteLine("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9:F2},{10:F2}",
                            id,label,entry.Title,n+1,c,i,hat,neck,edge,hy,ny);
                    }
                }
            }
        }
        Console.WriteLine("Motion sweep: "+models+" card appearances, "+frames+" frames, "+clipped+" cropped, "+hidden+" missing in portrait, "+low+" below floor");
        Check(clipped==0 && hidden==0 && low==0,"check wear-coverage.csv");
    }
    [STAThread] static int Main(string[] args){
        try{
            string root=AppDomain.CurrentDomain.BaseDirectory;
            dest=args.Length>0?args[0]:Path.Combine(root,"wear");
            Directory.CreateDirectory(dest);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            Metadata();Borders();Classics();
            if(Array.IndexOf(args,"--audit")>=0){Compatibility();return 0;}
            Sheet(true);Sheet(false);
            Motion("wear-motion",new[]{"0","20","18","13","duck","Hedgehog","Alpaca","Seal"},
                new[]{8,2,6,10,1,4,7,5},new[]{6,1,2,8,3,4,7,5});
            Motion("wear-special",new[]{"Capybara","Deer","Peacock","Hermit","Chameleon","Mantis","Shark","Jellyfish"},
                new[]{9,3,1,4,5,7,8,10},new[]{2,8,7,5,6,1,3,4});
            Motion("wear-classic-motion",new[]{"Hermit","74","62","Seal","Shark","Mantis","123","Chameleon"},
                new[]{104,101,101,102,103,104,101,102},new[]{102,104,101,103,104,102,104,103});
            if(Array.IndexOf(args,"--all")>=0){Compatibility();Coverage();}
            return 0;
        }catch(Exception error){Console.Error.WriteLine(error);return 1;}
        finally{CardWear.ReleasePreview();}
    }
}
#endif
