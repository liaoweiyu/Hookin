#import <UIKit/UIKit.h>
#import <Photos/Photos.h>
#import <MobileCoreServices/MobileCoreServices.h>
#import <UniformTypeIdentifiers/UniformTypeIdentifiers.h>

extern "C" {
    void OpenVideoPicker();
    void DeleteCachedVideo(const char* filePath);
}

@interface VideoPickerDelegate : NSObject <UINavigationControllerDelegate, UIImagePickerControllerDelegate>
@property (nonatomic, strong) UIImagePickerController *strongPicker;
@property (nonatomic, weak) UIViewController *unityViewController;
@property (class, nonatomic, strong) NSMutableSet<VideoPickerDelegate *> *activeDelegates;
@end

@implementation VideoPickerDelegate

// 静态集合用于持有 delegate，防止释放
static NSMutableSet *_activeDelegates = nil;
+ (NSMutableSet *)activeDelegates {
    if (!_activeDelegates) {
        _activeDelegates = [NSMutableSet new];
    }
    return _activeDelegates;
}

- (instancetype)init {
    self = [super init];
    if (self) {
        [[self.class activeDelegates] addObject:self];
    }
    return self;
}

- (void)dealloc {
    [[self.class activeDelegates] removeObject:self];
}

#pragma mark - UIImagePickerControllerDelegate

- (void)imagePickerController:(UIImagePickerController *)picker didFinishPickingMediaWithInfo:(NSDictionary<UIImagePickerControllerInfoKey, id> *)info {
    NSString *mediaType = info[UIImagePickerControllerMediaType];
    if (![self isMovieType:mediaType]) {
        NSLog(@"[VideoPicker] Selected media is not video.");
        [self dismissPicker:picker];
        return;
    }

    NSURL *sourceURL = info[UIImagePickerControllerMediaURL];
    PHAsset *asset = nil;

    if (!sourceURL && info[UIImagePickerControllerPHAsset]) {
        asset = info[UIImagePickerControllerPHAsset];
    } else if (!sourceURL && info[UIImagePickerControllerReferenceURL]) {
        NSURL *refURL = info[UIImagePickerControllerReferenceURL];
        PHFetchResult *result = [PHAsset fetchAssetsWithALAssetURLs:@[refURL] options:nil];
        asset = result.firstObject;
    }

    if (!sourceURL && !asset) {
        NSLog(@"[VideoPicker] Failed to get video asset.");
        [self dismissPicker:picker];
        return;
    }

    if (asset) {
        [self handlePHAsset:asset completion:^(NSURL *tempURL) {
            if (tempURL) {
                [self sendVideoToUnity:tempURL];
            }
            [self dismissPicker:picker];
        }];
    } else {
        [self copyVideoToSandbox:sourceURL completion:^(NSURL *sandboxURL) {
            if (sandboxURL) {
                [self sendVideoToUnity:sandboxURL];
            }
            [self dismissPicker:picker];
        }];
    }
}

- (void)imagePickerControllerDidCancel:(UIImagePickerController *)picker {
    [self dismissPicker:picker];
}

#pragma mark - Utility

- (BOOL)isMovieType:(NSString *)mediaType {
    if (@available(iOS 14.0, *)) {
        UTType *type = [UTType typeWithIdentifier:mediaType];
        return [type conformsToType:UTTypeMovie];
    } else {
        return UTTypeConformsTo((__bridge CFStringRef)mediaType, kUTTypeMovie);
    }
}

- (void)dismissPicker:(UIImagePickerController *)picker {
    dispatch_async(dispatch_get_main_queue(), ^{
        [picker dismissViewControllerAnimated:YES completion:^{
            [VideoPickerDelegate.activeDelegates removeObject:self];
            self.strongPicker = nil;
        }];
    });
}

- (void)sendVideoToUnity:(NSURL *)fileURL {
    NSString *encodedPath = [fileURL.path stringByAddingPercentEncodingWithAllowedCharacters:[NSCharacterSet URLPathAllowedCharacterSet]];
    const char *utf8Path = [encodedPath UTF8String];

    UnitySendMessage("IOSVideoManager", "OnVideoSelected", utf8Path);
}

- (void)handlePHAsset:(PHAsset *)asset completion:(void(^)(NSURL *))completion {
    PHVideoRequestOptions *options = [PHVideoRequestOptions new];
    options.version = PHVideoRequestOptionsVersionOriginal;
    options.deliveryMode = PHVideoRequestOptionsDeliveryModeHighQualityFormat;

    [[PHImageManager defaultManager] requestAVAssetForVideo:asset options:options resultHandler:^(AVAsset *avAsset, AVAudioMix *audioMix, NSDictionary *info) {
        if (![avAsset isKindOfClass:[AVURLAsset class]]) {
            NSLog(@"[VideoPicker] Unsupported AVAsset: %@", [avAsset class]);
            completion(nil);
            return;
        }

        NSURL *sourceURL = ((AVURLAsset *)avAsset).URL;
        [self copyVideoToSandbox:sourceURL completion:completion];
    }];
}

- (void)copyVideoToSandbox:(NSURL *)sourceURL completion:(void(^)(NSURL *))completion {
    NSString *sandboxDir = [NSSearchPathForDirectoriesInDomains(NSDocumentDirectory, NSUserDomainMask, YES).firstObject stringByAppendingPathComponent:@"VideoCache"];

    NSError *error = nil;
    [[NSFileManager defaultManager] createDirectoryAtPath:sandboxDir withIntermediateDirectories:YES attributes:nil error:&error];
    if (error) {
        NSLog(@"[VideoPicker] Failed to create dir: %@", error);
        completion(nil);
        return;
    }

    NSURL *destURL = [NSURL fileURLWithPath:[sandboxDir stringByAppendingPathComponent:sourceURL.lastPathComponent]];
    [[NSFileManager defaultManager] removeItemAtURL:destURL error:nil];

    BOOL success = [[NSFileManager defaultManager] copyItemAtURL:sourceURL toURL:destURL error:&error];
    if (!success || error) {
        NSLog(@"[VideoPicker] Copy failed: %@", error);
        completion(nil);
        return;
    }

    NSLog(@"[VideoPicker] Video copied to sandbox: %@", destURL.path);
    completion(destURL);
}

@end

#pragma mark - C Functions for Unity

extern "C" void OpenVideoPicker() {
    dispatch_async(dispatch_get_main_queue(), ^{
        UIImagePickerController *picker = [[UIImagePickerController alloc] init];
        picker.sourceType = UIImagePickerControllerSourceTypePhotoLibrary;

        if (@available(iOS 14.0, *)) {
            picker.mediaTypes = @[UTTypeMovie.identifier];
        } else {
            picker.mediaTypes = @[(NSString *)kUTTypeMovie];
        }

        VideoPickerDelegate *delegate = [[VideoPickerDelegate alloc] init];
        delegate.strongPicker = picker;
        picker.delegate = delegate;

        UIViewController *rootVC = UnityGetGLViewController();
        [rootVC presentViewController:picker animated:YES completion:nil];
    });
}

extern "C" void DeleteCachedVideo(const char* filePath) {
    if (!filePath) return;

    NSString *path = [NSString stringWithUTF8String:filePath];
    if (![[NSFileManager defaultManager] fileExistsAtPath:path]) return;

    NSError *error = nil;
    [[NSFileManager defaultManager] removeItemAtPath:path error:&error];
    if (error) {
        NSLog(@"[VideoPicker] Delete file failed: %@", error);
    }
}
