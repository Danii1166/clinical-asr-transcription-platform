import { DecimalPipe } from '@angular/common';
import { Component, Input } from '@angular/core';
import { EvidenceSpanDto, SegmentDto } from '../../core/models';
import { formatSeconds } from '../../core/status.util';

@Component({
  selector: 'app-transcript-viewer',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './transcript-viewer.component.html',
  styleUrl: './transcript-viewer.component.scss'
})
export class TranscriptViewerComponent {
  @Input() segments: SegmentDto[] = [];
  @Input() fullText = '';
  @Input() evidence: EvidenceSpanDto[] = [];
  @Input() activeEvidence: EvidenceSpanDto | null = null;

  readonly formatSeconds = formatSeconds;

  isHighlighted(segment: SegmentDto): boolean {
    if (!this.activeEvidence) {
      return false;
    }
    if (this.activeEvidence.segmentIndex != null) {
      return this.activeEvidence.segmentIndex === segment.index;
    }
    return this.activeEvidence.charStart < segment.charEnd &&
      this.activeEvidence.charEnd > segment.charStart;
  }

  highlightedText(segment: SegmentDto): { before: string; hit: string; after: string } | null {
    const ev = this.activeEvidence;
    if (!ev || !this.isHighlighted(segment)) {
      return null;
    }

    const localStart = Math.max(0, ev.charStart - segment.charStart);
    const localEnd = Math.min(segment.text.length, ev.charEnd - segment.charStart);
    if (localEnd <= localStart) {
      return null;
    }

    return {
      before: segment.text.slice(0, localStart),
      hit: segment.text.slice(localStart, localEnd),
      after: segment.text.slice(localEnd)
    };
  }
}
