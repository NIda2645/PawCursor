#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

internal static class CardGestureChecks
{
    static int first=1;
    static readonly double[,] samples={
        {.196,.32,.47,.595,.681,.744},
        {.125,.235,.37,.548,.68,.765},
        {.166,.316,.474,.581,.684,.79},
        {.218,.333,.48,.57,.694,.782},
        {.21,.353,.437,.525,.669,.781},
        {.158,.264,.39,.471,.573,.77},
        {.19,.267,.363,.505,.643,.797},
        {.154,.302,.402,.51,.638,.818},
        {.155,.318,.431,.582,.689,.811},
        {.149,.211,.33,.474,.583,.712},
        {.208,.319,.416,.524,.651,.732},
        {.131,.244,.356,.51,.645,.775},
        {.22,.298,.388,.492,.621,.754},
        {.195,.275,.374,.485,.632,.743},
        {.181,.303,.399,.527,.641,.766},
        {.211,.385,.469,.622,.666,.782},
        {.225,.359,.489,.581,.674,.765},
        {.155,.25,.339,.454,.592,.737},
        {.15,.296,.417,.559,.655,.812},
        {.185,.284,.368,.558,.676,.755},
        {.217,.327,.464,.544,.66,.776},
        {.138,.238,.311,.454,.612,.751},
        {.192,.274,.407,.516,.623,.779},
        {.147,.261,.353,.507,.718,.851}};

    static Posture Rest(int id,bool sit,double t,double yaw)
    {
        var p=sit?Moves.Sit(t,false):Moves.Idle(t);
        var spec=AnimalBook.Get(id);
        if(spec!=null)AnimalMotion.Expression(spec,ref p,sit?"sit":"idle",t);
        p.yaw=yaw;
        return p;
    }

    static Bitmap Frame(Cat cat,int id,int v,double u,bool sit,double yaw,PetLook look)
    {
        var b=new Bitmap(392,356,PixelFormat.Format32bppPArgb);
        double age=u*CardGestures.Duration(v);
        var p=Rest(id,sit,age+.38,yaw);
        CardGestures.Pose(v,id,ref p,age);
        using(var g=Graphics.FromImage(b)){
            PenKit.Quality(g);
            g.TranslateTransform(196,278);g.ScaleTransform(2,2);
            look.CardTrick=(byte)v;
            cat.Preview=look;cat.CardSeconds=age;
            cat.Draw(g,id,p,age+.38);
        }
        return b;
    }

    static void Sheet(Cat cat,string dest,string name,int[] ids,bool sit,double yaw,int myth)
    {
        int cols=6,rows=0;
        for(int v=first;v<=CardGestures.Count;v++){
            int id=ids[(v-1)%ids.Length];
            if(CardGestures.Fits(v,id,myth==0?PetLook.Original(id):CardMyths.Look(myth)))rows++;
        }
        if(rows==0)return;
        const int w=196,h=171;
        using(var board=new Bitmap(cols*w,h*rows,PixelFormat.Format32bppPArgb))
        using(var g=Graphics.FromImage(board))
        using(var f=new Font("Microsoft YaHei UI",12,FontStyle.Bold,GraphicsUnit.Pixel)){
            PenKit.Quality(g);
            int row=0;
            for(int v=first;v<=CardGestures.Count;v++){
                int id=ids[(v-1)%ids.Length];
                var look=myth==0?PetLook.Original(id):CardMyths.Look(myth);
                if(!CardGestures.Fits(v,id,look))continue;
                for(int j=0;j<cols;j++){
                    int x=w*j,y=h*row;
                    using(var br=new SolidBrush(Color.FromArgb((row+j)%2==0?255:236,(row+j)%2==0?246:244,(row+j)%2==0?238:254)))
                        g.FillRectangle(br,x,y,w,h);
                    using(var b=Frame(cat,id,v,samples[v-1,j],sit,yaw,look)){
                        g.DrawImage(b,new Rectangle(x,y,w,h),new Rectangle(0,8,392,342),GraphicsUnit.Pixel);
                    }
                    if(j==0)g.DrawString(CardGestures.Name(v),f,Brushes.MidnightBlue,x+3,y+1);
                }
                row++;
            }
            board.Save(Path.Combine(dest,name+".png"),ImageFormat.Png);
        }
    }

