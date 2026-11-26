using Crumbella.Data.Seeding;
using Crumbella.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Crumbella
{
    public class Program
    {
        public static void Main(string[] args)
        {


            var builder = WebApplication.CreateBuilder(args);


            //Register The Dependy Injection using the Services Class
            builder.Services.RegisterProjectServices();

            //DbContext Configuration
            builder.Services.AddDbContext<Data.AppDbContext>(
                options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnectionString")
                    )
                );

Console.WriteLine("========== DATABASE DIAGNOSTICS ==========");
Console.WriteLine($"Connection string exists: {!string.IsNullOrWhiteSpace(connectionString)}");

if (!string.IsNullOrWhiteSpace(connectionString))
{
    var parsed = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connectionString);

    Console.WriteLine($"SQL Server: {parsed.DataSource}");
    Console.WriteLine($"Database: {parsed.InitialCatalog}");
    Console.WriteLine($"Username: {parsed.UserID}");
    Console.WriteLine($"Encrypt: {parsed.Encrypt}");
}
Console.WriteLine("===========================================");
            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession(); // Add this BEFORE builder.Build()

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();


            app.UseSession(); // Add this BEFORE app.UseRouting(), etc.
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRouting();

            app.UseAuthorization();
            
            //Seed Database
            AppDbInitializer.Seed(app);
            AppDbInitializer.SeedUsersAndRolesAsync(app).Wait();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Cookies}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
