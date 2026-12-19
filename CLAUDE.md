# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run Commands

```bash
# Build entire solution
dotnet build PP-ERP.sln

# Run the API project (https://localhost:7260, Swagger at /swagger in dev)
dotnet run --project PP-ERP.API

# Run the Blazor WEB app (https://localhost:7276)
dotnet run --project PP-ERP.WEB

# EF Core migrations (run from solution root, startup project is API)
dotnet ef migrations add <MigrationName> --project PP-ERP.Infrastructure --startup-project PP-ERP.API
dotnet ef database update --project PP-ERP.Infrastructure --startup-project PP-ERP.API
```

No test project exists yet.

**Important:** API must be running before WEB — the WEB project calls the API over HTTP.

## Architecture

Clean Architecture .NET 8 solution with 6 projects across 4 layers:

**Domain** (`PP-ERP.Domain`) — Entities only, no dependencies. Entities use UPPERCASE naming (COMPANY, BRANCH, SYS_USER, FLEX, FLEX_ITEM, VENDOR, CUSTOMER, UOM, PAYMENT_TERM, PRODUCT, PURCHASE_REQUEST, PURCHASE_ORDER, GOODS_RECEIPT, STOCK_ADJUSTMENT and their `_LINE` tables, STOCK_TRANSACTION, STOCK_COST_ALLOCATION) with common audit fields: `CREATED_BY_ID`, `CREATED_DATE`, `LAST_UPDATE_ID`, `LAST_UPDATE_DATE`, `IS_ACTIVE`, `IS_DELETE`, `ROW_UN` (GUID).

> **Master Data:** VENDOR, CUSTOMER, UOM, PAYMENT_TERM, PRODUCT have DTOs, UoW repos (`Vendor`, `Customer`, `Uom`, `PaymentTerm`, `Product`), MediatR handlers and API controllers (`api/vendor`, `api/customer`, `api/uom`, `api/paymentterm`, `api/product`, each with `[RequirePermission]`) and WEB pages (`/vendor`, `/customer`, `/product`, `/uom`, `/payment-term`, menu group "Master Data"). Each entity has a `{Entity}Helper` (Projection, ValidateAsync, Apply, EnsureCanDeleteAsync). Codes are unique among non-deleted rows (filtered unique index + `ConflictException`); GetAll takes `?includeInactive=true`; GetById returns inactive rows too. Deleting a UOM/Payment Term that is still used returns 409.
> **Purchase (PR → PO → GR):** `PURCHASE_REQUEST`/`_LINE`, `PURCHASE_ORDER`/`_LINE`, `GOODS_RECEIPT`/`_LINE` (UoW `PurchaseRequest`, `PurchaseRequestLine`, `PurchaseOrder`, `PurchaseOrderLine`, `GoodsReceipt`, `GoodsReceiptLine`). Documents belong to the current company/branch (`ICurrentUserService`), numbers come from `IDocumentNumberService` (auto) or are typed when the branch has no rule, and cannot change after create. Shared code: `Application/Organization/Purchase/PurchaseCommon` (work context, document no, status via FLEX, line merge/soft delete, remaining-qty check, VAT) and `PurchaseLinkSync` (recomputes PR `ORDERED_QTY` / PO `RECEIVED_QTY` from non-cancelled, non-deleted child docs incl. drafts, auto-closes the source when complete and reopens it when not, unless `IS_CLOSED_MANUALLY`). Totals use `PP-ERP.DTO/Purchase/PurchaseTotals` (API + WEB). Lines share `PARAM_/RESULT_PURCHASE_LINE_DTO` (`REF_LINE_ID` = source line, `PROCESSED_QTY` = ordered/received). Status flow: create = DRAFT (edit/delete only here) → `approve` = APPROVED → `close` (PR/PO, manual) or auto CLOSED; `cancel` from DRAFT/APPROVED, blocked (409) while a non-cancelled child doc references it. API `api/purchaserequest|purchaseorder|goodsreceipt` (+ `/{id}/approve|cancel|close`, `GET pending`). WEB `/purchase-request`, `/purchase-order` (`?fromPr=`), `/goods-receipt` (`?fromPo=`), menu "จัดซื้อ", components in `Components/Purchase/` (`PurchaseLineEditor`, `PurchaseTotalsPanel`, `PurchaseDocumentActions`). GR approve posts stock (see Inventory); GR cancel from APPROVED unposts it. Vendors/products used by these documents cannot be deleted (409).
> **Inventory (real-time FIFO):** stock is per company/branch (no sub-warehouse). `IInventoryService` (Application) → `InventoryService` (Infrastructure) with `PostAsync(StockPosting)` / `UnpostAsync(type, docId)`; call it inside `ExecuteInTransactionAsync` (it locks each company/branch/product with `sp_getapplock`). `STOCK_TRANSACTION` = one row per document line (`QTY_IN` or `QTY_OUT`); IN rows are the FIFO cost layers (`QTY_REMAINING`), OUT rows get `UNIT_COST`/`COST_AMOUNT` from `STOCK_COST_ALLOCATION` (derived data, hard-deleted and rebuilt, the one exception to soft delete). Every post/unpost recalculates that product from the document date (backdated docs and cancels re-cost later outs); an OUT can only use layers dated on/before it, stock may never go negative on any date → `ConflictException` (409) and the whole approve/cancel rolls back. Products with `IS_STOCK_ITEM = false` are skipped; a product with stock movements cannot change UOM / stop stock tracking / be deleted. GR cost = line `AMOUNT × PRICE_BEFORE_VAT / SUB_TOTAL` (header discount spread, VAT excluded). Balance = Σin − Σout qty and Σin cost − Σout cost. `STOCK_ADJUSTMENT` (doc type `ADJ`, permission `STOCK_ADJUSTMENT`) = IN lines with typed cost (opening balance, found stock) / OUT lines costed by FIFO on approve; result shows live FIFO cost from STOCK_TRANSACTION. API `api/stock` (balance, `?onlyInStock=true`), `api/stock/{productId}?from&to` (card: balance, remaining layers, movements with running balance + allocations), `api/stockadjustment` (+ approve/cancel). WEB `/stock`, `/stock/{productId}`, `/stock-adjustment`, menu "คลังสินค้า". Sales invoice should post OUT lines through the same service (`StockDocumentTypes` in DTO has names/URLs).

