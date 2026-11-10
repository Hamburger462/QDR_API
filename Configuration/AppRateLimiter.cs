using System.Threading.RateLimiting;

namespace QDR_Server.Configuration
{
    public static class AppRateLimiter
    {
        public static IServiceCollection AddAppRateLim(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
                factory: partition => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 10,
                    QueueLimit = 0,
                    Window = TimeSpan.FromMinutes(1)
                }))
            );

            return services;
        }
    }
}
