#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Pocket;

internal sealed partial class CardRoom
{
    // The only record written by the camera is an explicit, local PNG.
    // Looking at a print has no effect on collection, wishes or outfits.
    Bitmap proof;
    Cat cameraLens;
    // Re-use only the managed scratch space while changing paper. A weak
    // rental never pins the large print buffers in the desktop process.
    [ThreadStatic] static WeakReference<Cat> lensScratch;
    static Cat BorrowLens(){
        Cat lens;
        if(lensScratch!=null&&lensScratch.TryGetTarget(out lens)){
            lensScratch.SetTarget(null);return lens;
        }
        return new Cat(6);
    }
    static readonly string[] paperNames={"暖阳","海湾","星夜","透明底"};
    int paper;
    bool choosingFile;
    double exposed;
    bool OnlyTrial {get{return selected==null&&!Ready;}}
    void OpenProof(){
        exposed=now;
        paper=selected!=null?(selected.Edition>=4?2:selected.Edition==0?1:0):
            draft.CardAura>0||draft.CardTrail>0?2:draft.Buddy>100&&CardTide.Swims(draft.Buddy-100)?1:0;
        Develop(paper);
        notice="";sounds.StopPreview();
    }
    void CloseProof(){
        if(proof!=null){proof.Dispose();proof=null;}
    }
    void Develop(int sheet){
        if(sheet<0||sheet>=paperNames.Length)return;
        if(sheet==3&&OnlyTrial)return;
        var image=PrintPhoto(sheet);
        CloseProof();proof=image;paper=sheet;
    }
    void PhotoCommand(string op){
        if(choosingFile)return;
        if(op=="back"){CloseProof();return;}
        if(op=="photoSave"){SaveProof();return;}
        if(op.Length==6&&op.StartsWith("photo",StringComparison.Ordinal))Develop(op[5]-'0');
    }
    string PhotoName(){
        string who=selected==null?target.Name:selected.Name;
        foreach(var c in Path.GetInvalidFileNameChars())who=who.Replace(c,'_');
        string code=selected==null?"穿搭":selected.Number.ToString("00000",CultureInfo.InvariantCulture);
        return "PawCursor-"+who+"-"+code+"-"+paperNames[paper]+".png";
    }
    void SaveProof(){
#if PAW_PORTABLE
        if(!choosingFile && proof!=null){
            choosingFile=true;PendingPhoto=PhotoName();
        }
    }
    internal string PendingPhoto {get;private set;}
    internal void SavePhotoAs(string path){
        PendingPhoto=null;
        try{
            if(string.IsNullOrEmpty(path)||proof==null)return;
            if(!Path.IsPathFullyQualified(path)||!string.Equals(Path.GetExtension(path),".png",StringComparison.OrdinalIgnoreCase)){
                Notify("请选择一个以 .png 结尾的图片文件名。");return;
            }
            WritePhoto(path,proof);CloseProof();Notify("图片已保存到电脑");Sound(CardCue.Star);
        }catch(Exception e) when(e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is System.Runtime.InteropServices.ExternalException){
            Notify("图片没有保存。可以选择另一个文件夹重试。");
        }finally{choosingFile=false;}
#else
        choosingFile=true;
        try{
            using(var dlg=new SaveFileDialog()){
                dlg.Filter="PNG 图片 (*.png)|*.png";dlg.DefaultExt="png";dlg.Title=selected==null?"保存穿搭照":"保存卡面";
                dlg.FileName=PhotoName();dlg.AddExtension=true;dlg.CheckPathExists=true;
                dlg.OverwritePrompt=true;dlg.RestoreDirectory=true;
                if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                if(!string.Equals(Path.GetExtension(dlg.FileName),".png",StringComparison.OrdinalIgnoreCase)){
                    MessageBox.Show(this,"请选择一个以 .png 结尾的图片文件名。","保存图片");return;
                }
                WritePhoto(dlg.FileName,proof);
            }
            CloseProof();Notify("图片已保存到电脑");Sound(CardCue.Star);
        }catch(Exception e){
            if(!(e is IOException||e is UnauthorizedAccessException||e is ArgumentException||
                e is System.Runtime.InteropServices.ExternalException))throw;
            MessageBox.Show(this,"图片没有保存。可以选择另一个文件夹重试，或先返回。","保存图片",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }finally{choosingFile=false;}
#endif
    }
    static void WritePhoto(string path,Bitmap image){
        string dir=Path.GetDirectoryName(path);
        string temp=Path.Combine(dir,Path.GetRandomFileName());
        using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            try{image.Save(stream,ImageFormat.Png);}
            catch{stream.Close();File.Delete(temp);throw;}
        }
        try{
            if(File.Exists(path))File.Replace(temp,path,null);
            else File.Move(temp,path);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    void PhotoView(Graphics g){
        float w=421,h=w*proof.Height/proof.Width;
        var view=R(116,360-h/2,w,h);
        Drop(g,view,8,2);
        if(paper==3){
            Fill(g,view,milk);
            for(int i=0;i<22;i++)for(int j=0;j<32;j++)if(((i+j)&1)==0){
                float x=20*i,y=20*j;
                if(x<w&&y<h)Fill(g,R(view.X+x,view.Y+y,Math.Min(w-x,20),Math.Min(h-y,20)),C(0xf3eee6));
            }
        }
        g.DrawImage(proof,view);
        Paw(g,635,137,27,accent,-16);
        Label(g,"PawCursor",R(658,115,228,45),21,ink,true,-1);
        Label(g,selected==null?"穿搭照":"收藏纪念卡",R(619,166,364,63),33,ink,true,-1);
        Label(g,selected==null?target.Name:selected.Name,R(621,235,349,37),18,soft,true,-1);
        for(int i=0;i<4;i++){
            var tile=R(619+87*i,300,78,79);
            bool locked=i==3&&OnlyTrial;
            if(i!=3){
                var clip=g.Save();
                using(var a=Round(tile,13))g.SetClip(a,CombineMode.Intersect);
                g.TranslateTransform(tile.X,tile.Y);
                g.ScaleTransform(tile.Width/300,tile.Height/363);
                Stationery(g,i);g.Restore(clip);
            }else{
                Fill(g,tile,milk,13);
                for(int k=0;k<6;k++)for(int j=0;j<6;j++)if((k+j)%2==0)
                    Fill(g,R(tile.X+6+k*11,tile.Y+6+j*11,11,11),C(0xe5e1db),1);
            }
            string op="photo"+i;
            Frame(g,tile,paper==i?accent:over==op?C(0xef9e6f):line,paper==i?3:1,13);
            Label(g,paperNames[i],R(tile.X,385,78,35),14,paper==i?accent:locked?C(0xbba99d):ink,paper==i);
            if(!locked)Zone(R(tile.X,295,78,127),op);
            else Fill(g,tile,A(milk,130),13);
        }
        Label(g,OnlyTrial?"试穿照带有试穿标记，收集后可存透明底。":
            paper==3?"仅保留主体，方格不会出现在图片里。":"用方向键切换背景，按 Esc 返回。",
            R(621,438,350,31),14,soft,false,-1);
        Label(g,"PNG  ·  "+proof.Width+" × "+proof.Height+"  ·  仅保存在本机",R(621,470,360,33),14,soft,false,-1);
        Button(g,R(619,539,218,55),"保存到电脑","photoSave",true,17);
        Button(g,R(848,539,109,55),"返回","back",false,16);
    }
    Bitmap PrintPhoto(int theme){
        var image=new Bitmap(1200,theme==3&&selected!=null?1680:1600,PixelFormat.Format32bppPArgb);
        double previous=now;now=exposed;
        try{
            using(var g=Graphics.FromImage(image)){
                cameraLens=BorrowLens();PenKit.Quality(g);
                g.Clear(Color.Transparent);
                g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                if(theme==3&&selected!=null){
                    g.TranslateTransform(4,5.6f);
                    g.ScaleTransform(1192f/240,1192f/240);
                    Front(g,selected,false);
                }else{
                    g.ScaleTransform(4,4);
                    if(theme!=3)Stationery(g,theme);
                    if(selected==null)OutfitPrint(g,theme);
                    else AlbumPrint(g,theme);
                }
            }
            return image;
        }catch{image.Dispose();throw;}
        finally{
            if(cameraLens!=null){
                cameraLens.ReleasePicture();
                if(lensScratch==null)lensScratch=new WeakReference<Cat>(null);
                lensScratch.SetTarget(cameraLens);cameraLens=null;
            }
            now=previous;
        }
    }
    void AlbumPrint(Graphics g,int theme){
        Color tone=theme==2?milk:theme==0?C(0x783d30):C(0x14485b);
        var saved=g.Save();
        g.TranslateTransform(30,25);Drop(g,R(1,1,238,334),17,3);Front(g,selected,false);
        g.Restore(saved);
        Paw(g,41,380,15,tone,-17);
        Label(g,"PawCursor",R(54,368,97,24),11,tone,true,-1);
        Label(g,selected.Found.ToString("yyyy  /  MM  /  dd",CultureInfo.InvariantCulture),R(149,369,114,22),10,tone,true,1);
    }
    void OutfitPrint(Graphics g,int theme){
        bool raw=theme==3;
        Color tone=theme==2?milk:theme==0?C(0x67301d):C(0x125271);
        if(!raw){
            Paw(g,31,29,17,tone,-15);Label(g,"PawCursor",R(44,17,92,24),12,tone,true,-1);
            string mark=OnlyTrial?"搭配室  /  试穿":"搭配室  /  留影";
            Label(g,mark,R(159,17,118,24),10,tone,true,1);
        }
        bool effects=draft.CardTrail!=0;
        var poseBox=raw?R(6,effects?34:56,288,288):effects?R(32,48,236,236):R(20,55,260,260);
        MovingPet(g,target.Id,draft,poseBox,DressingYaw(),Slot,true);
        if(effects)CardTracks.Preview(g,raw?R(15,315,270,65):R(30,270,240,58),draft.CardTrail,.81,true,target.Id,draft);
        if(raw)return;
        Label(g,target.Name,R(23,324,254,34),21,tone,true);
        string desc="";
        foreach(var item in Rewards.Slots){
            int n=Rewards.Wearing(draft,item);if(n==0)continue;
            string name=Rewards.Label(item,n);
            if(desc.Length+name.Length>21)break;
            desc+=(desc.Length>0?"  ·  ":"")+name;
        }
        if(desc.Length==0)desc="今天也在一起";
        Label(g,desc,R(25,360,250,25),11,tone,true);
    }
    static void Stationery(Graphics g,int theme){
        var page=R(-1,-1,302,402);
        if(theme==0){
            Shade(g,page,C(0xffe2ae),C(0xf49a7b),76,0);
            for(int ring=4;ring>0;ring--)Oval(g,A(milk,42),93,137,68+ring*25,68+ring*25);
            Oval(g,C(0xfff4cf),93,137,68,68);
            for(int j=0;j<21;j++){
                float x=9+j*191%295,y=10+j*71%310;
                if(j%3==1)Spark(g,x,y,4+j%4,A(milk,189));
                else Oval(g,A(milk,133),x,y,2.1f,2.1f);
            }
            for(int k=0;k<2;k++){
                float x=k==0?246:60,y=k==0?85:211;
                Oval(g,A(milk,149),x,y,51,7);
                Oval(g,A(milk,157),x-4,y-6,24,12);
                Oval(g,A(milk,125),x+20,y-5,13,9);
            }
            Oval(g,C(0xffce8a),53,373,239,126);
            Oval(g,C(0xffdfa6),269,413,251,149);
            Oval(g,C(0xffeecc),138,427,243,133);
            for(int k=0;k<16;k++){
                float x=k%2==0?k*1.47f:300-k*1.5f,y=301+(87*k+27)%99;
                float r=4+k%5;
                var saved=g.Save();g.TranslateTransform(x,y);g.RotateTransform(13*k);
                for(int i=0;i<5;i++){g.RotateTransform(72);Oval(g,k%3==0?C(0xed846d):milk,0,-r*.65f,r*.44f,r*.68f);}
                Oval(g,C(0xf3a432),0,0,r*.48f,r*.48f);g.Restore(saved);
            }
        }else if(theme==1){
            Shade(g,page,C(0x8de2e3),C(0x2d9cbc),92,0);
            for(int j=0;j<5;j++){
                float x=j*96;
                using(var b=new SolidBrush(A(milk,36)))
                    g.FillPolygon(b,new[]{P(x,0),P(x+34,0),P(x-108,289),P(x-221,289)});
            }
            for(int j=0;j<3;j++){
                int shift=j==0?8:j==1?35:66;
                float u=j==1?-35:68;
                using(var w=new GraphicsPath()){
                    w.AddBezier(-1,207+shift,76,226+u+shift,188,240-u+shift,301,226+shift);
                    w.AddLine(301,226+shift,301,405);w.AddLine(301,405,-1,405);w.CloseFigure();
                    using(var fill=new SolidBrush(j==2?C(0xc7f6ed):j==1?C(0x75dddb):C(0x59c6cd)))g.FillPath(fill,w);
                    using(var pen=new Pen(A(milk,173),1.36f))g.DrawPath(pen,w);
                }
            }
            for(int j=0;j<26;j++){
                float x=(9+283*j)%300,y=(17+67*j)%278,r=1.6f+(j*21%10);
                using(var p=new Pen(A(milk,147),1.1f))g.DrawEllipse(p,x-r,y-r,2*r,2*r);
                Oval(g,A(milk,227),x-r*.41f,y-r*.51f,r*.18f,r*.18f);
            }
            for(int j=0;j<9;j++){
                float x=(j%2==0?16:280)+(j*23%17)-6,y=231+19*j;
                Spark(g,x,y,5+j%4,C(0xfffcdf));
            }
        }else{
            Shade(g,page,C(0x131b48),C(0x564487),83,0);
            for(int i=0;i<5;i++){
                using(var p=new Pen(A(aurora[1+i%4],27),43))
                    g.DrawBezier(p,-27,68+i*20,114,-47+i*6,95,232+i*17,334,69+i*35);
            }
            for(int i=0;i<87;i++){
                float x=(7+137*i+i*i*3)%311,y=(41+i*47)%410;
                if(y<43||y>326&&x>36&&x<275)continue;
                if(i%6==1)Spark(g,x,y,3+i%7,A(milk,188));
                else Oval(g,A(milk,112+i%126),x,y,.52f+i%3*.36f,.52f+i%3*.36f);
            }
            Oval(g,C(0xffe29a),62,109,29,29);
            Oval(g,C(0x2c3869),51,98,30,30);
            Oval(g,A(C(0x211e4f),182),230,419,246,166);
            Oval(g,A(C(0x171939),169),32,441,296,149);
            for(int j=0;j<12;j++){
                float x=j%2==1?297-j*1.74f:4+j*1.94f,y=261+j*11;
                Oval(g,A(gleam[4],42),x,y,5,5);Spark(g,x,y,3+j%5,gleam[4]);
            }
        }
    }
}
#endif
