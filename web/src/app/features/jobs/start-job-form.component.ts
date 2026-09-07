import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProviderOption } from '../../core/models';

@Component({
  selector: 'app-start-job-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './start-job-form.component.html',
  styleUrl: './start-job-form.component.scss'
})
export class StartJobFormComponent {
  @Input() providers: ProviderOption[] = [];
  @Input() busy = false;
  @Output() readonly start = new EventEmitter<{ fileName: string; provider: string }>();

  fileName = 'clinic-visit-sample.wav';
  provider = 'Mock';

  submit(): void {
    const name = this.fileName.trim();
    if (!name || this.busy) {
      return;
    }
    this.start.emit({ fileName: name, provider: this.provider });
  }
}
