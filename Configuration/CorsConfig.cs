namespace QDR_Server.Configuration
{
    public static class CorsConfig
    {
        public static IServiceCollection AddAppCors(this IServiceCollection services, IConfiguration configuration)
        {
            var appUrl = configuration.GetConnectionString("AppUrl") ?? "http://localhost:3000";

            services.AddCors(options =>
                options.AddDefaultPolicy(policy => policy.WithOrigins(appUrl).AllowAnyHeader().AllowAnyMethod().AllowCredentials())
            );

            return services;
        }
    }
}
