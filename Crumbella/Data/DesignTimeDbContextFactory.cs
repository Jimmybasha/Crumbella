using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Crumbella.Data
{
    /// <summary>
    /// Used only by the EF Core command line tools (dotnet ef).
    /// It keeps design-time commands from starting the web host, which would
    /// otherwise try to reach the real database while generating migrations.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql(
                "Host=localhost;Database=crumbella;Username=postgres;Password=postgres"
            );
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
