export type JobStatus = 'Pending' | 'Running' | 'Completed' | 'Failed' | number;
export type ProviderKind = 'Deepgram' | 'AssemblyAi' | 'AzureSpeech' | 'Mock' | number;

export interface SegmentDto {
  index: number;
  speaker: string;
  text: string;
  startSeconds: number;
  endSeconds: number;
  charStart: number;
  charEnd: number;
  confidence: number;
}

export interface EvidenceSpanDto {
  sectionKey: string;
  claim: string;
  charStart: number;
  charEnd: number;
  segmentIndex: number | null;
  confidence: number;
}

export interface ClinicalSummaryDto {
  jobId: string;
  generatedAt: string;
  chiefComplaint: string | null;
  historyOfPresentIllness: string | null;
  assessment: string | null;
  plan: string | null;
  evidence: EvidenceSpanDto[];
}

export interface JobDto {
  id: string;
  fileName: string;
  provider: ProviderKind;
  status: JobStatus;
  createdAt: string;
  startedAt: string | null;
  completedAt: string | null;
  error: string | null;
  fullText: string;
  segments: SegmentDto[];
  summary: ClinicalSummaryDto | null;
}

export interface CreateJobRequest {
  fileName: string;
  provider: string | null;
}

export interface ProviderOption {
  name: string;
  value: number;
}
