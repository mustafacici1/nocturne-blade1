#include <TargetConditionals.h>
#if defined(__APPLE__) && TARGET_OS_IOS

#import <Foundation/Foundation.h>
#import <UIKit/UIKit.h>
#import <CoreFoundation/CoreFoundation.h>
#import <Security/Security.h>
#import <AppTrackingTransparency/AppTrackingTransparency.h>

static volatile int s_attPending = 0;

static void Nocturne_TriggerAttOnActive()
{
    if (@available(iOS 14, *))
    {
        ATTrackingManagerAuthorizationStatus st = [ATTrackingManager trackingAuthorizationStatus];
        if (st != ATTrackingManagerAuthorizationStatusNotDetermined)
        {
            s_attPending = 0;
            return;
        }

        // iOS 15+ silently ignores ATT prompt if requested before UIApplicationStateActive!
        if ([UIApplication sharedApplication].applicationState != UIApplicationStateActive)
        {
            dispatch_after(dispatch_time(DISPATCH_TIME_NOW, (int64_t)(0.35 * NSEC_PER_SEC)), dispatch_get_main_queue(), ^{
                Nocturne_TriggerAttOnActive();
            });
            return;
        }

        [ATTrackingManager requestTrackingAuthorizationWithCompletionHandler:^(ATTrackingManagerAuthorizationStatus status) {
            s_attPending = 0;
        }];
    }
    else
    {
        s_attPending = 0;
    }
}

extern "C" int Nocturne_GetAttStatus()
{
    if (@available(iOS 14, *))
    {
        return (int)[ATTrackingManager trackingAuthorizationStatus];
    }
    return 3; // Authorized pre-iOS 14
}

extern "C" int Nocturne_IsAttPending()
{
    return s_attPending;
}

extern "C" void Nocturne_RequestAtt()
{
    if (@available(iOS 14, *))
    {
        if ([ATTrackingManager trackingAuthorizationStatus] != ATTrackingManagerAuthorizationStatusNotDetermined)
        {
            s_attPending = 0;
            return;
        }
        if (s_attPending != 0)
        {
            return;
        }
        s_attPending = 1;
        dispatch_async(dispatch_get_main_queue(), ^{
            Nocturne_TriggerAttOnActive();
        });
    }
}

// Persistent Keychain storage for Ad-Free unlock (survives app uninstall/reinstall for Apple Guideline 3.1.1 Restore Purchases)
extern "C" int Nocturne_GetKeychainAdFree()
{
    CFMutableDictionaryRef query = CFDictionaryCreateMutable(kCFAllocatorDefault, 5, &kCFTypeDictionaryKeyCallBacks, &kCFTypeDictionaryValueCallBacks);
    CFDictionarySetValue(query, kSecClass, kSecClassGenericPassword);
    CFDictionarySetValue(query, kSecAttrService, CFSTR("com.nocturneblade.paris.adfree"));
    CFDictionarySetValue(query, kSecAttrAccount, CFSTR("ad_free_v1"));
    CFDictionarySetValue(query, kSecReturnData, kCFBooleanTrue);
    CFDictionarySetValue(query, kSecMatchLimit, kSecMatchLimitOne);

    CFTypeRef result = NULL;
    OSStatus status = SecItemCopyMatching(query, &result);
    CFRelease(query);

    int unlocked = 0;
    if (status == errSecSuccess && result != NULL)
    {
        CFDataRef data = (CFDataRef)result;
        if (CFDataGetLength(data) >= 1)
        {
            const UInt8* bytes = CFDataGetBytePtr(data);
            if (bytes != NULL && bytes[0] == 1)
                unlocked = 1;
        }
        CFRelease(result);
    }
    return unlocked;
}

extern "C" void Nocturne_SetKeychainAdFree(int unlocked)
{
    UInt8 flag = (unlocked != 0) ? 1 : 0;
    CFDataRef data = CFDataCreate(kCFAllocatorDefault, &flag, 1);

    CFMutableDictionaryRef query = CFDictionaryCreateMutable(kCFAllocatorDefault, 4, &kCFTypeDictionaryKeyCallBacks, &kCFTypeDictionaryValueCallBacks);
    CFDictionarySetValue(query, kSecClass, kSecClassGenericPassword);
    CFDictionarySetValue(query, kSecAttrService, CFSTR("com.nocturneblade.paris.adfree"));
    CFDictionarySetValue(query, kSecAttrAccount, CFSTR("ad_free_v1"));

    SecItemDelete(query);

    CFDictionarySetValue(query, kSecValueData, data);
    CFDictionarySetValue(query, kSecAttrAccessible, kSecAttrAccessibleAfterFirstUnlock);
    SecItemAdd(query, NULL);

    CFRelease(query);
    CFRelease(data);
}

#endif
