namespace  PropertyAdmin.Application.Extensions;

using Microsoft.Extensions.DependencyInjection;
using Mediator;
using Mediator.Interfaces;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator>();

        return services;
    }
}