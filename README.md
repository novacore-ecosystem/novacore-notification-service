# novacore-notification-service

Delivers NovaCore notifications: email, Telegram, Zalo and live pushes, a notification center per user, templates, rules on integration events and scheduled campaigns.

## Place in NovaCore
**Serves:** every app's notification center and the delivery of email, Telegram, Zalo and live pushes; rules and campaigns for platform and tenant notifications.
**Does not own:** who the users are (account service), chat messages (chat service).
**Used by:** all frontends (bell and center), other services that raise events.

## Run locally

Needs the .NET 10 SDK, PostgreSQL, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Notifications.DbMigrator
dotnet run --project src/NovaCore.Notifications.API
dotnet test
```

Mail and multi-tenancy are off by default: email is only logged and everything lives in the host database.

## Migrations

None is committed yet. Create the first one before running against a database:

```bash
dotnet ef migrations add Initial \
  --project src/NovaCore.Notifications.Persistence \
  --startup-project src/NovaCore.Notifications.Persistence
```

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.
