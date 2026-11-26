
using Crumbella.Data.Seeding;
using Crumbella.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Crumbella
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register Dependency Injection
            builder.Services.RegisterProjectServices();

            // DbContext Configuration
            builder.Services.AddDbContext<Data.AppDbContext>(
                options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString("DefaultConnectionString")
                    )
            );

            // Services
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();

            var app = builder.Build();

            // Configure HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();

            // Seed Database
            AppDbInitializer.Seed(app);
            await AppDbInitializer.SeedUsersAndRolesAsync(app);

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Cookies}/{action=Index}/{id?}"
            );

            app.Run();
        }
    }
}
