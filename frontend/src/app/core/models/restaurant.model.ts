export type BranchStatus = 'Active' | 'Inactive';

export interface Restaurant {
  id: string;
  name: string;
  legalName?: string | null;
  logoUrl?: string | null;
  defaultCurrency: string;
  branchCount: number;
}

export interface RestaurantPayload {
  name: string;
  legalName?: string | null;
  logoUrl?: string | null;
  defaultCurrency: string;
}

export interface OpeningHour {
  day: string;
  open: string;
  close: string;
  closed: boolean;
}

export interface Branch {
  id: string;
  restaurantId: string;
  name: string;
  address: string;
  city: string;
  status: BranchStatus;
  latitude: number | null;
  longitude: number | null;
  geofenceRadiusMeters: number;
  taxRatePercent: number;
  serviceChargePercent: number;
  currencyOverride?: string | null;
  openingHours: OpeningHour[];
  tableCount: number;
  menuItemCount: number;
  maxOrdersPerCustomerSessionPerWindow: number;
  rateLimitWindowMinutes: number;
}

export interface BranchPayload {
  name: string;
  address: string;
  city: string;
  latitude: number | null;
  longitude: number | null;
  geofenceRadiusMeters: number;
  taxRatePercent: number;
  serviceChargePercent: number;
  currencyOverride?: string | null;
  openingHours: OpeningHour[];
  maxOrdersPerCustomerSessionPerWindow: number;
  rateLimitWindowMinutes: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
