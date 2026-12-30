#if PAW_CARD_LAB
using System;
using System.Collections.Generic;
using System.Drawing;

// GDI+ does not reliably fall back from the CJK UI fonts to Segoe UI Emoji.
// Keep the surrounding text in its original face, also on rotated cards and
// exported photos. The caller owns the font cache for the life of the window.
internal static class CardCaption
{
    static bool Picture(char c){return c>='\ud83c'&&c<='\ud83f';}
    static bool IconAt(string text,int i){
        char c=text[i];
        return Picture(c)||char.IsLowSurrogate(c)&&i>0&&Picture(text[i-1])||
            c=='\u200d'||c=='\ufe0f'||i+1<text.Length&&text[i+1]=='\ufe0f';
    }
    internal static bool HasIcons(string text){
        for(int i=0;i<text.Length;i++)
            if(Picture(text[i])||text[i]=='\ufe0f')return true;
        return false;
    }
    internal static string Compact(string text){
        if(text.Length<=11)return text;
        int end=10;
        if(char.IsHighSurrogate(text[end-1]))end--;
        while(end>0&&(text[end-1]=='\u200d'||text[end]=='\u200d'||text[end]=='\ufe0f')){
            end--;
            if(end>0&&char.IsHighSurrogate(text[end-1]))end--;
        }
        return text.Substring(0,end)+"…";
    }
    struct Run {internal string Text; internal Font Face; internal float Width;}
    internal static void Draw(Graphics g,string value,RectangleF zone,Font normal,Color color,
        int align,Dictionary<int,Font> cache){
        int key=-10000-(int)Math.Round(normal.Size*2);
        Font emoji;
        if(!cache.TryGetValue(key,out emoji))
            cache[key]=emoji=new Font("Segoe UI Emoji",normal.Size,FontStyle.Regular,GraphicsUnit.Pixel);
        using(var fmt=new StringFormat(StringFormat.GenericTypographic))
        using(var ink=new SolidBrush(color)){
            fmt.FormatFlags|=StringFormatFlags.MeasureTrailingSpaces|StringFormatFlags.NoWrap|StringFormatFlags.NoClip;
            fmt.LineAlignment=StringAlignment.Center;
            var runs=new List<Run>(3);
            float width=0;
            for(int i=0;i<value.Length;){
                bool icon=IconAt(value,i);int start=i++;
                while(i<value.Length&&IconAt(value,i)==icon)i++;
                var r=new Run{Text=value.Substring(start,i-start),Face=icon?emoji:normal};
                r.Width=g.MeasureString(r.Text,r.Face,2000,fmt).Width;
                width+=r.Width;runs.Add(r);
            }
            if(width<=0||zone.Width<=0)return;
            float scale=Math.Min(1,zone.Width/width);
            float x=zone.X+(zone.Width-width*scale)*(align==0?.5f:align<0?0:1);
            var state=g.Save();
            try{
                g.TranslateTransform(x,zone.Y+zone.Height*.5f);
                g.ScaleTransform(scale,scale);
                float offset=0;
                foreach(var run in runs){
                    g.DrawString(run.Text,run.Face,ink,new PointF(offset,0),fmt);
                    offset+=run.Width;
                }
            }finally{g.Restore(state);}
        }
    }
}
#endif
