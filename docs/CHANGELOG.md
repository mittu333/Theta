# Changelog

## [0.1.0] - MVP Release
### Added
- **Authentication**: Email/Password login, JWT issuance.
- **Trip Management**: Create, view, and filter travel requests.
- **Matching Engine**: Basic proposal and acceptance flow.
- **Chat**: Real-time messaging with basic moderation (URL blocking).
- **Payment**: Stripe Checkout integration for Contact Unlock ($10 fee).
- **Admin**: Dashboard with basic stats and verification queue placeholder.

### Known Issues
- **Frontend Build**: Occasional "Internal Server Error" on dev server due to missing `radix-ui` primitives or file locking. Requires clean install.
- **Mobile**: Responsive layout is basic; PWA manifest present but not fully optimized.
