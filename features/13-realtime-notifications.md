# Real-Time Notifications

## Target
Keep every role's screen live and in sync — new orders, approvals, ticket status, availability changes, and payments should appear instantly without manual refreshing.

## Actors / Roles
All roles (Owner, Admin, Captain, Kitchen, Client) receive relevant real-time updates.

## Screens & Controls
No dedicated screen — this is a cross-cutting behavior layered onto every screen listed in the other feature files (badges, toast notifications, live-updating lists/boards).

## Behavior & Business Rules
- Transport: SignalR (WebSockets, with automatic fallback) — one hub connection per client, joined to channels scoped to their branch/table/station as relevant.
- Key events broadcast:
  - `OrderSubmitted` → Captain Approval Queue.
  - `ItemApproved` / `ItemRejected` → Client's "My Orders", relevant Station board.
  - `TicketReady` → Captain's Table Drill-in, Client's "My Orders".
  - `ItemAvailabilityChanged` → all active Client menu views for that branch.
  - `CheckGenerated` → Client's check view, locks their ordering UI.
  - `PaymentRecorded` / `TableClosed` → Captain's Payment Collection, Table List status.
- Notifications are additive to state (not the source of truth) — a reconnecting client always re-fetches current state via REST first, then resumes live updates, so a dropped connection never causes stale/incorrect data.
- No offline queuing/sync in V1 (cloud-only) — a disconnected client simply stops receiving live updates until reconnected.

## Flow
1. Any client (customer web app, Captain view, Kitchen board) opens a screen → establishes a SignalR connection → joins the appropriate channel(s) (branch, table, station).
2. A backend action occurs (e.g. Captain approves an item) → the backend publishes the relevant event to the affected channels.
3. Subscribed clients receive the event and update their UI immediately (new ticket card appears, status chip changes, toast shown).
4. If a client's connection drops, it shows a subtle "reconnecting" indicator; on reconnect it re-fetches current state, then resumes listening.

## Related Features
[Cart & Ordering](06-cart-and-ordering.md) · [Captain Approval & Routing](07-captain-approval-and-routing.md) · [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md) · [Payments & Session Closing](11-payments-and-session-closing.md)
