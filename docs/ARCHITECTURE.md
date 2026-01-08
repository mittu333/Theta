# System Architecture

## Overview
THETA uses a modern Monorepo structure separating the specific concerns of the rich interactive frontend from the domain-centric backend.

```mermaid
graph TD
    Client[Next.js Web App] -->|REST/JSON| API[NET 8 Web API]
    API -->|EF Core| DB[(PostgreSQL)]
    API -->|SDK| Stripe[Stripe Payments]
    API -->|Validation| Moderation[Chat Rules Engine]
    Client -->|E2E Tests| Playwright
    API -->|Integration Tests| Testcontainers
```

## Frontend Architecture (`apps/web`)
- **Framework**: Next.js 14 (App Router).
- **State**: React Query (Server State), Zustand (Client State).
- **Styling**: Tailwind CSS + Shadcn UI.
- **Key Components**:
  - `AppShell`: Layout wrapper for Auth/Nav.
  - `ChatWindow`: Real-time optimistic UI for messaging.
  - `TripCard`: Reusable display for travel requests.

## Backend Architecture (`services/api`)
Follows **Clean Architecture** principles:

1.  **Theta.Domain**: Pure C# entities and Enums. No external dependencies.
    *   `TravelRequest`, `User`, `Match`, `Message`.
2.  **Theta.Application**: Interfaces, DTOs, and Business Logic.
    *   `IMatchService`, `IChatService`.
3.  **Theta.Infrastructure**: Implementation of interfaces, DB access, External Services.
    *   `ApplicationDbContext`, `StripePaymentService`.
4.  **Theta.API**: Presentation layer, Controllers, Middleware.
    *   `AuthController`, `TripsController`.

## Data Flow: Matching
1.  **User A** posts a Trip (Status: `Open`).
2.  **User B** (Companion) views Feed (filtered by `Open` status).
3.  **User B** proposes a Match (Status: `Proposed`).
4.  **User A** accepts Match (Status: `Accepted`).
5.  **System** enables Chat between A and B.
