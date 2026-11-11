using Microsoft.EntityFrameworkCore;
using QDR_Server.Data;

namespace QDR_Server.Configuration
{
    public static class DBInjection
    {
        public static IServiceCollection AddDb(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }
    }
}
