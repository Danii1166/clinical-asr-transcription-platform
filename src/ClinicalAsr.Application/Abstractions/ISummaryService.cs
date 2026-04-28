using ClinicalAsr.Domain.Entities;

namespace ClinicalAsr.Application.Abstractions;

public interface ISummaryService
{
    Task<ClinicalSummary> GenerateAsync(
        TranscriptJob job,
        CancellationToken cancellationToken = default);
}
