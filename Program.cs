using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RentEasy.Data;

namespace RentEasy
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("RentEasyConnection")
                ?? throw new InvalidOperationException("Connection string 'RentEasyConnection' not found.");

            builder.Services.AddDbContext<DataContext>(options =>
                options.UseSqlServer(connectionString));

            // Configure ASP.NET Core Identity with roles and EF Core store.
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;

                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<DataContext>()
            .AddDefaultTokenProviders();

            // Recheck the user security stamp on each request after role changes.
            builder.Services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = TimeSpan.Zero);

            // Configure cookie authentication routes.
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });

            // Require authentication by default for all pages except those marked [AllowAnonymous].
            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Initialize Identity roles and the demonstration administrator.
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                string[] roles = { IdentitySeed.AdminRole, IdentitySeed.LandlordRole, IdentitySeed.TenantRole };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        var result = await roleManager.CreateAsync(new IdentityRole(role));
                        if (!result.Succeeded)
                            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                }

                var adminEmail = app.Configuration["SeedAdmin:Email"];
                var adminPassword = app.Configuration["SeedAdmin:Password"];
                if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                {
                    logger.LogWarning("Set SeedAdmin:Email and SeedAdmin:Password using User Secrets.");
                }
                else
                {
                    var admin = await userManager.FindByEmailAsync(adminEmail);
                    if (admin == null)
                    {
                        admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                        var result = await userManager.CreateAsync(admin, adminPassword);
                        if (!result.Succeeded)
                            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                    if (!await userManager.IsInRoleAsync(admin, IdentitySeed.AdminRole))
                    {
                        var result = await userManager.AddToRoleAsync(admin, IdentitySeed.AdminRole);
                        if (!result.Succeeded)
                            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            await app.RunAsync();
        }
    }
}

