import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Receipt, ReceiptDetail } from '../models/receipt.model';

@Injectable({ providedIn: 'root' })
export class ReceiptApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getByBranch(branchId: string, date: string | null): Observable<Receipt[]> {
    const params: Record<string, string> = date ? { date } : {};
    return this.http.get<Receipt[]>(`${this.base}/branches/${branchId}/receipts`, { params });
  }

  getById(id: string): Observable<ReceiptDetail> {
    return this.http.get<ReceiptDetail>(`${this.base}/receipts/${id}`);
  }
}
