# Student 3 Handoff — Authentication, Authorization & Role Management

## 1. Roles Agreed & Implemented
| Role Name | Description |
|---|---|
| `Admin` | Full access + Role Management (`/RoleManagement`) |
| `Landlord` | Additional role with write permissions (Create/Edit/Delete) |
| `Tenant` | Default read-only role assigned automatically on Register (Index/Details) |

> **Demo Admin Account (for User Secrets & Word doc — test data only):**
> - Email: `admin@renteasy.local`
> - Password: `Admin@123` *(do NOT commit real passwords to GitHub; configure via User Secrets below)*

## 2. User Secrets Setup (for Student 1 & Presentation Machine)
Run these commands inside the folder that contains `RentEasy.csproj`:

```bash
dotnet user-secrets init
dotnet user-secrets set "SeedAdmin:Email" "admin@renteasy.local"
dotnet user-secrets set "SeedAdmin:Password" "Admin@123"
```

Verify with:
```bash
dotnet user-secrets list
```

## 3. Existing Migration Note
`Migrations/20261218195840_InitialCreate.cs` already includes all ASP.NET Core Identity tables (`AspNetRoles`, `AspNetUsers`, `AspNetUserRoles`, etc.). **No new migration is needed** for Student 3's changes.

## 4. Required Additions Once Controllers & Layout Exist (Coordinate with Student 4)

### A. `HomeController.cs` (Make Home public)
Add `[AllowAnonymous]` above the `HomeController` class (or on `Index` and `Privacy`):
```csharp
using Microsoft.AspNetCore.Authorization;

[AllowAnonymous]
public class HomeController : Controller
```

### B. `PropertiesController.cs` (Protect GET & POST actions)
All actions already require authentication via `FallbackPolicy` in `Program.cs`. Add role checks for write actions:
```csharp
using Microsoft.AspNetCore.Authorization;
using RentEasy.Data;

// Index and Details: accessible to Tenant, Landlord, and Admin
[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole},{IdentitySeed.TenantRole}")]
public async Task<IActionResult> Index() { ... }

[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole},{IdentitySeed.TenantRole}")]
public async Task<IActionResult> Details(int? id) { ... }

// Create, Edit, Delete (BOTH GET and POST): Admin and Landlord only
[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole}")]
public IActionResult Create() { ... }

[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole}")]
public async Task<IActionResult> Create(...) { ... }

[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole}")]
public async Task<IActionResult> Edit(int? id) { ... }

[HttpPost]
[ValidateAntiForgeryToken]
[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole}")]
public async Task<IActionResult> Edit(int id, ...) { ... }

[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole}")]
public async Task<IActionResult> Delete(int? id) { ... }

[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
[Authorize(Roles = $"{IdentitySeed.AdminRole},{IdentitySeed.LandlordRole}")]
public async Task<IActionResult> DeleteConfirmed(int id) { ... }
```

### C. `Views/Shared/_Layout.cshtml`
Add `<partial name="_LoginPartial" />` inside the `<nav>` bar:
```html
<partial name="_LoginPartial" />
```

### D. Hide Create/Edit/Delete buttons in `Views/Properties/` for `Tenant`
```razor
@if (User.IsInRole("Admin") || User.IsInRole("Landlord"))
{
    <a asp-action="Create" class="btn btn-primary">Create New</a>
}
```

## 5. Verification Checklist
1. Logged-out user can open `/`, `/Account/Register`, `/Account/Login`.
2. Logged-out user going directly to `/Properties` or `/RoleManagement` is redirected to `/Account/Login`.
3. Registering a new user automatically assigns the `Tenant` role.
4. `Tenant` can view `/Properties` and `/Properties/Details/{id}`, but gets `/Account/AccessDenied` on `/Properties/Create`, `/Properties/Edit/{id}`, `/Properties/Delete/{id}`, and `/RoleManagement`.
5. `Admin` can open `/RoleManagement`, grant/revoke `Landlord` role, and the user keeps their default `Tenant` role.
6. `Landlord` can access Create/Edit/Delete on `/Properties`, but gets `/Account/AccessDenied` on `/RoleManagement`.
