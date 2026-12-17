/**
 * The shared component library: everything both remotes (and the shell) are
 * allowed to reuse. One import path, `@shop/shared`.
 *
 * The rule for what belongs here: a thing is shared when it looks the same in
 * every app and has no opinion about one app's data. A status badge, a page
 * header and the "turn an HTTP error into a message" helper qualify. An order
 * table does not: it belongs to the orders remote.
 */
export * from './lib/status-badge/status-badge';
export * from './lib/page-header/page-header';
export * from './lib/api-problem';
export * from './lib/remote-contract';
