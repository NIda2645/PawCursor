#import "Paw.h"

typedef NS_ENUM(NSInteger, PCStyle) {
    PCNavigation, PCGallery, PCAction, PCPrimary, PCQuiet, PCIcon
};

@interface PCChoice : NSButton
@property PCStyle style;
@property BOOL picked;
@property NSImage *art;
@end

@interface PCPage : NSView
@property BOOL paper;
@end

NSColor *PCOrange(void);
BOOL PCDark(NSView *view);
NSTextField *PCLabel(NSView *parent, NSRect rect, NSString *text, CGFloat size, NSFontWeight weight);
PCChoice *PCButton(NSView *parent, NSRect rect, NSString *text, PCStyle style, id target, SEL sel, NSInteger tag);
void PCLine(NSView *parent, CGFloat x, CGFloat y, CGFloat width);
