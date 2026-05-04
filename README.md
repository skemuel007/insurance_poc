# InsuranceApp POC

A proof-of-concept insurance management system comprising:

- **Backend**: .NET 10 Web API (Clean Architecture)
- **Frontend**: React + TypeScript (Vite)
- **Mobile**: Flutter (iOS & Android)

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | 10.0+ |
| Node.js | 20+ |
| Flutter | 3.x+ |
| SQL Server | 2019+ / LocalDB |

## Project Structure

```
insurance_app/
├── backend/                        # .NET Clean Architecture API
│   ├── InsuranceApp.sln
│   └── src/
│       ├── InsuranceApp.Domain/    # Entities, Enums, Interfaces, Exceptions
│       ├── InsuranceApp.Application/ # CQRS, Commands, Queries, Validators
│       ├── InsuranceApp.Infrastructure/ # EF Core, Repos, Services
│       └── InsuranceApp.API/       # Controllers, Middleware, Program.cs
├── frontend/
│   └── insurance-web/              # React + TypeScript (Vite)
└── mobile/
    └── insurance_mobile/           # Flutter mobile app
```

## Getting Started

### Backend

```bash
cd backend

# Update connection string in src/InsuranceApp.API/appsettings.json
# Then run migrations:
dotnet ef database update --project src/InsuranceApp.Infrastructure --startup-project src/InsuranceApp.API

# Start the API:
dotnet run --project src/InsuranceApp.API
# API: https://localhost:7xxx | Swagger: https://localhost:7xxx/swagger
```

### Frontend

```bash
cd frontend/insurance-web
npm install
npm run dev
# App: http://localhost:5173
```

### Mobile

```bash
cd mobile/insurance_mobile
flutter pub get
flutter run
```

## Key Features

- Customer management (create, list, update)
- Insurance policy lifecycle (draft → active → expired/cancelled)
- Claims submission and processing workflow
- JWT-based authentication (ready to wire up)
- Swagger/OpenAPI documentation

## Architecture

See [architecture.md](./architecture.md) for a full breakdown of the Clean Architecture layers and design decisions.

## Development Guidelines

- Follow CQRS with MediatR for all business operations
- Use FluentValidation for input validation via pipeline behavior
- All domain mutations go through entity factory methods or explicit state-transition methods
- Never bypass the domain layer from Infrastructure or API directly
