using ClinicalAsr.Domain.Entities;

namespace ClinicalAsr.Application.Abstractions;

public interface ITranscriptStore
{
    Task<TranscriptJob> AddAsync(TranscriptJob job, CancellationToken cancellationToken = default);

    Task<TranscriptJob?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TranscriptJob>> ListAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(TranscriptJob job, CancellationToken cancellationToken = default);
}
