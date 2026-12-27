using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Pocket;

internal static partial class AnimalAudit
{
    sealed class Encounter{
        internal string Key,Zh,En,Call,Trait,Encore;
        internal int Tint,Mark;
        internal string[] Names;
        internal int[] Ids;
        internal Encounter(string key,string zh,string en,int tint,int mark,string call,string trait,string encore){
            Key=key;Zh=zh;En=en;Tint=tint;Mark=mark;Call=call;Trait=trait;Encore=encore;
            var ids=new List<int>();var names=new List<string>();
            for(int i=AnimalBook.First;i<Cat.CoatCount;i++){
                Creature c=AnimalBook.Get(i);
                if(c==null||c.Kind!=key)continue;
                ids.Add(i);string[] bits=c.Label.Split('·');names.Add(bits[bits.Length-1]);
            }
            Ids=ids.ToArray();Names=names.ToArray();
        }
    }
    static readonly Encounter[] lineup={
        new Encounter("ferret","雪貂","FERRET",0xffe5cb,0xa44b23,"咯咯叫","直立探头","拱背蹦跳"),
        new Encounter("weasel","黄鼠狼","WEASEL",0xf5e8ba,0x885627,"短啾","直立探头","探头小跳"),
        new Encounter("duck","鸭子","DUCK",0xcfeee7,0x22675c,"嘎嘎叫","低头滤食","展翅摇摆"),
        new Encounter("parrot","鹦鹉","PARROT",0xe4efc8,0x4a681d,"啁啾","点头起舞","歪头招手"),
        new Encounter("sparrow","小麻雀","SPARROW",0xffe0d2,0x97432f,"叽叽喳喳","跳步啄食","雀跃欢跳"),
        new Encounter("crow","乌鸦","CROW",0xdedff9,0x454780,"哑哑叫","侧头寻宝","神气踱步")
    };
    static bool CompleteLineup(){
        foreach(var f in lineup)if(f.Ids.Length==0)return false;
        return true;
    }
    static Color Pigment(int rgb){return Color.FromArgb(rgb|unchecked((int)0xff000000));}
    static void Signature(Graphics g,int x,int y,int size){
        using(var stream=typeof(AnimalAudit).Assembly.GetManifestResourceStream("pawcursor-horizontal.png"))
        using(var mark=new Bitmap(stream))
            g.DrawImage(mark,new Rectangle(x,y,size,(int)Math.Round(size/4.781)));
    }
    static void Types(Graphics g,string s,float x,float y,float size,int code,bool bold,bool centered){
        using(var face=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(Pigment(code)))
        using(var opt=new StringFormat{Alignment=centered?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center})
            g.DrawString(s,face,brush,x,y,opt);
    }
    static void Dot(Graphics g,int color,float x,float y,float radius){
        using(var b=new SolidBrush(Pigment(color)))g.FillEllipse(b,x-radius,y-radius,2*radius,2*radius);
    }
    static Posture PortraitPose(int id,int slot){
        Posture p=Pose(id,"idle",.38+.3*slot);
        p.look=new V(.08,-.06,slot%2==0?-.025:.048);
        p.yaw=slot==0?.58:slot==2?-.998:-.38;
        p.open=1;p.happy=0;
        return p;
    }
    static void Friends(){
        if(!CompleteLineup())return;
        bool before=Cat.BodyOutline;Cat.BodyOutline=false;
        using(var c=new Cat(4))
        using(var bmp=new Bitmap(1740,1040))
        using(var g=Graphics.FromImage(bmp)){
            PenKit.Quality(g);g.Clear(Pigment(0xfffcf6));
            Signature(g,66,47,232);
            Label(g,"新来的六位小伙伴",58,160,55,0x30293a,true,false);
            Label(g,"貂类  /  鸟类      ·      14 款外观",1396,162,21,0x776861,true,false);
            using(var pen=new Pen(Pigment(0xe5dfd5),2)){
                for(int i=0;i<3;i++)g.DrawLine(pen,66,225+389*i,1674,225+389*i);
                for(int i=0;i<2;i++)for(int j=0;j<2;j++)g.DrawLine(pen,602+i*536,260+389*j,602+i*536,579+389*j);
            }
            for(int row=0;row<6;row++){
                var item=lineup[row];
                int cx=334+536*(row%3),top=225+389*(row/3),n=item.Ids.Length;
                Label(g,item.Zh,cx,top+60,34,0x30293a,true,true);
                Types(g,item.En,cx,top+99,17,item.Mark,true,true);
                for(int i=0;i<n;i++){
                    int id=item.Ids[i];
                    float x=cx+(i-(n-1)*.5f)*(n==3?166:216);
                    Dot(g,item.Tint,x,top+218,75);
                    c.Preview=PetLook.Original(id);
                    var p=PortraitPose(id,i);
                    if(row==0)p.yaw=i==0?.89:i==1?-.09:-.58;
                    float zoom=row==0?1.61f:row==1?1.93f:row==2?2.11f:row==3?1.92f:row==4?2.1f:2.02f;
                    Draw(c,g,id,p,x+(row==0&&i==2?-6:0),top+(row<2?258:273),zoom,.54);
                    Label(g,item.Names[i],x,top+336,22,0x423a47,false,true);
                }
            }
            bmp.Save(Path.Combine(dir,"friends.png"),ImageFormat.Png);
        }
        using(var c=new Cat(4))
        using(var bmp=new Bitmap(1410,765))
        using(var g=Graphics.FromImage(bmp)){
            PenKit.Quality(g);g.Clear(Pigment(0xfffbf5));
            Signature(g,56,42,205);
            Label(g,"身体描边",49,138,41,0x30293a,true,false);
            Label(g,"设置    /    声音与通用    /    身体描边",932,139,22,0x726862,false,false);
            int[] pets={lineup[0].Ids[0],lineup[2].Ids[0],lineup[3].Ids[0],lineup[5].Ids[0]};
            for(int row=0;row<2;row++){
                Cat.BodyOutline=row==0;
                int y=190+265*row;
                g.FillRectangle(Brushes.White,50,y,1310,262);
                Label(g,row==0?"开启":"关闭",146,y+137,27,0x633e34,true,true);
                for(int j=0;j<4;j++){
                    c.Preview=PetLook.Original(pets[j]);
                    Posture p=PortraitPose(pets[j],1);
                    p.yaw=-.73;
                    Draw(c,g,pets[j],p,371+j*276,y+213,j==0?2.27f:2.67f,.42);
                }
            }
            bmp.Save(Path.Combine(dir,"body-outline.png"),ImageFormat.Png);
        }
        Cat.BodyOutline=before;
    }
}
