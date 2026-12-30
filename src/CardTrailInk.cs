#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// The card and the desktop use one set of particle effects. A desktop run reuses
// the same GDI+ resources, even when the wearer changes the equipped design.
internal sealed partial class CardTrailInk : IDisposable
{
    readonly SolidBrush brush=new SolidBrush(Color.Black);
    readonly Pen pen=new Pen(Color.Black,1){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round};
    readonly GraphicsPath path=new GraphicsPath();
    Graphics g;
    float alpha,age,wave,open,lastX,lastY;
    int hand;
    CardWake wake;
    const int White=0xfffcf5;
    PathGradientBrush halo;
    public void Dispose(){if(halo!=null)halo.Dispose();path.Dispose();pen.Dispose();brush.Dispose();}
    Color Tint(int rgb,int a){
        return Color.FromArgb((int)(alpha*a+.5f),(rgb>>16)&255,(rgb>>8)&255,rgb&255);
    }
    Brush Fill(int rgb,int a=255){brush.Color=Tint(rgb,a);return brush;}
    Pen Line(int rgb,float thickness,int a=255){pen.Color=Tint(rgb,a);pen.Width=thickness;return pen;}
    void Begin(float x,float y){path.Reset();lastX=x;lastY=y;}
    void To(float x,float y){path.AddLine(lastX,lastY,x,y);lastX=x;lastY=y;}
    void Bend(float cx,float cy,float dx,float dy,float x,float y){
        path.AddBezier(lastX,lastY,cx,cy,dx,dy,x,y);lastX=x;lastY=y;
    }
    void Border(int edge,float width,int a=255){g.DrawPath(Line(edge,width,a),path);}
    void Shape(int rgb,int edge=-1,float width=1,int a=255){
        path.CloseFigure();
        g.FillPath(Fill(rgb,a),path);
        if(edge>=0)Border(edge,width,a);
    }
    void Oval(int rgb,float x,float y,float w,float h,int a=255){g.FillEllipse(Fill(rgb,a),x-w,y-h,2*w,2*h);}
    void Dot(int rgb,float x,float y,float r,int a=255){Oval(rgb,x,y,r,r,a);}
    void Ring(int rgb,float width,float x,float y,float w,float h,int a=255){
        g.DrawEllipse(Line(rgb,width,a),x-w,y-h,2*w,2*h);
    }
    void Dash(int rgb,float width,float x,float y,float u,float v,int a=255){
        g.DrawLine(Line(rgb,width,a),x,y,u,v);
    }
    void Triangle(int rgb,float x,float y,float a,float b,float c,float d,int strength=255){
        Begin(x,y);To(a,b);To(c,d);Shape(rgb,-1,0,strength);
    }
    void Spark(int rgb,float x,float y,float r,int edge=-1){
        float k=r*.22f,w=r*.79f;
        Begin(x,y-r);Bend(x+k,y-k,x+k,y-k,x+w,y);
        Bend(x+k,y+k,x+k,y+k,x,y+r);
        Bend(x-k,y+k,x-k,y+k,x-w,y);
        Bend(x-k,y-k,x-k,y-k,x,y-r);Shape(rgb,edge,.68f);
    }
    void Leaf(int rgb,int edge,float x,float y,float u,float v,float w){
        float dx=u-x,dy=v-y;
        Begin(x,y);Bend(x+.34f*dx-w*dy,y+.34f*dy+w*dx,u-.32f*dx-w*dy,v-.32f*dy+w*dx,u,v);
        Bend(u-.32f*dx+w*dy,v-.32f*dy-w*dx,x+.28f*dx+w*dy,y+.28f*dy-w*dx,x,y);
        Shape(rgb,edge,.81f);
    }

