import { CUSTOM_ELEMENTS_SCHEMA, Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Restaurant } from '../../../core/models/restaurant.model';
import { RestaurantApiService } from '../../../core/services/restaurant-api.service';

@Component({
  selector: 'app-restaurant-list',
  imports: [RouterLink],
  templateUrl: './restaurant-list.html',
  styleUrl: './restaurant-list.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class RestaurantList {
  private readonly api = inject(RestaurantApiService);
  private readonly router = inject(Router);

  readonly restaurants = signal<Restaurant[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  constructor() {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.api.getAll().subscribe({
      next: (result) => {
        this.restaurants.set(result.items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load restaurants. Is the API running?');
        this.loading.set(false);
      },
    });
  }

  openBranches(restaurant: Restaurant): void {
    this.router.navigate(['/restaurants', restaurant.id, 'branches']);
  }
}
