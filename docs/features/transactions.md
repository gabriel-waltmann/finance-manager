# Transactions implementation

A transaction is a dated financial entry with a title and a signed decimal amount. Transactions can be created through the CRUD API or by the asynchronous CSV import described in [File processing and import status](./file-processing.md).

## Data model

`TransactionModel` maps to the `transactions` table and stores:

| Field | Purpose |
| --- | --- |
| `id` | Application-generated GUID. |
| `date` | Date and time supplied for the financial entry. |
| `title` | Transaction description. |
| `amount` | Signed decimal amount. Positive and negative values are valid; zero is rejected. |
| `created_at` | UTC creation time. |
| `updated_at` | UTC time of the latest update, when applicable. |
| `deleted_at` | UTC soft-deletion time; `null` means the transaction is active. |

The API treats an active row with the same `date`, `title`, and `amount` as a duplicate. `CreateTransactionHandler` returns the existing conflict outcome, and the create controller returns `409`. Imported duplicates are skipped instead of failing the entire file.

## API endpoints

| Method | Route | Behavior |
| --- | --- | --- |
| `GET` | `/transactions` | Returns a filtered, ordered, paginated list with person and category assignments. |
| `GET` | `/transaction/{id}` | Returns one active transaction with its person and category assignments, or `404`. |
| `POST` | `/transaction` | Creates a transaction and returns it with `201`; an active duplicate returns `409`. |
| `PUT` | `/transaction/{id}` | Replaces `date`, `title`, and `amount`, and sets `updated_at`. |
| `DELETE` | `/transaction/{id}` | Sets `deleted_at` and returns `200`. A missing record also returns `200`. |
| `POST` | `/transaction/upload` | Accepts a CSV for asynchronous import. See [file processing](./file-processing.md). |
| `POST` | `/transactions/auto-assign` | Applies person and category changes to every active transaction matching the supplied filters. |

Create and update requests use the same shape:

```json
{
  "date": "2026-07-21T00:00:00Z",
  "title": "Electricity bill",
  "amount": -125.40
}
```

The date must not be the default .NET value, the title must be nonblank and at most 200 characters, and the amount must not be zero.

## Listing and filtering

`GET /transactions` supports:

| Query parameter | Meaning |
| --- | --- |
| `search` | Case-insensitive substring search over transaction titles and assigned person names. SQL wildcard characters are escaped and treated literally. |
| `startDate` | Inclusive lower date boundary. |
| `endDate` | Inclusive calendar-day upper boundary, implemented as less than the next day. |
| `personId` | Only transactions actively assigned to this person. |
| `unassigned` | Only transactions without an active assignment. It cannot be combined with `personId`. |
| `categoryIds` | Repeated parameter that includes transactions containing every selected visible category. |
| `uncategorized` | Includes transactions without visible active categories. It cannot be combined with `categoryIds`. |
| `page` | One-based page number; default `1`. |
| `limit` | Page size from 1 to 100; default `20`. |
| `order` | `asc` or `desc` by transaction date, then creation time; default `desc`. |
| `withDeleted` | Includes soft-deleted transactions and related records when `true`. |

Send multiple categories as repeated keys, for example `categoryIds={id1}&categoryIds={id2}`. A transaction must contain every requested category, but it may contain additional categories. An empty or omitted category selection applies no category filter. The service counts the filtered query before applying `Skip` and `Take`, so the response contains `page`, `limit`, `total`, and `totalPages` alongside `transactions`.

Search matches transaction titles, assigned person names, and visible category titles. Each list item and the single-transaction endpoint return this structure:

```json
{
  "transaction": {
    "id": "...",
    "date": "2026-07-21T00:00:00Z",
    "title": "Electricity bill",
    "amount": -125.40,
    "created_at": "...",
    "updated_at": null,
    "deleted_at": null
  },
  "transactionPerson": null,
  "person": null,
  "transactionCategories": [],
  "categories": []
}
```

When assignments exist, the response contains the person link/person and arrays of transaction-category links/visible categories. Links to soft-deleted categories remain in `transactionCategories`, but deleted categories are omitted from `categories`. The list implementation loads the transaction page first and then fetches related records for those transaction IDs.

## Bulk auto assignment

`POST /transactions/auto-assign` performs a one-time bulk update over active transactions. Its nested `filter` accepts inclusive `startDate` and `endDate`, `personId` or `unassigned`, and `categoryId` or `uncategorized`. At least one filter is required. The service snapshots all matching IDs before changing any assignment, so a change that makes a transaction stop matching does not alter the operation's scope.

`personAction` accepts `unchanged`, `set`, or `clear`; `set` requires `targetPersonId`. `categoryAction` accepts `unchanged`, `add`, `replace`, or `clear`; `add` and `replace` require one or more unique `targetCategoryIds`. Add preserves existing visible categories, while replace makes the requested active categories the visible set. Historical links to deleted categories remain untouched.

The service validates active assignment targets before making changes, saves the operation as one unit, and returns `matchedCount`, `personChangedCount`, and `categoryChangedCount`. Missing or deleted assignment targets return `404`; invalid filter/action combinations return `400`.

## Soft deletion and current behavior

Reads exclude soft-deleted rows by default, and creation only considers active rows when checking for duplicates. Deletion is logical rather than physical, preserving history and import links.

The current update implementation looks up a transaction directly by primary key. Consequently, it can update a soft-deleted transaction, and a missing ID is currently handled by the controller's generic `500` path rather than a `404`. This describes the current behavior and is not a recommended API contract.

## Code map

- Controllers and HTTP mappings: `api/src/FinanceManager.Api/Controllers/Transaction`
- Use cases and ports: `api/src/FinanceManager.Application/Transactions`
- Domain entities: `api/src/FinanceManager.Domain/Transactions`
- EF records and repositories: `api/src/FinanceManager.Infrastructure/Persistence/Transactions` and `Models/Transaction`
- Requests, validators, and responses: the matching folders in `api/src/FinanceManager.Api`
