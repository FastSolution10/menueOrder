import { CUSTOM_ELEMENTS_SCHEMA, Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { StaffApiService } from '../../../core/services/staff-api.service';

@Component({
  selector: 'app-owner-setup',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './owner-setup.html',
  styleUrl: './owner-setup.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class OwnerSetup {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(StaffApiService);
  private readonly router = inject(Router);

  readonly restaurantId = input.required<string>();

  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly done = signal(false);
  readonly showPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.error.set(null);
    this.saving.set(true);
    this.api.createOwner(this.restaurantId(), this.form.getRawValue()).subscribe({
      next: () => {
        this.saving.set(false);
        this.done.set(true);
      },
      error: (err) => {
        this.saving.set(false);
        this.error.set(err.error?.title ?? 'Could not create the Owner account.');
      },
    });
  }

  goToBranches(): void {
    this.router.navigate(['/restaurants', this.restaurantId(), 'branches']);
  }
}
