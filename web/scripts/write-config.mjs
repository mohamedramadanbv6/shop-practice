// Writes the two files every app needs at deploy time, from environment variables:
//
//   public/config.js    where this app finds its APIs and its remotes
//   public/version.json which commit this build came from
//
// Usage: node scripts/write-config.mjs <shell|remote-orders|remote-catalog>
//
// Render runs this before `ng build` (see the build commands in render.yaml) and
// sets RENDER_GIT_COMMIT itself. Locally, with no variables set, the output points
// at the ports `npm run start:*` uses, which is what you want while developing.

import { writeFileSync } from 'node:fs';

const app = process.argv[2];

if (!app) {
  throw new Error('Usage: node scripts/write-config.mjs <shell|remote-orders|remote-catalog>');
}

// Render's blueprint can hand over a bare hostname (api-orders-testing.onrender.com),
// so add the scheme when it is missing. A URL always wins as written.
const asUrl = (value, fallback) => {
  const raw = value && value.length > 0 ? value : fallback;
  return raw.includes('://') ? raw : `https://${raw}`;
};

const commit = process.env.RENDER_GIT_COMMIT ?? 'local';

/** Each app reads only the keys it needs from the same global. */
const configFor = {
  shell: () => ({
    ordersApiUrl: asUrl(process.env.ORDERS_API_URL, 'http://localhost:5001'),
    catalogApiUrl: asUrl(process.env.CATALOG_API_URL, 'http://localhost:5002'),
    remoteOrdersUrl: asUrl(process.env.REMOTE_ORDERS_URL, 'http://localhost:4201'),
    remoteCatalogUrl: asUrl(process.env.REMOTE_CATALOG_URL, 'http://localhost:4202'),
    commit,
  }),
  'remote-orders': () => ({
    apiBaseUrl: asUrl(process.env.ORDERS_API_URL, 'http://localhost:5001'),
    commit,
  }),
  'remote-catalog': () => ({
    apiBaseUrl: asUrl(process.env.CATALOG_API_URL, 'http://localhost:5002'),
    commit,
  }),
};

const build = configFor[app];

if (!build) {
  throw new Error(`Unknown app "${app}". Expected shell, remote-orders or remote-catalog.`);
}

const config = `window.__SHOP_CONFIG__ = ${JSON.stringify(build(), null, 2)};\n`;

writeFileSync(`projects/${app}/public/config.js`, config, 'utf8');
writeFileSync(`projects/${app}/public/version.json`, `${JSON.stringify({ commit })}\n`, 'utf8');

console.log(`${app}: config.js and version.json written (commit ${commit})`);
