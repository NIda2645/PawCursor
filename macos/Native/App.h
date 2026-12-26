#import "Paw.h"

@interface PCApp : NSObject <NSApplicationDelegate,PCStudioHost,NSMenuDelegate>
@property (nonatomic) PawTick next;
@property (nonatomic) BOOL testing;
@property (nonatomic) int result;
@property (nonatomic, readonly) PCModel *model;
@property (nonatomic, readonly) PCSound *sound;
@property (nonatomic, readonly) PCStudio *studio;
@property (nonatomic, readonly) PCOverlay *pet, *rear, *accessory;
@property (nonatomic, readonly) NSStatusItem *item;
@property (nonatomic, readonly) NSInteger frames;
- (void)open;
- (void)flipStudio;
- (void)drawAt:(CFTimeInterval)now;
- (void)finishTest:(int)result;
@end

@interface PCApp (Smoke)
- (void)smoke;
@end
