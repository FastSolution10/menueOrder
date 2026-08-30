import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModifierGroup, ModifierRowInput, ModifierSelectionType } from '../../../core/models/menu.model';
import { MenuApiService } from '../../../core/services/menu-api.service';

@Component({
  selector: 'app-modifier-group-editor-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './modifier-group-editor-dialog.html',
  styleUrl: './modifier-group-editor-dialog.scss',
})
export class ModifierGroupEditorDialog {
  private readonly fb = inject(FormBuilder);
  private readonly menuApi = inject(MenuApiService);

  readonly branchId = input.required<string>();
  readonly editingGroup = input<ModifierGroup | null>(null);

  readonly closed = output<void>();
  readonly saved = output<ModifierGroup>();

  readonly isEditMode = computed(() => !!this.editingGroup());
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly rows = signal<ModifierRowInput[]>([]);

  readonly form = this.fb.nonNullable.group({
    name: ['', Validators.required],
    selectionType: this.fb.nonNullable.control<ModifierSelectionType>('Optional', Validators.required),
    maxQuantity: [1, [Validators.required, Validators.min(1)]],
  });

  constructor() {
    effect(() => {
      const group = this.editingGroup();
      if (!group) {
        this.form.reset({ name: '', selectionType: 'Optional', maxQuantity: 1 });
        this.rows.set([]);
        return;
      }
      this.form.setValue({ name: group.name, selectionType: group.selectionType, maxQuantity: group.maxQuantity });
      this.rows.set(group.modifiers.map((m) => ({ id: m.id, name: m.name, priceAdjustment: m.priceAdjustment, isAvailable: m.isAvailable })));
    });
  }

  addRow(): void {
    this.rows.update((rows) => [...rows, { id: null, name: '', priceAdjustment: 0, isAvailable: true }]);
  }

  removeRow(index: number): void {
    this.rows.update((rows) => rows.filter((_, i) => i !== index));
  }

  updateRow(index: number, patch: Partial<ModifierRowInput>): void {
    this.rows.update((rows) => rows.map((row, i) => (i === index ? { ...row, ...patch } : row)));
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const rows = this.rows();
    if (rows.some((r) => !r.name.trim())) {
      this.error.set('Every modifier row needs a name.');
      return;
    }

    this.error.set(null);
    this.saving.set(true);
    const value = this.form.getRawValue();
    const payload = { name: value.name, selectionType: value.selectionType, maxQuantity: value.maxQuantity, modifiers: rows };
    const editing = this.editingGroup();

    const request = editing
      ? this.menuApi.updateModifierGroup(editing.id, payload)
      : this.menuApi.createModifierGroup(this.branchId(), payload);

    request.subscribe({
      next: (group) => {
        this.saving.set(false);
        this.saved.emit(group);
      },
      error: (err) => {
        this.saving.set(false);
        this.error.set(err.error?.title ?? 'Could not save this modifier group. Please try again.');
      },
    });
  }

  close(): void {
    this.closed.emit();
  }
}
