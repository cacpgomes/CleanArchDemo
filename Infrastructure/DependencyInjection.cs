using CleanArchDemo.Application.Interfaces;
using CleanArchDemo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchDemo.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Register your infrastructure services here, e.g., database context, repositories, etc.
    /// Called from the API layer's Program.cs.
    /// </summary>
    /// <param name="services">The ServiceCollection</param>
    /// <returns>The ServiceCollection</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Register DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("PresentationsDb"));

        // Register repositories
        services.AddScoped<IPresentationRepository, PresentationRepository>();

        return services;
    }

}
