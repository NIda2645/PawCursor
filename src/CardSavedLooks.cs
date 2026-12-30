#if PAW_CARD_LAB
using System;
using System.IO;
using System.Text;
using System.Globalization;
using System.Collections.Generic;

// Explicitly saved try-ons are recipes. Never persist an unlocked model,
// a bitmap or a second wardrobe here. Resolve the companion and check each
// piece against the current catalogue again before it can be worn.
internal sealed class CardSavedLooks
{
    internal sealed class Recipe
    {
        internal readonly string Key,Title;
        internal readonly int Style,Number,Seed;
        internal readonly int[] Pieces;
        internal string Plate {get{return Key+"/"+Style;}}
        internal Recipe(PetCard who,PetLook outfit){
            Key=who.Key;Title=who.Name;Style=who.Style;Number=who.Number;Seed=who.Seed;
            Pieces=new int[Rewards.Slots.Length];
            for(int i=0;i<Pieces.Length;i++)Pieces[i]=Rewards.Wearing(outfit,Rewards.Slots[i]);
        }
        internal Recipe(string text){
            var fields=text.Split('|');
            if(fields.Length!=5+Rewards.Slots.Length)throw new FormatException();
            Key=Decode(fields[0]);Title=Decode(fields[1]);Style=Int(fields[2]);
            Number=Int(fields[3]);Seed=Int(fields[4]);
            if(Key.Length==0||Title.Length==0||Style<0||Number< -1||Seed<0)throw new FormatException();
            Pieces=new int[Rewards.Slots.Length];
            for(int i=0;i<Pieces.Length;i++){
                Pieces[i]=Int(fields[5+i]);
                if(Pieces[i]<0||Pieces[i]>255)throw new FormatException();
            }
        }
        static int Int(string text){return int.Parse(text,CultureInfo.InvariantCulture);}
        static string Decode(string text){return Encoding.UTF8.GetString(Convert.FromBase64String(text));}
        static string Encode(string text){return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));}
        internal string Line(){
            var data=new StringBuilder(Encode(Key)+"|"+Encode(Title)+"|"+Style+"|"+
                Number.ToString(CultureInfo.InvariantCulture)+"|"+Seed.ToString(CultureInfo.InvariantCulture));
            foreach(int part in Pieces)data.Append('|').Append(part);
            return data.ToString();
        }
        internal PetCard Partner(CardBook book){
            if(Number<0){
                int id=Rewards.ResolveKey(Key);
                return Style==0&&id>=0&&id<Cat.CoatCount?PetCard.Native(id):null;
            }
            if(Number>0){
                if(Number>book.Cards.Count||!book.Visible(Number-1))return null;
                var own=book.Cards[Number-1];
                return own.IsMount&&own.Seed==Seed&&own.Plate==Plate?own:null;
            }
            // A saved preview follows the first real copy. Opening more
            // packs later must not silently swap it for a newer individual.
            string plate=Plate;
            if(book.Known.Contains(plate)){
                foreach(var owned in book.Cards)
                    if(owned.IsMount&&owned.Plate==plate&&book.Visible(owned.Number-1))return owned;
            }
            var e=book.Entries.Find(item=>item.Plate==plate);
            return e!=null&&!Rewards.Item(e.Kind)&&e.Kind!=RewardKind.Figure?e.Sample():null;
        }
        internal bool Matches(CardBook book,PetCard who,PetLook outfit){
            if(Key!=who.Key||Style!=who.Style)return false;
            if(Number==0){
                if(who.Number!=0&&Partner(book)!=who)return false;
            }else if(Number!=who.Number||Seed!=who.Seed)return false;
            for(int i=0;i<Pieces.Length;i++)
                if(Pieces[i]!=Rewards.Wearing(outfit,Rewards.Slots[i]))return false;
            return true;
        }
        internal bool Fit(CardBook book,out PetCard who,out PetLook look,out int missing,out int first){
            missing=0;first=-1;look=new PetLook();
            who=Partner(book);
            if(who==null||!who.Resolve(out look))return false;
            if(who.Trial)missing++;
            for(int i=0;i<Pieces.Length;i++){
                var kind=Rewards.Slots[i];
                int n=Pieces[i];
                if(n==Rewards.Wearing(look,kind))continue;
                if(n>0){
                    if(!Rewards.Valid(kind,n)||!Rewards.Supports(kind,n,who.Id,look))return false;
                    if(!book.Unlocked(kind,n)){missing++;if(first<0)first=i;}
                }
                Rewards.Wear(ref look,kind,n);
            }
            return Rewards.ValidLook(who.Id,look);
        }
    }

    readonly string file;
    internal readonly List<Recipe> Items=new List<Recipe>();
    internal bool Recovered,Unavailable;

    enum ReadState { Missing, Valid, Invalid, Blocked }
    internal CardSavedLooks(string folder){
        file=Path.Combine(folder,"looks.v1");
        var primary=Read(file);
        if(primary==ReadState.Valid)return;
        // A temporarily inaccessible primary can be newer than the backup.
        // Leave it untouched and retry when the album is next opened.
        if(primary==ReadState.Blocked){Unavailable=true;return;}
        var backup=Read(file+".bak");
        if(backup==ReadState.Valid)Recovered=true;
        else Unavailable=primary!=ReadState.Missing||backup!=ReadState.Missing;
    }
    ReadState Read(string source){
        try{
            var lines=File.ReadAllLines(source);
            if(lines.Length==0||lines[0]!="PL01|"+(lines.Length-1))return ReadState.Invalid;
            var list=new List<Recipe>();
            for(int i=1;i<lines.Length;i++)list.Add(new Recipe(lines[i]));
            Items.AddRange(list);
            return ReadState.Valid;
        }catch(FileNotFoundException){return ReadState.Missing;}
        catch(DirectoryNotFoundException){return ReadState.Missing;}
        catch(IOException){return ReadState.Blocked;}
        catch(UnauthorizedAccessException){return ReadState.Blocked;}
        catch(FormatException){return ReadState.Invalid;}
        catch(OverflowException){return ReadState.Invalid;}
    }
    void Persist(){
        if(Unavailable)throw new IOException("Saved looks are unavailable.");
        string folder=Path.GetDirectoryName(file);
        Directory.CreateDirectory(folder);
        string temp=Path.Combine(folder,Path.GetRandomFileName());
        try{
            using(var writer=new StreamWriter(temp,false,new UTF8Encoding(false))){
                writer.WriteLine("PL01|"+Items.Count);
                foreach(var recipe in Items)writer.WriteLine(recipe.Line());
            }
            if(File.Exists(file)){
                string backup=Recovered?file+".broken-"+DateTime.UtcNow.Ticks:file+".bak";
                File.Replace(temp,file,backup);
            }else File.Move(temp,file);
            Recovered=false;
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    internal int Locate(CardBook book,PetCard who,PetLook outfit){
        return Items.FindIndex(item=>item.Matches(book,who,outfit));
    }
    internal void Keep(CardBook book,PetCard who,PetLook outfit){
        if(Locate(book,who,outfit)>=0)return;
        var recipe=new Recipe(who,outfit);
        PetCard checkedWho;PetLook checkedLook;int missing,first;
        if(!recipe.Fit(book,out checkedWho,out checkedLook,out missing,out first))
            throw new ArgumentException("Invalid companion outfit");
        Items.Insert(0,recipe);
        try{Persist();}catch{Items.RemoveAt(0);throw;}
    }
    internal void Remove(int index){
        var item=Items[index];
        Items.RemoveAt(index);
        try{Persist();}catch{Items.Insert(index,item);throw;}
    }
}
#endif
