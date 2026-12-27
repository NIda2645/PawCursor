#include "paw.hpp"
#include <functional>
#include <glib/gstdio.h>

namespace paw {
namespace {
using Fn=std::function<void()>;
GtkWidget* css(GtkWidget* w,const char* role) {
    if(role && *role)gtk_style_context_add_class(gtk_widget_get_style_context(w),role);
    return w;
}
GtkWidget* box(bool horizontal=false,int gap=0) {
    return gtk_box_new(horizontal?GTK_ORIENTATION_HORIZONTAL:GTK_ORIENTATION_VERTICAL,gap);
}
GtkWidget* put(GtkWidget* b,GtkWidget* w,bool expand=false) {
    gtk_box_pack_start(GTK_BOX(b),w,expand,TRUE,0);
    return w;
}
GtkWidget* text(const string& s,const char* role="",float align=0) {
    auto w=css(gtk_label_new(s.c_str()),role);
    gtk_label_set_xalign(GTK_LABEL(w),align);
    return w;
}
void label(GtkWidget* w,string s) {gtk_label_set_text(GTK_LABEL(w),s.c_str());}
void crop(GtkWidget* w,int length) {
    gtk_label_set_max_width_chars(GTK_LABEL(w),length);
    gtk_label_set_ellipsize(GTK_LABEL(w),PANGO_ELLIPSIZE_END);
}
GtkWidget* note(string title) {
    auto t=text(title,"help");
    gtk_label_set_line_wrap(GTK_LABEL(t),TRUE);
    gtk_label_set_line_wrap_mode(GTK_LABEL(t),PANGO_WRAP_WORD_CHAR);
    gtk_label_set_max_width_chars(GTK_LABEL(t),48);
    return t;
}
void on(GtkWidget* w,const char* what,Fn fn) {
    // A handler may rebuild the view, disposing its own originating button.
    g_signal_connect_data(w,what,G_CALLBACK(+[](GtkWidget*,gpointer d){
        Fn call=*static_cast<Fn*>(d);
        call();
    }),new Fn(std::move(fn)),[](gpointer d,GClosure*){delete static_cast<Fn*>(d);},GConnectFlags(0));
}
GtkWidget* button(string title,Fn fn,const char* role="") {
    auto w=css(gtk_button_new(),role);
    if(!title.empty())gtk_container_add(GTK_CONTAINER(w),text(title,"",.5));
    on(w,"clicked",std::move(fn));
    return w;
}
GtkWidget* check(string title,bool enabled,Fn fn) {
    auto w=gtk_check_button_new_with_label(title.c_str());
    gtk_toggle_button_set_active(GTK_TOGGLE_BUTTON(w),enabled);
    on(w,"toggled",std::move(fn));
    return w;
}
void picked(GtkWidget* w,bool active) {
    auto s=gtk_widget_get_style_context(w);
    if(active)gtk_style_context_add_class(s,"picked");else gtk_style_context_remove_class(s,"picked");
}
void clear_box(GtkWidget* w) {
    auto children=gtk_container_get_children(GTK_CONTAINER(w));
    for(auto l=children;l;l=l->next)gtk_widget_destroy(GTK_WIDGET(l->data));
    g_list_free(children);
}
GtkWidget* grid(int gap=7) {
    auto g=gtk_grid_new();
    gtk_grid_set_row_spacing(GTK_GRID(g),gap);
    gtk_grid_set_column_spacing(GTK_GRID(g),gap);
    gtk_grid_set_column_homogeneous(GTK_GRID(g),TRUE);
    gtk_grid_set_row_homogeneous(GTK_GRID(g),TRUE);
    return g;
}
void cell(GtkWidget* g,GtkWidget* w,int i,int n) {
    gtk_widget_set_hexpand(w,TRUE);
    gtk_widget_set_vexpand(w,TRUE);
    gtk_grid_attach(GTK_GRID(g),w,i%n,i/n,1,1);
}
GtkWidget* thumb(GdkPixbuf* b,int size) {
    if(!b)return text("+","heading",.5);
    double scale=double(size)/max(gdk_pixbuf_get_width(b),gdk_pixbuf_get_height(b));
    auto image=gdk_pixbuf_scale_simple(b,max(1,int(gdk_pixbuf_get_width(b)*scale)),
                                       max(1,int(gdk_pixbuf_get_height(b)*scale)),GDK_INTERP_BILINEAR);
    auto w=gtk_image_new_from_pixbuf(image);
    g_object_unref(image);
    return w;
}
GtkWidget* tile(GdkPixbuf* b,int size,const char* name,int chars,bool selected,Fn fn) {
    auto w=button("",std::move(fn),"tile");
    auto stack=box(false,2);
    gtk_widget_set_valign(stack,GTK_ALIGN_CENTER);
    gtk_container_add(GTK_CONTAINER(w),stack);
    put(stack,thumb(b,size),true);
    auto t=put(stack,text(name,"tiny",.5));
    crop(t,chars);
    gtk_label_set_line_wrap(GTK_LABEL(t),TRUE);
    gtk_label_set_line_wrap_mode(GTK_LABEL(t),PANGO_WRAP_WORD_CHAR);
    gtk_label_set_lines(GTK_LABEL(t),2);
    gtk_label_set_justify(GTK_LABEL(t),GTK_JUSTIFY_CENTER);
    gtk_widget_set_tooltip_text(w,name);
    gtk_widget_set_size_request(w,-1,size+29);
    picked(w,selected);
    return w;
}
GtkWidget* list(const std::vector<string>& labels,int current) {
    auto w=gtk_combo_box_text_new();
    for(auto& row:labels)gtk_combo_box_text_append_text(GTK_COMBO_BOX_TEXT(w),row.c_str());
    gtk_combo_box_set_active(GTK_COMBO_BOX(w),current);
    return w;
}
int which(GtkWidget* w){return gtk_combo_box_get_active(GTK_COMBO_BOX(w));}
void placement(Studio& ui,GtkWidget* line) {
    if(ui.a.desk->mini())return;
    static constexpr int order[]={0,6,1,2,3,4,5};
    std::vector<string> labels;
    int active=0;
    for(int i:order) {
        if(i==ui.a.draft.choice())active=int(labels.size());
        labels.emplace_back(ui.a.word("places",i));
    }
    auto choice=put(line,list(labels,active));
    on(choice,"changed",[&ui,choice]{
        int n=which(choice);
        if(n<0 || n>=7)return;
        auto p=ui.a.draft;
        p.choose_spot(order[n]);
        if(p.spot==4)ui.page=3;
        ui.pick(p);
    });
}
string sample_status(App& a) {
    if(!a.prefs.find_space || !a.desk->can_sample())return a.word("shapeOnly");
    if(a.prefs.reduced || a.draft.spot!=-1)return a.word("sampleIdle");
    auto& f=a.picture;
    if(f.sample_state==2)return a.word("sampleFailed");
    if(!f.samples)return a.word("sampleReady");
    string label=a.word("samples");
    auto replace=[&](const string& key,const string& value){
        auto pos=label.find(key);
        if(pos!=string::npos)label.replace(pos,key.size(),value);
    };
    replace("{0}",to_string(f.samples));
    replace("{1}",to_string(f.sample_tenths/10)+"."+to_string(f.sample_tenths%10));
    if(f.sample_state==1)label+="  ·  "+string(a.word("cooling"));
    return label;
}
}

void style() {
    const char* theme=R"css(
      .paw { background: #faf8f4; color: #342f34; font-family: "Inter","Noto Sans CJK SC","Noto Sans",sans-serif; font-size: 14px; }
      .paw label { color: inherit; }
      .paw .card { background: #fffefd; border: 1px solid #ece6df; border-radius: 22px; }
      .paw button { background-image: none; background: #fffefd; box-shadow: none; border: 1px solid #e9e3de;
                    color: #534a49; text-shadow: none; border-radius: 11px; padding: 5px 11px; min-height: 24px;
                    min-width: 16px; font-weight: 500; transition: 120ms ease-out; }
      .paw button:hover { background: #fff5ed; border-color: #eda880; color: #903c20; }
      .paw button:active { background: #fce1cd; }
      .paw button:focus { outline-color: #f89859; outline-width: 1px; }
      .paw button:disabled { color: #b7afaa; }
      .paw button.tile { padding: 3px 2px; border-radius: 14px; }
      .paw button.tab, .paw button.subtle { border-color: transparent; background: transparent; color: #796d68; }
      .paw button.tab { font-size: 15px; font-weight: 600; }
      .paw button.subtle:hover, .paw button.tab:hover { background: #f4ede5; color: #45342e; }
      .paw button.picked { background: #fff2e6; border-color: #f69458; color: #9e431c; box-shadow: inset 0 0 0 1px #fac29a; }
      .paw button.tab.picked { background: #403532; color: #ffffff; border-color: #403532; box-shadow: none; }
      .paw button.primary { background: #cc5126; color: white; border-color: #cc5126; font-size: 16px;
                            font-weight: 700; min-height: 35px; border-radius: 14px; }
      .paw button.primary:hover { background: #b4431d; border-color: #b4431d; }
      .paw button.primary:active { background: #973617; }
      .paw button.compact { padding: 3px 6px; font-size: 13px; }
      .paw button.move { font-size: 14px; min-height: 36px; padding: 5px 6px; }
      .paw .brand { font-weight: 800; font-size: 23px; letter-spacing: -0.6px; }
      .paw .heading { font-weight: 700; font-size: 19px; }
      .paw .section { font-weight: 600; font-size: 14px; }
      .paw .help { color: #716863; font-size: 13px; }
      .paw .tiny { font-size: 12px; }
      .paw .meta { font-size: 12px; color: #776c68; font-weight: 500; }
      .paw .pill { background: #e4f1e9; border-radius: 13px; color: #38634e; padding: 3px 11px; font-size: 12px; font-weight: 600; }
      .paw .tabs { background: #f5f1ec; padding: 4px; border-radius: 14px; }
      .paw scale trough { background: #f1e9e4; border: none; min-height: 6px; border-radius: 4px; }
      .paw scale highlight { background: #df7043; border-radius: 4px; }
      .paw scale slider { border: 1px solid #cf663e; background: #fffaf7; min-width: 15px; min-height: 15px; }
      .paw checkbutton { color: #534a49; background: transparent; }
      .paw check { border: 1px solid #afa9a3; background: #ffffff; border-radius: 5px; }
      .paw check:checked { background: #c0572c; color: #ffffff; border-color: #c0572c; }
      .paw menuitem { color: #342f34; }
    )css";
    auto css=gtk_css_provider_new();
    GError* error=nullptr;
    if(!gtk_css_provider_load_from_data(css,theme,-1,&error)){
        g_warning("Studio CSS: %s",error->message);
        g_clear_error(&error);
    }
    gtk_style_context_add_provider_for_screen(gdk_screen_get_default(),GTK_STYLE_PROVIDER(css),
                                             GTK_STYLE_PROVIDER_PRIORITY_APPLICATION);
    g_object_unref(css);
}

void Studio::build() {
    if(!win) {
        win=css(gtk_application_window_new(a.application),"paw");
        gtk_window_set_title(GTK_WINDOW(win),"PawCursor");
        gtk_window_set_position(GTK_WINDOW(win),GTK_WIN_POS_CENTER);
        auto monitor=gdk_display_get_monitor(gdk_display_get_default(),0);
        GdkRectangle area{0,0,1280,768};
        if(monitor)gdk_monitor_get_workarea(monitor,&area);
        gtk_window_set_default_size(GTK_WINDOW(win),min(996,area.width-24),min(660,area.height-56));
        g_signal_connect(win,"delete-event",G_CALLBACK(+[](GtkWidget*,GdkEvent*,gpointer data)->gboolean{
            static_cast<Studio*>(data)->a.close();
            return TRUE;
        }),this);
        g_signal_connect(win,"key-press-event",G_CALLBACK(+[](GtkWidget*,GdkEventKey* ev,gpointer data)->gboolean{
            if(ev->keyval==GDK_KEY_Escape){static_cast<Studio*>(data)->a.close();return TRUE;}
            return FALSE;
        }),this);
        root=gtk_scrolled_window_new(nullptr,nullptr);
        gtk_container_add(GTK_CONTAINER(win),root);
    } else clear_box(root);
    auto panel=box(false,14);
    gtk_container_set_border_width(GTK_CONTAINER(panel),18);
    gtk_container_add(GTK_CONTAINER(root),panel);
    auto nav=put(panel,box(true,9));
    put(nav,thumb(a.res.icon,36));
    put(nav,text("PawCursor","brand"));
    put(nav,text("2.2","meta"));
    put(nav,box(),true);
    if(a.prefs.has_previous) {
        string caption=string(a.word("back"))+"  "+a.name(a.prefs.previous);
        auto previous=put(nav,button(caption,[this]{a.back();},"subtle"));
        crop(gtk_bin_get_child(GTK_BIN(previous)),23);
        gtk_widget_set_tooltip_text(previous,caption.c_str());
    }
    auto pause=put(nav,button("",[this]{a.pause(!a.prefs.paused);},"subtle"));
    pause_text=gtk_label_new("");
    gtk_container_add(GTK_CONTAINER(pause),pause_text);
    put(nav,button(a.word("quit"),[this]{a.quit();},"subtle"));

    auto columns=put(panel,box(true,14),true);
    auto left=put(columns,css(box(),"card"));
    auto inner=put(left,box(false,10),true);
    gtk_container_set_border_width(GTK_CONTAINER(inner),17);
    auto top=put(inner,box(true,4));
    title=put(top,text("","heading"),true);
    crop(title,18);
    badge=put(top,text(a.word("preview"),"pill"));
    gtk_widget_set_valign(badge,GTK_ALIGN_CENTER);
    canvas=put(inner,gtk_drawing_area_new(),true);
    gtk_widget_set_size_request(canvas,335,244);
    events(canvas);
    subtitle=put(inner,text("","help",.5));
    crop(subtitle,37);
    sizes=put(inner,box(true,6));
    gtk_box_set_homogeneous(GTK_BOX(sizes),TRUE);
    auto row=put(inner,box(true,7));
    put(row,text(a.word("audio"),"section"),true);
    percent=put(row,text("","meta"));
    mute_box=put(row,check(a.word("mute"),a.prefs.muted,[this]{
        if(bool(gtk_toggle_button_get_active(GTK_TOGGLE_BUTTON(mute_box)))!=a.prefs.muted)a.mute();
    }));
    gain=put(inner,gtk_scale_new_with_range(GTK_ORIENTATION_HORIZONTAL,0,100,1));
    gtk_scale_set_draw_value(GTK_SCALE(gain),FALSE);
    gtk_widget_set_tooltip_text(gain,a.word("volumeTip"));
    on(gain,"value-changed",[this]{
        int v=int(round(gtk_range_get_value(GTK_RANGE(gain))));
        if(v==a.prefs.gain[a.draft.kind])return;
        a.prefs.gain[a.draft.kind]=v;
        if(!v)a.audio.stop();
        label(percent,to_string(v)+"%");
        a.change();
    });
    main_button=put(inner,button(a.word("select"),[this]{a.close(true);},"primary"));
    gtk_widget_set_can_default(main_button,TRUE);
    gtk_window_set_default(GTK_WINDOW(win),main_button);

    auto right=put(columns,css(box(),"card"),true);
    auto pagebox=put(right,box(false,14),true);
    gtk_container_set_border_width(GTK_CONTAINER(pagebox),16);
    gtk_widget_set_size_request(pagebox,500,-1);
    tabs=put(pagebox,css(box(true,3),"tabs"));
    gtk_box_set_homogeneous(GTK_BOX(tabs),TRUE);
    for(int i=0;i<4;i++)put(tabs,button(a.word("tabs",i),[this,i]{page=i;view();},"tab"));
    content=put(pagebox,box(false,12),true);
    auto bottom=put(panel,box(true,9));
    backend=put(bottom,text("","meta"),true);
    crop(backend,72);
    put(bottom,text(a.has_hotkey?"Alt + P  ·  "+string(a.word("show")):"pawcursor --studio","meta"));
    view();
    gtk_widget_show_all(win);
}
void Studio::title_text() {
    auto& p=a.draft;
    label(title,a.name(p));
    label(pause_text,a.word(a.prefs.paused?"resume":"pause"));
    label(badge,a.word(a.prefs.paused?"paused":"preview"));
    auto tip=p.kind==Cats?a.word("catTip"):p.kind==Duo?a.word("duoTip"):
        p.kind==Balls && p.index==15?a.word("groupTip"):
        a.local("点一下试试，再滚动鼠标滚轮","點一下試試，再捲動滑鼠滾輪","Click or scroll on the stage.",
                "クリックやホイールを試してみよう","클릭하거나 휠을 굴려 보세요");
    label(subtitle,tip);
    gtk_widget_set_tooltip_text(subtitle,tip);
    a.desk->describe();
    string name=a.mode=="window"?a.local("互动小窗","互動小窗","Companion window","ミニウィンドウ","미니 창"):
        a.mode=="layer"?"Wayland · Layer Shell":a.mode=="xwayland"?"Wayland · XWayland":"X11";
    if(a.desk->wayland && !a.desk->mini())name+=a.local("   ·   跨应用跟随取决于桌面扩展","   ·   跨應用跟隨取決於桌面擴充功能",
        "   ·   Cross-app tracking depends on the desktop integration.","   ·   追従にはデスクトップ拡張が必要です","   ·   추적에는 데스크톱 확장이 필요합니다");
    label(backend,name);
    gtk_widget_set_tooltip_text(backend,name.c_str());
}
void Studio::refresh_volume() {
    int n=a.prefs.gain[a.draft.kind];
    label(percent,to_string(n)+"%");
    gtk_range_set_value(GTK_RANGE(gain),n);
    gtk_toggle_button_set_active(GTK_TOGGLE_BUTTON(mute_box),a.prefs.muted);
    gtk_widget_set_sensitive(gain,!a.prefs.muted);
}
void Studio::view() {
    title_text();
    refresh_volume();
    auto pages=gtk_container_get_children(GTK_CONTAINER(tabs));
    int j=0;
    for(auto n=pages;n;n=n->next)picked(GTK_WIDGET(n->data),j++==page);
    g_list_free(pages);
    clear_box(sizes);
    for(int i=0;i<3;i++) {
        auto b=put(sizes,button(a.word("sizes",i),[this,i]{auto p=a.draft;p.size=i;pick(p);},"compact"));
        picked(b,a.draft.size==i);
    }
    gtk_widget_show_all(sizes);
    clear_box(content);
    if(!page)partners(content);
    if(page==1)actions(content);
    if(page==2)toys(content);
    if(page==3)settings(content);
    gtk_widget_show_all(content);
}
void Studio::pick(Pick p) {
    drafts[p.kind]=p;
    a.draft=p;
    a.restart();
    view();
}
void Studio::select(int kind,int index) {
    auto p=drafts[kind];
    p.index=index;
    pick(p);
}
void Studio::pose(int act) {
    a.action=act+1;
    a.advance(true);
}

void Studio::partners(GtkWidget* parent) {
    const int kind=a.draft.kind;
    auto family=put(parent,box(true,6));
    for(int k=0;k<4;k++){
        auto b=put(family,button(a.word("family",k),[this,k]{pick(drafts[k]);},"compact"),true);
        picked(b,k==kind);
    }
    if(kind==Duo) {
        auto pair=put(parent,box(false,14),true);
        gtk_widget_set_valign(pair,GTK_ALIGN_CENTER);
        auto actors=put(pair,box(true,12));
        gtk_widget_set_halign(actors,GTK_ALIGN_CENTER);
        put(actors,thumb(a.res.thumbs[0][6],125));
        put(actors,text("×","heading"));
        put(actors,thumb(a.res.thumbs[1][0],125));
        put(pair,text(a.name(a.draft),"heading",.5));
        put(pair,text(a.word("duoTip"),"help",.5));
        auto moves=put(pair,box(true,12));
        gtk_widget_set_halign(moves,GTK_ALIGN_CENTER);
        for(int i:{8,9})put(moves,button(a.word("figMove",i),[this,i]{pose(i);}));
        if(!a.desk->mini()) {
            auto line=put(parent,box(true,8));
            put(line,text(a.word("mode"),"section"),true);
            placement(*this,line);
        }
        return;
    }
    auto gallery=put(parent,grid(kind==Bubu?5:7),true);
    const int across=kind==Bubu?6:kind==Cats?5:4;
    for(int i=0;i<count[kind];i++) {
        Pick p{kind,i};
        auto b=tile(a.res.thumb(p),kind==Cats?70:kind==Balls?56:53,
                    a.name(p),kind==Bubu?8:kind==Cats?11:14,a.draft.index==i,[this,kind,i]{select(kind,i);});
        cell(gallery,b,i,across);
    }
    auto line=put(parent,box(true,8));
    string counter=string(a.word("choose"))+"   "+to_string(a.draft.index+1)+" / "+to_string(count[kind]);
    auto t=put(line,text(counter,"section"),true);
    crop(t,19);
    placement(*this,line);
    put(line,button(a.word("random"),[this,kind]{
        int index=(a.draft.index+g_random_int_range(1,count[kind]))%count[kind];
        select(kind,index);
    }));
}
void Studio::actions(GtkWidget* parent) {
    auto p=a.draft;
    put(parent,text(a.name(p),"heading"));
    auto g=put(parent,grid(8));
    bool cat=p.kind==Cats;
    int used=0;
    for(int j=0;j<(cat?13:11);j++){
        if(!cat) {
            bool band=p.kind==Balls && p.index==15;
            if((j==3 && band) || (j==4 && !band))continue;
            if((j==6||j==7) && !(p.kind==Bubu && p.art()==0))continue;
            if((j==8||j==9) && p.kind!=Duo)continue;
        }
        auto title=cat && p.index==panda && j==3?a.word("chirp"):a.word(cat?"catMove":"figMove",j);
        auto w=button(title,[this,j]{pose(j);},"move");
        cell(g,w,used++,3);
    }
    auto tip=a.local("点击动作，在左边的舞台上看它表演。","點選動作，在左邊的舞台上看牠表演。",
        "Choose a move and watch the stage on the left.","動きを選んで左のステージでプレビュー。","동작을 골라 왼쪽 무대에서 확인하세요.");
    put(parent,note(tip));
    if(cat || p.kind==Duo)put(parent,note(a.word("chase")));
}
void Studio::import_toy() {
    auto dialog=gtk_file_chooser_native_new(a.word("openFile"),GTK_WINDOW(win),GTK_FILE_CHOOSER_ACTION_OPEN,nullptr,nullptr);
    auto filter=gtk_file_filter_new();
    gtk_file_filter_add_mime_type(filter,"image/png");
    gtk_file_filter_set_name(filter,"PNG");
    gtk_file_chooser_add_filter(GTK_FILE_CHOOSER(dialog),filter);
    if(gtk_native_dialog_run(GTK_NATIVE_DIALOG(dialog))==GTK_RESPONSE_ACCEPT) {
        string path=take(gtk_file_chooser_get_filename(GTK_FILE_CHOOSER(dialog)));
        if(!g_mkdir_with_parents(a.prefs.dir.c_str(),0700) && a.res.custom(path,a.prefs.dir+"/toy.png")) {
            a.prefs.toy=6;a.change();view();
        } else {
            auto msg=gtk_message_dialog_new(GTK_WINDOW(win),GTK_DIALOG_MODAL,GTK_MESSAGE_ERROR,
                                             GTK_BUTTONS_OK,"PNG · ≤ 8 MiB · ≤ 4096 × 4096 px");
            gtk_dialog_run(GTK_DIALOG(msg));
            gtk_widget_destroy(msg);
        }
    }
    g_object_unref(dialog);
}
void Studio::toys(GtkWidget* parent) {
    if(a.draft.kind!=Cats) {
        put(parent,note(a.local("指针玩具仅对猫咪和小熊猫生效。","游標玩具僅對貓咪和小熊貓生效。",
            "Pointer toys are for cats and the red panda.","おもちゃは猫とレッサーパンダ専用です。","고양이와 레서판다의 장난감입니다.")));
        put(parent,button(a.word("family",0),[this]{pick(drafts[Cats]);}));
    }
    auto g=put(parent,grid());
    for(int i=0;i<7;i++) {
        auto w=tile(a.res.toys[i],48,a.word("toy",i),14,a.prefs.toy==i,[this,i]{
            if(i==6 && !a.res.toys[6]){import_toy();return;}
            a.prefs.toy=i; a.change(); view();
        });
        cell(g,w,i,4);
    }
    cell(g,button(a.word("openFile"),[this]{import_toy();},"compact"),7,4);
    auto toggle=[&](const char* key,bool& value) {
        put(parent,check(a.word(key),value,[this,&value]{value=!value;a.change();}));
    };
    toggle("trail",a.prefs.trail);toggle("reaction",a.prefs.play);toggle("yarn",a.prefs.yarn);
}
void Studio::settings(GtkWidget* parent) {
    auto lang=put(parent,box(true,6));
    put(lang,text(a.word("language"),"section"),true);
    std::vector<string> labels;
    for(int i=0;i<5;++i)labels.emplace_back(str(at(get(a.res.catalog,"languages"),i)));
    auto choice=put(lang,list(labels,a.prefs.lang));
    on(choice,"changed",[this,choice]{
        int n=which(choice);
        if(n>=0 && n<5 && n!=a.prefs.lang){a.prefs.lang=n;a.change();build();a.menu();}
    });
    bool forced=!a.desk->layer && !a.desk->x11;
    auto title=a.local("使用可移动的互动小窗","使用可移動的互動小窗","Use a movable companion window",
                       "移動できるミニウィンドウを使う","이동식 미니 창 사용");
    auto window=put(parent,check(title,forced || a.prefs.windowed,[this]{
        a.prefs.windowed=!a.prefs.windowed;
        a.change();view();
    }));
    gtk_widget_set_sensitive(window,!forced);
    if(a.desk->wayland)put(parent,note(a.local(
        "Wayland 下，跨应用跟随需要桌面支持。可以使用互动小窗，或按 Linux 指南启用 GNOME / KDE 扩展。",
        "Wayland 下，跨應用跟隨需要桌面支援。可使用互動小窗，或依 Linux 指南啟用 GNOME / KDE 擴充功能。",
        "On Wayland, try the companion window or see the Linux guide for optional GNOME and KDE pointer integrations.",
        "Wayland ではミニウィンドウ、または Linux ガイドの GNOME / KDE 拡張をお試しください。",
        "Wayland에서는 미니 창을 사용하거나 Linux 안내서의 GNOME / KDE 확장을 참조하세요.")));
    if(a.desk->wayland) {
        auto links=put(parent,box(true,8));
        auto resource=[this](const char* path) {
            auto file=take(g_canonicalize_filename((a.res.root+"../"+path).c_str(),nullptr));
            auto uri=take(g_filename_to_uri(file.c_str(),nullptr,nullptr));
            if(uri.empty() || !gtk_show_uri_on_window(GTK_WINDOW(win),uri.c_str(),gtk_get_current_event_time(),nullptr)) {
                auto info=gtk_message_dialog_new(GTK_WINDOW(win),GTK_DIALOG_MODAL,GTK_MESSAGE_INFO,
                                                  GTK_BUTTONS_CLOSE,"%s",file.c_str());
                gtk_dialog_run(GTK_DIALOG(info));gtk_widget_destroy(info);
            }
        };
        put(links,button(a.local("打开扩展文件夹","開啟擴充功能資料夾","Open add-ons folder",
            "拡張フォルダーを開く","확장 폴더 열기"),[resource]{resource("Wayland");},"compact"));
        put(links,button(a.local("Linux 使用说明","Linux 使用說明","Linux guide","Linux ガイド","Linux 안내서"),
            [resource]{resource("README.md");},"compact"));
    }
    put(parent,check(a.word("reduce"),a.prefs.reduced,[this]{
        a.prefs.reduced=!a.prefs.reduced;
        a.change();view();
    }));
    if(a.desk->mini()) {
        put(parent,note(a.word("volumeTip")));
        return;
    }
    auto place=put(parent,box(true,8));
    put(place,text(a.word("mode"),"section"),true);
    placement(*this,place);
    put(parent,note(a.word(a.draft.spot==-2?"playTip":a.draft.spot==-1?"smartTip":"parkTip")));
    if(a.draft.spot==-2)return;
    if(a.draft.spot==-1) {
        auto row=put(parent,box(true,8));
        put(row,text(a.word("distance"),"section"),true);
        std::vector<string> choices;
        for(int i=0;i<3;i++)choices.emplace_back(a.word("distances",i));
        auto distance=put(row,list(choices,a.prefs.distance));
        on(distance,"changed",[this,distance]{
            int value=which(distance);
            if(value>=0 && value<3){a.prefs.distance=value;a.change();}
        });
        if(a.desk->can_sample()) {
            put(parent,check(a.word("nearby"),a.prefs.find_space,[this]{
                a.prefs.find_space=!a.prefs.find_space;
                a.change();view();
            }));
            put(parent,note(string(a.word("sampleHint"))+" "+a.word("localHint")));
        }
        put(parent,note(sample_status(a)));
        return;
    }
    auto d=gdk_display_get_default();
    auto total=gdk_display_get_n_monitors(d);
    if(total>1) {
        std::vector<string> screens{a.local("主屏幕","主螢幕","Primary display","メイン画面","기본 화면")};
        for(int i=0;i<total;i++) {
            auto model=gdk_monitor_get_model(gdk_display_get_monitor(d,i));
            screens.push_back(to_string(i+1)+" · "+(model?model:""));
        }
        auto monitor=put(parent,list(screens,a.draft.monitor<total?a.draft.monitor+1:0));
        on(monitor,"changed",[this,monitor]{a.draft.monitor=which(monitor)-1;drafts[a.draft.kind]=a.draft;});
    }
    if(a.draft.spot!=4)return;
    auto map=put(parent,gtk_drawing_area_new());
    gtk_widget_set_size_request(map,290,145);
    gtk_widget_set_halign(map,GTK_ALIGN_CENTER);
    gtk_widget_add_events(map,GDK_BUTTON_PRESS_MASK);
    g_signal_connect(map,"draw",G_CALLBACK(+[](GtkWidget* w,cairo_t* cr,gpointer v)->gboolean{
        auto& a=static_cast<Studio*>(v)->a;
        cairo_set_source_rgb(cr,.95,.92,.89); cairo_paint(cr);
        double x=a.draft.x*gtk_widget_get_allocated_width(w);
        double y=a.draft.y*gtk_widget_get_allocated_height(w);
        if(a.draft.kind==Duo) {
            image(cr,a.res.thumbs[0][6],x-14,y,34);
            image(cr,a.res.thumbs[1][0],x+14,y,34);
        } else image(cr,a.res.thumb(a.draft),x,y,42);
        return TRUE;
    }),this);
    g_signal_connect(map,"button-press-event",G_CALLBACK(+[](GtkWidget* w,GdkEventButton* e,gpointer v)->gboolean{
        auto ui=static_cast<Studio*>(v);
        auto& p=ui->a.draft;
        p.x=clamp(e->x/gtk_widget_get_allocated_width(w),0.0,1.0);
        p.y=clamp(e->y/gtk_widget_get_allocated_height(w),0.0,1.0);
        ui->drafts[p.kind]=p;
        gtk_widget_queue_draw(w);
        return TRUE;
    }),this);
}
}
