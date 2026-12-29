using Microsoft.EntityFrameworkCore;
using PropertyAdmin.Infrastructure.Persistence;

namespace PropertyAdmin.Infrastructure.Extensions;

using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        return services;
    }
}