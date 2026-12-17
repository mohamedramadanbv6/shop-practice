import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageHeader } from '@shop/shared';
import { shellConfig } from '../config';

/**
 * The landing page. It exists to make the wiring visible: which API each remote
 * calls, and where the two remote entry files are loaded from.
 */
@Component({
  selector: 'shop-home',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, PageHeader],
  template: `
    <shop-page-header
      title="Two remotes, two APIs, one shell"
      subtitle="The shell owns the layout and the routing. Each screen below is a separate app, built and deployed on its own, loaded here at runtime."
      [commit]="commit"
    />

    <div class="cards">
      <article class="card">
        <h2>Orders</h2>
        <p>Loaded from <code>{{ ordersRemote }}</code></p>
        <p class="muted">Talks to <code>{{ ordersApi }}</code></p>
        <a routerLink="/orders">Open the orders remote</a>
      </article>

      <article class="card">
        <h2>Catalog</h2>
        <p>Loaded from <code>{{ catalogRemote }}</code></p>
        <p class="muted">Talks to <code>{{ catalogApi }}</code></p>
        <a routerLink="/catalog">Open the catalog remote</a>
      </article>
    </div>
  `,
  styles: `
    .cards {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
      gap: 1rem;
      margin-top: 1.25rem;
    }

    .card {
      border: 1px solid #e3e5ea;
      border-radius: 12px;
      background: #ffffff;
      padding: 1.25rem;
    }

    h2 {
      margin: 0 0 0.5rem;
      font-size: 1.1rem;
    }

    p {
      margin: 0.25rem 0;
      font-size: 0.9rem;
    }

    .muted {
      color: #5b616e;
    }

    a {
      display: inline-block;
      margin-top: 0.75rem;
      font-weight: 600;
    }
  `,
})
export class Home {
  protected readonly commit = shellConfig.commit;
  protected readonly ordersApi = shellConfig.ordersApiUrl;
  protected readonly catalogApi = shellConfig.catalogApiUrl;
  protected readonly ordersRemote = 'REMOTE_ORDERS_URL/remoteEntry.js';
  protected readonly catalogRemote = 'REMOTE_CATALOG_URL/remoteEntry.js';
}
