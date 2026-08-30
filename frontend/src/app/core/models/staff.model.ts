export type Role = 'Owner' | 'Admin' | 'Captain' | 'Kitchen';
export type StaffStatus = 'Active' | 'Suspended';
export type StationOutputMode = 'Kds' | 'Printer' | 'Both';

export interface Station {
  id: string;
  branchId: string;
  name: string;
  outputMode: StationOutputMode;
}

export interface StaffAssignment {
  id: string;
  role: Role;
  branchId: string | null;
  branchName: string | null;
  stationIds: string[];
  stationNames: string[];
}

export interface StaffUser {
  id: string;
  restaurantId: string;
  name: string;
  email: string | null;
  phone: string | null;
  status: StaffStatus;
  lastLoginAt: string | null;
  assignments: StaffAssignment[];
  /** Only ever populated on the response to create/reset-password — shown once, never re-fetchable. */
  temporaryPassword?: string | null;
}

export interface CreateStaffUserPayload {
  name: string;
  email: string | null;
  phone: string | null;
  role: Role;
  branchIds: string[];
  stationIds: string[];
}

export interface UpdateStaffUserRolesPayload {
  role: Role;
  branchIds: string[];
  stationIds: string[];
}

export interface CreateOwnerPayload {
  name: string;
  email: string;
  password: string;
}

export interface LoginPayload {
  emailOrPhone: string;
  password: string;
}

export interface AuthResult {
  accessToken: string;
  expiresAtUtc: string;
  user: StaffUser;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
