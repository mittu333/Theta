# Security

## Authentication
- JWT access tokens with refresh tokens (stored in DB).
- Passwords hashed with ASP.NET Core Identity.
- Banned users are blocked by middleware.

## Authorization
- Admin endpoints require the `Admin` role.
- Match, chat, and trip actions verify participant access.

## Chat Moderation
- Block URLs, emails, phone numbers, and "whatsapp/telegram" keywords.
- Server and client enforce the same rules.

## Data Protection
- HTTPS in production.
- Stripe Checkout handles payments when enabled.

## Audit Logging
- Admin actions write to the `AuditLogs` table.
