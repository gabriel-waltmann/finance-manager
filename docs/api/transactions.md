# Transaction module

The transaction module is the first feature migrated to the layered architecture described in [API architecture](./architecture.md).

## Supported use cases

Application handlers cover transaction creation, detail retrieval, filtered/paginated listing, update, idempotent soft deletion, and bulk auto-assignment. Separate handlers cover transaction-person CRUD and replacement of transaction categories.

Transaction creation rejects an active row with the same date, title, and amount. The import worker calls the same handler and continues to skip this duplicate outcome. Updates retain the current behavior of addressing a row by ID, while reads exclude soft-deleted transactions unless the list explicitly requests deleted data.

The list read repository preserves:

- inclusive start dates and end dates implemented as the following exclusive day;
- case-insensitive PostgreSQL `ILIKE` title, person, and category search with wildcard escaping;
- all-selected-category matching, unassigned and uncategorized filters;
- active/deleted relationship visibility controlled by `withDeleted`;
- date/creation-time ordering, pagination counts, category ordering, and one selected person assignment.

## Assignment behavior

Person assignment creation requires an active person and active transaction and permits only one active person link per transaction. Deleting an assignment is idempotent.

Category replacement validates every requested category before modifying links. It soft-deletes removed links and creates missing links. Active links to soft-deleted categories are preserved as history and are not silently removed.

Bulk auto-assignment validates targets even when no transaction matches, updates every match without preview pagination, saves once, and reports transaction-level person/category change counts. `unchanged`, `set`, `clear`, `add`, and `replace` retain their existing meanings.

## Compatibility boundary

Routes, request DTOs, validation, response structure, status codes, error messages, timestamp JSON names, soft-delete behavior, SSE, RabbitMQ payloads, and configuration keys are unchanged. API response DTOs explicitly map `created_at`, `updated_at`, and `deleted_at`; EF records are no longer serialized by migrated endpoints.

The persistence model remains the existing PostgreSQL schema. Existing migrations and `DatabaseContextModelSnapshot` are retained unchanged. Verify architectural work with:

```shell
dotnet ef migrations has-pending-model-changes \
  --project api/src/FinanceManager.Infrastructure/FinanceManager.Infrastructure.csproj \
  --startup-project api/src/FinanceManager.Api/FinanceManager.Api.csproj
```
