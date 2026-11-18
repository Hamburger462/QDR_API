using FluentValidation;
using Microsoft.AspNetCore.Identity;
using QDR_Server.Validators;

namespace QDR_Server.Configuration
{
    public static class AddValidators
    {
        public static IServiceCollection validatorDescription(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<LoginValidator>();
            services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

            services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();
            services.AddValidatorsFromAssemblyContaining<UpdateUserValidator>();

            services.AddValidatorsFromAssemblyContaining<CreateEventValidator>();
            services.AddValidatorsFromAssemblyContaining<UpdateEventValidator>();

            services.AddValidatorsFromAssemblyContaining<CreateOrgValidator>();
            services.AddValidatorsFromAssemblyContaining<UpdateOrgValidator>();

            return services;
        }
    }
}
