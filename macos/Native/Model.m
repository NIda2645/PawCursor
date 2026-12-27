#import "Paw.h"
#import <AVFoundation/AVFoundation.h>
#import <ImageIO/ImageIO.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>

#ifdef PAW_PACKS
NSString *PCAppVersion(void) {
    NSString *version=[NSBundle.mainBundle objectForInfoDictionaryKey:@"CFBundleShortVersionString"];
    return version.length ? version : @"2.3";
}
#endif

static const NSInteger counts[] = {89,23,16,1};
static NSInteger integer(id value, NSInteger low, NSInteger high, NSInteger fallback) {
    if (![value isKindOfClass:NSNumber.class]) return fallback;
    NSInteger v = [value integerValue];
    return v < low || v > high ? fallback : v;
}
static double pinFraction(id value) {
    if (![value isKindOfClass:NSNumber.class]) return .5;
    double x=[value doubleValue];
    return isfinite(x) ? fmin(1,fmax(0,x)) : .5;
}

// Saved overrides travel independently of the four placement slots. Ignore
// invalid or retired entries, retaining every other preference on upgrade.
static BOOL validAppearance(id entry, NSDictionary *style) {
    if (!style || ![entry isKindOfClass:NSArray.class] || [entry count]!=13) return NO;
    NSArray<NSNumber *> *v=entry;
    if (![style[@"patterns"] containsObject:v[0]] ||
        integer(v[1],0,[style[@"hair"] boolValue] ? 1 : 0,-1)<0 ||
        integer(v[2],0,4,-1)<0 || integer(v[3],0,4,-1)<0) return NO;
    for (NSUInteger i=4;i<13;i++) {
        if (![v[i] isKindOfClass:NSNumber.class]) return NO;
        int64_t c=v[i].longLongValue;
        if (c!=0 && (c < -16777216 || c > -1)) return NO;
    }
    return YES;
}

#ifdef PAW_PACKS
static BOOL packKey(id value) {
    if (![value isKindOfClass:NSString.class] || [value length]<3 || [value length]>49) return NO;
    NSCharacterSet *allowed=[NSCharacterSet characterSetWithCharactersInString:@"abcdefghijklmnopqrstuvwxyz0123456789.-"];
    return [value rangeOfCharacterFromSet:allowed.invertedSet].location==NSNotFound &&
        [[value componentsSeparatedByString:@"."] count]==2 && ![value hasPrefix:@"."] && ![value hasSuffix:@"."];
}
static BOOL storedLook(id entry) {
    // Offline packs have no active style to compare against. Check the record
    // shape now, then check the template's allowed patterns upon reinstall.
    return validAppearance(entry,@{@"patterns":@[@0,@1,@2,@3,@4,@6,@7,@8,@9,@10,@11,@12,@13,@14,@15,@16],
                                   @"hair":@YES});
}
static NSUserDefaults *labPreferences(void) {
    return [[NSUserDefaults alloc] initWithSuiteName:@"com.miniongk.pawcursor.lab"];
}

