namespace ClinicalAsr.Domain.Entities;

/// <summary>
/// Maps a clinical summary claim back to a contiguous span in the source transcript.
/// </summary>
public sealed class EvidenceSpan
{
    public required string SectionKey { get; init; }
    public required string Claim { get; init; }
    public required int CharStart { get; init; }
    public required int CharEnd { get; init; }
    public int? SegmentIndex { get; init; }
    public double Confidence { get; init; } = 1.0;
}
