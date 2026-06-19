using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Options;
using ClinicalAsr.Domain.Enums;
using ClinicalAsr.Infrastructure.Persistence;
using ClinicalAsr.Infrastructure.Summary;
using ClinicalAsr.Infrastructure.Transcription;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicalAsr.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AiOptions>(configuration.GetSection(AiOptions.SectionName));
        services.Configure<TranscriptionOptions>(configuration.GetSection(TranscriptionOptions.SectionName));

        services.AddSingleton<ITranscriptStore, InMemoryTranscriptStore>();
        services.AddSingleton<ISummaryService, HeuristicSummaryService>();

        services.AddSingleton<ITranscriptionProvider, MockTranscriptionProvider>();
        services.AddSingleton<ITranscriptionProvider>(_ =>
            new UnavailableTranscriptionProvider(TranscriptionProviderKind.Deepgram));
        services.AddSingleton<ITranscriptionProvider>(_ =>
            new UnavailableTranscriptionProvider(TranscriptionProviderKind.AssemblyAi));
        services.AddSingleton<ITranscriptionProvider>(_ =>
            new UnavailableTranscriptionProvider(TranscriptionProviderKind.AzureSpeech));

        return services;
    }
}
