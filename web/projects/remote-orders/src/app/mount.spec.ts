import { mount, unmount } from './mount';

/**
 * The one thing that must be true for the micro frontend to work: the entry can
 * put the app inside a plain element it did not create, and take it away again.
 * Everything else about the screen is ordinary Angular.
 */
describe('the orders remote entry', () => {
  it('mounts into the element it is handed and unmounts cleanly', async () => {
    const host = document.createElement('div');
    document.body.appendChild(host);

    await mount(host, { apiBaseUrl: 'http://localhost:5001' });
    await new Promise((resolve) => setTimeout(resolve, 0));

    expect(host.textContent).toContain('Orders');
    expect(host.querySelector('shop-page-header')).not.toBeNull();

    await unmount();

    expect(host.childElementCount).toBe(0);
  });
});
