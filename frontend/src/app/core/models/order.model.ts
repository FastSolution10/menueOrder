export type ModifierSelectionType = 'RequiredSingle' | 'RequiredMulti' | 'Optional';
export type OrderItemStatus = 'PendingApproval' | 'Approved' | 'Rejected' | 'Preparing' | 'Ready' | 'Served' | 'Cancelled';

export interface BranchMenuModifier {
  id: string;
  name: string;
  priceAdjustment: number;
}

export interface BranchMenuModifierGroup {
  id: string;
  name: string;
  selectionType: ModifierSelectionType;
  maxQuantity: number;
  modifiers: BranchMenuModifier[];
}

export interface BranchMenuItem {
  id: string;
  name: string;
  description: string | null;
  photoUrl: string | null;
  price: number;
  modifierGroups: BranchMenuModifierGroup[];
}

export interface BranchMenuCategory {
  id: string;
  name: string;
  items: BranchMenuItem[];
}

export interface BranchMenu {
  branchId: string;
  branchName: string;
  categories: BranchMenuCategory[];
}

export interface CartLine {
  menuItemId: string;
  name: string;
  unitPrice: number;
  quantity: number;
  selectedModifiers: BranchMenuModifier[];
}

export interface CartLinePayload {
  menuItemId: string;
  quantity: number;
  selectedModifierIds: string[];
}

export interface OrderItemModifier {
  id: string;
  name: string;
  priceAdjustment: number;
}

export interface OrderItem {
  id: string;
  menuItemId: string;
  name: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
  status: OrderItemStatus;
  rejectionReason: string | null;
  modifiers: OrderItemModifier[];
}

export interface Order {
  id: string;
  tableSessionId: string;
  customerSessionId: string;
  submittedAt: string;
  items: OrderItem[];
}
