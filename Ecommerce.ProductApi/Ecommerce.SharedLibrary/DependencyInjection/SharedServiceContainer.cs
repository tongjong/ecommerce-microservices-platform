using Ecommerce.SharedLibrary.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;

namespace Ecommerce.SharedLibrary.DependencyInjection
{
    public static class SharedServiceContainer
    {
        public static IServiceCollection AddSharedServices<TContext>(this IServiceCollection services, IConfiguration config, string fileName) where TContext : DbContext
        {
            // add generic database context
            services.AddDbContext<TContext>(option => option.UseSqlServer(
                config.GetConnectionString("EcommerceConnection"),
                sqlserverOption => sqlserverOption.EnableRetryOnFailure()
                ));

            // config serilog loggin
            Log.Logger = new LoggerConfiguration()
                            .MinimumLevel.Information()
                            .WriteTo.Debug()
                            .WriteTo.Console()
                            .WriteTo.File(path: $"{fileName}-log.txt",
                            restrictedToMinimumLevel: LogEventLevel.Information,
                            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Lebel:u3}] {message:lj}{NewLine}{Exception}",
                            rollingInterval: RollingInterval.Day)
                            .CreateLogger();

            // add JWT authentication scheme
            JWTAuthScheme.AddJWTAuthenticationScheme(services, config);

            return services;
        }

        public static IApplicationBuilder UseSharedPolicies(this IApplicationBuilder app)
        {
            // use global exception
            app.UseMiddleware<GlobalException>();

            // register middleware to block all outsiders API calls
            app.UseMiddleware<ListenToApiGatewayOnly>();

            return app;
        }
    }
}
