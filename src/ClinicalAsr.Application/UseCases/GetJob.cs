using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Dtos;

namespace ClinicalAsr.Application.UseCases;

public sealed class GetJob
{
    private readonly ITranscriptStore _store;

    public GetJob(ITranscriptStore store) => _store = store;

    public async Task<JobDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var job = await _store.GetAsync(id, cancellationToken);
        return job?.ToDto();
    }
}

public sealed class ListJobs
{
    private readonly ITranscriptStore _store;

    public ListJobs(ITranscriptStore store) => _store = store;

    public async Task<IReadOnlyList<JobDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var jobs = await _store.ListAsync(cancellationToken);
        return jobs
            .OrderByDescending(j => j.CreatedAt)
            .Select(j => j.ToDto())
            .ToList();
    }
}
