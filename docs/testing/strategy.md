# THETA Testing Strategy

## 1. Introduction
This document outlines the testing strategy for the THETA platform (Monorepo: Next.js + .NET 8).
The goal is to prevent regressions, ensure business rule integrity, and maintain high production standards.

## 2. Test Pyramid
We follow a standard test pyramid:

### Level 1: Static Analysis (Gate)
- **Frontend**: ESLint, TypeScript Strict, Prettier.
- **Backend**: Roslyn Analyzers, warnings as errors.
- **Fail Fast**: CI fails immediately on these checks.

### Level 2: Unit Tests (Fast & Isolated)
- **Backend (`Theta.Tests.Unit`)**: xUnit + Moq + FluentAssertions.
    - Coverage: Domain logic, Score algorithms, Moderators, State Machines.
    - *Constraint*: No I/O (DB/Network).
- **Frontend (`apps/web` via Vitest)**:
    - Coverage: Zod schemas, Utility functions, Parsers, State logic.
    - *Constraint*: No DOM rendering (unless using Testing Library for components).

### Level 3: Integration Tests (Components & DB)
- **Backend (`Theta.Tests.Integration`)**: xUnit + WebApplicationFactory.
    - **Infrastructure**: Testcontainers (Postgres) for true DB testing.
    - **Scope**: Controller -> Service -> DB flows.
    - **Key Flows**: Registration, Trip Creation, Match Proposals, Payment Webhooks.
    - *Constraint*: Tests must run in isolation (db reset/transaction).

### Level 4: End-to-End (E2E) Tests (User Journey)
- **Tool**: Playwright.
- **Scope**: Full stack (Next.js + API + real DB).
- **Scenarios**:
    1. Traveler posts trip.
    2. Companion proposes -> Traveler accepts.
    3. Chat moderation.
    4. Unlock contact (Stripe simulation).
    5. Admin moderation.

## 3. CI Pipeline (GitHub Actions)
Triggers: Push to main, PRs.
Steps:
1. Lint/Build.
2. Unit Tests (Parallel).
3. Integration Tests (Service Containers).
4. E2E Tests.
5. Report Generation.

## 4. Test Data Strategy
- **Seed Data**: Deterministic users (traveler_demo, companion_demo).
- **Fixtures**: JSON payloads for Stripe Webhooks.
- **Isolation**: Integration tests use Respawn or Transaction rollbacks. E2E tests use a fresh docker-compose env.

## 5. Security & Performance
- **Security**: Dependency scanning, Authz checks in Integration tests.
- **Performance**: Basic k6 load test on critical endpoints.
- **A11y**: Axe-core checks in Playwright.
