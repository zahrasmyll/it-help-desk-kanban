# IT Help Desk

A small help desk web application built for a Software Engineering course project.
Staff and requesters can create support tickets, assign them, move them through a workflow and see a dashboard.

Built with ASP.NET Core Razor Pages (.NET 10), Entity Framework Core and SQLite. Tests use xUnit.

**Assessment:** [Evidence index](docs/evidence-index.md) · [Independent review](docs/client-review.md) · [Release v0.2.0](https://github.com/zahrasmyll/it-help-desk-kanban/tree/v0.2.0)

Use synthetic data only. The application does not authenticate users or restrict ticket visibility by owner. Run it in an isolated demonstration environment.

## Features

| Item | Feature |
| --- | --- |
| HD-05 | Create a support ticket and view its details |
| HD-06 | Accept only the categories Network, Account, Hardware and Software |
| HD-07 | Assign an open ticket to a staff member |
| HD-08 | Workflow: Open → In progress → Resolved → Closed, reopening, resolution history and first-response deadline |
| HD-09 | Dashboard with counts by status and category, ticket list and filters |
| HD-10 | This README and a Docker setup |
| HD-11 | Ticket priority, priority-based first-response deadlines and an escalation list on the dashboard (change request CR-01) |
| HD-12 | `GET /health` smoke check, rollback procedure and data compatibility ([docs/operations.md](docs/operations.md)) |

## Run with the .NET SDK

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Git.

```bash
git clone https://github.com/zahrasmyll/it-help-desk-kanban.git
cd it-help-desk-kanban
dotnet run --project HelpDesk.Web --launch-profile http
```

Open <http://localhost:5039>.

The SQLite database `helpdesk.db` is created next to the web project on first start. For a fresh demonstration, point `HELPDESK_DB_PATH` at a new file before starting.

### Run the tests

```bash
dotnet test HelpDesk.Tests/HelpDesk.Tests.csproj
```

The tests use isolated SQLite databases.

## Run with Docker

Requirements: [Docker Desktop](https://www.docker.com/products/docker-desktop/) or another Docker engine. The .NET SDK is not needed.

```bash
git clone https://github.com/zahrasmyll/it-help-desk-kanban.git
cd it-help-desk-kanban
docker build --tag helpdesk .
docker run --rm --publish 127.0.0.1:8080:8080 --volume helpdesk-data:/app/data helpdesk
```

Open <http://localhost:8080>. Stop the container with `Ctrl+C`.

- The image is built in two stages: the SDK image publishes the app, and only the published files go into the smaller ASP.NET runtime image.
- The database is stored in the `helpdesk-data` volume (`/app/data/helpdesk.db` inside the container), so tickets survive a restart. Remove the volume to start over: `docker volume rm helpdesk-data`.
- To use another port, change the left side of `--publish`, for example `--publish 5000:8080`.
- This command is for trying the app (no container name, removed on stop). To run a versioned release that can be rolled back, follow [docs/operations.md](docs/operations.md#prepare-one-image-per-release).

### Workflow buttons in Docker

The prototype has no login. The HD-08 role buttons (start, resolve, close, reopen) are only shown for local Development requests from the same computer. In the container the app runs in Production mode, so ticket creation, assignment and the dashboard work, but the workflow buttons do not appear. Use `dotnet run` to demonstrate the workflow.

## Configuration

| Setting | Default | Purpose |
| --- | --- | --- |
| `HELPDESK_DB_PATH` | `helpdesk.db` in the web project folder | Full path of the SQLite file. The folder is created if missing. The Docker image sets it to `/app/data/helpdesk.db`. |
| `ASPNETCORE_HTTP_PORTS` | `8080` in Docker | Port the app listens on inside the container. |

## Project structure

```
HelpDesk.Web/      Razor Pages web app (Domain, Data, Pages)
HelpDesk.Tests/    xUnit unit, page-handler and SQLite tests
docs/              Requirements, TDD evidence, Kanban policy and HD-08 notes
.github/workflows/ CI: build and test, then build and start the Docker image
Dockerfile         Multi-stage image for the web app
```

## Team process

The [Kanban board](https://github.com/users/zahrasmyll/projects/1) holds HD-05 through HD-10. The later delivery records use pull requests. See [policy](docs/kanban-policy.md), [measures and deviations](docs/flow-metrics.md) and [test-first evidence](docs/tdd-evidence.md).
