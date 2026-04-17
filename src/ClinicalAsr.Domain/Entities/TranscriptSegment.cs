namespace ClinicalAsr.Domain.Entities;

/// <summary>
/// Timed utterance produced by a transcription provider.
/// Character offsets are relative to the concatenated transcript text.
/// </summary>
public sealed class TranscriptSegment
{
    public required int Index { get; init; }
    public required string Speaker { get; init; }
    public required string Text { get; init; }
    public required TimeSpan Start { get; init; }
    public required TimeSpan End { get; init; }
    public required int CharStart { get; init; }
    public required int CharEnd { get; init; }
    public double Confidence { get; init; } = 1.0;
}
