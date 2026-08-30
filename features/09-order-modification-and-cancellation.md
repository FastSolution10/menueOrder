# Order Modification & Cancellation

## Target
Allow legitimate changes to an order after submission (customer changed their mind, kitchen ran out of an ingredient) without letting anyone bypass the approval/audit safety net.

## Actors / Roles
- **Captain / Admin / Owner** — can modify or cancel; **Client** requests changes through the Captain (no self-service edit of an already-submitted item in V1).

## Screens & Controls

### Order Item Detail (Captain / Table Drill-in)
- Shows the current status of an item; if status is Pending or Approved-but-not-yet-Ready: "Modify Quantity", "Cancel Item" buttons.
- If already Preparing/Ready/Served: modification is blocked in the UI, only "Cancel" with a strong warning (kitchen has already spent effort) — requires Admin confirmation for anything past Preparing.

## Behavior & Business Rules
- Any modification or cancellation after an item has left `Pending` status requires Captain (or higher) action — a Client can never directly edit a submitted item, only ask staff.
- Cancelling an item that already has a station ticket updates/removes it from that ticket in real time.
- Every modification/cancellation is Audit Logged with who, when, what changed, and why (a free-text reason field is required for anything past `Approved`).
- Cancelled/rejected items are excluded from the Table Account total; if a customer already saw it reflected on a previewed check, the check recalculates.

## Flow
1. Customer asks staff to remove an item or change its quantity.
2. Captain opens the item in the Table Drill-in → if still Pending/Approved, adjusts quantity or cancels directly.
3. If the item is already Preparing/Ready, the Captain escalates to Admin confirmation before cancelling (to acknowledge wasted prep).
4. The change is logged, the station ticket updates, and the running Table Account reflects the new total immediately.

## Related Features
[Captain Approval & Routing](07-captain-approval-and-routing.md) · [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md) · [Table Account & Split Bill](10-table-account-and-split-bill.md) · [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)
