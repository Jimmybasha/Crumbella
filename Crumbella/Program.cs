using Crumbella.Data.Seeding;
using Crumbella.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
namespace Crumbella
{
    public class Program
    {
        public static async Task Main(string[] args)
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
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            
            //Seed Database
           await AppDbInitializer.InitializeAsync(
                app.Services,
                app.Configuration
            );

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Cookies}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