**Application** (`PP-ERP.Application`) — Business logic via MediatR v13 (CQRS pattern). Contains:
- `Repositories/IRepositories.cs` — Generic repository interface with async CRUD, predicate queries, includes, AsNoTracking, AsSplitQuery support
- `UnitOfWork/IUnitOfWork.cs` — Exposes typed repository properties (`Company`, `Branch`, `Flex`, `FlexItem`, `User`, `Role`, `RolePermission`, `UserRole`, `Vendor`, `Customer`, `Uom`, `PaymentTerm`, `Product`, purchase documents and lines, `StockTransaction`, `StockCostAllocation`, `StockAdjustment`, `StockAdjustmentLine`) plus transaction management
- `Organization/{Entity}/Queries|Commands/` — MediatR handlers organized by domain area then by operation type
- `Interfaces/IBlobStorageService.cs` — File storage abstraction (upload/delete/list, public & private containers, CDN support)
- `Interfaces/IDocumentNumberService.cs` — Auto document numbers (`GenerateAsync(companyId, branchId, documentType, documentDate, userId)`), implemented in Infrastructure with a row-locked (`UPDLOCK, HOLDLOCK`) counter in `DOCUMENT_RUNNING` keyed by company/branch/type/period. Call it inside `IUnitOfWork.ExecuteInTransactionAsync` so the number is reserved with the document. Format tokens: `{PREFIX} {BRANCH} {YYYY} {YY} {BYYYY} {BYY} {MM} {DD} {RUNNING}`; default `{PREFIX}{YY}{MM}-{RUNNING}`, 4 digits, monthly reset
- **Document numbering settings** — set once per menu at WEB `/document-running` (menu "ตั้งค่า"). Each document type can have several formats (rules) in `DOCUMENT_RUNNING_SETTING` (one row per rule: `PREFIX`, `FORMAT`, `RUNNING_LENGTH`, `RESET_TYPE`, `ALL_BRANCHES` = "สาขาอื่นทั้งหมด" (max one per type), `SORT_ORDER`, `IS_ACTIVE` = menu on/off); each rule picks its branches in `DOCUMENT_RUNNING_SETTING_BRANCH` (a branch belongs to at most one rule; link rows soft-deleted/reactivated). A branch uses the rule that lists it, else the `ALL_BRANCHES` rule, else types the code by hand. `IsAutoAsync(type, branchId)` / `GenerateAsync(type, branchId, ...)` use `ICurrentUserService.BRANCH_ID`. Types and defaults live in `PP-ERP.DTO/DocumentRunning/DocumentRunningCatalog` (master data VENDOR/CUSTOMER/PRODUCT/UOM/PAYMENT_TERM = scope GLOBAL: counters have null COMPANY_ID/BRANCH_ID and are keyed by `DOCUMENT_RUNNING_SETTING_ID`; documents PR..RC = scope BRANCH: counters per company/branch). `DocumentNumberFormatter` (DTO) is shared by API and WEB preview. API `api/documentrunning` (GET, GET {type}, PUT {type} replaces all rules, GET {type}/auto for any logged-in user). When a master type is auto for the user's branch, create handlers generate the code with `AutoCode.NextAsync` inside `ExecuteInTransactionAsync`, update handlers keep the old code, and Info pages render `<CodeField IsAuto>` (disabled code box). **New module with a code → add it to `DocumentRunningCatalog`, use `CodeField` + `DocumentRunningService.IsAuto` in the Info page.**
- `Common/DocumentTypes.cs` — Document type codes (PR, PO, GR, QT, IV, RC), reset types, and `DocumentStatus` FLEX codes (`DOCUMENT_STATUS`: DRAFT/APPROVED/CLOSED/CANCELLED, seeded by migration)
- `Upload/Commands/CommandUploadImage` — MediatR command that chains image resize → blob upload; exposed at `api/upload/image`

