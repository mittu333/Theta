# THETA Runbook (Local)

## Start the stack
1) API
```
cd services/api
dotnet run
```
2) Web
```
cd apps/web
pnpm dev
```

## Seed data (bulk)
```
cd services/api
dotnet run --seed 10000 --seed-reset
```

## Tests
Frontend unit:
```
cd apps/web
pnpm vitest --run
```

Playwright E2E (screenshots saved to `docs/screenshots`):
```
cd apps/web
pnpm exec playwright test
```

Backend unit:
```
cd services/api
dotnet test
```

## Troubleshooting
- API not reachable: confirm `http://localhost:5121/swagger` loads.
- Web hitting wrong API: check `apps/web/.env.local` has `NEXT_PUBLIC_API_BASE_URL=http://localhost:5121/api`.
- Auth failing: verify `/api/v1/auth/login` responds and tokens are returned.
- Airport validation errors: ensure `services/api/Theta.API/bin/Debug/net8.0/Data/airports.json` exists.
- DateTime errors in trips: API normalizes to UTC in `TripService`.
- CORS issues: API allows `http://localhost:3000`.
