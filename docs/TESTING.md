# Testing Strategy

## Overview
We employ the **Testing Pyramid**:
1.  **Unit Tests (Backend/Frontend)**: Fast, isolated logic checks.
2.  **Integration Tests (Backend)**: Database and API flow checks.
3.  **E2E Tests (Frontend)**: Critical user journeys via browser.

## Running Tests

### Backend Unit & Integration
Requires Docker (for Testcontainers).
```powershell
cd services/api
dotnet test
```
*Output: Passed/Failed summary.*

### Frontend Unit
```powershell
cd apps/web
npm run test
```
*Uses Vitest.*

### E2E Tests
```powershell
cd apps/web
npx playwright test
```
*Runs headless Chromium.*

## CI Pipeline
Located at `.github/workflows/ci.yaml`.
- **Triggers**: Push to `main`, Pull Requests.
- **Steps**:
  1.  Checkout code.
  2.  Setup .NET 8 & Node 18.
  3.  Backend Build & Test.
  4.  Frontend Lint & Build.
