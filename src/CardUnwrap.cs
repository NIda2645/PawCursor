#if PAW_CARD_LAB
using System;
using System.Drawing;
using System.Drawing.Drawing2D;

internal sealed partial class CardRoom
{
    bool openingWelcome;
    float openingRip,openingTilt;
    string queuedTurn;

    // One continuous motion from the chosen packet to the start of the
    // fan. Keep the cards under the printed wrapper until the seal breaks.
    void Unwrap(Graphics g){
        float u=Sat((now-opened)/.32);
        float fall=(float)Ease.Smooth((u-.19)/.81);
        float cx=164+251*series;
        float cy=341+(float)Math.Sin(now*2.1)*2.2f*(1-fall)+614*fall;
        float cut=(float)Ease.Smooth(u/.22);
        float loose=(float)Ease.Smooth((u-.22)/.67);
        float rip=openingRip+(1-openingRip)*cut;
        float other=(float)Ease.Smooth(u/.8);
        for(int k=0;k<4;k++){
            if(k==series||other>=1)continue;
            float side=k<series?-1:1;
            Packet(g,k,164+251*k+side*23*other,360+526*other,.76f,
                (k-1.5f)*2.1f,false,0);
        }

        if(u>.19f){
            var save=g.Save();
            g.SetClip(R(0,75,W,H-75),CombineMode.Intersect);
            float t=Sat((u-.19f)/.81f),rise=(float)Math.Sin(Math.PI*t);
            float drift=(float)Ease.Smooth((u-.4)/.6);
            float spread=(float)Ease.Smooth((u-.45)/.55);
            float x=cx+(540-cx)*drift,y=365+46*drift-107*rise;
            float size=.64f+.145f*spread;
            float angle=(series<2?1:-1)*5*rise;
            // The first four backs are fully occluded while stacked.
            for(int i=spread==0?4:0;i<5;i++){
                var s=g.Save();
                if(i<4)ExcludeBack(g,x,y+spread*(i-1)*(i-1)*2,angle+spread*(i-1)*10,size);
                g.TranslateTransform(x,y+spread*(i-2)*(i-2)*2);
                g.RotateTransform(angle+spread*(i-2)*10);
                g.ScaleTransform(size,size);g.TranslateTransform(-120,-168);
                DealBack(g,book.Current(i).Edition,i);
                g.Restore(s);
            }
            g.Restore(save);
        }
        if(loose<1||cy<900)
            Packet(g,series,cx,cy,.89f,openingTilt*(1-cut),true,rip,loose);
        if(u>.21f){
            float t=Sat((u-.21f)/.79f);
            float pulse=(float)Math.Sin(Math.PI*t);
            for(int i=0;i<16;i++){
                float side=(i&1)==0?-1:1;
                float x=cx+side*(42+(i*31)%50+(27+(i*17)%63)*t);
                float y=231+(i%3)*4+(75+i%4*19)*t*t-(33+(i*11)%40)*pulse;
                Color color=A(i%3==0?C(0xffb024):mid[series],(int)(218*pulse));
                if(i%4==0)Spark(g,x,y,(4+i%5)*pulse,color);
                else Stroke(g,color,2,P(x,y),P(x+side*(3+i%5)*pulse,y+(i%6-2)*pulse));
            }
        }
    }
}
#endif
