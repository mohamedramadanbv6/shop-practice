import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

/** The shell itself: a header, a nav, one outlet, a footer. Nothing else. */
@Component({
  selector: 'app-root',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  template: `
    <div class="page">
      <nav class="nav">
        <span class="brand">shop</span>
        <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Home</a>
        <a routerLink="/orders" routerLinkActive="active">Orders</a>
        <a routerLink="/catalog" routerLinkActive="active">Catalog</a>
        <span class="spacer"></span>
        <span class="tag">shell</span>
      </nav>

      <main>
        <router-outlet />
      </main>

      <footer>
        <p>
          Shell, two remotes and two APIs, each deployed on its own, on the free tiers of Render and
          GitHub Actions.
        </p>
      </footer>
    </div>
  `,
  styles: `
    .page {
      max-width: 1080px;
      margin: 0 auto;
      padding: 1.5rem 1.25rem 3rem;
    }

    .nav {
      display: flex;
      align-items: center;
      gap: 1rem;
      padding: 0.6rem 0.9rem;
      margin-bottom: 1.25rem;
      border: 1px solid #e3e5ea;
      border-radius: 999px;
      background: #ffffff;
    }

    .brand {
      font-weight: 700;
      letter-spacing: 0.04em;
      text-transform: uppercase;
      font-size: 0.8rem;
      color: #1b1d22;
    }

    .nav a {
      text-decoration: none;
      font-size: 0.9rem;
      color: #5b616e;
      padding: 0.2rem 0.35rem;
      border-radius: 6px;
    }

    .nav a.active {
      color: #2f5bd7;
      background: #eef2fe;
      font-weight: 600;
    }

    .spacer {
      flex: 1;
    }

    .tag {
      font-size: 0.7rem;
      text-transform: uppercase;
      letter-spacing: 0.08em;
      color: #5b616e;
      border: 1px solid #e3e5ea;
      border-radius: 999px;
      padding: 0.1rem 0.5rem;
    }

    main {
      min-height: 60vh;
    }

    footer {
      margin-top: 2rem;
      border-top: 1px solid #e3e5ea;
      padding-top: 1rem;
      color: #5b616e;
      font-size: 0.8rem;
    }

    footer p {
      margin: 0;
    }
  `,
})
export class Shell {}
