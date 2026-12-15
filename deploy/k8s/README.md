# Kubernetes deployment

Kustomize manifests for the API and the database migrator. PostgreSQL, Kafka, MongoDB, Vault and an NGINX ingress controller must already exist. Needs Kubernetes 1.30 or later.

```
base/api          Deployment, Service, NetworkPolicy
base/migrator     Job that migrates and publishes permissions
overlays/<env>/   vault (where secrets are), api, migrator
```

## Before the first deployment

1. Create the first EF Core migration and commit it (see the root README). Without it the migrator creates no schema.
2. Replace the example hosts, Vault address and image names in `overlays/<env>`.
3. Build and push both images with an immutable tag.

## Vault secrets

Paths `nova-core/<env>/backend/common` then `nova-core/<env>/backend/notification-service` (KV v2 mount `nova-core`, set as `Vault__Paths__0` and `Vault__Paths__1`); the later path wins. Keys use `__` for nesting. A Vault value overrides an environment variable of the same name.

Every `{{name}}` value of `appsettings.json` must be supplied, otherwise startup stops and lists the missing keys. Empty values belong to optional features and are only needed once the feature is on.

| Key | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL of the host |
| `ConnectionStrings__MongoDB` | Delivery journal, inbox, outbox and jobs |
| `Kafka__BootstrapServers` | Brokers |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens (key of 32+ characters) |
| `Logging__Seq__Url`, `Tracing__Endpoint` | Log and trace collectors |
| `Mail__Enabled`, `Mail__ApiKey`, `Mail__SenderEmail` | Real email through Resend; off only logs |
| `MultiTenancy__Enabled`, `MultiTenancy__TenantServiceAddress`, `MultiTenancy__ServiceKey` | A database per tenant, read from the tenant service |
| `Encryption__DistributionKey` | Same value as the tenant service; needed with multi-tenancy |
| `Redis__ConnectionString` | Optional Redis cache of tenant configuration |

## Deploy

Once per environment (the namespace and the Vault token are never committed):

```bash
kubectl create namespace nova-dev
kubectl -n nova-dev create secret generic notification-service-vault-token --from-literal=token="$VAULT_TOKEN"
kubectl -n nova-dev create secret tls notification-service-tls --cert=tls.crt --key=tls.key
```

Every release, migrator first:

```bash
kubectl -n nova-dev delete job notification-migrator --ignore-not-found
kubectl apply -k deploy/k8s/overlays/dev/migrator
kubectl -n nova-dev wait --for=condition=complete job/notification-migrator --timeout=10m
kubectl apply -k deploy/k8s/overlays/dev/api
kubectl -n nova-dev rollout status deployment/notification-service
```

If `wait` fails, read `kubectl -n nova-dev logs job/notification-migrator` and do not roll out the API.

## Known limits

- Run one replica: SignalR has no backplane, so a push only reaches connections of the same instance.
- An integration event can arrive more than once; a partly handled event may add a second entry to the notification center.
- Outgoing traffic is not restricted, because dependency addresses differ per cluster.
- The Vault token is a long-lived Secret; renew and rotate it.
