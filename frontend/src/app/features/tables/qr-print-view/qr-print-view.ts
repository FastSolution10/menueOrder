import { CUSTOM_ELEMENTS_SCHEMA, Component, Injector, afterNextRender, effect, inject, input, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import * as QRCode from 'qrcode';
import { Branch } from '../../../core/models/restaurant.model';
import { RestaurantTable } from '../../../core/models/table.model';
import { BranchApiService } from '../../../core/services/branch-api.service';
import { TableApiService } from '../../../core/services/table-api.service';

@Component({
  selector: 'app-qr-print-view',
  imports: [RouterLink],
  templateUrl: './qr-print-view.html',
  styleUrl: './qr-print-view.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class QrPrintView {
  private readonly route = inject(ActivatedRoute);
  private readonly tableApi = inject(TableApiService);
  private readonly branchApi = inject(BranchApiService);
  private readonly injector = inject(Injector);

  readonly restaurantId = input.required<string>();
  readonly branchId = input.required<string>();

  readonly branch = signal<Branch | null>(null);
  readonly tables = signal<RestaurantTable[]>([]);
  readonly loading = signal(true);

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.load(branchId);
    });
  }

  private load(branchId: string): void {
    this.loading.set(true);
    this.branchApi.getById(branchId).subscribe({ next: (branch) => this.branch.set(branch) });
    this.tableApi.getAllForBranch(branchId).subscribe({
      next: (allTables) => {
        const idsParam = this.route.snapshot.queryParamMap.get('tableIds');
        const ids = idsParam ? new Set(idsParam.split(',')) : null;
        this.tables.set(ids ? allTables.filter((t) => ids.has(t.id)) : allTables);
        this.loading.set(false);
        afterNextRender(() => this.renderCodes(), { injector: this.injector });
      },
    });
  }

  private renderCodes(): void {
    for (const table of this.tables()) {
      const canvas = document.getElementById(`qr-${table.id}`) as HTMLCanvasElement | null;
      if (!canvas) {
        continue;
      }
      // TODO(Feature 05): point at the real customer-facing scan route once it exists.
      const url = `${window.location.origin}/t/${this.branchId()}/${table.qrToken}`;
      QRCode.toCanvas(canvas, url, { width: 220, margin: 1 });
    }
  }

  print(): void {
    window.print();
  }

  async downloadAllAsImages(): Promise<void> {
    for (const table of this.tables()) {
      const canvas = document.getElementById(`qr-${table.id}`) as HTMLCanvasElement | null;
      if (!canvas) {
        continue;
      }
      const link = document.createElement('a');
      link.download = `table-${table.tableNumber}-qr.png`;
      link.href = canvas.toDataURL('image/png');
      link.click();
      await new Promise((resolve) => setTimeout(resolve, 150));
    }
  }
}
