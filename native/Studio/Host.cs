using System;

[Flags]
internal enum HostCommand
{
    Close=1, Settings=2, Move=4, AppUpdate=8, CompanionUpdate=16, SaveUpdate=32,
    Outline=64, Motion=128, Apply=256, ShowStudio=512, SavePhoto=1024, NewPack=2048, RotationReady=4096
}

internal sealed class UpdatePreferences
{
    internal bool Automatic=true,Saved=true;
    internal int Source,Region;
    internal int Preferred=>Source is 1 or 2?Source:Region;
}

// Surface actions are consumed by the native event handler on its main thread.
internal sealed class StudioWindow
{
    internal readonly UpdatePreferences UpdateOptions=new();
    internal HostCommand Commands;
    internal void HidePanel()=>Commands|=HostCommand.Close;
    internal void HomeDrag()=>Commands|=HostCommand.Move;
    internal void HomeOption(string op)=>Commands|=op switch{
        "bodyOutline"=>HostCommand.Outline,"reduce"=>HostCommand.Motion,"settings"=>HostCommand.Settings,
        _=>(HostCommand)0
    };
    internal void ResolveOptions(bool commit,bool stay){if(commit||!stay)Commands|=HostCommand.Settings;}
    internal void CheckForUpdates(bool companions)=>Commands|=companions?HostCommand.CompanionUpdate:HostCommand.AppUpdate;
    internal void UpdateChoice(bool automatic,int source){
        UpdateOptions.Automatic=automatic;UpdateOptions.Source=source;Commands|=HostCommand.SaveUpdate;
    }
}

internal sealed partial class CardRoom
{
    internal void RefreshStyleArt(){ClearStudioThumbs();ClearImages();ClearFlatJackets();}
}
internal sealed partial class Effects
{
    internal void PlayCard(byte[] pcm){Volume=100;playing="card";queued=pcm;}
}
