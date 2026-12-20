# 2026-12-001 Mail gateway for support
- Status: open
- Created: 2026-12-20
- Done: -
- Commit: -
- Needs confirmation: Receiving mode (IMAP polling or provider webhook) and the reply address scheme.

## Goal
Be the mail gateway of the suite: send (already) and receive support mail. Store the raw message (Message-Id, In-Reply-To, References, delivery state) and publish `MailReceived` / `MailSent` / `MailFailed` events. Outgoing support mail carries a reference address (for example `support+<ref>@domain`) so a customer reply can be matched.

## Where
to be designed after the frontend contract is approved; Domain/Mail, Infrastructure/Mail (inbound), events

## Reuse check
To check before coding: existing EmailChannelSender and mail building block (send only).

## Notes
Does not own submissions, seen/replied state or assignment. Those belong to the support module in the chat service, which matches mail to a submission by reference and sets its state. Backend follows the frontend contract (nova-cs, nova-wcm forms).
