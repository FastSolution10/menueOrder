# Menu Management

## Target
Let each branch independently build and maintain its own menu — categories, items, prices, and modifiers — with control over what's currently sellable.

## Actors / Roles
- **Owner / Admin** — full CRUD on the branch menu.
- **Captain / Client** — read-only (the menu is what customers browse and what captains reference during manual ordering).

## Screens & Controls

### Category List
- List of categories (e.g. Starters, Mains, Drinks) with drag-to-reorder, item count per category.
- Controls: "Add Category", row actions: Edit, Delete (blocked if items exist), Reorder.

### Item List (within a category)
- Table: Photo thumbnail, Name, Price, Availability (Available/Unavailable/Temporarily Unavailable), Modifier group count.
- Controls: "Add Item", row actions: Edit, Toggle availability, Delete.

### Item Editor
- Fields: Name, Description, Photo upload, Price, Category, Availability status.
- Modifier Groups section: attach existing modifier groups or create new ones inline.

### Modifier Group Editor
- Fields: Group Name (e.g. "Size", "Extras"), Selection Type (Required-single, Required-multi, Optional), Max Quantity (for optional add-ons).
- Modifier rows: Name, Price adjustment (e.g. +0 EGP, +15 EGP), Availability toggle.

## Behavior & Business Rules
- The menu is fully branch-owned: no shared corporate template in V1 — each branch's Category/Item/Modifier set is independent.
- Item Availability states: **Available** (orderable), **Unavailable** (hidden or greyed out, not orderable), **Temporarily Unavailable** (e.g. 86'd mid-shift — a quick toggle, distinct from full removal).
- An Unavailable/Temporarily Unavailable item cannot be added to any cart; if it's already in a cart when it flips, the cart flags it and blocks checkout until removed.
- Modifier Groups marked **Required** must have a selection before the item can be added to the cart; **Optional** groups can be skipped or, if Max Quantity > 1, multi-selected.
- Prices are per branch — the same "Burger" concept at two branches under one Owner can have two different Item records/prices; there is no automatic sync between branches in V1.

## Flow
1. Admin opens branch → Menu → "Add Category" (e.g. "Drinks").
2. Inside the category, "Add Item" → fills name/price/photo → optionally attaches Modifier Groups (create "Size" as Required-single with Small/Medium/Large prices, or reuse an existing group).
3. Save → item appears in the category, Availability defaults to Available.
4. During service, if an item runs out, Admin/Captain toggles it to Temporarily Unavailable — it disappears from the customer menu immediately (real-time, see [Real-Time Notifications](13-realtime-notifications.md)).
5. Customers browsing the menu only ever see categories/items currently marked Available.

## Related Features
[Cart & Ordering](06-cart-and-ordering.md) · [Restaurant & Branch Management](01-restaurant-and-branch-management.md) · [Real-Time Notifications](13-realtime-notifications.md)
