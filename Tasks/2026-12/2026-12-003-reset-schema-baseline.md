# 2026-12-003 Replace all migrations with one baseline
- Status: done
- Created: 2026-12-22
- Done: 2026-12-22
- Commit: -

## Goal
After the owner confirms the Postgres design is stable: delete every existing EF migration and generate a single initial migration, so later changes start from a clean schema.

## Where
nova-notification-service DbMigrator / Persistence migrations folder

## Reuse check
-

## Notes
Pending by the owner's decision (2026-12-22). Do not run before the design is confirmed. Existing dev databases must be recreated afterwards. Account and tenant services already have a single migration and need nothing.

Done 2026-12-22 (owner asked to run it): the two migrations were replaced by one `InitSchema`; the model snapshot is byte-identical to the previous one, so no model drift. Unit tests 114/114. Existing databases must be recreated (drop the `notification` database, run the migrator).
