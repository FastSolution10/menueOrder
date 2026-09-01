import { CUSTOM_ELEMENTS_SCHEMA, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-staff-login',
  imports: [ReactiveFormsModule],
  templateUrl: './staff-login.html',
  styleUrl: './staff-login.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class StaffLogin {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly submitting = signal(false);
  readonly error = signal<string | null>(null);
  readonly showPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    emailOrPhone: ['', Validators.required],
    password: ['', Validators.required],
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.error.set(null);
    this.submitting.set(true);
    this.auth.login(this.form.getRawValue()).subscribe({
      next: (result) => {
        this.submitting.set(false);
        const roles = new Set(result.user.assignments.map((a) => a.role));
        if (roles.has('Owner') || roles.has('Admin')) {
          this.router.navigate(['/restaurants', result.user.restaurantId, 'branches']);
        } else {
          this.router.navigateByUrl('/staff/landing');
        }
      },
      error: (err) => {
        this.submitting.set(false);
        this.error.set(err.error?.title ?? 'Invalid email/phone or password.');
      },
    });
  }
}
