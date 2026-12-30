#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// The tank is part of the print/wardrobe art, never the click-through
// overlay. Render in design space so the same geometry survives 5x export.
internal sealed partial class CardRoom
{
    static bool WaterSubject(PetCard c){
        switch(c.Kind){
            case RewardKind.Myth:return CardMyths.Aquatic(c.Style);
            case RewardKind.Tide:return CardTide.Swims(c.Style);
            case RewardKind.Pet:case RewardKind.Coat:case RewardKind.Trick:case RewardKind.Aura:
                return CardTracks.Wake(c.Id,Rewards.HostBuddy(c.Kind,c.Style),0,null)==CardWake.Water;
            default:return false;
        }
    }
    static void ReefEdge(Graphics g,float start,float horizon,float sway,bool near,Color ink){
        using(var shape=new GraphicsPath())
        using(var brush=new SolidBrush(ink)){
            shape.AddBezier(-10,123-horizon,9,117-horizon,37,164-horizon,104,165-horizon);
            shape.AddBezier(104,165-horizon,135,162-horizon,192,139-horizon,218,114-horizon);
            shape.AddLines(new[]{P(218,114-horizon),P(218,189),P(-10,189)});
            g.FillPath(brush,shape);
            for(int j=0;j<2;j++){
                float sign=j==0?1:-1;
                float x=j==0?start:212-start;
                for(int k=0;k<4;k++){
                    float y=145-horizon-k*3+8*j,height=(near?36:26)+((k*19+j*7)%25);
                    float tip=x+sign*(k*7-11)+sway;
                    shape.Reset();
                    shape.AddBezier(x,177,x-sign*12,y-height*.41f,tip-sign*7,y-height*.56f,tip,y-height);
                    shape.AddBezier(tip,y-height,tip+sign*8,y-height*.43f,x+sign*6,y-height*.34f,x,177);
                    g.FillPath(brush,shape);
                    x+=sign*5;
                }
            }
        }
    }
    static void WaterScene(Graphics g,RectangleF stage,bool night,double time,int seed){
        var saved=g.Save();
        try{
            g.TranslateTransform(stage.X,stage.Y);
            g.ScaleTransform(stage.Width/212,stage.Height/179);
            var full=R(-2,-2,216,183);
            float slow=(float)Math.Sin(.52*time+.13*seed);
            using(var sea=new LinearGradientBrush(full,Color.White,Color.Black,87)){
                sea.InterpolationColors=new ColorBlend{
                    Positions=new[]{0f,.36f,.78f,1f},Colors=night?
                        new[]{C(0x4dc4ce),C(0x296b99),C(0x264270),C(0x1b2750)}:
                        new[]{C(0xdafdf0),C(0x92e5e6),C(0x58aed5),C(0x377fb3)}
                };
                g.FillRectangle(sea,full);
            }
            // Fans of light share a moving origin above the surface.
            using(var beam=new LinearGradientBrush(full,A(milk,night?59:82),A(milk,0),90)){
                for(int k=0;k<5;k++){
                    float top=28+slow*2+32*k+(k==1?-15:0),span=k%2==1?5:18;
                    float baseX=top+54+6*k+slow*6;
                    g.FillPolygon(beam,new[]{P(top,-3),P(top+span,-3),P(baseX+span*2,171),P(baseX,171)});
                }
            }
            using(var pen=new Pen(A(C(0xeffff7),night?57:86),1.3f){StartCap=LineCap.Round,EndCap=LineCap.Round}){
                for(int i=0;i<10;i++){
                    float x=i*25-20+slow*3,y=5+((i*7+seed)%13)+2*(float)Math.Sin(.77*time+i*1.62);
                    g.DrawBezier(pen,x,y,x+12,y+3,x+16,y-4,x+23,y-2);
                }
            }
            ReefEdge(g,9,2,slow*1.4f,false,A(C(night?0x0e2c54:0x1b78a8),85));
            ReefEdge(g,1,-25,slow*2.5f,true,A(C(night?0x102044:0x155888),119));
            // Low-contrast plankton and glinting bubbles travel upwards.
            // The loop wraps outside the crop, including on slow displays.
            for(int i=0;i<17;i++){
                double a=(i*53+seed%83)*.011+time*(.035+i%5*.008);
                float y=191-205*(float)(a-Math.Floor(a));
                float x=16+(i*29+seed%17)%181+3*(float)Math.Sin(i*.75+time*.91);
                if(i%3!=0&&x>49&&x<165||i%5==0){
                    Oval(g,A(milk,127),x,y,1,1);continue;
                }
                float radius=1.9f+.79f*(i%4);
                using(var rimLight=new Pen(A(milk,134),.72f))
                    g.DrawEllipse(rimLight,x-radius,y-radius,radius*2,radius*2);
                Oval(g,A(milk,213),x-radius*.41f,y-radius*.47f,radius*.29f,radius*.21f);
            }
        }finally{g.Restore(saved);}
    }
}
#endif
