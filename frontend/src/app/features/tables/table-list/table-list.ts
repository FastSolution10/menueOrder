import { CUSTOM_ELEMENTS_SCHEMA, Component, computed, effect, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RestaurantTable, TableStatus } from '../../../core/models/table.model';
import { TableApiService } from '../../../core/services/table-api.service';
import { GenerateTablesDialog } from '../generate-tables-dialog/generate-tables-dialog';

@Component({
  selector: 'app-table-list',
  imports: [RouterLink, GenerateTablesDialog],
  templateUrl: './table-list.html',
  styleUrl: './table-list.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class TableList {
  private readonly tableApi = inject(TableApiService);

  readonly restaurantId = input.required<string>();
  readonly branchId = input.required<string>();

  readonly tables = signal<RestaurantTable[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly showGenerateDialog = signal(false);
  readonly creatingSingle = signal(false);
  readonly actioningId = signal<string | null>(null);

  readonly nextTableNumber = computed(() => {
    const numbers = this.tables().map((t) => t.tableNumber);
    return numbers.length ? Math.max(...numbers) + 1 : 1;
  });

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
    });
  }

  load(branchId: string): void {
    this.loading.set(true);
    this.error.set(null);
    this.tableApi.getAllForBranch(branchId).subscribe({
      next: (tables) => {
        this.tables.set(tables);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load tables.');
        this.loading.set(false);
      },
    });
  }

  openGenerateDialog(): void {
    this.showGenerateDialog.set(true);
  }

  closeGenerateDialog(): void {
    this.showGenerateDialog.set(false);
  }

  onGenerated(newTables: RestaurantTable[]): void {
    this.showGenerateDialog.set(false);
    this.tables.update((list) => [...list, ...newTables].sort((a, b) => a.tableNumber - b.tableNumber));
  }

  addSingleTable(): void {
    this.creatingSingle.set(true);
    this.tableApi.createSingle(this.branchId(), null).subscribe({
      next: (table) => {
        this.creatingSingle.set(false);
        this.tables.update((list) => [...list, table].sort((a, b) => a.tableNumber - b.tableNumber));
      },
      error: () => this.creatingSingle.set(false),
    });
  }

  regenerateQr(table: RestaurantTable): void {
    if (!confirm(`Regenerate the QR for Table ${table.tableNumber}? The old printed QR will stop working immediately.`)) {
      return;
    }
    this.actioningId.set(table.id);
    this.tableApi.regenerateQr(this.branchId(), table.id).subscribe({
      next: (updated) => {
        this.actioningId.set(null);
        this.replaceTable(updated);
      },
      error: () => this.actioningId.set(null),
    });
  }

  toggleMaintenance(table: RestaurantTable): void {
    const next: TableStatus = table.status === 'Maintenance' ? 'Available' : 'Maintenance';
    this.actioningId.set(table.id);
    this.tableApi.setStatus(this.branchId(), table.id, next).subscribe({
      next: (updated) => {
        this.actioningId.set(null);
        this.replaceTable(updated);
      },
      error: () => this.actioningId.set(null),
    });
  }

  canDelete(table: RestaurantTable): boolean {
    return table.status === 'Available' || table.status === 'Maintenance' || table.status === 'Closed';
  }

  deleteTable(table: RestaurantTable): void {
    if (!confirm(`Delete Table ${table.tableNumber}? This can't be undone.`)) {
      return;
    }
    this.actioningId.set(table.id);
    this.tableApi.delete(this.branchId(), table.id).subscribe({
      next: () => {
        this.actioningId.set(null);
        this.tables.update((list) => list.filter((t) => t.id !== table.id));
      },
      error: () => this.actioningId.set(null),
    });
  }

  formatDate(iso: string): string {
    return iso.replace('T', ' ').slice(0, 16);
  }

  private replaceTable(updated: RestaurantTable): void {
    this.tables.update((list) => list.map((t) => (t.id === updated.id ? updated : t)));
  }
}
