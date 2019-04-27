//
//  ReplayKitHandler.m
//  ReplayKitIOS
//
//  Created by Ayyappa J on 05/02/19.
//  Copyright © 2019 Ayyappa J. All rights reserved.
//

#import <Foundation/Foundation.h>
#import "ReplayKitHandler.h"
#import <ReplayKit/ReplayKit.h>

@implementation ReplayKitHandler

+ (ReplayKitHandler*) instance
{
    static ReplayKitHandler *sharedInstance = nil;
    @synchronized (self)
    {
        if(sharedInstance == nil)
            sharedInstance = [[self alloc] init];
    }
    
    return sharedInstance;
}

- (void) startRecording : (BOOL)useMicroPhone
{
    
}

- (void) stopRecording
{
    
}

@end
