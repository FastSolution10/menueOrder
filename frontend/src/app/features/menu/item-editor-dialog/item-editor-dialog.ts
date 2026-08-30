import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MenuCategory, MenuItem, MenuItemAvailability, ModifierGroup } from '../../../core/models/menu.model';
import { Station } from '../../../core/models/staff.model';
import { MenuApiService } from '../../../core/services/menu-api.service';
import { StationApiService } from '../../../core/services/station-api.service';
import { ModifierGroupEditorDialog } from '../modifier-group-editor-dialog/modifier-group-editor-dialog';

@Component({
  selector: 'app-item-editor-dialog',
  imports: [ReactiveFormsModule, ModifierGroupEditorDialog],
  templateUrl: './item-editor-dialog.html',
  styleUrl: './item-editor-dialog.scss',
})
export class ItemEditorDialog {
  private readonly fb = inject(FormBuilder);
  private readonly menuApi = inject(MenuApiService);
  private readonly stationApi = inject(StationApiService);

  readonly branchId = input.required<string>();
  readonly categories = input.required<MenuCategory[]>();
  readonly modifierGroups = input.required<ModifierGroup[]>();
  readonly defaultCategoryId = input<string | null>(null);
  readonly editingItem = input<MenuItem | null>(null);

  readonly closed = output<void>();
  readonly saved = output<MenuItem>();
  readonly modifierGroupCreated = output<ModifierGroup>();

  readonly isEditMode = computed(() => !!this.editingItem());
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly selectedGroupIds = signal<string[]>([]);
  readonly showGroupDialog = signal(false);
  readonly stations = signal<Station[]>([]);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    description: [''],
    photoUrl: [''],
    price: [0, [Validators.required, Validators.min(0)]],
    categoryId: this.fb.nonNullable.control('', Validators.required),
    availability: this.fb.nonNullable.control<MenuItemAvailability>('Available'),
    stationId: [''],
  });

  constructor() {
    effect(() => {
      const branchId = this.branchId();
      this.stationApi.getAllForBranch(branchId).subscribe({ next: (stations) => this.stations.set(stations) });
    });

    effect(() => {
      const item = this.editingItem();
      if (!item) {
        this.form.reset({
          name: '',
          description: '',
          photoUrl: '',
          price: 0,
          categoryId: this.defaultCategoryId() ?? '',
          availability: 'Available',
          stationId: '',
        });
        this.selectedGroupIds.set([]);
        return;
      }
      this.form.setValue({
        name: item.name,
        description: item.description ?? '',
        photoUrl: item.photoUrl ?? '',
        price: item.price,
        categoryId: item.categoryId,
        availability: item.availability,
        stationId: item.stationId ?? '',
      });
      this.selectedGroupIds.set([...item.modifierGroupIds]);
    });
  }

  toggleGroup(groupId: string): void {
    this.selectedGroupIds.update((ids) => (ids.includes(groupId) ? ids.filter((id) => id !== groupId) : [...ids, groupId]));
  }

  onPhotoSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) {
      return;
    }
    const reader = new FileReader();
    reader.onload = () => this.form.controls.photoUrl.setValue(reader.result as string);
    reader.readAsDataURL(file);
  }

  openNewGroupDialog(): void {
    this.showGroupDialog.set(true);
  }

  closeGroupDialog(): void {
    this.showGroupDialog.set(false);
  }

  onGroupSaved(group: ModifierGroup): void {
    this.showGroupDialog.set(false);
    this.modifierGroupCreated.emit(group);
    this.selectedGroupIds.update((ids) => [...ids, group.id]);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.error.set(null);
    this.saving.set(true);
    const value = this.form.getRawValue();
    const editing = this.editingItem();
    const basePayload = {
      categoryId: value.categoryId,
      name: value.name,
      description: value.description || null,
      photoUrl: value.photoUrl || null,
      price: value.price,
      stationId: value.stationId || null,
      modifierGroupIds: this.selectedGroupIds(),
    };
    const request = editing
      ? this.menuApi.updateItem(editing.id, { ...basePayload, availability: value.availability })
      : this.menuApi.createItem(this.branchId(), basePayload);

    request.subscribe({
      next: (item) => {
        this.saving.set(false);
        this.saved.emit(item);
      },
      error: (err) => {
        this.saving.set(false);
        this.error.set(err.error?.title ?? 'Could not save this item. Please try again.');
      },
    });
  }

  close(): void {
    this.closed.emit();
  }
}
