# Roles & Permissions

## Target
Define who can log into the system, what each role can see/do, and how staff accounts get delegated — so an Owner can safely hand off day-to-day operation without losing control of sensitive actions (adding admins, changing money-related settings).

## Actors / Roles
- **Owner** — whole restaurant, all branches.
- **Admin** — one or more specific branches (delegated by Owner).
- **Captain** — one branch; floor service **and** cashier duties (approvals, manual orders, checks, payments).
- **Kitchen** — one branch, one or more specific stations; ticket handling only.
- **Client** — guest only, no login, scoped to a single table session.

## Screens & Controls

### Staff User List (Owner/Admin)
- Table: Name, Email/Phone, Role, Branch(es), Status (Active/Suspended), Last login.
- Controls: "Add User" button, row actions: Edit role/branches, Suspend, Reset password.

### Add/Edit User dialog
- Fields: Name, Email or Phone, Role dropdown (Admin — Owner only; Captain; Kitchen), Branch multi-select, Station multi-select (Kitchen role only).
- Save / Cancel.

### Staff Login screen
- Email/phone + password (or OTP) fields, "Sign in" button. Entirely separate from the customer flow — customers never see this screen.

### Sign Out
- Available from the staff sidebar footer on every authenticated screen, showing the signed-in user's name and primary role next to a "Sign Out" control.
- Clears the locally stored session (bearer token) and returns to the Staff Login screen. The JWT itself isn't server-invalidated (V1 has no session store) — an already-issued token stays valid until it expires, but every request still re-checks the user's `Active`/`Suspended` status server-side, so a suspended account is blocked immediately regardless of any token it's still holding.

## Behavior & Business Rules
- Only **Owner** can create or edit **Admin** accounts (prevents privilege escalation from a delegated Admin).
- **Admin** can create/edit **Captain** and **Kitchen** accounts, but only for branch(es) they themselves are assigned to.
- A user-branch-role assignment is many-to-many: the same person can be Admin at Branch A and Captain at Branch B.
- **Kitchen** accounts must have at least one Station assignment; they only see tickets routed to their assigned station(s).
- **Client** is never a stored user account — it's a guest session created per [Table Session & Customer Session](05-table-session-and-customer-session.md).

### Permission matrix

| Action | Owner | Admin | Captain | Kitchen |
|---|---|---|---|---|
| Create/manage branches | Yes | No | No | No |
| Create Admin users | Yes | No | No | No |
| Create Captain/Kitchen users | Yes | Yes (own branch) | No | No |
| Generate table QR codes | Yes | Yes | No | No |
| Manage menu/items/prices/modifiers | Yes | Yes | No | No |
| Branch settings (tax, service charge, geofence) | Yes | Yes | No | No |
| Approve/reject order items | Yes | Yes | Yes | No |
| Manual order on customer's behalf | Yes | Yes | Yes | No |
| View/update station tickets | Yes | Yes | View only | Yes (own station) |
| Generate check / record payment / close session | Yes | Yes | Yes | No |
| Audit log access | Yes | Yes (own branch) | No | No |

## Flow
1. Owner (or Admin, within their branch) opens Staff User List → "Add User".
2. Fills name/contact, picks Role and Branch(es) (+ Station(s) if Kitchen) → Save.
3. New user receives credentials (invite email/SMS with a temp password or setup link).
4. User logs in via the staff login screen → lands on the screen set for their role (Admin → branch dashboard, Captain → floor/approval view, Kitchen → station ticket queue).
5. Owner/Admin can suspend a user at any time, immediately revoking their session/login.

## Related Features
[Restaurant & Branch Management](01-restaurant-and-branch-management.md) · [Captain Approval & Routing](07-captain-approval-and-routing.md) · [Kitchen/Bar Station Ops](08-kitchen-bar-station-ops.md) · [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)
