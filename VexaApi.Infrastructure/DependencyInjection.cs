using Microsoft.Extensions.DependencyInjection;
using VexaApi.Domain.Interfaces;
using VexaApi.Infrastructure.Repositories;

namespace VexaApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
        return services;
    }
}