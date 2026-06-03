using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Infrastructure.Transcription;

/// <summary>
/// Local clinical dialogue adapter used for offline runs and tests.
/// Character offsets are computed against the concatenated transcript.
/// </summary>
public sealed class MockTranscriptionProvider : ITranscriptionProvider
{
    private static readonly (string Speaker, string Text, double StartSec, double EndSec, double Confidence)[] Dialogue =
    [
        ("Clinician", "Good morning. What brings you in today?", 0.0, 3.2, 0.98),
        ("Patient", "I've had a productive cough and low-grade fever for about five days.", 3.4, 9.1, 0.96),
        ("Patient", "The cough is worse at night and I feel short of breath when climbing stairs.", 9.2, 15.0, 0.95),
        ("Clinician", "Any chest pain, hemoptysis, or recent travel?", 15.2, 18.8, 0.97),
        ("Patient", "No chest pain and no blood in the sputum. I flew home from Chicago last week.", 19.0, 25.4, 0.94),
        ("Clinician", "On exam lungs have scattered wheezes bilaterally. Oxygen saturation is ninety-six percent on room air.", 25.6, 33.0, 0.93),
        ("Clinician", "My assessment is acute bronchitis, likely viral, with mild reactive airway symptoms.", 33.2, 39.5, 0.95),
        ("Clinician", "Plan: supportive care, albuterol inhaler as needed, and follow up in one week if not improving.", 39.7, 47.2, 0.96),
        ("Clinician", "Return sooner for fever over one hundred and one, worsening dyspnea, or chest pain.", 47.4, 53.0, 0.97)
    ];

    public TranscriptionProviderKind Kind => TranscriptionProviderKind.Mock;

    public bool IsAvailable => true;

    public Task<IReadOnlyList<TranscriptSegment>> TranscribeAsync(
        string fileName,
        Stream? audioStream,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var segments = new List<TranscriptSegment>(Dialogue.Length);
        var cursor = 0;

        for (var i = 0; i < Dialogue.Length; i++)
        {
            var (speaker, text, startSec, endSec, confidence) = Dialogue[i];
            var charStart = cursor;
            var charEnd = charStart + text.Length;

            segments.Add(new TranscriptSegment
            {
                Index = i,
                Speaker = speaker,
                Text = text,
                Start = TimeSpan.FromSeconds(startSec),
                End = TimeSpan.FromSeconds(endSec),
                CharStart = charStart,
                CharEnd = charEnd,
                Confidence = confidence
            });

            // FullText joins with a single space between segments.
            cursor = charEnd + (i < Dialogue.Length - 1 ? 1 : 0);
        }

        // Slightly vary confidence by filename hash so demos feel provider-aware.
        var salt = Math.Abs(fileName.GetHashCode(StringComparison.OrdinalIgnoreCase) % 7) * 0.001;
        IReadOnlyList<TranscriptSegment> result = segments
            .Select(s => new TranscriptSegment
            {
                Index = s.Index,
                Speaker = s.Speaker,
                Text = s.Text,
                Start = s.Start,
                End = s.End,
                CharStart = s.CharStart,
                CharEnd = s.CharEnd,
                Confidence = Math.Clamp(s.Confidence - salt, 0.5, 1.0)
            })
            .ToList();

        return Task.FromResult(result);
    }
}
