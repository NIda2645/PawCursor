using System;
using System.Drawing;
using Pocket;

internal sealed partial class Simulation
{
    PetLook dressed;
    CardRestGlow rest;
    bool carry;
    readonly CardTrailRun trail=new();
    CardTrailInk ink;
    Point CurrentPointer=>new((int)Math.Round(cursor.X),(int)Math.Round(cursor.Y));
    internal PetLook Wearing=>dressed;

    // Native colour edits are the template. A card only overlays a matching
    // template, so a deliberate change in the detailed editor always wins.
    void Outfit(in Tick input,in FrameInput f){
        var original=NativeLook.Read(input,role.Id);
        bool editor=stage&&!input.Has(Tick.LocalDesktop);
        if(!editor&&CardCloset.Live!=null)Outfits.Saved[role.Id]=original;
        dressed=editor?original:CardCloset.Display(role.Id,original);
        kitten.CardRider(dressed,f.reduced||editor);
    }
    void AdvanceCompanion(in FrameInput f){
        float u=(float)Zoom;
        bool quiet=stage||f.reset||f.reduced||guide.Alpha!=255||f.menu||f.obscured||
            f.textPointer||f.noPointer||f.dragging||f.precision;
        carry=rest.Hold(role.Id,dressed,kitten.state,time,CurrentPointer,kitten.x,kitten.y,u,
            quiet||f.leftHeld||f.press!=0||f.scroll!=0||f.grab||kitten.pose.shoreSwim>.12,
            role.Spot==Partner.Classic?kitten.path:null,new Size((int)sw,(int)sh));
        if(quiet||role.Fixed||dressed.CardTrail==0){trail.Clear();return;}
        trail.Advance(dressed.CardTrail,time,(float)kitten.x,(float)kitten.y,u,1,kitten.state,false,
            CardTracks.Wake(role.Id,dressed.Buddy,dressed.Myth,kitten.pose));
    }
    void DrawCompanion(Graphics g,in Tick q,double x,double y,float u,ref ImagePlane plane){
        model.CardReduced=q.Has(Tick.Reduce);
        model.CardState=kitten.state;
        model.CardRestWalk=carry;
        model.CardSeconds=kitten.CardSeconds;
        model.DeferCardGlow=false;
        bool fitted=!stage&&Cat.CardShapeKey(role.Id,dressed)!=0;
        model.CardAccentRoom=fitted?
            new RectangleF((float)-x/u,(float)-y/u,(float)sw/u,(float)sh/u):RectangleF.Empty;
        model.CardSmartTip=!stage&&guide.KeepClear&&!q.Has(Tick.NoPointer)?
            new V((cursor.X-x)/u,(cursor.Y-y)/u,1):default;
        var p=kitten.pose;
        if(!stage&&!model.CardReduced&&kitten.state is "idle" or "sit")
            CardManner.Idle(ref p,dressed.Mark,time);
        model.Draw(g,role.Id,p,time);
        if(!fitted)return;
        // The mask excludes transient glow and particles. Shift the borrowed
        // plane at an edge, without changing the pursuit target or momentum.
        var bounds=model.MythLimits(x,y,u,new Size((int)sw,(int)sh));
        plane.Left+=Math.Max(0,1-bounds.Left)-Math.Max(0,bounds.Right-sw+1);
        plane.Top+=Math.Max(0,1-bounds.Top)-Math.Max(0,bounds.Bottom-sh+1);
    }

    // Reuse the rear plane already used by the two-character mode. Trails
    // do not enlarge the pet surface or allocate a desktop-sized window.
    bool DrawTrail(double scale,ref ImagePlane plane){
        if(stage||role.Kind!=Partner.Cat||trail.Count==0)return false;
        var b=trail.Bounds(512,new Rectangle(0,0,(int)sw,(int)sh));
        if(b.IsEmpty||b.Width<=0||b.Height<=0)return false;
        b.Width=((b.Width+63)/64)*64;
        b.Height=((b.Height+63)/64)*64;
        var g=back.Begin(b,scale,out plane);
        g.ResetTransform();g.ScaleTransform((float)scale,(float)scale);
        using var basis=g.Transform;
        trail.Render(g,ink??=new CardTrailInk(),b,time,CurrentPointer,1,basis,desktop:true);
        return true;
    }
}
