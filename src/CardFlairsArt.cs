#if PAW_CARD_LAB
using System;
using System.Drawing;

// Share the small vector primitives with the trail artist. All particles are
// evaluated directly from the model clock. Nothing persists after a state change.
internal sealed partial class CardTrailInk
{
    static float S(double v){return (float)Math.Sin(v);}
    static float C(double v){return (float)Math.Cos(v);}
    static V Joint(Posture p,V v){
        double k=Ease.Bound(p.scale,.68,1.32);
        return Axes.Camera.Transform(p.offset+V.Y*p.pivot)+Axes.Camera.Turn(p.yaw,p.pitch,p.roll)
            .Project(v.x/Math.Sqrt(k),(v.y-p.pivot)*k,v.z/Math.Sqrt(k));
    }
    internal void Flair(Graphics target,int value,int id,Posture p,double t,string state,bool reduced){
        g=target;alpha=1;
        t+=(id&7)*.072;
        V head=Joint(p,p.HeadCenter);
        float x=(float)head.x,y=(float)head.y;
        switch(value){
            case 1:TapStars(p,t,state,reduced);break;
            case 2:Fireflies(t);break;
            case 3:SleepBubbles(x,y,t);break;
            case 4:Rush(p,t,false);break;
            case 5:Birds(x,y,p,t);break;
            case 6:Notes(x,y,t);break;
            case 7:Mist(t);break;
            case 8:Rush(p,t,true);break;
            case 9:Meadow(t);break;
            case 10:Cradle(y,t);break;
            case 11:NorthernLights(t);break;
            case 12:StarMap(t);break;
            case 13:SpringRain(t);break;
            case 14:Kite(p,t);break;
            case 15:DreamBoat(t);break;
            case 16:PrismEcho(x,y,t);break;
            case 17:StarGate(p,t);break;
            case 18:MoonJellies(t);break;
            case 19:PearlShell(t);break;
            case 20:SoundWaves(x,y,t);break;
            case 21:SeaSparkle(t);break;
            case 22:SkimmingFish(p,t);break;
            case 23:OrbitLenses(x,y,t);break;
            case 24:SurfaceLight(y,t);break;
        }
        g=null;
    }
    void Glow(int color,float x,float y,float radius){
        MistOval(color,x,y,radius,radius,148);
    }
    void Five(float x,float y,float r,float angle,int body,int edge){
        for(int i=0;i<10;i++){
            double a=i*Math.PI*.2+angle;
            float size=i%2==0?r:r*.53f;
            float u=x+size*S(a),v=y-size*C(a);
            if(i==0)Begin(u,v);else To(u,v);
        }
        Shape(body,edge,1.06f);
    }
    void TapStars(Posture p,double t,string state,bool reduced){
        for(int i=0;i<2;i++){
            if(state!=(i==0?"pawLeft":"pawRight")&&state!="pawBoth")continue;
            V paw=Joint(p,p.Foot(i));
            float power=reduced?1:(float)Ease.Limit(i==0?p.slapL:p.slapR);
            float side=i==0?1:-1;
            float x=(float)paw.x,y=(float)paw.y;
            float reach=15+(1-power)*7;
            alpha=.52f+power*.48f;
            for(int j=0;j<3;j++){
                float a=-.87f+j*.99f;
                float dx=C(a)*side,dy=S(a)*.73f;
                float u=x+dx*reach,v=y+dy*reach;
                Dash(0xec6f30,2.14f,x+dx*(reach-7),y+dy*(reach-7),u,v,213);
                if(j==1){
                    float tx=x+dx*(reach+4),ty=y+dy*(reach+4);
                    Glow(0xffd549,tx,ty,8.4f);
                    Five(tx,ty,5.83f+.45f*S(t*8),.28f*side,0xffdc46,0xb85829);
                    Dot(White,tx-.6f,ty-.93f,1.21f);
                }else Spark(0xffdc48,u+dx*4,v+dy*4,3.65f,0xe67427);
            }
        }
    }
    void Fireflies(double t){
        for(int i=0;i<6;i++){
            float s=i%2==0?-1:1;
            double phase=t*(1.07+.08*i)+i*2.61;
            float x=s*(37+10*C(phase*.78f));
            float y=-14-20*(i/2)+11*S(phase);
            float f=.62f+.38f*C(phase*1.61f);
            alpha=.73f+.27f*f;
            int color=i%3==0?0xc8e646:0x31e4ab;
            Glow(color,x,y,6+3*f);
            if(i==0||i==3){
                float spread=2+.61f*S(t*13+i);
                Oval(0xb8f9ec,x-spread,y-2.67f,2.18f,1.91f,222);
                Oval(0xb8f9ec,x+spread,y-2.67f,2.18f,1.91f,222);
                Dot(0x20585b,x,y-2.25f,1.65f);
            }
            Dot(0x248360,x,y,2.34f+f*.59f);
            Dot(color,x,y,1.58f+f*.56f);
            Dot(0xfffee2,x-.33f,y-.24f,.97f+f*.29f);
        }
    }
    void SleepBubbles(float x,float y,double t){
        // Leave room for the native snooze lettering to the right of the head.
        float baseX=Math.Max(-39,Math.Min(8,x-24));
        float baseY=Math.Min(-6,y);
        for(int i=0;i<4;i++){
            float u=(float)Ease.Fraction(t*.301+i*.25);
            alpha=(float)Ease.Window(u,0,.12,.75,1);
            float cx=baseX-12*u+3.6f*S(u*8.3+t),cy=baseY-u*53;
            float r=(i%2==0?6.5f:4.2f)+4*u+1.27f*S(t*3+u*3);
            Dot(0x76dfff,cx,cy,r,73);
            Ring(0x3299e4,1.41f,cx,cy,r,r,208);
            g.DrawArc(Line(0x73f0d8,1.5f),cx-r,cy-r,2*r,2*r,21,97);
            g.DrawArc(Line(White,1.73f),cx-r*.71f,cy-r*.71f,1.42f*r,1.42f*r,204,42);
            Dot(White,cx+r*.43f,cy+r*.31f,.97f);
            if(i==0||i==3)Spark(0xffdd64,cx+r,cy-r*.69f,2.93f,0xcf8c34);
        }
    }
    void Rush(Posture p,double t,bool hot){
        V hip=Joint(p,p.hips);
        // Project the heading into the screen plane. Long streaks sit behind
        // the rear feet even when the pet turns or springs toward the viewer.
        float dx=S(p.yaw),dy=C(p.yaw)*(float)Axes.Below;
        float d=(float)Math.Sqrt(dx*dx+dy*dy);
        dx/=d;dy/=d;
        float ox=(float)hip.x,oy=(float)hip.y;
        for(int i=0;i<4;i++){
            float u=(float)Ease.Fraction(t*(hot?1.93:2.31)+i*.257);
            int side=i%2==0?1:-1;
            float offset=side*(24+(i/2)*7-2.57f*S(u*3.1));
            float back=9+18*u+(i/2)*4;
            float x=ox-dx*back-dy*offset,y=oy-dy*back+dx*offset;
            float length=(hot?21:28)-4*u;
            float hx=x-dx*length,hy=y-dy*length;
            float k=side*(hot?4.7f:2.6f),w=(hot?3.1f:1.61f);
            alpha=.30f+.70f*(float)Ease.Window(u,0,.18,.66,1);
            if(hot){
                var saved=g.Save();
                g.TranslateTransform(x,y);
                g.RotateTransform((float)(Math.Atan2(dy,dx)*180/Math.PI)-90);
                MistOval(0xff630f,0,-4,7.6f,14,141);
                float heat=(float)t*12+i;
                float spread=3.7f+S(heat)*.84f;
                float lean=2.74f*S(heat*.82f);
                Blaze(spread,length,lean,heat,0xf33f16,186);
                Blaze(spread*.78f,length*.74f,lean*.72f,heat+1,0xff9a27,237);
                Blaze(spread*.46f,length*.42f,lean*.43f,heat+2,0xffef92,242);
                g.Restore(saved);
                Dot(0xf58527,hx+3*dy,hy-3*dx,1.38f);
                Spark(0xffc853,hx-3*dy,hy+3*dx,2.21f);
            }else{
                Begin(hx,hy);Bend(hx+dx*8+dy*k,hy+dy*8-dx*k,x-dx*8,y-dy*8,x,y);
                Border(0x178cb8,w+1.85f,196);Border(0xbbfffd,w);
                Dash(0x48d7d6,1.49f,hx-3.57f*dx,hy-3.57f*dy,hx-7*dx,hy-7*dy);
            }
        }
    }

