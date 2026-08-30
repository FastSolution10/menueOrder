import { Component, OnDestroy, effect, inject, input, signal } from '@angular/core';
import { TableSessionDetail, TableSessionSummary } from '../../../core/models/table-session.model';
import { OrderItem } from '../../../core/models/order.model';
import { ApprovalApiService } from '../../../core/services/approval-api.service';
import { SessionApiService } from '../../../core/services/session-api.service';
import { TableApiService } from '../../../core/services/table-api.service';
import { RestaurantTable } from '../../../core/models/table.model';
import { ManualOrderDialog } from '../../ordering/manual-order-dialog/manual-order-dialog';
import { PaymentCollectionDialog } from '../../payments/payment-collection-dialog/payment-collection-dialog';
import { TableAccountDialog } from '../../table-account/table-account-dialog/table-account-dialog';
import { RealtimeService } from '../../../core/services/realtime.service';

const POLL_INTERVAL_MS = 15000;

@Component({
  selector: 'app-table-session-monitor',
  imports: [ManualOrderDialog, TableAccountDialog, PaymentCollectionDialog],
  templateUrl: './table-session-monitor.html',
  styleUrl: './table-session-monitor.scss',
})
export class TableSessionMonitor implements OnDestroy {
  private readonly sessionApi = inject(SessionApiService);
  private readonly tableApi = inject(TableApiService);
  private readonly approvalApi = inject(ApprovalApiService);
  private readonly realtime = inject(RealtimeService);
  private pollHandle: ReturnType<typeof setInterval> | null = null;
  private readonly onLiveUpdate = () => this.load(this.branchId(), true);

  readonly branchId = input.required<string>();

