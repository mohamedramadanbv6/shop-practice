# @shop/contracts

The DTOs the browser is allowed to depend on: `Order`, `Product`, `ProblemDetails`.

Why a separate folder instead of a generated client:

- both APIs and both remotes import the same file, so a renamed field breaks the
  build in one place instead of silently at runtime;
- it has no dependency on .NET, Angular or anything else, so it can be read by
  hand in one minute;
- the C# side is the source of truth. Each file here names the C# record it
  mirrors, and the two are kept in step by hand while the surface is this small.
  The moment it stops being small, generate this file from the OpenAPI document
  each API already exposes.

Imported as `@shop/contracts` through the `paths` entry in `web/tsconfig.json`.
