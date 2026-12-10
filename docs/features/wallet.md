# Wallet (investments)

The wallet tracks investment holdings and their balances over time. The Nubank custody statement ("Extrato de Custódia") is the reference format. It lists each holding with its gross balance, estimated income tax (IR), IOF, fees, and net balance on one statement date.

The statement groups holdings into three sections, each with different columns:

| Section | Holding types | Columns |
| --- | --- | --- |
| Caixinhas (imported as type `Cdb`) | RDB boxes | Issuer, gross, IR, IOF, net, liquidity |
| Tesouro Direto | Government bonds | Maturity, quantity, invested amount, gross, IR, IOF, B3 fee, net, liquidity |
| Bolsa de Valores | FIIs and Brazilian stocks | Issuer and ticker, quantity, gross, liquidity |

A statement is a snapshot. The wallet therefore separates the holding itself from its balance on a date, so each new statement adds history instead of overwriting earlier values.

## Data model

`InvestmentModel` maps to `investments`:

| Column | Type | Notes |
| --- | --- | --- |
| `id` | `uuid` | Application-generated. |
| `type` | `text` | `Cdb`, `TesouroDireto`, `Stock`, `Fii`, `Other`, or `Crypto`. Stored as a string with `HasConversion<string>()`. |
| `name` | `text` | Box name, bond title, or issuer name. Required. |
| `ticker` | `text` | Optional, for example `MXRF11`. Stored uppercase. |
| `institution` | `text` | The broker or bank, for example `Nubank`. Required. |
| `maturity_date` | `timestamp` | Optional. Used by Tesouro Direto. |
| `liquidity_days` | `integer` | Business days until money is available: `0` for "No mesmo dia", `N` for "Até N dias úteis". |
| `created_at`, `updated_at`, `deleted_at` | `timestamp` | Standard timestamps. Deletion is soft. |

`InvestmentPositionModel` maps to `investment_positions`:

| Column | Type | Notes |
| --- | --- | --- |
| `id` | `uuid` | Application-generated. |
| `investment_id` | `uuid` | Foreign key to `investments`, restricted deletion. |
| `date` | `timestamp` | The statement date, truncated to the day. |
| `quantity` | `numeric(18,8)` | Optional. Units, shares, or bond fractions. |
| `invested_amount` | `numeric(18,2)` | Optional. Shown by Tesouro Direto. |
| `gross_balance` | `numeric(18,2)` | Required, `>= 0`. |
| `income_tax` | `numeric(18,2)` | Estimated IR, `>= 0`. |
| `iof` | `numeric(18,2)` | Estimated IOF, `>= 0`. |
| `fees` | `numeric(18,2)` | Custody fees such as the B3 fee, `>= 0`. |
| `file_id` | `uuid` | Optional foreign key to `files`. It is set when the balance came from an imported statement. |
| `created_at`, `updated_at` | `timestamp` | Standard timestamps. |

A unique index on `(investment_id, date)` allows one balance per investment per date. Recording a balance for a date that already has one replaces its values through `InvestmentPosition.Replace(...)`. It does not add a second row.

The net balance is calculated and never stored:

```text
net = gross − income tax − IOF − fees
```

For example, a Tesouro holding with gross 100,00, IR 2,50, IOF 0,00, and B3 fee 0,20 has a net balance of 97,30. This matches how the custody statement calculates its "Saldo líquido" column.

## Architecture

The wallet is a new feature. It uses all four layers described in [API architecture](../api/architecture.md) and does not use the legacy service pattern of Category and Person.

| Layer | Contents |
| --- | --- |
| Domain | `Investment`, `InvestmentPosition`, `InvestmentType` in `FinanceManager.Domain/Investments/`. |
| Application | Ports `IInvestmentRepository`, `IInvestmentReadRepository`, `IStatementParser`, and `IFileStore`. Contracts `InvestmentData`, `InvestmentPositionData` (includes `NetBalance`), `WalletItemData`, `ParsedStatement`, `StatementRow`, and `StatementPreviewData`. Use cases `Create`, `Update`, `Delete`, `List`, `RecordPosition`, `PreviewStatement`, and `ImportStatement`, plus `StatementRowMatcher`. Exceptions `InvestmentNotFoundException`, `StatementNotRecognizedException`, `StatementFileNotFoundException`, and `DuplicateStatementRowException`. |
| Infrastructure | The two EF records, `DatabaseContext` configuration, the migration `CreateInvestmentTables`, `InvestmentRepository`, `InvestmentReadRepository`, `InvestmentPersistenceMapper`, `NubankCustodyStatementParser`, the shared `PtBrAmountParser`, and `FileStore` (the `files`-backed `IFileStore`). |
| API | One controller per operation, requests, normalizers, FluentValidation validators, responses, and `InvestmentResponseMapper`. Handlers are registered in `Program.cs`. |

