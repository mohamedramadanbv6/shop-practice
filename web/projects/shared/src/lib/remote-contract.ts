import { InjectionToken } from '@angular/core';

/**
 * What the shell hands a remote when it mounts it. A remote never reads the
 * shell's config file: it is given the one thing it needs, which is the address
 * of the API it owns.
 */
export interface RemoteProps {
  /** Base URL of this remote's API, for example http://localhost:5001. */
  apiBaseUrl: string;
  /** The commit the shell itself was built from, shown in the header for comparison. */
  commit?: string;
}

/**
 * Provided by the remote itself, at mount time. When the app runs on its own
 * (`ng serve`, or its own Render URL) nobody provides it and the app falls back
 * to its own config.js.
 */
export const REMOTE_PROPS = new InjectionToken<RemoteProps>('shop.remote-props');

/** The two remotes the shell knows how to load. */
export type RemoteId = 'orders' | 'catalog';

/** The federation contract: what `remoteEntry.js` exports. */
export interface RemoteEntry {
  mount(host: HTMLElement, props: RemoteProps): Promise<void>;
  unmount(): Promise<void>;
}

/**
 * `window.__SHOP_CONFIG__` is written at deploy time by scripts/write-config.mjs.
 * Every app reads the keys it needs from it: the shell takes the four URLs, a
 * remote takes `apiBaseUrl`. One global, one shape, no build-time constants.
 */
export interface ShopConfig {
  ordersApiUrl?: string;
  catalogApiUrl?: string;
  remoteOrdersUrl?: string;
  remoteCatalogUrl?: string;
  apiBaseUrl?: string;
  commit?: string;
}

declare global {
  interface Window {
    __SHOP_CONFIG__?: ShopConfig;
    /** Set by the shell before it imports a remote, so the remote does not boot itself. */
    __SHOP_HOST__?: boolean;
    /** The registry each remote writes itself into when its module is evaluated. */
    __SHOP_REMOTES__?: Record<string, RemoteEntry>;
  }
}
