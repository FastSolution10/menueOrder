import { DecimalPipe } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, Component, computed, effect, inject, input, signal } from '@angular/core';
import { MenuCategory, MenuItem, ModifierGroup } from '../../../core/models/menu.model';
import { MenuApiService } from '../../../core/services/menu-api.service';
import { ItemEditorDialog } from '../item-editor-dialog/item-editor-dialog';
import { ModifierGroupsListDialog } from '../modifier-groups-list-dialog/modifier-groups-list-dialog';

@Component({
  selector: 'app-menu-management',
  imports: [DecimalPipe, ItemEditorDialog, ModifierGroupsListDialog],
  templateUrl: './menu-management.html',
  styleUrl: './menu-management.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class MenuManagement {
  private readonly menuApi = inject(MenuApiService);

  readonly branchId = input.required<string>();

  readonly categories = signal<MenuCategory[]>([]);
  readonly selectedCategoryId = signal<string | null>(null);
  readonly items = signal<MenuItem[]>([]);
  readonly modifierGroups = signal<ModifierGroup[]>([]);

  readonly loadingCategories = signal(true);
  readonly loadingItems = signal(false);
  readonly error = signal<string | null>(null);

  readonly addingCategory = signal(false);
  readonly newCategoryName = signal('');
  readonly editingCategoryId = signal<string | null>(null);
  readonly editingCategoryName = signal('');

  readonly showItemDialog = signal(false);
  readonly editingItem = signal<MenuItem | null>(null);
  readonly showGroupsListDialog = signal(false);
  readonly actioningId = signal<string | null>(null);

  readonly sortedCategories = computed(() => [...this.categories()].sort((a, b) => a.sortOrder - b.sortOrder));
  readonly selectedCategory = computed(() => this.categories().find((c) => c.id === this.selectedCategoryId()) ?? null);

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.loadCategories(branchId);
      this.loadModifierGroups(branchId);
    });

    effect(() => {
      const categoryId = this.selectedCategoryId();
      if (!categoryId) {
        this.items.set([]);
        return;
      }
      this.loadItems(categoryId);
    });
  }

  loadCategories(branchId: string): void {
    this.loadingCategories.set(true);
    this.error.set(null);
    this.menuApi.getCategories(branchId).subscribe({
      next: (categories) => {
        this.categories.set(categories);
        this.loadingCategories.set(false);
        if (!this.selectedCategoryId() && categories.length > 0) {
          this.selectedCategoryId.set([...categories].sort((a, b) => a.sortOrder - b.sortOrder)[0].id);
        }
      },
      error: () => {
        this.error.set('Could not load categories.');
        this.loadingCategories.set(false);
      },
    });
  }

  loadModifierGroups(branchId: string): void {
    this.menuApi.getModifierGroups(branchId).subscribe({ next: (groups) => this.modifierGroups.set(groups) });
  }

  loadItems(categoryId: string): void {
    this.loadingItems.set(true);
    this.menuApi.getItems(categoryId).subscribe({
      next: (items) => {
        this.items.set(items);
        this.loadingItems.set(false);
      },
      error: () => this.loadingItems.set(false),
    });
  }

  selectCategory(category: MenuCategory): void {
    this.selectedCategoryId.set(category.id);
  }

  startAddCategory(): void {
    this.addingCategory.set(true);
    this.newCategoryName.set('');
  }

  cancelAddCategory(): void {
    this.addingCategory.set(false);
  }

  saveNewCategory(): void {
    const name = this.newCategoryName().trim();
    if (!name) {
      return;
    }
    this.menuApi.createCategory(this.branchId(), name).subscribe({
      next: (category) => {
        this.categories.update((list) => [...list, category]);
        this.addingCategory.set(false);
        if (!this.selectedCategoryId()) {
          this.selectedCategoryId.set(category.id);
        }
      },
    });
  }

  startRenameCategory(category: MenuCategory): void {
    this.editingCategoryId.set(category.id);
    this.editingCategoryName.set(category.name);
  }

  cancelRenameCategory(): void {
    this.editingCategoryId.set(null);
  }

  saveRenameCategory(category: MenuCategory): void {
    const name = this.editingCategoryName().trim();
    if (!name) {
      return;
    }
    this.menuApi.updateCategory(category.id, name).subscribe({
      next: (updated) => {
        this.categories.update((list) => list.map((c) => (c.id === updated.id ? updated : c)));
        this.editingCategoryId.set(null);
      },
    });
  }

  deleteCategory(category: MenuCategory): void {
    if (!confirm(`Delete category "${category.name}"?`)) {
      return;
    }
    this.menuApi.deleteCategory(category.id).subscribe({
      next: () => {
        this.categories.update((list) => list.filter((c) => c.id !== category.id));
        if (this.selectedCategoryId() === category.id) {
          const remaining = this.sortedCategories();
          this.selectedCategoryId.set(remaining.length ? remaining[0].id : null);
        }
      },
      error: (err) => alert(err.error?.title ?? 'This category still has items in it — remove or move them first.'),
    });
  }

  moveCategory(category: MenuCategory, direction: -1 | 1): void {
    const ordered = this.sortedCategories();
    const index = ordered.findIndex((c) => c.id === category.id);
    const swapIndex = index + direction;
    if (swapIndex < 0 || swapIndex >= ordered.length) {
      return;
    }
    const reordered = [...ordered];
    [reordered[index], reordered[swapIndex]] = [reordered[swapIndex], reordered[index]];
    this.menuApi.reorderCategories(this.branchId(), reordered.map((c) => c.id)).subscribe({
      next: (categories) => this.categories.set(categories),
    });
  }

  openAddItem(): void {
    this.editingItem.set(null);
    this.showItemDialog.set(true);
  }

  openEditItem(item: MenuItem): void {
    this.editingItem.set(item);
    this.showItemDialog.set(true);
  }

  closeItemDialog(): void {
    this.showItemDialog.set(false);
  }

  onItemSaved(): void {
    this.showItemDialog.set(false);
    this.loadCategories(this.branchId());
    const categoryId = this.selectedCategoryId();
    if (categoryId) {
      this.loadItems(categoryId);
    }
  }

  toggleAvailability(item: MenuItem): void {
    this.actioningId.set(item.id);
    this.menuApi.toggleItemAvailability(item.id).subscribe({
      next: (updated) => {
        this.actioningId.set(null);
        this.items.update((list) => list.map((i) => (i.id === updated.id ? updated : i)));
      },
      error: () => this.actioningId.set(null),
    });
  }

  deleteItem(item: MenuItem): void {
    if (!confirm(`Delete "${item.name}"?`)) {
      return;
    }
    this.actioningId.set(item.id);
    this.menuApi.deleteItem(item.id).subscribe({
      next: () => {
        this.actioningId.set(null);
        this.items.update((list) => list.filter((i) => i.id !== item.id));
        this.loadCategories(this.branchId());
      },
      error: () => this.actioningId.set(null),
    });
  }

  onModifierGroupCreatedFromItemDialog(group: ModifierGroup): void {
    this.modifierGroups.update((list) => [...list, group]);
  }

  openGroupsListDialog(): void {
    this.showGroupsListDialog.set(true);
  }

  closeGroupsListDialog(): void {
    this.showGroupsListDialog.set(false);
  }

  onGroupSavedFromListDialog(group: ModifierGroup): void {
    this.modifierGroups.update((list) => {
      const exists = list.some((g) => g.id === group.id);
      return exists ? list.map((g) => (g.id === group.id ? group : g)) : [...list, group];
    });
  }
}
