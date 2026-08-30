import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { RestaurantTable, TableStatus } from '../models/table.model';

@Injectable({ providedIn: 'root' })
export class TableApiService {
  private readonly http = inject(HttpClient);
  private readonly branchesUrl = `${environment.apiUrl}/v1/branches`;

  getAllForBranch(branchId: string): Observable<RestaurantTable[]> {
    return this.http.get<RestaurantTable[]>(`${this.branchesUrl}/${branchId}/tables`);
  }

  generate(branchId: string, count: number, startingNumber: number | null): Observable<RestaurantTable[]> {
    return this.http.post<RestaurantTable[]>(`${this.branchesUrl}/${branchId}/tables/generate`, {
      count,
      startingNumber,
    });
  }

  createSingle(branchId: string, tableNumber: number | null): Observable<RestaurantTable> {
    return this.http.post<RestaurantTable>(`${this.branchesUrl}/${branchId}/tables`, { tableNumber });
  }

  regenerateQr(branchId: string, id: string): Observable<RestaurantTable> {
    return this.http.post<RestaurantTable>(`${this.branchesUrl}/${branchId}/tables/${id}/regenerate-qr`, {});
  }

  setStatus(branchId: string, id: string, status: TableStatus): Observable<RestaurantTable> {
    return this.http.patch<RestaurantTable>(`${this.branchesUrl}/${branchId}/tables/${id}/status`, { status });
  }

  delete(branchId: string, id: string): Observable<void> {
    return this.http.delete<void>(`${this.branchesUrl}/${branchId}/tables/${id}`);
  }
}
