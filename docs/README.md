# THETA

THETA connects travelers who need help with companions traveling the same route and date. The free v1 focuses on exploration, matching, and moderated chat. Paid features are scaffolded behind feature flags and disabled by default.

## Quick Links
- [Architecture](./ARCHITECTURE.md)
- [Local Setup](./SETUP_LOCAL.md)
- [API Reference](./API_REFERENCE.md)
- [App Usage Guide](./APP_USAGE_GUIDE.md)
- [Seed Data](./SEED_DATA.md)
- [Feature Flags](./FEATURE_FLAGS.md)
- [Roadmap Paid](./ROADMAP_PAID.md)

## Modules
- Web App (`apps/web`): Next.js App Router, Tailwind CSS, shadcn/ui, React Query.
- Backend API (`services/api`): .NET 8 Web API, EF Core, JWT auth.
- Database: PostgreSQL (via Docker).

## Status
- Backend: Port 5000 (docker compose).
- Frontend: Port 3000.

## Quick Start
```bash
docker compose -f infra/docker-compose.yml up -d

cd apps/web
pnpm install
pnpm dev
```
