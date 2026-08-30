import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MyCheck, TableAccount } from '../models/table-account.model';

@Injectable({ providedIn: 'root' })
export class TableAccountApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getAccount(tableSessionId: string, discountAmount: number, discountLabel: string | null): Observable<TableAccount> {
    const params: Record<string, string> = { discountAmount: String(discountAmount) };
    if (discountLabel) {
      params['discountLabel'] = discountLabel;
    }
    return this.http.get<TableAccount>(`${this.base}/table-sessions/${tableSessionId}/account`, { params });
  }

  generateCheck(tableSessionId: string, discountAmount: number, discountLabel: string | null): Observable<TableAccount> {
    return this.http.post<TableAccount>(`${this.base}/table-sessions/${tableSessionId}/generate-check`, { discountAmount, discountLabel });
  }

  getMyCheck(token: string): Observable<MyCheck> {
    return this.http.get<MyCheck>(`${this.base}/customer-sessions/${token}/check`);
  }
}
