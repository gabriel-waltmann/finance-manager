# API request validation

The API validates all user-controlled route, query, body, and multipart form inputs before a controller action runs. Validation rules live in the API project under `api/src/FinanceManager.Api/Validators` and use FluentValidation.

String inputs are normalized immediately after request models are bound and before FluentValidation runs. Normalization uses Unicode NFC and trims outer whitespace. Blank optional strings become `null`; email addresses, sort order, and import status are lowercased invariantly. Internal whitespace and punctuation are preserved.

## Architecture

`Program.cs` registers every validator in the assembly containing `ValidatorAssemblyMarker` and installs the request-normalization MVC filter. MVC first binds route, query, body, and form values; the ordered filter then normalizes bound request objects, runs their FluentValidation validators, and adds failures to model state before controller execution. Binding errors and validation failures are returned through `ValidationProblemDetailsFactory`.

Route IDs and standalone query flags use request models from `api/src/FinanceManager.Api/Requests/Common`:

- `RouteIdRequest` binds an endpoint's `{id}` value as a `Guid` and rejects an empty GUID.
- `WithDeletedRequest` binds `withDeleted` as a boolean. ASP.NET Core rejects values that cannot be converted to `true` or `false`.

One strongly typed normalizer per string-bearing request applies field-specific policies while request DTOs remain plain data classes with auto-properties. Normalizers are discovered from the API assembly and routed through a shared dispatcher. The transaction import job uses the same dispatcher before validating requests created from CSV rows. Database-dependent rules such as record existence and uniqueness remain in services and continue to produce their existing `404` or `409` responses.

## Rules

| Request area | Rules |
| --- | --- |
| Pagination | `page` is at least 1, `limit` is between 1 and 100, and `order` is `asc` or `desc` (case-insensitive and whitespace-tolerant). |
| Transaction filters | Search is at most 200 characters; optional person/category IDs cannot be empty; ID filters cannot be combined with their unassigned/uncategorized flags; start date cannot be after end date. |
| Auto assignment | At least one transaction filter and one assignment action are required; actions and target IDs must be consistent; category target IDs must be unique and non-empty. |
| Dashboard filters | Pagination rules apply; an optional person ID cannot be empty; start date cannot be after end date. |
| Import filters | Pagination rules apply; search is at most 200 characters; status is `Submitted`, `Processing`, `Finished`, or `Failed`. |
| Person create/update | Name is nonblank and at most 120 characters; email is nonblank, valid, and at most 254 characters; phone number is nonblank and at most 32 characters. |
| Transaction create/update | Date is not the default value; title is nonblank and at most 200 characters; amount is nonzero. Positive and negative amounts are accepted. |
| Assignment create/update | `personId` and `transactionId` are non-empty GUIDs. |
| Transaction upload | File is present, non-empty, has a `.csv` extension, is no larger than 10 MB, and has a safe basename of at most 255 characters; category is `CreditCard` or `Extrato` (`NubankCustody` is rejected). MIME type is not used as an authority. |
| Investment create/update | Type is a defined `InvestmentType` (`Cdb`, `TesouroDireto`, `Stock`, `Fii`, `Other`, `Crypto`), sent as a string; name and institution are nonblank and at most 120 characters; ticker is optional and at most 12 characters (uppercased, blank becomes `null`); liquidity days are between 0 and 365. A create body may include a first balance, checked with the balance rules. |
| Investment balance | Date is required and not after today's UTC date; gross balance, IR, IOF, and fees are at least 0; quantity and invested amount are at least 0 when present. |
| Statement preview | File is present, non-empty, has a `.pdf` extension, is no larger than 10 MB, and has a safe basename of at most 255 characters. A file that is not a readable custody statement passes validation and returns `422` from the endpoint. |
| Statement import | `fileId` is a non-empty GUID; date is required and not in the future; at least one row; each row follows the investment and balance rules, and an optional `matchedInvestmentId` cannot be empty. |
| Entity routes and deleted records | Route IDs are valid non-empty GUIDs; `withDeleted`, when supplied, is a valid boolean. |

Transaction dates may be in the past or future. Phone numbers intentionally have no locale-specific format rule.

Names, titles, email addresses, phone numbers, search text, and filenames reject control characters. Category descriptions may contain tabs and line breaks, but reject other control characters. These plain-text fields may contain characters such as `<` and `>`; the API does not remove markup-like text or store HTML-encoded content. SQL safety comes from parameterized EF queries and explicit `ILIKE` wildcard escaping. Callers must continue to render returned text with contextual output encoding and must not insert it as raw HTML.

Uploaded filenames are metadata only. Both slash styles are accepted from clients, but only the normalized basename is stored.

## Error response

Validation failures return HTTP `400` with content type `application/problem+json`. The `errors` object groups one or more messages by input field.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "instance": "/person",
  "errors": {
    "Email": [
      "'Email' is not a valid email address."
    ]
  }
}
```

Malformed route GUIDs and malformed boolean, date, enum, or numeric query values use the same response contract. Before this validation layer, some malformed route IDs reached `Guid.Parse` and produced a `500`, while invalid `withDeleted` values were treated as `false`. They now return `400`.

The web client reads the first field-level error from `errors`, then falls back to `detail`, `title`, and the API's older top-level error properties.

## Adding validation for a request

1. Add or update the request model under `api/src/FinanceManager.Api/Requests` and use typed auto-properties wherever model binding can validate the wire value.
2. If it has writable string properties, add a typed `RequestNormalizer<TRequest>` in the matching normalization domain folder. Assembly discovery registers it automatically, and the architecture test fails when a string-bearing request is missing or duplicates a policy.
3. Add an `AbstractValidator<TRequest>` under the matching API `Validators` domain directory.
4. Keep syntactic and cross-field request rules in the validator. Keep database lookups, uniqueness, permissions, and other service-level domain checks out of the validator.
5. Accept the request model from the appropriate controller source with `[FromRoute]`, `[FromQuery]`, `[FromBody]`, or `[FromForm]`. Validator discovery and the global filter require no controller changes.
6. Add normalization boundaries and invalid-input coverage under `api/tests/FinanceManager.Tests/Validators`. For changes to the HTTP contract, also add a case to the isolated validation pipeline tests.

Run the validation suite with:

```shell
dotnet test api/tests/FinanceManager.Tests/FinanceManager.Tests.csproj
```

Build both applications with:

```shell
dotnet build api/FinanceManager.sln
pnpm --dir client run build
```
