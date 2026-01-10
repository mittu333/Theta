# THETA Bugfix Report (Stabilization)

## Root causes
- Auth endpoints in the web app hit `/api/auth/*` instead of `/api/v1/auth/*`, so signup/login failed.
- Explore filter debounce used a stale closure, causing input changes to push old values.
- Airport list was tiny and the backend validator lacked a real catalog; invalid codes were rejected.
- Admin/users payload used PascalCase keys, so the UI received undefined fields and heavy lists slowed rendering.
- Trip creation used local DateTime values, which PostgreSQL rejected for `timestamptz`.
- A11y failures from icon-only buttons and unlabeled select controls.
- Post Travel Request routed to a legacy page hitting a removed endpoint, so submit did nothing.
- Messages navigation pointed to `/app/chat` while the UI expected `/app/messages`.
- My Trips lacked error handling and action wiring, masking failures.
- The app used mixed route roots (`/dashboard`, `/app`, `/app/dashboard`) without redirects, creating dead ends after login.
- No auth guard existed for `/app/*`, so unauthenticated users hit broken screens instead of being redirected to login.
- The global search input was not wired to any route or query params, so it never changed results.
- Settings page was a placeholder, leaving navigation without a usable endpoint.

## Fix summary
- Corrected auth endpoints and added inline form errors for login/register.
- Reworked Explore filter debounce to use a stable timer.
- Added a 7k+ airport dataset with autocomplete, validation, and backend catalog checks.
- Normalized admin API payload shape and limited user list size for UI speed.
- Forced UTC date normalization on trip creation.
- Added ARIA labels to icon buttons and the sort selector.
- Rebuilt Post Travel Request with React Hook Form + Zod, airport autocomplete, and UTC dates.
- Redirected legacy `/trips/create` to `/app/trips/new` and aligned nav links.
- Added `/app/messages` route and aligned messaging links/navigation.
- Added contacts API with pagination/filtering and a dedicated UI grid.
- Added ad slots (bottom banner + right rail) with dismiss controls.
- Standardized dashboard routing and added redirects for legacy routes.
- Added an auth gate for `/app/*` and redirect logic for `/auth/*` when already logged in.
- Wired global search to route to `/explore` or `/app/contacts` with query params.
- Built a full Settings page with account, privacy, notifications, safety, and preference sections.

## Files changed (high-level)
- Auth: `apps/web/src/app/auth/login/page.tsx`, `apps/web/src/app/auth/register/page.tsx`
- Explore: `apps/web/src/app/explore/page.tsx`, `apps/web/src/lib/airports.ts`
- Airport data: `apps/web/src/lib/airports.json`, `services/api/Theta.Infrastructure/Data/airports.json`
- Backend airport validation: `services/api/Theta.Infrastructure/Services/AirportCatalog.cs`, `services/api/Theta.API/Controllers/TripsController.cs`
- Trips creation: `services/api/Theta.Infrastructure/Services/TripService.cs`
- Admin API: `services/api/Theta.API/Controllers/AdminController.cs`
- A11y: `apps/web/src/components/layout/TopNav.tsx`, `apps/web/src/app/app/chat/page.tsx`
- Tests: `apps/web/e2e/auth.spec.ts`, `apps/web/e2e/explore.spec.ts`, `apps/web/e2e/admin.spec.ts`, `apps/web/e2e/a11y.spec.ts`, `apps/web/e2e/flags.spec.ts`, `apps/web/e2e/core-flow.spec.ts`
- Trips form + redirect: `apps/web/src/app/app/trips/new/page.tsx`, `apps/web/src/app/trips/create/page.tsx`
- Messages + nav: `apps/web/src/app/app/messages/page.tsx`, `apps/web/src/components/layout/Sidebar.tsx`, `apps/web/src/components/layout/BottomNav.tsx`
- Contacts: `services/api/Theta.API/Controllers/ContactsController.cs`, `apps/web/src/app/app/contacts/page.tsx`
- Ads: `apps/web/src/components/ads/AdSlot.tsx`, `apps/web/src/components/layout/AppShell.tsx`, `apps/web/src/components/layout/RightPanel.tsx`
- Navigation + routing: `apps/web/src/app/app/layout.tsx`, `apps/web/src/app/auth/layout.tsx`, `apps/web/src/app/app/page.tsx`, `apps/web/src/app/app/dashboard/page.tsx`, `apps/web/src/app/dashboard/page.tsx`
- App shell: `apps/web/src/components/layout/TopNav.tsx`, `apps/web/src/components/layout/Sidebar.tsx`, `apps/web/src/components/layout/BottomNav.tsx`
- Settings: `apps/web/src/app/app/settings/page.tsx`
- Routes doc: `docs/ROUTES.md`
