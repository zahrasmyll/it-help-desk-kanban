# IT Help Desk — Operations: health check, logs, release and rollback

Work item: HD-12 · [Local output excerpts](HD-12-results.txt)

## Health check

`GET /health` opens the ticket database.

| Result | Status | Body |
| --- | --- | --- |
| Database reachable | 200 | `Healthy` |
| Database cannot be opened | 503 | `Unhealthy` |

The body never contains the database path or exception details. A failed check writes one warning to the application log ("the ticket database cannot be opened"). Verified by `HealthCheckTests` and by the Docker job in `.github/workflows/ci.yml`, which starts the image and requires `Healthy`.

## Logs

The app uses the default ASP.NET Core console logger. With Docker, read them with `docker logs helpdesk`; the CI job prints them after every run, also when a step fails. Unhandled exceptions are logged with their stack trace, for example the rollback defect below appeared as `SQLite Error 19: 'NOT NULL constraint failed: Tickets.Priority'`. Tickets contain synthetic data only; do not enter real personal data.

## Releases

Release tags follow `vMAJOR.MINOR.PATCH` and point to a merge commit on `main` whose CI run passed.

| Tag | Revision | Content |
| --- | --- | --- |
| `v0.1.0` (proposed) | `f50d745` | HD-05 to HD-10 |
| `v0.2.0` (proposed) | merge of HD-11 and HD-12 | Priority and escalation, health check |

Tags are created after the pull requests are reviewed and merged. Build an image per release: `docker build --tag helpdesk:v0.2.0 .`

## Rollback procedure

1. Stop the running container: `docker stop helpdesk && docker rm helpdesk`.
2. Keep the volume. Copy the database first: `docker run --rm -v helpdesk-data:/data -v "$PWD":/backup alpine cp /data/helpdesk.db /backup/helpdesk-before-rollback.db`.
3. Start the previous image on the same volume: `docker run -d --name helpdesk -p 8080:8080 -v helpdesk-data:/app/data helpdesk:v0.1.0`.
4. Check `GET /` and `GET /Tickets/Dashboard` (v0.1.0 has no `/health`).

## Data compatibility

Schema changes are additive only. Startup adds missing columns and tables and never drops or rewrites data.

| Change | Fresh database | Existing database | Previous release on the upgraded file |
| --- | --- | --- | --- |
| HD-07 `AssignedStaff` | nullable column | added at startup | not applicable |
| HD-08 `TicketEvents` | table | created at startup | not applicable |
| HD-11 `Priority` | `TEXT NOT NULL DEFAULT 'Medium'` | added with the same default | reads and writes work; its new tickets get Medium |

Replacing the image does not reverse a schema change: after a rollback the `Priority` column stays. Rolling forward again keeps the priorities set before the rollback, and tickets created by the old release are Medium.

## Rollback check (local)

Docker is not installed on the machine used, so the check ran the two versions with `dotnet run` against one SQLite file: HD-12, then `main` at f50d745, then HD-12 again.

- **First attempt (5e4611b):** the old release could list tickets, but creating one returned HTTP 500 (`NOT NULL constraint failed: Tickets.Priority`). A fresh database created by `EnsureCreated` had `Priority NOT NULL` without a default, unlike an upgraded one. Recorded as DF-05.
- **Fix (TDD):** Red e397c6a added `FreshDatabase_AcceptsTicketsWrittenByThePreviousRelease`, which failed with the same SQLite error. Green 9b73328 gives the column a database default and a sentinel, so EF still stores Low.
- **Second attempt (9b73328):** the old release created a ticket (HTTP 302) and listed both. After rolling forward, both tickets were present, with priorities High and Medium, and `/health` returned 200.

Pending: the same check with Docker images and a volume, and one independent setup attempt by a team member who did not write HD-11 or HD-12.

## Assistance record

Claude (Anthropic) assisted with the health check, the rollback check script, the fix and this document. All results above are from real local runs on 28 December 2026.
