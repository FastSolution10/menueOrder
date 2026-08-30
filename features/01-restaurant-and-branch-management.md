# Restaurant & Branch Management

## Target
Give the restaurant Owner a way to set up their business in the system: register the restaurant, create one or more branches, and configure branch-level settings that everything else (menu, tables, staff, billing) hangs off of.

## Actors / Roles
- **Owner** — full access, creates/edits/deactivates branches.
- **Admin** — can edit settings only for branch(es) they're delegated to (see [Roles & Permissions](02-roles-and-permissions.md)).

## Screens & Controls

### Restaurant Setup (Owner only, first-run)
- Form: Restaurant Name, Legal Name (optional), Logo upload, Default Currency.
- "Create Branch" button.

### Branch List
- Table of branches: Name, Address, Status (Active/Inactive), Table count, Menu item count.
- Controls: "Add Branch", row actions: Edit, Deactivate, Open (drills into branch dashboard).

### Branch Detail / Settings
- Fields: Branch Name, Address, City, Latitude, Longitude (map picker), Geofence Radius (meters), Tax Rate (%), Service Charge (%), Currency override, Opening Hours (optional).
- Tabs/links out to: Tables, Menu, Stations, Users (staff), Coupons/Discounts.
- Save / Cancel buttons.

## Behavior & Business Rules
- A Restaurant has one Owner account (created at signup) and 1..N Branches.
- Branch Latitude/Longitude + Geofence Radius are required before the branch can go live — used by [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md) to validate customer sessions.
- Deactivating a branch hides its QR pages (customers scanning get a "temporarily unavailable" message) but keeps historical data.
- Tax Rate / Service Charge set here are the defaults applied to every Table Account at that branch (see [Table Account & Split Bill](10-table-account-and-split-bill.md)).

## Flow
1. Owner signs up → creates the Restaurant record.
2. Owner clicks "Add Branch" → fills the branch form (name, address, map location, geofence radius, tax/service defaults) → Save.
3. Branch appears in the Branch List with Status = Active.
4. Owner (or a delegated Admin) opens the branch → configures Tables, Menu, Stations, Users from the branch dashboard.
5. To retire a branch, Owner clicks Deactivate → confirmation dialog → the branch's QR pages stop accepting new sessions.

## Related Features
[Roles & Permissions](02-roles-and-permissions.md) · [Table & QR Generation](03-table-and-qr-generation.md) · [Menu Management](04-menu-management.md) · [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)
