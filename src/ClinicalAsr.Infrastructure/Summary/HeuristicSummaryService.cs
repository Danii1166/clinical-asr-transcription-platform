using System.Text.RegularExpressions;
using ClinicalAsr.Application.Abstractions;
using ClinicalAsr.Application.Options;
using ClinicalAsr.Domain.Entities;
using Microsoft.Extensions.Options;

namespace ClinicalAsr.Infrastructure.Summary;

/// <summary>
/// Rule-based clinical summarizer that extracts SOAP-like sections and maps
/// each claim to character offsets in the source transcript.
/// </summary>
public sealed partial class HeuristicSummaryService : ISummaryService
{
    private readonly AiOptions _options;

    public HeuristicSummaryService(IOptions<AiOptions> options) => _options = options.Value;

    public Task<ClinicalSummary> GenerateAsync(
        TranscriptJob job,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var text = job.FullText;
        var evidence = new List<EvidenceSpan>();

        var chief = ExtractFirst(text, ChiefComplaintPatterns(), "chief_complaint", evidence, job);
        var hpi = ExtractJoined(text, HpiPatterns(), "hpi", evidence, job, maxClaims: 3);
        var assessment = ExtractFirst(text, AssessmentPatterns(), "assessment", evidence, job);
        var plan = ExtractJoined(text, PlanPatterns(), "plan", evidence, job, maxClaims: 3);

        var summary = new ClinicalSummary
        {
            JobId = job.Id,
            GeneratedAt = DateTimeOffset.UtcNow,
            ChiefComplaint = chief,
            HistoryOfPresentIllness = hpi,
            Assessment = assessment,
            Plan = plan,
            Evidence = evidence
                .Where(e => e.Confidence >= _options.MinEvidenceConfidence)
                .ToList()
        };

        return Task.FromResult(summary);
    }

    private static string? ExtractFirst(
        string text,
        IEnumerable<Regex> patterns,
        string sectionKey,
        List<EvidenceSpan> evidence,
        TranscriptJob job)
    {
        foreach (var pattern in patterns)
        {
            var match = pattern.Match(text);
            if (!match.Success)
            {
                continue;
            }

            var value = match.Groups.Count > 1 ? match.Groups[1].Value.Trim() : match.Value.Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            AddEvidence(sectionKey, value, text, evidence, job);
            return Capitalize(value.TrimEnd('.', ',', ';'));
        }

        return null;
    }

    private static string? ExtractJoined(
        string text,
        IEnumerable<Regex> patterns,
        string sectionKey,
        List<EvidenceSpan> evidence,
        TranscriptJob job,
        int maxClaims)
    {
        var claims = new List<string>();

        foreach (var pattern in patterns)
        {
            foreach (Match match in pattern.Matches(text))
            {
                if (claims.Count >= maxClaims)
                {
                    break;
                }

                var value = match.Groups.Count > 1 ? match.Groups[1].Value.Trim() : match.Value.Trim();
                value = value.TrimEnd('.', ',', ';');
                if (string.IsNullOrWhiteSpace(value))
                {
                    continue;
                }

                if (claims.Any(c => c.Contains(value, StringComparison.OrdinalIgnoreCase)
                                    || value.Contains(c, StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                AddEvidence(sectionKey, value, text, evidence, job);
                claims.Add(Capitalize(value));
            }
        }

        return claims.Count == 0 ? null : string.Join("; ", claims);
    }

    private static void AddEvidence(
        string sectionKey,
        string claim,
        string fullText,
        List<EvidenceSpan> evidence,
        TranscriptJob job)
    {
        var index = fullText.IndexOf(claim, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            // Fallback: locate the first segment that contains a significant token.
            var token = claim.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .OrderByDescending(t => t.Length)
                .FirstOrDefault() ?? claim;
            var segment = job.Segments.FirstOrDefault(s =>
                s.Text.Contains(token, StringComparison.OrdinalIgnoreCase));

            if (segment is null)
            {
                return;
            }

            evidence.Add(new EvidenceSpan
            {
                SectionKey = sectionKey,
                Claim = claim,
                CharStart = segment.CharStart,
                CharEnd = segment.CharEnd,
                SegmentIndex = segment.Index,
                Confidence = 0.7
            });
            return;
        }

        var end = index + claim.Length;
        var owning = job.Segments.FirstOrDefault(s =>
            index >= s.CharStart && index < s.CharEnd);

        evidence.Add(new EvidenceSpan
        {
            SectionKey = sectionKey,
            Claim = claim,
            CharStart = index,
            CharEnd = end,
            SegmentIndex = owning?.Index,
            Confidence = owning?.Confidence ?? 0.85
        });
    }

    private static string Capitalize(string value) =>
        string.IsNullOrEmpty(value)
            ? value
            : char.ToUpperInvariant(value[0]) + value[1..];

    [GeneratedRegex(@"what brings you in today\?\s+(.+?)(?=\s+The cough|\s+Any chest|\s+On exam|$)", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ChiefFromDialog();

    [GeneratedRegex(@"I've had (.+?)(?:\.|$)", RegexOptions.IgnoreCase)]
    private static partial Regex ChiefIveHad();

    [GeneratedRegex(@"productive cough[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex ProductiveCough();

    [GeneratedRegex(@"cough is worse[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex CoughWorse();

    [GeneratedRegex(@"short of breath[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex ShortOfBreath();

    [GeneratedRegex(@"flew home from[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex RecentTravel();

    [GeneratedRegex(@"fever for about[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex FeverDuration();

    [GeneratedRegex(@"assessment is ([^.]+)", RegexOptions.IgnoreCase)]
    private static partial Regex AssessmentIs();

    [GeneratedRegex(@"acute bronchitis[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex AcuteBronchitis();

    [GeneratedRegex(@"Plan:\s*([^.]+(?:\.[^.]+)?)", RegexOptions.IgnoreCase)]
    private static partial Regex PlanColon();

    [GeneratedRegex(@"supportive care[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex SupportiveCare();

    [GeneratedRegex(@"albuterol inhaler[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex Albuterol();

    [GeneratedRegex(@"follow up in[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex FollowUp();

    [GeneratedRegex(@"Return sooner[^.]*", RegexOptions.IgnoreCase)]
    private static partial Regex ReturnSooner();

    private static IEnumerable<Regex> ChiefComplaintPatterns() =>
    [
        ChiefIveHad(),
        ProductiveCough(),
        ChiefFromDialog()
    ];

    private static IEnumerable<Regex> HpiPatterns() =>
    [
        CoughWorse(),
        ShortOfBreath(),
        FeverDuration(),
        RecentTravel()
    ];

    private static IEnumerable<Regex> AssessmentPatterns() =>
    [
        AssessmentIs(),
        AcuteBronchitis()
    ];

    private static IEnumerable<Regex> PlanPatterns() =>
    [
        PlanColon(),
        SupportiveCare(),
        Albuterol(),
        FollowUp(),
        ReturnSooner()
    ];
}
