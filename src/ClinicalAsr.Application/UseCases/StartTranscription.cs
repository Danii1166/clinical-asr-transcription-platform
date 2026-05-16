using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Dtos;
using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Application.UseCases;

public sealed class StartTranscription
{
    private readonly ITranscriptStore _store;
    private readonly IProviderSelectionStrategy _selection;

    public StartTranscription(ITranscriptStore store, IProviderSelectionStrategy selection)
    {
        _store = store;
        _selection = selection;
    }

    public async Task<JobDto> ExecuteAsync(
        CreateJobRequest request,
        Stream? audioStream = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FileName))
        {
            throw new ArgumentException("FileName is required.", nameof(request));
        }

        var provider = _selection.Select(request.Provider);
        var job = new TranscriptJob
        {
            FileName = request.FileName.Trim(),
            Provider = provider.Kind
        };

        await _store.AddAsync(job, cancellationToken);

        try
        {
            job.MarkRunning();
            await _store.UpdateAsync(job, cancellationToken);

            var segments = await provider.TranscribeAsync(job.FileName, audioStream, cancellationToken);
            var fullText = string.Join(' ', segments.Select(s => s.Text));
            job.MarkCompleted(segments, fullText);
            // Persist the actual provider that produced the result (may differ after fallback).
            job.Provider = provider.Kind;
            await _store.UpdateAsync(job, cancellationToken);
        }
        catch (Exception ex)
        {
            job.MarkFailed(ex.Message);
            await _store.UpdateAsync(job, cancellationToken);
        }

        return job.ToDto();
    }
}
