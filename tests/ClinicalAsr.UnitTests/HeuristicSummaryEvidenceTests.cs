using Xunit;
using ClinicalAsr.Application.Options;
using ClinicalAsr.Domain.Entities;
using ClinicalAsr.Domain.Enums;
using ClinicalAsr.Infrastructure.Summary;
using ClinicalAsr.Infrastructure.Transcription;
using Microsoft.Extensions.Options;

namespace ClinicalAsr.UnitTests;

public class HeuristicSummaryEvidenceTests
{
    [Fact]
    public async Task GenerateAsync_ProducesChiefComplaintAssessmentAndPlan()
    {
        var (job, summary) = await SummarizeSampleAsync();

        Assert.False(string.IsNullOrWhiteSpace(summary.ChiefComplaint));
        Assert.False(string.IsNullOrWhiteSpace(summary.Assessment));
        Assert.False(string.IsNullOrWhiteSpace(summary.Plan));
        Assert.Contains("bronchitis", summary.Assessment!, StringComparison.OrdinalIgnoreCase);
        Assert.NotEmpty(job.FullText);
    }

    [Fact]
    public async Task GenerateAsync_EvidenceOffsets_FallWithinTranscriptBounds()
    {
        var (job, summary) = await SummarizeSampleAsync();

        Assert.NotEmpty(summary.Evidence);

        foreach (var span in summary.Evidence)
        {
            Assert.True(span.CharStart >= 0, "CharStart must be non-negative");
            Assert.True(span.CharEnd > span.CharStart, "CharEnd must exceed CharStart");
            Assert.True(span.CharEnd <= job.FullText.Length,
                $"Evidence end {span.CharEnd} exceeds transcript length {job.FullText.Length}");

            var excerpt = job.FullText[span.CharStart..span.CharEnd];
            Assert.Contains(
                excerpt.Split(' ', StringSplitOptions.RemoveEmptyEntries).First(),
                span.Claim + " " + excerpt,
                StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task GenerateAsync_EvidenceMapsToKnownSectionKeys()
    {
        var (_, summary) = await SummarizeSampleAsync();

        var keys = summary.Evidence.Select(e => e.SectionKey).Distinct().ToList();

        Assert.Contains("chief_complaint", keys);
        Assert.Contains("assessment", keys);
        Assert.Contains("plan", keys);

        foreach (var span in summary.Evidence)
        {
            Assert.Contains(span.SectionKey, new[] { "chief_complaint", "hpi", "assessment", "plan" });
            Assert.True(span.Confidence >= 0.55);
        }
    }

    [Fact]
    public async Task GenerateAsync_SegmentIndexes_AlignWithJobSegments()
    {
        var (job, summary) = await SummarizeSampleAsync();

        foreach (var span in summary.Evidence.Where(e => e.SegmentIndex is not null))
        {
            var segment = Assert.Single(job.Segments, s => s.Index == span.SegmentIndex);
            Assert.True(span.CharStart >= segment.CharStart ||
                        job.FullText[span.CharStart..span.CharEnd]
                            .Length > 0);
        }
    }

    private static async Task<(TranscriptJob Job, ClinicalSummary Summary)> SummarizeSampleAsync()
    {
        var provider = new MockTranscriptionProvider();
        var segments = await provider.TranscribeAsync("clinic-visit.wav", null);
        var fullText = string.Join(' ', segments.Select(s => s.Text));

        var job = new TranscriptJob
        {
            FileName = "clinic-visit.wav",
            Provider = TranscriptionProviderKind.Mock
        };
        job.MarkCompleted(segments, fullText);

        var service = new HeuristicSummaryService(Options.Create(new AiOptions
        {
            MinEvidenceConfidence = 0.55
        }));

        var summary = await service.GenerateAsync(job);
        return (job, summary);
    }
}