@implementation PCPackCatalog
+ (instancetype)readDirectory:(NSString *)folder {
    if (!folder.isAbsolutePath) return nil;
    NSData *json=[NSData dataWithContentsOfFile:[folder stringByAppendingPathComponent:@"Catalog.json"]];
    if (!json.length) return nil;
    NSDictionary *data=[NSJSONSerialization JSONObjectWithData:json options:0 error:NULL];
    if (![data isKindOfClass:NSDictionary.class] || [data[@"locales"] count]!=5 ||
        [data[@"sounds"] count]!=16 || ![data[@"groups"] count] ||
        ![data[@"styles"] isKindOfClass:NSDictionary.class]) return nil;
    NSDictionary *keys=data[@"packKeys"] ?: @{};
    if (![keys isKindOfClass:NSDictionary.class] || keys.count>PCLimit-PCFirstPack) return nil;
    NSUInteger count=PCFirstPack+keys.count;
    for (NSDictionary *locale in data[@"locales"]) {
        if ([locale[@"cat"] count]!=count || [locale[@"petMoves"] count]!=count) return nil;
        for (NSUInteger i=0;i<count;i++) {
            if (![locale[@"cat"][i] isKindOfClass:NSString.class] || [locale[@"petMoves"][i] count]!=13)
                return nil;
        }
    }
    NSMutableIndexSet *members=[NSMutableIndexSet indexSet];
    for (NSDictionary *group in data[@"groups"]) {
        if (![group[@"key"] length] || ![group[@"lines"] count]) return nil;
        for (NSDictionary *line in group[@"lines"]) {
            if (![line[@"ids"] count]) return nil;
            for (NSNumber *number in line[@"ids"]) {
                NSInteger i=integer(number,0,(NSInteger)count-1,-1);
                if (i<0 || [members containsIndex:(NSUInteger)i]) return nil;
                [members addIndex:(NSUInteger)i];
            }
        }
    }
    if (members.count!=count) return nil;
    NSMutableDictionary *styles=[data[@"styles"] mutableCopy];
    NSMutableDictionary *ids=[NSMutableDictionary dictionary], *images=[NSMutableDictionary dictionary];
    for (NSUInteger i=0;i<count;i++) {
        NSString *address=@(i).stringValue;
        NSDictionary *style=styles[address];
        if (!validAppearance(style[@"look"],style) || [style[@"palette"] count]!=9 ||
            ![style[@"parts"] count] || [style[@"parts"] count]>9) return nil;
        for (NSNumber *part in style[@"parts"]) if (integer(part,0,8,-1)<0) return nil;
        for (NSNumber *print in style[@"patterns"]) if (integer(print,0,16,-1)<0) return nil;
        if (i<PCFirstPack) continue;
        NSString *key=keys[address];
        if (!packKey(key) || ids[key]) return nil;
        NSString *image=[NSString stringWithFormat:@"partner-0-%lu.png",(unsigned long)i];
        NSData *png=[NSData dataWithContentsOfFile:[folder stringByAppendingPathComponent:image]];
        NSImage *portrait=png.length ? [[NSImage alloc] initWithData:png] : nil;
        if (!portrait.valid) return nil;
        images[@(i)]=portrait;
        ids[key]=@(i);
        // Studio drafts and undo stacks use the same stable address as disk.
        styles[[@"@" stringByAppendingString:key]]=style;
    }
    NSMutableDictionary *resolved=[data mutableCopy];
    resolved[@"styles"]=[styles copy];
    PCPackCatalog *catalog=[self new];
    catalog->_data=[resolved copy];
    catalog->_ids=[ids copy];
    catalog->_images=[images copy];
    return catalog;
}
@end
#endif

