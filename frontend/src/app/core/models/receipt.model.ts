import { Payment } from './payment.model';
import { TableAccount } from './table-account.model';

export interface Receipt {
  id: string;
  tableSessionId: string;
  tableNumber: number;
  grandTotal: number;
  closedAt: string;
}

export interface ReceiptDetail {
  id: string;
  tableNumber: number;
  grandTotal: number;
  closedAt: string;
  account: TableAccount;
  payments: Payment[];
}
