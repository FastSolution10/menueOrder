import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthResult, LoginPayload, Role, StaffUser } from '../models/staff.model';

const STORAGE_KEY = 'menueorder.staff.auth';

interface StoredAuth {
  token: string;
  user: StaffUser;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/v1/auth`;

  private readonly state = signal<StoredAuth | null>(this.readStoredAuth());

  readonly currentUser = computed(() => this.state()?.user ?? null);
  readonly token = computed(() => this.state()?.token ?? null);
  readonly isAuthenticated = computed(() => !!this.state());
  readonly roles = computed<Role[]>(() => {
    const user = this.currentUser();
    return user ? Array.from(new Set(user.assignments.map((a) => a.role))) : [];
  });

  login(payload: LoginPayload): Observable<AuthResult> {
    return this.http.post<AuthResult>(`${this.baseUrl}/login`, payload).pipe(
      tap((result) => {
        const stored: StoredAuth = { token: result.accessToken, user: result.user };
        this.state.set(stored);
        localStorage.setItem(STORAGE_KEY, JSON.stringify(stored));
      }),
    );
  }

  logout(): void {
    this.state.set(null);
    localStorage.removeItem(STORAGE_KEY);
  }

  hasRole(role: Role): boolean {
    return this.roles().includes(role);
  }

  private readStoredAuth(): StoredAuth | null {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      return raw ? (JSON.parse(raw) as StoredAuth) : null;
    } catch {
      return null;
    }
  }
}
