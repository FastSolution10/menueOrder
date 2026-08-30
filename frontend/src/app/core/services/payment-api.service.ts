import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Payment, PaymentMethod, PaymentSummary, Receipt } from '../models/payment.model';

@Injectable({ providedIn: 'root' })
export class PaymentApiService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/v1`;

  getPayments(tableSessionId: string): Observable<PaymentSummary> {
    return this.http.get<PaymentSummary>(`${this.base}/table-sessions/${tableSessionId}/payments`);
  }

  addPayment(
    tableSessionId: string,
    amount: number,
    method: PaymentMethod,
    reference: string | null,
    customerSessionId: string | null,
  ): Observable<PaymentSummary> {
    return this.http.post<PaymentSummary>(`${this.base}/table-sessions/${tableSessionId}/payments`, {
      amount,
      method,
      reference,
      customerSessionId,
    });
  }

  confirmPayment(paymentId: string): Observable<PaymentSummary> {
    return this.http.post<PaymentSummary>(`${this.base}/payments/${paymentId}/confirm`, {});
  }

  closeTable(tableSessionId: string): Observable<Receipt> {
    return this.http.post<Receipt>(`${this.base}/table-sessions/${tableSessionId}/close`, {});
  }

  requestCustomerPayment(token: string, method: PaymentMethod): Observable<Payment> {
    return this.http.post<Payment>(`${this.base}/customer-sessions/${token}/pay`, { method });
  }
}
