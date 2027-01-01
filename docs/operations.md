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

The app uses the default ASP.NET Core console logger. With the README command the logs appear in the terminal; with a named container (see below) read them with `docker logs helpdesk`. The CI job prints them after every run, also when a step fails. Unhandled exceptions are logged with their stack trace, for example the rollback defect below appeared as `SQLite Error 19: 'NOT NULL constraint failed: Tickets.Priority'`. Tickets contain synthetic data only; do not enter real personal data.

## Releases

Release tags follow `vMAJOR.MINOR.PATCH` and point to a merge commit on `main` whose CI run passed.

| Tag | Revision | Content |
| --- | --- | --- |
| `v0.1.0` | `f50d745` | HD-05 to HD-10 |
| `v0.2.0` | `747f5e3` | HD-11 priority and escalation, HD-12 health check and rollback, HD-13 process evidence |

Tags are created after the pull requests are reviewed and merged.

### Prepare one image per release

Run these in the repository folder. The previous release is built from its own revision in a separate folder (`git worktree`), so it does not disturb the main checkout.

```bash
git fetch origin --tags
# previous release
git worktree add ../helpdesk-v0.1.0 v0.1.0
docker build --tag helpdesk:v0.1.0 ../helpdesk-v0.1.0
# assessed release, pinned even when main advances
git worktree add --detach ../helpdesk-v0.2.0 v0.2.0
docker build --tag helpdesk:v0.2.0 ../helpdesk-v0.2.0
```

`docker image ls helpdesk` should now list both tags. After building, remove only the two temporary worktrees with `git worktree remove ../helpdesk-v0.1.0` and `git worktree remove ../helpdesk-v0.2.0`.

### Start a release so it can be rolled back

The README command (`docker run --rm ... helpdesk`) is for trying the app: it has no container name and the container is deleted when it stops. For a release, start a named container in the background on the same volume and port:

```bash
docker run -d --name helpdesk --publish 127.0.0.1:8080:8080 --volume helpdesk-data:/app/data helpdesk:v0.2.0
curl http://localhost:8080/health   # Healthy
```

If the app was started with the README command instead, stop it with `Ctrl+C` (the container is removed automatically) and continue at step 2.

## Rollback procedure

1. Stop and remove the running release: `docker stop helpdesk` then `docker rm helpdesk`. The volume is kept.
2. Copy the database before changing versions: `docker run --rm --volume helpdesk-data:/data --volume "$PWD":/backup alpine cp /data/helpdesk.db /backup/helpdesk-before-rollback.db`.
3. Start the previous image on the same volume: `docker run -d --name helpdesk --publish 127.0.0.1:8080:8080 --volume helpdesk-data:/app/data helpdesk:v0.1.0`.
4. Check `GET /` and `GET /Tickets/Dashboard`, and create one ticket (v0.1.0 has no `/health`).
5. To roll forward again, repeat step 1 and start `helpdesk:v0.2.0` with the command above; `/health` must return `Healthy`.

To undo a rollback that went wrong, stop the container (step 1) and restore the copy: `docker run --rm --volume helpdesk-data:/data --volume "$PWD":/backup alpine cp /backup/helpdesk-before-rollback.db /data/helpdesk.db`.

## Data compatibility

Schema changes are additive only. Startup adds missing columns and tables and never drops or rewrites data.

| Change | Fresh database | Existing database | Previous release on the upgraded file |
| --- | --- | --- | --- |
| HD-07 `AssignedStaff` | nullable column | added at startup | not applicable |
| HD-08 `TicketEvents` | table | created at startup | not applicable |
| HD-11 `Priority` | `TEXT NOT NULL DEFAULT 'Medium'` | added with the same default | reads and writes work; its new tickets get Medium |

Replacing the image does not reverse a schema change: after a rollback the `Priority` column stays. Rolling forward again keeps the priorities set before the rollback, and tickets created by the old release are Medium.

## Rollback check 1: two releases with `dotnet run`

Docker is not installed on the machine used, so the check ran the two versions with `dotnet run` against one SQLite file: HD-12, then `main` at f50d745, then HD-12 again.

- **First attempt (5e4611b):** the old release could list tickets, but creating one returned HTTP 500 (`NOT NULL constraint failed: Tickets.Priority`). A fresh database created by `EnsureCreated` had `Priority NOT NULL` without a default, unlike an upgraded one. Recorded as DF-05.
- **Fix (TDD):** Red e397c6a added `FreshDatabase_AcceptsTicketsWrittenByThePreviousRelease`, which failed with the same SQLite error. Green 9b73328 gives the column a database default and a sentinel, so EF still stores Low.
- **Second attempt (9b73328):** the old release created a ticket (HTTP 302) and listed both. After rolling forward, both tickets were present, with priorities High and Medium, and `/health` returned 200.

## Rollback check 2: Docker images in GitHub Actions

Done by Zahra on 31 December 2026, on the branch `verification/HD-12-docker-rollback` (workflow `.github/workflows/hd12-rollback.yml`, `main` not changed).

- Both images were built from the tags, after checking that `v0.1.0` is f50d745 and `v0.2.0` is 747f5e3.
- One volume was used throughout: `v0.2.0` created a High ticket → stopped → database copied and checked (`PRAGMA integrity_check` ok) → `v0.1.0` showed the ticket and created a second one → `v0.2.0` again showed both, with priorities High and Medium, at their original detail URLs; `/health` returned `Healthy`.
- **First attempt failed** ([run 52970233701](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52970233701)) in the backup step: the copy was made with the app image, whose non-root user could not write to the runner's folder. Fixed in dda82c2 by streaming the file out of a read-only volume. The documented `alpine` command runs as root and is not affected.
- **Second attempt passed** ([run 52970416708](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52970416708)).

**Independent setup:** done by Aykhan on 30 December 2026 (fresh clone of 747f5e3, macOS arm64, .NET SDK 10.0.405): the README steps worked without source changes, `GET /` and `GET /health` returned 200 and all 90 tests passed. See the [PR #15 comment](https://github.com/zahrasmyll/it-help-desk-kanban/pull/15#issuecomment-8234756707).
