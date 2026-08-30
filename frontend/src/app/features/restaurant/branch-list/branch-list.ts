import { CUSTOM_ELEMENTS_SCHEMA, Component, effect, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Branch, BranchStatus, Restaurant } from '../../../core/models/restaurant.model';
import { BranchApiService } from '../../../core/services/branch-api.service';
import { RestaurantApiService } from '../../../core/services/restaurant-api.service';

@Component({
  selector: 'app-branch-list',
  imports: [RouterLink],
  templateUrl: './branch-list.html',
  styleUrl: './branch-list.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class BranchList {
  private readonly branchApi = inject(BranchApiService);
  private readonly restaurantApi = inject(RestaurantApiService);
  private readonly router = inject(Router);

  readonly restaurantId = input.required<string>();

  readonly restaurant = signal<Restaurant | null>(null);
  readonly branches = signal<Branch[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  constructor() {
    effect(() => {
      const restaurantId = this.restaurantId();
      this.load(restaurantId);
    });
  }

  load(restaurantId: string): void {
    this.loading.set(true);
    this.error.set(null);
    this.restaurantApi.getById(restaurantId).subscribe({
      next: (restaurant) => this.restaurant.set(restaurant),
      error: () => this.restaurant.set(null),
    });
    this.branchApi.getAllForRestaurant(restaurantId).subscribe({
      next: (result) => {
        this.branches.set(result.items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load branches.');
        this.loading.set(false);
      },
    });
  }

  openBranch(branch: Branch): void {
    this.router.navigate(['/restaurants', this.restaurantId(), 'branches', branch.id]);
  }

  toggleStatus(branch: Branch, event: Event): void {
    event.stopPropagation();
    const nextStatus: BranchStatus = branch.status === 'Active' ? 'Inactive' : 'Active';
    this.branchApi.setStatus(branch.id, nextStatus).subscribe({
      next: (updated) => {
        this.branches.update((branches) => branches.map((b) => (b.id === updated.id ? updated : b)));
      },
    });
  }
}