  readonly sessions = signal<TableSessionSummary[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly selectedSessionId = signal<string | null>(null);
  readonly detail = signal<TableSessionDetail | null>(null);

  readonly availableTables = signal<RestaurantTable[]>([]);
  readonly startingManualFor = signal<string | null>(null);
  readonly manualResultLabel = signal<string | null>(null);

  readonly manualOrderFor = signal<{ id: string; label: string } | null>(null);
  readonly servingId = signal<string | null>(null);
  readonly actioningItemId = signal<string | null>(null);
  readonly cancellingItemId = signal<string | null>(null);
  readonly cancelReason = signal('');
  readonly accountFor = signal<string | null>(null);
  readonly paymentsFor = signal<string | null>(null);

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
      this.loadAvailableTables(branchId);
      this.stopPolling();
      this.pollHandle = setInterval(() => this.load(branchId, true), POLL_INTERVAL_MS);
      this.realtime.joinBranch(branchId);
    });

    this.realtime.on('OrderSubmitted', this.onLiveUpdate);
    this.realtime.on('PaymentRecorded', this.onLiveUpdate);
    this.realtime.on('TableClosed', this.onLiveUpdate);
  }

  ngOnDestroy(): void {
    this.stopPolling();
    this.realtime.off('OrderSubmitted', this.onLiveUpdate);
    this.realtime.off('PaymentRecorded', this.onLiveUpdate);
    this.realtime.off('TableClosed', this.onLiveUpdate);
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
    this.sessionApi.getTableSessionsByBranch(branchId).subscribe({
      next: (sessions) => {
        this.sessions.set(sessions);
        this.loading.set(false);
        const selected = this.selectedSessionId();
        if (selected) {
          this.loadDetail(selected);
        }
      },
      error: () => {
        this.error.set('Could not load table sessions.');
        this.loading.set(false);
      },
    });
  }

  loadAvailableTables(branchId: string): void {
    this.tableApi.getAllForBranch(branchId).subscribe({
      next: (tables) => this.availableTables.set(tables.filter((t) => t.status === 'Available' || t.status === 'Occupied')),
    });
  }

  selectSession(session: TableSessionSummary): void {
    this.selectedSessionId.set(session.id);
    this.loadDetail(session.id);
  }

  loadDetail(sessionId: string): void {
    this.sessionApi.getTableSessionById(sessionId).subscribe({ next: (detail) => this.detail.set(detail) });
  }

  closeDetail(): void {
    this.selectedSessionId.set(null);
    this.detail.set(null);
  }

  elapsed(startedAt: string): string {
    const minutes = Math.max(0, Math.floor((Date.now() - new Date(startedAt).getTime()) / 60000));
    if (minutes < 60) {
      return `${minutes}m`;
    }
    return `${Math.floor(minutes / 60)}h ${minutes % 60}m`;
  }

  startManualSession(table: RestaurantTable): void {
    this.startingManualFor.set(table.id);
    this.manualResultLabel.set(null);
    this.sessionApi.createManualSession(this.branchId(), table.id).subscribe({
      next: (result) => {
        this.startingManualFor.set(null);
        this.manualResultLabel.set(`Started session ${result.customerSessionLabel} for Table ${result.tableNumber}.`);
        this.load(this.branchId());
      },
      error: () => this.startingManualFor.set(null),
    });
  }

  openManualOrder(customerSessionId: string, label: string): void {
    this.manualOrderFor.set({ id: customerSessionId, label });
  }

  closeManualOrder(): void {
    this.manualOrderFor.set(null);
  }

  onManualOrderSubmitted(): void {
    this.manualOrderFor.set(null);
    const selected = this.selectedSessionId();
    if (selected) {
      this.loadDetail(selected);
    }
  }

  markServed(item: OrderItem): void {
    this.servingId.set(item.id);
    this.approvalApi.markServed(item.id).subscribe({
      next: () => {
        this.servingId.set(null);
        const selected = this.selectedSessionId();
        if (selected) {
          this.loadDetail(selected);
        }
      },
      error: () => this.servingId.set(null),
    });
  }

  canModifyQuantity(item: OrderItem): boolean {
    return item.status === 'PendingApproval' || item.status === 'Approved';
  }

  canCancel(item: OrderItem): boolean {
    return item.status !== 'Rejected' && item.status !== 'Cancelled';
  }

  changeQuantity(item: OrderItem, delta: number): void {
    const newQuantity = item.quantity + delta;
    if (newQuantity < 1) {
      return;
    }
    this.actioningItemId.set(item.id);
    this.approvalApi.modifyQuantity(item.id, newQuantity).subscribe({
      next: () => {
        this.actioningItemId.set(null);
        this.refreshDetail();
      },
      error: (err) => {
        this.actioningItemId.set(null);
        alert(err.error?.title ?? 'Could not change the quantity.');
      },
    });
  }

  startCancel(item: OrderItem): void {
    this.cancellingItemId.set(item.id);
    this.cancelReason.set('');
  }

  cancelCancel(): void {
    this.cancellingItemId.set(null);
  }

  confirmCancel(item: OrderItem): void {
    const reasonNeeded = item.status !== 'PendingApproval' && item.status !== 'Approved';
    if (reasonNeeded && !this.cancelReason().trim()) {
      alert('A reason is required to cancel an item that is already being prepared or later.');
      return;
    }
    this.actioningItemId.set(item.id);
    this.approvalApi.cancel(item.id, this.cancelReason().trim() || null).subscribe({
      next: () => {
        this.actioningItemId.set(null);
        this.cancellingItemId.set(null);
        this.refreshDetail();
      },
      error: (err) => {
        this.actioningItemId.set(null);
        alert(err.error?.title ?? 'Could not cancel this item.');
      },
    });
  }

  private refreshDetail(): void {
    const selected = this.selectedSessionId();
    if (selected) {
      this.loadDetail(selected);
    }
  }

  openAccount(sessionId: string): void {
    this.accountFor.set(sessionId);
  }

  closeAccount(): void {
    this.accountFor.set(null);
  }

  onCheckGenerated(): void {
    this.load(this.branchId());
  }

  openPayments(sessionId: string): void {
    this.paymentsFor.set(sessionId);
  }

  closePayments(): void {
    this.paymentsFor.set(null);
  }

  onTableClosed(): void {
    this.paymentsFor.set(null);
    this.closeDetail();
    this.load(this.branchId());
  }
}
