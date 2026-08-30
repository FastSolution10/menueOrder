# Restaurant QR Ordering System — Feature Specs (V1)

Each feature is documented in its own file: **target**, **actors**, **screens & controls**, **behavior/business rules**, and a step-by-step **flow**.

1. [Restaurant & Branch Management](01-restaurant-and-branch-management.md) — Owner sets up the restaurant and its branches.
2. [Roles & Permissions](02-roles-and-permissions.md) — Owner/Admin/Captain/Kitchen/Client roles and what each can do.
3. [Table & QR Generation](03-table-and-qr-generation.md) — bulk-generate printable QR codes per table.
4. [Menu Management](04-menu-management.md) — branch-owned categories, items, prices, modifiers.
5. [Table Session & Customer Session](05-table-session-and-customer-session.md) — QR scan to per-customer cart session.
6. [Cart & Ordering](06-cart-and-ordering.md) — building a cart and submitting an order.
7. [Captain Approval & Routing](07-captain-approval-and-routing.md) — per-item approval and station routing.
8. [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md) — ticket lifecycle, KDS vs printer.
9. [Order Modification & Cancellation](09-order-modification-and-cancellation.md) — changing an already-submitted order.
10. [Table Account & Split Bill](10-table-account-and-split-bill.md) — the check, grouped by customer.
11. [Payments & Session Closing](11-payments-and-session-closing.md) — paying the check and freeing the table.
12. [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md) — geofencing, QR abuse protection, audit log.
13. [Real-Time Notifications](13-realtime-notifications.md) — live sync across all roles.
14. [Future Scope (Deferred)](14-future-scope-deferred.md) — items explicitly out of V1.

## Reading order

If you're new to the spec, read in file order — each feature links forward/backward to the ones it depends on. Roles (`02`) and Table & QR (`03`) are foundational; everything else builds on them.
