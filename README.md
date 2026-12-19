# novacore-notification-service

Delivers NovaCore notifications: email, Telegram and live pushes, a notification center per user, templates, rules on integration events and scheduled campaigns.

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
