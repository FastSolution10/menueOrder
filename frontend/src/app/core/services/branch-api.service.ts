import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Branch, BranchPayload, BranchStatus, PagedResult } from '../models/restaurant.model';

@Injectable({ providedIn: 'root' })
export class BranchApiService {
  private readonly http = inject(HttpClient);
  private readonly restaurantsUrl = `${environment.apiUrl}/v1/restaurants`;
  private readonly branchesUrl = `${environment.apiUrl}/v1/branches`;

  getAllForRestaurant(restaurantId: string, page = 1, pageSize = 100): Observable<PagedResult<Branch>> {
    return this.http.get<PagedResult<Branch>>(`${this.restaurantsUrl}/${restaurantId}/branches`, {
      params: { page, pageSize },
    });
  }

  getById(id: string): Observable<Branch> {
    return this.http.get<Branch>(`${this.branchesUrl}/${id}`);
  }

  create(restaurantId: string, payload: BranchPayload): Observable<Branch> {
    return this.http.post<Branch>(`${this.restaurantsUrl}/${restaurantId}/branches`, payload);
  }

  update(id: string, payload: BranchPayload): Observable<Branch> {
    return this.http.put<Branch>(`${this.branchesUrl}/${id}`, payload);
  }

  setStatus(id: string, status: BranchStatus): Observable<Branch> {
    return this.http.patch<Branch>(`${this.branchesUrl}/${id}/status`, { status });
  }
}
