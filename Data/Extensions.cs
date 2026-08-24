using Microsoft.EntityFrameworkCore;
namespace Laboratory_4.Data;

public static class Extensions
{
    public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PizzeriaDb");

        services.AddDbContext<DbPizzeria>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(10, 4, 32))));
    }
}
