import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { BranchMenu, CartLinePayload, Order } from '../models/order.model';

@Injectable({ providedIn: 'root' })
export class OrderApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getPublicMenu(branchId: string): Observable<BranchMenu> {
    return this.http.get<BranchMenu>(`${this.base}/branches/${branchId}/public-menu`);
  }

  submitOrder(customerSessionToken: string, lines: CartLinePayload[], latitude: number | null, longitude: number | null): Observable<Order> {
    return this.http.post<Order>(`${this.base}/orders`, { customerSessionToken, lines, latitude, longitude });
  }

  getMyOrders(token: string): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.base}/customer-sessions/${token}/orders`);
  }

  submitManualOrder(customerSessionId: string, lines: CartLinePayload[]): Observable<Order> {
    return this.http.post<Order>(`${this.base}/customer-sessions/${customerSessionId}/manual-order`, { lines });
  }
}
