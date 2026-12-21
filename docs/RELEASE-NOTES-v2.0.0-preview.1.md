# Cirreum.Communications.Sms.Twilio 2.0.0-preview.1 — Twilio SMS on .NET 11

The first preview of Cirreum.Communications.Sms.Twilio 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`,** on `Cirreum.Communications.Sms`, `Cirreum.ServiceProvider` and `Cirreum.Startup`
2.0.0-preview.1. `net10.0` applications stay on 1.x.

**Each instance sends with its own account.** Every instance used the credentials, region and edge of the default,
or first, instance, through Twilio's process-wide client. Each now has its own client.

**Rate-limited bulk sends are retried.** The retry in `SendBulkAsync` never ran, because the send it wrapped had
already turned Twilio's 429 into a failed result.

**Scheduled times are sent in UTC.** `ScheduledSendTime` is a `DateTimeOffset`; a local time was sent with its clock
time labelled as UTC.

**A health check that texts needs a cache.** `TestSending` without a `CachedResultTimeout` sent a text on every
health request; it is now refused at startup.

**Bulk sends follow the contract.** Results come back in the order of the numbers, validate-only needs no sender,
a cancellation is thrown, and the sender the caller passes is used before the configured one.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
