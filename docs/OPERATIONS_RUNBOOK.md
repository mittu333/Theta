# Operations Runbook

## Monitoring
- **Logs**: In MVP, checking Docker container logs (`docker logs theta-api`).
- **Health Checks**: `/health` endpoint (if configured) or simple `/swagger` check.

## Common Incidents

### Database Connection Failed
- **Symptoms**: API returns 500, Logs show `NpgsqlException`.
- **Fix**: Check Postgres container status. Restart `docker-compose up -d`. Check connection string secrets.

### Stripe Webhook Failure
- **Symptoms**: Matches don't unlock after payment.
- **Fix**:
  1.  Check Stripe Dashboard > Webhooks for failure codes (4xx/5xx).
  2.  Ensure local dev tunnel (`stripe listen`) is running if developing.
  3.  Verify `Stripe__WebhookSecret` matches.

### Frontend "Internal Server Error"
- **Symptoms**: 500 Error page on Next.js.
- **Fix**:
  1.  Clear build cache: `rm -rf .next node_modules`.
  2.  Reinstall: `npm install`.
  3.  Rebuild: `npm run build`.

## Backup & Recovery
- **Database**: Use `pg_dump` daily.
- **Recovery**: Restore using `psql < dump.sql`.
