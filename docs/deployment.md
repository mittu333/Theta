# Deployment Guide

## Overview
THETA can be deployed as containerized services (Docker) or as standard web apps.

## Database (Production)
- **Provider**: Azure Database for PostgreSQL / AWS RDS / DigitalOcean Managed Postgres.
- **Connection String**: Set `ConnectionStrings__DefaultConnection` environment variable.
- **Migrations**: Run `dotnet ef database update` in the CD pipeline.

## Backend API
### Option A: Azure App Service (Container)
1.  Build Docker image: `docker build -f Dockerfile -t myregistry/theta-api:latest .`
2.  Push to flow: GitHub Actions -> ACR -> App Service.
3.  Env Vars:
    *   `ASPNETCORE_ENVIRONMENT`: `Production`
    *   `ConnectionStrings__DefaultConnection`: `<prod-db-conn>`
    *   `Jwt__Key`: `<secure-random-key-min-32-chars>`
    *   `Stripe__SecretKey`: `<prod-stripe-key>`

### Option B: Linux VM (Kestrel)
1.  Publish: `dotnet publish -c Release -o /var/www/theta-api`
2.  Systemd Service: configure `kestrel-theta.service` to run the binary.
3.  Reverse Proxy: Nginx pointing to localhost:5000.

## Frontend (Next.js)
### Option A: Vercel (Recommended)
1.  Import Repo to Vercel.
2.  Set Build Command: `npm run build`.
3.  Env Vars:
    *   `NEXT_PUBLIC_API_URL`: `https://api.your-domain.com/api/v1`
    *   `NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY`: `<prod-stripe-key>`
4.  Deploy.

### Option B: Docker
1.  Build `apps/web/Dockerfile`.
2.  Run container exposing port 3000.

## Stripe Webhook
1.  Deploy API.
2.  Go to Stripe Dashboard -> Developers -> Webhooks.
3.  Add Endpoint: `https://api.your-domain.com/api/v1/payments/webhook`.
4.  Select events: `checkout.session.completed`.
5.  Get Signing Secret and set as `Stripe__WebhookSecret` env var.
