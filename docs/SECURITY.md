# Security & Compliance

## Authentication Model
- **Token-Based**: JWT (JSON Web Tokens) with 60-minute expiry.
- **Refresh Tokens**: Not implemented in MVP (requires re-login).
- **Password Storage**: BCrypt hashing via ASP.NET Core Identity.

## Authorization (RBAC)
- **Policies**:
  - `RequireTravelerRole`: Access to trip creation and payment unlocks.
  - `RequireCompanionRole`: Access to match proposal.
  - `RequireAdminRole`: Access to verification queues and system stats.

## Chat Moderation
- **Input Sanitization**: All HTML tags are stripped from messages.
- **PII Blocking**: Regex patterns block email (@) and phone numbers (10 digits) in chat messages *before* the contact unlock fee is paid.
- **URL Blocking**: Hyperlinks are detected and blocked to prevent malware/phishing.

## Data Protection
- **HTTPS**: Enforced in production.
- **Database**: Connection strings injected via env vars (Secrets).
- **Stripe**: No credit card data hits our servers; we use Stripe Checkout (PCI Compliant).

## Audit Logging
- **Critical Actions**: Login, Match Acceptance, Payment Success, and Admin Actions are logged to the `AuditLogs` table (or console in MVP).
