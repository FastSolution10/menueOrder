# Kitchen/Bar Station Ops

## Target
Get approved items to the right preparation station and let station staff track and update progress, using either a live screen (KDS) or a printer, configurable per branch/station.

## Actors / Roles
- **Kitchen** — station staff, scoped to their assigned station(s).
- **Captain** — read-only visibility into ticket status (to know when to serve/collect).

## Screens & Controls

### KDS Ticket Board (when Station Output Mode = KDS)
- Columns: New / Preparing / Ready, each showing ticket cards (Table Number, items, quantities, elapsed timer).
- Controls on each card: "Start Preparing", "Mark Ready".

### Printer Output (when Station Output Mode = Printer)
- No screen — a formatted ticket auto-prints at the station's configured printer the moment items are approved for that station.
- Cashier/Captain fallback screen: reprint a ticket if the printer jammed or was offline.

## Behavior & Business Rules
- Each `Station` (Kitchen, Bar, Dessert, etc.) has an `OutputMode` setting: **KDS**, **Printer**, or **Both** — configurable per branch per station.
- Approved items are grouped into a `Ticket` per station per approval batch; a ticket's item statuses progress `New → Preparing → Ready`.
- "Mark Ready" on the KDS (or a manual Ready toggle when Printer-only) notifies the Captain/customer in real time.
- Marking an item **Served** is a separate step done by the Captain/waiter once it's physically delivered to the table — Kitchen's responsibility ends at Ready.
- If a printer fails to print, it must surface as an alert to the Captain/Admin so they can use the fallback reprint screen — a ticket must never silently disappear.

## Flow
1. Captain approves an item → its station's `OutputMode` determines the path:
   - **KDS**: a new ticket card appears in the "New" column on that station's board.
   - **Printer**: a ticket prints immediately at the station printer.
2. Kitchen staff taps "Start Preparing" (KDS) or simply begins working from the printed ticket.
3. When done, KDS staff tap "Mark Ready"; printer-only stations flip a simple Ready toggle (or notify verbally + Captain marks it).
4. Ready status pushes to the Captain's table view and the customer's "My Orders" screen.
5. Captain delivers the item to the table → marks it Served from the Table Drill-in view.

## Related Features
[Captain Approval & Routing](07-captain-approval-and-routing.md) · [Real-Time Notifications](13-realtime-notifications.md) · [Restaurant & Branch Management](01-restaurant-and-branch-management.md)