    void Birds(float x,float y,Posture p,double t){
        V chest=Joint(p,p.chest);
        float cx=Math.Max(-40,Math.Min(40,x*.75f+(float)chest.x*.25f));
        // A dizzy partner can be fully upside down. Follow the highest
        // projected limb so the orbit never passes across its eyes.
        float high=Math.Min(y,(float)Math.Min(chest.y,Joint(p,p.hips).y));
        for(int i=0;i<4;i++)high=Math.Min(high,(float)Joint(p,p.Foot(i)).y);
        float cy=Math.Max(-111,Math.Min(high-32,Math.Min(y,(float)chest.y)-43));
        Ring(0xffc340,1.37f,cx,cy,31,8,154);
        for(int i=0;i<3;i++){
            double a=t*2.82+i*Ease.Tau/3;
            float dx=cx+31*C(a),dy=cy+8*S(a)+1.54f*S(t*8+i);
            float size=1.02f+.12f*S(a);
            int side=S(a)<0?1:-1;
            alpha=.86f+.14f*S(a);
            var saved=g.Save();
            g.TranslateTransform(dx,dy);g.ScaleTransform(side*size,size);
            Triangle(0xe27632,4,-1,10,1,4,2.5f);
            Triangle(0xf0a324,-4,-1,-10,-3,-5,3.2f);
            Oval(i==2?0xffb15a:0xffde46,0,0,6.2f,5.3f);
            Ring(0xb67425,1.06f,0,0,6.2f,5.3f);
            Oval(0xfff2a9,.9f,2.74f,3.68f,1.95f);
            Leaf(0xffb139,0xc37020,-1.3f,1.4f,-7.6f,-1+3.87f*S(t*15+i),.43f);
            Dot(0x4c3836,2.6f,-.81f,1.13f);
            g.Restore(saved);
        }
    }
    void Notes(float x,float y,double t){
        float origin=Math.Max(-23,Math.Min(23,x));
        for(int i=0;i<4;i++){
            float u=(float)Ease.Fraction(t*.67+i*.25);
            int side=i%2==0?-1:1;
            alpha=(float)Ease.Window(u,0,.15,.78,1);
            float cx=origin+side*(32+17*u+3*S(8*u+t)),cy=y+11-39*u;
            int body=i==1||i==2?0xff8656:i==3?0xad85fa:0x36c4ce;
            int edge=i==1||i==2?0xcb4137:i==3?0x693ab7:0x146d8f;
            var saved=g.Save();
            g.TranslateTransform(cx,cy);g.RotateTransform(side*10+S(t*4+i)*9);
            Begin(0,4);To(0,-6);To(7,-7.3f);
            if(i==0||i==1)To(7,2);
            Border(edge,3.51f);Border(body,2.25f);
            Oval(edge,-2.4f,4,4,3.23f);
            Oval(body,-2.4f,4,3,2.21f);
            Dot(White,-3.2f,3.51f,.75f);
            if(i==0||i==1){
                Oval(edge,4.7f,2.4f,4,3.23f);Oval(body,4.7f,2.4f,3,2.21f);
            }else Dash(body,2.76f,1,-5,6.74f,-3.23f);
            Spark(0xffda45,-6.61f,-4.77f,2.48f,0xc7823d);
            g.Restore(saved);
        }
    }
    void Mist(double t){
        for(int s=-1;s<=1;s+=2){
            var save=g.Save();
            g.TranslateTransform(s*(37+6*S(t*.84+s)),s*4-2+3.6f*C(t*1.07+s));
            g.ScaleTransform(s,.94f);
            alpha=.86f;
            for(int j=0;j<5;j++){
                float x=-13+j*7+2.14f*S(t+j+s),y=-5*S(j*.79f)+Cos(t+j+s);
                float radius=10+2.71f*Cos(t*.75+j+s);
                MistOval(0x438caf,x,y+1.82f,radius*1.15f,radius*.78f,196);
                MistOval(0xcdf6ff,x,y,radius,radius*.72f,222);
                MistOval(White,x,y-1,radius*.84f,radius*.52f,234);
            }
            Begin(-16,1);Bend(-11,4.6f,-1.7f,6.8f,1.4f,2.4f);
            Bend(4.5f,-1.94f,-1.67f,-4.43f,-3.45f,-1.25f);Border(0x76baca,1.32f,174);
            Begin(3,6.2f);Bend(9.7f,5.9f,16.1f,8.91f,22,3.3f);Border(0xe4bd74,1.12f,172);
            Spark(0xffd163,11.65f,-11+1.52f*S(t*2+s),3.38f);
            Dot(0x84d7f1,-13,-12.77f+3*C(t+s),1.74f);
            g.Restore(save);
        }
    }
    void Meadow(double t){
        for(int s=-1;s<=1;s+=2){
            float x=38*s,y=2.6f;
            Leaf(0x7fdd87,0x38996a,x,y,x+11*s,y-3,.36f);
            Leaf(0x62d2b0,0x38996a,x,y,x-8*s,y-3,.35f);
            Begin(x,y);Bend(x,y-3,x+s,y-6,x,y-9);Border(0x3b9165,1.73f);
            float fx=x+1.41f*S(t*1.4+s),fy=y-11;
            for(int i=0;i<5;i++){
                double a=i*Ease.Tau/5;
                Dot(s<0?0xff91b5:0xffb150,fx+3*S(a),fy-3*C(a),2.71f);
            }
            Dot(0xfbd758,fx,fy,2.26f);
            Dot(White,fx-.61f,fy-.54f,.86f);
            double phase=t*1.6+s*2.47;
            var save=g.Save();
            g.TranslateTransform(s*(41+7*C(phase)),(float)(-39+14*S(phase)+2*S(phase*4)));
            g.RotateTransform(18*S(phase*1.54));
            float spread=.66f+.34f*C(t*9.1+s);
            for(int k=-1;k<=1;k+=2){
                float size=k*spread;
                Leaf(s<0?0xa880ff:0x4de2e4,0x5d4998,0,0,size*9.3f,-7.39f,.4f*spread);
                Leaf(s<0?0xfd8bc4:0x6995ff,0x5d4998,0,.11f,size*6.64f,5.74f,.52f*spread);
                Dot(White,size*5.74f,-4.03f,1.12f);
                Dash(0x473676,.8f,0,-1.3f,k*2.37f,-5.65f);
            }
            Oval(0x483574,0,.38f,1.39f,3.86f);
            g.Restore(save);
        }
    }

