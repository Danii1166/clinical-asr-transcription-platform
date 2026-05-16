using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Dtos;
using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Application.UseCases;

public sealed class GenerateSummary
{
    private readonly ITranscriptStore _store;
    private readonly ISummaryService _summaryService;

    public GenerateSummary(ITranscriptStore store, ISummaryService summaryService)
    {
        _store = store;
        _summaryService = summaryService;
    }

    public async Task<ClinicalSummaryDto> ExecuteAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        var job = await _store.GetAsync(jobId, cancellationToken)
            ?? throw new KeyNotFoundException($"Job '{jobId}' was not found.");

        if (job.Status != JobStatus.Completed)
        {
            throw new InvalidOperationException(
                $"Job '{jobId}' must be Completed before summary generation (current: {job.Status}).");
        }

        if (job.Summary is not null)
        {
            return job.Summary.ToDto();
        }

        var summary = await _summaryService.GenerateAsync(job, cancellationToken);
        job.Summary = summary;
        await _store.UpdateAsync(job, cancellationToken);
        return summary.ToDto();
    }
}
