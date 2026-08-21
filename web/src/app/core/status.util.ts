import { JobStatus, ProviderKind } from './models';

export function statusLabel(status: JobStatus): string {
  if (typeof status === 'string') {
    return status;
  }
  return ['Pending', 'Running', 'Completed', 'Failed'][status] ?? String(status);
}

export function providerLabel(provider: ProviderKind): string {
  if (typeof provider === 'string') {
    return provider;
  }
  return ['Deepgram', 'AssemblyAi', 'AzureSpeech', 'Mock'][provider] ?? String(provider);
}

export function formatSeconds(total: number): string {
  const m = Math.floor(total / 60);
  const s = Math.floor(total % 60);
  return `${m}:${s.toString().padStart(2, '0')}`;
}
