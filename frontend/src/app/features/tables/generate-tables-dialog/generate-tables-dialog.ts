import { Component, effect, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RestaurantTable } from '../../../core/models/table.model';
import { TableApiService } from '../../../core/services/table-api.service';

@Component({
  selector: 'app-generate-tables-dialog',
  imports: [ReactiveFormsModule],
  templateUrl: './generate-tables-dialog.html',
  styleUrl: './generate-tables-dialog.scss',
})
export class GenerateTablesDialog {
  private readonly fb = inject(FormBuilder);
  private readonly tableApi = inject(TableApiService);

  readonly branchId = input.required<string>();
  readonly nextTableNumber = input.required<number>();

  readonly closed = output<void>();
  readonly generated = output<RestaurantTable[]>();

  readonly saving = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    count: [10, [Validators.required, Validators.min(1), Validators.max(200)]],
    startingNumber: this.fb.control<number | null>(null, [Validators.required, Validators.min(1)]),
  });

  readonly previewText = signal('');

  constructor() {
    effect(() => {
      this.form.controls.startingNumber.setValue(this.nextTableNumber());
      this.previewText.set(this.buildPreview());
    });

    this.form.valueChanges.subscribe(() => this.previewText.set(this.buildPreview()));
  }

  private buildPreview(): string {
    const { count, startingNumber } = this.form.getRawValue();
    if (!count || count < 1 || !startingNumber || startingNumber < 1) {
      return '';
    }
    const end = startingNumber + count - 1;
    return count === 1 ? `Table ${startingNumber}` : `Tables ${startingNumber}–${end}`;
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.error.set(null);
    this.saving.set(true);
    const value = this.form.getRawValue();
    this.tableApi.generate(this.branchId(), value.count, value.startingNumber).subscribe({
      next: (tables) => {
        this.saving.set(false);
        this.generated.emit(tables);
      },
      error: (err) => {
        this.saving.set(false);
        this.error.set(err.error?.title ?? 'Could not generate tables. Please try again.');
      },
    });
  }

  close(): void {
    this.closed.emit();
  }
}
