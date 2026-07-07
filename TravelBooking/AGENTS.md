# TravelBooking — Reference for AI Agents

ASP.NET Core MVC app for tour scheduling and bus seat booking.

- Target: `net10.0`
- Database: PostgreSQL via `Npgsql.EntityFrameworkCore.PostgreSQL`
- ORM: Entity Framework Core + Identity
- UI language: Russian | Domain code: English
- Default route: `Auth/Login`

## Essential Commands

```bash
dotnet build
dotnet run
dotnet ef migrations add <Name>
dotnet ef database update
dotnet restore
```

## Key Paths

| File | Purpose |
|------|---------|
| `Program.cs` | DI, middleware, routes, seeding |
| `TravelBooking.csproj` | packages, target framework |
| `appsettings.json` | connection string |
| `Data/ApplicationDbContext.cs` | EF Core context, all DbSets |
| `Data/Configurations/` | Fluent API mappings |
| `Data/*Seeder.cs` | Identity/data seeders |
| `Identity/` | `ApplicationUser`, `Roles` constants |
| `Models/` | domain entities |
| `Application/Interfaces/` | service contracts |
| `Application/Services/` | business logic |
| `Application/Common/Requests/` | request DTOs |
| `Application/Common/Results/` | result DTOs |
| `Application/ViewModels/` | public view models |
| `Controllers/` | MVC + API controllers |
| `Areas/Admin/Controllers/` | admin area |
| `Areas/ViewModels/` | admin view models (ns: `TravelBooking.Areas.Admin.ViewModels`) |
| `Views/` | Razor views |
| `wwwroot/` | CSS, JS, Bootstrap, jQuery |

## Architecture

No repository or unit-of-work pattern. Services use `ApplicationDbContext` directly.

| Interface | Service | Purpose |
|-----------|---------|---------|
| `ICalendarService` | `CalendarService` | Year calendar views |
| `ITourService` | `TourService` | Tour CRUD + bus management |
| `IBusService` | `BusService` | Seat map generation |
| `IBookingService` | `BookingService` | Seat booking with concurrency |
| `ITouristService` | `TouristService` | Tourist search |

DI registered in `Program.cs` as scoped services.

## Domain Model

All entities inherit `Models/Base/BaseEntity.cs`:

- `Guid Id` — `ValueGeneratedNever()`, set in constructor
- `DateTime CreatedAt` — `DateTime.UtcNow`
- `DateTime? UpdatedAt`
- `bool IsDeleted` — soft delete
- `byte[]? RowVersion` — optimistic concurrency

### Entities

- **Tour** — `Name`, `Date` (DateOnly), `Status` (TourStatus enum), `Comment`, `TourBuses`
- **TourStatus** — `Draft`, `Open`, `Closed`, `Completed`, `Cancelled`
- **BusType** — `Name` (unique), `SeatCount`, `SeatLayoutJson` (jsonb), `Buses`
- **Bus** — `RegistrationNumber` (unique), `GarageNumber`, `IsActive`, `BusTypeId`
- **TourBus** — join `Tour`↔`Bus`; driver/guide names+phones, carrier, notes, `Bookings`
- **Booking** — `TourBusId`, `TouristId`, `SeatNumber`, `CreatedByUserId`; unique index `{TourBusId, SeatNumber}`
- **Tourist** — `FullName`, `Phone`, `Comment`, `OrganizationId`
- **Organization** — `Name` (unique), `Phone`, `Email`, `Comment`, `Tourists`, `Users`

### Identity

- **ApplicationUser** extends `IdentityUser` — `FullName`, `DisplayName => FullName`, `IsActive`, `OrganizationId`
- **Roles.cs** constants: `Administrator`, `Dispatcher`, `Partner`

### Configurations

`Data/Configurations/` — Fluent API via `ApplyConfigurationsFromAssembly`. All use `DeleteBehavior.Restrict` for navigation deletes.

### Seeders

- `DbSeeder` — called from `Program.cs`; creates `Admin` role + `admin@local` user
- `RoleSeeder`, `AdminSeeder` — exist but **not called** from `Program.cs`

## Runtime Setup (`Program.cs`)

- PostgreSQL: `UseNpgsql(GetConnectionString("DefaultConnection"))`
- Identity: `ApplicationUser` + `IdentityRole`, password min 6, no special chars required
- Cookie: login `/Auth/Login`, denied `/Auth/Denied`
- Routes: area `{area:exists}/{controller=Home}/{action=Index}/{id?}`, default `{controller=Auth}/{action=Login}/{id?}`
- Seeder: `DbSeeder.SeedAsync(scope.ServiceProvider)`

## Database

Connection string in `appsettings.json`:
```
Host=localhost;Port=5432;Database=travelbooking;Username=postgres;Password=321654++
```

Default user: `admin@local` / `Admin123!`

## Critical Gotchas

### Role Mismatch (Active Bug)

`DbSeeder` creates role `Admin`. `Roles.cs` defines `Administrator`. Admin area requires `[Authorize(Roles = "Admin")]`. `RoleSeeder`/`AdminSeeder` use `Roles.Administrator` but are not called. **Decision needed**: canonical role name is `Admin` or `Administrator`?

### BookingController User ID

