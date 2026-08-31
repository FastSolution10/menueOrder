import { Component, effect, inject, input, signal } from '@angular/core';
import { Receipt, ReceiptDetail } from '../../../core/models/receipt.model';
import { ReceiptApiService } from '../../../core/services/receipt-api.service';

function todayIso(): string {
  const now = new Date();
  return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(now.getDate()).padStart(2, '0')}`;
}

@Component({
  selector: 'app-table-history',
  imports: [],
  templateUrl: './table-history.html',
  styleUrl: './table-history.scss',
})
export class TableHistory {
  private readonly receiptApi = inject(ReceiptApiService);

  readonly branchId = input.required<string>();

  readonly date = signal(todayIso());
  readonly receipts = signal<Receipt[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly selectedReceipt = signal<ReceiptDetail | null>(null);
  readonly loadingDetail = signal(false);

  readonly totalForDay = () => this.receipts().reduce((sum, r) => sum + r.grandTotal, 0);

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
    });
  }

  load(branchId: string): void {
    this.loading.set(true);
    this.error.set(null);
    this.receiptApi.getByBranch(branchId, this.date()).subscribe({
      next: (receipts) => {
        this.receipts.set(receipts);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load table history.');
        this.loading.set(false);
      },
    });
  }

  onDateChange(value: string): void {
    this.date.set(value);
    this.load(this.branchId());
  }

  openDetail(receipt: Receipt): void {
    this.loadingDetail.set(true);
    this.receiptApi.getById(receipt.id).subscribe({
      next: (detail) => {
        this.selectedReceipt.set(detail);
        this.loadingDetail.set(false);
      },
      error: () => this.loadingDetail.set(false),
    });
  }

  closeDetail(): void {
    this.selectedReceipt.set(null);
  }

  formatTime(iso: string): string {
    return iso.replace('T', ' ').slice(0, 16);
  }
}
