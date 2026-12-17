import { InjectionToken, Injectable, inject } from '@angular/core';
import type { RemoteEntry, RemoteId } from '@shop/shared';
import { remoteEntryUrl } from '../config';

/**
 * The runtime import of a remote's entry file.
 *
 * The URL is not known at build time (it comes from config.js), so the bundler
 * must leave this alone: `@vite-ignore` and `webpackIgnore` say so explicitly.
 * The browser then fetches the file from the other origin, which is why every
 * static site in render.yaml sends `Access-Control-Allow-Origin`.
 */
const importAtRuntime = (url: string): Promise<Partial<RemoteEntry>> =>
  import(/* @vite-ignore */ /* webpackIgnore: true */ url) as Promise<Partial<RemoteEntry>>;

/** Swappable in tests, so the loader's caching can be tested without a network. */
export const REMOTE_IMPORTER = new InjectionToken<(url: string) => Promise<Partial<RemoteEntry>>>(
  'shop.remote-importer',
  { providedIn: 'root', factory: () => importAtRuntime },
);

/**
 * Loads a remote once and remembers it.
 *
 * A remote is a module, so importing it twice is free but calling `mount` twice
 * is not. This keeps one import per remote for the life of the page and hands
 * the same entry to every screen that asks for it. A failed load is forgotten,
 * so the next navigation tries again instead of showing a dead screen forever.
 */
@Injectable({ providedIn: 'root' })
export class RemoteLoader {
  private readonly importer = inject(REMOTE_IMPORTER);
  private readonly entries = new Map<RemoteId, Promise<RemoteEntry>>();

  load(id: RemoteId): Promise<RemoteEntry> {
    const existing = this.entries.get(id);

    if (existing) {
      return existing;
    }

    const loading = this.importEntry(id);

    this.entries.set(id, loading);
    loading.catch(() => this.entries.delete(id));

    return loading;
  }

  private async importEntry(id: RemoteId): Promise<RemoteEntry> {
    const url = remoteEntryUrl(id);

    // Tells the remote it is being hosted, so its module does not bootstrap
    // itself into the page the shell already owns.
    window.__SHOP_HOST__ = true;

    const module = await this.importer(url);

    if (typeof module.mount !== 'function') {
      throw new Error(`The remote at ${url} did not export mount().`);
    }

    return {
      mount: module.mount,
      unmount: module.unmount ?? (() => Promise.resolve()),
    };
  }
}
