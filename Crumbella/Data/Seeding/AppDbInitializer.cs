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

                //Roles
                var roleManager = serviceScope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                if (!await roleManager.RoleExistsAsync(UserRoles.Admin))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
                if (!await roleManager.RoleExistsAsync(UserRoles.User))
                    await roleManager.CreateAsync(new IdentityRole(UserRoles.User));

                //Users
                var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                string adminUserEmail = "janna-admin@crumbella-eg.com";

                var adminUser = await userManager.FindByEmailAsync(adminUserEmail);
                if (adminUser == null)
                {
                    var newAdminUser = new ApplicationUser()
                    {
                        FullName = "Admin User",
                        UserName = "admin-user",
                        Email = adminUserEmail,
                        EmailConfirmed = true,
                        Address = "Admin Headquarters" // Add this line

                    };
                    await userManager.CreateAsync(newAdminUser, "Jimmybasha2003$");
                    await userManager.AddToRoleAsync(newAdminUser, UserRoles.Admin);
                }


                string appUserEmail = "user@crumbella-eg.com";

                var appUser = await userManager.FindByEmailAsync(appUserEmail);
                if (appUser == null)
                {
                    var newAppUser = new ApplicationUser()
                    {
                        FullName = "Application User",
                        UserName = "app-user",
                        Email = appUserEmail,
                        EmailConfirmed = true,
                        Address = "Customer City" // Add this line

                    };
                    await userManager.CreateAsync(newAppUser, "Crumbs@1234");
                    await userManager.AddToRoleAsync(newAppUser, UserRoles.User);
                }
            }
        }
    } 
}
