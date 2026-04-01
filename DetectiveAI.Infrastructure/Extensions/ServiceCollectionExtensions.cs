using DetectiveAI.Application.Abstractions;
using DetectiveAI.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DetectiveAI.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ICaseGenerator, MockCaseGenerator>();

        return services;
    }
}
