using QDR_Server.Services.CRUD;

namespace QDR_Server.Configuration
{
    public static class ServiceInjection
    {
        public static IServiceCollection AddCRUD(this IServiceCollection services) 
        {
            services.AddScoped<UserService>();
            services.AddScoped<EventService>();
            services.AddScoped<OrganizationService>();

            return services;
        }
    }
}
