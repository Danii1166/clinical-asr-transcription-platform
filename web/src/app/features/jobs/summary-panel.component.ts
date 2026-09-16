import { DecimalPipe } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ClinicalSummaryDto, EvidenceSpanDto } from '../../core/models';

@Component({
  selector: 'app-summary-panel',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './summary-panel.component.html',
  styleUrl: './summary-panel.component.scss'
})
export class SummaryPanelComponent {
  @Input() summary: ClinicalSummaryDto | null = null;
  @Input() canGenerate = false;
  @Input() busy = false;
  @Input() activeEvidence: EvidenceSpanDto | null = null;
  @Output() readonly generate = new EventEmitter<void>();
  @Output() readonly focusEvidence = new EventEmitter<EvidenceSpanDto | null>();

  sections(): { key: string; title: string; body: string | null }[] {
    const s = this.summary;
    if (!s) {
      return [];
    }
    return [
      { key: 'chief_complaint', title: 'Chief complaint', body: s.chiefComplaint },
      { key: 'hpi', title: 'History of present illness', body: s.historyOfPresentIllness },
      { key: 'assessment', title: 'Assessment', body: s.assessment },
      { key: 'plan', title: 'Plan', body: s.plan }
    ];
  }

  evidenceFor(sectionKey: string): EvidenceSpanDto[] {
    return this.summary?.evidence.filter(e => e.sectionKey === sectionKey) ?? [];
  }

  toggle(span: EvidenceSpanDto): void {
    if (this.activeEvidence === span) {
      this.focusEvidence.emit(null);
    } else {
      this.focusEvidence.emit(span);
    }
  }
}
