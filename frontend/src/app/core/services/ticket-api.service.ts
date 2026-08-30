import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Ticket } from '../models/ticket.model';

@Injectable({ providedIn: 'root' })
export class TicketApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getByStation(stationId: string): Observable<Ticket[]> {
    return this.http.get<Ticket[]>(`${this.base}/stations/${stationId}/tickets`);
  }

  startPreparing(ticketId: string): Observable<Ticket> {
    return this.http.post<Ticket>(`${this.base}/tickets/${ticketId}/start-preparing`, {});
  }

  markReady(ticketId: string): Observable<Ticket> {
    return this.http.post<Ticket>(`${this.base}/tickets/${ticketId}/mark-ready`, {});
  }
}
