# Testing

## Backend
```bash
cd services/api
dotnet test
```
Integration tests require Docker (Testcontainers).

## Frontend Unit (Vitest)
```bash
cd apps/web
pnpm vitest --run
```

## E2E (Playwright)
```bash
cd apps/web
pnpm playwright test
```