    static void Check(bool test,string message){
        if(test)return;
        Console.Error.WriteLine(message);
        throw new InvalidOperationException(message);
    }

    static void CheckEdge(int[] pixels,int side,int id,int v)
    {
        int end=side*(side-1);
        for(int i=0;i<side;i++)
            if(((pixels[i]|pixels[end+i]|pixels[i*side]|pixels[(i+1)*side-1])&unchecked((int)0xff000000))!=0)
                throw new InvalidOperationException("edge contact id="+id+" trick="+v+" at "+i+" of "+side);
    }

    // Use the actual directional follower and scale at rest. Render through
    // the desktop DIB path, without windows, input hooks or user settings.
    static unsafe void Desktop(Cat cat,string dest)
    {
        int[] ids={10,12,18,20,16,25,26};
        int[] sample={0,3,2,2,1,3,1,5,3,3,5,3,3,2,4,2,4,5,3,3,2,4,5,2,3};
        int[] myths={0,0,0,1,5,3,6};
        const int w=176,h=142;
        using(var board=new Bitmap(w*ids.Length,h*(CardGestures.Count-first+1)))
        using(var g=Graphics.FromImage(board)){
            for(int j=0;j<ids.Length;j++){
                int id=ids[j];
                var role=Partner.New(Partner.Cat,id);role.Spot=Partner.Classic;
                float unit=role.ClassicScale;
                int side=(int)Math.Ceiling(216*unit);
                for(int v=first;v<=CardGestures.Count;v++){
                    var guide=DesktopGuide.ForDesktop();
                    var actor=new Kitten{CardEquipped=v};
                    var look=myths[j]==0?PetLook.Original(id):CardMyths.Look(myths[j]);
                    if(!CardGestures.Fits(v,id,look))continue;
                    look.CardTrick=(byte)v;
                    double age=CardGestures.Duration(v)*samples[v-1,sample[v]];
                    for(int i=0;i<480&&actor.CardSeconds<age;i++)
                        guide.Cat(actor,role,new RectangleF(0,0,1600,900),1,new FrameInput{
                            time=1+i/60.0,dt=1.0/60,x=785,y=484,unit=unit,demo="",reset=i==0});
                    Check(actor.CardSeconds>=age,"classic trigger "+v);
                    int x=w*j,y=h*(v-first);
                    g.FillRectangle((j+v)%2==0?Brushes.AliceBlue:Brushes.MidnightBlue,x,y,w,h);
                    int[] pixels=new int[side*side];
                    fixed(int* data=pixels)
                    using(var tile=new Bitmap(side,side,side*4,PixelFormat.Format32bppPArgb,(IntPtr)data)){
                        using(var t=Graphics.FromImage(tile)){
                            PenKit.Quality(t);
                            cat.Preview=look;cat.CardSeconds=actor.CardSeconds;
                            cat.DrawDirect((IntPtr)data,side,t,side*.5f,side*.7f,unit,id,actor.pose,age+1.3);
                        }
                        CheckEdge(pixels,side,id,v);
                        g.DrawImageUnscaled(tile,x+(w-side)/2,y+(int)(h*.75-side*.7));
                    }
                }
            }
            board.Save(Path.Combine(dest,"desktop.png"),ImageFormat.Png);
        }
    }

    static unsafe void PropEdges()
    {
        const int side=216;
        int[] pixels=new int[side*side];int frames=0;
        fixed(int* data=pixels)
        using(var tile=new Bitmap(side,side,side*4,PixelFormat.Format32bppPArgb,(IntPtr)data))
        using(var g=Graphics.FromImage(tile)){
            PenKit.Quality(g);g.TranslateTransform(side*.5f,side*.7f);
            foreach(int id in new[]{10,12,16,18,20,23,25,26,27,29,74,82,88})
            for(int v=1;v<=CardGestures.Count;v++){
                if(!CardGestures.Supports(v,id))continue;
                foreach(double yaw in new[]{-1.33,-.785,-.1,.785,1.33})
                for(int k=1;k<40;k++){
                    double t=CardGestures.Duration(v)*k/40;
                    var p=Rest(id,true,t,yaw);
                    CardGestures.Pose(v,id,ref p,t);
                    g.Clear(Color.Transparent);
                    CardGestures.Extras(g,v,id,t,p);
                    CheckEdge(pixels,side,id,v);frames++;
                }
            }
        }
        Console.WriteLine("{0} prop projections, no desktop edge contacts",frames);
    }

