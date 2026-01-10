# Neon Setup

1. Open the Neon dashboard.
2. Click **Connect** (top-right).
3. Copy the connection string (includes `sslmode=require`).
4. Paste into `services/api/.env` as `DATABASE_URL`.

Example:
```
DATABASE_URL=postgresql://USER:PASSWORD@ep-xxxx.us-east-1.aws.neon.tech/neondb?sslmode=require
```
