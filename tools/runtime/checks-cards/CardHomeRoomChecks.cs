#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using Pocket;

internal sealed partial class CardRoom
{
    // Drive the wardrobe's real presentation path. Test neither shows a
    // window nor loads a desktop outfit from the user's library.
    internal unsafe int HomeFrame(Graphics g,RectangleF box,int id,PetLook look,double angle,double t,bool reset){
        if(reset)ResetFrame();
        entered=0;now=t;mx=315+(float)(266*Math.Sin(1.41*t));
        MovingPet(g,id,look,box,angle,RewardKind.Head,false);
        int spill=0;
        var data=live.LockBits(new Rectangle(0,0,live.Width,live.Height),ImageLockMode.ReadOnly,live.PixelFormat);
        try{
            for(int y=0;y<data.Height;y++){
                byte* row=(byte*)data.Scan0+y*data.Stride+3;
                bool outside=y<crop.Top||y>=crop.Bottom;
                for(int x=0;x<data.Width;x++){
                    if(!outside&&x>=crop.Left&&x<crop.Right){x=crop.Right-1;continue;}
                    if(row[x*4]>104)spill++;
                }
            }
        }finally{live.UnlockBits(data);}
        return spill;
    }
}

internal sealed partial class Cat
{
    internal void HomeInterval(ref double left,ref double right,V[] feet){
        left=(double)xMin/samples-X0;right=(double)xMax/samples-X0;
        for(int i=0;i<4;i++)feet[i]=body.Inverse(paws[i]-center);
    }
}

internal static class CardHomeRoomChecks
{
    static string dest;
    static readonly double[] angles={-.32,-1.36,-2.93,0};
    sealed class Subject
    {
        internal int id,n;
        internal string label;
        internal PetLook look;
        internal bool dogcat;
    }
    static List<Subject> Roster(){
        var all=new List<Subject>();
        for(int n=1;n<=CardHome.Count;n++){
            int id=CardHome.BaseId(n);
            all.Add(new Subject{id=id,n=n,label=CardHome.Name(n),look=CardHome.Look(n),dogcat=id==18||id==0||n==31});
        }
        for(int id=0;id<Cat.CoatCount;id++){
            var a=AnimalBook.Get(id);
            if(id==Cat.RedPanda||a!=null&&a.Kind!="shiba")continue;
            all.Add(new Subject{id=id,n=0,label=Locale.Get(0).Coats[id],look=PetLook.Original(id),dogcat=true});
        }
        return all;
    }
    static Color Ink(int c){return Color.FromArgb(c|unchecked((int)0xff000000));}
    static PetLook Dress(Subject pet,int index){
        var v=pet.look;
        int hat=1+(index+10)%CardWear.HeadCount,neck=1+(index*5+8)%CardWear.NeckCount;
        Rewards.Wear(ref v,RewardKind.Head,hat);
        Rewards.Wear(ref v,RewardKind.Neck,neck);
        return v;
    }
    static Bitmap Views(CardRoom room,List<Subject> pets,int start,bool dressed,StreamWriter csv,ref int bad,ref int frames){
        const int w=198,h=191,l=139;
        int end=Math.Min(start+6,pets.Count);
        var b=new Bitmap(w*6+l,h*(end-start)+51);
        using(var g=Graphics.FromImage(b))
        using(var image=new Bitmap(267,267))
        using(var canvas=Graphics.FromImage(image))
        using(var pen=new SolidBrush(Ink(0x42364a)))
        using(var faint=new SolidBrush(Ink(dressed?0xecf4ff:0xffeedf)))
        using(var title=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(g);PenKit.Quality(canvas);g.Clear(Ink(0xfffcf8));
            string[] heading={"斜侧","侧面","背面","正面","招牌动作","试戴"};
            for(int j=0;j<6;j++)g.DrawString(heading[j],title,pen,l+j*w+w/2-25,16);
            for(int a=start;a<end;a++){
                int top=49+(a-start)*h;
                var pet=pets[a];
                if(a%2==0)g.FillRectangle(faint,0,top,b.Width,h);
                g.DrawString(pet.label,title,pen,8,top+h/2-10);
                for(int j=0;j<6;j++){
                    var look=dressed||j==5?Dress(pet,a+j):pet.look;
                    double yaw=j<4?angles[j]:-.32;
                    int steps=j<4?16:1;
                    for(int k=0;k<steps;k++){
                        double t=j==4?1.03:j==5?.22:k*.39;
                        canvas.Clear(Color.Transparent);
                        int spill=room.HomeFrame(canvas,new RectangleF(0,0,267,267),pet.id,look,yaw,t,k==0);
                        frames++;
                        if(spill>0){
                            bad++;csv.WriteLine("{0},{1},{2},{3},{4},{5},{6}",pet.n,pet.id,dressed,yaw,t,spill,look.CardHead);
                        }
                        if(k==0)g.DrawImage(image,new Rectangle(l+j*w+4,top+1,189,189));
                    }
                }
            }
        }
        return b;
    }
    static void Gallery(CardRoom room,List<Subject> pets){
        int bad=0,frames=0;
        using(var csv=new StreamWriter(Path.Combine(dest,"room-crops.csv"))){
            csv.WriteLine("pet,rig,dressed,yaw,time,outsidePixels,hat");
            for(int start=0;start<pets.Count;start+=6)foreach(bool wear in new[]{false,true}){
                using(var pic=Views(room,pets,start,wear,csv,ref bad,ref frames))
                    pic.Save(Path.Combine(dest,(wear?"dressed-":"room-")+(start+1).ToString("00")+".png"));
            }
        }
        Console.WriteLine("Wardrobe views: "+pets.Count+" pets, "+frames+" frames, "+bad+" spills beyond initial crop.");
        if(bad!=0)throw new InvalidOperationException("Cropped wardrobe poses. See room-crops.csv.");
    }

