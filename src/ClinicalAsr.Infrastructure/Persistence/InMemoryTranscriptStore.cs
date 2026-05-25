using System.Collections.Concurrent;
using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Domain.Entities;

namespace ClinicalAsr.Infrastructure.Persistence;

public sealed class InMemoryTranscriptStore : ITranscriptStore
{
    private readonly ConcurrentDictionary<Guid, TranscriptJob> _jobs = new();

    public Task<TranscriptJob> AddAsync(TranscriptJob job, CancellationToken cancellationToken = default)
    {
        if (!_jobs.TryAdd(job.Id, job))
        {
            throw new InvalidOperationException($"Job '{job.Id}' already exists.");
        }

        return Task.FromResult(job);
    }

    public Task<TranscriptJob?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _jobs.TryGetValue(id, out var job);
        return Task.FromResult(job);
    }

    public Task<IReadOnlyList<TranscriptJob>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TranscriptJob> list = _jobs.Values.ToList();
        return Task.FromResult(list);
    }

    public Task UpdateAsync(TranscriptJob job, CancellationToken cancellationToken = default)
    {
        _jobs[job.Id] = job;
        return Task.CompletedTask;
    }
}
