#if PAW_CARD_LAB
using System;
using System.IO;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

// A portable profile owns a random integrity key and its latest grant receipt.
// Catch edits to counters, deleting just the clock file and replaying a prior
// checkpoint. A whole-profile restore is intentionally still possible. This
// is not a server ledger and cannot authenticate a client under hostile control.
internal sealed class PackJournal
{
    readonly string main,receipt;
    byte[] key;
    string prefix,latest;
    bool repair;
    internal PackJournal(string folder){
        main=Path.Combine(folder,"companion-packs.v1");
        receipt=Path.Combine(folder,"companion-packs.receipt");
    }
    static string ReadSmall(string path){
        try{
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(file.Length==0||file.Length>1024)throw new InvalidDataException("卡包进度长度异常");
                using(var reader=new StreamReader(file))return reader.ReadToEnd().Trim();
            }
        }catch(FileNotFoundException){return null;}
        catch(DirectoryNotFoundException){return null;}
    }
    string Tag(string row){
        using(var mac=new HMACSHA256(key))
            return Convert.ToBase64String(mac.ComputeHash(Encoding.UTF8.GetBytes(row)));
    }
    string Verify(string signed,out int issued){
        int cut=signed.LastIndexOf('|');
        if(key==null||cut<1||!signed.StartsWith("PCD2|",StringComparison.Ordinal)
            ||!string.Equals(Tag(signed.Substring(0,cut)),signed.Substring(cut+1),StringComparison.Ordinal))
            throw new InvalidDataException("卡包进度校验失败");
        string row=signed.Substring(0,cut);
        var parts=row.Split('|');
        if(parts.Length!=6||!int.TryParse(parts[4],NumberStyles.None,CultureInfo.InvariantCulture,out issued))
            throw new InvalidDataException("卡包记录不完整");
        return row;
    }
    internal string Read(){
        string aux=ReadSmall(receipt),plain=ReadSmall(main);
        key=null;prefix=latest=null;repair=false;
        int previous=0,count;
        string backup=null;
        if(aux!=null){
            string[] a=aux.Split(new[]{'|'},3);
            if(a.Length<2||a[0]!="PCR1")throw new InvalidDataException("卡包凭据不完整");
            try{key=Convert.FromBase64String(a[1]);}
            catch(FormatException){throw new InvalidDataException("卡包凭据格式错误");}
            if(key.Length!=32)throw new InvalidDataException("卡包凭据长度异常");
            prefix="PCR1|"+a[1]+"|";
            if(a.Length==3&&a[2].Length>0){
                latest=a[2];
                backup=Verify(latest,out previous);
            }
        }
        if(plain==null)return backup;
        if(plain.StartsWith("PCD1|",StringComparison.Ordinal)){
            if(backup!=null&&plain.Split('|').Length==6)return backup;
            return plain;
        }
        string row=Verify(plain,out count);
        if(count<previous)return backup;
        repair=count>previous;
        return row;
    }
    internal void Write(string row,bool legacy,bool grant){
        if(legacy){Roster.AtomicWrite(main,row);return;}
        if(key==null){
            byte[] bytes=new byte[32];
            using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);
            string seed="PCR1|"+Convert.ToBase64String(bytes)+"|";
            Roster.AtomicWrite(receipt,seed);
            key=bytes;prefix=seed;
        }
        string signed=row+"|"+Tag(row);
        // Commit the authoritative record first. A locked primary must never
        // leave a new award in the secondary, and a failed mirror write must
        // never cause a second award on the next pulse.
        Roster.AtomicWrite(main,signed);
        if(grant||repair||latest==null){
            repair=true;
            try{
                Roster.AtomicWrite(receipt,prefix+signed);
                latest=signed;repair=false;
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
    }
}
#endif
