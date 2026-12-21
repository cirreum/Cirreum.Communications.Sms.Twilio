# Cirreum.Communications.Sms.Twilio v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11, on `Cirreum.Communications.Sms` 2.0. It also gives each configured instance
its own Twilio client: in 1.x every instance sent with the account of the default, or first, instance.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |
| `DateTime? SmsOptions.ScheduledSendTime` | `DateTimeOffset? SmsOptions.ScheduledSendTime` |
| Twilio's `TwilioClient` set up by the package | `TwilioClient.Init(accountSid, authToken)` in the application, if it calls Twilio directly |
| `TestSending: true` with no `CachedResultTimeout` | A `CachedResultTimeout`, such as `"06:00:00"` |

## New Capabilities

None.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Check scheduled times.** A `DateTime` assigned to `ScheduledSendTime` keeps its moment when its kind is
   `Utc`. One whose kind is `Local` or `Unspecified` is taken as the machine's local time, so a UTC time read
   from a database needs `DateTime.SpecifyKind(value, DateTimeKind.Utc)`.
3. **If the application calls Twilio directly** (for example `MessageResource.CreateAsync` without a client),
   call `TwilioClient.Init` at startup. The package no longer does.
4. **Check the health options.** An instance with `TestSending` and no `CachedResultTimeout`, or one of zero, now
   fails at startup with a message naming the instance.
5. **If you read `SendBulkAsync` results,** they now come in the order of the numbers. A cancelled bulk send
   throws `OperationCanceledException` instead of returning failed results.

## What Didn't Change

- The configuration section, the instance settings and the registration methods.
- `ISmsService` signatures, `MessageResult` and `MessageResponse`.

## Downstream Package Impact

None. No Cirreum package references this one.
