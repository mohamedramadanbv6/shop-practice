import { Routes } from '@angular/router';
import { RemoteHost } from './federation/remote-host';
import { Home } from './pages/home';
import { shellConfig } from './config';

/**
 * Three routes. The two remote routes are the same component with different
 * route data: which remote to load, and which API to hand it. Nothing about
 * orders or catalog is compiled into the shell.
 */
export const routes: Routes = [
  { path: '', component: Home, pathMatch: 'full' },
  {
    path: 'orders',
    component: RemoteHost,
    data: { remote: 'orders', props: { apiBaseUrl: shellConfig.ordersApiUrl, commit: shellConfig.commit } },
  },
  {
    path: 'catalog',
    component: RemoteHost,
    data: { remote: 'catalog', props: { apiBaseUrl: shellConfig.catalogApiUrl, commit: shellConfig.commit } },
  },
  { path: '**', redirectTo: '' },
];
