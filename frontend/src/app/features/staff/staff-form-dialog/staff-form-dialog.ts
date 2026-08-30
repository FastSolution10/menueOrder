import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Branch } from '../../../core/models/restaurant.model';
import { Role, StaffUser, Station } from '../../../core/models/staff.model';
import { StaffApiService } from '../../../core/services/staff-api.service';
import { StationApiService } from '../../../core/services/station-api.service';

@Component({
  selector: 'app-staff-form-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './staff-form-dialog.html',
  styleUrl: './staff-form-dialog.scss',
})
export class StaffFormDialog {
  private readonly fb = inject(FormBuilder);
  private readonly staffApi = inject(StaffApiService);
  private readonly stationApi = inject(StationApiService);

  readonly restaurantId = input.required<string>();
  readonly branches = input.required<Branch[]>();
  readonly canAssignAdmin = input(false);
  readonly editingUser = input<StaffUser | null>(null);

  readonly closed = output<void>();
  readonly saved = output<StaffUser>();

  readonly isEditMode = computed(() => !!this.editingUser());
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  readonly selectedBranchIds = signal<string[]>([]);
  readonly selectedStationIds = signal<string[]>([]);
  readonly stations = signal<Station[]>([]);
  readonly loadingStations = signal(false);
  readonly newStationName = signal('');

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    email: [''],
    phone: [''],
    role: this.fb.nonNullable.control<Role>('Captain', Validators.required),
  });

  readonly isSingleBranchRole = computed(() => this.form.controls.role.value !== 'Admin');
  readonly isKitchen = computed(() => this.form.controls.role.value === 'Kitchen');

  constructor() {
    effect(() => {
      const user = this.editingUser();
      if (!user) {
        this.form.reset({ name: '', email: '', phone: '', role: 'Captain' });
        this.selectedBranchIds.set([]);
        this.selectedStationIds.set([]);
        return;
      }
      const assignment = user.assignments.find((a) => a.role !== 'Owner');
      this.form.setValue({
        name: user.name,
        email: user.email ?? '',
        phone: user.phone ?? '',
        role: (assignment?.role as Role) ?? 'Captain',
      });
      const branchIds = user.assignments.filter((a) => a.branchId).map((a) => a.branchId!) as string[];
      this.selectedBranchIds.set(branchIds);
      this.selectedStationIds.set(assignment?.stationIds ?? []);
    });

    effect(() => {
      if (this.form.controls.role.value !== 'Kitchen') {
        this.stations.set([]);
        return;
      }
      const branchId = this.selectedBranchIds()[0];
      if (!branchId) {
        this.stations.set([]);
        return;
      }
      this.loadingStations.set(true);
      this.stationApi.getAllForBranch(branchId).subscribe({
        next: (stations) => {
          this.stations.set(stations);
          this.loadingStations.set(false);
        },
        error: () => this.loadingStations.set(false),
      });
    });
  }

  onRoleChange(): void {
    if (this.isSingleBranchRole() && this.selectedBranchIds().length > 1) {
      this.selectedBranchIds.set(this.selectedBranchIds().slice(0, 1));
    }
    if (!this.isKitchen()) {
      this.selectedStationIds.set([]);
    }
  }

  toggleBranch(branchId: string): void {
    if (this.isSingleBranchRole()) {
      const isSame = this.selectedBranchIds()[0] === branchId;
      this.selectedBranchIds.set(isSame ? [] : [branchId]);
      this.selectedStationIds.set([]);
      return;
    }
    this.selectedBranchIds.update((ids) =>
      ids.includes(branchId) ? ids.filter((id) => id !== branchId) : [...ids, branchId],
    );
  }

  toggleStation(stationId: string): void {
    this.selectedStationIds.update((ids) =>
      ids.includes(stationId) ? ids.filter((id) => id !== stationId) : [...ids, stationId],
    );
  }

  addStation(): void {
    const name = this.newStationName().trim();
    const branchId = this.selectedBranchIds()[0];
    if (!name || !branchId) {
      return;
    }
    this.stationApi.create(branchId, name).subscribe({
      next: (station) => {
        this.stations.update((list) => [...list, station]);
        this.selectedStationIds.update((ids) => [...ids, station.id]);
        this.newStationName.set('');
      },
    });
  }

  submit(): void {
    if (this.form.invalid || this.selectedBranchIds().length === 0) {
      this.form.markAllAsTouched();
      return;
    }
    if (this.isKitchen() && this.selectedStationIds().length === 0) {
      this.error.set('Select at least one station for a Kitchen account.');
      return;
    }

    this.error.set(null);
    this.saving.set(true);
    const value = this.form.getRawValue();
    const editing = this.editingUser();

    const request = editing
      ? this.staffApi.updateRoles(editing.id, {
          role: value.role,
          branchIds: this.selectedBranchIds(),
          stationIds: this.selectedStationIds(),
        })
      : this.staffApi.create(this.restaurantId(), {
          name: value.name,
          email: value.email || null,
          phone: value.phone || null,
          role: value.role,
          branchIds: this.selectedBranchIds(),
          stationIds: this.selectedStationIds(),
        });

    request.subscribe({
      next: (user) => {
        this.saving.set(false);
        this.saved.emit(user);
      },
      error: (err) => {
        this.saving.set(false);
        this.error.set(err.error?.title ?? 'Could not save this user. Please try again.');
      },
    });
  }

  close(): void {
    this.closed.emit();
  }
}
