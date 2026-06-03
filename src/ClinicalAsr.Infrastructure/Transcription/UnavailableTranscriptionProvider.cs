using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Infrastructure.Transcription;

/// <summary>
/// Placeholder for real ASR vendors. Reports unavailable so selection can fall back to Mock.
/// </summary>
public sealed class UnavailableTranscriptionProvider : ITranscriptionProvider
{
    public UnavailableTranscriptionProvider(TranscriptionProviderKind kind) => Kind = kind;

    public TranscriptionProviderKind Kind { get; }

    public bool IsAvailable => false;

    public Task<IReadOnlyList<TranscriptSegment>> TranscribeAsync(
        string fileName,
        Stream? audioStream,
        CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException(
            $"Provider '{Kind}' is not configured. Set credentials or use Mock / enable FallbackToMock.");
}
