# RentEasy

ASP.NET Core MVC project for Phase 2. The project includes Identity roles, EF Core models and migrations, and CRUD pages for Property, Tenant, RentalRequest and PropertyDetails.

## Run locally

1. Install .NET 9, SQL Server LocalDB, and Visual Studio 2022.
2. Open `RentEasy.sln`, restore packages, and check the `RentEasyConnection` connection string in `appsettings.json`.
3. Configure `SeedAdmin:Email` and `SeedAdmin:Password` with `dotnet user-secrets` using dedicated demonstration credentials. Do not commit real passwords.
4. Apply the existing EF Core migration to SQL Server, then run the application.

Roles: Admin manages roles; Landlord can make changes; Tenant has read-only access. A role change invalidates existing sessions, so the affected user signs in again.

The Phase 2 migration and CRUD and authorization scenarios were tested on a separate SQL Server LocalDB database. Review the Word form and submission checklist before submission.
