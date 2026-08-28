import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ApiService } from './core/api.service';
import { EvidenceSpanDto, JobDto, ProviderOption } from './core/models';
import { statusLabel } from './core/status.util';
import { JobListComponent } from './features/jobs/job-list.component';
import { StartJobFormComponent } from './features/jobs/start-job-form.component';
import { SummaryPanelComponent } from './features/jobs/summary-panel.component';
import { TranscriptViewerComponent } from './features/jobs/transcript-viewer.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    JobListComponent,
    StartJobFormComponent,
    TranscriptViewerComponent,
    SummaryPanelComponent
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  private readonly api = inject(ApiService);

  readonly jobs = signal<JobDto[]>([]);
  readonly providers = signal<ProviderOption[]>([]);
  readonly selected = signal<JobDto | null>(null);
  readonly activeEvidence = signal<EvidenceSpanDto | null>(null);
  readonly creating = signal(false);
  readonly summarizing = signal(false);
  readonly apiOnline = signal<boolean | null>(null);
  readonly error = signal<string | null>(null);

  readonly statusLabel = statusLabel;

  ngOnInit(): void {
    this.refresh();
    this.api.listProviders().subscribe({
      next: providers => this.providers.set(providers),
      error: () => this.providers.set([
        { name: 'Mock', value: 3 },
        { name: 'Deepgram', value: 0 },
        { name: 'AssemblyAi', value: 1 },
        { name: 'AzureSpeech', value: 2 }
      ])
    });
    this.api.health().subscribe({
      next: () => this.apiOnline.set(true),
      error: () => this.apiOnline.set(false)
    });
  }

  refresh(): void {
    this.api.listJobs().subscribe({
      next: jobs => {
        this.jobs.set(jobs);
        const current = this.selected();
        if (current) {
          const updated = jobs.find(j => j.id === current.id) ?? null;
          this.selected.set(updated);
        }
      },
      error: err => this.error.set(this.readError(err, 'Unable to load jobs. Is the API running on :5089?'))
    });
  }

  onSelect(id: string): void {
    this.activeEvidence.set(null);
    this.api.getJob(id).subscribe({
      next: job => {
        this.selected.set(job);
        this.error.set(null);
      },
      error: err => this.error.set(this.readError(err, 'Failed to load job.'))
    });
  }

  onStart(payload: { fileName: string; provider: string }): void {
    this.creating.set(true);
    this.error.set(null);
    this.api.createJob({ fileName: payload.fileName, provider: payload.provider }).subscribe({
      next: job => {
        this.creating.set(false);
        this.jobs.update(list => [job, ...list.filter(j => j.id !== job.id)]);
        this.selected.set(job);
        this.activeEvidence.set(null);
      },
      error: err => {
        this.creating.set(false);
        this.error.set(this.readError(err, 'Failed to start transcription.'));
      }
    });
  }

  onGenerateSummary(): void {
    const job = this.selected();
    if (!job) {
      return;
    }
    this.summarizing.set(true);
    this.error.set(null);
    this.api.generateSummary(job.id).subscribe({
      next: summary => {
        this.summarizing.set(false);
        const updated = { ...job, summary };
        this.selected.set(updated);
        this.jobs.update(list => list.map(j => (j.id === updated.id ? updated : j)));
      },
      error: err => {
        this.summarizing.set(false);
        this.error.set(this.readError(err, 'Summary generation failed.'));
      }
    });
  }

  private readError(err: unknown, fallback: string): string {
    const problem = err as { error?: { detail?: string; title?: string }; message?: string };
    return problem?.error?.detail || problem?.error?.title || problem?.message || fallback;
  }
}
