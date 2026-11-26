
using Crumbella.Data;
using Crumbella.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Crumbella.Data.Seeding
{
    public static class AppDbInitializer
    {
        public static async Task InitializeAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            // Apply existing EF Core migrations.
            await context.Database.MigrateAsync();

            // Seed cookies only if the table is empty.
            if (!await context.Cookies.AnyAsync())
            {
                context.Cookies.AddRange(
                    new Cookie
                    {
                        Name = "The Og"
                    },
                    new Cookie
                    {
                        Name = "Naughtella"
                    },
                    new Cookie
                    {
                        Name = "Kinderella"
                    }
                );

                await context.SaveChangesAsync();
            }

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            // Create roles if they don't exist.
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create admin from environment variables.
            var adminEmail = configuration["CRUMBELLA_ADMIN_EMAIL"];
            var adminUsername = configuration["CRUMBELLA_ADMIN_USERNAME"];
            var adminPassword = configuration["CRUMBELLA_ADMIN_PASSWORD"];

            if (string.IsNullOrWhiteSpace(adminEmail) ||
                string.IsNullOrWhiteSpace(adminUsername) ||
                string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin environment variables are missing.");
            }

            var admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminUsername,
                    Email = adminEmail,
                    FullName = "Admin User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