`InvestmentReadRepository` loads the active investments and their most recent balance (by `date` descending) in one grouped query.

## API endpoints

| Method | Route | Behavior |
| --- | --- | --- |
| `GET` | `/investments` | Lists active investments, each with its latest balance or `null`. |
| `POST` | `/investment` | Creates an investment and, optionally, its first balance in one save. Returns `201`. |
| `PUT` | `/investment/{id}` | Updates an active investment's fields. Returns `404` when not found. |
| `DELETE` | `/investment/{id}` | Soft-deletes an investment idempotently. Its balances are kept. |
| `POST` | `/investment/{id}/position` | Records or replaces the balance for a date. Returns `404` when the investment is not found. |
| `POST` | `/investments/statement/preview` | Reads a custody PDF and returns the parsed rows without saving any balances. |
| `POST` | `/investments/statement` | Saves a reviewed statement: creates missing investments and records every balance in one save. |

Status codes:

- `POST /investment` returns `201` with the new wallet item.
- `PUT /investment/{id}` and `POST /investment/{id}/position` return `404 { error }` for a missing or soft-deleted investment.
- `DELETE /investment/{id}` returns `200` even when the investment does not exist.
- `POST /investments/statement/preview` returns `422 { error: "Statement layout not recognised." }` when the file cannot be read as a custody statement or its totals do not match. Nothing is stored in that case.
- `POST /investments/statement` returns `404 { error }` when the `fileId` is not a stored custody statement or a `matchedInvestmentId` is not an active investment, and `422 { error }` when two rows resolve to the same investment.
- Unexpected errors return `500 { error: "Internal server error" }`.

Recording a balance truncates its date to the day, so `2026-12-08T15:30` replaces the balance stored for 2026-12-08.

The create body uses:

```json
{
  "type": "Fii",
  "name": "Example Real Estate Fund",
  "ticker": "ABCD11",
  "institution": "Nubank",
  "maturityDate": null,
  "liquidityDays": 2,
  "position": {
    "date": "2026-12-08",
    "quantity": 10,
    "investedAmount": null,
    "grossBalance": 95.40,
    "incomeTax": 0,
    "iof": 0,
    "fees": 0
  }
}
```

The update body has the same fields without `position`. The record-position body is the `position` object on its own.

The list response returns, for each item, the investment and its latest balance:

```json
{
  "investments": [
    {
      "investment": { "id": "...", "type": "Fii", "name": "...", "ticker": "ABCD11", "...": "..." },
      "latestPosition": { "date": "2026-12-08", "grossBalance": 95.40, "netBalance": 95.40, "...": "..." }
    }
  ]
}
```

Timestamp fields use the existing `created_at`, `updated_at`, and `deleted_at` names, as in `TransactionResponse`.

### Validation

Normalizers trim text with `RequestTextNormalizer` and uppercase the ticker. Validators enforce:

- `name` and `institution` are required, at most 120 characters, and pass `SafeSingleLineText()`.
- `ticker` is optional and at most 12 characters. Blank tickers become `null`.
- `type` must be a defined `InvestmentType`.
- `liquidityDays` is between 0 and 365.
- The balance `date` is required and not in the future.
- `grossBalance`, `incomeTax`, `iof`, and `fees` are `>= 0`. `quantity` and `investedAmount` are `>= 0` when present.
- "Not in the future" compares the balance date with today's date in UTC.

The statement preview accepts one `.pdf` file (case-insensitive extension) of at most 10 MB with a safe basename. The import request needs a non-empty `fileId`, a date that is not in the future, and at least one row. Each row follows the investment rules above, and its `matchedInvestmentId` cannot be an empty GUID.

`type` is sent and returned as a string (`"Fii"`). The enum converter is set on each `type` property, because the API has no global JSON enum converter.

## Wallet page

The client adds the route `/wallet` and a "Wallet" navigation item. The page follows the [client view and component pattern](../client/view-component-pattern.md) and the [client data-access pattern](../client/data-access-pattern.md).

