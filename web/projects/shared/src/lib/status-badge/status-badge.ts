import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** How a badge should read at a glance. The component does not know what "paid" means. */
export type BadgeTone = 'neutral' | 'ok' | 'warn' | 'bad';

/**
 * The one component both remotes show: a small coloured label.
 *
 * It takes a label and a tone, never a domain status. Each app maps its own
 * statuses to a tone (`pending` -> warn, `out` -> bad), so the badge stays
 * reusable and the mapping stays next to the data it describes.
 */
@Component({
  selector: 'shop-status-badge',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<span class="badge" [class]="'badge tone-' + tone()">{{ label() }}</span>`,
  styles: `
    .badge {
      display: inline-block;
      padding: 0.15rem 0.55rem;
      border-radius: 999px;
      border: 1px solid transparent;
      font-size: 0.75rem;
      font-weight: 600;
      letter-spacing: 0.02em;
      text-transform: uppercase;
      white-space: nowrap;
    }

    .tone-neutral {
      background: #f1f2f5;
      border-color: #e3e5ea;
      color: #5b616e;
    }

    .tone-ok {
      background: #e8f5ee;
      border-color: #bfe3cf;
      color: #1d6b41;
    }

    .tone-warn {
      background: #fff5e6;
      border-color: #f2d9ae;
      color: #8a5a12;
    }

    .tone-bad {
      background: #fdecec;
      border-color: #f3c9c9;
      color: #97231f;
    }
  `,
})
export class StatusBadge {
  readonly label = input.required<string>();
  readonly tone = input<BadgeTone>('neutral');
}
