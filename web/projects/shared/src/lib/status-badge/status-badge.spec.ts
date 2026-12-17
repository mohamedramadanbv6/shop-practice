import { TestBed } from '@angular/core/testing';
import { StatusBadge } from './status-badge';

/**
 * The shared component on its own. It is compiled into both remotes, so this one
 * spec protects both of them.
 */
describe('StatusBadge', () => {
  it('shows the label with the tone the caller asked for', async () => {
    const fixture = TestBed.createComponent(StatusBadge);
    fixture.componentRef.setInput('label', 'low');
    fixture.componentRef.setInput('tone', 'warn');
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;

    expect(element.textContent?.trim()).toBe('low');
    expect(element.querySelector('.badge')?.className).toContain('tone-warn');
  });

  it('is neutral when nobody says otherwise', async () => {
    const fixture = TestBed.createComponent(StatusBadge);
    fixture.componentRef.setInput('label', 'pending');
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('.badge')?.className).toContain('tone-neutral');
  });
});
