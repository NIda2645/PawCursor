#pragma once
#include <stdint.h>

// All input coordinates are logical points, desktop coordinates relative to
// the work area. Pixels are premultiplied BGRA. Borrowed output pointers are
// valid until the next call. Both sides run exclusively on the main loop.
typedef struct StudioIO {
    int32_t size, kind, id, flags, volume, source, region, idle;
    int32_t width, height, scale, x, y, delta, mods, key, action, screen;
    int32_t pet_x, pet_y, pet_width, pet_height;
    int32_t commands, dirty, cursor, draw_x, draw_y, pixel_width, pixel_height, stride;
    int32_t edit_x, edit_y, edit_width, edit_height, edit_max, select_all;
    int32_t audio_length, audio_flags, next_ms, accepts_input;
    double alpha;
    const uint8_t *pixels, *audio;
    char text[8192];
} StudioIO;
typedef int (*StudioCallback)(int, StudioIO *);
enum {
    StudioOpen=1, StudioFrame, StudioPointer, StudioKey, StudioText,
    StudioFocus, StudioClosing, StudioDispose, StudioPhoto, StudioPulse,
    StudioDropInput, StudioLanded, StudioSuspend, StudioSync, StudioPark,
    StudioResume, StudioFailed, StudioSound, StudioStock, StudioRotate
};
enum {
    StudioPaused=1, StudioMuted=2, StudioReduced=4, StudioHideEdge=8,
    StudioAutomatic=16, StudioBlocked=32, StudioLocked=64, StudioBusy=128,
    StudioStartedAtLogin=256, StudioHidden=512, StudioNoFigures=1024,
    StudioSaveFault=2048, StudioFullScreen=4096, StudioMini=8192
};
enum {
    StudioClose=1, StudioSettings=2, StudioMove=4, StudioAppUpdate=8,
    StudioPetUpdate=16, StudioSaveUpdate=32, StudioOutline=64,
    StudioMotion=128, StudioApply=256, StudioShow=512, StudioSavePhoto=1024,
    StudioNewPack=2048, StudioRotationReady=4096
};
enum { StudioShift=65536, StudioControl=131072, StudioAlt=262144 };
