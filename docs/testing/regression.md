# Regression Test Matrix

## Critical Business Rules

| ID | Feature | Rule | Automated? |
|----|---------|------|------------|
| BR-01 | Verification | User cannot act as Companion without ID Verification | Yes (Int) |
| BR-02 | Matching | Traveler cannot see Companion contact info before Unlock | Yes (Int/E2E) |
| BR-03 | Matching | Unlock requires successful Stripe Payment | Yes (Int) |
| BR-04 | Chat | Links (http/https) are strictly blocked | Yes (Unit/E2E) |
| BR-05 | Chat | Phone/Email patterns masked/blocked before Unlock | Yes (Unit/E2E) |
| BR-06 | Trips | Cannot edit trip after Match Accepted | Yes (Int) |
| BR-07 | Admin | Only Admin role can access /admin endpoints | Yes (Int - Sec) |

## Manual Checklist (Pre-Release)
- [ ] PWA Installability (Manifest check)
- [ ] Dark Mode visual check on new screens
- [ ] Mobile responsive layout check on real device
- [ ] Stripe Webhook signature verification (Prod key check)

## Automated Suites Summary
- **Backend Unit**: Business Logic (Scoring, Parsing).
- **Backend Integration**: API Contracts, DB Persistence, Auth flows.
- **Frontend Unit**: Form Validation, Utilities.
- **E2E**: Critical "Money Paths" (Signup -> Match -> Pay).