    static void Movement(List<Subject> pets){
        int frames=0,count=0;
        using(var cat=new Cat(1))
        using(var pic=new Bitmap(240,220))
        using(var g=Graphics.FromImage(pic))
        using(var csv=new StreamWriter(Path.Combine(dest,"gait.csv"),false,new System.Text.UTF8Encoding(true))){
            csv.WriteLine("name,pet,rig,state,delta,slide,contacts");
            g.TranslateTransform(120,159);
            foreach(var pet in pets){
                count++;
                var spec=AnimalBook.Get(pet.id);cat.Preview=pet.look;
                for(int mode=0;mode<3;mode++){
                    bool run=mode==2;
                    string action=mode==0?"idle":run?"run":"walk";
                    double distance=spec==null?(run?100:40):run?spec.Dash:spec.Step;
                    int steps=mode==0?196:80;
                    var previous=new V[4];var feet=new V[4];
                    double left=0,right=0,delta=0,skid=0;
                    int contacts=0;
                    for(int k=0;k<=steps;k++){
                        double t=mode==0?k/48.0:k/(80.0*(run?2.9:2.4)),phase=k/80.0;
                        var p=mode==0?Moves.Idle(t):Moves.Locomotion(run?1:0,phase,distance);
                        if(spec!=null){
                            if(mode>0)AnimalMotion.Travel(spec,ref p,phase,run?1:0,distance);
                            AnimalMotion.Expression(spec,ref p,action,t);
                        }
                        p.yaw=-1.12;
                        cat.CardState=action;cat.Draw(g,pet.id,p,t);
                        double x0=0,x1=0;cat.HomeInterval(ref x0,ref x1,feet);
                        if(k>0){
                            delta=Math.Max(delta,Math.Max(Math.Abs(x0-left),Math.Abs(x1-right)));
                            if(mode!=0)for(int i=0;i<4;i++){
                                if(feet[i].y>4.9||previous[i].y>4.9)continue;
                                double slip=Math.Abs(feet[i].z-previous[i].z+distance/80);
                                skid=Math.Max(skid,slip);contacts++;
                            }
                        }
                        left=x0;right=x1;
                        var old=previous;previous=feet;feet=old;
                        frames++;
                    }
                    csv.WriteLine("{0},{1},{2},{3},{4:F3},{5:F3},{6}",pet.label,pet.n,pet.id,action,delta,skid,contacts);
                    if(pet.n>0 && (delta>(mode==0?8:4)||skid>.18))
                        throw new InvalidOperationException(pet.label+" abrupt step or tail in "+action);
                }
            }
        }
        Console.WriteLine("Gait: "+count+" companions, "+frames+" sequential frames.");
    }
    static void Walking(List<Subject> pets){
        const int w=206,h=171;
        var group=pets.FindAll(p=>p.dogcat);
        using(var cat=new Cat(2))
        using(var font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var ink=new SolidBrush(Ink(0x3c344d)))
        using(var paper=new SolidBrush(Ink(0xe8eef9))){
            for(int first=0;first<group.Count;first+=6){
                int end=Math.Min(first+6,group.Count);
                using(var b=new Bitmap(w*6+126,(end-first)*h))
                using(var g=Graphics.FromImage(b)){
                    PenKit.Quality(g);g.Clear(Ink(0xfffbf5));
                    for(int index=first;index<end;index++){
                        var pet=group[index];int y=(index-first)*h;
                        if(index%2==0)g.FillRectangle(paper,0,y,b.Width,h);
                        g.DrawString(pet.label,font,ink,8,y+72);
                        for(int j=0;j<6;j++){
                            double t=.26+.56*j;
                            CardTrailPreview.Walk(g,new RectangleF(126+w*j,y,w,h),cat,pet.id,pet.look,t,false);
                        }
                    }
                    b.Save(Path.Combine(dest,"walk-"+(first+1).ToString("00")+".png"));
                }
            }
            CardTrailPreview.Release(cat);
        }
    }
    // Include the actual 332 x 277 walk viewport. A pose may fit the
    // rotating portrait but still put a tail against the edge on a turn.
    static readonly int[] Tall={28,30,32,34};
    static PetLook TallOutfit(Subject pet,int hat){
        var v=pet.look;
        Rewards.Wear(ref v,RewardKind.Head,hat);
        Rewards.Wear(ref v,RewardKind.Neck,25+(hat+pet.n)%8);
        return v;
    }
    static void TallViews(CardRoom room,List<Subject> pets){
        int portraits=0,spills=0,walkEdges=0;
        const int w=187,h=188,l=142;
        using(var image=new Bitmap(267,267))
        using(var canvas=Graphics.FromImage(image))
        using(var pen=new SolidBrush(Ink(0x303e4a)))
        using(var faint=new SolidBrush(Ink(0xe1f3f1)))
        using(var title=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var csv=new StreamWriter(Path.Combine(dest,"tall-crops.csv"))){
            csv.WriteLine("pet,id,hat,neck,angle,time,overflow");
            PenKit.Quality(canvas);
            for(int start=0;start<pets.Count;start+=6){
                int end=Math.Min(start+6,pets.Count);
                using(var sheet=new Bitmap(l+w*6,52+h*(end-start)))
                using(var g=Graphics.FromImage(sheet)){
                    PenKit.Quality(g);g.Clear(Ink(0xfffcf7));
                    g.DrawString("穿戴预览",title,pen,16,16);
                    for(int j=0;j<6;j++){
                        string name=j<4?CardWear.Name(true,Tall[j]):j==4?"热气球侧面":"木马背面";
                        g.DrawString(name,title,pen,l+j*w+51,16);
                    }
                    for(int a=start;a<end;a++){
                        var pet=pets[a];int top=52+(a-start)*h;
                        if(a%2==0)g.FillRectangle(faint,0,top,sheet.Width,h);
                        g.DrawString(pet.label,title,pen,10,top+h/2-10);
                        for(int slot=0;slot<Tall.Length;slot++){
                            var look=TallOutfit(pet,Tall[slot]);
                            for(int view=0;view<angles.Length;view++)
                            for(int k=0;k<16;k++){
                                double time=.33*k;
                                canvas.Clear(Color.Transparent);
                                int spill=room.HomeFrame(canvas,new RectangleF(0,0,267,267),pet.id,look,angles[view],time,k==0);
                                portraits++;
                                if(spill>0){
                                    csv.WriteLine("{0},{1},{2},{3},{4},{5},{6}",pet.n,pet.id,Tall[slot],look.CardNeck,angles[view],time,spill);
                                    spills++;
                                }
                                int col=view==0?slot:view==1&&slot==2?4:view==2&&slot==3?5:-1;
                                if(k==3&&col>=0)g.DrawImage(image,new Rectangle(l+col*w,top,186,186));
                            }
                        }
                    }
                    sheet.Save(Path.Combine(dest,"tall-"+(start+1).ToString("00")+".png"),ImageFormat.Png);
                }
            }
        }
        Console.WriteLine("Tall hats: "+portraits+" portrait samples, "+spills+" crop overflows.");
        foreach(int hat in Tall)walkEdges+=Turns(pets,hat);
        if(spills+walkEdges!=0)throw new InvalidOperationException("See tall-crops.csv and walking-edges-*.csv");
    }
    static unsafe int Turns(List<Subject> pets,int hat=0){
        int frames=0,errors=0;
        var area=new Rectangle(0,0,332,277);
        using(var cat=new Cat(2))
        using(var image=new Bitmap(area.Width,area.Height,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(image))
        using(var log=new StreamWriter(Path.Combine(dest,hat==0?"walking-edges.csv":"walking-edges-"+hat+".csv"))){
            log.WriteLine("pet,id,hat,neck,time,edges");
            PenKit.Quality(g);
            for(int k=0;k<pets.Count;k++){
                var pet=pets[k];
                var look=hat==0?Dress(pet,k):TallOutfit(pet,hat);
                for(int j=0;j<120;j++){
                    double t=j/28.0;
                    g.Clear(Color.Transparent);
                    CardTrailPreview.Walk(g,area,cat,pet.id,look,t,false);
                    g.Flush();frames++;
                    var data=image.LockBits(area,ImageLockMode.ReadOnly,image.PixelFormat);
                    int sides=0;
                    try{
                        byte* top=(byte*)data.Scan0+3;
                        byte* bottom=top+(data.Height-1)*data.Stride;
                        for(int x=0;x<data.Width*4;x+=4){
                            if(top[x]>95)sides|=1;
                            if(bottom[x]>95)sides|=2;
                        }
                        for(int y=0;y<data.Height;y++,top+=data.Stride){
                            if(top[0]>95)sides|=4;
                            if(top[(data.Width-1)*4]>95)sides|=8;
                        }
                    }finally{image.UnlockBits(data);}
                    if(sides==0)continue;
                    log.WriteLine("{0},{1},{2},{3},{4:F3},{5}",pet.n,pet.id,look.CardHead,look.CardNeck,t,sides);
                    errors++;
                }
                CardTrailPreview.Release(cat);
            }
        }
        Console.WriteLine("Dressed turns: "+pets.Count+" pets, "+frames+" walking frames, "+errors+" edge hits.");
        if(errors>0&&hat==0)throw new InvalidOperationException("See walking-edges.csv");
        return errors;
    }
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();
            string root=AppDomain.CurrentDomain.BaseDirectory;
            dest=Path.GetFullPath(args.Length==0?Path.Combine(root,"room-checks"):args[0]);
            Directory.CreateDirectory(dest);
            PawCatalog.Publish(new CompanionLibrary(Path.Combine(root,"Companions")).Scan());
            var pets=Roster();
            if(Array.IndexOf(args,"--tall")>=0){
                string local=Path.Combine(dest,Guid.NewGuid().ToString("N"));
                Outfits.Load(local);CardCloset.Live=new CardCloset(local);
                using(var room=new CardRoom(new CardBook(local,new Random(117)),false,0,0,CardCloset.Live))
                    TallViews(room,pets.FindAll(p=>p.n>0));
                return 0;
            }
            if(Array.IndexOf(args,"--turns")>=0)Turns(pets);
            if(Array.IndexOf(args,"--motion")<0){
                string dir=Path.Combine(dest,Guid.NewGuid().ToString("N"));
                Outfits.Load(dir);CardCloset.Live=new CardCloset(dir);
                using(var room=new CardRoom(new CardBook(dir,new Random(241)),false,0,0,CardCloset.Live))Gallery(room,pets);
            }
            Walking(pets);
            Movement(pets);
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
        finally{CardWear.ReleasePreview();}
    }
}
#endif
