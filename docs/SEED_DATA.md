# Seed Data

Use the seed generator to create large synthetic datasets for Explore.

## Direct command (CLI)
```bash
dotnet run --project services/api/Theta.API -- --seed 10000 --seed-reset
```

## Run seed (10k default)
```bash
powershell -ExecutionPolicy Bypass -File services/api/scripts/seed-dev.ps1
```

## Run seed with custom size
```bash
powershell -ExecutionPolicy Bypass -File services/api/scripts/seed-dev.ps1 -Count 20000
```

## Reset + reseed
```bash
powershell -ExecutionPolicy Bypass -File services/api/scripts/seed-dev.ps1 -Count 10000 -Reset
```

Neon alternative:
- Create a new branch in Neon and update `DATABASE_URL`
- Or run the reset flag as above (truncates tables)

## Expected counts (default)
- Users: 10,000
- Trips (Active): 10,000
- Matches: 20,000
- Messages: 50,000
- Notifications: 5,000
- Flags: 200

## Verify
API:
- `GET /api/v1/trips/public?page=1&pageSize=25`
- `GET /api/v1/explore/stats`

SQL (Postgres):
```sql
SELECT COUNT(*) FROM "TravelRequests";
SELECT COUNT(*) FROM "Matches";
SELECT COUNT(*) FROM "Messages";
SELECT COUNT(*) FROM "Flags";
```
