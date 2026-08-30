import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ScanResult, TableSessionDetail, TableSessionSummary } from '../models/table-session.model';

export interface ScanPayload {
  qrToken: string;
  latitude: number | null;
  longitude: number | null;
  existingCustomerSessionToken: string | null;
}

@Injectable({ providedIn: 'root' })
export class SessionApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  scan(payload: ScanPayload): Observable<ScanResult> {
    return this.http.post<ScanResult>(`${this.base}/scan`, payload);
  }

  getCustomerSession(token: string): Observable<ScanResult> {
    return this.http.get<ScanResult>(`${this.base}/customer-sessions/${token}`);
  }

  getTableSessionsByBranch(branchId: string): Observable<TableSessionSummary[]> {
    return this.http.get<TableSessionSummary[]>(`${this.base}/branches/${branchId}/table-sessions`);
  }

  getTableSessionById(id: string): Observable<TableSessionDetail> {
    return this.http.get<TableSessionDetail>(`${this.base}/table-sessions/${id}`);
  }

  createManualSession(branchId: string, tableId: string): Observable<ScanResult> {
    return this.http.post<ScanResult>(`${this.base}/branches/${branchId}/tables/${tableId}/manual-session`, {});
  }
}
