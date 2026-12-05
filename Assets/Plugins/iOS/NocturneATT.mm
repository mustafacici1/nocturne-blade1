#import <Foundation/Foundation.h>
#if __has_include(<AppTrackingTransparency/AppTrackingTransparency.h>)
#import <AppTrackingTransparency/AppTrackingTransparency.h>
#endif

extern "C" {
    void Nocturne_RequestATT() {
#if __has_include(<AppTrackingTransparency/AppTrackingTransparency.h>)
        if (@available(iOS 14.0, *)) {
            dispatch_async(dispatch_get_main_queue(), ^{
                if (ATTrackingManager.trackingAuthorizationStatus == ATTrackingManagerAuthorizationStatusNotDetermined) {
                    [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus status) {
                        NSLog(@"[NocturneBlade ATT] Authorization status: %lu", (unsigned long)status);
                    }];
                }
            });
        }
#endif
    }
}
