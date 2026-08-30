import { DecimalPipe } from '@angular/common';
import { Component, effect, inject, input, output, signal } from '@angular/core';
import { TableAccount } from '../../../core/models/table-account.model';
import { TableAccountApiService } from '../../../core/services/table-account-api.service';

@Component({
  selector: 'app-table-account-dialog',
  imports: [DecimalPipe],
  templateUrl: './table-account-dialog.html',
  styleUrl: './table-account-dialog.scss',
})
export class TableAccountDialog {
  private readonly tableAccountApi = inject(TableAccountApiService);

  readonly tableSessionId = input.required<string>();

  readonly closed = output<void>();
  readonly generated = output<void>();

  readonly account = signal<TableAccount | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly discountAmount = signal(0);
  readonly discountLabel = signal('');
  readonly generating = signal(false);

  constructor() {
    effect(() => {
      const tableSessionId = this.tableSessionId();
      this.load(tableSessionId);
    });
  }

  load(tableSessionId: string): void {
    this.loading.set(true);
    this.tableAccountApi.getAccount(tableSessionId, this.discountAmount(), this.discountLabel() || null).subscribe({
      next: (account) => {
        this.account.set(account);
        this.loading.set(false);
        if (account.isGenerated) {
          this.discountAmount.set(account.discountAmount);
          this.discountLabel.set(account.discountLabel ?? '');
        }
      },
      error: () => {
        this.error.set('Could not load the table account.');
        this.loading.set(false);
      },
    });
  }

  applyDiscount(): void {
    this.load(this.tableSessionId());
  }

  generateCheck(): void {
    this.generating.set(true);
    this.error.set(null);
    this.tableAccountApi.generateCheck(this.tableSessionId(), this.discountAmount(), this.discountLabel() || null).subscribe({
      next: (account) => {
        this.generating.set(false);
        this.account.set(account);
        this.generated.emit();
      },
      error: (err) => {
        this.generating.set(false);
        this.error.set(err.error?.title ?? 'Could not generate the check.');
      },
    });
  }

  print(): void {
    window.print();
  }

  close(): void {
    this.closed.emit();
  }
}