@implementation PCPick
+ (instancetype)load:(NSDictionary *)v kind:(NSInteger)kind {
    if (![v isKindOfClass:NSDictionary.class]) v=nil;
    PCPick *p=[PCPick new];
    p.kind=kind;
    p.index=integer(v[@"index"],0,counts[kind]-1,kind==PCBalls ? 15 : 0);
#ifdef PAW_PACKS
    if (kind==PCCat && packKey(v[@"pack"])) {
        p.packKey=v[@"pack"];
        p.index=0;
    }
#endif
    p.size=integer(v[@"size"],0,2,1);
    p.place=integer(v[@"place"],PCSmart,PCPlayful,PCSmart);
    p.pinX=pinFraction(v[@"x"]);
    p.pinY=pinFraction(v[@"y"]);
    p.display=(uint32_t)integer(v[@"screen"],0,UINT32_MAX,0);
    return p;
}
- (NSInteger)model {
    if (_kind==PCBubu) return _index<2 ? _index : _index+2;
    if (_kind==PCBalls) return _index+25;
    return _index;
}
- (BOOL)figure { return _kind==PCBubu || _kind==PCBalls; }
- (NSString *)styleKey {
    if (_kind==PCDuo || self.group) return @"";
#ifdef PAW_PACKS
    if (_kind==PCCat && _index>=PCFirstPack && _packKey) return [@"@" stringByAppendingString:_packKey];
#endif
    return @(self.model + (self.figure ? 256 : 0)).stringValue;
}
- (BOOL)fixed { return _place>PCSmart && _place<=PCCustom; }
- (int)spot { return _place==PCPlayful ? -2 : (int)_place-1; }
- (BOOL)group { return _kind==PCBalls && self.model==40; }
- (NSDictionary *)values {
#ifdef PAW_PACKS
    if (_kind==PCCat && _packKey)
        return @{@"kind":@(_kind),@"index":@0,@"pack":_packKey,@"size":@(_size),@"place":@(_place),
                 @"screen":@(_display),@"x":@(_pinX),@"y":@(_pinY)};
#endif
    return @{@"kind":@(_kind),@"index":@(_index),@"size":@(_size),@"place":@(_place),
             @"screen":@(_display),@"x":@(_pinX),@"y":@(_pinY)};
}
- (id)copyWithZone:(NSZone *)zone {
    PCPick *pick=[PCPick load:self.values kind:_kind];
#ifdef PAW_PACKS
    pick.index=_index;
#endif
    return pick;
}
@end

static NSInteger defaultLanguage(void) {
    for (NSString *tag in NSLocale.preferredLanguages) {
        if ([tag hasPrefix:@"zh"]) return [tag containsString:@"Hant"] || [tag containsString:@"HK"] ||
            [tag containsString:@"TW"] || [tag containsString:@"MO"] ? 1 : 0;
        if ([tag hasPrefix:@"ja"]) return 3;
        if ([tag hasPrefix:@"ko"]) return 4;
        if ([tag hasPrefix:@"en"]) return 2;
    }
    return 2;
}

