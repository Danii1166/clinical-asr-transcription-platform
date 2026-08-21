import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  ClinicalSummaryDto,
  CreateJobRequest,
  JobDto,
  ProviderOption
} from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiBaseUrl;

  listJobs(): Observable<JobDto[]> {
    return this.http.get<JobDto[]>(`${this.base}/api/jobs`);
  }

  getJob(id: string): Observable<JobDto> {
    return this.http.get<JobDto>(`${this.base}/api/jobs/${id}`);
  }

  createJob(request: CreateJobRequest): Observable<JobDto> {
    return this.http.post<JobDto>(`${this.base}/api/jobs`, request);
  }

  generateSummary(id: string): Observable<ClinicalSummaryDto> {
    return this.http.post<ClinicalSummaryDto>(`${this.base}/api/jobs/${id}/summary`, {});
  }

  listProviders(): Observable<ProviderOption[]> {
    return this.http.get<ProviderOption[]>(`${this.base}/api/providers`);
  }

  health(): Observable<{ status: string }> {
    return this.http.get<{ status: string }>(`${this.base}/health`);
  }
}
