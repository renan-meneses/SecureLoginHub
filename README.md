# SecureLoginHub

Production-ready Login API built with **.NET 8**, following **Clean Architecture** and **Domain-Driven Design (DDD)** principles with **CQRS** pattern.

## Tech Stack

| Component              | Technology                     |
|------------------------|--------------------------------|
| Runtime                | .NET 8                         |
| Database               | PostgreSQL 16                  |
| ORM                    | Entity Framework Core          |
| CQRS / Mediator       | MediatR                        |
| Authentication         | JWT (Bearer) + Refresh Tokens  |
| Password Hashing       | BCrypt                         |
| Containerization       | Docker / Docker Compose        |
| Orchestration          | Kubernetes                     |
| CI/CD                  | GitHub Actions                 |
| API Documentation      | Swagger / OpenAPI              |

## Project Structure

```
secure-login-hub/
├── src/
│   ├── SecureLoginHub.Api/               # API layer (controllers, middleware)
│   ├── SecureLoginHub.Domain/            # Domain layer (entities, contracts, DTOs)
│   ├── SecureLoginHub.Infra.Cache/       # Caching infrastructure
│   ├── SecureLoginHub.Infra.Data.Postgres/   # PostgreSQL infrastructure
│   ├── SecureLoginHub.Infra.Data.Queries/    # Read-only CQRS queries
│   ├── SecureLoginHub.UnitTests/         # Unit tests
│   ├── SecureLoginHub.IntegrationTests/  # Integration tests
│   ├── SecureLoginHub.ArchitectureTests/ # Architecture tests
│   ├── Dockerfile                        # Docker image definition
│   ├── docker-compose.yml                # Local development orchestration
│   ├── k8sdeploy.yaml                    # Kubernetes deployment manifest
│   └── CodeCoverage.runsettings          # Test coverage configuration
├── scripts/                              # DevOps utility scripts
├── docs/                                 # Documentation
├── database/                             # SQL migration scripts
├── .github/workflows/                    # CI pipeline
├── .env.example                          # Environment variable reference
└── .gitignore
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://docs.docker.com/get-docker/) & [Docker Compose](https://docs.docker.com/compose/install/)
- [kubectl](https://kubernetes.io/docs/tasks/tools/) (for Kubernetes deployment)
- PostgreSQL 16 (if running without Docker)

## Quick Start (Docker Compose)

```bash
# Clone the repository
git clone <repo-url> && cd secure-login-hub

# Set up environment variables
cp .env.example .env

# Start all services
docker-compose -f src/docker-compose.yml up -d --build

# Verify health
curl http://localhost:8080/health
```

## Running Without Docker

```bash
# Restore dependencies
dotnet restore src/SecureLoginHub.sln

# Build
dotnet build src/SecureLoginHub.sln --no-restore -c Release

# Run database migrations
dotnet ef database update --project src/SecureLoginHub.Infra.Data.Postgres --startup-project src/SecureLoginHub.Api

# Run the API
dotnet run --project src/SecureLoginHub.Api
```

## Environment Variables

See `.env.example` for the full list of required environment variables. Key ones:

| Variable                      | Description                         |
|-------------------------------|-------------------------------------|
| `CONNECTION_STRING`           | PostgreSQL connection string        |
| `JWT_SECRET`                  | JWT signing key (min 32 characters) |
| `JWT_ISSUER`                  | JWT issuer                          |
| `JWT_AUDIENCE`                | JWT audience                        |
| `CORS_ALLOWED_ORIGINS`        | Comma-separated allowed origins     |

## Kubernetes Deployment

```bash
# Apply the full manifest
kubectl apply -f src/k8sdeploy.yaml

# Check deployment status
kubectl get all -n secure-login-hub

# Check pod details
kubectl get pods -n secure-login-hub
```

## CI Pipeline

The project includes a GitHub Actions CI pipeline that:
- Restores and builds the solution
- Runs unit, architecture, and integration tests
- Uploads test results and coverage reports
- Builds the Docker image

## API Endpoints

| Method | Endpoint                              | Description              |
|--------|---------------------------------------|--------------------------|
| POST   | `/api/v1/auth/register`               | Register a new user      |
| POST   | `/api/v1/auth/login`                  | Authenticate and get JWT |
| POST   | `/api/v1/auth/refresh-token`          | Refresh access token     |
| POST   | `/api/v1/auth/logout`                 | Revoke refresh token     |
| POST   | `/api/v1/auth/change-password`        | Change user password     |
| POST   | `/api/v1/api-clients/validate-access-key` | Validate API client |
| GET    | `/health`                             | Health check             |
| GET    | `/health/live`                        | Liveness probe           |
| GET    | `/health/ready`                       | Readiness probe          |

## Security

- Passwords hashed with BCrypt
- JWT access tokens (short-lived, default 15 min)
- Refresh token rotation (old tokens revoked on refresh)
- Rate limiting on login and refresh endpoints
- Input validation and sanitization
- CORS restricted to allowed origins only
- Kubernetes secrets for sensitive data

## License

MIT
