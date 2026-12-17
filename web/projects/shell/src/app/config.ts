import type { RemoteId, ShopConfig } from '@shop/shared';

/**
 * Everything this shell needs to know about where things live, read from
 * `config.js` at load time. The fallbacks are the ports `npm run start:*` uses,
 * so `npm run start:shell` works on a clean machine with no setup.
 */
const config: ShopConfig = window.__SHOP_CONFIG__ ?? {};

export const shellConfig = {
  ordersApiUrl: config.ordersApiUrl ?? 'http://localhost:5001',
  catalogApiUrl: config.catalogApiUrl ?? 'http://localhost:5002',
  commit: config.commit ?? 'local',
};

/** The full URL of a remote's entry file: the one stable name each remote publishes. */
export function remoteEntryUrl(id: RemoteId): string {
  const base =
    id === 'orders'
      ? (config.remoteOrdersUrl ?? 'http://localhost:4201')
      : (config.remoteCatalogUrl ?? 'http://localhost:4202');

  return `${base.replace(/\/+$/, '')}/remoteEntry.js`;
}
