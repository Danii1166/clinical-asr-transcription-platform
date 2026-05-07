using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Options;
using ClinicalAsr.Domain.Enums;
using Microsoft.Extensions.Options;

namespace ClinicalAsr.Application.Providers;

/// <summary>
/// Resolves a concrete transcription provider from configuration and availability.
/// Prefer the requested kind when enabled and available; otherwise fall back to Mock
/// when configured, else the first available enabled provider.
/// </summary>
public sealed class ProviderSelectionStrategy : IProviderSelectionStrategy
{
    private readonly IReadOnlyDictionary<TranscriptionProviderKind, ITranscriptionProvider> _providers;
    private readonly TranscriptionOptions _options;

    public ProviderSelectionStrategy(
        IEnumerable<ITranscriptionProvider> providers,
        IOptions<TranscriptionOptions> options)
    {
        _providers = providers.ToDictionary(p => p.Kind);
        _options = options.Value;
    }

    public ITranscriptionProvider Select(TranscriptionProviderKind? requested)
    {
        var desired = requested ?? _options.DefaultProvider;

        if (TryResolve(desired, out var provider))
        {
            return provider;
        }

        if (_options.FallbackToMock && TryResolve(TranscriptionProviderKind.Mock, out var mock))
        {
            return mock;
        }

        var fallback = _options.EnabledProviders
            .Select(kind => _providers.GetValueOrDefault(kind))
            .FirstOrDefault(p => p is { IsAvailable: true });

        if (fallback is not null)
        {
            return fallback;
        }

        throw new InvalidOperationException(
            $"No transcription provider available for '{desired}'. Enable Mock or configure credentials.");
    }

    private bool TryResolve(TranscriptionProviderKind kind, out ITranscriptionProvider provider)
    {
        provider = null!;

        if (!_options.EnabledProviders.Contains(kind))
        {
            return false;
        }

        if (!_providers.TryGetValue(kind, out var candidate) || !candidate.IsAvailable)
        {
            return false;
        }

        provider = candidate;
        return true;
    }
}
