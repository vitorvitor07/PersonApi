using Microsoft.EntityFrameworkCore;
using PersonApi.Model.Context;

namespace PersonApi.Configurations
{
    public static class DataBaseConfig
    {
        public static IServiceCollection AddDatabaseConfig(this IServiceCollection services, IConfiguration configuration) {
            var connectionString = configuration["MSSQLConnection:MSSQLConnectionString"];
            if (string.IsNullOrEmpty(connectionString)) throw new ArgumentException("MSSQLConnectionString is Required");
            services.AddDbContext<MSSQLContext>(options => options.UseSqlServer(connectionString));
            return services;
        }
    }
}
