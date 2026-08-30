import { Component, effect, inject, input, signal } from '@angular/core';
import { AuditLogEntry } from '../../../core/models/audit-log.model';
import { AuditLogApiService } from '../../../core/services/audit-log-api.service';

@Component({
  selector: 'app-audit-log-viewer',
  imports: [],
  templateUrl: './audit-log-viewer.html',
  styleUrl: './audit-log-viewer.scss',
})
export class AuditLogViewer {
  private readonly auditLogApi = inject(AuditLogApiService);

  readonly branchId = input.required<string>();

  readonly entries = signal<AuditLogEntry[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly actionFilter = signal('');
  readonly fromFilter = signal('');
  readonly toFilter = signal('');

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
    });
  }

  load(branchId: string): void {
    this.loading.set(true);
    this.error.set(null);
    this.auditLogApi
      .getLog(branchId, {
        action: this.actionFilter() || undefined,
        from: this.fromFilter() ? new Date(this.fromFilter()).toISOString() : undefined,
        to: this.toFilter() ? new Date(this.toFilter()).toISOString() : undefined,
      })
      .subscribe({
        next: (entries) => {
          this.entries.set(entries);
          this.loading.set(false);
        },
        error: () => {
          this.error.set('Could not load the audit log. Only Owner/Admin can view it.');
          this.loading.set(false);
        },
      });
  }

  applyFilters(): void {
    this.load(this.branchId());
  }

  formatDate(iso: string): string {
    return iso.replace('T', ' ').slice(0, 19);
  }
}
