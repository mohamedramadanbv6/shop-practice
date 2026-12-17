// Development copy. `ng serve` serves the app's entry as /main.js (no hash), so
// this file works as-is against a running dev server. The build overwrites it in
// dist/ with the hashed filename (scripts/write-remote-entry.mjs).
export async function mount(host, props) {
  await import('./main.js');
  const remote = window.__SHOP_REMOTES__?.['remote-orders'];
  if (!remote) {
    throw new Error('remote-orders loaded but did not register itself');
  }
  return remote.mount(host, props);
}

export async function unmount() {
  const remote = window.__SHOP_REMOTES__?.['remote-orders'];
  return remote ? remote.unmount() : undefined;
}
