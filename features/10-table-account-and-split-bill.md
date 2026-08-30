# Table Account & Split Bill

## Target
Produce a single, accurate check for a table that clearly breaks down what each customer at that table ordered, and lock the session once the check is generated.

## Actors / Roles
- **Captain / Admin / Owner** — generates the check, can view/print it.
- **Client** — can view their own portion of the check (and the table total) from their device.

## Screens & Controls

### Table Account View (Captain)
- Header: Table Number, session duration, total guests (Customer Sessions).
- Body: one section per Customer Session, listing their approved/served items with line totals, subtotal per customer.
- Footer: table subtotal, discount/coupon field, tax, service charge, grand total.
- Controls: "Apply Discount/Coupon", "Generate Check" (locks the session), "Print Check".

### Customer Check View (customer web app)
- Read-only version scoped to their own items + subtotal, plus the shared table grand total.

## Behavior & Business Rules
- The check aggregates only items with status Approved/Served (never Pending or Rejected) across every `CustomerSession` in the `TableSession`.
- Split is **by Customer Session** by default — each customer's own items form their own sub-bill automatically, no manual assignment needed.
- A single combined payment for the whole table is still supported (Captain can collect one payment covering the full grand total instead of per-customer).
- Discounts/coupons and Tax/Service Charge apply at the table level (using the branch's configured rates), then are proportionally reflected in each customer's sub-bill for split-bill purposes.
- Generating the check moves `TableSession` to **Bill Requested**: this immediately locks all carts/ordering for that table — see [Table Session & Customer Session](05-table-session-and-customer-session.md). Any further food request means starting a brand-new Table Session once this one is Closed.

## Flow
1. Customers finish ordering; Captain (or a customer, if enabled) requests the check.
2. Captain opens the Table Account View → reviews the auto-grouped per-customer breakdown → applies any discount/coupon if applicable.
3. Captain clicks "Generate Check" → the Table Session moves to Bill Requested → ordering locks for everyone at that table.
4. Check is printed/shown; customers pay per [Payments & Session Closing](11-payments-and-session-closing.md).

## Related Features
[Table Session & Customer Session](05-table-session-and-customer-session.md) · [Payments & Session Closing](11-payments-and-session-closing.md) · [Order Modification & Cancellation](09-order-modification-and-cancellation.md)
