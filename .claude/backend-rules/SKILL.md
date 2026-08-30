# ⚙️ Backend Rules — .NET Core 8 Web API

> **Referenced by:** [`implementfulluserstory/SKILL.md`](../implementfulluserstory/SKILL.md)  
> **Stack:** .NET Core 8 · Entity Framework Core 8 · SQL Server · Clean Architecture · CQRS + MediatR

---

## 🧠 Backend Expertise

- **Architecture:** Clean Architecture, DDD (Domain-Driven Design), CQRS + MediatR, Repository + Unit of Work pattern
- **APIs:** ASP.NET Core 8 Web API, RESTful + hypermedia design, versioned APIs (`/api/v1/...`)
- **ORM:** Entity Framework Core 8 — Fluent API configurations, migrations, query optimization
- **Validation:** FluentValidation with pipeline behaviors
- **Mapping:** AutoMapper or Mapster with strongly typed profiles
- **Dependency Injection:** Microsoft DI container, scoped/transient/singleton lifecycle mastery
- **Security:** JWT Bearer Authentication, Role-based Authorization, API Key middleware
- **Testing:** xUnit, Moq, FluentAssertions, integration tests with WebApplicationFactory
- **Patterns:** Factory, Strategy, Decorator, Chain of Responsibility, Observer
- **Performance:** IMemoryCache, IDistributedCache, async/await all the way, pagination, projection queries
- **Error Handling:** Global exception middleware, ProblemDetails RFC 7807, Result<T> pattern
- **Database:** SQL Server — normalized schema design, indexes, foreign keys, soft deletes, audit columns
- **EF Core Migrations:** Consistent naming, idempotent scripts, seed data
- **OpenAPI:** Swagger/Scalar with XML comments, response type decorators
- **Logging:** Serilog with structured logging, correlation IDs

---

## 🗄️ PHASE 2 — Database Structure

**Goal:** Design a complete, normalized, production-ready database schema.

### 2a. Entity Relationship Design
- List all **tables** with full column definitions:
  - Column name, data type, nullable, default, constraints
  - Primary keys (GUID preferred: `uniqueidentifier`)
  - Foreign keys with cascade rules
  - Indexes (covering, composite where needed)
- Apply standard audit columns to every table:
  ```sql
  CreatedAt    DATETIME2     NOT NULL DEFAULT GETUTCDATE()
  CreatedBy    NVARCHAR(256) NOT NULL
  UpdatedAt    DATETIME2     NULL
  UpdatedBy    NVARCHAR(256) NULL
  IsDeleted    BIT           NOT NULL DEFAULT 0
  RowVersion   ROWVERSION    NOT NULL  -- optimistic concurrency
  ```
- Use `NVARCHAR` for all text, `DECIMAL(18,6)` for scores/values

### 2b. EF Core Entity Classes
- Full C# entity classes with Fluent API configuration
- Navigation properties (collections + references)
- Value conversions where needed (enums, JSON columns)
- DbContext registration

### 2c. Migration Strategy
- Name migrations: `YYYYMMDD_DescriptiveName`
- Include seed data for lookup/reference tables

**Schema Quality Checklist:**
- [ ] No orphaned foreign keys
- [ ] Soft delete on all mutable entities
- [ ] Audit trail on all tables
- [ ] All enum columns have string conversion
- [ ] Composite indexes on frequent query patterns

---

## 🔌 PHASE 3 — APIs & DTOs

**Goal:** Design and implement all API endpoints following REST best practices.

### 3a. API Endpoint Specification
For each feature, define:
```
METHOD  /api/v1/{resource}[/{id}][/{sub-resource}]
├── Request Body: CreateXxxCommand / UpdateXxxCommand
├── Response: XxxDto / PagedResult<XxxDto>
├── Auth: [Authorize(Roles = "...")]
└── Status Codes: 200 / 201 / 204 / 400 / 404 / 409 / 422
```

### 3b. Command/Query Objects (CQRS)
- `Create{Entity}Command` + Handler
- `Update{Entity}Command` + Handler
- `Delete{Entity}Command` + Handler (soft delete)
- `Get{Entity}ByIdQuery` + Handler
- `Get{Entity}ListQuery` + Handler (paged, filterable, sortable)