`BookingController` uses `User.Identity?.Name` as `CreatedByUserId`. This is email/username, not the Identity PK. Verify FK integrity before relying on it.

### Missing Admin Views

`Areas/Admin/Views/**/*.cshtml` — no files exist. Admin controllers return views → 404.

### File Name Typos

- `Data/Configurations/TourBustConfiguration.cs` — class is `TourBusConfiguration`
- `Areas/Admin/Controllers/TourController.cs` — class is `ToursController` (plural)

### Unused Package

`Microsoft.EntityFrameworkCore.SqlServer` referenced but app uses PostgreSQL.

### Other Issues

- `LoginViewModel` exists but `AuthController` doesn't use it
- `TouristService.SearchAsync` — `t.Phone!.Contains(query)` on nullable `Phone`
- `CalendarController.Index` — contains `Console.WriteLine` (debug)
- `_TourCard.cshtml` links to `/Tours/Details/{id}` but `ToursController` has no `Details` action

## Routes & Controllers

### Public

| Controller | Route | Auth | Notes |
|------------|-------|------|-------|
| `AuthController` | `/Auth/Login`, `/Auth/Logout`, `/Auth/Denied` | — | `PasswordSignInAsync`; login redirects to `returnUrl` or `Calendar/Index` |
| `CalendarController` | `/Calendar/Index?year=` | `[Authorize]` | year defaults to `DateTime.Now.Year` |
| `BookingController` | `POST /Booking/Book` | `[Authorize]` | JSON `BookSeatRequest` → `BookSeatResult` |
| `BusController` | `/Bus/SeatMap?tourBusId=` | `[Authorize]` | seat map view |
| `ToursController` | `/Tours/Create`, `/Tours/Details/{id}`, `/Tours/Index` | `[Authorize]` | Create requires `Administrator`/`Dispatcher`/`Admin` |
| `HomeController` | `/Home/Index` | `[Authorize]` | — |
| `TouristApiController` | `GET /api/tourists?q=` | `[Authorize]` | up to 20 results |

### Admin Area

| Controller | Route | Notes |
|------------|-------|-------|
| `AdminBaseController` | — | `[Area("Admin")]`, `[Authorize(Roles = "Admin")]` |
| `BusesController` | `/Admin/Buses` | CRUD for `Bus` |
| `BusTypesController` | `/Admin/BusTypes` | CRUD for `BusType` |
| `ToursController` | `/Admin/Tours` | Creates `Tour` + `TourBus` rows; file is `TourController.cs` (singular) |

## DTOs

- **BookSeatRequest** — `TourBusId`, `SeatNumber`, `TouristId`
- **BookPassengerRequest** — `TourBusId`, `SeatNumber`, `FullName`, `Phone`, `OrganizationName`, `Comment` (modal booking form)
- **BookSeatResult** — `Success`, `Error`, `BookingId`; factory: `Ok()` / `Fail()`

## Views

- Layout: `Views/Shared/_Layout.cshtml` — `lang="ru"`, title suffix "Система бронирования туров"
- Calendar: `Views/Calendar/Index.cshtml` — `_PageHeader` + `_MonthCard` partials
- Auth: `Views/Auth/Login.cshtml` — standalone (`Layout = null`)
- Tours: `Views/Tours/Create.cshtml`, `Views/Tours/Details.cshtml`
- Admin views: **missing** — need `Areas/Admin/Views/{Controller}/{Action}.cshtml`

### Shared Partials

`_PageHeader`, `_MonthCard`, `_TourCard`, `_ValidationScriptsPartial`

## Main Workflows

1. **Login** → `/Auth/Login` → `PasswordSignInAsync` → redirect to `Calendar/Index`
2. **Calendar** → `CalendarService.GetCalendarAsync(year)` → 12 month cards
3. **Create Tour** → `ToursController.Create` → `TourService.CreateAsync` → redirect to Details
4. **Add Bus** → `ToursController.AddBus` → `TourService.AddBusAsync` (reuses Bus by registration number)
5. **Seat Map** → `BusService.GetSeatMapAsync` → seats with booking status
6. **Book Seat** → JSON POST to `/Booking/Book` → unique index prevents doubles
7. **Book Passenger** → modal on seat map → `BookingService.BookPassengerAsync` (creates org/tourist/booking)
8. **Edit Tour Bus** → modal on seat map → `BusController.Edit` → `BusService.UpdateTourBusAsync`
9. **Tourist Search** → `/api/tourists?q=` → `TouristService.SearchAsync` → up to 20 results

## Development Conventions

- Controllers thin; delegate to services
- `IsDeleted` filters on all domain queries
- Preserve `{ TourBusId, SeatNumber }` unique index
- Russian UI text, English code
- Admin views in `Areas/Admin/Views/{ControllerName}/`
- Services in `Application/Services/`, contracts in `Application/Interfaces/`
- Seat layout: `BusType.SeatLayoutJson` already maps to PostgreSQL `jsonb`

## NuGet Packages

- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.9
- `Microsoft.EntityFrameworkCore` 10.0.9
- `Microsoft.EntityFrameworkCore.Design` 10.0.9
- `Microsoft.EntityFrameworkCore.Tools` 10.0.9
- `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.2
- `Serilog.AspNetCore` 10.0.0

## References

- `opencode.jsonc` — Context7 MCP config