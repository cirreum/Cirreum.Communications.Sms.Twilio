# Backlog

Deferred work for **Cirreum.Communications.Sms.Twilio**. Items here are tracked but not yet ready
to ship — either because the cost outweighs the benefit in isolation, or
because they're waiting on a forcing function (a related change, a consumer
upgrade, a coordinated multi-repo rollout).

## How this file works

- Each item is a `###` heading so it can be linked to and parsed.
- Each item declares **`SemVer:`** (`Patch` | `Minor` | `Major` | `Unspecified`),
  **`Trigger:`** (the human-readable condition that will make it ready), and
  **`Noted:`** (the date the item was added). Write them one per line, with or
  without a leading `- ` bullet — both parse:

  ```markdown
  ### A short imperative title

  **SemVer:** Patch
  **Trigger:** What will make this ready.
  **Noted:** 2026-01-01

  What the work is and why it was deferred.
  ```
- The Cirreum DevOps release scripts (`PatchRelease`, `MinorRelease`,
  `MajorRelease`) surface items at-or-below the requested bump level so the
  operator can decide whether to fold them in before tagging.
- Items that ship: move from this file to `docs/CHANGELOG.md` under
  `[Unreleased]`. Items that grow into design discussions: promote to an ADR.

- **File cross-repo work in the repo where it *starts*** — the lowest layer in the
  chain — not only where the symptom is felt. Releases climb bottom-up, so an item
  filed only at the top surfaces after every rung it depends on has already shipped.

## Queued

### Give each Twilio instance its own client

**SemVer:** Patch
**Trigger:** The next release of this package.
**Noted:** 2026-12-19

`TwilioClient.Init` sets one client for the whole process, and only `TwilioSmsRegistrar.Register` calls it.
An instance added with `AddTwilioSmsClient` never reaches it, so every send fails with "Credentials have
not been initialized" (reproduced). With several configured instances, all of them send with the default
or first instance's account (found by reading). Create a `TwilioRestClient` per instance and pass it to
`MessageResource.CreateAsync`.

### Retry a rate-limited bulk send

**SemVer:** Patch
**Trigger:** The next release of this package.
**Noted:** 2026-12-19

`SendWithRetryAsync` retries on `ApiException`, but the two single-send methods it calls catch every
exception and return a failed result, so `MaxRetries` has no effect (reproduced with a 429). Live: an
application sends its texts through `SendBulkAsync`. Do this one first.

### Send the scheduled time in UTC

**SemVer:** Patch
**Trigger:** The next release of this package.
**Noted:** 2026-12-19

A local `SmsOptions.ScheduledSendTime` is sent with its clock time labelled as UTC, so west of UTC the
message goes out hours early and east of UTC hours late (reproduced). The five-minute check compares it
with UTC in the same way. Convert it to UTC first. `Cirreum.Communications.Sms` 2.0 plans to make the
property a `DateTimeOffset`.

### Make validate-only and cancellation match the contract

**SemVer:** Patch
**Trigger:** The next release of this package.
**Noted:** 2026-12-19

`validateOnly` throws when no sender is configured, although it sends nothing (reproduced). A cancelled
bulk item is recorded as a failed result (found by reading). Bulk results come back in no set order
(reproduced).