    float drift,wind,phase,angle;
    static float Sin(double a){return (float)Math.Sin(a);}
    static float Cos(double a){return (float)Math.Cos(a);}
    static float Unit(float a){return Math.Max(0,Math.Min(1,a));}
    static float Ramp(float a,float b,float v){float u=Unit((v-a)/(b-a));return u*u*(3-2*u);}
    void MistOval(int rgb,float x,float y,float rx,float ry,int a){
        if(rx<=.1f||ry<=.1f||a<1)return;
        if(halo==null){
            path.Reset();path.AddEllipse(-32,-32,64,64);
            halo=new PathGradientBrush(path);
            halo.CenterPoint=PointF.Empty;
            halo.SurroundColors=new[]{Color.FromArgb(0,255,255,255)};
            halo.SetSigmaBellShape(1);
        }
        halo.CenterColor=Tint(rgb,a);
        g.TranslateTransform(x,y);g.ScaleTransform(rx/32,ry/32);
        g.FillEllipse(halo,-32,-32,64,64);
        g.ScaleTransform(32/rx,32/ry);g.TranslateTransform(-x,-y);
    }
    internal void Stamp(Graphics target,int value,float x,float y,float scale,float heading,int side,float t,float opacity,float speed,int number,CardWake motion=CardWake.Ground){
        wake=motion;
        g=target;alpha=Unit(opacity);hand=side;age=t;angle=heading;
        phase=number*2.39996f;
        drift=-Sin((heading-side*9)*Math.PI/180)*speed;
        wind=Cos((heading-side*9)*Math.PI/180)*speed;
        wave=Sin(phase+t*12);open=Ramp(0,.25f,t);
        g.TranslateTransform(x,y);
        g.ScaleTransform(scale,scale);
        if(value<=3&&wake!=CardWake.Ground)DriftingInk(value);
        else switch(value){
            case 1:case 2:Paw(value==2);break;
            case 3:Duck();break;
            case 4:Sprout();break;
            case 5:Blossom();break;
            case 6:Flake();break;
            case 7:Splash();break;
            case 8:Flame();break;
            case 9:Ice();break;
            case 10:Storm();break;
            case 11:Lotus();break;
            case 12:Cloud();break;
            case 13:Moon();break;
            case 14:Planet();break;
            case 15:Bubble();break;
            case 16:Aurora();break;
            case 17:Shore();break;
            case 18:Bamboo();break;
            case 19:Mushroom();break;
            case 20:WishSeeds();break;
            case 21:Chrysalis();break;
            case 22:Salute();break;
            case 23:KoiJump();break;
            case 24:SurfMist();break;
            case 25:Portal();break;
            case 26:Contact(0x088a81,.61f*(1-age));Ripple(6+11*age,0x20af98,0xbffff1,.69f*open);break;
            case 27:WhaleRing();break;
            case 28:TrailFoam();break;
            case 29:Plankton();break;
            case 30:CoralGarden();break;
            case 31:FishQueue();break;
            case 32:PearlSpray();break;
        }
        g=null;
    }
    void Contact(int color,float opacity,float size=1){
        if(wake!=CardWake.Ground||opacity<.025f)return;
        float prior=alpha;alpha*=opacity;
        float k=size*(.9f+.1f*Ramp(0,.066f,age));
        g.ScaleTransform(k,k*.69f);g.RotateTransform(angle);
        for(int i=-1;i<=1;i+=2){
            Oval(color,i*2.26f,-4.85f,1.64f,2.33f);
            Oval(color,i*6.16f,-1.74f,1.52f,2.1f);
        }
        Begin(-5.38f,4.06f);Bend(-5.38f,1.84f,-2.07f,-1.12f,0,-1.12f);
        Bend(2.07f,-1.12f,5.38f,1.84f,5.38f,4.06f);
        Bend(5.38f,7.71f,1.97f,5.75f,0,5.75f);
        Bend(-1.97f,5.75f,-5.38f,7.71f,-5.38f,4.06f);Shape(color);
        g.RotateTransform(-angle);g.ScaleTransform(1/k,1/(k*.69f));
        alpha=prior;
    }
    void Paw(bool soft){
        float k=soft?1.04f:1.12f;
        // Offset only the soft glint, so a grey pad retains depth on
        // a similar background without drawing a continuous outline.
        if(soft)g.TranslateTransform(-.21f,-.32f);
        Contact(0xf0f2f5,soft?.78f:.65f,k*1.17f);
        if(soft)g.TranslateTransform(.21f,.32f);
        Contact(soft?0x4f5d6c:0x232735,soft?.97f:.92f,k);
        if(!soft){
            Dot(0x282b34,-hand*(8.2f+2*open),.67f,.91f,183);
            Dot(0x282b34,-hand*(8.9f+3*open),-1.7f,.51f,163);
        }
    }

