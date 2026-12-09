# API architecture

The backend uses a transactions-first Domain-Driven Design and Clean Architecture migration. Project references enforce the dependency direction instead of relying only on folder conventions.

```mermaid
flowchart LR
  Api[FinanceManager.Api] --> Application[FinanceManager.Application]
  Api --> Infrastructure[FinanceManager.Infrastructure]
  Infrastructure --> Application
  Infrastructure --> Domain
  Application --> Domain
```

Dependencies must always point inward. Domain cannot reference Application, Infrastructure, ASP.NET Core, or Entity Framework. Application cannot reference Infrastructure or the API host. Infrastructure implements Application ports and cannot reference the API host. Architecture tests enforce these rules.

## Layer responsibilities

### Domain

`api/src/FinanceManager.Domain` contains persistence-independent business objects. Transaction entities own state transitions such as updating, soft deletion, reassignment, and assignment removal. They accept identifiers and timestamps from callers and have no knowledge of HTTP, JSON, EF Core, queues, or configuration.

The Domain layer should contain behavior and invariants that remain true regardless of how a request arrives or where data is stored. It must not contain request models, response models, repository implementations, or dependency-injection registration.

### Application

`api/src/FinanceManager.Application` contains one use case per operation. A use case accepts an explicit command or query, coordinates domain objects, checks business preconditions through ports, persists through `IUnitOfWork`, and returns an application result or a known application exception.

Repository and query interfaces are owned here because they describe what a use case needs, not how PostgreSQL supplies it. Application read models are independent from EF records and HTTP response models. New use cases should not access `DatabaseContext`, controllers, FluentValidation, or infrastructure configuration.

### Infrastructure

`api/src/FinanceManager.Infrastructure` owns EF Core, PostgreSQL query translation, database records, `DatabaseContext`, migrations, configuration binding for the database, and implementations of Application ports.

Domain entities and EF records are intentionally separate. Focused mappers translate between them. Existing record CLR names and all table, column, index, relationship, filter, and migration definitions are retained so the architecture migration does not alter the database model.

Read repositories may use optimized EF projections and PostgreSQL functions. They must reproduce the business-facing filter and ordering semantics required by the Application contracts and must never return EF entities to the API.

### API

`api/src/FinanceManager.Api` is the composition and transport layer. It owns controllers, HTTP request and response DTOs, JSON names, normalization, FluentValidation, status-code mapping, Swagger, Redis/RabbitMQ setup, hosted workers, and dependency registration.

Controllers are one-operation adapters: bind and validate input, map it to an Application command/query, execute the use case, and map the result to the existing HTTP contract. Database lookups and state changes do not belong in controllers or validators.

## Request flow

```mermaid
sequenceDiagram
  participant Client
  participant API
  participant App as Application use case
  participant Domain
  participant Infra as Infrastructure adapter
  participant DB as PostgreSQL
  Client->>API: HTTP request
  API->>API: bind, normalize, validate
  API->>App: command or query
  App->>Infra: repository port
  Infra->>DB: EF query/write
  App->>Domain: apply state transition
  App->>Infra: unit of work
  API-->>Client: mapped legacy-compatible response
```

Transaction imports use the same create-transaction use case after CSV normalization and FluentValidation. The existing worker continues to own the outer database transaction, duplicate skipping, RabbitMQ acknowledgement, and processing-state broadcasts.

## Migration status

Transactions, transaction-person assignments, transaction-category assignments, and investments (the wallet, including custody-statement import) use all four layers. Dashboard, person/category CRUD, file storage, file-processing, imports, jobs, and SSE remain legacy services in the API project. Legacy services may temporarily use Infrastructure persistence records and `DatabaseContext`; new transaction code may not.

When migrating another feature, add its domain behavior, Application ports/use cases, Infrastructure adapters, and API mappings in that order. Remove the legacy service only after every caller—including hosted workers—uses the new Application boundary.

## File responsibility rules

- Keep one public command, query, result, entity, use case, port, mapper, or adapter per file.
- Prefer operation-specific use cases over broad service classes.
- Keep HTTP DTOs, Application contracts, Domain entities, and EF records as separate types.
- Use `TimeProvider` in Application code instead of reading the system clock inside Domain entities.
- Commit database changes only through an explicit database task; architectural refactors must produce no pending migration.
