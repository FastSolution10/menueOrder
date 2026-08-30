import { DecimalPipe } from '@angular/common';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { BranchMenu, BranchMenuItem, CartLine, Order } from '../../../core/models/order.model';
import { MyCheck } from '../../../core/models/table-account.model';
import { Payment, PaymentMethod } from '../../../core/models/payment.model';
import { OrderApiService } from '../../../core/services/order-api.service';
import { PaymentApiService } from '../../../core/services/payment-api.service';
import { TableAccountApiService } from '../../../core/services/table-account-api.service';
import { ItemDetailDialog } from '../item-detail-dialog/item-detail-dialog';

type OrderingTab = 'menu' | 'cart' | 'orders' | 'check';

@Component({
  selector: 'app-customer-ordering',
  imports: [DecimalPipe, ItemDetailDialog],
  templateUrl: './customer-ordering.html',
  styleUrl: './customer-ordering.scss',
})
export class CustomerOrdering {
  private readonly orderApi = inject(OrderApiService);
  private readonly tableAccountApi = inject(TableAccountApiService);
  private readonly paymentApi = inject(PaymentApiService);

  readonly branchId = input.required<string>();
  readonly customerSessionToken = input.required<string>();
  readonly tableNumber = input.required<number>();

  readonly tab = signal<OrderingTab>('menu');
  readonly menu = signal<BranchMenu | null>(null);
  readonly loadingMenu = signal(true);
  readonly cart = signal<CartLine[]>([]);
  readonly myOrders = signal<Order[]>([]);
  readonly loadingOrders = signal(false);
  readonly submitting = signal(false);
  readonly submitError = signal<string | null>(null);
  readonly selectedItem = signal<BranchMenuItem | null>(null);
  readonly myCheck = signal<MyCheck | null>(null);
  readonly loadingCheck = signal(false);
  readonly checkError = signal<string | null>(null);
  readonly payMethod = signal<PaymentMethod>('Cash');
  readonly paying = signal(false);
  readonly myPayment = signal<Payment | null>(null);
  readonly payMethods: PaymentMethod[] = ['Cash', 'InstaPay', 'Wallet', 'Card', 'Other'];

  readonly cartCount = computed(() => this.cart().reduce((sum, line) => sum + line.quantity, 0));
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

  setTab(tab: OrderingTab): void {
    this.tab.set(tab);
    if (tab === 'orders') {
      this.loadOrders();
    }
    if (tab === 'check') {
      this.loadCheck();
    }
  }

  loadCheck(): void {
    this.loadingCheck.set(true);
    this.checkError.set(null);
    this.tableAccountApi.getMyCheck(this.customerSessionToken()).subscribe({
      next: (check) => {
        this.myCheck.set(check);
        this.loadingCheck.set(false);
      },
      error: (err) => {
        this.checkError.set(err.error?.title ?? "The check hasn't been requested yet.");
        this.loadingCheck.set(false);
      },
    });
  }

  loadOrders(): void {
    this.loadingOrders.set(true);
    this.orderApi.getMyOrders(this.customerSessionToken()).subscribe({
      next: (orders) => {
        this.myOrders.set(orders);
        this.loadingOrders.set(false);
      },
      error: () => this.loadingOrders.set(false),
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

  lineTotal(line: CartLine): number {
    const modifiersTotal = line.selectedModifiers.reduce((sum, m) => sum + m.priceAdjustment, 0);
    return (line.unitPrice + modifiersTotal) * line.quantity;
  }

  modifierNames(line: CartLine): string {
    return line.selectedModifiers.map((m) => m.name).join(', ');
  }

  incrementLine(index: number): void {
    this.cart.update((lines) => lines.map((l, i) => (i === index ? { ...l, quantity: l.quantity + 1 } : l)));
  }

  decrementLine(index: number): void {
    this.cart.update((lines) =>
      lines.flatMap((l, i) => {
        if (i !== index) {
          return [l];
        }
        return l.quantity > 1 ? [{ ...l, quantity: l.quantity - 1 }] : [];
      }),
    );
  }

  removeLine(index: number): void {
    this.cart.update((lines) => lines.filter((_, i) => i !== index));
  }

  submitOrder(): void {
    if (this.cart().length === 0) {
      return;
    }
    this.submitting.set(true);
    this.submitError.set(null);

    if (!navigator.geolocation) {
      this.doSubmit(null, null);
      return;
    }
    navigator.geolocation.getCurrentPosition(
      (position) => this.doSubmit(position.coords.latitude, position.coords.longitude),
      () => this.doSubmit(null, null),
      { timeout: 10000 },
    );
  }

  private doSubmit(latitude: number | null, longitude: number | null): void {
    const payload = this.cart().map((line) => ({
      menuItemId: line.menuItemId,
      quantity: line.quantity,
      selectedModifierIds: line.selectedModifiers.map((m) => m.id),
    }));
    this.orderApi.submitOrder(this.customerSessionToken(), payload, latitude, longitude).subscribe({
      next: () => {
        this.submitting.set(false);
        this.cart.set([]);
        this.tab.set('orders');
        this.loadOrders();
      },
      error: (err) => {
        this.submitting.set(false);
        this.submitError.set(err.error?.title ?? 'Could not submit your order. Please try again.');
      },
    });
  }

  markPaid(): void {
    this.paying.set(true);
    this.paymentApi.requestCustomerPayment(this.customerSessionToken(), this.payMethod()).subscribe({
      next: (payment) => {
        this.paying.set(false);
        this.myPayment.set(payment);
      },
      error: () => this.paying.set(false),
    });
  }
}
