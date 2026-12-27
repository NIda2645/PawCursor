using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Pocket;

internal static partial class AnimalAudit
{
    static void Label(Graphics g,string text,float x,float y,float size,int rgb,bool bold,bool centered){
        using(var font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(Color.FromArgb(rgb|unchecked((int)0xff000000))))
        using(var opt=new StringFormat{Alignment=centered?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center})
            g.DrawString(text,font,brush,x,y,opt);
    }
    static void BoardHeader(Graphics g,string name,string subtitle){
        PenKit.Quality(g);g.Clear(Color.FromArgb(251,249,245));
        Label(g,"PawCursor   /   小伙伴",36,32,17,0xab480d,true,false);
        Label(g,name,34,74,33,0x322936,true,false);
        Label(g,subtitle,36,119,17,0x776461,false,false);
    }
    static void HamsterBoard(){
        int[] ids={21,22,23,32,35,39};
        using(var c=new Cat(3))
        using(var b=new Bitmap(1320,1289))
        using(var g=Graphics.FromImage(b)){
            BoardHeader(g,"仓鼠的毛色和体态","五个品系在同一比例下对比。每行是同一只，短毛和长毛各看三个角度。");
            for(int k=0;k<2;k++)Label(g,k==0?"短 毛":"长 毛",425+k*580,165,20,0x673d34,true,true);
            for(int j=0;j<ids.Length;j++){
                int id=AnimalBook.First+ids[j];
                var a=AnimalBook.Get(id);var s=a.Ham;
                float line=188+j*178;
                if(j%2==0)g.FillRectangle(Brushes.White,20,line,1280,178);
                Label(g,s.Zh,38,line+66,s.Zh.Length>5?15:17,0x302634,true,false);
                Label(g,a.Label.Split('·')[1],38,line+97,15,0x705f61,false,false);
                Label(g,s.Size==HamSize.Large?"大":s.Size==HamSize.Medium?"中":"小",38,line+128,13,0xb65f2a,false,false);
                g.DrawLine(Pens.Gainsboro,713,line+18,713,line+160);
                for(int k=0;k<6;k++){
                    var v=PetLook.Original(id);v.Long=k>=3;c.Preview=v;
                    var p=Pose(id,k%3==0?"sit":k%3==1?"walk":"idle",k%3==1?.17:.29);
                    p.yaw=k%3==0?-.20:k%3==1?-1.48:2.45;
                    Draw(c,g,id,p,228+193*k,line+139,1.665f*s.Ratio,.29);
                }
            }
            b.Save(Path.Combine(dir,"hamsters.png"),ImageFormat.Png);
        }
    }
    static void PearlBoard(){
        var family=Array.Find(AnimalBook.Groups,delegate(AnimalFamily a){return a.Code=="milkfrog";});
        if(family==null)return;
        using(var c=new Cat(4))
        using(var b=new Bitmap(1180,1170))
        using(var g=Graphics.FromImage(b)){
            BoardHeader(g,"奶蛙  ·  腹部花色","仅一款双翼心纹，可选颜色。下方展示原花色、腹纹正面、侧面和背面。");
            string[] labels={"原花色","魅魔纹","转身","侧面","背面"};
            for(int i=0;i<labels.Length;i++)Label(g,labels[i],238+i*201,162,18,0x644b3f,true,true);
            for(int k=0;k<Math.Min(4,family.Presets.Count);k++){
                int id=family.Presets[k];
                var a=AnimalBook.Get(id);
                float y=185+k*241;
                if(k%2==0)g.FillRectangle(Brushes.White,20,y,1140,241);
                Label(g,a.Label.Split('·')[1],38,y+115,19,0x463641,true,false);
                for(int i=0;i<5;i++){
                    var v=PetLook.Original(id);
                    if(i>0)v.Print=PrintType.Wingmark;c.Preview=v;
                    var p=Pose(id,"idle",.43);
                    p.look=new V();p.open=1;p.happy=0;
                    p.yaw=i<2?0:i==2?-.698:i==3?-1.49:Math.PI;
                    Draw(c,g,id,p,238+i*201,y+209,2.14f,.43);
                }
            }
            b.Save(Path.Combine(dir,"milkfrog.png"),ImageFormat.Png);
        }
    }
}
