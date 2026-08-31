import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { BranchApiService } from '../../../core/services/branch-api.service';
import { ApprovalQueue } from '../../approvals/approval-queue/approval-queue';
import { MenuManagement } from '../../menu/menu-management/menu-management';
import { TableSessionMonitor } from '../../sessions/table-session-monitor/table-session-monitor';
import { StaffList } from '../../staff/staff-list/staff-list';
import { StationManagement } from '../../stations/station-management/station-management';
import { TableList } from '../../tables/table-list/table-list';
import { AuditLogViewer } from '../../audit-log/audit-log-viewer/audit-log-viewer';
import { TableHistory } from '../../receipts/table-history/table-history';

type BranchTab = 'settings' | 'tables' | 'menu' | 'sessions' | 'approvals' | 'stations' | 'users' | 'coupons' | 'audit' | 'history';

@Component({
  selector: 'app-branch-detail',
  imports: [ReactiveFormsModule, StaffList, TableList, MenuManagement, TableSessionMonitor, ApprovalQueue, StationManagement, AuditLogViewer, TableHistory],
  templateUrl: './branch-detail.html',
  styleUrl: './branch-detail.scss',
})
export class BranchDetail {
  private readonly fb = inject(FormBuilder);
  private readonly branchApi = inject(BranchApiService);
  private readonly router = inject(Router);

  readonly restaurantId = input.required<string>();
  readonly branchId = input<string>();
  readonly isEditMode = computed(() => !!this.branchId());
  readonly activeTab = signal<BranchTab>('settings');
  readonly locating = signal(false);
  readonly locationError = signal<string | null>(null);
  readonly loading = signal(false);
  readonly loadError = signal<string | null>(null);
  readonly saving = signal(false);
  readonly submitError = signal<string | null>(null);

  readonly currencies = ['', 'EGP', 'USD', 'EUR', 'SAR', 'AED'];
  readonly tabs: { id: BranchTab; label: string }[] = [
    { id: 'settings', label: 'Settings' },
    { id: 'tables', label: 'Tables' },
    { id: 'menu', label: 'Menu' },
    { id: 'sessions', label: 'Table Sessions' },
    { id: 'approvals', label: 'Approval Queue' },
    { id: 'stations', label: 'Stations' },
    { id: 'users', label: 'Users' },
    { id: 'coupons', label: 'Coupons & Discounts' },
    { id: 'audit', label: 'Audit Log' },
    { id: 'history', label: 'Table History' },
  ];

  readonly hoursForm = this.fb.array(
    ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'].map((day) =>
      this.fb.nonNullable.group({
        day: [day],
        open: ['10:00'],
        close: ['23:00'],
        closed: [false],
      }),
    ),
  );

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    address: ['', Validators.required],
    city: ['', Validators.required],
    latitude: this.fb.control<number | null>(null, Validators.required),
    longitude: this.fb.control<number | null>(null, Validators.required),
    geofenceRadiusMeters: [100, [Validators.required, Validators.min(10)]],
    taxRatePercent: [14, [Validators.required, Validators.min(0)]],
    serviceChargePercent: [12, [Validators.required, Validators.min(0)]],
    currencyOverride: [''],
    maxOrdersPerCustomerSessionPerWindow: [10, [Validators.required, Validators.min(1)]],
    rateLimitWindowMinutes: [15, [Validators.required, Validators.min(1)]],
    hours: this.hoursForm,
  });

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      if (!branchId) return;
      this.loading.set(true);
      this.loadError.set(null);
      this.branchApi.getById(branchId).subscribe({
        next: (branch) => {
          this.form.patchValue({
            name: branch.name,
            address: branch.address,
            city: branch.city,
            latitude: branch.latitude,
            longitude: branch.longitude,
            geofenceRadiusMeters: branch.geofenceRadiusMeters,
            taxRatePercent: branch.taxRatePercent,
            serviceChargePercent: branch.serviceChargePercent,
            currencyOverride: branch.currencyOverride ?? '',
            maxOrdersPerCustomerSessionPerWindow: branch.maxOrdersPerCustomerSessionPerWindow,
            rateLimitWindowMinutes: branch.rateLimitWindowMinutes,
          });
          if (branch.openingHours?.length) {
            this.hoursForm.patchValue(branch.openingHours);
          }
          this.loading.set(false);
        },
        error: () => {
          this.loadError.set('Could not load this branch.');
          this.loading.set(false);
        },
      });
    });
  }

  get hoursControls() {
    return this.hoursForm.controls;
  }

  setTab(tab: BranchTab): void {
    this.activeTab.set(tab);
  }

  useCurrentLocation(): void {
    if (!navigator.geolocation) {
      this.locationError.set('Geolocation is not supported by this browser.');
      return;
    }
    this.locating.set(true);
    this.locationError.set(null);
    navigator.geolocation.getCurrentPosition(
      (position) => {
        this.form.patchValue({
          latitude: Math.round(position.coords.latitude * 1e6) / 1e6,
          longitude: Math.round(position.coords.longitude * 1e6) / 1e6,
        });
        this.locating.set(false);
      },
      (error) => {
        this.locationError.set(error.message || 'Unable to fetch current location.');
        this.locating.set(false);
      },
    );
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.submitError.set(null);
    this.saving.set(true);
    const value = this.form.getRawValue();
    const payload = {
      name: value.name,
      address: value.address,
      city: value.city,
      latitude: value.latitude,
      longitude: value.longitude,
      geofenceRadiusMeters: value.geofenceRadiusMeters,
      taxRatePercent: value.taxRatePercent,
      serviceChargePercent: value.serviceChargePercent,
      currencyOverride: value.currencyOverride || null,
      openingHours: value.hours,
      maxOrdersPerCustomerSessionPerWindow: value.maxOrdersPerCustomerSessionPerWindow,
      rateLimitWindowMinutes: value.rateLimitWindowMinutes,
    };
    const branchId = this.branchId();
    const request = branchId ? this.branchApi.update(branchId, payload) : this.branchApi.create(this.restaurantId(), payload);
    request.subscribe({
      next: () => {
        this.saving.set(false);
        this.router.navigate(['/restaurants', this.restaurantId(), 'branches']);
      },
      error: () => {
        this.saving.set(false);
        this.submitError.set('Could not save this branch. Please try again.');
      },
    });
  }

  cancel(): void {
    this.router.navigate(['/restaurants', this.restaurantId(), 'branches']);
  }
}
