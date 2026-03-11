using CleanArchDemo.Application.Interfaces;
using CleanArchDemo.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchDemo.Application
{
    public static class DependecyInjection
    {
        /// <summary>
        /// Adds application services required by the application to the specified <see cref="IServiceCollection"/>.
        /// </summary>
        /// <remarks>This method registers the <see cref="IPresentationService"/> with a scoped lifetime,
        /// making it available for dependency injection throughout the application's request scope.</remarks>
        /// <param name="services">The <see cref="IServiceCollection"/> to which the application services will be added.</param>
        /// <returns>The <see cref="IServiceCollection"/> instance with the registered application services.</returns>
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IPresentationService, PresentationService>();
            return services;
        }
    }
}
