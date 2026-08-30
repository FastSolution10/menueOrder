export interface AuditLogEntry {
  id: string;
  occurredAt: string;
  actorType: string;
  actorName: string | null;
  action: string;
  tableNumber: number | null;
  details: string | null;
  success: boolean;
}
