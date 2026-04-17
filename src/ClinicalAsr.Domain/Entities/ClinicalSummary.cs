namespace ClinicalAsr.Domain.Entities;

/// <summary>
/// Structured clinical note derived from a completed transcript, with evidence offsets.
/// </summary>
public sealed class ClinicalSummary
{
    public required Guid JobId { get; init; }
    public required DateTimeOffset GeneratedAt { get; init; }
    public string? ChiefComplaint { get; init; }
    public string? HistoryOfPresentIllness { get; init; }
    public string? Assessment { get; init; }
    public string? Plan { get; init; }
    public IReadOnlyList<EvidenceSpan> Evidence { get; init; } = Array.Empty<EvidenceSpan>();
}
