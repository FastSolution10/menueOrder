import { Component, effect, inject, input, output, signal } from '@angular/core';
import { TableSessionDetail } from '../../../core/models/table-session.model';
import { PaymentMethod, PaymentSummary } from '../../../core/models/payment.model';
import { PaymentApiService } from '../../../core/services/payment-api.service';

@Component({
  selector: 'app-payment-collection-dialog',
  imports: [],
  templateUrl: './payment-collection-dialog.html',
  styleUrl: './payment-collection-dialog.scss',
})
export class PaymentCollectionDialog {
  private readonly paymentApi = inject(PaymentApiService);

  readonly tableSessionId = input.required<string>();
  readonly customerSessions = input<TableSessionDetail['customerSessions']>([]);

  readonly closed = output<void>();
  readonly tableClosed = output<void>();

  readonly summary = signal<PaymentSummary | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly closing = signal(false);
  readonly adding = signal(false);

  readonly amount = signal(0);
  readonly method = signal<PaymentMethod>('Cash');
  readonly reference = signal('');
  readonly customerSessionId = signal('');

  readonly methods: PaymentMethod[] = ['Cash', 'InstaPay', 'Wallet', 'Card', 'Other'];

  constructor() {
    effect(() => {
      const tableSessionId = this.tableSessionId();
      this.load(tableSessionId);
    });
  }

  load(tableSessionId: string): void {
    this.loading.set(true);
    this.paymentApi.getPayments(tableSessionId).subscribe({
      next: (summary) => {
        this.summary.set(summary);
        this.loading.set(false);
        if (this.amount() === 0) {
          this.amount.set(summary.remaining);
        }
      },
      error: () => {
        this.error.set('Could not load payments.');
        this.loading.set(false);
      },
    });
  }

  addPayment(): void {
    if (this.amount() <= 0) {
      return;
    }
    this.adding.set(true);
    this.error.set(null);
    this.paymentApi
      .addPayment(this.tableSessionId(), this.amount(), this.method(), this.reference() || null, this.customerSessionId() || null)
      .subscribe({
        next: (summary) => {
          this.adding.set(false);
          this.summary.set(summary);
          this.amount.set(summary.remaining);
          this.reference.set('');
        },
        error: (err) => {
          this.adding.set(false);
          this.error.set(err.error?.title ?? 'Could not record this payment.');
        },
      });
  }

  confirmPayment(paymentId: string): void {
    this.paymentApi.confirmPayment(paymentId).subscribe({ next: (summary) => this.summary.set(summary) });
  }

  closeTable(): void {
    this.closing.set(true);
    this.error.set(null);
    this.paymentApi.closeTable(this.tableSessionId()).subscribe({
      next: () => {
        this.closing.set(false);
        this.tableClosed.emit();
      },
      error: (err) => {
        this.closing.set(false);
        this.error.set(err.error?.title ?? 'Could not close this table.');
      },
    });
  }

  close(): void {
    this.closed.emit();
  }
}
