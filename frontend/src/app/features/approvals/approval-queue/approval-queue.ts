import { Component, OnDestroy, computed, effect, inject, input, signal } from '@angular/core';
import { ApprovalApiService } from '../../../core/services/approval-api.service';
import { RealtimeService } from '../../../core/services/realtime.service';
import { ApprovalQueueItem, REJECTION_REASONS } from '../../../core/models/approval.model';

const POLL_INTERVAL_MS = 10000;

interface TableGroup {
  tableId: string;
  tableNumber: number;
  customerSessions: { label: string; items: ApprovalQueueItem[] }[];
}

@Component({
  selector: 'app-approval-queue',
  imports: [],
  templateUrl: './approval-queue.html',
  styleUrl: './approval-queue.scss',
})
export class ApprovalQueue implements OnDestroy {
  private readonly approvalApi = inject(ApprovalApiService);
  private readonly realtime = inject(RealtimeService);
  private pollHandle: ReturnType<typeof setInterval> | null = null;
  private readonly onOrderSubmitted = () => this.load(this.branchId(), true);

  readonly branchId = input.required<string>();

  readonly items = signal<ApprovalQueueItem[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly actioningId = signal<string | null>(null);
  readonly rejectingId = signal<string | null>(null);

  readonly reasons = REJECTION_REASONS;

  readonly tableGroups = computed<TableGroup[]>(() => {
    const byTable = new Map<string, ApprovalQueueItem[]>();
    for (const item of this.items()) {
      const list = byTable.get(item.tableId) ?? [];
      list.push(item);
      byTable.set(item.tableId, list);
    }
    return Array.from(byTable.entries())
      .map(([tableId, items]) => {
        const byCustomer = new Map<string, ApprovalQueueItem[]>();
        for (const item of items) {
          const list = byCustomer.get(item.customerSessionLabel) ?? [];
          list.push(item);
          byCustomer.set(item.customerSessionLabel, list);
        }
        return {
          tableId,
          tableNumber: items[0].tableNumber,
          customerSessions: Array.from(byCustomer.entries()).map(([label, items]) => ({ label, items })),
        };
      })
      .sort((a, b) => a.tableNumber - b.tableNumber);
  });

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
      this.stopPolling();
      this.pollHandle = setInterval(() => this.load(branchId, true), POLL_INTERVAL_MS);
      this.realtime.joinBranch(branchId);
    });

    this.realtime.on('OrderSubmitted', this.onOrderSubmitted);
  }

  ngOnDestroy(): void {
    this.stopPolling();
    this.realtime.off('OrderSubmitted', this.onOrderSubmitted);
  }

  private stopPolling(): void {
    if (this.pollHandle) {
      clearInterval(this.pollHandle);
      this.pollHandle = null;
    }
  }

  load(branchId: string, silent = false): void {
    if (!silent) {
      this.loading.set(true);
      this.error.set(null);
    }
    this.approvalApi.getQueue(branchId).subscribe({
      next: (items) => {
        this.items.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load the approval queue.');
        this.loading.set(false);
      },
    });
  }

  approve(item: ApprovalQueueItem): void {
    this.actioningId.set(item.orderItemId);
    this.approvalApi.approve(item.orderItemId).subscribe({
      next: () => {
        this.actioningId.set(null);
        this.items.update((list) => list.filter((i) => i.orderItemId !== item.orderItemId));
      },
      error: () => this.actioningId.set(null),
    });
  }

  approveAllForTable(tableId: string): void {
    this.actioningId.set(tableId);
    this.approvalApi.approveAllForTable(tableId).subscribe({
      next: () => {
        this.actioningId.set(null);
        this.items.update((list) => list.filter((i) => i.tableId !== tableId));
      },
      error: () => this.actioningId.set(null),
    });
  }

  startReject(item: ApprovalQueueItem): void {
    this.rejectingId.set(item.orderItemId);
  }

  cancelReject(): void {
    this.rejectingId.set(null);
  }

  confirmReject(item: ApprovalQueueItem, reason: string): void {
    this.actioningId.set(item.orderItemId);
    this.approvalApi.reject(item.orderItemId, reason).subscribe({
      next: () => {
        this.actioningId.set(null);
        this.rejectingId.set(null);
        this.items.update((list) => list.filter((i) => i.orderItemId !== item.orderItemId));
      },
      error: () => this.actioningId.set(null),
    });
  }

  elapsed(submittedAt: string): string {
    const minutes = Math.max(0, Math.floor((Date.now() - new Date(submittedAt).getTime()) / 60000));
    return minutes < 1 ? 'just now' : `${minutes}m ago`;
  }
}
