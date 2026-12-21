using Crumbella.Data.Static;
using Crumbella.Models;
using Microsoft.AspNetCore.Identity;

namespace Crumbella.Data.Seeding
{
    public class AppDbInitializer
    {

        public static void Seed(IApplicationBuilder applicationBuilder)
        {
           
            using (var serviceScope = applicationBuilder.ApplicationServices
                .GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<AppDbContext>();
                if (context == null) return;
                // Check if the database exists and create it if it doesn't
                context.Database.EnsureCreated();
                // Seed data if necessary
                if (!context.Cookies.Any())
                {
                    context.Cookies.AddRange(
                            new Cookie
                            {
                                Name = "The Og",
                                Price = 60,
                                Quantity = 100,
                                Description = "The original classic — soft, chewy, and loaded with gooey chocolate chips. The OG is where cookie dreams begin.",
                                ImageURL = "/images/cookie-pic.jpg"
                            },
                        new Cookie
                        {
                            Name = "Naughtella",
                            Price = 90,
                            Quantity = 80,
                            Description = "Indulgence redefined. Stuffed with creamy Nutella and topped with a touch of sea salt — dangerously delicious.",
                            ImageURL = "/images/cookie-pic.jpg"
                        },
                        new Cookie
                        {
                            Name = "Kinderella",
                            Price = 80,
                            Quantity = 50,
                            Description = "A fairytale treat made with rich hazelnut cream and a crisp outer shell — one bite and you’re hooked forever.",
                            ImageURL = "/images/cookie-pic.jpg"
                        }
                    );
                    context.SaveChanges();
                }
            }

        }

        public static async Task SeedUsersAndRolesAsync(IApplicationBuilder applicationBuilder)
        {
            using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
            {
                var services = serviceScope.ServiceProvider;

                //Roles
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                if (!await roleManager.RoleExistsAsync(UserRoles.Admin))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
                if (!await roleManager.RoleExistsAsync(UserRoles.User))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.User));

                //Users
                //The passwords are never stored in the source. They are read from
                //configuration, which on the host means the environment variables
                //Seed__AdminPassword and Seed__UserPassword. When a password is not
                //configured the account is simply not created, so a clone without
                //secrets still runs.
                await SeedUserAsync(
                    services,
                    email: "janna-admin@crumbella-eg.com",
                    passwordSetting: "Seed:AdminPassword",
                    fullName: "Admin User",
                    userName: "admin-user",
                    address: "Admin Headquarters",
                    role: UserRoles.Admin
                );

                await SeedUserAsync(
                    services,
                    email: "user@crumbella-eg.com",
                    passwordSetting: "Seed:UserPassword",
                    fullName: "Application User",
                    userName: "app-user",
                    address: "Customer City",
                    role: UserRoles.User
                );
            }
        }

        private static async Task SeedUserAsync(
            IServiceProvider services,
            string email,
            string passwordSetting,
            string fullName,
            string userName,
            string address,
            string role
        )
        {
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = services.GetRequiredService<IConfiguration>();
            var logger = services.GetRequiredService<ILogger<AppDbInitializer>>();

            var existingUser = await userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return;

            var password = configuration[passwordSetting];
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning(
                    "Seed user {Email} was not created because {Setting} is not configured.",
                    email,
                    passwordSetting
                );
                return;
            }

            var newUser = new ApplicationUser()
            {
                FullName = fullName,
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                Address = address
            };

            var result = await userManager.CreateAsync(newUser, password);
            if (!result.Succeeded)
            {
                logger.LogError(
                    "Seed user {Email} could not be created: {Errors}",
                    email,
                    string.Join("; ", result.Errors.Select(error => error.Description))
                );
                return;
            }

            await userManager.AddToRoleAsync(newUser, role);
        }
    } 
}
