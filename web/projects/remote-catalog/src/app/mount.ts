import { ApplicationRef, createComponent } from '@angular/core';
import { createApplication } from '@angular/platform-browser';
import { REMOTE_PROPS, type RemoteProps } from '@shop/shared';
import { RemoteCatalog } from './app';
import { appConfig } from './app.config';

/**
 * The federation entry, in the framework's own terms.
 *
 * `mount` creates an Angular application rooted in the host's element instead of
 * in <body>, so this app's injector, change detection and providers are its own
 * and the shell's are untouched. `props` is provided at that root, which is how
 * the API address gets in.
 */
let application: ApplicationRef | null = null;
let hostElement: HTMLElement | null = null;

export async function mount(host: HTMLElement, props: RemoteProps): Promise<void> {
  // Navigating away and back mounts the same remote again; the previous
  // application is gone by then, but a slow unmount must not leave two behind.
  if (application) {
    application.destroy();
    application = null;
  }

  const app = await createApplication({
    providers: [...(appConfig.providers ?? []), { provide: REMOTE_PROPS, useValue: props }],
  });

  const component = createComponent(RemoteCatalog, { environmentInjector: app.injector });

  app.attachView(component.hostView);
  app.tick();

  host.replaceChildren(component.location.nativeElement);

  application = app;
  hostElement = host;
}

export async function unmount(): Promise<void> {
  application?.destroy();
  application = null;

  // The shell owns the slot element; leave it as empty as we found it.
  hostElement?.replaceChildren();
  hostElement = null;
}
