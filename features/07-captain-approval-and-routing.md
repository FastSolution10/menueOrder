# Captain Approval & Routing

## Target
Give a human checkpoint on every ordered item before it reaches the kitchen/bar — both as a quality/availability check and as the primary defense against QR abuse — and route approved items to the correct preparation station.

## Actors / Roles
- **Captain / Admin / Owner** — approve, reject, route.
- **Kitchen** — receives routed tickets (downstream, see [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md)).

## Screens & Controls

### Approval Queue
- List of Pending items across all active tables in the branch: Table Number, Customer, Item + modifiers, quantity, time submitted.
- Filters: by table, by age (oldest first by default).
- Row actions: "Approve" (single item), "Reject" (single item, requires a reason from a short pick-list: Out of stock / Duplicate / Customer cancelled / Other).
- Bulk action: "Approve all" for a table (still logs each item individually).

### Table Drill-in
- The same queue, scoped to one table, grouped by Customer Session — used when a Captain is standing at that table.

## Behavior & Business Rules
- Approval is **per item**, not per whole order — an `Order` can end up partially approved (some items Approved, one Rejected) without blocking the rest.
- Approving an item assigns it to its `Item.Station` (Kitchen, Bar, Dessert, etc.) and creates/updates that station's ticket (see [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md)).
- Rejecting an item requires a reason; the customer sees the rejection + reason in their "My Orders" view; rejected items never reach a station and are excluded from the bill.
- Every approval/rejection is written to the Audit Log with Captain identity, timestamp, table, and item (see [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)).
- Multiple items from one Order that belong to different stations are split into separate station tickets automatically on approval (e.g. Burger+Fries → Kitchen ticket, Pepsi → Bar ticket), all still traceable back to the same Order/Customer/Table for billing.

## Flow
1. Customer submits an order → its items land in the Approval Queue as Pending.
2. Captain reviews an item → Approve (routes to its station, creates/updates a ticket) or Reject (with reason, customer notified).
3. Repeats per item; the queue updates in real time as new orders come in from any customer at any table.
4. Once approved, the item's status becomes visible to the customer and to the assigned station.

## Related Features
[Cart & Ordering](06-cart-and-ordering.md) · [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md) · [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md) · [Roles & Permissions](02-roles-and-permissions.md)
