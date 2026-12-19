using Microsoft.AspNetCore.Identity;

namespace RentEasy.Data;

public static class IdentitySeed
{
    public const string AdminRole = "Admin";
    public const string LandlordRole = "Landlord";
    public const string TenantRole = "Tenant";

    private static readonly string[] Roles =
    [
        AdminRole,
        LandlordRole,
        TenantRole
    ];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;

        var logger = serviceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("RentEasy.IdentitySeed");

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1. Ensure all required roles exist.
        foreach (var roleName in Roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                    logger.LogError("Failed to create role '{RoleName}': {Errors}", roleName, errors);
                                    throw new InvalidOperationException($"Failed to create role '{roleName}': {errors}");
                }
            }
        }

        // 2. Read demo Admin credentials from User Secrets / configuration (never hardcode passwords).
        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            logger.LogWarning(
                "SeedAdmin:Email or SeedAdmin:Password is not configured. " +
                "Set them using 'dotnet user-secrets set' to seed the demo Admin account.");
            return;
        }

        // 3. Create the demo Admin user if it does not exist.
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(adminUser, adminPassword);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
                logger.LogError("Failed to create demo Admin user '{Email}': {Errors}", adminEmail, errors);
                return;
            }
        }

        // 4. Assign the Admin role to the demo Admin account.
        if (!await userManager.IsInRoleAsync(adminUser, AdminRole))
        {
            var addToRoleResult = await userManager.AddToRoleAsync(adminUser, AdminRole);
            if (!addToRoleResult.Succeeded)
            {
                var errors = string.Join("; ", addToRoleResult.Errors.Select(e => e.Description));
                logger.LogError("Failed to assign '{Role}' role to '{Email}': {Errors}", AdminRole, adminEmail, errors);
            }
        }
    }
}