| Layer | Files |
| --- | --- |
| Entities | `entities/InvestmentEntity.ts` |
| Controller | `controllers/InvestmentController.ts`: `list`, `create`, `update`, `delete`, `recordPosition`, `previewStatement`, `importStatement` |
| Queries | `queries/InvestmentQueries.ts` and the key `financeKeys.investments()`. Every mutation invalidates that key. |
| View | `views/wallet/index.vue` and `views/wallet/useController.ts` |

The page components are:

- **`WalletSummaryCards.vue`**: three totals: gross, estimated taxes (IR + IOF + fees), and net.
- **`WalletAllocation.vue`**: the split of the net total by investment type. It is a thin segmented bar above a list. Each row has a color swatch, the type, the amount, and the percentage.
  - Each type always keeps the same color. The colors come from `--color-series-1..6` tokens in `style.css`, with separate dark-mode values, validated for color-vision deficiency.
  - Each segment shows a tooltip on hover and focus.
- **`WalletTable.vue`**, built on `DataTable`. `GET /investments` returns the whole wallet, so this table is not paged: it is the one documented exception to the infinite-loading standard. Columns:
  - name, with the ticker below it
  - type
  - quantity
  - gross
  - taxes
  - net
  - percentage of the wallet
  - liquidity (D+n)
  - date of the last update
  - actions
- **`InvestmentActionsCell.vue`**: record balance, edit, and delete. Delete uses `ConfirmDialog`.
- **`InvestmentFormDialog.vue`**: creates and edits investments. Fields appear by type (`views/wallet/investmentFields.ts`):

  | Type | Ticker | Maturity | Quantity | Invested | IR | IOF | Fees |
  | --- | --- | --- | --- | --- | --- | --- | --- |
  | CDB | – | – | – | – | ✓ | ✓ | – |
  | Tesouro Direto | – | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
  | Stock, FII | ✓ | – | ✓ | – | – | – | – |
  | Other | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
  | Crypto | ✓ | – | ✓ | ✓ | – | – | – |

  Hidden amounts are sent as `0`, and a hidden quantity, invested amount, ticker, or maturity as `null`. When creating, the dialog also collects an optional first balance (sent only when a gross balance is entered) and shows the calculated net balance read-only.
- **`PositionFormDialog.vue`**: records a balance for a date, pre-filled with the latest values.
- **`StatementReviewDialog.vue`**: reviews an imported statement before it is saved. It opens from the "Import statement" button. Step 1 reads the PDF; a `422` shows the API message and keeps the dialog on that step. Step 2 lists every row with an "Include" checkbox, a **New** or **Matched** pill, editable quantity, gross, IR, IOF, and fees (by type, as in the table above), and the calculated net. "Import N rows" sends only the included rows.

The allocation colors are `--color-series-1..6` in `style.css`, assigned in `InvestmentType` order (CDB, Tesouro Direto, Stock, FII, Other, Crypto). That order also sets which segments sit next to each other in the bar, and it is part of the color-vision check: Crypto must stay after Other, because the dark yellow (FII) next to the green fails it. The light values were checked against white and the dark values against stone-900.

Crypto holdings, such as Bitcoin at Mercado Bitcoin, are entered by hand from the broker's balance screen. Mercado Bitcoin statements are not imported.

## Statement import

The custody PDF is read synchronously. It does not use the RabbitMQ queue described in [File processing](./file-processing.md):

- A statement has a few pages and parses in milliseconds, while a CSV can have thousands of rows.
- The values must be reviewed before they are saved, so the user needs the result immediately.

```mermaid
sequenceDiagram
    participant Client
    participant API
    participant Parser as NubankCustodyStatementParser
    participant DB as PostgreSQL

    Client->>API: POST /investments/statement/preview (PDF)
    API->>Parser: Extract and parse rows
    Parser-->>API: Statement date, rows, page-1 totals
    API->>API: Compare row sums with page-1 totals
    alt Totals do not match
        API-->>Client: 422 Statement layout not recognised
    else Totals match
        API->>DB: Store PDF in files (NubankCustody)
        API->>DB: Match rows to existing investments
        API-->>Client: fileId, date, rows (new or matched)
    end
    Client->>Client: Review, edit, or skip rows
    Client->>API: POST /investments/statement (fileId, date, rows)
    API->>DB: Create missing investments and record balances in one save
    API-->>Client: 200
```

