#import <AppTrackingTransparency/AppTrackingTransparency.h>

typedef void (*CometCarAttCallback)(int status);

// Returns the current ATT status. 0 means not determined.
extern "C" int CometCarAttGetStatus() {
  if (@available(iOS 14, *)) {
    return (int)[ATTrackingManager trackingAuthorizationStatus];
  }
  return 3;
}

// Requests ATT and reports the result on the main thread.
// callback receives the native authorization status.
extern "C" void CometCarAttRequest(CometCarAttCallback callback) {
  if (@available(iOS 14, *)) {
    [ATTrackingManager
        requestTrackingAuthorizationWithCompletionHandler:^(
            ATTrackingManagerAuthorizationStatus status) {
          dispatch_async(dispatch_get_main_queue(), ^{
            if (callback) {
              callback((int)status);
            }
          });
        }];
    return;
  }

  if (callback) {
    callback(3);
  }
}
