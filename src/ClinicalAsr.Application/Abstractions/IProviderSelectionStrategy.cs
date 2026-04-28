using ClinicalAsr.Domain.Enums;

namespace ClinicalAsr.Application.Abstractions;

public interface IProviderSelectionStrategy
{
    ITranscriptionProvider Select(TranscriptionProviderKind? requested);
}
