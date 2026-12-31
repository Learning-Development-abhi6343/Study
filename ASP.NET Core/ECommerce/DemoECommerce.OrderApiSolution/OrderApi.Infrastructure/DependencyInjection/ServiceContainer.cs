using eCommerce.SharedLibrary.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderApi.Application.Interfaces;
using OrderApi.Infrastructure.Data;
using OrderApi.Infrastructure.Repositories;

namespace OrderApi.Infrastructure.DependencyInjection
{
    /// <summary>
    /// Provides a centralized container for managing services.
    /// </summary>
    public static class ServiceContainer
    {
        /// <summary>
        /// Registers shared infrastructure services for the order database context and the scoped order repository.
        /// </summary>
        /// <param name="services">The service collection to which services are added.</param>
        /// <param name="configuration">The application configuration used to configure shared services and logging.</param>
        /// <returns>The service collection with the infrastructure services registered.</returns>
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration configuration)
        {
            // Add Databse Connectivity
            // Add authentication scheme
            SharedServiceContainer.AddSharedServices<OrderDbContext>(services, configuration, configuration["MySerilog:FileName"]!);

            // Create Dependency Injection
            services.AddScoped<IOrder, OrderRepository>();
            return services;
        }

        /// <summary>
        /// Registers shared infrastructure policies in the application middleware pipeline.
        /// </summary>
        /// <param name="app">The application builder to configure.</param>
        /// <returns>The same application builder for method chaining.</returns>
        public static IApplicationBuilder UserInfrastructurePolicy(this IApplicationBuilder app)
        {
            // Register middleware such as:
            // Global Exception -> handle external errors
            // ListenTopApiGatewayOnly -> block all outsiders calls
            SharedServiceContainer.UseSharedPolicies(app);

            return app;
        }
    }
}
