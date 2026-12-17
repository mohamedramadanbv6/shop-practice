import { HttpErrorResponse } from '@angular/common/http';
import { describeProblem } from './api-problem';

/**
 * The helper both remotes use to turn a failed call into something readable. The
 * two APIs answer the same shape, so this one spec covers both.
 */
describe('describeProblem', () => {
  it('takes the message and the field errors out of a validation problem', () => {
    const response = new HttpErrorResponse({
      status: 400,
      error: {
        title: 'One or more validation errors occurred.',
        errors: { customerName: ['Customer name is required.'] },
      },
    });

    const problem = describeProblem(response);

    expect(problem.message).toBe('One or more validation errors occurred.');
    expect(problem.fieldErrors['customerName']).toEqual(['Customer name is required.']);
  });

  it('says the API is unreachable when nothing came back', () => {
    const problem = describeProblem(new Error('boom'));

    expect(problem.message).toContain('Could not reach the API');
    expect(problem.fieldErrors).toEqual({});
  });
});

describe('describeProblem, when the request never reached the API', () => {
  it('says so in plain words instead of repeating the browser message', () => {
    const response = new HttpErrorResponse({
      status: 0,
      error: new ProgressEvent('error'),
    });

    expect(describeProblem(response).message).toContain('Could not reach the API');
  });
});
