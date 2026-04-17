using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Domain.Entities;

public sealed class TranscriptJob
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string FileName { get; init; }
    public required TranscriptionProviderKind Provider { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Pending;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? Error { get; set; }
    public IReadOnlyList<TranscriptSegment> Segments { get; set; } = Array.Empty<TranscriptSegment>();
    public string FullText { get; set; } = string.Empty;
    public ClinicalSummary? Summary { get; set; }

    public void MarkRunning()
    {
        Status = JobStatus.Running;
        StartedAt = DateTimeOffset.UtcNow;
        Error = null;
    }

    public void MarkCompleted(IReadOnlyList<TranscriptSegment> segments, string fullText)
    {
        Segments = segments;
        FullText = fullText;
        Status = JobStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
        Error = null;
    }

    public void MarkFailed(string error)
    {
        Status = JobStatus.Failed;
        CompletedAt = DateTimeOffset.UtcNow;
        Error = error;
    }
}
