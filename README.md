# WMS — ASP.NET Core Starter (C# + SQL Server)

This is a **working starter skeleton** for the Warehouse Management System described in
`WMS_PRD.docx`. It implements the core flow — Receiving → Storage → Picking → Packing →
Shipping — end to end, so the team has a real base to build on instead of starting blank.

It intentionally keeps the code simple and readable: authentication is plain ASP.NET Core
**cookie authentication** backed by our own `Users` / `Roles` tables (matching the ERD),
instead of the full ASP.NET Core Identity framework. This means every intern can open
`AccountController.cs` and read the entire login flow in one file — no hidden Identity
tables or generated scaffolding to untangle.

> ⚠️ This project has **not been compiled/run** in the environment that generated it (no
> internet access to restore NuGet packages here). Read through the code, then build it
> on a machine with the .NET SDK — see Setup below. Treat it as a strong, reviewed starting
> point, not a guaranteed zero-bug build; that's what Phase 8 (Testing) is for.

## Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB, Express, or full SQL Server)
- EF Core CLI tools: `dotnet tool install --global dotnet-ef` (skip if already installed)

## Setup
```bash
cd WMS
dotnet restore
```
1. Update `appsettings.json` → `ConnectionStrings:DefaultConnection` if you're not using LocalDB.
2. Create the database via EF Core migrations (recommended — this also seeds the app):
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   This creates all 16 tables (same schema as `WMS_Database_Schema.sql` in the repo root)
   and seeds the 3 roles + a default Admin account.
3. `dotnet run`
4. Log in:
   - Username: `admin`
   - Password: `Admin@123`
   - **Change or replace this account before using real data.**

> Alternative: if you'd rather run `WMS_Database_Schema.sql` directly in SQL Server
> Management Studio instead of EF migrations, do that first, then skip `dotnet ef database
> update` — but you'll need to add your own admin user afterward (the script doesn't insert
> one, since it needs a real ASP.NET Core `PasswordHasher` hash, not plain text).

## What's implemented
| Module | Status |
|---|---|
| Login / Logout (role claims: Admin, Supervisor, Warehouse Staff) | ✅ |
| Dashboard (KPI cards) | ✅ (Chart.js chart is a placeholder — see comment in the view) |
| Inventory — list/search/filter, Add/Edit stock item | ✅ |
| Receiving — create PO, confirm receiving per line item | ✅ |
| Sales Orders — create order (auto-creates a Picking Task) | ✅ |
| Picking / Packing — pick list, mark picked, mark Packed | ✅ |
| Shipping — assign carrier + tracking #, mark Shipped | ✅ |
| Reports — Stock Levels + CSV export | ✅ |
| User Management (Admin-only) — create user, activate/deactivate | ✅ |

Every stock-affecting action goes through `Services/InventoryService.cs` — **read that file
first**, it's the heart of the system and the one place that writes to `InventoryTransactions`.

## What's intentionally left for the team to build (per the PRD Build Order)
- Master data CRUD screens for Suppliers, Customers, Warehouses, Locations, Categories
  (follow the same pattern as `UsersController` / `InventoryController`)
- Chart.js wiring on Dashboard and Reports (placeholders are marked in the views)
- Dynamic "add row" JS for the Purchase Order / Sales Order line-item forms (currently a
  fixed 5 blank rows — functional, just not fancy)
- Client-side validation script partial + general UI polish
- Anything you change that deviates from `WMS_PRD.docx` — remember Phase 6's rule: log it
  as a **targeted revision** to the PRD, not a full rewrite

## Project structure
```
Data/            EF Core DbContext + database seeding
Models/          Entity classes — one per ERD table
Models/ViewModels/  Form/display models used by the views
Services/        InventoryService — the single place that logs stock movements
Controllers/     One per module, matching the PRD's Feature Specifications section
Views/           Razor views, Bootstrap 5, grouped by controller
wwwroot/         Static CSS
```
