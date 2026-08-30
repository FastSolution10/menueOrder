# Table & QR Generation

## Target
Let a branch Owner/Admin create the physical tables of a branch and generate a unique, printable QR code for each one, in bulk, without needing a developer.

## Actors / Roles
- **Owner / Admin** — the only roles that can manage tables.

## Screens & Controls

### Table List (per branch)
- Table: Table Number, Status (Available/Occupied/Reserved/Closed/Maintenance), QR generated date, "Download QR" icon.
- Controls: "Generate Tables" button, "Add Single Table" button, row actions: Regenerate QR, Set Maintenance, Delete (only if never used).

### Generate Tables dialog
- Fields: Number of tables to create, Starting table number (default = next available).
- Preview of the numbers to be created (e.g. "Tables 11–20").
- "Generate" button.

### QR Download/Print view
- Grid layout of QR codes, each labeled with Branch Name + Table Number, sized for print.
- Controls: "Download PDF", "Download all as images", "Print".

## Behavior & Business Rules
- Each `Table` = unique ID, Table Number (unique per branch), Branch reference, QR Token (opaque, unguessable), Status.
- The QR Token encodes a public URL like `/{branchSlug}/t/{token}` — scanning it never exposes the internal Table ID directly.
- "Regenerate QR" invalidates the old token immediately (any old printed QR stops working) — used when a QR is lost, damaged, or suspected compromised.
- Table Status starts as Available; becomes Occupied when a Table Session is created against it (see [Table Session & Customer Session](05-table-session-and-customer-session.md)); Maintenance/Closed are manual overrides that block new sessions.
- Deleting a table is only allowed if it has no session history (otherwise it must be set to Closed/Maintenance to preserve historical orders/reports).

## Flow
1. Admin opens branch → Tables → "Generate Tables".
2. Enters a count (e.g. 20) → system creates Table #1–#20 (or continues from the highest existing number), each with a fresh QR token.
3. Admin opens the QR Download/Print view → downloads the PDF → prints and places one per physical table.
4. Later, if a QR is damaged: Admin finds the table row → "Regenerate QR" → confirms → reprints just that one.
5. During service, table Status updates automatically as sessions open/close (no manual action needed in the normal flow).

## Related Features
[Restaurant & Branch Management](01-restaurant-and-branch-management.md) · [Table Session & Customer Session](05-table-session-and-customer-session.md) · [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)
