/**
 * Shapes that are not specific to one API.
 *
 * RFC 9457 problem details: what both APIs answer with when a request fails,
 * because both use the same `Result<T>` -> HTTP mapping.
 */
export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

/** What `GET /version` answers on both APIs, and what `version.json` holds on every site. */
export interface VersionInfo {
  commit: string;
}
