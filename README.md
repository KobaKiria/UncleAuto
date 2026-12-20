# PNA Auto — car & motorcycle dealership website

Website for **PNA Auto LLC**, a used-car dealership in New Jersey that ships vehicles across the USA and to Georgia.
Visitors browse and filter the inventory; the owner manages listings, photos and sales from an admin panel.

**Live site:** [pna777.com](https://pna777.com)

![Home page](docs/screenshots/home.jpg)

## Features

**For visitors**
- Inventory of cars and motorcycles with a photo slider on every card
- Search filters: car / motorcycle, make, model, year and price range, fuel, transmission, engine size, VIN; sorting and pagination
- Vehicle page with photo gallery (lightbox), specifications, feature list and one-tap call / email buttons
- About and Contact pages
- Responsive layout for phones, tablets and desktops

**For the admin**
- Cookie-based login; every admin action is protected with `[Authorize]`
- One shared form for adding and editing vehicles:
  - drag-and-drop photo upload with previews
  - choose any photo as the cover; remove or add photos while editing
  - make / model dropdowns loaded from the database
  - feature toggles, sold switch, inline validation
- Manage makes and models, mark vehicles as sold / for sale (with a sold-vehicles archive), delete listings

| Vehicle page | Admin: add a vehicle |
|---|---|
| ![Vehicle details](docs/screenshots/vehicle-details.jpg) | ![Add vehicle](docs/screenshots/add-vehicle.jpg) |

## Tech stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core MVC on **.NET 10 (LTS)**, C# |
| Data access | **Dapper** + Microsoft.Data.SqlClient, SQL Server **stored procedures** |
| Auth | ASP.NET Core cookie authentication, claims |
| Frontend | Razor views, **Bootstrap 5.3**, Bootstrap Icons, jQuery, Lightbox2 |
| Hosting | IIS (SmarterASP.NET / site4now) |

The project started as an ASP.NET MVC 5 (.NET Framework 4.x) application and was migrated to ASP.NET Core 10:
`Global.asax`/`Web.config` were replaced by `Program.cs` and `appsettings.json`, static files moved to `wwwroot`,
dependencies are injected through the built-in DI container, and file uploads use `IFormFile`.

## Project structure

```
UncleAuto/
├── Controllers/      Home (inventory, filters), Vehicle (details), Admin (login, add/edit, makes & models)
├── Repository/       VehicleRepository, AdminRepository — Dapper calls to stored procedures
├── Models/           Vehicle, feature groups, paging and view models
├── Views/            Razor views; Admin/_VehicleForm.cshtml is shared by the add and edit pages
├── wwwroot/          CSS, JavaScript (Scripts/vehicle-form.js), vehicle photos
└── Program.cs        Services, authentication and the request pipeline
```

## Running locally

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and SQL Server (Express or Developer edition).

1. Create a database named `UncleAuto` with its tables and stored procedures.
   *(A schema script is not included in the repository yet.)*
2. Check the connection string in `UncleAuto/appsettings.json`. The default uses Windows authentication on `localhost`:
   ```json
   "DefaultConnection": "Server=localhost;Database=UncleAuto;Trusted_Connection=True;TrustServerCertificate=True;"
   ```
3. Run the site:
   ```bash
   cd UncleAuto
   dotnet run
   ```
   Then open https://localhost:7180. The admin panel is at `/Admin/Login`.

**Configuration:** production connection strings are never committed. Put them in `appsettings.Production.json`
(ignored by git) on the server, or in [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) during development.

## Author

Built and maintained by **Koba Kiria** — .NET developer.
[GitHub](https://github.com/KobaKiria) · [LinkedIn](https://www.linkedin.com/in/koba-kiria-0478961a3/)
