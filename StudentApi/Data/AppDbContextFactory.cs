using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudentApi.Data
{
    // This factory is used ONLY at design-time (dotnet ef commands).
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Use a safe local connection string for design-time
            // Replace with your actual DB provider and connection string
            optionsBuilder.UseNpgsql("Host=localhost;Database=StudentDb;Username=postgres;Password=yourpassword");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
