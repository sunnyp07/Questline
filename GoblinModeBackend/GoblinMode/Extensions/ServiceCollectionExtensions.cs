using GoblinMode.Services;

namespace GoblinMode.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<QuestService>();

        return services;
    }
}