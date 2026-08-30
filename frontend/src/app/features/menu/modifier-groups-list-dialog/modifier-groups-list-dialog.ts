import { Component, inject, input, output, signal } from '@angular/core';
import { ModifierGroup } from '../../../core/models/menu.model';
import { ModifierGroupEditorDialog } from '../modifier-group-editor-dialog/modifier-group-editor-dialog';

@Component({
  selector: 'app-modifier-groups-list-dialog',
  imports: [ModifierGroupEditorDialog],
  templateUrl: './modifier-groups-list-dialog.html',
  styleUrl: './modifier-groups-list-dialog.scss',
})
export class ModifierGroupsListDialog {
  readonly branchId = input.required<string>();
  readonly groups = input.required<ModifierGroup[]>();

  readonly closed = output<void>();
  readonly groupSaved = output<ModifierGroup>();

  readonly editingGroup = signal<ModifierGroup | null>(null);
  readonly showEditor = signal(false);

  openNew(): void {
    this.editingGroup.set(null);
    this.showEditor.set(true);
  }

  openEdit(group: ModifierGroup): void {
    this.editingGroup.set(group);
    this.showEditor.set(true);
  }

  closeEditor(): void {
    this.showEditor.set(false);
  }

  onSaved(group: ModifierGroup): void {
    this.showEditor.set(false);
    this.groupSaved.emit(group);
  }

  close(): void {
    this.closed.emit();
  }
}
