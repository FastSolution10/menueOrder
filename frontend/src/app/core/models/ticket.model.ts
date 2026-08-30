export type TicketStatus = 'New' | 'Preparing' | 'Ready';

export interface TicketItem {
  orderItemId: string;
  name: string;
  quantity: number;
  modifierNames: string[];
}

export interface Ticket {
  id: string;
  stationId: string;
  tableId: string;
  tableNumber: number;
  status: TicketStatus;
  createdAt: string;
  readyAt: string | null;
  items: TicketItem[];
}
