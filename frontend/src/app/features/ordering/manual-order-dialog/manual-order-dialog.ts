import { DecimalPipe } from '@angular/common';
import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { BranchMenu, BranchMenuItem, CartLine, Order } from '../../../core/models/order.model';
import { OrderApiService } from '../../../core/services/order-api.service';
import { ItemDetailDialog } from '../item-detail-dialog/item-detail-dialog';

@Component({
  selector: 'app-manual-order-dialog',
  imports: [DecimalPipe, ItemDetailDialog],
  templateUrl: './manual-order-dialog.html',
  styleUrl: './manual-order-dialog.scss',
})
export class ManualOrderDialog {
  private readonly orderApi = inject(OrderApiService);

  readonly branchId = input.required<string>();
  readonly customerSessionId = input.required<string>();
  readonly customerSessionLabel = input.required<string>();

  readonly closed = output<void>();
  readonly submitted = output<Order>();

  readonly menu = signal<BranchMenu | null>(null);
  readonly loadingMenu = signal(true);
  readonly cart = signal<CartLine[]>([]);
  readonly selectedItem = signal<BranchMenuItem | null>(null);
  readonly submitting = signal(false);
  readonly error = signal<string | null>(null);

  readonly cartTotal = computed(() => this.cart().reduce((sum, line) => sum + this.lineTotal(line), 0));

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.loadingMenu.set(true);
      this.orderApi.getPublicMenu(branchId).subscribe({
        next: (menu) => {
          this.menu.set(menu);
          this.loadingMenu.set(false);
        },
        error: () => this.loadingMenu.set(false),
      });
    });
  }

  openItem(item: BranchMenuItem): void {
    this.selectedItem.set(item);
  }

  closeItem(): void {
    this.selectedItem.set(null);
  }

  addToCart(line: CartLine): void {
    this.cart.update((lines) => [...lines, line]);
    this.selectedItem.set(null);
  }

  removeLine(index: number): void {
    this.cart.update((lines) => lines.filter((_, i) => i !== index));
  }

  lineTotal(line: CartLine): number {
    const modifiersTotal = line.selectedModifiers.reduce((sum, m) => sum + m.priceAdjustment, 0);
    return (line.unitPrice + modifiersTotal) * line.quantity;
  }

  submit(): void {
    if (this.cart().length === 0) {
      return;
    }
    this.submitting.set(true);
    this.error.set(null);
    const payload = this.cart().map((line) => ({
      menuItemId: line.menuItemId,
      quantity: line.quantity,
      selectedModifierIds: line.selectedModifiers.map((m) => m.id),
    }));
    this.orderApi.submitManualOrder(this.customerSessionId(), payload).subscribe({
      next: (order) => {
        this.submitting.set(false);
        this.submitted.emit(order);
      },
      error: (err) => {
        this.submitting.set(false);
        this.error.set(err.error?.title ?? 'Could not submit this order. Please try again.');
      },
    });
  }

  close(): void {
    this.closed.emit();
  }
}
