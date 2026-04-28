using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Application.Abstractions;

public interface ITranscriptionProvider
{
    TranscriptionProviderKind Kind { get; }

    bool IsAvailable { get; }

    Task<IReadOnlyList<TranscriptSegment>> TranscribeAsync(
        string fileName,
        Stream? audioStream,
        CancellationToken cancellationToken = default);
}
