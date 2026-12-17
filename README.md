# shop-practice

A practice project for Clean Architecture, two APIs, an Angular workspace with two
micro frontends and a shared library, and a GitHub Actions pipeline that deploys
five services to three environments on free tiers only.

It is a skeleton on purpose: two small features (orders, catalog) that are just
enough to prove the wiring, and nothing more.

## What is here

```
apps/
  api-orders/     .NET 10, Clean Architecture: Domain, Application, Infrastructure, Api
  api-catalog/    the same four layers, different domain
web/              one Angular workspace, three apps and one library
  projects/shell            the host: layout, routing, loads the remotes at runtime
  projects/remote-orders    the orders micro frontend
  projects/remote-catalog   the catalog micro frontend
  projects/shared           the component library both remotes (and the shell) import
shared/contracts/ the TypeScript DTOs both APIs produce and both remotes consume
docs/design-ar.md the design document (Arabic), and its PDF
render.yaml       15 services: 5 x 3 environments, all free
.github/workflows pipeline.yml (build, test, deploy) and rollback.yml
```

## Run it locally

Two APIs (needs the .NET 10 SDK):

```bash
dotnet run --project apps/api-orders/src/Orders.Api     # http://localhost:5001
dotnet run --project apps/api-catalog/src/Catalog.Api   # http://localhost:5002
```

If the ports differ, pass `--urls http://localhost:5001` (or set `ASPNETCORE_URLS`).

The web workspace (needs Node 22):

```bash
cd web
npm install
npm run start:remote-orders   # http://localhost:4201
npm run start:remote-catalog  # http://localhost:4202
npm run start:shell           # http://localhost:4200
```

`npm run build` builds the three apps and writes `remoteEntry.js` into each
remote's output. `npm test` runs every spec in the workspace.

## Deploy

1. Push the repository to GitHub.
2. Render: New > Blueprint, pick the repository, apply `render.yaml`. That creates
   the fifteen services.
3. In each service, copy its Deploy Hook, and add the fifteen of them as repository
   secrets named exactly as `pipeline.yml` expects (`RENDER_TESTING_ORDERS_API_HOOK`
   and so on; the list is in the workflow).
4. Add the repository variable `RENDER_DEPLOY_ENABLED=true`.
5. Settings > Environments > `production`: add yourself as a required reviewer.

Until step 4 the deploy jobs are skipped and a push still goes green.

## Branches

- `develop`: merges here deploy to testing.
- `main`: merges here deploy to staging.
- tag `v*` or a manual run on `main`: deploys production, after approval.

## What is verified and what is not

See the last section of `docs/design-ar.md`. In short: the Angular workspace was
installed, built and tested for real, and the shell was loaded in a browser to
prove it mounts both remotes; `render.yaml` was validated against Render's
published schema; both workflows pass `actionlint` with `shellcheck`. The .NET
side was written to match the deployed room-booking project line for line, but no
.NET SDK was available here, so it has not been compiled.
