import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-staff-landing',
  imports: [],
  templateUrl: './staff-landing.html',
  styleUrl: './staff-landing.scss',
})
export class StaffLanding {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly user = this.auth.currentUser;
  readonly primaryRole = computed(() => this.auth.roles()[0] ?? 'Staff');

  logout(): void {
    this.auth.logout();
    this.router.navigateByUrl('/staff/login');
  }
}
