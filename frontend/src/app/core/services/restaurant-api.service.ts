import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult, Restaurant, RestaurantPayload } from '../models/restaurant.model';

@Injectable({ providedIn: 'root' })
export class RestaurantApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/v1/restaurants`;

  getAll(page = 1, pageSize = 100): Observable<PagedResult<Restaurant>> {
    return this.http.get<PagedResult<Restaurant>>(this.baseUrl, { params: { page, pageSize } });
  }

  getById(id: string): Observable<Restaurant> {
    return this.http.get<Restaurant>(`${this.baseUrl}/${id}`);
  }

  create(payload: RestaurantPayload): Observable<Restaurant> {
    return this.http.post<Restaurant>(this.baseUrl, payload);
  }

  update(id: string, payload: RestaurantPayload): Observable<Restaurant> {
    return this.http.put<Restaurant>(`${this.baseUrl}/${id}`, payload);
  }
}
