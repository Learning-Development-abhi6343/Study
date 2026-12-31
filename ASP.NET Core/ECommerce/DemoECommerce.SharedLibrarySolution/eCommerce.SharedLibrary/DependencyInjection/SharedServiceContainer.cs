using eCommerce.SharedLibrary.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace eCommerce.SharedLibrary.DependencyInjection
{
    /// <summary>
    /// Provides a shared container for application services.
    /// </summary>
    public static class SharedServiceContainer
    {
        public static IServiceCollection AddSharedServices<TContext>(this IServiceCollection services, IConfiguration configuration, string fileName) where TContext:DbContext
        {
            // Add Generic databse context
            services.AddDbContext<TContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("eCommerceConnection"), sqlServerOptions =>
                {
                    sqlServerOptions.EnableRetryOnFailure();
                });

            });

            // configure Serilog Logging
            Log.Logger = new LoggerConfiguration().MinimumLevel.Information().WriteTo.Debug().WriteTo.Console().WriteTo.File(path: $"{fileName}-.text", restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information, outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm::ss.fff zzz} [{Level:u3}] {message:lj}{NewLine}{Exception}", rollingInterval: RollingInterval.Day).CreateLogger();

            // Add JWT authentication Scheme
            JWTAuthenticationScheme.AddJWTAuthenticationScheme(services, configuration);
            return services;
        }

        /// <summary>
        /// Registers middleware for global exception handling and restricting API requests to the API gateway.
        /// </summary>
        /// <param name="app">The application builder used to configure the request pipeline.</param>
        /// <returns>The application builder with the shared middleware registered.</returns>
        public static IApplicationBuilder UseSharedPolicies(this IApplicationBuilder app)
        {
            // Use global Exception
            app.UseMiddleware<GlobalException>();

            // Register middleware to block all outsider API calls
            app.UseMiddleware<ListenToOnlyApiGateway>();

            return app;
        }
    }
}
