import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateMenuItemPayload,
  MenuCategory,
  MenuItem,
  ModifierGroup,
  ModifierGroupPayload,
  UpdateMenuItemPayload,
} from '../models/menu.model';

@Injectable({ providedIn: 'root' })
export class MenuApiService {
  private readonly http = inject(HttpClient);
  private readonly branchesUrl = `${environment.apiUrl}/v1/branches`;
  private readonly categoriesUrl = `${environment.apiUrl}/v1/menu-categories`;
  private readonly itemsUrl = `${environment.apiUrl}/v1/menu-items`;
  private readonly groupsUrl = `${environment.apiUrl}/v1/modifier-groups`;

  getCategories(branchId: string): Observable<MenuCategory[]> {
    return this.http.get<MenuCategory[]>(`${this.branchesUrl}/${branchId}/menu-categories`);
  }

  createCategory(branchId: string, name: string): Observable<MenuCategory> {
    return this.http.post<MenuCategory>(`${this.branchesUrl}/${branchId}/menu-categories`, { name });
  }

  updateCategory(id: string, name: string): Observable<MenuCategory> {
    return this.http.put<MenuCategory>(`${this.categoriesUrl}/${id}`, { name });
  }

  deleteCategory(id: string): Observable<void> {
    return this.http.delete<void>(`${this.categoriesUrl}/${id}`);
  }

  reorderCategories(branchId: string, orderedCategoryIds: string[]): Observable<MenuCategory[]> {
    return this.http.post<MenuCategory[]>(`${this.branchesUrl}/${branchId}/menu-categories/reorder`, {
      orderedCategoryIds,
    });
  }

  getItems(categoryId: string): Observable<MenuItem[]> {
    return this.http.get<MenuItem[]>(`${this.categoriesUrl}/${categoryId}/items`);
  }

  createItem(branchId: string, payload: CreateMenuItemPayload): Observable<MenuItem> {
    return this.http.post<MenuItem>(`${this.branchesUrl}/${branchId}/menu-items`, payload);
  }

  updateItem(id: string, payload: UpdateMenuItemPayload): Observable<MenuItem> {
    return this.http.put<MenuItem>(`${this.itemsUrl}/${id}`, payload);
  }

  toggleItemAvailability(id: string): Observable<MenuItem> {
    return this.http.post<MenuItem>(`${this.itemsUrl}/${id}/toggle-availability`, {});
  }

  deleteItem(id: string): Observable<void> {
    return this.http.delete<void>(`${this.itemsUrl}/${id}`);
  }

  getModifierGroups(branchId: string): Observable<ModifierGroup[]> {
    return this.http.get<ModifierGroup[]>(`${this.branchesUrl}/${branchId}/modifier-groups`);
  }

  createModifierGroup(branchId: string, payload: ModifierGroupPayload): Observable<ModifierGroup> {
    return this.http.post<ModifierGroup>(`${this.branchesUrl}/${branchId}/modifier-groups`, payload);
  }

  updateModifierGroup(id: string, payload: ModifierGroupPayload): Observable<ModifierGroup> {
    return this.http.put<ModifierGroup>(`${this.groupsUrl}/${id}`, payload);
  }
}