No MediatR pipeline behaviors are registered (no validation, logging, or transaction behaviors).

**Infrastructure** (`PP-ERP.Infrastructure`) — EF Core 9 with SQL Server. Contains:
- `ApplicationDbContext.cs` — DbContext with `ApplyConfigurationsFromAssembly`
- `Configuration/` — Fluent API entity configs (`IEntityTypeConfiguration<T>`), foreign keys use `DeleteBehavior.Restrict`
- `Repositories/Repositories.cs` — Generic repository implementation (AsNoTracking and SplitQuery enabled by default)
- `Persistence/UnitOfWork.cs` — UoW with lazy-loaded repositories and nested transaction support
- `DependencyInjection.cs` — Registers DbContext (scoped), `IUnitOfWork`, `IBlobStorageService` (Azure SDK), and `IImageProcessingService` (SixLabors.ImageSharp)
- `Options/AzureStorageOptions.cs` — Bound from `"AzureStorage"` config section: `ConnectionString`, `PublicContainer`, `PrivateContainer`, `StorageUrl`, `CdnUrl`, `UseCdn`
- `Services/BlobStorageService.cs` — Uploads to Azure Blob Storage with content-type mapping and cache-control headers
- `Services/ImageProcessingService.cs` — Resizes images to quality levels ("signature"=90, "profile"=85, "general"=80) using Lanczos3 resampling; orientation-aware sizing

**Presentation** — Two startup projects:
- `PP-ERP.API` — REST API with Swagger (Swashbuckle). Controllers follow standard CRUD pattern at `api/{entity}`. Controllers use MediatR `ISender` to dispatch queries/commands.
- `PP-ERP.WEB` — Blazor Server app with Syncfusion components (v26.2.9, Bootstrap 5 theme). The Syncfusion license key is registered in `Program.cs` from config `Syncfusion:LicenseKey` (user-secrets or env `Syncfusion__LicenseKey`); never commit the key. A v26 key is needed for package v26.x. Calls the API via `HttpClient`. Reusable generic components: `ListPage.razor` (grid pages) and `InfoPage.razor` (detail/edit pages).

**DTO** (`PP-ERP.DTO`) — Shared data transfer objects. Convention: `RESULT_{ENTITY}_DTO` for responses, `PARAM_{ENTITY}_DTO` for requests. Organized by entity in subfolders (`Company/Results/`, `Company/Params/`). Also contains `Enums/PageMode.cs` (Create, View, Edit).

## Dependency Flow

