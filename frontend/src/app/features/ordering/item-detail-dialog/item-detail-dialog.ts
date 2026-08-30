import { DecimalPipe } from '@angular/common';
import { Component, computed, input, output, signal } from '@angular/core';
import { BranchMenuItem, BranchMenuModifier, BranchMenuModifierGroup, CartLine } from '../../../core/models/order.model';

@Component({
  selector: 'app-item-detail-dialog',
  imports: [DecimalPipe],
  templateUrl: './item-detail-dialog.html',
  styleUrl: './item-detail-dialog.scss',
})
export class ItemDetailDialog {
  readonly item = input.required<BranchMenuItem>();

  readonly closed = output<void>();
  readonly added = output<CartLine>();

  readonly quantity = signal(1);
  readonly selections = signal<Record<string, string[]>>({});
  readonly error = signal<string | null>(null);

  readonly selectedModifiers = computed<BranchMenuModifier[]>(() => {
    const item = this.item();
    const sel = this.selections();
    return item.modifierGroups.flatMap((g) => (sel[g.id] ?? []).map((id) => g.modifiers.find((m) => m.id === id)).filter((m): m is BranchMenuModifier => !!m));
  });

  readonly total = computed(() => {
    const item = this.item();
    const modifiersTotal = this.selectedModifiers().reduce((sum, m) => sum + m.priceAdjustment, 0);
    return (item.price + modifiersTotal) * this.quantity();
  });

  isSelected(groupId: string, modifierId: string): boolean {
    return (this.selections()[groupId] ?? []).includes(modifierId);
  }

  selectSingle(groupId: string, modifierId: string): void {
    this.selections.update((sel) => ({ ...sel, [groupId]: [modifierId] }));
  }

  toggleMulti(group: BranchMenuModifierGroup, modifierId: string): void {
    this.selections.update((sel) => {
      const current = sel[group.id] ?? [];
      if (current.includes(modifierId)) {
        return { ...sel, [group.id]: current.filter((id) => id !== modifierId) };
      }
      if (current.length >= group.maxQuantity) {
        return sel;
      }
      return { ...sel, [group.id]: [...current, modifierId] };
    });
  }

  incrementQty(): void {
    this.quantity.update((q) => q + 1);
  }

  decrementQty(): void {
    this.quantity.update((q) => Math.max(1, q - 1));
  }

  addToCart(): void {
    const item = this.item();
    for (const group of item.modifierGroups) {
      const count = (this.selections()[group.id] ?? []).length;
      if (group.selectionType === 'RequiredSingle' && count !== 1) {
        this.error.set(`Please select an option for "${group.name}".`);
        return;
      }
      if (group.selectionType === 'RequiredMulti' && count === 0) {
        this.error.set(`Please select at least one option for "${group.name}".`);
        return;
      }
    }
    this.error.set(null);
    this.added.emit({
      menuItemId: item.id,
      name: item.name,
      unitPrice: item.price,
      quantity: this.quantity(),
      selectedModifiers: this.selectedModifiers(),
    });
  }

  close(): void {
    this.closed.emit();
  }
}
