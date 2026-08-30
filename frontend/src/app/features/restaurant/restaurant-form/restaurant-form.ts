import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { RestaurantApiService } from '../../../core/services/restaurant-api.service';

@Component({
  selector: 'app-restaurant-form',
  imports: [ReactiveFormsModule],
  templateUrl: './restaurant-form.html',
  styleUrl: './restaurant-form.scss',
})
export class RestaurantForm {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(RestaurantApiService);
  private readonly router = inject(Router);

  readonly restaurantId = input<string>();
  readonly isEditMode = computed(() => !!this.restaurantId());

  readonly currencies = ['EGP', 'USD', 'EUR', 'SAR', 'AED'];
  readonly logoPreview = signal<string | null>(null);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly loadError = signal<string | null>(null);
  readonly submitError = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    legalName: [''],
    defaultCurrency: ['EGP', Validators.required],
  });

  constructor() {
    effect(() => {
      const id = this.restaurantId();
      if (!id) return;
      this.loading.set(true);
      this.loadError.set(null);
      this.api.getById(id).subscribe({
        next: (restaurant) => {
          this.form.patchValue({
            name: restaurant.name,
            legalName: restaurant.legalName ?? '',
            defaultCurrency: restaurant.defaultCurrency,
          });
          this.logoPreview.set(restaurant.logoUrl ?? null);
          this.loading.set(false);
        },
        error: () => {
          this.loadError.set('Could not load this restaurant.');
          this.loading.set(false);
        },
      });
    });
  }

  onLogoSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => this.logoPreview.set(reader.result as string);
    reader.readAsDataURL(file);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.submitError.set(null);
    this.saving.set(true);
    const value = this.form.getRawValue();
    const payload = {
      name: value.name,
      legalName: value.legalName || null,
      defaultCurrency: value.defaultCurrency,
      logoUrl: this.logoPreview() ?? null,
    };
    const id = this.restaurantId();
    const request = id ? this.api.update(id, payload) : this.api.create(payload);
    request.subscribe({
      next: (restaurant) => {
        this.saving.set(false);
        if (id) {
          this.router.navigateByUrl('/restaurants');
        } else {
          this.router.navigate(['/restaurants', restaurant.id, 'branches']);
        }
      },
      error: () => {
        this.saving.set(false);
        this.submitError.set('Could not save this restaurant. Please try again.');
      },
    });
  }

  cancel(): void {
    this.router.navigateByUrl('/restaurants');
  }
}