    static void StepRun(int id,int trick,int hz,int interrupt,bool quick,int spot=99)
    {
        var actor=new Kitten{CardEquipped=trick};
        var plain=new Kitten();
        var guide=DesktopGuide.ForDesktop();
        var role=Partner.New(Partner.Cat,id);role.Spot=spot;
        double dt=1.0/hz,begin=-1,finish=-1,max=0,end=-1,first=0;
        bool reacted=false,hit=false,slept=false;
        var last=new Posture();
        for(int i=0;i<hz*15;i++){
            double now=i*dt;
            if(interrupt!=0&&actor.CardSeconds>=(trick==12?.48:.412)*CardGestures.Duration(trick)&&end<0)end=now;
            var f=new FrameInput{time=1+now,dt=dt,animal=id,x=645,y=482,width=1600,height=900,
                unit=1.15,demo="",reset=i==0,fastRest=quick};
            if(end>=0){
                if(interrupt==1)f.x+=440;
                if(interrupt==2&&now==end)f.press=1;
                if(interrupt==3)f.menu=true;
                if(interrupt==4)f.reduced=true;
                if(interrupt==5)actor.CardEquipped=0;
                if(interrupt==6&&now==end)f.scroll=1;
                if(interrupt==7&&now==end)f.volume=1;
                if(interrupt==8)f.dragging=true;
                if(interrupt==9)f.busy=true;
                if(interrupt==10)f.grab=true;
            }
            if(spot==99){actor.Step(f);f.suppressIdle=true;plain.Step(f);}
            else {
                f.unit=spot==Partner.Classic?role.ClassicScale:role.CatScale;
                guide.Cat(actor,role,new RectangleF(0,0,1600,900),1,f);
            }
            if(actor.hit!=0){
                hit=true;
                if(spot==99&&interrupt==2){
                    Check(plain.hit==actor.hit,"interrupted tap missed original beat");
                    Check((plain.pose.fl-actor.pose.fl).Length<.1,"interrupted tap missed original contact");
                }
            }
            if(end>=0&&actor.state!="sit")reacted=true;
            if(actor.CardSeconds>=0 && begin<0)begin=now;
            if(actor.CardSeconds<0 && begin>=0 && finish<0)finish=now;
            if(finish>=0)Check(actor.CardSeconds<0,"second trick during the same rest");
            if(actor.state=="sleep")slept=true;
            if(begin>=0 && (finish<0||now<=finish+.16)){
                double d=Math.Max((actor.pose.head-last.head).Length,
                    Math.Max((actor.pose.fl-last.fl).Length,(actor.pose.fr-last.fr).Length));
                if(trick==20)d=Math.Max(d,Math.Max((actor.pose.bl-last.bl).Length,(actor.pose.br-last.br).Length));
                d=Math.Max(d,(actor.pose.offset-last.offset).Length);
                max=Math.Max(max,d);
                if(now==end)first=d;
            }
            last=actor.pose;
            if(interrupt!=0&&finish>=0&&now>finish+1.1)break;
        }
        string run=String.Format("rig {0} trick {1} {2}Hz quick={3} interrupt={4} spot={5}",
            id,trick,hz,quick,interrupt,spot);
        Check(begin>=0&&finish>begin,"no trick "+run);
        if(interrupt==0){
            Check(Math.Abs(finish-begin-CardGestures.Duration(trick))<dt+.0001,"partial trick "+run);
            Check(max<515*dt,"abrupt movement "+run+" "+max);
            Check(slept,"sleep blocked "+run);
        } else {
            Check(end==finish,"late cancellation "+run);
            Check(first<360*dt,"instant return "+run+" "+first);
            if(interrupt==1 || interrupt==2 || interrupt==6 || interrupt==7 || interrupt==10)
                Check(reacted,"ignored input "+run);
            if(interrupt==2)Check(hit,"missing tap "+run);
        }
    }
    static void Suppressed()
    {
        for(int mode=0;mode<7;mode++){
            var actor=new Kitten{CardEquipped=mode==0?0:3};
            for(int i=0;i<720;i++){
                var frame=new FrameInput{time=1+i/60.0,dt=1.0/60,x=645,y=482,width=1600,height=900,
                    unit=1.15,demo="",reset=i==0,animal=mode==1?27:10,menu=mode==2,reduced=mode==3,
                    dragging=mode==4,precision=mode==5,suppressIdle=mode==6};
                actor.Step(frame);
                Check(actor.CardSeconds<0,"started during suppression "+mode);
            }
        }
    }

