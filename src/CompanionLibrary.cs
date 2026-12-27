#if PAW_PACKS
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// A .paw file is the unit of installation and removal. Its stable key is also
// the local filename. A verified copy survives torn writes, never an uninstall.
internal sealed class CompanionLibrary
{
    internal readonly string Folder;
    readonly string verified;
    readonly object gate=new object();
    internal CompanionLibrary(string folder)
    {
        Folder=Path.GetFullPath(folder);
        verified=Path.Combine(Folder,".verified");
    }
    static void Ensure(string directory)
    {
        Directory.CreateDirectory(directory);
        if((File.GetAttributes(directory)&FileAttributes.ReparsePoint)!=0)
            throw new InvalidDataException("Invalid companion directory.");
    }
    internal void Prepare(){Ensure(Folder);Ensure(verified);}
    static void Write(string path,byte[] data)
    {
        string temp=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".partial");
        try
        {
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            {
                output.Write(data,0,data.Length);
                output.Flush(true);
            }
            if(File.Exists(path))File.Replace(temp,path,null);
            else File.Move(temp,path);
        }
        finally{if(File.Exists(temp))File.Delete(temp);}
    }
    static void Require(bool ok,string reason){if(!ok)throw new InvalidDataException(reason);}
    static CompanionPack At(string path,string key)
    {
        if(!File.Exists(path))return null;
        var record=CompanionPack.Parse(CompanionPack.ReadFile(path));
        Require(record.Key==key,"Companion identity mismatch.");
        return record;
    }
    static bool Expected(Exception e){
        return e is IOException || e is InvalidDataException || e is UnauthorizedAccessException ||
            e is CryptographicException || e is ArgumentException || e is TypeInitializationException ||
            e is DllNotFoundException || e is EntryPointNotFoundException || e is BadImageFormatException;
    }
    static void CheckRevision(CompanionPack prior,CompanionPack next)
    {
        if(prior==null)return;
        Require(prior.Key==next.Key && prior.Model.Kind==next.Model.Kind && prior.Family==next.Family,
            "An existing identity cannot switch species.");
        Require(next.Revision>prior.Revision || next.Digest==prior.Digest,"Stale or conflicting companion revision.");
    }
    internal static string VoiceHash(byte[] call)
    {
        using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(call));
    }
    static void CheckGroup(CompanionPack model,ICollection<CompanionPack> rows)
    {
        if(model.Family=="")return;
        string hash=VoiceHash(model.Call);
#if PAW_SPLIT
        Require(!MediaStore.KnownVoice(hash.Replace("-","")),"A new species needs a distinct call.");
#endif
        foreach(var row in rows)
        {
            if(row.Key==model.Key)continue;
            if(row.Family==model.Family)
                Require(row.Chinese==model.Chinese && row.English==model.English && row.Model.Kind==model.Model.Kind,
                    "Conflicting companion family.");
            else if(row.Call!=null){
                Require(VoiceHash(row.Call)!=hash,"A new species needs its own voice.");
            }
        }
    }
    static bool ValidFileName(string key)
    {
        if(key.Length<3||key.Length>49)return false;
        int n=0;
        foreach(char c in key)
        {
            if(c=='.')n++;
            else if(!((c>='a'&&c<='z')||(c>='0'&&c<='9')||c=='-'))return false;
        }
        return n==1 && !key.StartsWith(".") && !key.EndsWith(".");
    }
    internal CompanionPack Import(string source)
    {
        lock(gate)
        {
            Prepare();
            Require(String.Equals(Path.GetExtension(source),".paw",StringComparison.OrdinalIgnoreCase),"Expected .paw file.");
            byte[] data=CompanionPack.ReadFile(source);
            var item=CompanionPack.Parse(data);
            string path=Path.Combine(Folder,item.Key+".paw");
            var snapshot=Scan();
            int existing;
            if(snapshot.Ids.TryGetValue(item.Key,out existing))
                CheckRevision(snapshot.Extras[existing-PawCatalog.BuiltInCount],item);
            else Require(snapshot.Extras.Length<PawCatalog.MaxExternal,"Companion limit.");
            string backup=Path.Combine(verified,item.Key+".verified");
            CompanionPack saved=null;
            try{saved=At(backup,item.Key);}catch(Exception e){if(!Expected(e))throw;}
            CheckRevision(saved,item);
            CheckGroup(item,snapshot.Extras);
            Write(path,data);
            return item;
        }
    }
    // Called off the UI thread after a burst of filesystem changes. Revisions
    // with the same key do not affect any other role or user settings.
    internal PawCatalog.Snapshot Scan()
    {
        lock(gate)
        {
            Prepare();
            var paths=new List<string>();
            foreach(string f in Directory.EnumerateFiles(Folder,"*.paw",SearchOption.TopDirectoryOnly))
            {
                if(paths.Count==512)throw new InvalidDataException("Too many files in the companion directory.");
                if(String.Equals(Path.GetExtension(f),".paw",StringComparison.OrdinalIgnoreCase))paths.Add(f);
            }
            paths.Sort(StringComparer.Ordinal);
            int faults=0;
            string error=null;
            var rows=new List<CompanionPack>();
            var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(string file in paths)
            {
                string key=Path.GetFileNameWithoutExtension(file);
                if(!ValidFileName(key)||!ids.Add(key)||rows.Count>=PawCatalog.MaxExternal)
                {
                    faults++;error="Check companion filenames and the collection limit.";continue;
                }
                string cache=Path.Combine(verified,key+".verified");
                CompanionPack old=null;
                try{old=At(cache,key);}catch(Exception e){if(!Expected(e))throw;}
                try
                {
                    byte[] data=CompanionPack.ReadFile(file);
                    var item=CompanionPack.Parse(data);
                    Require(item.Key==key,"Companion filename and identity do not match.");
                    CheckRevision(old,item);
                    CheckGroup(item,rows);
                    if(old==null||item.Digest!=old.Digest)Write(cache,data);
                    rows.Add(item);
                }
                catch(Exception e)
                {
                    if(!Expected(e))throw;
                    faults++;
                    error=key+" · "+e.Message;
                    if(old!=null)
                    {
                        try{CheckGroup(old,rows);rows.Add(old);}
                        catch(InvalidDataException){/* Isolate a broken family, keep the rest. */}
                    }
                }
            }
            return new PawCatalog.Snapshot(rows,faults,error);
        }
    }
}
#endif
