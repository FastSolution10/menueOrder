import { Order } from './order.model';

export type TableSessionStatus = 'Active' | 'BillRequested' | 'Paid' | 'Closed';
export type CustomerSessionStatus = 'Active' | 'Expired';

export interface TableSessionSummary {
  id: string;
  tableId: string;
  tableNumber: number;
  status: TableSessionStatus;
  activeCustomerSessionCount: number;
  startedAt: string;
}

export interface CustomerSessionInfo {
  id: string;
  label: string;
  isManual: boolean;
  status: CustomerSessionStatus;
  lastActivityAt: string;
  orders: Order[];
}

export interface TableSessionDetail {
  id: string;
  tableId: string;
  tableNumber: number;
  status: TableSessionStatus;
  startedAt: string;
  customerSessions: CustomerSessionInfo[];
}

export interface ScanResult {
  tableSessionId: string;
  customerSessionId: string;
  customerSessionToken: string;
  customerSessionLabel: string;
  tableId: string;
  tableNumber: number;
  branchId: string;
  branchName: string;
}
