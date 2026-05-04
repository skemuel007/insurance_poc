# Architecture Overview

## System Architecture

InsuranceApp follows **Clean Architecture** (also known as Onion Architecture) for the backend, ensuring the domain model is isolated from infrastructure and delivery concerns.

```
┌─────────────────────────────────────────────┐
│                  API Layer                  │  ← ASP.NET Core Web API
│         Controllers · Middleware            │
└────────────────────┬────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────┐
│             Application Layer               │  ← Use Cases / Business Logic
│   Commands · Queries · Validators · DTOs   │
└────────────────────┬────────────────────────┘
                     │ depends on
┌────────────────────▼────────────────────────┐
│               Domain Layer                  │  ← Core Business Rules
│    Entities · Enums · Interfaces · Events  │
└─────────────────────────────────────────────┘
         ▲ implemented by
┌────────┴────────────────────────────────────┐
│           Infrastructure Layer              │  ← EF Core, Identity, Services
│   DbContext · Repos · External Services    │
└─────────────────────────────────────────────┘
```

### Dependency Rule
Dependencies point **inward only**. Domain has no outward dependencies. Infrastructure and API implement interfaces defined in inner layers.

---

## Backend Layer Responsibilities

### Domain (`InsuranceApp.Domain`)
- **Entities**: `Customer`, `Policy`, `Claim` — rich domain models with encapsulated behaviour
- **Enums**: `PolicyType`, `PolicyStatus`, `ClaimStatus`
- **Interfaces**: `IRepository<T>`, `IUnitOfWork`
- **Events**: `BaseEvent` — domain events dispatched via MediatR
- **Exceptions**: `DomainException`, `NotFoundException`, `ValidationException`
- No framework dependencies — pure C#

### Application (`InsuranceApp.Application`)
- **CQRS** via MediatR: each use case is a `IRequest<T>` handled by a `IRequestHandler<T>`
- **Commands** (write): `CreateCustomerCommand`, `CreatePolicyCommand`, `SubmitClaimCommand`
- **Queries** (read): `GetCustomersQuery` — return DTOs directly, never domain entities
- **Validation**: FluentValidation validators wired as a MediatR `IPipelineBehavior`
- **Interfaces**: `IApplicationDbContext`, `ICurrentUserService` — implemented in Infrastructure
- **Models**: `Result<T>`, `PagedResult<T>`

### Infrastructure (`InsuranceApp.Infrastructure`)
- **EF Core 10** with SQL Server provider
- `ApplicationDbContext` extends `IdentityDbContext` for ASP.NET Identity integration
- **Fluent configurations** in `Configurations/` — no data annotations on domain entities
- **Services**: `CurrentUserService` extracts user identity from `IHttpContextAccessor`

### API (`InsuranceApp.API`)
- Thin controllers — delegate everything to MediatR
- Global exception handling via `ExceptionHandlingMiddleware`
- Serilog structured logging
- Swagger/OpenAPI with JWT security definition
- CORS configured for development

---

## Frontend Architecture (`frontend/insurance-web`)

React + TypeScript application built with Vite.

```
src/
├── api/          # Axios client + API service modules
├── components/   # Reusable UI components
├── features/     # Feature-sliced modules (customers, policies, claims)
├── hooks/        # Custom React hooks
├── pages/        # Route-level page components
├── store/        # Zustand global state
└── types/        # Shared TypeScript interfaces
```

**Key libraries:**
| Library | Purpose |
|---------|---------|
| React Router DOM | Client-side routing |
| TanStack Query | Server state, caching, background refetch |
| Axios | HTTP client |
| Zustand | Lightweight global state |

---

## Mobile Architecture (`mobile/insurance_mobile`)

Flutter app targeting iOS and Android.

```
lib/
├── core/         # Constants, theme, DI, network client
├── features/     # Feature modules (auth, policies, claims)
│   └── feature/
│       ├── data/       # Repositories, models, data sources
│       ├── domain/     # Entities, use cases, repo interfaces
│       └── presentation/ # Pages, widgets, BLoC/Cubit
└── shared/       # Shared widgets and utilities
```

**Pattern**: Feature-first with a clean separation between `data`, `domain`, and `presentation` per feature.

---

## Data Flow (Command example)

```
HTTP POST /api/policies
    → PoliciesController.CreatePolicy()
    → mediator.Send(CreatePolicyCommand)
    → ValidationBehavior (FluentValidation)
    → CreatePolicyCommandHandler
        → IApplicationDbContext.Policies.Add(policy)
        → SaveChangesAsync()
    → Returns Result<Guid>
    → 201 Created
```

---

## Key Design Decisions

| Decision | Rationale |
|----------|-----------|
| CQRS over service classes | Keeps each use case small, testable, and independently deployable |
| FluentValidation via MediatR pipeline | Validation is automatic and decoupled from controllers |
| Rich domain entities (not anemic) | Business rules live in the entity, not scattered in services |
| EF Core Fluent API only | Keeps domain entities free of infrastructure annotations |
| IdentityDbContext base | Reuses ASP.NET Identity tables with minimal boilerplate |
| Serilog | Structured logging with sink flexibility (Console → Seq/Elastic in prod) |

---

## Environment Configuration

| Key | Description |
|-----|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `JwtSettings:Secret` | JWT signing secret |
| `JwtSettings:Issuer` | JWT issuer |
| `JwtSettings:Audience` | JWT audience |
| `JwtSettings:ExpiryMinutes` | Token lifetime |
