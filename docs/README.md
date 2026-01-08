# THETA - Trust-based Travel Companions

THETA is a platform connecting travelers with verified companions for assistance, safety, and shared journeys. It features a trust-based matching system, secure payments, and real-time chat.

## 🚀 Quick Links
- [Architecture](./ARCHITECTURE.md)
- [Local Setup](./SETUP_LOCAL.md)
- [API Reference](./API_REFERENCE.md)
- [App Usage Guide](./APP_USAGE_GUIDE.md)

## 📦 Modules
- **Web App (`apps/web`)**: Next.js 14, Tailwind CSS, Shadcn UI, Playwright.
- **Backend API (`services/api`)**: .NET 8 Web API, EF Core, Stripe.
- **Database**: PostgreSQL (via Docker).

## 🛠 Status
- **Backend**: Functional (Port 5121).
- **Frontend**: Functional (Port 3000).
- **Testing**: Unit, Integration, and E2E suites available.

## 🏃‍♂️ Quick Start
```bash
# Backend
cd services/api
docker-compose up -d
dotnet run --project Theta.API

# Frontend
cd apps/web
npm install
npm run dev
```
