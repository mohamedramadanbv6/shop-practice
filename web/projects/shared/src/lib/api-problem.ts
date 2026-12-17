import { HttpErrorResponse } from '@angular/common/http';
import type { ProblemDetails } from '@shop/contracts';

/** What both remotes show after a failed call: one sentence and per-field messages. */
export interface ApiProblem {
  message: string;
  fieldErrors: Record<string, string[]>;
}

const UNREACHABLE = 'Could not reach the API. Check that it is running and reachable.';

/**
 * Turns whatever came back into something a person can read.
 *
 * Both APIs answer a validation failure with RFC 9457 problem details whose
 * `errors` object is keyed by the JSON field name, so the same helper puts each
 * message under the right input in either app. When the request never reached the
 * API at all, the technical message ("Http failure response for ...") is not
 * something to show anyone, so it is replaced with a sentence that says what to
 * check.
 */
export function describeProblem(error: unknown): ApiProblem {
  if (error instanceof HttpErrorResponse) {
    const problem = error.error as ProblemDetails | null;
    const message = problem?.detail ?? problem?.title;

    if (message) {
      return { message, fieldErrors: problem?.errors ?? {} };
    }

    // Status 0 means no response: the API is down, the URL is wrong, or CORS
    // refused the request.
    return { message: error.status === 0 ? UNREACHABLE : error.message, fieldErrors: {} };
  }

  return { message: UNREACHABLE, fieldErrors: {} };
}
