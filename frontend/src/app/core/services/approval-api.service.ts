import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApprovalQueueItem } from '../models/approval.model';
import { OrderItem } from '../models/order.model';

@Injectable({ providedIn: 'root' })
export class ApprovalApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getQueue(branchId: string, tableId?: string): Observable<ApprovalQueueItem[]> {
    const params: Record<string, string> = tableId ? { tableId } : {};
    return this.http.get<ApprovalQueueItem[]>(`${this.base}/branches/${branchId}/approval-queue`, { params });
  }

  approve(orderItemId: string): Observable<OrderItem> {
    return this.http.post<OrderItem>(`${this.base}/order-items/${orderItemId}/approve`, {});
  }

  reject(orderItemId: string, reason: string): Observable<OrderItem> {
    return this.http.post<OrderItem>(`${this.base}/order-items/${orderItemId}/reject`, { reason });
  }

  approveAllForTable(tableId: string): Observable<OrderItem[]> {
    return this.http.post<OrderItem[]>(`${this.base}/tables/${tableId}/approve-all`, {});
  }

  markServed(orderItemId: string): Observable<OrderItem> {
    return this.http.post<OrderItem>(`${this.base}/order-items/${orderItemId}/serve`, {});
  }

  modifyQuantity(orderItemId: string, quantity: number): Observable<OrderItem> {
    return this.http.post<OrderItem>(`${this.base}/order-items/${orderItemId}/quantity`, { quantity });
  }

  cancel(orderItemId: string, reason: string | null): Observable<OrderItem> {
    return this.http.post<OrderItem>(`${this.base}/order-items/${orderItemId}/cancel`, { reason });
  }
}
