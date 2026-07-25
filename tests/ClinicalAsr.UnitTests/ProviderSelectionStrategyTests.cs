using Xunit;
using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Options;
using ClinicalAsr.Application.Providers;
using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;
using Microsoft.Extensions.Options;

namespace ClinicalAsr.UnitTests;

public class ProviderSelectionStrategyTests
{
    [Fact]
    public void Select_PrefersRequestedProvider_WhenAvailable()
    {
        var strategy = CreateStrategy(
            fallbackToMock: true,
            available: [TranscriptionProviderKind.Mock, TranscriptionProviderKind.Deepgram]);

        var selected = strategy.Select(TranscriptionProviderKind.Deepgram);

        Assert.Equal(TranscriptionProviderKind.Deepgram, selected.Kind);
    }

    [Fact]
    public void Select_FallsBackToMock_WhenRequestedUnavailable()
    {
        var strategy = CreateStrategy(
            fallbackToMock: true,
            available: [TranscriptionProviderKind.Mock],
            registeredUnavailable: [TranscriptionProviderKind.AzureSpeech]);

        var selected = strategy.Select(TranscriptionProviderKind.AzureSpeech);

        Assert.Equal(TranscriptionProviderKind.Mock, selected.Kind);
    }

    [Fact]
    public void Select_UsesDefaultProvider_WhenRequestIsNull()
    {
        var strategy = CreateStrategy(
            fallbackToMock: true,
            available: [TranscriptionProviderKind.Mock],
            defaultProvider: TranscriptionProviderKind.Mock);

        var selected = strategy.Select(null);

        Assert.Equal(TranscriptionProviderKind.Mock, selected.Kind);
    }

    [Fact]
    public void Select_Throws_WhenNothingAvailableAndFallbackDisabled()
    {
        var strategy = CreateStrategy(
            fallbackToMock: false,
            available: [],
            registeredUnavailable: [TranscriptionProviderKind.Deepgram],
            enabled: [TranscriptionProviderKind.Deepgram],
            defaultProvider: TranscriptionProviderKind.Deepgram);

        Assert.Throws<InvalidOperationException>(() =>
            strategy.Select(TranscriptionProviderKind.Deepgram));
    }

    private static ProviderSelectionStrategy CreateStrategy(
        bool fallbackToMock,
        IEnumerable<TranscriptionProviderKind> available,
        IEnumerable<TranscriptionProviderKind>? registeredUnavailable = null,
        IEnumerable<TranscriptionProviderKind>? enabled = null,
        TranscriptionProviderKind defaultProvider = TranscriptionProviderKind.Mock)
    {
        var providers = new List<ITranscriptionProvider>();
        providers.AddRange(available.Select(k => new StubProvider(k, isAvailable: true)));
        providers.AddRange((registeredUnavailable ?? [])
            .Select(k => new StubProvider(k, isAvailable: false)));

        var options = Options.Create(new TranscriptionOptions
        {
            DefaultProvider = defaultProvider,
            FallbackToMock = fallbackToMock,
            EnabledProviders = (enabled ?? Enum.GetValues<TranscriptionProviderKind>()).ToList()
        });

        return new ProviderSelectionStrategy(providers, options);
    }

    private sealed class StubProvider : ITranscriptionProvider
    {
        public StubProvider(TranscriptionProviderKind kind, bool isAvailable)
        {
            Kind = kind;
            IsAvailable = isAvailable;
        }

        public TranscriptionProviderKind Kind { get; }
        public bool IsAvailable { get; }

        public Task<IReadOnlyList<TranscriptSegment>> TranscribeAsync(
            string fileName,
            Stream? audioStream,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TranscriptSegment>>([]);
    }
}
