import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Station, StationOutputMode } from '../models/staff.model';

@Injectable({ providedIn: 'root' })
export class StationApiService {
  private readonly http = inject(HttpClient);
  private readonly branchesUrl = `${environment.apiUrl}/v1/branches`;
  private readonly stationsUrl = `${environment.apiUrl}/v1/stations`;

  getAllForBranch(branchId: string): Observable<Station[]> {
    return this.http.get<Station[]>(`${this.branchesUrl}/${branchId}/stations`);
  }

  create(branchId: string, name: string, outputMode: StationOutputMode = 'Kds'): Observable<Station> {
    return this.http.post<Station>(`${this.branchesUrl}/${branchId}/stations`, { name, outputMode });
  }

  update(id: string, name: string, outputMode: StationOutputMode): Observable<Station> {
    return this.http.put<Station>(`${this.stationsUrl}/${id}`, { name, outputMode });
  }
}
