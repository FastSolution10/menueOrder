export interface ApprovalQueueItem {
  orderItemId: string;
  orderId: string;
  customerSessionId: string;
  customerSessionLabel: string;
  tableId: string;
  tableNumber: number;
  itemName: string;
  quantity: number;
  modifierNames: string[];
  submittedAt: string;
}

export const REJECTION_REASONS = ['Out of stock', 'Duplicate', 'Customer cancelled', 'Other'] as const;
export type RejectionReason = (typeof REJECTION_REASONS)[number];
