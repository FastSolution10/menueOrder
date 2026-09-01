import { CUSTOM_ELEMENTS_SCHEMA, Component, computed, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class Sidebar {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly navItems = [
    { label: 'Restaurants', icon: 'lucide:building-2', link: '/restaurants' },
    { label: 'Kitchen Board', icon: 'lucide:chef-hat', link: '/kitchen' },
    { label: 'Staff Login', icon: 'lucide:log-in', link: '/staff/login' },
  ];

  readonly isAuthenticated = this.auth.isAuthenticated;
  readonly currentUser = this.auth.currentUser;
  readonly primaryRole = computed(() => this.auth.roles()[0] ?? 'Staff');

  logout(): void {
    this.auth.logout();
    this.router.navigateByUrl('/staff/login');
  }
}
