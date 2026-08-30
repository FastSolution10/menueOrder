import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateOwnerPayload,
  CreateStaffUserPayload,
  PagedResult,
  StaffStatus,
  StaffUser,
  UpdateStaffUserRolesPayload,
} from '../models/staff.model';

@Injectable({ providedIn: 'root' })
export class StaffApiService {
  private readonly http = inject(HttpClient);
  private readonly restaurantsUrl = `${environment.apiUrl}/v1/restaurants`;
  private readonly staffUsersUrl = `${environment.apiUrl}/v1/staff-users`;

  getAllForRestaurant(restaurantId: string, branchId?: string, page = 1, pageSize = 100): Observable<PagedResult<StaffUser>> {
    const params: Record<string, string | number> = { page, pageSize };
    if (branchId) {
      params['branchId'] = branchId;
    }
    return this.http.get<PagedResult<StaffUser>>(`${this.restaurantsUrl}/${restaurantId}/staff-users`, { params });
  }

  getById(id: string): Observable<StaffUser> {
    return this.http.get<StaffUser>(`${this.staffUsersUrl}/${id}`);
  }

  create(restaurantId: string, payload: CreateStaffUserPayload): Observable<StaffUser> {
    return this.http.post<StaffUser>(`${this.restaurantsUrl}/${restaurantId}/staff-users`, payload);
  }

  updateRoles(id: string, payload: UpdateStaffUserRolesPayload): Observable<StaffUser> {
    return this.http.put<StaffUser>(`${this.staffUsersUrl}/${id}/roles`, payload);
  }

  setStatus(id: string, status: StaffStatus): Observable<StaffUser> {
    return this.http.patch<StaffUser>(`${this.staffUsersUrl}/${id}/status`, { status });
  }

  resetPassword(id: string): Observable<StaffUser> {
    return this.http.post<StaffUser>(`${this.staffUsersUrl}/${id}/reset-password`, {});
  }

  createOwner(restaurantId: string, payload: CreateOwnerPayload): Observable<StaffUser> {
    return this.http.post<StaffUser>(`${this.restaurantsUrl}/${restaurantId}/owner`, payload);
  }
}
