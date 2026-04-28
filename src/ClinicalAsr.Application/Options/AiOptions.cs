namespace ClinicalAsr.Application.Options;

public sealed class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>Preferred summary engine key (heuristic | external).</summary>
    public string SummaryEngine { get; set; } = "heuristic";

    /// <summary>Minimum evidence confidence to retain a mapped claim.</summary>
    public double MinEvidenceConfidence { get; set; } = 0.55;
}
