import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Station } from '../models/staff.model';

@Injectable({ providedIn: 'root' })
export class StationApiService {
  private readonly http = inject(HttpClient);
  private readonly branchesUrl = `${environment.apiUrl}/v1/branches`;

  getAllForBranch(branchId: string): Observable<Station[]> {
    return this.http.get<Station[]>(`${this.branchesUrl}/${branchId}/stations`);
  }

  create(branchId: string, name: string): Observable<Station> {
    return this.http.post<Station>(`${this.branchesUrl}/${branchId}/stations`, { name });
  }
}
