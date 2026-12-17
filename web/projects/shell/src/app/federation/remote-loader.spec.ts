import { TestBed } from '@angular/core/testing';
import type { RemoteEntry } from '@shop/shared';
import { REMOTE_IMPORTER, RemoteLoader } from './remote-loader';

describe('RemoteLoader', () => {
  function createLoader(importer: (url: string) => Promise<Partial<RemoteEntry>>): RemoteLoader {
    TestBed.configureTestingModule({ providers: [{ provide: REMOTE_IMPORTER, useValue: importer }] });
    return TestBed.inject(RemoteLoader);
  }

  it('imports a remote once and hands the same entry to every caller', async () => {
    let calls = 0;
    const mount = async (): Promise<void> => undefined;
    const loader = createLoader(async () => {
      calls += 1;
      return { mount, unmount: async () => undefined };
    });

    const first = await loader.load('orders');
    const second = await loader.load('orders');

    expect(calls).toBe(1);
    expect(first.mount).toBe(second.mount);
  });

  it('loads the two remotes separately', async () => {
    const urls: string[] = [];
    const loader = createLoader(async (url) => {
      urls.push(url);
      return { mount: async () => undefined, unmount: async () => undefined };
    });

    await loader.load('orders');
    await loader.load('catalog');

    expect(urls).toEqual([
      'http://localhost:4201/remoteEntry.js',
      'http://localhost:4202/remoteEntry.js',
    ]);
  });

  it('forgets a failed load, so the next try starts again', async () => {
    let calls = 0;
    const loader = createLoader(async () => {
      calls += 1;
      throw new Error('offline');
    });

    await expect(loader.load('orders')).rejects.toThrow('offline');
    await expect(loader.load('orders')).rejects.toThrow('offline');

    expect(calls).toBe(2);
  });

  it('rejects an entry file that does not export mount', async () => {
    const loader = createLoader(async () => ({}));

    await expect(loader.load('orders')).rejects.toThrow('did not export mount');
  });
});
