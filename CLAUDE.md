# CLAUDE.md — InsuranceApp POC

## Project Overview

Insurance management POC with three apps:
- **Backend**: .NET 10 Clean Architecture API (`backend/`)
- **Frontend**: React + TypeScript Vite app (`frontend/insurance-web/`)
- **Mobile**: Flutter app (`mobile/insurance_mobile/`)

## Backend — Clean Architecture

### Layer boundaries (strict)
- `Domain` → no external dependencies
- `Application` → depends on Domain only
- `Infrastructure` → implements Application interfaces; depends on Domain + Application
- `API` → depends on Application + Infrastructure (composition root only)

### Adding a new feature
1. **Domain**: add entity/value object to `InsuranceApp.Domain/Entities/`
2. **Application**: create feature folder `Features/<Feature>/Commands/<CommandName>/`
   - `<Command>.cs` — record implementing `IRequest<Result<T>>`
   - `<Command>Handler.cs` — `IRequestHandler` implementation
   - `<Command>Validator.cs` — FluentValidation `AbstractValidator<T>`
3. **Infrastructure**: add EF config to `Persistence/Configurations/`
4. **API**: add thin controller method, delegate to `mediator.Send()`

### Commands
```bash
# Run API
dotnet run --project backend/src/InsuranceApp.API

# Build entire solution
dotnet build backend/InsuranceApp.sln

# EF migrations (run from repo root)
dotnet ef migrations add <MigrationName> \
  --project backend/src/InsuranceApp.Infrastructure \
  --startup-project backend/src/InsuranceApp.API

dotnet ef database update \
  --project backend/src/InsuranceApp.Infrastructure \
  --startup-project backend/src/InsuranceApp.API
```

### Packages in use
| Package | Layer | Purpose |
|---------|-------|---------|
| MediatR 14 | Application | CQRS dispatcher |
| FluentValidation 12 | Application | Input validation |
| AutoMapper 16 | Application | Object mapping |
| EF Core 10 | Infrastructure | ORM |
| EF Core SqlServer 10 | Infrastructure | SQL Server provider |
| ASP.NET Identity EF 10 | Infrastructure | User authentication |
| JwtBearer 10 | API | JWT auth |
| Swashbuckle 10 | API | Swagger/OpenAPI |
| Serilog.AspNetCore 10 | API | Structured logging |

## Frontend

### Commands
```bash
cd frontend/insurance-web
npm install      # install dependencies
npm run dev      # start dev server (http://localhost:5173)
npm run build    # production build
npm run lint     # lint
```

### Libraries
- React Router DOM — routing
- TanStack Query — server state
- Axios — HTTP
- Zustand — global state

## Mobile

### Commands
```bash
cd mobile/insurance_mobile
flutter pub get   # install packages
flutter run       # run on connected device/emulator
flutter build apk # Android build
flutter build ios # iOS build
```

## Code Conventions

### .NET
- Use primary constructors for DI (`MyClass(IService service)`)
- Use `record` for Commands, Queries, and DTOs
- Use collection expressions (`[]`) over `new List<T>()`
- Return `Result<T>` from Application handlers — never throw for business errors
- Throw domain exceptions (`NotFoundException`, `DomainException`) for non-business errors
- Entity factory methods are `static Create(...)` — never `new` entities directly outside the entity
- State transitions are explicit methods on the entity (e.g., `policy.Activate()`)

### React
- Functional components with hooks only
- Co-locate API calls in `src/api/` modules
- Use TanStack Query for all server state

### Flutter
- Feature-first folder structure under `lib/features/`
- BLoC or Cubit for state management per feature

## Architecture Diagram

See [architecture.md](./architecture.md) for full layer diagram and data flow.
