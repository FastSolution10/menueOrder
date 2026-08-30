import { Component, OnDestroy, computed, effect, inject, signal } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { TicketApiService } from '../../../core/services/ticket-api.service';
import { RealtimeService } from '../../../core/services/realtime.service';
import { Ticket } from '../../../core/models/ticket.model';

const POLL_INTERVAL_MS = 8000;

@Component({
  selector: 'app-kitchen-board',
  imports: [],
  templateUrl: './kitchen-board.html',
  styleUrl: './kitchen-board.scss',
})
export class KitchenBoard implements OnDestroy {
  private readonly auth = inject(AuthService);
  private readonly ticketApi = inject(TicketApiService);
  private readonly realtime = inject(RealtimeService);
  private pollHandle: ReturnType<typeof setInterval> | null = null;
  private readonly onLiveUpdate = () => {
    const stationId = this.selectedStationId();
    if (stationId) {
      this.load(stationId, true);
    }
  };

  readonly stations = computed(() => {
    const user = this.auth.currentUser();
    const assignment = user?.assignments.find((a) => a.role === 'Kitchen');
    if (!assignment) {
      return [];
    }
    return assignment.stationIds.map((id, i) => ({ id, name: assignment.stationNames[i] ?? 'Station' }));
  });

  readonly selectedStationId = signal<string | null>(null);
  readonly tickets = signal<Ticket[]>([]);
  readonly loading = signal(true);
  readonly actioningId = signal<string | null>(null);

  readonly newTickets = computed(() => this.tickets().filter((t) => t.status === 'New'));
  readonly preparingTickets = computed(() => this.tickets().filter((t) => t.status === 'Preparing'));
  readonly readyTickets = computed(() => this.tickets().filter((t) => t.status === 'Ready'));

  constructor() {
    effect(() => {
      const stations = this.stations();
      if (stations.length > 0 && !this.selectedStationId()) {
        this.selectedStationId.set(stations[0].id);
      }
    });

    effect(() => {
      const stationId = this.selectedStationId();
      this.stopPolling();
      if (!stationId) {
        this.loading.set(false);
        return;
      }
      this.load(stationId);
      this.pollHandle = setInterval(() => this.load(stationId, true), POLL_INTERVAL_MS);
      this.realtime.joinStation(stationId);
    });

    this.realtime.on('TicketCreated', this.onLiveUpdate);
    this.realtime.on('TicketReady', this.onLiveUpdate);
    this.realtime.on('TicketPreparing', this.onLiveUpdate);
  }

  ngOnDestroy(): void {
    this.stopPolling();
    this.realtime.off('TicketCreated', this.onLiveUpdate);
    this.realtime.off('TicketReady', this.onLiveUpdate);
    this.realtime.off('TicketPreparing', this.onLiveUpdate);
  }

  private stopPolling(): void {
    if (this.pollHandle) {
      clearInterval(this.pollHandle);
      this.pollHandle = null;
    }
  }

  selectStation(id: string): void {
    this.selectedStationId.set(id);
  }

  load(stationId: string, silent = false): void {
    if (!silent) {
      this.loading.set(true);
    }
    this.ticketApi.getByStation(stationId).subscribe({
      next: (tickets) => {
        this.tickets.set(tickets);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  startPreparing(ticket: Ticket): void {
    this.actioningId.set(ticket.id);
    this.ticketApi.startPreparing(ticket.id).subscribe({
      next: (updated) => {
        this.actioningId.set(null);
        this.replaceTicket(updated);
      },
      error: () => this.actioningId.set(null),
    });
  }

  markReady(ticket: Ticket): void {
    this.actioningId.set(ticket.id);
    this.ticketApi.markReady(ticket.id).subscribe({
      next: (updated) => {
        this.actioningId.set(null);
        this.replaceTicket(updated);
      },
      error: () => this.actioningId.set(null),
    });
  }

  elapsed(createdAt: string): string {
    const minutes = Math.max(0, Math.floor((Date.now() - new Date(createdAt).getTime()) / 60000));
    return `${minutes}m`;
  }

  private replaceTicket(updated: Ticket): void {
    this.tickets.update((list) => list.map((t) => (t.id === updated.id ? updated : t)));
  }
}
