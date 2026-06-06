# Deployment Troubleshooting Guide

## Missing Environment Variables

**Symptom**: Application fails to start with ConfigurationErrorsException
**Solution**: Check all required environment variables in `.env.example`. Ensure all are set:
- `ASPNETCORE_ENVIRONMENT`, `JWT_SECRET`, `CONNECTION_STRING`, `CORS_ALLOWED_ORIGINS`

## Invalid PostgreSQL Connection String

**Symptom**: "Unable to connect to database" on startup
**Solution**: Verify `ConnectionStrings__DefaultConnection` contains correct host, port, database, username, and password

## PostgreSQL Unavailable

**Symptom**: "Connection refused" when connecting to PostgreSQL
**Solution**:
- Check PostgreSQL container is running: `docker ps | grep postgres`
- Check PostgreSQL logs: `docker logs secure-login-hub-postgres`
- Verify network connectivity between API and PostgreSQL containers

## EF Core Migration Failure

**Symptom**: "Table already exists" or "Column not found"
**Solution**:
- Ensure migrations are up to date: `dotnet ef database update`
- Or run `dotnet ef migrations add Initial --context SecureLoginHubDbContext`
- Ensure database is created before running the API

## Invalid JWT Secret

**Symptom**: JWT authentication fails with "Signature validation failed"
**Solution**:
- Ensure JWT secret is at least 32 characters
- Verify the same secret is used for token generation and validation
- Check JWT secret is properly base64 encoded in Kubernetes Secrets

## Invalid CORS Origin

**Symptom**: Browser shows CORS errors
**Solution**:
- Verify `CORS_ALLOWED_ORIGINS` includes the exact origin (protocol + host + port)
- Multiple origins should be comma-separated
- Ensure no trailing slashes in origins

## Port Conflict

**Symptom**: "Address already in use" on startup
**Solution**:
- Check if ports 8080, 5432, or 5050 are already in use
- Change ports in `docker-compose.yml` or environment variables
- Stop conflicting services

## Docker Compose Dependency Failure

**Symptom**: API container exits immediately
**Solution**:
- Check PostgreSQL health check passes
- Verify API container logs: `docker logs secure-login-hub-api`
- Ensure `depends_on` condition is `service_healthy`

## Kubernetes Secret Missing

**Symptom**: Pod fails with "secret not found"
**Solution**:
- Apply secrets: `kubectl apply -f k8sdeploy.yaml`
- Verify secret exists: `kubectl get secrets -n secure-login-hub`
- Base64 encode values correctly

## Kubernetes ConfigMap Missing

**Symptom**: Pod uses default configuration
**Solution**:
- Apply ConfigMap: `kubectl apply -f k8sdeploy.yaml`
- Verify ConfigMap: `kubectl get configmap -n secure-login-hub`

## Readiness Probe Failure

**Symptom**: Pod shows "not ready" in `kubectl get pods`
**Solution**:
- Check API logs: `kubectl logs -n secure-login-hub deployment/secure-login-hub-api`
- Verify `/health/ready` endpoint returns 200
- Check PostgreSQL is connected

## Liveness Probe Failure

**Symptom**: Pod restarts repeatedly
**Solution**:
- Check API logs for crashes
- Verify `/health/live` endpoint responds within timeout
- Check resource limits are adequate
