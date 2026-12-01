using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Zoo.Infrastructure;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ZooContext>
{
    public ZooContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ZooContext>();

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? Environment.GetEnvironmentVariable("ZOODB_CONNECTION_STRING")
            ?? throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection before running EF Core tools.");

        optionsBuilder.UseNpgsql(connectionString);
        return new ZooContext(optionsBuilder.Options);
    }
}

