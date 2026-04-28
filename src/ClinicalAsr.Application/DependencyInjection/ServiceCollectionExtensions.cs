using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Providers;
using ClinicalAsr.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicalAsr.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IProviderSelectionStrategy, ProviderSelectionStrategy>();
        services.AddScoped<StartTranscription>();
        services.AddScoped<GetJob>();
        services.AddScoped<ListJobs>();
        services.AddScoped<GenerateSummary>();
        return services;
    }
}
