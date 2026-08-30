import { Component, effect, inject, input, signal } from '@angular/core';
import { ScanResult } from '../../../core/models/table-session.model';
import { SessionApiService } from '../../../core/services/session-api.service';
import { CustomerOrdering } from '../../ordering/customer-ordering/customer-ordering';

type ScanPhase = 'checking' | 'choice' | 'error' | 'success';

@Component({
  selector: 'app-scan-landing',
  imports: [CustomerOrdering],
  templateUrl: './scan-landing.html',
  styleUrl: './scan-landing.scss',
})
export class ScanLanding {
  private readonly sessionApi = inject(SessionApiService);

  readonly token = input.required<string>();

  readonly phase = signal<ScanPhase>('checking');
  readonly errorMessage = signal('');
  readonly result = signal<ScanResult | null>(null);
  readonly storedToken = signal<string | null>(null);

  constructor() {
    effect(() => {
      const token = this.token();
      let stored: string | null = null;
      try {
        stored = localStorage.getItem(this.storageKey(token));
      } catch {
        stored = null;
      }
      if (stored) {
        this.storedToken.set(stored);
        this.phase.set('choice');
      } else {
        this.startScan(null);
      }
    });
  }

  continuePrevious(): void {
    this.startScan(this.storedToken());
  }

  joinNew(): void {
    this.startScan(null);
  }

  private startScan(existingToken: string | null): void {
    this.phase.set('checking');
    if (!navigator.geolocation) {
      this.submitScan(existingToken, null, null);
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (position) => this.submitScan(existingToken, position.coords.latitude, position.coords.longitude),
      () => this.submitScan(existingToken, null, null),
      { timeout: 10000 },
    );
  }

  private submitScan(existingToken: string | null, latitude: number | null, longitude: number | null): void {
    this.sessionApi.scan({ qrToken: this.token(), latitude, longitude, existingCustomerSessionToken: existingToken }).subscribe({
      next: (result) => {
        try {
          localStorage.setItem(this.storageKey(this.token()), result.customerSessionToken);
        } catch {
          // Private browsing / storage blocked — session still works for this page load.
        }
        this.result.set(result);
        this.phase.set('success');
      },
      error: (err) => {
        this.errorMessage.set(err.error?.title ?? 'Something went wrong. Please ask a Captain for help.');
        this.phase.set('error');
      },
    });
  }

  private storageKey(token: string): string {
    return `menueorder.customerSession.${token}`;
  }
}
