# SecureLoginHub Architecture

## Overview

SecureLoginHub is a production-ready Login API built with .NET 8, following Clean Architecture principles and Domain-Driven Design (DDD) tactical patterns. The application uses CQRS (Command Query Responsibility Segregation) to separate read and write operations.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                     API Layer (SecureLoginHub.Api)          │
│  Controllers → Middlewares → Bootstrapper → Program.cs      │
├─────────────────────────────────────────────────────────────┤
│                   Domain Layer (SecureLoginHub.Domain)       │
│  Entities → Aggregates → Commands → Contracts → DTOs        │
├─────────────────────────────────────────────────────────────┤
│   ┌─────────────────┐  ┌──────────────────────────┐        │
│   │ Infra.Cache     │  │ Infra.Data.Postgres      │        │
│   │ (ICacheService) │  │ (Repositories, DbContext) │        │
│   └─────────────────┘  └──────────────────────────┘        │
│   ┌──────────────────────────────────────────┐              │
│   │ Infra.Data.Queries (Read Queries)        │              │
│   └──────────────────────────────────────────┘              │
├─────────────────────────────────────────────────────────────┤
│                    PostgreSQL Database                       │
└─────────────────────────────────────────────────────────────┘
```

## Layer Responsibilities

### API Layer
- Exposes REST endpoints
- Routes requests to commands/queries via MediatR
- Contains no business logic
- Configures middleware, auth, CORS, rate limiting

### Domain Layer
- Contains entities, aggregates, commands, contracts, DTOs
- Defines repository and service interfaces
- Contains business rules and validation
- Has zero infrastructure dependencies

### Infrastructure Cache Layer
- Implements ICacheService from Domain
- Provides in-memory caching

### Infrastructure Data PostgreSQL Layer
- Implements repository contracts from Domain
- Contains EF Core DbContext and migrations
- Contains Query Builder classes for specialized SQL
- Contains service implementations (JWT, password hashing, etc.)

### Infrastructure Data Queries Layer
- Contains read-only CQRS queries
- Queries dispatched through MediatR
- Never modifies database state

## Dependency Direction

- Api → Domain, Infra.Data.Queries, Infra.Data.Postgres, Infra.Cache
- Infra.Data.Postgres → Domain
- Infra.Data.Queries → Domain
- Infra.Cache → Domain
- Domain → (no infrastructure dependencies)

## CQRS Flow

### Command Flow (Write)
```
HTTP Request → Controller → Command → CommandHandler → Repository → DbContext → PostgreSQL → Response DTO
```

### Query Flow (Read)
```
HTTP Request → Controller → Query → QueryHandler → Repository Interface → Repository Implementation → DbContext/QueryBuilder → PostgreSQL → Response DTO
```

## Patterns Used

- **Repository Pattern**: Abstracts data access behind interfaces
- **Query Builder Pattern**: Delegates SQL construction to dedicated builder classes
- **Factory Pattern**: Resolves database connections through a resolver
- **Cache Abstraction**: ICacheService interface with in-memory implementation
- **DTO Pattern**: Separate objects for API input/output
- **Mapper Pattern**: Maps entities to DTOs