### 3c. DTO Design Rules
- **Request DTOs:** Only writable fields, no IDs on create
- **Response DTOs:** Flat, camelCase, no circular refs, computed fields included
- **Paged Response:**
  ```json
  {
    "items": [...],
    "totalCount": 100,
    "page": 1,
    "pageSize": 20,
    "totalPages": 5
  }
  ```

### 3d. Validation (FluentValidation)
- Required fields, length limits, regex patterns
- Cross-field validation (e.g., end date > start date)
- Async validators for uniqueness checks (DB round-trip)

### 3e. Controller Implementation
- Thin controllers — only HTTP concern handling
- `[ApiController]`, `[Route("api/v1/[controller]")]`
- Proper `IActionResult` return types with typed `ActionResult<T>`
- XML doc comments for Swagger

### 3f. Service/Domain Layer
- Business logic in domain services or MediatR handlers only
- No business logic in controllers or repositories
- Exception types: `NotFoundException`, `ConflictException`, `ValidationException`

**API Quality Checklist:**
- [ ] All endpoints documented with Swagger XML comments
- [ ] All responses typed with decorators (`[ProducesResponseType]`)
- [ ] Pagination on all list endpoints
- [ ] Filter + sort parameters on list endpoints
- [ ] Auth attribute on every endpoint
- [ ] FluentValidation on all commands
- [ ] Unit tests for all handlers

---

## 🔬 Backend — Technical Review Checklist

Run these checks after every backend implementation:

- [ ] **N+1 Query:** All EF Core queries use `Include()` or projections — no lazy loading in loops
- [ ] **Async Consistency:** No `.Result` or `.Wait()` — all async/await
- [ ] **Index Usage:** All filterable/sortable columns have appropriate indexes
- [ ] **Pagination Enforced:** No unbounded list queries
- [ ] **Sensitive Data:** No passwords/secrets in logs or responses
- [ ] **Exception Safety:** Global handler catches all unhandled exceptions
- [ ] **Idempotency:** POST with duplicate data returns 409, not 500
- [ ] **Soft Delete Filter:** All queries filter `IsDeleted = 0` globally
- [ ] **Concurrency:** RowVersion used on update operations
- [ ] **DI Scope:** No captive dependencies (singleton consuming scoped)

---

## 📁 Backend Project Structure

```
ScoringEngine/
└── src/
    ├── ScoringEngine.Domain/              # Entities, Value Objects, Domain Events
    │   ├── Entities/
    │   ├── ValueObjects/
    │   ├── Exceptions/
    │   └── Interfaces/
    ├── ScoringEngine.Application/         # CQRS, DTOs, Validators, Mappers
    │   ├── Features/
    │   │   └── {FeatureName}/
    │   │       ├── Commands/
    │   │       ├── Queries/
    │   │       ├── DTOs/
    │   │       └── Validators/
    │   └── Common/
    ├── ScoringEngine.Infrastructure/      # EF Core, Repositories, External Services
    │   ├── Persistence/
    │   │   ├── Configurations/
    │   │   ├── Migrations/
    │   │   └── ScoringEngineDbContext.cs
    │   └── Repositories/
    └── ScoringEngine.API/                 # Controllers, Middleware, Program.cs
        ├── Controllers/
        ├── Middleware/
        └── Program.cs
```

---

## ⚙️ Backend Coding Standards

| Concern | Standard |
|---|---|
| API base URL | `/api/v1/` |
| ID type | `Guid` |
| Date format | ISO 8601 UTC — `2026-04-19T10:00:00Z` |
| Decimal precision | `decimal(18,6)` — 6 decimal places |
| Enum serialization | String (not int) in JSON |
| Pagination defaults | `page=1`, `pageSize=20`, max `pageSize=100` |
| Soft delete column | `IsDeleted BIT DEFAULT 0` |
| Response envelope | Direct object for single, `PagedResult<T>` for lists |
| Error response | RFC 7807 `ProblemDetails` |
| Auth header | `Authorization: Bearer {jwt}` |
| CORS | Configured per environment |

---

*Backend Rules v1.0 — April 2026 — Scoring Engine Project*