```
Domain (no deps)
  ^
Application (Domain, DTO, MediatR)
  ^
Infrastructure (Application, DTO, EF Core SqlServer)
  ^
API (Infrastructure)        WEB (DTO, Syncfusion, Newtonsoft.Json)
```

Note: WEB does **not** reference Infrastructure or Application — it communicates with the API over HTTP.

## DI Registration Pattern

Each layer exposes an `AddX()` extension method called in startup:
- `services.AddApplication()` — registers MediatR handlers from Application assembly
- `services.AddInfrastructure(configuration)` — registers DbContext and UnitOfWork
- `services.AddWebServices()` — registers `RestCommon` and auto-discovers all services inheriting `BaseService` via reflection

## WEB Service Layer

The WEB project has its own service abstraction for API calls:
- `Services/Base/RestCommon.cs` — HTTP client wrapper using `IHttpClientFactory`, JSON via Newtonsoft.Json
- `Services/Base/BaseService.cs` — Abstract base with typed Get/Post/Put/Delete methods; all entity services inherit from this
- Entity services (e.g. `CompanyService`, `BranchService`, `UserService`, `UploadService`) provide strongly-typed API calls
- `UploadService` handles multipart form-data uploads with a 2 MB max file size limit
- API base URL configured in `PP-ERP.WEB/appsettings.json` (`ApiBaseUrl`: `https://localhost:7260`)

## WEB Reusable Components

Located in `PP-ERP.WEB/Components/Layout/`:
- **`ListPage.razor`** — Generic grid component (`TValue` type param). Wraps Syncfusion `SfGrid` with paging (10/50), sorting, filtering. Columns defined via `ChildContent` RenderFragment.
- **`InfoPage.razor`** — Generic detail/edit component. Manages `PageMode` (Create/View/Edit), button states (Save/Edit/Delete/Back), and `IsReadOnly` binding. Uses `ChildContent`, `TabContent`, `StatusContent` RenderFragments.
- **`InfoSection.razor`** — Collapsible section wrapper for grouping form fields.

## WEB Theme (shared design template)

