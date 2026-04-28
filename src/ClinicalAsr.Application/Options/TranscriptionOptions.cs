using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Application.Options;

public sealed class TranscriptionOptions
{
    public const string SectionName = "Transcription";

    /// <summary>Default provider when the client omits one.</summary>
    public TranscriptionProviderKind DefaultProvider { get; set; } = TranscriptionProviderKind.Mock;

    /// <summary>Providers allowed for orchestration. Mock is always available.</summary>
    public List<TranscriptionProviderKind> EnabledProviders { get; set; } =
    [
        TranscriptionProviderKind.Mock,
        TranscriptionProviderKind.Deepgram,
        TranscriptionProviderKind.AssemblyAi,
        TranscriptionProviderKind.AzureSpeech
    ];

    /// <summary>When true, non-mock providers fall back to Mock when credentials are unavailable.</summary>
    public bool FallbackToMock { get; set; } = true;
}
