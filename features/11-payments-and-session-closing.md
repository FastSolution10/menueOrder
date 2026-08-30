# Payments & Session Closing

## Target
Collect payment against a generated check — as one combined payment or split across customers — and only free up the table once it's confirmed fully paid.

## Actors / Roles
- **Captain / Admin / Owner** — records/confirms payments, closes the session.
- **Client** — can see their payment status; may initiate a wallet/InstaPay payment from their device (manually confirmed by staff in V1).

## Screens & Controls

### Payment Collection (Captain)
- Shows the Table Account total + remaining balance.
- "Add Payment" form: Amount, Method (Cash / InstaPay / Wallet / Card / Other), optional note/reference.
- List of payments already recorded against this session, with a running "Remaining" balance.
- "Confirm & Close Table" button — enabled only when Remaining = 0.

### Customer Payment Prompt (customer web app, optional path)
- Shows their sub-bill total, a payment method selector (Cash to staff / InstaPay / Wallet), and an "I've Paid" button that flags it for staff manual confirmation.

## Behavior & Business Rules
- A `TableSession` can receive multiple `Payment` records (split by customer, or partial payments) until the sum equals the grand total.
- Non-cash digital methods (InstaPay/Wallet) are **manually confirmed** by staff in V1 — no live payment gateway integration yet (future scope).
- The table only transitions to **Closed** (and Status → Available) once total payments recorded equal the check's grand total — check generation locks ordering but does *not* by itself free the table.
- Closing writes a final immutable snapshot of the Table Account (items, discounts, tax, service charge, payments) for reporting/audit — this is the historical "receipt" record.
- Any dispute/adjustment needed after a payment is recorded requires Admin-level correction, logged in the Audit Log.

## Flow
1. The check has been generated (Bill Requested state) — see [Table Account & Split Bill](10-table-account-and-split-bill.md).
2. Captain opens Payment Collection → records payment(s): full table amount in one go, or per-customer as each pays.
3. The system tracks the Remaining balance, updating live as each payment is added.
4. Once Remaining hits 0, "Confirm & Close Table" becomes active → Captain confirms.
5. `TableSession` → Closed, `Table` Status → Available, final receipt snapshot saved.
6. The table is now ready for the next QR scan, which starts a brand-new Table Session.

## Related Features
[Table Account & Split Bill](10-table-account-and-split-bill.md) · [Table Session & Customer Session](05-table-session-and-customer-session.md) · [Security, Location & Abuse Protection](12-security-location-and-abuse-protection.md)
