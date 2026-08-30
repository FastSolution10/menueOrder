export type PaymentMethod = 'Cash' | 'InstaPay' | 'Wallet' | 'Card' | 'Other';

export interface Payment {
  id: string;
  amount: number;
  method: PaymentMethod;
  reference: string | null;
  isConfirmed: boolean;
  customerSessionId: string | null;
  customerSessionLabel: string | null;
  recordedAt: string;
}

export interface PaymentSummary {
  tableSessionId: string;
  grandTotal: number;
  totalConfirmedPaid: number;
  remaining: number;
  canClose: boolean;
  payments: Payment[];
}

export interface Receipt {
  id: string;
  tableSessionId: string;
  tableNumber: number;
  grandTotal: number;
  closedAt: string;
}
