#import "Paw.h"

@interface PCApp : NSObject <NSApplicationDelegate,PCStudioHost,NSMenuDelegate>
@property PawTick next;
@property BOOL testing;
@property int result;
@property (readonly) PCModel *model;
@property (readonly) PCSound *sound;
@property (readonly) PCStudio *studio;
@property (readonly) PCOverlay *pet, *accessory;
@property (readonly) NSStatusItem *item;
@property (readonly) NSInteger frames;
- (void)open;
- (void)flipStudio;
- (void)drawAt:(CFTimeInterval)now;
- (void)finishTest:(int)result;
@end

@interface PCApp (Smoke)
- (void)smoke;
@end
