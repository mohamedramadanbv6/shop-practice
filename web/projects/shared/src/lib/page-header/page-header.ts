import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/**
 * The heading every screen starts with: a title, one line of context, and the
 * commit the running build came from. The commit is here because it is the first
 * question anyone asks when a deployed screen looks wrong.
 */
@Component({
  selector: 'shop-page-header',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <header class="page-header">
      <div class="titles">
        <h1>{{ title() }}</h1>
        @if (subtitle()) {
          <p>{{ subtitle() }}</p>
        }
      </div>
      <dl class="meta">
        <div>
          <dt>Build</dt>
          <dd>{{ commit() }}</dd>
        </div>
      </dl>
    </header>
  `,
  styles: `
    .page-header {
      display: flex;
      align-items: flex-start;
      justify-content: space-between;
      gap: 1.5rem;
      padding: 1.25rem 1.5rem;
      border: 1px solid #e3e5ea;
      border-radius: 12px;
      background: #ffffff;
      box-shadow: 0 1px 2px rgb(16 24 40 / 6%);
    }

    h1 {
      margin: 0;
      font-size: 1.4rem;
      line-height: 1.2;
      color: #1b1d22;
    }

    p {
      margin: 0.35rem 0 0;
      max-width: 52ch;
      color: #5b616e;
      font-size: 0.9rem;
    }

    .meta {
      margin: 0;
      text-align: right;
    }

    dt {
      font-size: 0.7rem;
      text-transform: uppercase;
      letter-spacing: 0.06em;
      color: #5b616e;
    }

    dd {
      margin: 0.15rem 0 0;
      font-family: ui-monospace, 'Cascadia Code', Menlo, Consolas, monospace;
      font-size: 0.8rem;
      color: #1b1d22;
    }
  `,
})
export class PageHeader {
  readonly title = input.required<string>();
  readonly subtitle = input('');
  readonly commit = input('local');
}
