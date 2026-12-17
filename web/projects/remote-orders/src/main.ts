import { bootstrapApplication } from '@angular/platform-browser';
import { RemoteOrders } from './app/app';
import { appConfig } from './app/app.config';
import { mount, unmount } from './app/mount';

const REMOTE_ID = 'remote-orders';

// The federation contract, in two halves.
//
// 1. Every remote writes itself into this registry when its module is evaluated.
//    The entry file (remoteEntry.js) reads it, which is why the entry does not
//    depend on how the app's own bootstrap code was bundled.
window.__SHOP_REMOTES__ = {
  ...(window.__SHOP_REMOTES__ ?? {}),
  [REMOTE_ID]: { mount, unmount },
};

// 2. The same file is also a normal Angular entry point. The shell sets
//    __SHOP_HOST__ before importing this module; opening this app's own URL does
//    not, and it boots itself into <shop-remote-orders> as usual.
if (!window.__SHOP_HOST__) {
  bootstrapApplication(RemoteOrders, appConfig).catch((error: unknown) => console.error(error));
}

export { mount, unmount };
