import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuditLogEntry } from '../models/audit-log.model';

export interface AuditLogFilters {
  from?: string;
  to?: string;
  action?: string;
  tableId?: string;
}

@Injectable({ providedIn: 'root' })
export class AuditLogApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getLog(branchId: string, filters: AuditLogFilters): Observable<AuditLogEntry[]> {
    const params: Record<string, string> = {};
    if (filters.from) {
      params['from'] = filters.from;
    }
    if (filters.to) {
      params['to'] = filters.to;
    }
    if (filters.action) {
      params['action'] = filters.action;
    }
    if (filters.tableId) {
      params['tableId'] = filters.tableId;
    }
    return this.http.get<AuditLogEntry[]>(`${this.base}/branches/${branchId}/audit-log`, { params });
  }
}
