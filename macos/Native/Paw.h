#import <AppKit/AppKit.h>
#import <QuartzCore/QuartzCore.h>

// Keep this ABI in sync with Engine/Simulation.cs. Everything lives on the
// AppKit main thread. pixels is borrowed until the next call to PawTick.
typedef struct {
    double width, height, scale, x, y, delta, pinX, pinY;
    int32_t kind, model, size, spot, flags, buttons, scroll, action, toy, volume;
} Tick;

typedef struct {
    const void *pixels;
    double left, top, width, height, alpha;
    int32_t pixelWidth, pixelHeight, stride, sounds, rest, holding;
} DisplayFrame;

enum { PCStage=1, PCReset=2, PCInside=4, PCGrab=8, PCPlay=16 };
typedef int (*PawTick)(const Tick *, DisplayFrame *);
enum { PCCat, PCBubu, PCBalls, PCDuo };

@interface PCPick : NSObject <NSCopying>
@property NSInteger kind, index, size, place;
@property double pinX, pinY;
@property uint32_t display;
@property (readonly) NSInteger model;
@property (readonly) BOOL group, figure;
@property (readonly) NSDictionary *values;
+ (instancetype)load:(NSDictionary *)values kind:(NSInteger)kind;
@end

@interface PCModel : NSObject
@property (readonly) NSDictionary *data;
@property (readonly) NSDictionary *words;
@property (readonly) NSArray<PCPick *> *slots;
@property (readonly) PCPick *live, *previous;
@property (readonly) NSMutableArray<NSNumber *> *levels;
@property (readonly) BOOL testing, firstLaunch;
@property BOOL paused, muted, yarn, trail, play, shortcut, hotkeyAvailable;
@property NSInteger language, toy;
@property NSImage *custom;
- (instancetype)initForTest:(BOOL)testing;
- (void)save;
- (void)select:(PCPick *)pick;
- (NSString *)local:(NSString *)pipe;
- (NSArray<NSString *> *)names:(NSInteger)kind;
- (NSString *)name:(PCPick *)pick;
- (NSImage *)image:(NSString *)baseName;
- (NSImage *)thumb:(PCPick *)pick;
- (NSImage *)toyImage:(NSInteger)index;
- (BOOL)importPNG:(NSURL *)url;
- (NSInteger)gain:(NSInteger)kind;
@end

@interface PCSound : NSObject
@property (readonly) NSUInteger loaded, triggered;
- (instancetype)initWithNames:(NSArray *)names;
- (void)play:(uint32_t)bits gain:(NSInteger)gain;
- (void)stop;
@end

@interface PCCanvas : NSView
@property NSImage *picture, *toy;
@property NSPoint cursor;
@property BOOL stage, showTrail;
@property NSInteger kind;
@property (copy) void (^input)(NSInteger press, NSInteger scroll);
- (void)paint:(DisplayFrame)frame;
- (void)clearTrail;
- (void)shiftTrail:(NSPoint)offset;
@end

@interface PCOverlay : NSPanel
@property (readonly) PCCanvas *canvas;
- (void)displayAt:(NSRect)rect opacity:(double)opacity;
@end

@protocol PCStudioHost
- (void)changed;
- (void)apply:(PCPick *)pick;
- (void)dismiss;
- (void)playAction:(NSInteger)action;
- (void)react:(NSInteger)buttons scroll:(NSInteger)scroll;
- (void)togglePause;
@end

@interface PCStudio : NSObject <NSWindowDelegate>
@property (readonly) NSWindow *window;
@property (readonly) PCCanvas *stage;
@property (readonly) PCPick *draft;
@property (readonly) PCModel *model;
@property (readonly) NSInteger tab;
@property (weak) id<PCStudioHost> host;
- (instancetype)initWithModel:(PCModel *)model;
- (void)show;
- (void)close;
- (void)refresh;
- (void)family:(NSInteger)kind;
- (void)page:(NSInteger)tab;
- (void)look:(NSInteger)index;
- (void)pin;
@end

NSImage *PCSymbol(NSString *name, CGFloat size);
NSUInteger PCButtons(NSUInteger bits, NSEventModifierFlags flags);
uint32_t PCScreenID(NSScreen *screen);
NSScreen *PCScreen(NSPoint point, uint32_t fixedDisplay);
NSPoint PCLocal(NSPoint point, NSRect screen);
BOOL PCSnapshot(NSView *view, NSString *filename);
