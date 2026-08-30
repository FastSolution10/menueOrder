import { OrderItem } from './order.model';

export interface TableAccountCustomer {
  customerSessionId: string;
  customerSessionLabel: string;
  items: OrderItem[];
  subtotal: number;
  discountShare: number;
  taxShare: number;
  serviceChargeShare: number;
  total: number;
}

export interface TableAccount {
  tableSessionId: string;
  tableId: string;
  tableNumber: number;
  guestCount: number;
  startedAt: string;
  customers: TableAccountCustomer[];
  subtotal: number;
  discountAmount: number;
  discountLabel: string | null;
  taxAmount: number;
  serviceChargeAmount: number;
  grandTotal: number;
  isGenerated: boolean;
  checkId: string | null;
  generatedAt: string | null;
}

export interface MyCheck {
  tableNumber: number;
  tableGrandTotal: number;
  myBreakdown: TableAccountCustomer;
}