    void Duck(){
        Ripple(7+10*age,0x5698ac,0x9fefee,.55f*open);
        g.ScaleTransform(.8f,.58f);g.RotateTransform(angle);
        Begin(-9,-4.8f);
        Bend(-10.31f,-7.39f,-8.21f,-6.02f,-6.46f,-5.34f);
        Bend(-3.78f,-4.02f,-3.48f,-4.81f,-1,-9.34f);
        Bend(-.48f,-10.79f,.72f,-11.18f,1.36f,-9.67f);
        Bend(3.79f,-4.67f,4,-3.78f,7.1f,-5.54f);
        Bend(9,-6.8f,10.4f,-6.47f,9.18f,-4.11f);To(3.3f,6);
        Bend(2.14f,8.26f,-2.14f,8.26f,-3.3f,6);
        Shape(0xb47322,-1,0,191);
        for(int i=-1;i<=1;i++)Dash(0xeac578,1.42f,i*.81f,4.8f,i*6.85f,i==0?-7.1f:-3.21f,153);
        g.RotateTransform(-angle);g.ScaleTransform(1/.8f,1/.58f);
        for(int i=0;i<3;i++){
            float t=Unit((age-i*.036f)/.49f);
            float x=hand*(5+8*t)+drift*t*3,y=-4*t*(1-t)*(5+i*2)+2*Sin(i+phase);
            if(t>0&&t<1){Dot(0x63b7ce,x,y,1.43f-t*.64f,198);Dot(White,x-.22f,y-.28f,.48f);}
        }
    }
    void Sprout(){
        Contact(0x6b9253,1-Ramp(.24f,.68f,age));
        MistOval(0x88cd54,0,0,13,4.42f,129);
        for(int i=0;i<5;i++){
            float a=i*2.39f+phase;
            float t=Ramp(.02f*i,.19f+.073f*i,age);
            if(t<.03f)continue;
            float x=Cos(a)*8,y=Sin(a)*2.41f;
            float h=(11+6*Cos(a*2.57))*t;
            float u=x+(4.77f*Sin(a)+4*drift+wave)*t;
            float v=y-h;
            float spread=3.48f*t,side=i%2==0?1:-1;
            Begin(x,y);Bend(x-spread,y-h*.6f,u-spread,v+h*.24f,u,v);
            Bend(u+spread,v+h*.34f,x+spread,y-h*.39f,x,y);
            Shape(i%2==0?0x44b477:0x9cce42,-1,0,221);
            Begin(x,y);Bend(x,y-h*.36f,u+.67f*side,v+.42f*h,u,v);Border(0xe6ff9e,.81f,210);
            if(i%2==1){
                Dot(0x39946b,u,v,.99f*t,207);Dot(0xeaffbd,u-.26f,v-.55f,.74f*t);
            }
            if(i==2&&t>.65f)MistOval(0xdfff55,u,v,6.44f,6.44f,160);
        }
    }
    void Blossom(){
        Contact(0xe57493,.8f*(1-age));
        MistOval(0xf67c98,0,0,14,5,102);
        float prior=alpha;
        for(int i=0;i<8;i++){
            float a=phase+i*2.399f;
            float t=Unit((age-.023f*i)/.68f);
            if(t==0)continue;
            float fan=Sin(a);
            float x=(4+9*t)*Cos(a)+drift*t*10+Sin(t*6+a);
            float y=fan*(2.5f+4*t)-4*t*(1-t)*(8.4f+6.31f*fan)+wind*t*4;
            float span=.72f+.28f*Cos(a+5.47f*t);
            alpha=prior*Ramp(0,.1f,t);
            float k=2.31f+.89f*Sin(a*3);
            float rotation=(a+hand*t*3.5f)*57.2958f;
            g.TranslateTransform(x,y);g.RotateTransform(rotation);
            float w=k*span;
            Begin(0,k);Bend(-w*1.38f,k*.22f,-w*1.49f,-k*1.24f,-w*.32f,-k*1.08f);
            To(0,-k*.71f);To(w*.32f,-k*1.13f);
            Bend(w*1.55f,-k*1.2f,w*1.27f,k*.67f,0,k);
            Shape(i%2==0?0xef6991:0xffa5bd,-1,0,226);
            Begin(0,k);Bend(-w*1.38f,k*.22f,-w*1.49f,-k*1.24f,-w*.32f,-k*1.08f);
            Border(0xffdeeb,.78f,221);
            g.RotateTransform(-rotation);g.TranslateTransform(-x,-y);
            if(i%3==0)Dot(0xf0ad44,x+2,y-2,.81f,216);
        }
    }
    void Flake(){
        float prior=alpha;
        MistOval(0x8fdafb,0,-2,17,7,168);
        Contact(0x4a97d1,.81f*(1-age));
        Contact(0xe2ffff,.82f*(1-age),.81f);
        for(int i=0;i<11;i++){
            float a=phase+i*2.39f;
            float t=Unit((age-.017f*i)/.78f);
            if(t<=0||t>=1)continue;
            float x=Cos(a)*(4+9*t)+drift*9*t+1.41f*Sin(9*t+a);
            float y=-4*t*(1-t)*(11+6.72f*Sin(2.1f*a))+Sin(a)*3.35f;
            alpha=prior*Ramp(0,.11f,t)*(1-Ramp(.67f,1,t));
            if(i%5==0){
                float r=2.45f+1.31f*Sin(a);
                for(int k=0;k<3;k++){
                    float theta=k*1.0472f+age*2.57f+phase;
                    float u=r*Cos(theta),v=r*Sin(theta);
                    Dash(0x3b93cd,1.82f,x-u,y-v,x+u,y+v,176);
                    Dash(0xe5ffff,1.1f,x-u,y-v,x+u,y+v,249);
                }
            }else{
                Dot(0x57b8f0,x,y,1.54f,124);Dot(0xeeffff,x,y,1.02f);
            }
        }
    }
}
#endif
