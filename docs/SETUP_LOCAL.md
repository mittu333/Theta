# Local Development Setup

## Prerequisites
- **Docker Desktop** (running)
- **.NET 8 SDK**
- **Node.js 18+** & **npm**

## Environment Variables

### Backend (`services/api/Theta.API/appsettings.json`)
Ensure these values are set (defaults provided for local dev):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=theta;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Key": "SuperSecretKeyForDevelopmentOnly123!",
    "Issuer": "https://theta-app.com",
    "Audience": "https://theta-app.com"
  },
  "Stripe": {
    "SecretKey": "sk_test_..."
  }
}
```

### Frontend (`apps/web/.env.local`)
```bash
NEXT_PUBLIC_API_URL=http://localhost:5121/api/v1
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_test_...
```

## One-Command Bring-Up

### 1. Database
```powershell
docker-compose up -d
# Wait for healthy stats
```

### 2. Backend
```powershell
cd services/api
dotnet restore
dotnet ef database update --project Theta.Infrastructure --startup-project Theta.API
dotnet run --project Theta.API
```
*Verify at: http://localhost:5121/swagger*

### 3. Frontend
```powershell
cd apps/web
npm install
npm run dev
```
*Verify at: http://localhost:3000*

## Troubleshooting
- **Port Conflicts**: Backend uses 5121/5120. Frontend uses 3000.
- **Database**: If auth fails, ensure migrations ran (`dotnet ef database update`).
- **File Locks**: If `npm install` fails on Windows, allow VS Code to close or kill node processes (`taskkill /F /IM node.exe`).
