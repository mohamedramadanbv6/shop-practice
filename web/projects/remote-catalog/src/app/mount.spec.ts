import { mount, unmount } from './mount';

/**
 * The catalog remote proves the same contract as the orders one: an entry file
 * that mounts a whole Angular app into an element the shell owns.
 */
describe('the catalog remote entry', () => {
  it('mounts into the element it is handed and unmounts cleanly', async () => {
    const host = document.createElement('div');
    document.body.appendChild(host);

    await mount(host, { apiBaseUrl: 'http://localhost:5002' });
    await new Promise((resolve) => setTimeout(resolve, 0));

    expect(host.textContent).toContain('Catalog');

    await unmount();

    expect(host.childElementCount).toBe(0);
  });
});
