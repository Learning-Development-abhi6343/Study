using AuthenticationApi.Application.Interfaces;
using AuthenticationApi.Infrastructure.Data;
using AuthenticationApi.Infrastructure.Repositories;
using eCommerce.SharedLibrary.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AuthenticationApi.Infrastructure.DependencyInjection
{
    /// <summary>
    /// Provides a centralized container for managing services.
    /// </summary>
    public static class ServiceContainer
    {
        /// <summary>
        /// Registers shared infrastructure services for the authentication database context and the scoped user repository.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        /// <param name="configuration">The application configuration used to configure shared services and logging.</param>
        /// <returns>The service collection with the infrastructure services registered.</returns>
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration configuration)
        {
            // Add database connectivity
            // JWT Add Authentication Scheme

            SharedServiceContainer.AddSharedServices<AuthenticationDbContext>(services, configuration, configuration["MySerilog:FileName"]!);

            // Create Dependency Injection
            services.AddScoped<IUser, UserRepository>();

            return services;
        }

        /// <summary>
        /// Registers shared infrastructure policies in the application middleware pipeline.
        /// </summary>
        /// <param name="app">The application builder to configure.</param>
        /// <returns>The same application builder for further configuration.</returns>
        public static IApplicationBuilder UseInfrastructurePolicy(this IApplicationBuilder app)
        {
            // reggister middleware such as:
            // Global Exception: handle external errors.
            // ListenOnlyToApi Gateway: block all outsiders call.
            SharedServiceContainer.UseSharedPolicies(app);
            return app;
        }
    }
}
