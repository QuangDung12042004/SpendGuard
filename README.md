# SpendGuard

Clean Architecture (.NET 10) solution for **SpendGuard** — Personal Finance & Impulse-Control System ("Khiên chặn chốt đơn" & "Hôm nay tiêu được bao nhiêu").

## Solution Structure

- `Directory.Build.props` & `Directory.Packages.props` — Shared MSBuild settings (`net10.0`, `Nullable=enable`, `TreatWarningsAsErrors=true`) and Central Package Management (CPM).
- `src/SpendGuard.Domain` — Pure DDD domain layer (zero external dependencies): Primitives (`Money`, `AggregateRoot`, `ISoftDeletable`), ValueObjects, Enums, Domain Events, and Aggregates (`Identity`, `Ledger`, `Planning`, `Ingestion`, `Behavioral`).
- `src/SpendGuard.UseCases` — Application layer: Repository/UnitOfWork/Service abstractions (`IRepository<T>`, `IReadRepository<T>`, `IUnitOfWork`, `IDomainEventDispatcher`, `ICurrentUserService`, `ITelegramNotificationService`, `IParserTemplateProvider`, `IRoastTemplateProvider`), 3 Core Engine contracts/stubs (`NaturalTextParser`, `DailyLimitCalculator`, `ContextualRoastEngine`), Phase 1 CQRS vertical slice stubs (Mediator + FluentValidation), and Specifications.
- `src/SpendGuard.Infrastructure` — Technical implementations: EF Core `AppDbContext` (with soft-delete global query filters & `DECIMAL(18,2)` money precision), entity configurations, generic `EfRepository<T>`, `UnitOfWork`, `DomainEventDispatcher`, `MemoryCache` template providers, and `TelegramNotificationService`.
- `src/SpendGuard.Web` — ASP.NET Core Web API entry point: FastEndpoints REPR skeleton (`/api/v1/ingest`, `/api/v1/shield/simulate`, `/api/v1/shield/{checkId}/decide`, `/api/v1/wallets/{walletId}/reconcile`, `/api/v1/dashboard/today`), `GET /health`, `ApiKeyAuthenticationMiddleware`, `CurrentUserService`, Swagger + Scalar OpenAPI UI.
- `tests/SpendGuard.UnitTests` — Domain and use-case unit tests.
- `tests/SpendGuard.IntegrationTests` — Infrastructure & DI wiring integration tests.
- `tests/SpendGuard.FunctionalTests` — End-to-end HTTP endpoint tests via `WebApplicationFactory<Program>`.

## Build & Test

```powershell
dotnet restore SpendGuard.sln
dotnet build SpendGuard.sln --no-restore
dotnet test SpendGuard.sln --no-build
```
