# 2026-12-002 Zalo Official Account channel
- Status: done
- Created: 2026-12-20
- Done: 2026-12-20
- Commit: 425ccf0, b159909, 47025a5 (develop)
- Needs confirmation: Access token renewal (Zalo tokens expire; where the refresh token lives) and ZNS (template message to a phone number) as a second mode. Exact request fields were taken from third-party SDKs, check them against the Zalo Open API docs before production.

## Goal
Deliver notifications to Vietnamese customers through the tenant's Zalo Official Account, first as plain text customer-service messages. Type `Zalo` already exists without a sender.

## Where
Infrastructure/Delivery/ZaloChannelSender, SaveChannelValidator, TargetDelivery address, DependencyInjection, tests, domain doc.

## Reuse check
Same shape as TelegramChannelSender (HttpClient by name, settings per tenant, no secrets in logs). No building-block change needed.

## Notes
Settings: `accessToken` (required). Recipient is the Zalo user id (variable `zaloUserId`). Zalo only accepts customer-service messages within a window after the user last interacted with the OA (reported as 48 hours); a refusal surfaces as a failed dispatch and follows the normal retry rules. Out of scope here: token refresh, ZNS, images and buttons.
