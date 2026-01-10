# Local Development Setup

## Prerequisites
- Docker Desktop
- .NET 8 SDK
- Node.js 18+ and pnpm

## Environment Variables

### Backend (`services/api/.env`)
Create `services/api/.env` and set:
- `DATABASE_URL=<NEON_CONNECTION_STRING>`
- `ASPNETCORE_ENVIRONMENT=Development`
- `JWT_SECRET=<long random secret>`
- `PAYMENTS_ENABLED=false`
- `CONTACT_UNLOCK_ENABLED=false`
- `CREDITS_ENABLED=false`

### Frontend (`apps/web/.env.local`)
```bash
NEXT_PUBLIC_API_BASE_URL=http://localhost:5121/api
```

## Bring Up
```bash
cd services/api
dotnet restore
dotnet run --project Theta.API

cd apps/web
pnpm install
pnpm dev
```

## Dev Seed Command
```bash
powershell -ExecutionPolicy Bypass -File services/api/scripts/seed-dev.ps1
```

See `docs/SEED_DATA.md` for custom counts and reset options.

## Demo Users
- traveler@demo.com / Demo123!
- companion@demo.com / Demo123!
- admin@demo.com / Demo123!

## Troubleshooting
- If the API fails to connect, verify the Neon `DATABASE_URL` includes `sslmode=require`.
- If the API reports legacy migrations, it will reset the `public` schema and reapply migrations in Development.
