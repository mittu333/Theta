# Feature Flags

Flags live in `services/api/Theta.API/appsettings.json` under `FeatureFlags`.

## Flags
- `PaymentsEnabled` (default false)
- `ContactUnlockEnabled` (default false, only effective if payments enabled)
- `CreditsEnabled` (default false)

## API
Frontend reads flags from `GET /api/v1/config/features`.

## Enable Payments (future)
1. Set `PaymentsEnabled` and `CreditsEnabled` to true.
2. Set `ContactUnlockEnabled` to true if contact unlock is desired.
3. Restart the API.
