#import <SafariServices/SafariServices.h>
#import <UIKit/UIKit.h>

extern UIViewController *UnityGetGLViewController();

// Presents url in SFSafariViewController so the address bar and
// certificate stay visible. url is a UTF-8 C string.
extern "C" void CometCarOpenSafariView(const char *url) {
  if (url == NULL) {
    return;
  }

  NSString *urlString = [NSString stringWithUTF8String:url];
  NSURL *nsUrl = [NSURL URLWithString:urlString];
  if (nsUrl == nil) {
    return;
  }

  SFSafariViewController *safariViewController =
      [[SFSafariViewController alloc] initWithURL:nsUrl];
  UIViewController *rootViewController = UnityGetGLViewController();
  [rootViewController presentViewController:safariViewController
                                   animated:YES
                                 completion:nil];
}
