import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import type { RemoteEntry, RemoteId, RemoteProps } from '@shop/shared';
import { RemoteLoader } from './remote-loader';

/**
 * The slot a remote is mounted into.
 *
 * It is a route component: the route data says which remote and which API it
 * should talk to, and this class does the three things a host has to do: load the
 * entry, mount it into its own element, and unmount it when the route goes away.
 * Everything the remote draws stays inside `.slot`; the shell keeps its header,
 * its nav and its routing.
 */
@Component({
  selector: 'shop-remote-host',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (error(); as message) {
      <div class="error" role="alert">
        <strong>This remote could not be loaded.</strong>
        <p>{{ message }}</p>
        <p class="hint">
          Check that its site is up and that <code>remoteEntry.js</code> is reachable from here.
        </p>
      </div>
    }
    <div class="slot" #slot></div>
  `,
  styles: `
    .slot {
      display: block;
    }

    .error {
      border: 1px solid #f3c9c9;
      background: #fdecec;
      color: #97231f;
      border-radius: 12px;
      padding: 1rem 1.25rem;
    }

    .error p {
      margin: 0.35rem 0 0;
    }

    .hint {
      color: #7c3b38;
      font-size: 0.85rem;
    }
  `,
})
export class RemoteHost implements AfterViewInit, OnDestroy {
  readonly remote = input.required<RemoteId>();
  readonly props = input.required<RemoteProps>();

  private readonly slot = viewChild.required<ElementRef<HTMLElement>>('slot');
  private readonly loader = inject(RemoteLoader);

  protected readonly error = signal<string | null>(null);

  private entry: RemoteEntry | null = null;
  private destroyed = false;

  async ngAfterViewInit(): Promise<void> {
    try {
      const entry = await this.loader.load(this.remote());

      // The user may have navigated away while the entry file was in flight.
      if (this.destroyed) {
        return;
      }

      this.entry = entry;
      await entry.mount(this.slot().nativeElement, this.props());
    } catch (error: unknown) {
      this.error.set(error instanceof Error ? error.message : 'Unknown error');
    }
  }

  async ngOnDestroy(): Promise<void> {
    this.destroyed = true;

    const entry = this.entry;
    this.entry = null;

    if (entry) {
      await entry.unmount();
    }
  }
}
