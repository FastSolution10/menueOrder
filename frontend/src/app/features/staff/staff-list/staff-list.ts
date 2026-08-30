import { CUSTOM_ELEMENTS_SCHEMA, Component, computed, effect, inject, input, signal } from '@angular/core';
import { Branch } from '../../../core/models/restaurant.model';
import { StaffUser } from '../../../core/models/staff.model';
import { AuthService } from '../../../core/services/auth.service';
import { BranchApiService } from '../../../core/services/branch-api.service';
import { StaffApiService } from '../../../core/services/staff-api.service';
import { StaffFormDialog } from '../staff-form-dialog/staff-form-dialog';

@Component({
  selector: 'app-staff-list',
  imports: [StaffFormDialog],
  templateUrl: './staff-list.html',
  styleUrl: './staff-list.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class StaffList {
  private readonly staffApi = inject(StaffApiService);
  private readonly branchApi = inject(BranchApiService);
  private readonly auth = inject(AuthService);

  readonly restaurantId = input.required<string>();
  /** When set, scopes the list to staff assigned to this one branch (used by the branch detail "Users" tab). */
  readonly branchId = input<string | undefined>(undefined);

  readonly staff = signal<StaffUser[]>([]);
  readonly branches = signal<Branch[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly showDialog = signal(false);
  readonly editingUser = signal<StaffUser | null>(null);
  readonly revealedCredentials = signal<StaffUser | null>(null);

  readonly isOwner = computed(() => this.auth.hasRole('Owner'));

  readonly dialogBranches = computed(() => {
    if (this.isOwner()) {
      return this.branches();
    }
    const myBranchIds = new Set(
      this.auth.currentUser()?.assignments.filter((a) => a.role === 'Admin' && a.branchId).map((a) => a.branchId) ?? [],
    );
    return this.branches().filter((b) => myBranchIds.has(b.id));
  });

  constructor() {
    effect(() => {
      const restaurantId = this.restaurantId();
      const branchId = this.branchId();
      this.load(restaurantId, branchId);
    });
  }

  load(restaurantId: string, branchId: string | undefined): void {
    this.loading.set(true);
    this.error.set(null);
    this.branchApi.getAllForRestaurant(restaurantId).subscribe({
      next: (result) => this.branches.set(result.items),
    });
    this.staffApi.getAllForRestaurant(restaurantId, branchId).subscribe({
      next: (result) => {
        this.staff.set(result.items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load staff. Sign in as an Owner or Admin to manage staff.');
        this.loading.set(false);
      },
    });
  }

  branchLabel(user: StaffUser): string {
    const owner = user.assignments.find((a) => a.role === 'Owner');
    if (owner) {
      return 'All branches';
    }
    return user.assignments.map((a) => a.branchName).filter(Boolean).join(', ') || '—';
  }

  formatDate(iso: string | null): string {
    return iso ? iso.replace('T', ' ').slice(0, 16) : 'Never';
  }

  roleLabel(user: StaffUser): string {
    return Array.from(new Set(user.assignments.map((a) => a.role))).join(', ');
  }

  canManage(user: StaffUser): boolean {
    if (user.assignments.some((a) => a.role === 'Owner')) {
      return false;
    }
    if (user.assignments.some((a) => a.role === 'Admin') && !this.isOwner()) {
      return false;
    }
    return true;
  }

  openAddDialog(): void {
    this.editingUser.set(null);
    this.showDialog.set(true);
  }

  openEditDialog(user: StaffUser): void {
    this.editingUser.set(user);
    this.showDialog.set(true);
  }

  closeDialog(): void {
    this.showDialog.set(false);
    this.editingUser.set(null);
  }

  onSaved(user: StaffUser): void {
    this.showDialog.set(false);
    this.editingUser.set(null);
    if (user.temporaryPassword) {
      this.revealedCredentials.set(user);
    }
    this.load(this.restaurantId(), this.branchId());
  }

  toggleStatus(user: StaffUser): void {
    const next = user.status === 'Active' ? 'Suspended' : 'Active';
    this.staffApi.setStatus(user.id, next).subscribe({
      next: (updated) => this.staff.update((list) => list.map((u) => (u.id === updated.id ? updated : u))),
    });
  }

  resetPassword(user: StaffUser): void {
    this.staffApi.resetPassword(user.id).subscribe({
      next: (updated) => {
        this.staff.update((list) => list.map((u) => (u.id === updated.id ? updated : u)));
        this.revealedCredentials.set(updated);
      },
    });
  }

  dismissCredentials(): void {
    this.revealedCredentials.set(null);
  }
}
