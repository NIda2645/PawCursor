#include "paw.hpp"
#include <X11/extensions/shape.h>

namespace paw {
namespace {
void expect(App& a,bool ok,const char* what) {
    if(!ok){a.failed=true;g_printerr("FAIL [%s] %s\n",a.mode.c_str(),what);}
}
void snapshot(App& a,GtkWidget* w,string name) {
    if(!w || !gtk_widget_get_mapped(w)){expect(a,false,"snapshot target not mapped");return;}
    gtk_container_check_resize(GTK_CONTAINER(w));
    int width=gtk_widget_get_allocated_width(w),height=gtk_widget_get_allocated_height(w);
    cairo_surface_t* surface=cairo_image_surface_create(CAIRO_FORMAT_ARGB32,width,height);
    auto cr=cairo_create(surface);
    gtk_widget_draw(w,cr);
    cairo_destroy(cr);
    cairo_surface_flush(surface);
    auto data=cairo_image_surface_get_data(surface);
    int stride=cairo_image_surface_get_stride(surface),visible=0;
    if(data)for(int y=0;y<height;y+=8)for(int x=0;x<width;x+=8)
        if(data[y*stride+x*4+3]>96)++visible;
    expect(a,visible>12,"preview image contains visible pixels");
    auto result=cairo_surface_write_to_png(surface,(a.qa+"/"+name+".png").c_str());
    cairo_surface_destroy(surface);
    expect(a,result==CAIRO_STATUS_SUCCESS,"write studio preview");
}
bool transparent_to_input(GtkWidget* w) {
    if(!w || !gtk_widget_get_mapped(w))return false;
    auto window=gtk_widget_get_window(w);
    if(!gdk_window_get_pass_through(window))return false;
    if(!GDK_IS_X11_WINDOW(window))return true;
    int count=-1,order=0;
    auto areas=XShapeGetRectangles(GDK_WINDOW_XDISPLAY(window),GDK_WINDOW_XID(window),
                                    ShapeInput,&count,&order);
    if(areas)XFree(areas);
    return count==0;
}
bool has_pixels(Plane p) {
    if(!p.pixels || p.stride<4*p.w || p.h<=0)return false;
    for(int y=0;y<p.h;y+=3)for(int x=0;x<p.w;x+=3)if(p.pixels[y*p.stride+4*x+3]>90)return true;
    return false;
}
void legacy_settings(App& a) {
    string dir=a.qa+"/legacy";
    const char* ini="[studio]\nactive=0\nlanguage=4\ndistance=2\nfind_space=1\n"
        "[pets]\nindex=13\nspot=4\nvolume=61\nx=3271\ny=7542\n"
        "[previous]\nkind=1\nindex=22\n"
        "[looks]\n34=1;0;\n77=0;0;0;0;1;0;0;0;0;0;0;0;0;\n";
    expect(a,!g_mkdir_with_parents(dir.c_str(),0700) &&
           g_file_set_contents((dir+"/settings.ini").c_str(),ini,-1,nullptr),"legacy fixture");
    Settings s;
    s.load(dir);
    expect(a,a.res.load_catalog(s) && s.looks.empty(),"invalid partial and transparent looks ignored");
    expect(a,s.current().index==cameo && s.current().spot==4 && s.lang==4 &&
           std::abs(s.current().x-.3271)<.0001 && s.gain[Cats]==61 && s.outline && s.distance==2 &&
           s.find_space && s.has_previous && s.previous.art()==24,"2.2 settings migration");
}
void check_voice(App& a) {
    int before=a.audio.waves();
    gtk_button_clicked(GTK_BUTTON(a.ui->voice));
    expect(a,a.request.action==test_voice && (a.picture.sounds&WavVoice) &&
           a.picture.wav_length>44 && a.audio.waves()==before+1,"selected partner test WAV");
    a.mute();
    int requests=a.audio.requests();
    a.action=test_voice;
    a.advance(true);
    expect(a,!(a.picture.sounds&~StopVoice) && !a.picture.wav_length &&
           a.audio.requests()==requests && !gtk_widget_get_sensitive(a.ui->voice),"mute test and no stale wave");
    a.mute();
}
void run(App& a,int step) {
    auto& ui=*a.ui;
    auto& d=*a.desk;
    switch(step) {
    case 0:
        expect(a,a.preview && a.frames>0 && has_pixels(a.picture.front),"first native preview");
        if(env("PAW_REQUIRE_HIDPI"))
            expect(a,a.request.scale==2 && a.picture.front.w==2*a.request.width,"HiDPI preview");
        expect(a,!a.prefs.find_space && !a.prefs.reduced && a.prefs.distance==0,"private by default");
        expect(a,!d.wayland || !d.can_sample(),"no capture in Wayland or XWayland");
        expect(a,a.res.styles.size()==127 && a.res.groups.size()>=14,"group and style coverage");
        snapshot(a,ui.win,"partners");
        legacy_settings(a);
        for(int id=0;id<count[Cats];id++){
            auto& group=a.res.groups[a.res.group_of[id]];
            auto& set=group.lines[a.res.line_of[id]].ids;
            expect(a,std::find(set.begin(),set.end(),id)!=set.end(),"all presets reachable from gallery");
            for(int j=0;j<13;j++)expect(a,*a.move(Pick{Cats,id},j),"animal action label");
        }
        for(int kind=0;kind<4;++kind)for(int mode=0;mode<7;++mode) {
            Pick p{kind};p.choose_spot(mode);
            expect(a,p.choice()==mode && p.spot==(mode==6?-2:mode-1),"picker mode mapping");
        }
        ui.select(Cats,panda);
        break;
    case 1:
        // Also exercise a quiet interval after selecting the red panda.
        for(int i=0;i<43;++i){a.last=now()-.05;a.advance(true);}
        snapshot(a,ui.win,"studio");
        ui.page=1;ui.view();
        ui.pose(3);
        expect(a,a.request.action==4 && a.request.id==panda,"red panda chirp");
        break;
    case 2:
        snapshot(a,ui.win,"actions");
        a.mute();
        expect(a,a.prefs.muted && !gtk_widget_get_sensitive(ui.gain),"global mute");
        a.mute();
        gtk_range_set_value(GTK_RANGE(ui.gain),42);
        expect(a,a.prefs.gain[Cats]==42,"volume");
        a.inside=true;a.pointer={160,140};a.held=1;a.react(1,0);a.advance(true);
        expect(a,(a.request.flags&LeftHeld) && !(a.request.flags&Drag),"press before movement");
        a.pointer.x+=33;a.advance(true);
        expect(a,(a.request.flags&Drag) && (a.request.flags&LeftHeld),"drag without delay");
        a.held=0;
        expect(a,a.advance() && !(a.request.flags&(Drag|LeftHeld)),"release at same position");
        ui.page=2;ui.view();
        expect(a,a.res.custom(a.res.root+"toy-3.png",a.qa+"/toy.png"),"custom toy decode");
        a.prefs.toy=1;
        a.inside=true;a.pointer={120,145};
        a.react(1,-120);a.advance(true);
        expect(a,a.request.buttons==1 && a.request.scroll==-120 && d.toy==1,"pointer and wheel");
        break;
    case 3:
        snapshot(a,ui.win,"toys");
        a.prefs.lang=2;
        ui.page=0; ui.build();
        ui.select(Cats,cameo);
        break;
    case 4:
        for(int i=0;i<43;++i){a.last=now()-.05;a.advance(true);}
        snapshot(a,ui.win,"cameo");
        ui.select(Bubu,22);
        break;
    case 5:
        expect(a,a.request.kind==Bubu && a.request.id==24,"Bubu gallery addresses");
        snapshot(a,ui.win,"bubu");
        ui.select(Balls,15);
        break;
    case 6:
        expect(a,a.request.kind==Balls && a.request.id==40,"five balls");
        snapshot(a,ui.win,"balls");
        a.draft.spot=4; a.draft.x=.28; a.draft.y=.63;
        ui.page=3; ui.view();
        break;
    case 7:
        snapshot(a,ui.win,"settings");
        ui.page=0;ui.select(Duo,0);
        break;
    case 8:
        snapshot(a,ui.win,"duo");
        gtk_button_clicked(GTK_BUTTON(ui.main_button));
        break;
    case 9:
        expect(a,!a.preview && a.prefs.active==Duo && has_pixels(a.picture.front),"apply partner");
        if(d.mini()) {
            snapshot(a,ui.mini,"mini");
            expect(a,!d.watching,"window only input");
        } else {
            expect(a,has_pixels(a.picture.back),"two independent desktop planes");
            if(env("PAW_REQUIRE_HIDPI"))
                expect(a,a.request.scale==2 && a.picture.back.w==int(2*a.picture.back.width),"HiDPI desktop");
            if(d.x11) {
                expect(a,transparent_to_input(d.planes[1]) && transparent_to_input(d.planes[0]),
                       "empty X input shapes for BOTH partners");
                expect(a,d.raw || d.xi<0,"XI2 events");
            }
            if(d.layer) {
                expect(a,transparent_to_input(d.sheet),"transparent Wayland input");
                expect(a,gtk_widget_get_allocated_width(d.sheet)>=d.bounds.width-2,"full layer width");
                snapshot(a,d.sheet,"layer");
            }
            if(d.wayland) {
                d.signal("oops");
                expect(a,!d.bridge,"invalid bridge data");
                d.signal("404,299,0");
                d.signal("422,300,1");
                a.advance(true);
                expect(a,d.bridge && a.request.x==422-d.bounds.x && a.request.buttons==1,
                       "Wayland pointer injection from optional extension");
            }
        }
        a.save();
        {
            Settings loaded;
            loaded.load(a.prefs.dir);
            expect(a,loaded.active==Duo && loaded.has_previous && loaded.gain[Cats]==42 &&
                   loaded.lang==2 && loaded.toy==1,"settings round trip");
            loaded.dir=a.qa+"/placement";
            loaded.slots[Cats].spot=-2;loaded.slots[Duo].spot=4;
            loaded.distance=2;loaded.find_space=true;loaded.reduced=true;
            expect(a,loaded.save(),"save modes");
            Settings restored;
            restored.load(loaded.dir);
            expect(a,restored.slots[Cats].spot==-2 && restored.slots[Duo].spot==4 &&
                   restored.find_space && restored.reduced && restored.distance==2,"restore modes");
        }
        a.pause(true);
        expect(a,!d.watching && !d.bridge && !a.advance(true),"pause removes tracking");
        a.pause(false);a.back();
        break;
    case 10:
        expect(a,a.prefs.active==Cats && a.prefs.previous.kind==Duo,"previous");
        if(d.x11)expect(a,transparent_to_input(d.planes[2]),"pass through toy");
        if(!d.mini()) {
            auto p=a.prefs.slots[Bubu];p.spot=4;p.x=.32;p.y=.68;
            a.prefs.choose(p);a.close();
            expect(a,a.request.spot==4 && !d.watching,"fixed desktop location");
        }
        a.prefs.windowed=true;
        a.close();
        break;
    case 11:
        expect(a,ui.mini && gtk_widget_get_mapped(ui.mini) && (a.request.flags&Stage),"window fallback");
        a.open();
        ui.page=3;ui.select(Cats,panda);
        break;
    case 12:
        snapshot(a,ui.win,"window-settings");
        expect(a,a.frames>18 && a.audio.requests()>0,"native sound playback requested");
        if(env("PAW_REQUIRE_SOUND"))expect(a,a.audio.written()>0,"PCM data reached the sound server");
        for(int k=0;k<4;k++)for(int i=0;i<count[k];++i){
            a.draft=Pick{k,i};a.reset=true;
            expect(a,a.advance(true) && has_pixels(a.picture.front),"render each selectable partner");
        }
        a.prefs.windowed=false;
        ui.page=3;ui.select(Cats,panda);
        break;
    case 13:
        snapshot(a,ui.win,"smart");
        ui.page=0;ui.section=1;ui.select(Cats,34);
        break;
    case 14: {
        auto initial=ui.current_look(),changed=initial;
        changed[0]=a.res.styles.at(34).patterns.at(1);
        changed[1]=1;changed[4]=int32_t(0xff36ab83);changed[12]=int32_t(0xffc28ad8);
        ui.edit(changed);
        expect(a,(a.request.flags&HasLook) && a.request.look[0]==changed &&
               !a.prefs.looks.count(34),"draft hamster pattern and long hair");
        ui.restore(false);
        expect(a,ui.current_look()==initial && !(a.request.flags&HasLook),"undo back to native pattern");
        ui.restore(true);
        expect(a,ui.current_look()==changed,"redo look");
        check_voice(a);
        break;
    }
    case 15:
        snapshot(a,ui.win,"hamster");
        a.close(false);
        expect(a,!a.prefs.looks.count(34),"cancel look");
        a.open();ui.section=2;ui.select(Cats,75);
        break;
    case 16: {
        ui.section=2;
        auto v=ui.current_look();
        v[2]=3;v[3]=1;v[10]=int32_t(0xffce5b41);v[11]=int32_t(0xff45858d);
        a.outline=false;
        ui.edit(v);
        expect(a,a.request.look[0]==v && (a.request.flags&NoOutline) &&
               a.prefs.outline && a.prefs.looks.empty(),"clothes and outline preview");
        check_voice(a);
        break;
    }
    case 17: {
        snapshot(a,ui.win,"accessories");
        ui.section=0;ui.select(Balls,0);
        auto one=ui.current_look();
        one[4]=int32_t(0xff14788a);one[3]=2;
        ui.edit(one);
        ui.select(Balls,4);
        auto five=ui.current_look();
        five[2]=1;
        ui.edit(five);
        ui.select(Balls,15);
        a.advance(true);
        expect(a,a.request.id==40 && (a.request.flags&HasLook) && a.request.look[0]==one &&
               a.request.look[1]==Look{} && a.request.look[4]==five,"independent styles on five-ball stage");
        ui.select(Bubu,22);
        auto bubu=ui.current_look();
        bubu[0]=7;bubu[12]=int32_t(0xff66aabb);
        ui.edit(bubu);
        expect(a,a.fitting.count(280) && a.request.look[0]==bubu && a.request.look[4]==Look{},"Bubu artwork id");
        ui.select(Cats,80);
        ui.page=1;ui.view();
        check_voice(a);
        break;
    }
    case 18: {
        snapshot(a,ui.win,"duck-actions");
        ui.page=0;ui.select(Cats,75);
        a.close(true);
        a.save();
        Settings loaded;
        loaded.load(a.prefs.dir);
        expect(a,a.res.load_catalog(loaded) && loaded.looks.size()==4 && loaded.looks==a.prefs.looks &&
               !loaded.outline && loaded.current().art()==75,"apply and reload all edited looks");
        a.open();ui.page=0;ui.select(Cats,88);
        break;
    }
    case 19:
        snapshot(a,ui.win,"crow");
        g_print("Native check %s: x11=%d wayland=%d layer=%d frames=%d audio=%d/%d\n",
            a.failed?"FAILED":"passed",d.x11,d.wayland,d.layer,a.frames,a.audio.written(),a.audio.requests());
        break;
    }
}
// Schedule the next capture from the end of each step. A periodic timer
// can be due again before GTK has allocated newly selected controls.
gboolean next_capture(gpointer data) {
    auto& a=*static_cast<App*>(data);
    static int step=0;
    run(a,step++);
    if(a.failed || step>19)a.quit();
    else g_timeout_add(360,next_capture,data);
    return G_SOURCE_REMOVE;
}
}
void App::smoke() {
    prefs=Settings{};
    prefs.lang=0;
    prefs.dir=qa+"/settings";
    open();
    g_timeout_add(360,next_capture,this);
}
}