@implementation PCModel {
    NSInteger _active;
    NSMutableDictionary<NSString *,NSImage *> *_images;
    NSData *_userPNG;
    NSArray<NSNumber *> *_previousLook;
#ifdef PAW_PACKS
    PCPick *_previous;
    NSDictionary *_offline;
#endif
}
- (instancetype)initForTest:(BOOL)testing {
#ifdef PAW_PACKS
    return [self initForTest:testing catalog:nil];
}
- (instancetype)initForTest:(BOOL)testing catalog:(PCPackCatalog *)catalog {
    NSDictionary *v=testing ? nil : [labPreferences() dictionaryForKey:@"StudioLab1"];
    if (!testing && !v) {
        NSDictionary *legacy=[NSUserDefaults.standardUserDefaults persistentDomainForName:@"com.miniongk.pawcursor"];
        if ([legacy[@"Studio1"] isKindOfClass:NSDictionary.class]) v=legacy[@"Studio1"];
    }
    return [self initForTest:testing values:v catalog:catalog];
#else
    NSDictionary *v=testing ? nil : [NSUserDefaults.standardUserDefaults dictionaryForKey:@"Studio1"];
    return [self initForTest:testing values:v];
#endif
}
- (instancetype)initForTest:(BOOL)testing values:(NSDictionary *)v {
#ifdef PAW_PACKS
    return [self initForTest:testing values:v catalog:nil];
}
- (instancetype)initForTest:(BOOL)testing values:(NSDictionary *)v catalog:(PCPackCatalog *)catalog {
#endif
    if ((self=[super init])) {
        _testing=testing;
#ifdef PAW_PACKS
        _catalog=catalog;
        if (catalog) _data=catalog.data;
        else {
#endif
        NSURL *file=[NSBundle.mainBundle URLForResource:@"Catalog" withExtension:@"json"];
        NSData *raw=file ? [NSData dataWithContentsOfURL:file] : nil;
        _data=raw ? [NSJSONSerialization JSONObjectWithData:raw options:0 error:nil] : nil;
        if ([_data[@"locales"] count]!=5 || [_data[@"sounds"] count]!=16 ||
            ![_data[@"groups"] count] || ![_data[@"styles"] count]) return nil;
        for (NSDictionary *locale in _data[@"locales"]) {
            if ([locale[@"cat"] count]!=(NSUInteger)counts[PCCat] ||
                [locale[@"petMoves"] count]!=(NSUInteger)counts[PCCat]) return nil;
        }
#ifdef PAW_PACKS
        }
        [self readOutfits:v[@"outfits"]];
#else
        NSMutableDictionary *saved=[NSMutableDictionary dictionary];
        if ([v[@"outfits"] isKindOfClass:NSDictionary.class]) {
            for (NSString *key in v[@"outfits"]) {
                NSArray *entry=v[@"outfits"][key];
                if (validAppearance(entry,_data[@"styles"][key])) saved[key]=[entry copy];
            }
        }
        _outfits=[saved copy];
#endif
        _images=[NSMutableDictionary dictionary];
        _firstLaunch=!v;
        _language=integer(v[@"language"],0,4,testing ? 0 : defaultLanguage());
        _active=integer(v[@"active"],0,3,0);
        NSMutableArray *picks=[NSMutableArray array];
        _levels=[NSMutableArray array];
        for (NSInteger k=0;k<4;k++) {
            NSString *key=[NSString stringWithFormat:@"slot%ld",(long)k];
            [picks addObject:[PCPick load:v[key] kind:k]];
            NSString *level=[NSString stringWithFormat:@"gain%ld",(long)k];
            [_levels addObject:@(integer(v[level],0,100,35))];
        }
        _slots=picks;
#ifdef PAW_PACKS
        [self resolve:_slots[PCCat]];
#endif
        NSDictionary *last=v[@"last"];
        if ([last isKindOfClass:NSDictionary.class]) {
            NSInteger k=integer(last[@"kind"],0,3,-1);
            if (k>=0) _previous=[PCPick load:last kind:k];
#ifdef PAW_PACKS
            [self resolve:_previous];
            if (_previous.packKey && storedLook(v[@"lastLook"])) _previousLook=[v[@"lastLook"] copy];
            else
#endif
            if (_previous && validAppearance(v[@"lastLook"],[self style:_previous]))
                _previousLook=[v[@"lastLook"] copy];
        }
        _muted=integer(v[@"mute"],0,1,0);
        _paused=integer(v[@"pause"],0,1,0);
        _play=integer(v[@"play"],0,1,1);
        _yarn=integer(v[@"yarn"],0,1,1);
        _trail=integer(v[@"trail"],0,1,1);
        _shortcut=integer(v[@"shortcut"],0,1,1);
        _reduced=integer(v[@"reduced"],0,1,0);
        _findSpace=integer(v[@"findSpace"],0,1,0);
        _outline=integer(v[@"outline"],0,1,1);
#ifdef PAW_PACKS
        _automaticUpdates=integer(v[@"automaticUpdates"],0,1,1);
        _updateSource=integer(v[@"updateSource"],PCSourceAuto,PCSourceGitHub,PCSourceAuto);
        id checked=v[@"lastUpdateCheck"];
        double stamp=[checked isKindOfClass:NSNumber.class] ? [checked doubleValue] : 0;
        _lastUpdateCheck=stamp>0 && isfinite(stamp) && stamp<=NSDate.date.timeIntervalSince1970+86400 ? stamp : 0;
#endif
        _distance=integer(v[@"distance"],0,2,0);
        _toy=integer(v[@"toy"],0,6,0);
        if ([v[@"png"] isKindOfClass:NSData.class]) {
            _userPNG=v[@"png"];
            _custom=[[NSImage alloc] initWithData:_userPNG];
        }
        if (_toy==6 && !_custom) _toy=0;
    }
    return self;
}
#ifdef PAW_PACKS
- (NSInteger)sourceForRegion:(NSString *)region {
    if (_updateSource!=PCSourceAuto) return _updateSource;
    return [region.uppercaseString isEqual:@"CN"] ? PCSourceGitee : PCSourceGitHub;
}
- (NSTimeInterval)nextCheckDelay:(NSTimeInterval)time {
    if (!_automaticUpdates) return -1;
    if (!_lastUpdateCheck) return 0;
    return fmax(0,fmin(86400,_lastUpdateCheck+86400-time));
}
- (PCPick *)previous {
    return _previous.packKey && !_previous.index ? nil : _previous;
}
- (void)resolve:(PCPick *)pick {
    if (pick.packKey) pick.index=_catalog.ids[pick.packKey].integerValue;
}
- (void)choose:(NSInteger)index forPick:(PCPick *)pick {
    pick.index=index;
    pick.packKey=pick.kind==PCCat ? _data[@"packKeys"][@(index).stringValue] : nil;
}
- (NSDictionary *)storedOutfits {
    if (!_offline.count) return _outfits;
    NSMutableDictionary *all=[_offline mutableCopy];
    [all addEntriesFromDictionary:_outfits];
    return all;
}
- (void)readOutfits:(NSDictionary *)all {
    NSMutableDictionary *saved=[NSMutableDictionary dictionary], *offline=[NSMutableDictionary dictionary];
    if ([all isKindOfClass:NSDictionary.class]) for (NSString *key in all) {
        if (![key isKindOfClass:NSString.class]) continue;
        BOOL external=[key hasPrefix:@"@"];
        if (!external && key.integerValue>=PCFirstPack && key.integerValue<PCLimit) continue;
        if (validAppearance(all[key],_data[@"styles"][key])) saved[key]=[all[key] copy];
        else if (external && packKey([key substringFromIndex:1]) && storedLook(all[key]))
            offline[key]=[all[key] copy];
    }
    _outfits=[saved copy];
    _offline=[offline copy];
}
- (void)useCatalog:(PCPackCatalog *)catalog {
    NSDictionary *stored=[self storedOutfits];
    _catalog=catalog;
    _data=catalog.data;
    [self resolve:_slots[PCCat]];
    [self resolve:_previous];
    [self readOutfits:stored];
}
#endif
- (NSDictionary *)values {
    NSMutableDictionary *v=[@{@"language":@(_language),@"active":@(_active),@"mute":@(_muted),
        @"pause":@(_paused),@"yarn":@(_yarn),@"trail":@(_trail),@"toy":@(_toy),@"play":@(_play),
        @"shortcut":@(_shortcut),@"reduced":@(_reduced),@"findSpace":@(_findSpace),
        @"distance":@(_distance),@"outline":@(_outline),@"outfits":_outfits} mutableCopy];
#ifdef PAW_PACKS
    v[@"outfits"]=[self storedOutfits];
    v[@"automaticUpdates"]=@(_automaticUpdates);
    v[@"updateSource"]=@(_updateSource);
    v[@"lastUpdateCheck"]=@(_lastUpdateCheck);
#endif
    for (NSUInteger k=0;k<4;k++) {
        v[[NSString stringWithFormat:@"slot%lu",(unsigned long)k]]=_slots[k].values;
        v[[NSString stringWithFormat:@"gain%lu",(unsigned long)k]]=_levels[k];
    }
    if (_previous) v[@"last"]=_previous.values;
    if (_previousLook) v[@"lastLook"]=_previousLook;
    if (_userPNG) v[@"png"]=_userPNG;
    return v;
}
- (void)save {
#ifdef PAW_PACKS
    if (!_testing) [labPreferences() setObject:self.values forKey:@"StudioLab1"];
#else
    if (!_testing) [NSUserDefaults.standardUserDefaults setObject:self.values forKey:@"Studio1"];
#endif
}
- (PCPick *)live { return _slots[_active]; }
- (NSDictionary *)style:(PCPick *)pick { return _data[@"styles"][pick.styleKey]; }
- (NSArray<NSNumber *> *)appearance:(PCPick *)pick {
    return _outfits[pick.styleKey] ?: [self style:pick][@"look"];
}
- (NSString *)titleForGroup:(NSDictionary *)group {
    return group[_language<2 ? @"zh" : @"en"] ?: group[@"en"];
}
- (void)select:(PCPick *)pick {
    NSDictionary *next=_outfits;
    if (pick==_previous && _previousLook && validAppearance(_previousLook,[self style:pick])) {
        NSMutableDictionary *restored=[_outfits mutableCopy];
        if ([_previousLook isEqual:[self style:pick][@"look"]]) [restored removeObjectForKey:pick.styleKey];
        else restored[pick.styleKey]=_previousLook;
        next=restored;
    }
    [self select:pick outfits:next];
}
- (void)select:(PCPick *)pick outfits:(NSDictionary *)outfits {
    NSArray *before=[self appearance:self.live];
    NSArray *after=outfits[pick.styleKey] ?: [self style:pick][@"look"];
    if (![pick.values isEqual:self.live.values] || (before!=after && ![before isEqual:after])) {
        _previousLook=before;
        _previous=[self.live copy];
        _active=pick.kind;
        NSMutableArray *a=[_slots mutableCopy];
        a[_active]=[pick copy];
        _slots=a;
    }
    _outfits=[outfits copy];
#ifdef PAW_PACKS
    if (_offline.count) {
        NSMutableDictionary *left=[_offline mutableCopy];
        [left removeObjectsForKeys:_outfits.allKeys];
        _offline=[left copy];
    }
#endif
    _paused=NO;
    [self save];
}
- (NSDictionary *)words { return _data[@"locales"][_language]; }
- (NSString *)local:(NSString *)pipe {
    NSArray *strings=[pipe componentsSeparatedByString:@"|"];
    return strings.count==5 ? strings[_language] : strings.firstObject;
}
- (NSArray<NSString *> *)names:(NSInteger)kind {
    return self.words[@[@"cat",@"bubu",@"balls",@"duo"][kind]];
}
- (NSString *)name:(PCPick *)pick { return [self names:pick.kind][pick.index]; }
- (NSImage *)image:(NSString *)name {
    NSImage *img=_images[name];
    if (!img) {
        NSURL *url=[NSBundle.mainBundle URLForResource:name withExtension:@"png"];
        if (url) img=[[NSImage alloc] initWithContentsOfURL:url];
        if (img) _images[name]=img;
    }
    return img;
}
- (NSImage *)thumb:(PCPick *)pick {
#ifdef PAW_PACKS
    if (pick.kind==PCCat && pick.index>=PCFirstPack) return _catalog.images[@(pick.index)];
#endif
    NSString *key=[NSString stringWithFormat:@"partner-%ld-%ld",(long)pick.kind,(long)pick.model];
    if (pick.kind!=PCDuo) return [self image:key];
    if (!_images[key]) {
        NSImage *cat=[self image:@"partner-0-6"], *bubu=[self image:@"partner-1-0"];
        _images[key]=[NSImage imageWithSize:NSMakeSize(192,128) flipped:NO drawingHandler:^BOOL(NSRect r){
            [cat drawInRect:NSMakeRect(0,0,128,128)];
            [bubu drawInRect:NSMakeRect(93,0,99,99)];
            return YES;
        }];
    }
    return _images[key];
}
- (NSImage *)toyImage:(NSInteger)index {
    if (index==6 && _custom) return _custom;
    return [self image:[NSString stringWithFormat:@"toy-%ld",(long)index]];
}
- (BOOL)importPNG:(NSURL *)url {
    // Store a small local copy, never an alias to an external image.
    CGImageSourceRef src=CGImageSourceCreateWithURL((__bridge CFURLRef)url,NULL);
    if (!src) return NO;
    CGImageRef img=NULL;
    CFStringRef type=CGImageSourceGetType(src);
    if (type && CFEqual(type,(__bridge CFStringRef)UTTypePNG.identifier)) {
        NSDictionary *options=@{(__bridge NSString *)kCGImageSourceCreateThumbnailFromImageAlways:@YES,
            (__bridge NSString *)kCGImageSourceCreateThumbnailWithTransform:@YES,
            (__bridge NSString *)kCGImageSourceThumbnailMaxPixelSize:@128};
        img=CGImageSourceCreateThumbnailAtIndex(src,0,(__bridge CFDictionaryRef)options);
    }
    CFRelease(src);
    if (!img) return NO;
    NSBitmapImageRep *rep=[[NSBitmapImageRep alloc] initWithCGImage:img];
    CGImageRelease(img);
    NSData *png=[rep representationUsingType:NSBitmapImageFileTypePNG properties:@{}];
    NSImage *decoded=png ? [[NSImage alloc] initWithData:png] : nil;
    if (!decoded) return NO;
    _userPNG=png;
    _custom=decoded;
    _toy=6;
    [self save];
    return YES;
}
- (NSInteger)gain:(NSInteger)kind { return _muted ? 0 : _levels[kind].integerValue; }
@end

