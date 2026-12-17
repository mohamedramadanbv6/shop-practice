import type { VersionInfo } from '@shop/contracts';
import type { ShopConfig } from '@shop/shared';

/**
 * What this app needs when it runs on its own: the address of the catalog API.
 * When the shell mounts it, the same value arrives as a mount prop instead and
 * this file is never read (see catalog-api.ts).
 */
const config: ShopConfig = window.__SHOP_CONFIG__ ?? {};

export const apiBaseUrl: string = (config.apiBaseUrl ?? 'http://localhost:5002').replace(/\/+$/, '');

/**
 * Which build of this remote is running.
 *
 * `import.meta.url` is this module's own URL, so `version.json` resolves to the
 * copy sitting next to it on the remote's own site, even though the page belongs
 * to the shell. That is the only way a micro frontend can honestly report its own
 * build rather than its host's.
 */
export async function loadBuildCommit(): Promise<string> {
  try {
    const url = new URL('version.json', import.meta.url);
    const response = await fetch(url, { cache: 'no-store' });

    if (!response.ok) {
      return 'local';
    }

    const body = (await response.json()) as VersionInfo;
    return body.commit ?? 'local';
  } catch {
    return 'local';
  }
}
