import { Component, effect, inject, input, signal } from '@angular/core';
import { Station, StationOutputMode } from '../../../core/models/staff.model';
import { StationApiService } from '../../../core/services/station-api.service';

@Component({
  selector: 'app-station-management',
  imports: [],
  templateUrl: './station-management.html',
  styleUrl: './station-management.scss',
})
export class StationManagement {
  private readonly stationApi = inject(StationApiService);

  readonly branchId = input.required<string>();

  readonly stations = signal<Station[]>([]);
  readonly loading = signal(true);
  readonly addingName = signal('');
  readonly editingId = signal<string | null>(null);
  readonly editingName = signal('');
  readonly editingOutputMode = signal<StationOutputMode>('Kds');

  readonly outputModes: { value: StationOutputMode; label: string }[] = [
    { value: 'Kds', label: 'KDS (screen)' },
    { value: 'Printer', label: 'Printer' },
    { value: 'Both', label: 'Both' },
  ];

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
    });
  }

  load(branchId: string): void {
    this.loading.set(true);
    this.stationApi.getAllForBranch(branchId).subscribe({
      next: (stations) => {
        this.stations.set(stations);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }

  addStation(): void {
    const name = this.addingName().trim();
    if (!name) {
      return;
    }
    this.stationApi.create(this.branchId(), name, 'Kds').subscribe({
      next: (station) => {
        this.stations.update((list) => [...list, station]);
        this.addingName.set('');
      },
    });
  }

  startEdit(station: Station): void {
    this.editingId.set(station.id);
    this.editingName.set(station.name);
    this.editingOutputMode.set(station.outputMode);
  }

  cancelEdit(): void {
    this.editingId.set(null);
  }

  saveEdit(station: Station): void {
    const name = this.editingName().trim();
    if (!name) {
      return;
    }
    this.stationApi.update(station.id, name, this.editingOutputMode()).subscribe({
      next: (updated) => {
        this.stations.update((list) => list.map((s) => (s.id === updated.id ? updated : s)));
        this.editingId.set(null);
      },
    });
  }
}
