//
//  ReplayKitHandler.h
//  ReplayKitIOS
//
//  Created by Ayyappa J on 05/02/19.
//  Copyright © 2019 Ayyappa J. All rights reserved.
//

#ifndef ReplayKitHandler_h
#define ReplayKitHandler_h

@interface ReplayKitHandler : NSObject
+ (ReplayKitHandler*) instance;

- (void) startRecording : (BOOL)useMicroPhone;
- (void) stopRecording;

@end


#endif /* ReplayKitHandler_h */
