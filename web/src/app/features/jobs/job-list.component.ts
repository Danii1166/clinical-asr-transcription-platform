import { DatePipe, NgClass } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { JobDto } from '../../core/models';
import { providerLabel, statusLabel } from '../../core/status.util';

@Component({
  selector: 'app-job-list',
  standalone: true,
  imports: [DatePipe, NgClass],
  templateUrl: './job-list.component.html',
  styleUrl: './job-list.component.scss'
})
export class JobListComponent {
  @Input({ required: true }) jobs: JobDto[] = [];
  @Input() selectedId: string | null = null;
  @Output() readonly selectJob = new EventEmitter<string>();

  readonly statusLabel = statusLabel;
  readonly providerLabel = providerLabel;
}
