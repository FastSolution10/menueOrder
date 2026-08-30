# Future Scope (Deferred Beyond V1)

## Target
Record what was intentionally excluded from V1 so scope stays disciplined, without losing track of where the architecture should remain extensible.

## Deferred Items
- **Delivery** — full delivery order flow, courier assignment, delivery address handling.
- **Takeaway** — pickup-without-table-session flow.
- **Online Delivery Tracking** — customer-facing live tracking map/status for delivery orders.
- **Automated Payment Gateway Integration** — live InstaPay/Wallet/Card provider integration (V1 uses manual staff confirmation only).
- **Advanced KDS** — richer kitchen display features (course timing/pacing, prep-time analytics, auto-bump rules).
- **Offline Mode / Local Restaurant Gateway** — ability for core ordering to keep working during an internet outage via an on-site gateway that syncs to the cloud when connectivity returns (V1 is cloud-only).
- **Wi-Fi / Local Network Verification** — an additional anti-abuse layer beyond GPS geofencing, requiring branch network integration.
- **Loyalty Program** — points, rewards, repeat-customer recognition (implies some form of persistent customer identity, which V1 deliberately excludes in favor of guest-only sessions).
- **Advanced Analytics** — sales dashboards, item performance, staff performance reporting beyond the basic Audit Log.

## Why This Matters
Each deferred item was flagged during requirements discussion as something the V1 architecture should not be *blocked* by, even though it isn't built now. For example: `CustomerSession` is modeled as guest-only but shouldn't preclude adding a persistent `CustomerAccount` later for Loyalty; `Payment` records a `Method` and confirmation status generically enough to slot in a real gateway later without a schema rewrite; `Station.OutputMode` already anticipates richer KDS behavior.

## Related Features
See all other feature files in this folder — each one notes in its own "Behavior & Business Rules" section where V1 intentionally kept things simple.
