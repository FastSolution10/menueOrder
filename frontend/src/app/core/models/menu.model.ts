export type MenuItemAvailability = 'Available' | 'Unavailable' | 'TemporarilyUnavailable';
export type ModifierSelectionType = 'RequiredSingle' | 'RequiredMulti' | 'Optional';

export interface MenuCategory {
  id: string;
  branchId: string;
  name: string;
  sortOrder: number;
  itemCount: number;
}

export interface Modifier {
  id: string;
  name: string;
  priceAdjustment: number;
  isAvailable: boolean;
}

export interface ModifierGroup {
  id: string;
  branchId: string;
  name: string;
  selectionType: ModifierSelectionType;
  maxQuantity: number;
  modifiers: Modifier[];
}

export interface MenuItem {
  id: string;
  branchId: string;
  categoryId: string;
  name: string;
  description: string | null;
  photoUrl: string | null;
  price: number;
  availability: MenuItemAvailability;
  stationId: string | null;
  stationName: string | null;
  modifierGroupIds: string[];
  modifierGroupNames: string[];
}

export interface ModifierRowInput {
  id: string | null;
  name: string;
  priceAdjustment: number;
  isAvailable: boolean;
}

export interface ModifierGroupPayload {
  name: string;
  selectionType: ModifierSelectionType;
  maxQuantity: number;
  modifiers: ModifierRowInput[];
}

export interface CreateMenuItemPayload {
  categoryId: string;
  name: string;
  description: string | null;
  photoUrl: string | null;
  price: number;
  stationId: string | null;
  modifierGroupIds: string[];
}

export interface UpdateMenuItemPayload extends CreateMenuItemPayload {
  availability: MenuItemAvailability;
}
