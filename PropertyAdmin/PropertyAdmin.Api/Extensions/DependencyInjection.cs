namespace  PropertyAdmin.Api.Extensions;

using Microsoft.Extensions.DependencyInjection; 

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();    

        return services;
    }
}