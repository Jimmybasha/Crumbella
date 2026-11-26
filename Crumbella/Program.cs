using Crumbella.Data.Seeding;
using Crumbella.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Net.Sockets;
namespace Crumbella
{
    public class Program
    {
        private static async Task TestSqlTcpConnection()
{
    const string host = "db82908.public.databaseasp.net";
    const int port = 1433;

    Console.WriteLine("========== SQL TCP TEST ==========");

    try
    {
        using var client = new TcpClient();

        var connectTask = client.ConnectAsync(host, port);
        var timeoutTask = Task.Delay(TimeSpan.FromSeconds(8));

        var completedTask = await Task.WhenAny(connectTask, timeoutTask);

        if (completedTask != connectTask)
        {
            Console.WriteLine("SQL TCP TEST: TIMEOUT after 8 seconds");
            return;
        }

        await connectTask;

        Console.WriteLine("SQL TCP TEST: SUCCESS");
        Console.WriteLine($"Connected to: {client.Client.RemoteEndPoint}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"SQL TCP TEST: FAILED");
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    }

    Console.WriteLine("==================================");
}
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



            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseSession();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRouting();

            await TestSQlTcpConnection().Wait(); // Wait for the async method to complete before proceeding

            // Seed Database
            AppDbInitializer.Seed(app);
            AppDbInitializer.SeedUsersAndRolesAsync(app).Wait();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Cookies}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
