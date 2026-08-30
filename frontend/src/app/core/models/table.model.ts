export type TableStatus = 'Available' | 'Occupied' | 'Reserved' | 'Closed' | 'Maintenance';

export interface RestaurantTable {
  id: string;
  branchId: string;
  tableNumber: number;
  status: TableStatus;
  qrToken: string;
  qrGeneratedAt: string;
}
