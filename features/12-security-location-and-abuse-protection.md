# Security, Location & Abuse Protection

## Target
Make sure that a static, publicly-scannable QR code can't be abused (photographed and shared, scanned from off-site, spammed) while keeping the customer experience frictionless.

## Actors / Roles
- **Owner / Admin** — configures geofence radius, reviews audit log, revokes QR tokens.
- **Captain** — front-line approval acts as the human backstop on every item regardless of automated checks.

## Screens & Controls

### Branch Security Settings
- Geofence Radius (meters) field, per branch.
- Rate limit settings (max orders per Customer Session per time window) — sensible defaults, editable by Admin.

### Audit Log Viewer
- Filterable list: Timestamp, Actor (Captain name / "Client" / system), Action (session created, geofence check pass/fail, item approved/rejected, payment recorded, QR regenerated...), Table, Details.

## Behavior & Business Rules
- **Layers of protection**, all required together: QR Token (opaque, revocable) + Table Session + Customer Session + mandatory per-item Captain Approval + GPS Geofence check.
- **Geofence check**: on Customer Session creation, the browser's Geolocation coordinates are compared (Haversine distance) against the branch's stored Latitude/Longitude; outside the configured radius → session creation is blocked with a clear message. Re-checked again on order submission as defense-in-depth against a session link being shared with someone off-site.
- If geolocation is denied/unavailable, self-ordering is blocked; the customer's only path is a **Manual Order** placed by a Captain (see [Table Session & Customer Session](05-table-session-and-customer-session.md)) — this is the designed fallback, not an error state to "fix."
- **Rate limiting**: caps on order submissions per Customer Session per minute/hour to blunt spam/scripted abuse.
- **Session expiration**: a Customer/Table Session with no activity for a configurable window is auto-expired.
- **QR revocation**: Admin can regenerate a table's QR token at any time (see [Table & QR Generation](03-table-and-qr-generation.md)), instantly invalidating old printed codes.
- Every security-relevant event (geofence pass/fail, approval/rejection, payment, QR regeneration, session expiry) writes to the immutable Audit Log.
- **Not in V1** (documented future scope): Wi-Fi/local-network verification as an additional layer, offline/local-gateway mode.

## Flow
1. Customer scans the QR → browser prompts for location permission.
2. Coordinates + QR token are sent to the backend → backend validates token validity, table status, and geofence distance.
3. Pass → Customer Session created, Audit Log entry recorded (pass).
4. Fail (out of range, denied, or expired token) → session blocked, Audit Log entry recorded (fail) with reason, customer shown an explanatory message and pointed to ask staff for a Manual Order.
5. Throughout the session, every order submission re-validates rate limits and re-attaches location; every Captain approval/rejection and every payment event is logged.
6. If abuse is suspected (e.g. repeated fails from the same token), Admin reviews the Audit Log and can regenerate that table's QR.

## Related Features
[Table Session & Customer Session](05-table-session-and-customer-session.md) · [Table & QR Generation](03-table-and-qr-generation.md) · [Captain Approval & Routing](07-captain-approval-and-routing.md) · [Roles & Permissions](02-roles-and-permissions.md)