@implementation PCSound {
    NSMutableDictionary<NSNumber *,AVAudioPlayer *> *_bank;
    NSInteger _gain;
    AVAudioPlayer *_voice;
}
#ifdef PAW_PACKS
- (NSData *)voiceData { return _voice.data; }
#endif
- (instancetype)initWithNames:(NSArray *)names {
    if ((self=[super init])) {
        _bank=[NSMutableDictionary dictionary];
        _gain=-1;
        for (NSUInteger i=0;i<names.count;i++) {
            NSURL *url=[NSBundle.mainBundle URLForResource:names[i] withExtension:@"wav"];
            NSError *err=nil;
            AVAudioPlayer *player=url ? [[AVAudioPlayer alloc] initWithContentsOfURL:url error:&err] : nil;
            if (!player || player.duration<=0) {
                NSLog(@"Cannot load sound %@ (%@)",names[i],err);
                continue;
            }
            _bank[@(i)]=player;
            _loaded++;
        }
    }
    return self;
}
- (void)stop {
    [_voice stop]; _voice=nil;
    for (AVAudioPlayer *p in _bank.allValues) if (p.playing) [p stop];
}
- (void)playFrame:(const DisplayFrame *)frame gain:(NSInteger)gain {
    uint32_t bits=(uint32_t)frame->sounds;
    if (gain!=_gain) {
        _gain=gain;
        _voice.volume=gain/100.f;
        for (AVAudioPlayer *p in _bank.allValues) p.volume=gain/100.f;
        if (gain==0) [self stop];
    }
    if (!bits || gain==0) return;
    if (bits & PCStopVoice) {
        [_voice stop]; _voice=nil;
        for (NSNumber *k in @[@7,@9,@10]) [_bank[k] stop];
    }
    if ((bits & PCPlayVoice) && frame->wav && frame->wavLength>44 && frame->wavLength<=8*1024*1024) {
        // The renderer may reuse this memory as soon as the next tick starts.
        NSData *pcm=[NSData dataWithBytes:frame->wav length:(NSUInteger)frame->wavLength];
        AVAudioPlayer *player=[[AVAudioPlayer alloc] initWithData:pcm error:nil];
        if (player.duration>0) {
            [_voice stop];
            _voice=player;
            _decodedVoices++;
            player.volume=gain/100.f;
            if ([player play]) _triggered++;
        }
    }
    for (NSUInteger i=0;i<16;i++) if (bits & (1u<<i)) {
        AVAudioPlayer *p=_bank[@(i)];
        p.currentTime=0;
        if ([p play]) _triggered++;
    }
}
@end
