# Table Session & Customer Session

## Target
Turn a QR scan into a live, secure ordering session tied to a physical table, that supports multiple people at the same table ordering independently.

## Actors / Roles
- **Client** — creates/joins a session by scanning.
- **Captain** — can view/monitor active sessions for their branch; can start a **Manual** order on a customer's behalf.

## Screens & Controls

### Landing / Scan Result (customer web app)
- On scan: branch name/logo, table number, "Checking location..." spinner, then either the menu (success) or an error state ("Please enable location to continue" / "You must be at the restaurant to order").
- "Join as new customer" vs "Continue previous session" (if the browser already holds a session token for this table).

### Table Session Monitor (Captain view)
- List of active tables: Table Number, Status (Active/Bill Requested/Paid/Closed), number of active Customer Sessions, elapsed time.
- Drill-in: per-table view showing each Customer Session (A, B, C...) and their orders.

## Behavior & Business Rules
- Scanning a table's static QR resolves the token → validates Table Status is Available/Occupied (not Closed/Maintenance) → runs the geofence check (see [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)).
- On success: if no `TableSession` is currently Active for that table, one is created (Table Status → Occupied); if one already exists, the new customer joins it as a new `CustomerSession`.
- Each `CustomerSession` is a guest identity scoped to that browser/device for the lifetime of the Table Session — no login, no persistent account (per V1 scope).
- Each `CustomerSession` has its own cart, independent of other customers at the same table (see [Cart & Ordering](06-cart-and-ordering.md)).
- **Manual Captain Ordering**: a Captain can create/append to a `CustomerSession`'s order directly from the Captain view — used when a customer's location check fails, has no smartphone, or asks staff to order for them.
- A `TableSession` moves to **Bill Requested** when a check is generated (see [Table Account & Split Bill](10-table-account-and-split-bill.md)), at which point no further `CustomerSession` or cart activity is accepted on it.

## Flow
1. Customer scans the QR at Table 12.
2. Browser requests location permission → coordinates sent with the session request.
3. Backend validates the token + table status + geofence distance.
4. Pass → a Table Session for Table 12 is created (or joined if already active) → a new Customer Session is issued to this browser → the menu loads.
5. A second customer at the same table scans the same QR from their own phone → joins the same Table Session as a second, independent Customer Session.
6. The Captain, watching the Table Session Monitor, sees both customer sessions and their carts/orders live.
7. If a customer's device fails the location check, they ask the Captain, who opens Table 12 in the Captain view and places a Manual order on their behalf.

## Related Features
[Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md) · [Cart & Ordering](06-cart-and-ordering.md) · [Table Account & Split Bill](10-table-account-and-split-bill.md) · [Table & QR Generation](03-table-and-qr-generation.md)
