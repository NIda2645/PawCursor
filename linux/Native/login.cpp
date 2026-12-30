#include "paw.hpp"
#ifdef PAW_PACKS
#include <glib/gstdio.h>

namespace paw {
namespace {
string file_for(const App& app){
    const string root=app.testing?app.qa:string(g_get_user_config_dir());
    return root+"/autostart/io.github.miniongk.PawCursor.desktop";
}
const char* marker="X-PawCursor-Managed";
bool owned(GKeyFile* file){
    return g_key_file_get_boolean(file,"Desktop Entry",marker,nullptr);
}
string command(const string& path){
    if(path.empty()||path[0]!='/'||path.find_first_of("\r\n")!=string::npos||
       !g_utf8_validate(path.c_str(),-1,nullptr))return {};
    string exec="\"";
    for(char c:path){
        if(c=='\\'||c=='"'||c=='$'||c=='\x60')exec.push_back('\\');
        if(c=='%')exec.push_back('%');
        exec.push_back(c);
    }
    return exec+"\" --desktop";
}
}
bool Studio::autostart_enabled() const{
    auto file=g_key_file_new();
    bool enabled=g_key_file_load_from_file(file,file_for(a).c_str(),G_KEY_FILE_NONE,nullptr)&&
        owned(file)&&!g_key_file_get_boolean(file,"Desktop Entry","Hidden",nullptr);
    g_key_file_unref(file);
    return enabled;
}
bool Studio::autostart(bool enable){
    auto path=file_for(a);
    auto file=g_key_file_new();
    bool exists=g_file_test(path.c_str(),G_FILE_TEST_EXISTS);
    bool ours=exists&&g_key_file_load_from_file(file,path.c_str(),G_KEY_FILE_NONE,nullptr)&&owned(file);
    g_key_file_unref(file);
    // Never overwrite a manual or distribution-supplied entry.
    if((exists&&!ours)||g_file_test(path.c_str(),G_FILE_TEST_IS_SYMLINK))return false;
    if(!enable)return !exists||g_unlink(path.c_str())==0;
    string cmd=command(take(g_file_read_link("/proc/self/exe",nullptr)));
    if(cmd.empty()||g_mkdir_with_parents(take(g_path_get_dirname(path.c_str())).c_str(),0700))return false;
    auto entry=g_key_file_new();
    g_key_file_set_string(entry,"Desktop Entry","Type","Application");
    g_key_file_set_string(entry,"Desktop Entry","Name","PawCursor");
    g_key_file_set_string(entry,"Desktop Entry","Exec",cmd.c_str());
    g_key_file_set_boolean(entry,"Desktop Entry","Terminal",FALSE);
    g_key_file_set_boolean(entry,"Desktop Entry",marker,TRUE);
    gsize size=0;
    auto data=g_key_file_to_data(entry,&size,nullptr);
    bool ok=data&&g_file_set_contents_full(path.c_str(),data,size,G_FILE_SET_CONTENTS_CONSISTENT,0600,nullptr);
    g_free(data);g_key_file_unref(entry);
    return ok;
}
bool Studio::verify_autostart(){
    if(!a.testing||a.qa.empty())return false;
    return command("/home/a b/PawCursor")=="\"/home/a b/PawCursor\" --desktop"&&
        command("/tmp/100%/PawCursor")=="\"/tmp/100%%/PawCursor\" --desktop"&&
        command("relative").empty()&&autostart(true)&&autostart_enabled()&&
        autostart(false)&&!autostart_enabled();
}
}
#endif