### How the PDF is read

The parser uses PdfPig (NuGet package `PdfPig`, namespace `UglyToad.PdfPig`), a pure .NET library under the Apache-2.0 license. It has no native dependencies, so it runs unchanged in the Docker image. PdfPig returns every word with its position on the page.

1. **Lines.** Words are grouped into lines by their vertical position (a 2-point tolerance on the word's bottom edge) and sorted left to right. On every page, every line up to and including the CPF line (`000.000.000-00` pattern) is dropped, which removes the title, the holder's name, and the CPF. Everything from the line that starts with `DOCUMENTO VALIDADO` to the end of the page is also dropped. A section that continues on the next page therefore parses as one section.
2. **Statement date.** Read with `Custódia em: (\d{2}/\d{2}/\d{4})`.
3. **Sections.** A small state machine switches on the section headings:
   - `Caixinha "<name>"` starts a Caixinha row group, type `Cdb`. A box holds exactly one row (4 amounts: gross, IR, IOF, net). A second row in the same box is rejected, because its name could only be guessed.
   - `Custódia em Tesouro Direto` starts Tesouro rows, type `TesouroDireto`. A row is a maturity date and 7 amounts (quantity, invested, gross, IR, IOF, B3 fee, net). The bond name wraps around the row: text lines above it are the name ("Tesouro IPCA+"), and a year-only line just below it ("2029") is appended, giving "Tesouro IPCA+ 2029".
   - `Custódia em Bolsa de Valores` starts exchange rows. `Fundo Imobiliário (FII)` maps to `Fii` and `Ação brasileira` maps to `Stock`. The ticker is read with `\(([A-Z]{4}\d{1,2})\)`.
   - A line whose first word is `Total` ends the current section. Text after it, such as the `* Deságio` footnote, is ignored.
   - Column-header lines are skipped. Any other line with amounts that fits no row shape is rejected.
   - Every parsed row gets `institution = "Nubank"`.
4. **Numbers.** Amounts use the pt-BR format (`1.234,56`). They are parsed by the amount logic in `TransactionImportJob.ParseAmount`, which moves to a shared helper. Liquidity text maps to days: "No mesmo dia" is `0` and "Até N dia(s) útil(eis)" is `N`.
5. **Totals check.** Page 1 ("Resumo da posição consolidada") lists gross and net totals per section and overall. Only that block is read as the summary, because the notes page also has lines that start with "Tesouro Direto". The parser sums the rows (net = gross − IR − IOF − fees) and compares them with those totals using exact decimals. The check runs inside the parser: a mismatch, a missing `Total geral`, an unknown liquidity text, or a file that is not a PDF all raise `StatementNotRecognizedException`, which the preview endpoint returns as `422` instead of saving guessed values. This protects against future changes to the statement layout.

The parser exposes internal methods for the two halves, `ExtractLines(byte[])` and `ParseLines(pages)`. Unit tests use a text fixture with made-up data instead of a real PDF.

### Matching rows to investments

Each row is matched to an active investment at the same institution (always Nubank for parsed rows) by ticker, then by type and name. All comparisons ignore case, so a holding with the same ticker at another broker is never overwritten. Preview rows have this shape:

```json
{
  "matchedInvestmentId": "... or null",
  "type": "TesouroDireto",
  "name": "Tesouro IPCA+ 2029",
  "ticker": null,
  "maturityDate": "2029-05-15",
  "liquidityDays": 1,
  "position": { "quantity": 0.02, "investedAmount": 60.00, "grossBalance": 70.00, "incomeTax": 1.50, "iof": 0, "fees": 0.15 }
}
```

The review dialog marks each row as **new** or **matched**. The user can edit values or skip rows before confirming. Importing the same statement again matches every row and replaces the balances for that date, so nothing is duplicated.

On confirm, rows still marked new are matched again against the active investments and the investments created earlier in the same request, so an out-of-date preview cannot create a duplicate. Soft-deleted investments never match, so re-importing after a delete creates a new investment. Every balance is written for the statement date with the statement's `file_id`, and the request is saved once.

### File storage

Uploaded statements are stored in the existing `files` table with a new category:

- `NubankCustody` is appended to the end of `FileCategoryName`. The `category` column stores the enum as an integer, so appending keeps `CreditCard = 0` and `Extrato = 1` unchanged and needs no migration.
- **Required validator fix:** `UpladTransactionRequestValidator` checks the category with `.IsInEnum()`. After the new value is added, that check would accept `NubankCustody` on the CSV upload endpoint, and `TransactionImportJob.MapTransactionRequests` would then fail. The check must be changed to accept only `CreditCard` and `Extrato`, and a validator test must cover it.
- The preview endpoint stores the PDF only after parsing and the totals check succeed. `FileStore` (behind the Application port `IFileStore`) adds the file to the unit of work, because new use cases do not access `DatabaseContext` directly.
- The import accepts a `fileId` only if it is a non-deleted `files` row with category `NubankCustody`.
- The confirm request sends the `fileId` back. Every balance it records stores that `file_id`, so each balance links to the statement it came from.
- If a preview is cancelled, its file stays in `files` with no balances linked to it. This is acceptable at the current scale. A cleanup job can be added later.

### Privacy

A custody statement contains the account holder's name, CPF, address, email, and account number.

- The parser reads only the custody tables and ignores the identity block.
- The PDF's text is never logged.
- Stored statement bytes are part of the database, so database backups must be treated as sensitive.
- Real statements must never be committed. Put them in `imports/`, which is listed in `.gitignore`. The tracked `examples/` folder holds only mock files.
- The parser test fixture uses made-up personal data.

## Tests

| Test file | Covers |
| --- | --- |
| `Domain/InvestmentDomainTests.cs` | Net calculation, date truncation, replacing a balance, negative amounts, idempotent soft deletion, ticker normalization. |
| `Application/InvestmentHandlerTests.cs` | Create with and without a first balance in one save, update of a deleted investment, delete keeps balances. |
| `Application/RecordInvestmentPositionHandlerTests.cs` | Replaces on the same date (including a time component), creates on a new date, throws for an unknown or deleted investment. |
| `Application/StatementRowMatcherTests.cs` | Ticker match ignoring case, type-and-name fallback, deleted investments never match. |
| `Application/PreviewStatementHandlerTests.cs` | The file is stored once and rows are marked matched; nothing is stored when parsing fails. |
| `Application/ImportStatementHandlerTests.cs` | Creates missing investments with the file link, re-import without duplicates, stale preview, duplicate rows, unknown or deleted matched investment, unknown file. |
| `Infrastructure/InvestmentPersistenceTests.cs` | Repository round trip and the latest-balance read query. |
| `Validators/InvestmentRequestValidatorTests.cs` | The spec example, negative amounts, blank name, long ticker, undefined type, future date, liquidity range, PDF upload, import rows. |
| `Validators/UploadTransactionRequestValidatorTests.cs` | `NubankCustody` is rejected on the CSV upload. |
| `Controllers/InvestmentContractTests.cs` | String enum JSON, timestamp names, routes, and status mapping (201, 404, 200, 422). |
| `Normalization/RequestNormalizerTests.cs` | Investment and import-row normalization; nested request rows count as needing a normalizer. |
| `Statements/NubankCustodyStatementParserTests.cs` | All rows and types from the fixture, the Tesouro name joined across two lines, tickers, totals mismatch, page breaks inside a section, the notes page, one row per box, unknown liquidity, non-PDF bytes. It also parses the mock `examples/nubank-extrato-de-custodia.pdf` and checks it matches the fixture. A local smoke test parses `imports/Nubank_Extrato_de_Custodia_*.pdf` when it exists; it never prints values. |
| `Parsing/PtBrAmountParserTests.cs` | pt-BR and invariant amounts. |

## Verification

1. `dotnet build api/FinanceManager.sln` and `dotnet test api/FinanceManager.sln` pass, including the layer dependency tests.
2. `dotnet ef migrations has-pending-model-changes` reports no pending changes after the migration is added. See [Create database migrations](../database/create-migrations.md).
3. `pnpm --dir client run type-check` and `pnpm --dir client run build` pass.
4. With `docker compose up --build` running:
   - Holdings created through Swagger appear in `GET /investments`.
   - The section and overall net totals match the statement used.
5. At `/wallet`, in light and dark mode:
   - the totals are correct;
   - the allocation bar and its tooltips render without overlapping labels;
   - recording a balance for an existing date replaces it.
6. Importing a real statement:
   - the preview shows every holding;
   - after confirming, the totals match page 1 of the PDF;
   - importing the same statement again matches every row and duplicates nothing.
