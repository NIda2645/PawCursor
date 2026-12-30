#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal static partial class CardGestures
{
    static void Cookie(Graphics g,View view,double u)
    {
        double fade=view.visible*Reach(u,.058,.211,.731,.798);
        if(fade<.015&&u<.275)return;
        V palms=view.Both-V.Y*4;
        V q=V.Mix(palms,view.mouth+V.Y*6.93,Nibble(u));
        if(fade>.015){
            var mark=g.Save();
            g.TranslateTransform((float)q.x,(float)q.y);
            float scale=(float)((1-.36*Ease.Ramp(u,.523,.604))*(.38+.62*fade));
            g.ScaleTransform(scale,scale);
            g.RotateTransform((float)(18*Wave(u*2.71)));
            // The two bite marks remain in the biscuit as the paws pull it back.
            if(u>.302){
                using(var cut=new GraphicsPath()){
                    cut.AddEllipse(-12.7f,-15.2f,11.3f,12.8f);
                    cut.AddEllipse(-4.2f,-16.4f,9.7f,11.3f);
                    if(u>.524)cut.AddEllipse(1.5f,-12.7f,14.6f,15.7f);
                    cut.FillMode=FillMode.Winding;g.SetClip(cut,CombineMode.Exclude);
                }
            }
            V center=new V();
            Dot(g,0x9b4b28,fade,center+V.Y,12.26,11.83);
            Dot(g,0xffb854,fade,center,10.95,10.66);
            Dot(g,0xffdb88,fade,center-V.Y*1.37,9.65,8.7);
            for(int i=0;i<9;i++){
                double t=i*.3815,r=2.03+i*.82;
                V seed=new V(Wave(t)*r,Wave(t+.25)*r,0);
                Dot(g,i%3==0?0xfff9cd:0x794126,fade,seed,1.02,1.47);
            }
            g.Restore(mark);
        }
        for(int i=0;i<3;i++){
            double t=(u-(i==0?.304:i==1?.524:.729))/.113;
            if(t<0||t>=1)continue;
            for(int j=0;j<5;j++){
                V at=view.mouth+new V((j-2)*(2.17+4.1*t),5-(j%3)*6*t+33.4*t*t,0);
                Dot(g,j%2==0?0xe18833:0xffcd62,view.visible*(1-t*t),at,1.64-.5*t,1.23);
            }
        }
    }

    static void PictureBook(Graphics g,View view,double u)
    {
        double fade=view.visible*Reach(u,.069,.209,.821,.934);
        if(fade<.025)return;
        double page=PageTurn(u),turn=page-Math.Floor(page);
        double fold=Wave(turn*.5);
        double span=22.62*(.42+.58*fade);
        V spine=view.right+V.X*(18.77*Math.Sqrt(Math.Max(0,1-view.facing*view.facing)));
        // Use the resting hand as the hinge while the other paw turns pages.
        spine=V.Mix(view.Both,spine,.82);
        spine.y=view.right.y+1.81;
        V top=spine-V.Y*8.35,bottom=spine+V.Y*8.37;
        using(var border=Ink(0x473c73,fade,2.25))
        using(var foldLine=Ink(0xd79064,fade,1.05))
        for(int s=-1;s<=1;s+=2){
            V outer=V.X*(s*span)-V.Y*4.37;
            Patch(g,s==1?0x69adf0:0x7762d6,fade,border,
                top,top+outer-V.Y*1.73,bottom+outer*1.07+V.Y*2,bottom+V.Y*2.28);
            V corner=outer*.94;
            Patch(g,0xfff4ce,fade,foldLine,top,top+corner,bottom+corner,bottom);
            V center=spine+corner*.53;
            if(s<0){
                Dot(g,0xff9a47,fade,center,4.26,4.26);
                for(int i=0;i<8;i++)
                    Dot(g,0xf5953a,fade,center+new V(Wave(i*.125),Wave(i*.125+.25),0)*5.88,.79,.79);
            }else if(page>.57){
                Dot(g,0x408fce,fade,center,5.52,3.48);
                Patch(g,0x39a9ca,fade,null,center+V.X*3.62,center+new V(8,-3.8,0),center+new V(8,3.1,0));
                Dot(g,0x273b62,fade,center+new V(-2.56,-.42,0),.93,1.04);
                Dot(g,0x72dbdf,fade,center+new V(-6.92,-3.18,0),1.15,1.15);
            }else{
                Tick(g,center,4.79,0x41b19b,fade);
                Tick(g,center+new V(5.12,-2.91,0),2.1,0x41b19b,fade);
            }
        }
        if(fold>.024){
            V outer=new V(span*.95*Wave(turn+.25),-4.19-10.28*fold,0);
            using(var edge=Ink(0xbc885a,fade,1.23)){
                Patch(g,0xfffce6,fade,edge,top,top+outer,bottom+outer,bottom);
                if(Math.Abs(outer.x)>3.8)Tick(g,spine+outer*.53,3.44,0xf45e62,fade);
            }
        }
    }
}
#endif