    static void StepChecks()
    {
        foreach(int hz in new[]{24,30,60,144}){
            StepRun(12,10,hz,0,false);
            StepRun(18,3,hz,0,true);
            StepRun(12,10,hz,0,false,Partner.Classic);
            StepRun(12,10,hz,0,false,Partner.Smart);
            StepRun(10,12,hz,0,false,Partner.Classic);
            StepRun(10,12,hz,1,false);
        }
        StepRun(10,3,60,0,false,Partner.Playful);
        StepRun(10,3,60,0,false,0);
        for(int i=1;i<=10;i++){
            StepRun(10,3,60,i,false);
            StepRun(10,12,60,i,false);
        }
        StepRun(10,3,60,2,false,Partner.Classic);
        StepRun(10,3,60,2,false,Partner.Smart);
        for(int v=1;v<=CardGestures.Count;v++){
            StepRun(v==20?23:10,v,60,0,false,Partner.Classic);
            StepRun(v==20?80:12,v,60,0,false,Partner.Smart);
            if(v>18){
                StepRun(v==20?23:10,v,60,1,false);
                StepRun(v==20?80:12,v,60,2,false);
            }
        }
        Suppressed();
        Console.WriteLine("Desktop and Studio trigger, interruption, contact and sleep checks passed");
    }
    static void SeaSet(Cat cat,string dest)
    {
        int passed=0;
        const int w=196,h=171;
        foreach(bool original in new[]{true,false}){
            using(var board=new Bitmap(6*w,h*6,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(board)){
                int row=0;
                PenKit.Quality(g);g.Clear(Color.AliceBlue);
                int n=original?PawCatalog.BuiltInCount:1;
                for(;n<(original?Cat.CoatCount:CardTide.Count+1);n++){
                    int id=original?n:CardTide.BaseId(n);
                    if(original&&!Grove.Swimmer(AnimalBook.Get(id).Guest))continue;
                    var v=original?PetLook.Original(id):CardTide.Look(n);
                    if(original||CardTide.Swims(n)||n<=CardTide.Puffin)
                        for(int k=19;k<=21;k++)
                            Check(CardGestures.Fits(k,id,v),"water incompatibility "+n+" / "+k);
                    if(!CardGestures.Fits(20,id,v))continue;
                    if(original)for(int trick=19;trick<=21;trick++){
                        StepRun(id,trick,60,0,false,Partner.Classic);
                        StepRun(id,trick,60,0,false,Partner.Smart);
                    }
                    passed++;
                    if(!original&&n!=CardTide.Manta&&n!=CardTide.Humpback&&n!=CardTide.Dragonfly&&
                        n!=CardTide.Flamingo&&n!=CardTide.Glaucus&&n!=CardTide.Angler)continue;
                    foreach(int action in new[]{19,20,21}){
                        for(int j=0;j<2;j++){
                            int x=((action-19)*2+j)*w,y=row*h;
                            if(((row+j)%2)==1)g.FillRectangle(Brushes.OldLace,x,y,w,h);
                            double sample=action==19?(j==0?.169:.58):action==20?(j==0?.284:.633):j==0?.322:.666;
                            using(var frame=Frame(cat,id,action,sample,true,-.49,v))
                                g.DrawImage(frame,new Rectangle(x,y,w,h),new Rectangle(0,8,392,342),GraphicsUnit.Pixel);
                        }
                    }
                    row++;
                }
                Check(row==6,"sea rows "+row);
                board.Save(Path.Combine(dest,original?"swimmers.png":"tide.png"),ImageFormat.Png);
            }
        }
        Console.WriteLine("{0} actual aquatic / aerial rigs",passed);
    }
    // Keep the most obstructed moment for each actor, including the two
    // profile views. It makes a floating accessory easier to check by eye.
    static void Towers(Cat cat,string dest)
    {
        int frames=0;
        const int w=196,h=178;
        var acts=new[]{8,9,18,19,20,21,24};
        var pawIds=new[]{10,12,18,25,101,129};
        var skyIds=new[]{23,234,213,226,302,310};
        using(var report=new StreamWriter(Path.Combine(dest,"caps.csv")))
        using(var layer=new Bitmap(420,396,PixelFormat.Format32bppPArgb)){
            report.WriteLine("hat,actor,action,worst,phase,yaw");
            foreach(int head in new[]{28,30,32,34})
            using(var board=new Bitmap(w*6,h*acts.Length,PixelFormat.Format32bppPArgb))
            using(var g=Graphics.FromImage(board))
            using(var f=new Font("Microsoft YaHei UI",12,FontStyle.Bold,GraphicsUnit.Pixel)){
                PenKit.Quality(g);g.Clear(Color.AliceBlue);
                for(int row=0;row<acts.Length;row++){
                    int action=acts[row];
                    for(int col=0;col<6;col++){
                        int x=col*w,y=row*h;
                        int n=action>=19&&action<=21?skyIds[col]:pawIds[col];
                        int id=n>=300?CardTide.BaseId(n-300):n>=200?CardMyths.BaseId(n-200):
                            n>=100?CardHome.BaseId(n-100):n;
                        var v=n>=300?CardTide.Look(n-300):n>=200?CardMyths.Look(n-200):
                            n>=100?CardHome.Look(n-100):PetLook.Original(n);
                        Check(CardGestures.Fits(action,id,v),"tower pair "+n+" "+action);
                        v.CardHead=(byte)head;v.CardNeck=(byte)(25+(n+row)%8);
                        int worst=-1;
                        double yaw=0,phase=0;
                        foreach(double angle in new[]{-.31,-1.18,.94})
                        for(int k=0;k<18;k++){
                            double u=.154+k*.041;
                            using(var picture=Frame(cat,id,action,u,true,angle,v)){
                                int loss=cat.TestPropOverlap(layer,id,action);
                                frames++;
                                if(loss<worst||loss==worst&&Math.Abs(u-.477)>=Math.Abs(phase-.477))continue;
                                worst=loss;phase=u;yaw=angle;
                                g.FillRectangle((row+col)%2==0?Brushes.OldLace:Brushes.AliceBlue,x,y,w,h);
                                g.DrawImage(picture,new Rectangle(x,y,w,h),0,0,392,356,GraphicsUnit.Pixel);
                            }
                        }
                        report.WriteLine("{0},{1},{2},{3},{4},{5}",head,n,action,worst,phase,yaw);
                    }
                    g.DrawString(CardGestures.Name(action),f,Brushes.MidnightBlue,3,row*h+1);
                }
                board.Save(Path.Combine(dest,"caps-"+head+".png"),ImageFormat.Png);
            }
        }
        Console.WriteLine("{0} hat/prop contact samples",frames);
    }
    static void Verify()
    {
        int pairs=0,frames=0;
        double maxMove=0;
        for(int id=0;id<Cat.CoatCount;id++)
        for(int v=1;v<=CardGestures.Count;v++){
            Posture initial=Rest(id,true,.38,.24),p=initial;
            double length=CardGestures.Duration(v);
            Check(length>0&&CardGestures.Tier(v)>=1&&CardGestures.Tier(v)<=5,"catalog");
            CardGestures.Pose(v,id,ref p,0);Check(p.Equals(initial),"start "+id);
            CardGestures.Pose(v,id,ref p,length);Check(p.Equals(initial),"end "+id);
            if(!CardGestures.Supports(v,id)){
                CardGestures.Pose(v,id,ref p,length*.45);Check(p.Equals(initial),"unsupported "+id);
                continue;
            }
            pairs++;
            for(int i=0;i<2;i++){
                initial=Rest(id,i==0,.38,-.24);
                Posture prev=initial;
                int n=(int)Math.Ceiling(60*length);
                for(int k=1;k<=n;k++){
                    double t=length*k/n;
                    p=initial;CardGestures.Pose(v,id,ref p,t);
                    double move=Math.Max((p.head-prev.head).Length,Math.Max((p.fl-prev.fl).Length,(p.fr-prev.fr).Length));
                    maxMove=Math.Max(move,maxMove);
                    Check(move<15 && p.fl.y>=-1e-6 && p.fr.y>=-1e-6,"discontinuity "+id+" "+v+" "+k+" "+move);
                    Check((v==20||p.bl.Equals(initial.bl)&&p.br.Equals(initial.br))&&p.yaw==initial.yaw,"anchors "+id);
                    prev=p;frames++;
                }
            }
        }
        Console.WriteLine("{0} supported pairs, {1} posture samples, max movement {2:f2}",pairs,frames,maxMove);
    }

    static int Main(string[] args)
    {
        string dest=Path.GetFullPath(args[0]);Directory.CreateDirectory(dest);
        var basePath=AppDomain.CurrentDomain.BaseDirectory;
        PawCatalog.Publish(new CompanionLibrary(Path.Combine(basePath,"Companions")).Scan());
        if(args.Length>1&&args[1]=="--towers"){
            using(var cat=new Cat(2))Towers(cat,dest);
            return 0;
        }
        if(args.Length>1&&args[1]=="--motion"){StepChecks();return 0;}
        if(args.Length>1&&args[1]=="--new")first=11;
        if(args.Length>1&&args[1]=="--currents")first=19;
        if(first==19)using(var cat=new Cat(2)){
            Sheet(cat,dest,"currents",new[]{10,23,12,18,25,10},true,-.23,0);
            Sheet(cat,dest,"side",new[]{18,81,25,20,12,18},true,-1.13,0);
            Sheet(cat,dest,"moon",new[]{CardMyths.BaseId(CardMyths.Merling)},true,-.3,CardMyths.Merling);
            Sheet(cat,dest,"wing",new[]{CardMyths.BaseId(CardMyths.Phoenix)},true,-.5,CardMyths.Phoenix);
            SeaSet(cat,dest);
            if(args.Length>2&&args[2]=="--images")return 0;
        }
        Verify();StepChecks();PropEdges();
        using(var cat=new Cat(2)){
            Desktop(cat,dest);
            Sheet(cat,dest,"actions",new[]{10},true,-.20,0);
            Sheet(cat,dest,"animals",new[]{20,12,18,16,29,25,6,12,18,13},false,.41,0);
            Sheet(cat,dest,"phoenix",new[]{27},true,-.38,4);
            if(args.Length>1){
                Sheet(cat,dest,"dragon",new[]{26},true,-.35,6);
                Sheet(cat,dest,"profile",new[]{12},false,-1.25,0);
                Sheet(cat,dest,"left",new[]{18},true,.86,0);
            }
        }
        Console.WriteLine("Gesture checks passed");
        return 0;
    }
}

internal sealed partial class Cat
{
    internal unsafe int TestPropOverlap(Bitmap layer,int id,int action)
    {
        using(var g=Graphics.FromImage(layer)){
            g.Clear(Color.Transparent);PenKit.Quality(g);
            g.TranslateTransform(X0*samples,Y0*samples);g.ScaleTransform(samples,samples);
            GestureProps(g,action,id,CardSeconds);
        }
        int total=0,covered=0;
        var data=layer.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,layer.PixelFormat);
        try{
            for(int y=yMin;y<=yMax;y++){
                uint* row=(uint*)((byte*)data.Scan0+y*data.Stride);
                for(int x=xMin;x<=xMax;x++){
                    int part=parts[y*w+x];
                    if(part<HBase||part>HGlow)continue;
                    total++;
                    if((row[x]>>24)>=170)covered++;
                }
            }
        }finally{layer.UnlockBits(data);}
        return total==0?0:1000*covered/total;
    }
}
#endif
