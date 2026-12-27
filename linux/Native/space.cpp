#include "paw.hpp"
#include <xcb/xcb.h>

// X11 only. Use a private connection on SpaceProbe's worker so no Xlib/GTK
// object is shared across threads. A disappearing display fails the sample.
extern "C" __attribute__((visibility("default")))
int PawReadSpace(int,int x,int y,int w,int h,int width,int height,uint32_t* pixels) {
    if(!pixels || x<0 || y<0 || x>INT16_MAX || y>INT16_MAX ||
       w<1 || h<1 || w>2048 || h>1600 || width!=320 || height!=224 ||
       paw::env("WAYLAND_DISPLAY") || !g_strcmp0(g_getenv("XDG_SESSION_TYPE"),"wayland")) return 0;
    int screen=0;
    std::unique_ptr<xcb_connection_t,decltype(&xcb_disconnect)> conn(
        xcb_connect(nullptr,&screen),xcb_disconnect);
    auto c=conn.get();
    if(!c || xcb_connection_has_error(c))return 0;
    auto setup=xcb_get_setup(c);
    if(!setup || setup->image_byte_order!=XCB_IMAGE_ORDER_LSB_FIRST)return 0;
    auto it=xcb_setup_roots_iterator(setup);
    for(int i=0;it.rem && i<screen;i++)xcb_screen_next(&it);
    if(!it.rem || x+w>it.data->width_in_pixels || y+h>it.data->height_in_pixels)return 0;
    auto request=xcb_get_image(c,XCB_IMAGE_FORMAT_Z_PIXMAP,it.data->root,x,y,w,h,UINT32_MAX);
    auto reply=xcb_get_image_reply(c,request,nullptr);
    if(!reply)return 0;
    auto data=xcb_get_image_data(reply);
    int bytes=xcb_get_image_data_length(reply);
    bool ok=(reply->depth==24 || reply->depth==32) && bytes==w*h*4;
    if(ok) {
        for(int j=0;j<height;++j) {
            auto row=data+4*(j*h/height)*w;
            for(int i=0;i<width;++i)
                std::memcpy(pixels+j*width+i,row+4*(i*w/width),4);
        }
    }
    if(bytes>0)explicit_bzero(data,bytes);
    free(reply);
    return ok?1:0;
}