    void Cradle(float y,double t){
        float x=-23+3.7f*S(t*.93),cy=Math.Min(-57,y-44)+3f*C(t*1.43);
        Glow(0xffbc4a,x,cy,19);
        var saved=g.Save();
        g.TranslateTransform(x,cy);
        g.RotateTransform(12*S(t*1.17));
        Begin(-3.9f,-12.1f);Bend(-9.65f,-.59f,.97f,7.78f,11.08f,1.1f);
        Bend(8.45f,15.14f,-9.36f,15.75f,-12.8f,3.2f);
        Bend(-14.22f,-3.8f,-10.73f,-10.4f,-3.9f,-12.1f);Shape(0xffde69,0xc67d3d,1.28f);
        Begin(-8,4.7f);Bend(-6.94f,6.75f,-4.69f,8.27f,-2.7f,8.2f);Border(0xfff6b1,1.56f);
        Five(4.49f,-5.09f,4.45f,.42f,0xffdc62,0xe88628);
        g.Restore(saved);
        float px=x+33,py=cy-13+2.6f*S(t*1.56);
        Begin(x-25,cy+11);Bend(x-14,cy+23,px-24,py-4,px,py);Border(0x7c84db,1.23f,161);
        saved=g.Save();
        g.TranslateTransform(px,py);g.RotateTransform(-15+9*C(t));
        Dot(0x6361d0,0,0,7.27f);Dot(0x9988ff,-.64f,-.94f,6.17f);
        Oval(0xbcebff,-2.3f,-3.51f,2.1f,1.24f);
        Begin(-6.7f,-2.7f);Bend(-24.8f,2.67f,24.8f,2.67f,6.7f,-2.7f);Border(0x64cee6,2);
        g.Restore(saved);
        for(int k=0;k<4;k++){
            float sx=x-24+k*18,sy=cy-12-11*S(k+t*.9);
            Spark(k%2==0?0xffda47:0xc3ebff,sx,sy,2.4f+1.15f*C(k*2+t*2),k%2==0?0xd2923e:0x7797d9);
        }
    }
    void NorthernLights(double t){
        for(int i=0;i<3;i++){
            int c=i==0?0x17d387:i==1?0x319ee5:0x844dff;
            float shift=8*S(t*1.19+i*.53);
            Begin(-48,-73+shift);Bend(-20,-101-shift,16,-88+shift,49,-74-shift);
            Border(c,5,38);Border(c,1.2f,121);
            Spark(c,(i-1)*21+shift,-91+5*S(t+i),1.9f+.65f*S(t+i*1.74));
        }
        for(int s=-1;s<=1;s+=2){
            var saved=g.Save();g.ScaleTransform(s,1);
            float u=6*S(t*1.32+s);
            for(int j=0;j<3;j++){
                float a=j*4.37f,x=34+a;
                int rgb=j==0?0x8763f9:j==1?0x32beef:0x27e4af;
                Begin(x,6-j*4);Bend(x+15+u,-20,x-12+u,-44,x+6,-74+u);
                To(x+12,-86+u);
                Bend(x-6+u,-44,x+26+u,-20,x,6-j*4);Shape(rgb,-1,1,75);
                Begin(x,6-j*4);Bend(x+15+u,-20,x-12+u,-44,x+6,-74+u);
                Border(rgb,1.25f,143);
            }
            for(int j=0;j<4;j++){
                float f=(float)Ease.Fraction(t*.176+j*.25+s*.12);
                float x=42+5*S(7*f+s)+u*.48f;
                alpha=(float)Ease.Window(f,0,.19,.74,1);
                Glow(0x40dfef,x,-79*f,6.96f);
                Spark(0xeaffff,x,-79*f,3.37f+.74f*S(t*2+j),0x458bd8);
            }
            alpha=1;
            g.Restore(saved);
        }
    }
    static readonly PointF[] sky={
        new PointF(-47,-26),new PointF(-57,-43),new PointF(-39,-55),new PointF(-51,-72),
        new PointF(-29,-84),new PointF(-15,-101),new PointF(8,-96),new PointF(24,-105),
        new PointF(46,-82),new PointF(39,-66),new PointF(56,-49),new PointF(43,-35)
    };
    void StarMap(double t){
        float prevX=0,prevY=0;
        for(int i=0;i<sky.Length;i++){
            PointF p=sky[i];
            float x=p.X+2.14f*C(t*.72+i),y=p.Y+2.36f*S(t*.93+i*.61);
            float pulse=.5f+.5f*S(t*1.97-i*.83);
            if(i>0){
                Dash(0x7053d3,1.74f,prevX,prevY,x,y,117);
                Dash(0x64d4f9,.71f,prevX,prevY,x,y,227);
            }
            prevX=x;prevY=y;
            int color=i%3==0?0xffcd4e:i%3==1?0x64eff5:0xad8bfd;
            Glow(color,x,y,8.3f+4*pulse);
            Dot(color,x+6*C(t*.59+i),y+7*S(t*.47+i),.54f+.48f*pulse,213);
            if(i%3==0||i==7)Spark(0xffde64,x,y,4.48f+pulse,0xc47835);
            else{
                Dot(color,x,y,2.43f+pulse);Dot(White,x,y,1.47f);
            }
        }
        float u=(float)Ease.Fraction(t*.28);
        alpha=(float)Ease.Window(u,0,.13,.82,1);
        float cx=36-80*u,cy=-118+u*22;
        Begin(cx,cy);Bend(cx+7,cy-2.42f,cx+14,cy-4.36f,cx+24,cy-5.7f);
        Border(0x9a67ea,3.68f,76);Border(0x4cdeed,1.63f,222);
        Glow(0xffca48,cx,cy,10);Five(cx,cy,5.64f,u*3,0xffe577,0xd78434);
        Dot(White,cx-.58f,cy-.74f,1.23f);
    }
}
#endif