- All colors, spacing and component styles live in `PP-ERP.WEB/wwwroot/css/theme.css` as CSS variables (`--pp-navy`, `--pp-primary`, `--pp-teal`, `--pp-bg`, ...). It loads after Bootstrap and Syncfusion and restyles both, so pages should **not** hardcode hex colors or add page-level `<style>` blocks; use the classes below or add a variable.
- Shell: `MainLayout` = `.pp-app` (sidebar with icon rail + topbar + `.pp-content`). The toggle button collapses the sidebar to the rail on desktop and slides it in on mobile (`wwwroot/js/pp-erp.js` → `ppErp.isMobile`, breakpoint 992px).
- Menu groups start closed; only the group holding the current page opens.
- Menu is data-driven: **new module → add an item to the `Menu` list in `NavMenu.razor`** (title, href, inner SVG of a 24x24 stroke icon, optional children).
- Building blocks: `.pp-page-header` / `.pp-page-title` / `.pp-breadcrumb`, `.pp-card` (+ `-header`, `-title`, `-toolbar`, `-body`), `StatCard` (Variant `navy|blue|teal|light`), `StatusBadge` (document status FLEX code → colored pill), `.pp-badge-*`. `ListPage` and `InfoPage` already render the page header.
- **List pages**: pass columns via `<Columns>` (not `<GridColumns>`) plus `ViewUrl` / `EditUrl` (`Func<TValue,string>`) and `OnDelete` (`EventCallback<TValue>`); `ListPage` then adds the "⋯" row menu and double-click → view. It also renders the "New {Title}" button, search box (grid search), print and filter-bar toggle. Render the name column as `<a class="pp-link" href="/{entity}/{id}">` and flags as `.pp-badge-*`.
- **Info pages** are full pages (never popups). Wrap each field as `<div class="col-..."><div class="pp-field"><label class="form-label">..</label><SfTextBox .../></div></div>` (boxed field, label inside). `InfoPage` shows a teal strip (`InfoLabel` / `InfoValue`, status, mode) Actions (Edit / Confirm / Close) live only in the page header, one place.
- **Feedback (`Services/Ui/`)**: inject `ToastService` (`Success` / `Error`) for results, `ConfirmService` (`ConfirmAsync`, `ConfirmDeleteAsync`) for confirmations (both rendered once in `MainLayout`), and `ApiError.DescribeAsync(response)` to turn a failed API call into a readable message (400/409 show the API's text). Info pages: validate with `FormErrors` (`Require`, `Css(key)` on `.pp-field`, `<FieldError Errors Key>` below it), pass `OnSaveAsync` (returns `bool`) and `TrackModel="@Model"` so leaving with unsaved changes asks first. `ListPage` asks before delete (`ItemName` names the row) and shows empty/search-empty states and skeleton loading.
- `app.css` holds only the InfoPage/InfoSection/logo-upload styles, written against the theme variables.
- **UI language is Thai only** (menus, titles, buttons, labels, column headers, toasts, API validation/conflict messages). Glossary: Vendor=ผู้ขาย, Customer=ลูกค้า, Product=สินค้า, UOM=หน่วยนับ, Payment Term=เงื่อนไขการชำระเงิน, Role=บทบาท, Master Data=ข้อมูลหลัก. Syncfusion texts come from `Services/Ui/SyncfusionThaiLocalizer` (add keys there); the app culture stays default, so only display dates use `th-TH` explicitly.
- **Company/branch context**: the topbar `WorkContextPicker` sets `Services/Auth/WorkContext` (default = login company/branch, kept in session storage). `RestCommon` sends it as `X-Company-Id` / `X-Branch-Id` headers; API reads them via `ICurrentUserService.COMPANY_ID` / `BRANCH_ID` (falls back to the JWT `company_id` / `branch_id` claims). Use these for documents and `IDocumentNumberService`, never a hardcoded id. Switching re-mounts the page (`@key` on `WorkContext.Version`), so pages reload their data; it asks first on `/create` and `/edit` pages.

## WEB Page Routing Convention

Entity pages use these route patterns in `Components/Pages/{Entity}/`:
- List: `/{entity}` (e.g. `/company`)
- Create: `/{entity}/create`
- View: `/{entity}/{Id}`
- Edit: `/{entity}/{Id}/edit`

## REST API Wrapper DTOs

All API communication uses wrapper types from `PP-ERP.DTO/BaseDTO/`:
- `PARAM_REST_REQUEST` — Wraps request payloads; includes `ACCESS_TOKEN` and `AUTO_SERIALIZE_OBJECT_REQUEST_BODY`
- `RESULT_REST_RESPONSE<T>` — Wraps API responses with `IS_SUCCESS`, `STATUS_CODE`, `RESULT_CONTENT`, `DATA`
- `BASE_AZURE_BLOB` — File upload response: `FILE_NAME`, `FILE_URL`, `IS_SUCCESS`

## Role & Permission

- Entities: `ROLE` (with `IS_SYSTEM_ADMIN` = all permissions; seeded `ADMIN` role id 1), `ROLE_PERMISSION` (`ROLE_ID` + `PERMISSION_CODE`), `USER_ROLE` (`USER_ID` + `ROLE_ID`). Link rows are soft-deleted/reactivated on sync, never re-inserted (unique indexes).
- Permission codes are `{MODULE}.{ACTION}` (e.g. `PO.APPROVE`). The catalog lives in `PP-ERP.DTO/Permission/` (`PermissionModules`, `PermissionActions`, `PermissionCatalog`) and is shared by API and WEB. **New module → add it to `PermissionModules` and `PermissionCatalog.Modules`.**
- API check: decorate actions with `[RequirePermission(PermissionModules.X, PermissionActions.Y)]` (`PP-ERP.API/Authorization/`). It reads USER_ID from the JWT `sub` claim (falls back to `ClaimTypes.NameIdentifier` / `USER_ID`), returns 401/403. Enforcement is off until `Permission:Enforce` is `true` in API appsettings.
- `QueryGetUserPermission` returns a user's effective permissions (`RESULT_USER_PERMISSION_DTO.Has(...)`); exposed at `GET api/permission/user/{id}` and `GET api/permission/me`. `GET api/permission` returns the catalog.
- WEB: `/role` list and `RoleInfo` page with a permission matrix and user assignment (`RoleService`).

## Authentication

- `POST api/auth/login` (`AuthController`, `[AllowAnonymous]`) → `CommandLogin` → returns `RESULT_LOGIN_DTO` with a JWT (`ACCESS_TOKEN`, `EXPIRES_AT`). Claims: `sub` = USER_ID, `unique_name` = USERNAME, optional `company_id`/`branch_id`.
- All other API endpoints require a valid JWT via a global `AuthorizeFilter` in `PP-ERP.API/Program.cs`. JWT settings come from the `Jwt` config section (`Issuer`, `Audience`, `Key` ≥ 32 chars, `ExpireMinutes`); the dev key lives in `appsettings.Development.json`, set `Jwt__Key` for other environments.
- Passwords are hashed with PBKDF2 through `IPasswordHasher` (Application) → `PasswordHasher` (Infrastructure, wraps ASP.NET Identity `PasswordHasher<T>`). Legacy plain-text passwords still verify once and are re-hashed on login.
- `ICurrentUserService` (Application, implemented in API from `HttpContext`) supplies `USER_ID` for `CREATED_BY_ID` / `LAST_UPDATE_ID`. Never hardcode audit user ids.
- `SYS_USER.USERNAME` has a unique index filtered on `IS_DELETE = 0`; user handlers throw `ConflictException` (→ 409) / `ValidationException` (→ 400) from `Application/Exceptions`.
- WEB: `Services/Auth/AuthSession` keeps the token in `ProtectedSessionStorage`; `RestCommon` attaches it as a Bearer header and signs out on 401. `MainLayout` redirects to `/login` (`Components/Pages/Auth/Login.razor`, uses `EmptyLayout`) when there is no valid session.

## Soft Delete Pattern

All entities use soft deletion — never physically delete rows:
- Delete handlers set `IS_DELETE = true` and `IS_ACTIVE = false` (exception: `STOCK_COST_ALLOCATION`, derived FIFO data rebuilt on every recalculation)
- All queries filter with `x => x.IS_ACTIVE && !x.IS_DELETE`

## Database

- Local check without Windows SQL Express: `sudo dockerd &`, then `docker run -d --name mssql --network host -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=... mcr.microsoft.com/mssql/server:2022-latest` and set `ConnectionStrings__DefaultConnection` to `Server=localhost,1433;...;User Id=sa;TrustServerCertificate=True`. Use `sqlcmd -I` (QUOTED_IDENTIFIER on) for inserts into tables with filtered indexes. The API serializes JSON in camelCase-ish keys (`purchasE_ORDER_NO`); WEB reads them case-insensitively.

- SQL Server (`localhost\SQLEXPRESS`), database: `PP_ERP`
- Connection string in `PP-ERP.API/appsettings.json` (Windows auth / Trusted_Connection)
- Migrations in `PP-ERP.Infrastructure/Migrations/`

## Adding a New Entity (end-to-end)

1. Entity class in `PP-ERP.Domain/Entities/` (UPPERCASE naming, include audit fields)
2. DTOs in `PP-ERP.DTO/{Entity}/Results/` and `Params/` (use `[SetsRequiredMembers]` on PARAM constructors)
3. EF config in `PP-ERP.Infrastructure/Configuration/` (`IEntityTypeConfiguration<T>`, `DeleteBehavior.Restrict` for FKs)
4. DbSet in `ApplicationDbContext`
5. Repository property in `IUnitOfWork` and `UnitOfWork` (lazy-loaded pattern: `_field ??= new Repositories<T>(_context)`)
6. MediatR queries/commands in `PP-ERP.Application/Organization/{Entity}/`
7. API controller in `PP-ERP.API/Controllers/` (inject `IMediator`, standard CRUD at `api/{entity}`)
8. WEB service in `PP-ERP.WEB/Services/{Entity}/` (inheriting `BaseService` — auto-registered by reflection)
9. Blazor pages in `PP-ERP.WEB/Components/Pages/{Entity}/` (use `ListPage` and `InfoPage` generic components)
10. Add EF migration

## MediatR Handler Naming Convention

- Queries: `QueryGetAll{Entity}`, `QueryGet{Entity}ById` — returns `IEnumerable<RESULT_DTO>` or single `RESULT_DTO`
- Commands: `CommandCreate{Entity}`, `CommandUpdate{Entity}`, `CommandDelete{Entity}`
- Each handler lives in its own folder: `Organization/{Entity}/Queries/{Operation}/` or `Commands/{Operation}/`
