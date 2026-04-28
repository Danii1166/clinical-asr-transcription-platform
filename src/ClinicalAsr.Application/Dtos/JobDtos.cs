using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Application.Dtos;

public sealed record CreateJobRequest(
    string FileName,
    TranscriptionProviderKind? Provider);

public sealed record SegmentDto(
    int Index,
    string Speaker,
    string Text,
    double StartSeconds,
    double EndSeconds,
    int CharStart,
    int CharEnd,
    double Confidence);

public sealed record EvidenceSpanDto(
    string SectionKey,
    string Claim,
    int CharStart,
    int CharEnd,
    int? SegmentIndex,
    double Confidence);

public sealed record ClinicalSummaryDto(
    Guid JobId,
    DateTimeOffset GeneratedAt,
    string? ChiefComplaint,
    string? HistoryOfPresentIllness,
    string? Assessment,
    string? Plan,
    IReadOnlyList<EvidenceSpanDto> Evidence);

public sealed record JobDto(
    Guid Id,
    string FileName,
    TranscriptionProviderKind Provider,
    JobStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    string? Error,
    string FullText,
    IReadOnlyList<SegmentDto> Segments,
    ClinicalSummaryDto? Summary);

public static class JobMapping
{
    public static JobDto ToDto(this TranscriptJob job) => new(
        job.Id,
        job.FileName,
        job.Provider,
        job.Status,
        job.CreatedAt,
        job.StartedAt,
        job.CompletedAt,
        job.Error,
        job.FullText,
        job.Segments.Select(s => new SegmentDto(
            s.Index,
            s.Speaker,
            s.Text,
            s.Start.TotalSeconds,
            s.End.TotalSeconds,
            s.CharStart,
            s.CharEnd,
            s.Confidence)).ToList(),
        job.Summary?.ToDto());

    public static ClinicalSummaryDto ToDto(this ClinicalSummary summary) => new(
        summary.JobId,
        summary.GeneratedAt,
        summary.ChiefComplaint,
        summary.HistoryOfPresentIllness,
        summary.Assessment,
        summary.Plan,
        summary.Evidence.Select(e => new EvidenceSpanDto(
            e.SectionKey,
            e.Claim,
            e.CharStart,
            e.CharEnd,
            e.SegmentIndex,
            e.Confidence)).ToList());
}
