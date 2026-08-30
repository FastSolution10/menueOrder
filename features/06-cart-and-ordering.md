# Cart & Ordering

## Target
Let each customer at a table build their own cart from the branch menu (with modifiers) and submit it as an order for captain approval.

## Actors / Roles
- **Client** — builds the cart, submits the order.
- **Captain** — can also add to a customer's cart via Manual Ordering.

## Screens & Controls

### Menu Browse (customer web app)
- Category tabs/accordion, item cards (photo, name, price, "Add" button).
- Item detail sheet: quantity stepper, modifier group selectors (radio for Required-single, checkboxes for multi/optional), "Add to Cart" button showing a live price total.

### Cart View
- List of cart lines: Item name, selected modifiers, quantity, line total.
- Controls: quantity +/-, remove line, "Add more items" (back to menu), "Submit Order" button, running subtotal.

### My Orders (customer web app)
- List of this customer's submitted orders with a per-item status chip (Pending / Approved / Rejected / Preparing / Ready / Served).

## Behavior & Business Rules
- The cart is scoped to one `CustomerSession` — never shared with other customers at the table.
- Adding an item requires selecting all Required modifier groups first; Optional groups can be skipped.
- Items that are Unavailable/Temporarily Unavailable cannot be added; if an item in the cart flips status before submission, it's flagged and must be removed before submitting.
- Submitting the cart creates an `Order` with one `OrderItem` per cart line (each carrying its own item + modifiers + quantity + price snapshot at time of order), status = `Pending Captain Approval`.
- A customer can submit multiple separate orders during the same Customer Session (e.g. order starters, then order mains later) — each becomes its own `Order`, all rolling up under the same Table Session's Master Order view.
- Once the Table Session is `Bill Requested`, cart/menu screens lock for every customer at that table (see [Table Session & Customer Session](05-table-session-and-customer-session.md)).

## Flow
1. Customer browses the menu → taps an item → selects modifiers/quantity → "Add to Cart".
2. Repeats for more items → opens Cart → reviews lines/total → "Submit Order".
3. Order is created as Pending; items appear on the Captain's approval queue (see [Captain Approval & Routing](07-captain-approval-and-routing.md)).
4. Customer sees "My Orders" update in real time as each item moves through Approved → Preparing → Ready → Served.
5. Customer can go back to the menu at any point (before Bill Requested) and submit another order.

## Related Features
[Menu Management](04-menu-management.md) · [Table Session & Customer Session](05-table-session-and-customer-session.md) · [Captain Approval & Routing](07-captain-approval-and-routing.md) · [Real-Time Notifications](13-realtime-notifications.md)
